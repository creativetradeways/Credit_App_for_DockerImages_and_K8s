using MediatR;
using CREDIT.Application.DTO.Dto.Notification.Input;
using CREDIT.Core;
using CREDIT.Core.Dto.Integraion.Approval;
using CREDIT.Core.Dto.Integraion.Email;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Dto.Integraion.SMS;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.CREDIT.Approval.Vehicle;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.Resources;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Integration.Core.Enum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IEmailNotification = CREDIT.Core.Notifications.IEmailNotification;
using ISmsNotification = CREDIT.Core.Notifications.ISmsNotification;
using IUtilities = CREDIT.Core.Helpers.IUtilities;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.AutoLeasing.Application.Services.FinalApprovalRequests.Commands.AddALContract;
using CREDIT.Integration.Application.Services.Interfaces;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;

namespace CREDIT.Application.Contract.Commands.AlFinalApproval.SubmitAlFinalApprovalForDashboard
{
    public class SubmitAlFinalApprovalForDashboardCmdHandler : IRequestHandler<SubmitAlFinalApprovalForDashboardCmd>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;
        private readonly IUtilities _utilities;
        private readonly IFundingProviderFactory _fundingProviderFactory;
        private readonly ISmsNotification _smsProvider;
        private readonly IEmailNotification _emailSender; 
        private readonly CREDIT.Auth.Core.UnitOfWork.IUnitOfWork _authUnitofwork;
        private readonly CREDIT.Integration.Core.UnitOfWork.IUnitOfWork _intgUnitofwork;
        private readonly IYakeenService _yakeenService;
        private readonly IMediator _mediator;
        public SubmitAlFinalApprovalForDashboardCmdHandler(IUnitOfWork unitOfWork,
             GlobalInfo globalInfo,
             AppSettingsConfiguration settings,
             IUtilities utilities,
             IFundingProviderFactory fundingProviderFactory,
             CREDIT.Core.Notifications.ISmsNotification smsProvider,
             CREDIT.Core.Notifications.IEmailNotification emailSender, 
             CREDIT.Auth.Core.UnitOfWork.IUnitOfWork authUnitofwork,
             CREDIT.Integration.Core.UnitOfWork.IUnitOfWork intgUnitofwork,
             IYakeenService yakeenService,
             IMediator mediator)
        {
            this._unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _settings = settings;
            _utilities = utilities;
            _fundingProviderFactory = fundingProviderFactory;
            _smsProvider = smsProvider;
            _emailSender = emailSender; 
            _authUnitofwork = authUnitofwork;
            _intgUnitofwork = intgUnitofwork;
            _yakeenService = yakeenService;
            _mediator = mediator;
        }

        public async Task Handle(SubmitAlFinalApprovalForDashboardCmd request, CancellationToken token)
        {
            Serilog.Log.Information("SubmitFinalApprovalRequest started");

            var queueItem = await _unitOfWork.ApprovementQueue.GetFirstOrDefault(request.ApprovementQueueId, token);

            if (queueItem == null)
            {
                Serilog.Log.Information("SubmitFinalApprovalRequest queueItems == null");
                return;
            }

            try
            {
                var dateBefore = DateTime.Now;
                FundingResponse FundingResponse = null;
                Provider provider = null;
                User user = null;
                InquiryRequest inquiry = null;
                var dataIsValid = await DataIsValid(request, queueItem, FundingResponse, provider, user, inquiry, token);
                if (!dataIsValid.isValid)
                    return;

                FundingResponse = dataIsValid.fundingResponse;
                provider = dataIsValid.provider;
                user = dataIsValid.user;
                inquiry = dataIsValid.inquiry;

                var fundingProvider = _fundingProviderFactory.Create(provider);
                if (fundingProvider == null)
                {
                    Serilog.Log.Information("SubmitFinalApprovalRequest funding provider not found");

                    queueItem.SetError("funding provider not found");
                    await _unitOfWork.CompleteAsync(token);
                    return;
                }
                await LockQueueItem(queueItem, true, token);

                FinalApprovalRequest approvalRequest = await AddFinalApprovalRequest(request, queueItem, FundingResponse, provider, inquiry, token);

                var yakeenAddresssOutput = await _yakeenService.SaudiOrNonSaudiAddressByNin(user.ClientId, inquiry.ClientDateOfBirth, token);
                if (yakeenAddresssOutput.ErrorCode != BaseOutput<PersonNationalAddressInfoOutPutDTO>.ErrorCodes.Success)
                {
                    queueItem.SetError("National address not found");
                    await _authUnitofwork.Notification.AddAsync(new Auth.Core.Entities.Integeration.Notification.Notification()
                    {
                        InfoId = _globalInfo.UserId,
                        IsPendding = true,
                        Message_Ar = ResourcesHepler.GetTranslation("NationalAddressNotifyMessage").Replace("#NAME#", _globalInfo.UserName),
                        Message_En = ResourcesHepler.GetTranslation("NationalAddressNotifyMessage").Replace("#NAME#", _globalInfo.UserName),
                        UserId = _globalInfo.UserId
                    }, token);
                    await _authUnitofwork.CompleteAsync(token);
                    await _unitOfWork.CompleteAsync(token);
                    return;
                }
                if (yakeenAddresssOutput?.Result?.personNationalAddressInfo?.Addresses.Count > 0)
                    user.YakeenAddressId = yakeenAddresssOutput?.Result?.personNationalAddressInfo?.Addresses[0]?.Id;
                var clientaddress = await _intgUnitofwork.YakeenAddress.GetByIdAsync(user.YakeenAddressId.Value, token);

                FinalApprovalRequestDto requestModel = await CreateFinalApprovalRequestDto(queueItem, provider, inquiry, approvalRequest, clientaddress, token);

                FinalApprovalResponseDto result = fundingProvider.GetFinalApprove(requestModel, user.Id, GlobalInfo.Channel, FundingResponse.ExternalId, ProductTypeEnum.AutoLeasing, token);
                queueItem.ServiceResponse = JsonConvert.SerializeObject(result);
                queueItem.ServiceResponseTimeInSeconds = DateTime.Now.Subtract(dateBefore).TotalSeconds;
                await _unitOfWork.CompleteAsync(token);

                if (result == null || result.StatusCode != StatusCodeEnum.Success)
                {
                    Serilog.Log.Information("SubmitFinalApprovalRequest Failed To Send Final Approval");
                    queueItem.SetError("Failed To Send Final Approval");
                    return;
                }

                FinalApprovalResponse response = null;
                string status = string.Empty;
                await LockQueueItem(queueItem, false, token);
                await AddFinalApprovalResponse(request, queueItem, FundingResponse, provider, user, inquiry, approvalRequest, result, response, status, token);

                await AddSignedContractsByNafith(response, token);

                await SendSms(queueItem, FundingResponse, provider, user, status, token);
                await SendEmail(queueItem, FundingResponse, provider, user, approvalRequest, status, token);
            }
            catch (Exception ex)
            {
                queueItem.SetError(ex.ToString());
                queueItem.ErrorCode = 0;
                await _unitOfWork.CompleteAsync(token);
                Serilog.Log.Error(ex, ex.ToString());
                throw new AppException(ExceptionEnum.RecordUpdateFailed, ex);
                //return;
            }
        }

        private async Task AddSignedContractsByNafith(FinalApprovalResponse response, CancellationToken token)
        {
            List<AttachmentDto> lstAttach = new List<AttachmentDto>();
            lstAttach.Add(
                        new AttachmentDto
                        {
                            AttachmentCode = 1,
                            AttachmentFileName = "AttachmentFileName",
                            AttachmentNameAr = "AttachmentFileName",
                            AttachmentNameEn = "AttachmentFileName",
                            AttachmentFile = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAANQAAAAsCAYAAAAdH5ZsAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAA3aSURBVHhe7d1nr5XVEgfwJShdQIoiKE1FQVARAelFKbHACxKMvCAh4YPcD0JC+AC8wgqIhWqQKkUQUMCKhaIgNu7lt8Jwd3b2Pudw89wD+941ycouz1prZs38/zPzPPsQ7vrndUlFihSpRLrceC1SpEgFUghVpEiFUghVpEiFUghVpEiFUghVpEiFUghVpEiFUghVpEiFUghVpEiFUghVpEiFUghVpEiFUghVpEiFUghVpEiFUghVpEiFUghVpEiFUghVpEiFUghVpEiFUghVpEiF0pL/YvfatWvp6tWr6fLly+mPP/648e31w9x1V7r77rtTjx498rjnnnvyd/US63/55Zf066+/pr/++it17do19enTJ917772pZ8+eqUuX5rnm77//zrovXbqUfvvtt7xf9+7d81p7dOvWraFermYvvYb39PTq1Sv17ds3v7KjLaGbTsN+9LG3Vp/zXLlyJc+xX+/evbN95vz555/5zBcvXky///57tpVutjezm9BlX+e2r7n1ZzWHfXTbWwycyfVG8Qpx3TCXrWz2uXY/vvbqu474+nZJSxJKcM6ePZuOHDmSzp07d+Pb6+X2OjiBa8CAAenBBx9MQ4cOTf37988kiwAJ6M8//5y+/PLLdOLEifT111/nQFln/ujRo9OoUaPSoEGDboIwJIj4/fff57WnTp1KP/zwQwYaPQ8//HB65JFH8iuQ1uoFDCA+c+ZM+vzzz9NXX32VP5vzwAMPZL3G/fffn4HVjND0f/PNN1k/u+l77LHHbtpKj/PR8e233+b9xowZk33i7NZ+9tln+fqFCxcyKB999NE0duzY9NBDD2VAN9Lt7Oy19uTJk/m8Tz75ZPZz6DaHTceOHctx4Qe+dEZ+Pnz4cPruu+9u7PhvoQ/52PnEE09kGwji8jU/O6896Qhf85fXiPGdIF3/cV1uvG8Z4ejjx4+njRs3pl27dmVwAurp06dvOh9hAL1fv343ASprmrtz58703nvvpf379+c1QAZ8SOqz6hEZMEgRYAHELVu2pA8//DAdPXo067UWYOi2v/mCHJWDHYi3e/futHnz5rRnz54MSmsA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")
                        });

            await _mediator.Send(new AddALContractCommand(
                new SignNafithContractNotificationInPutDto
                {
                    ReferenceId = response.ReferenceId,
                    StatusCode = (int)StatusCodeEnum.Success,
                    StatusDescription = "Status Description",
                    Attachmentfromfinanceprovider = lstAttach
                },
                response.ProductTypeId), token);
        }

        private async Task AddFinalApprovalResponse(SubmitAlFinalApprovalForDashboardCmd request, ApprovementQueue queueItem, FundingResponse FundingResponse, Provider provider, User user, InquiryRequest inquiry, FinalApprovalRequest approvalRequest, FinalApprovalResponseDto result, FinalApprovalResponse response, string status, CancellationToken token)
        {
            response = Mapper.MapperObject.Mapper.Map<FinalApprovalResponse>(result);
            response.ReferenceId = queueItem.ReferenceId;
            response.CreateUserName = _globalInfo.UserName;
            response.FinalApprovalRequestId = approvalRequest.Id;
            response.CreateDate = DateTime.Now;
            response.CreateUser = user.Id;
            response.CreateUserName = user.UserName;
            response.QuotationNo = result.QuotationNo;
            response.ProductTypeId = queueItem.ProductTypeId;

            status = string.Empty;
            if (response.StatusCode == StatusCodeEnum.Success)
            {
                await AddUserVehicle(request, queueItem, FundingResponse, provider, inquiry, token);

                queueItem.ErrorCode = (int)StatusCodeEnum.Success;
                queueItem.SetError("Success");
                Serilog.Log.Information("SubmitFinalApprovalRequest UserVehcile AddAsync");
                status = "Accepted";
            }
            else if (response.StatusCode == StatusCodeEnum.Failure)
            {
                queueItem.ErrorCode = (int)StatusCodeEnum.Failure;
                queueItem.SetError("Failure");
                status = "Rejected";
                await _unitOfWork.CompleteAsync(token);
            }
            response.ProductTypeId = (int)ProductTypeEnum.AutoLeasing;

            await _unitOfWork.FinalApprovalResponse.AddAsync(response, token);
            await _unitOfWork.CompleteAsync(token);
            Serilog.Log.Information("SubmitFinalApprovalRequest FinalApprovalResponse AddAsync");
        }

        private async Task AddUserVehicle(SubmitAlFinalApprovalForDashboardCmd request, ApprovementQueue queueItem, FundingResponse FundingResponse, Provider provider, InquiryRequest inquiry, CancellationToken token)
        {
            var loan = Mapper.MapperObject.Mapper.Map<UserVehcile>(FundingResponse);
            loan.CreateDate = DateTime.Now;
            loan.ProductTypeId = inquiry.ProductTypeId;
            loan.ProviderId = provider.Id;
            loan.ProviderName = provider.Key;
            loan.Id = 0;
            loan.ProductTypeId = queueItem.ProductTypeId;

            _globalInfo.SetUserId(queueItem.CreateUser);
            loan.IsContractSignedByNafith = _settings.Testing.Mode ? true : null;

            var oldLoan = await _unitOfWork.UserVehcile.GetUserVehcileByReferenceId(queueItem.ReferenceId, token);
            if (oldLoan is null)
            {
                await _unitOfWork.UserVehcile.AddAsync(loan, token);
                Serilog.Log.Information("SubmitFinalApprovalRequest User Vehcile added");
            }
            else
                Serilog.Log.Information("SubmitFinalApprovalRequest User Vehcile updated");

            await _unitOfWork.CompleteAsync(token);
        }

        private async Task SendSms(ApprovementQueue queueItem, FundingResponse FundingResponse, Provider provider, User user, string status, CancellationToken token)
        {
            var smsModel = SmsRequestDto.Create(user.Email, ProductTypeEnum.AutoLeasing.GetHashCode(), FundingResponse.QuotationNo,
                _settings.SystemUrl.ProfileUrl, user.PhoneNumber, "SMSLoanDone", "", FundingResponse.ProviderName, SMSMethodEnum.LoanDone.ToString(),
                ProductTypeEnum.AutoLeasing.ToString(), "", user.ClientId, "", status, provider.Key);

            var smsOutput = _smsProvider.SendSmsAsync(smsModel, token).Result;
            if (!smsOutput.IsSuccessStatusCode)
            {
                queueItem.SetError("Failed to send sms");
                queueItem.ErrorCode = 0;
                await _unitOfWork.CompleteAsync(token);
                //return;
            }
        }

        private async Task SendEmail(ApprovementQueue queueItem, FundingResponse FundingResponse, Provider provider, User user, FinalApprovalRequest approvalRequest, string status, CancellationToken token)
        {
            SendEmailInput model = SendEmailInput.Create(approvalRequest.CreateDate.ToString(), MailMethodsEnum.LoanDone, provider.Key,
                                    FundingResponse.QuotationNo, user.Email,
                                    ProductTypeEnum.AutoLeasing.ToString(),
                                    user.Id, user.ClientId, (int)ProductTypeEnum.AutoLeasing, Lang: "En", Status: status);

            var emailRes = _emailSender.SendMailAsync(model, token).Result;
            if (!emailRes.IsSuccessStatusCode)
            {
                queueItem.SetError("Failed to send email");
                queueItem.ErrorCode = 0;
                await _unitOfWork.CompleteAsync(token);
                //return;
            }
        }

        private async Task<FinalApprovalRequestDto> CreateFinalApprovalRequestDto(ApprovementQueue queueItem, Provider provider, InquiryRequest inquiry, FinalApprovalRequest approvalRequest, YakeenAddress clientaddress, CancellationToken token)
        {
            FinalApprovalRequestDto requestModel = new FinalApprovalRequestDto();

            Mapper.MapperObject.Mapper.Map(approvalRequest, requestModel, typeof(FinalApprovalRequest), typeof(FinalApprovalRequestDto));
            Mapper.MapperObject.Mapper.Map(clientaddress, requestModel, typeof(YakeenAddress), typeof(FinalApprovalRequestDto));

            queueItem.ServiceRequest = JsonConvert.SerializeObject(requestModel);
            //add requested attachments by client.
            //var requiredToUploadAttachments = await _unitOfWork.RequestedProviderAttachment.GetAllRequestedFiles((int)provider.Id, inquiry.ExternalId, token);
            //if (requiredToUploadAttachments?.Count > 0)
            //{
            //    requestModel.AttachmentToUploadByClients = new List<FundingRequestAttachment>();
            //    requiredToUploadAttachments.ForEach(item =>
            //    {
            //        requestModel.AttachmentToUploadByClients.Add(new FundingRequestAttachment(item.AttachmentCode, _mediator.Send(new GetFileQuery(item.ActualPath), token).Result, item.ActualFileName));
            //    });
            //}

            return requestModel;
        }

        private async Task<FinalApprovalRequest> AddFinalApprovalRequest(SubmitAlFinalApprovalForDashboardCmd request, ApprovementQueue queueItem, FundingResponse FundingResponse, Provider provider, InquiryRequest inquiry, CancellationToken token)
        {
            FinalApprovalRequest approvalRequest = await _unitOfWork.FinalApprovalRequest.GetFirstOrDefault(
                queueItem.ReferenceId,
                queueItem.ProductTypeId, token);
            if (approvalRequest == null)
            {
                approvalRequest = Mapper.MapperObject.Mapper.Map<FinalApprovalRequest>(inquiry);

                Mapper.MapperObject.Mapper.Map(provider, approvalRequest);
                approvalRequest.ReferenceId = FundingResponse.ReferenceId;
                approvalRequest.Id = 0;
                approvalRequest.ProductTypeId = queueItem.ProductTypeId;

                await _unitOfWork.FinalApprovalRequest.AddAsync(approvalRequest, token);
                await _unitOfWork.CompleteAsync(token);
                Serilog.Log.Information("SubmitFinalApprovalRequest FinalApprovalRequest added");

            }

            return approvalRequest;
        }

        private async Task<(bool isValid, FundingResponse fundingResponse, Provider provider, User user, InquiryRequest inquiry)> DataIsValid(
            SubmitAlFinalApprovalForDashboardCmd request, 
            ApprovementQueue queueItem, 
            FundingResponse FundingResponse, 
            Provider provider, 
            User user, 
            InquiryRequest inquiry, 
            CancellationToken token)
        {
            FundingResponse = await _unitOfWork.FundingResponse.GetFunding(queueItem.ReferenceId, queueItem.ProductTypeId, token);
            if (FundingResponse == null)
            {
                Serilog.Log.Information("SubmitFinalApprovalRequest Funding Response not found");

                queueItem.SetError("Funding Response not found");
                await _unitOfWork.CompleteAsync(token);
                return (false, null, null, null, null);
            }

            provider = await _unitOfWork.Provider.GetById(queueItem.ProviderId, token);
            if (provider == null)
            {
                Serilog.Log.Information("SubmitFinalApprovalRequest provider not found");

                queueItem.SetError("provider not found");
                await _unitOfWork.CompleteAsync(token);
                return (false, null, null, null, null);
            }

            user = await _unitOfWork.User.GetByIdAsync(queueItem.CreateUser, token);
            if (user == null)
            {
                Serilog.Log.Information("SubmitFinalApprovalRequest user not found");

                queueItem.SetError("user not found");
                await _unitOfWork.CompleteAsync(token);
                return (false, null, null, null, null);
            }

            if (provider.ProviderTypeId == (int)ProviderTypeEnum.Integration)
            {
                Serilog.Log.Information("SubmitFinalApprovalRequest provider is not dashboard");
                queueItem.SetError("provider is not dashboard");
                await _unitOfWork.CompleteAsync(token);
                return (false, null, null, null, null);
            }

            inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(queueItem.ExternalId, queueItem.ProductTypeId, token);
            if (inquiry == null)
            {
                Serilog.Log.Information("SubmitFinalApprovalRequest inquiry not found");

                queueItem.SetError("inquiry not found");
                await _unitOfWork.CompleteAsync(token);
                return (false, null, null, null, null);
            }

            return (true, FundingResponse, provider, user, inquiry);
        }

        private async Task LockQueueItem(ApprovementQueue queueItem, bool doLock, CancellationToken token)
        {
            queueItem.IsLocked = doLock;
            await _unitOfWork.CompleteAsync(token);
        }
    }
}
