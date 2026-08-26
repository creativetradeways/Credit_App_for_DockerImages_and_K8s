using MediatR;
using CREDIT.Application.DTO.Dto.Notification.Input;
using CREDIT.Core;
using CREDIT.Core.Dto.Integraion.Approval;
using CREDIT.Core.Dto.Integraion.Email;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Dto.Integraion.SMS;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Funding;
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
using CREDIT.Application.Contract.Commands.AddPersonLContract;
using CREDIT.Integration.Application.Services.Interfaces;
using Elasticsearch.Net;

namespace CREDIT.Application.Contract.Commands.PlFinalApproval.SubmitFinalApprovalForPending
{
    public class SubmitPlFinalApprovalForPendingCmdHandler : IRequestHandler<SubmitPlFinalApprovalForPendingCmd>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUnitOfWorkLog _unitOfWorkLog;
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
        public SubmitPlFinalApprovalForPendingCmdHandler(IUnitOfWork unitOfWork,
             GlobalInfo globalInfo,
             AppSettingsConfiguration settings,
             IUtilities utilities,
             IFundingProviderFactory fundingProviderFactory,
             ISmsNotification smsProvider,
             IEmailNotification emailSender,
             CREDIT.Auth.Core.UnitOfWork.IUnitOfWork authUnitofwork,
             CREDIT.Integration.Core.UnitOfWork.IUnitOfWork intgUnitofwork,
             IYakeenService yakeenService,
             IUnitOfWorkLog unitOfWorkLog,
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
            _unitOfWorkLog = unitOfWorkLog;
            _mediator = mediator;
        }

        public async Task Handle(SubmitPlFinalApprovalForPendingCmd request, CancellationToken token)
        {

            Serilog.Log.Information("SubmitFinalApprovalRequest started");

            var queueItems = await _unitOfWork.ApprovementQueue.GetListOfQueueItemByProvider(request.ProductTypeId, token);

            if (queueItems == null)
            {
                Serilog.Log.Information("SubmitFinalApprovalRequest queueItems == null");

                return;
            }
            foreach (var queueItem in queueItems)
            {
                await DoTheProcess(request, queueItem, token);
            }

        }

        private async Task DoTheProcess(SubmitPlFinalApprovalForPendingCmd request, ApprovementQueue queueItem, CancellationToken token)
        {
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

                //var userIban = await _unitOfWork.UserIban.GetUserIban(inquiry.ExternalId, provider.Id, token);
                //if (userIban == null)
                //{
                //    Serilog.Log.Information("SubmitFinalApprovalRequest user iban not found");
                //    queueItem.SetError("user iban not found");
                //    await _unitOfWork.CompleteAsync(token);
                //    return;
                //}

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

                user.YakeenAddressId = yakeenAddresssOutput?.Result?.personNationalAddressInfo?.Addresses[0]?.Id;

                var clientaddress = await _intgUnitofwork.YakeenAddress.GetByIdAsync(user.YakeenAddressId.Value, token);

                FinalApprovalRequestDto requestModel = await CreateFinalApprovalRequestModelDTO(queueItem, provider, inquiry, approvalRequest, clientaddress, token);
                FinalApprovalResponseDto result = null;

                var fundingProvider = _fundingProviderFactory.Create(provider);
                if (fundingProvider == null)
                {
                    Serilog.Log.Information("SubmitFinalApprovalRequest funding provider not found");
                    queueItem.SetError("funding provider not found");
                    await _unitOfWork.CompleteAsync(token);
                    return;
                }
                result = fundingProvider.GetFinalApprove(requestModel, user.Id, GlobalInfo.Channel, FundingResponse.ExternalId, ProductTypeEnum.PersonalLoan, token);



                queueItem.ServiceResponse = JsonConvert.SerializeObject(result);
                queueItem.ServiceResponseTimeInSeconds = DateTime.Now.Subtract(dateBefore).TotalSeconds;
                await _unitOfWork.CompleteAsync(token);

                if (result == null || result.StatusCode != StatusCodeEnum.Success)
                {
                    Serilog.Log.Information("SubmitFinalApprovalRequest Failed To Send Final Approval");
                    queueItem.SetError("Failed To Send Final Approval");
                    return;
                }

                FinalApprovalResponse response = Mapper.MapperObject.Mapper.Map<FinalApprovalResponse>(result);
                string status = string.Empty;
                await LockQueueItem(queueItem, false, token);
                await AddFinalApprovalResponse(queueItem, FundingResponse, provider, user, inquiry, approvalRequest, result, response, status, token);

                await AddSignedContractsByNafith(response, token);

                await SendSms(queueItem, FundingResponse, provider, user, status, token);
                await SendEmail(request, queueItem, FundingResponse, provider, user, approvalRequest, status, token);
            }
            catch (Exception ex)
            {
                Serilog.Log.Information(ex, "SubmitFinalApprovalRequest");

                queueItem.SetError(ex.ToString());
                queueItem.ErrorCode = 0;
                await _unitOfWork.CompleteAsync(token);
                return;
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

            await _mediator.Send(new AddPersonLContractCommand(
                new SignNafithContractNotificationInPutDto
                {
                    ReferenceId = response.ReferenceId,
                    StatusCode = (int)StatusCodeEnum.Success,
                    StatusDescription = "Status Description",
                    Attachmentfromfinanceprovider = lstAttach
                },
                response.ProductTypeId), token);
        }

        private async Task AddFinalApprovalResponse(ApprovementQueue queueItem, FundingResponse FundingResponse, Provider provider, User user, InquiryRequest inquiry, FinalApprovalRequest approvalRequest, FinalApprovalResponseDto result, FinalApprovalResponse response, string status, CancellationToken token)
        {
            //response = CREDIT.PersonalLoan.Application.Mapper.MapperObject.Mapper.Map<FinalApprovalResponse>(result);
            response.ReferenceId = queueItem.ReferenceId;
            response.CreateUserName = _globalInfo.UserName;
            response.FinalApprovalRequestId = approvalRequest.Id;
            response.CreateDate = DateTime.Now;
            response.CreateUser = queueItem.CreateUser;
            response.CreateUserName = user.UserName;
            response.QuotationNo = result.QuotationNo;
            response.ProductTypeId = queueItem.ProductTypeId;

            status = string.Empty;
            await _unitOfWork.CompleteAsync(token);
            if (response.StatusCode == StatusCodeEnum.Success)
            {
                await AddUserLoan(queueItem, FundingResponse, provider, inquiry, token);

                queueItem.ErrorCode = (int)StatusCodeEnum.Success;
                queueItem.RequestStatus = RequestStatusEnum.Approved.ToString();
                queueItem.SetError("Success");
                await _unitOfWork.CompleteAsync(token);
                status = "Accepted";
            }
            else if (response.StatusCode == StatusCodeEnum.Failure)
            {
                queueItem.ErrorCode = (int)StatusCodeEnum.Failure;
                queueItem.SetError("Failure");
                queueItem.RequestStatus = RequestStatusEnum.Rejected.ToString();
                status = "Rejected";
                await _unitOfWork.CompleteAsync(token);
            }
            response.ProductTypeId = (int)ProductTypeEnum.PersonalLoan;

            await _unitOfWork.FinalApprovalResponse.AddAsync(response, token);
            await _unitOfWork.CompleteAsync(token);
            Serilog.Log.Information("SubmitFinalApprovalRequest FinalApprovalResponse AddAsync");
        }

        private async Task AddUserLoan(ApprovementQueue queueItem, FundingResponse FundingResponse, Provider provider, InquiryRequest inquiry, CancellationToken token)
        {
            UserLoan loan = Mapper.MapperObject.Mapper.Map<UserLoan>(FundingResponse);
            loan.CreateDate = DateTime.Now;
            loan.ProductTypeId = inquiry.ProductTypeId;
            loan.ProviderId = provider.Id;
            loan.ProviderName = provider.Key;
            loan.UserId = queueItem.CreateUser;
            _globalInfo.SetUserId(queueItem.CreateUser);
            loan.Id = 0;
            loan.IsContractSignedByNafith = _settings.Testing.Mode ? true : null;

            var oldLoan = await _unitOfWork.UserLoan.GetLoanByReferenceId(queueItem.ReferenceId, token);
            if ((oldLoan is null))
            {
                Serilog.Log.Information("SubmitFinalApprovalRequest user loan added");
                await _unitOfWork.UserLoan.AddAsync(loan, token);// add onl if not exist.                
            }
            else
                Serilog.Log.Information("SubmitFinalApprovalRequest user loan updated");

            await _unitOfWork.CompleteAsync(token);//update user loan only.
        }

        private async Task SendEmail(SubmitPlFinalApprovalForPendingCmd request, ApprovementQueue queueItem, FundingResponse FundingResponse, Provider provider, User user, FinalApprovalRequest approvalRequest, string status, CancellationToken token)
        {
            SendEmailInput model = SendEmailInput.Create(approvalRequest.CreateDate.ToString(), MailMethodsEnum.LoanDone, provider.Key,
                                    FundingResponse.QuotationNo, user.Email,
                                    ProductTypeEnum.PersonalLoan.ToString(),
                                    user.Id, user.ClientId, request.ProductTypeId, Lang: "En", Status: status);

            var emailRes = await _emailSender.SendMailAsync(model, token);
            if (!emailRes.IsSuccessStatusCode)
            {
                queueItem.SetError("Failed to send sms");
                queueItem.ErrorCode = 0;
                await _unitOfWork.CompleteAsync(token);
                // return;
            }
        }

        private async Task SendSms(ApprovementQueue queueItem, FundingResponse FundingResponse, Provider provider, User user, string status, CancellationToken token)
        {
            var smsModel = SmsRequestDto.Create(
                 Email: user.Email,
                 ProductType: ProductTypeEnum.PersonalLoan.GetHashCode(),
                 QuotationNo: FundingResponse.QuotationNo,
                 SystemUrl: _settings.SystemUrl.ProfileUrl,
                 PhoneNumber: user.PhoneNumber,
                 //MessageBody: "",
                 SmsTemplate: "SMSLoanDone",
                 Otp: "",
                 Provider: "",
                 Method: SMSMethodEnum.LoanDone.ToString(),
                 Module: ProductTypeEnum.PersonalLoan.ToString(),
                 Channel: "",
                 ReferenceId: user.ClientId,
                 LinkToBeShortened: "",
                 Status: status,
                 BankName: provider.Key);
            var smsOutput = await _smsProvider.SendSmsAsync(smsModel, token);
            if (!smsOutput.IsSuccessStatusCode)
            {
                queueItem.SetError("Failed to send sms");
                queueItem.ErrorCode = 0;
                await _unitOfWork.CompleteAsync(token);
                //return;
            }
        }

        private async Task<FinalApprovalRequestDto> CreateFinalApprovalRequestModelDTO(ApprovementQueue queueItem, Provider provider, InquiryRequest inquiry, FinalApprovalRequest approvalRequest, YakeenAddress clientaddress, CancellationToken token)
        {
            FinalApprovalRequestDto requestModel = new FinalApprovalRequestDto();

            Mapper.MapperObject.Mapper.Map(approvalRequest, requestModel, typeof(FinalApprovalRequest), typeof(FinalApprovalRequestDto));
            Mapper.MapperObject.Mapper.Map(clientaddress, requestModel, typeof(YakeenAddress), typeof(FinalApprovalRequestDto));
           // Mapper.MapperObject.Mapper.Map(queueItem.FundingResponse, requestModel.FundingResponse, typeof(FundingResponse), typeof(FundingResponse));

            queueItem.ServiceRequest = JsonConvert.SerializeObject(requestModel);
            //add requested attachments by client.
            //var requiredToUploadAttachments = await _unitOfWork.RequestedProviderAttachment.GetAllRequestedFiles((int)provider.Id, inquiry.ExternalId, token);
            //if (requiredToUploadAttachments?.Count > 0)
            //{
            //    requestModel.AttachmentToUploadByClients = new List<FundingRequestAttachment>();
            //    requiredToUploadAttachments.ForEach(async item =>
            //    {
            //        requestModel.AttachmentToUploadByClients.Add(new FundingRequestAttachment(item.AttachmentCode, await _mediator.Send(new GetFileQuery(item.ActualPath), token), item.ActualFileName));
            //    });
            //}
            requestModel.FundingResponse = queueItem.FundingResponse;
            requestModel.OfferID= queueItem.OfferID;

            return requestModel;
        }

        private async Task<FinalApprovalRequest> AddFinalApprovalRequest(SubmitPlFinalApprovalForPendingCmd request, ApprovementQueue queueItem, FundingResponse FundingResponse, Provider provider, InquiryRequest inquiry, CancellationToken token)
        {
            FinalApprovalRequest approvalRequest = await _unitOfWork.FinalApprovalRequest.GetFirstOrDefault(
                queueItem.ReferenceId,
                queueItem.ProductTypeId, token);
            if (approvalRequest == null)
            {
                approvalRequest = Mapper.MapperObject.Mapper.Map<FinalApprovalRequest>(inquiry);

                //Mapper.MapperObject.Mapper.Map(userIban, approvalRequest);
                Mapper.MapperObject.Mapper.Map(provider, approvalRequest);

                approvalRequest.ReferenceId = FundingResponse.ReferenceId;
                approvalRequest.Id = 0;
                approvalRequest.ProductTypeId = request.ProductTypeId;

                await _unitOfWork.FinalApprovalRequest.AddAsync(approvalRequest, token);
                await _unitOfWork.CompleteAsync(token);
                Serilog.Log.Information("SubmitFinalApprovalRequest FinalApprovalRequest added");

            }

            return approvalRequest;
        }

        private async Task<(bool isValid, FundingResponse fundingResponse, Provider provider, User user, InquiryRequest inquiry)> DataIsValid(
            SubmitPlFinalApprovalForPendingCmd request,
            ApprovementQueue queueItem,
            FundingResponse FundingResponse,
            Provider provider,
            User user,
            InquiryRequest inquiry,
            CancellationToken token)
        {
            FundingResponse = await _unitOfWork.FundingResponse.GetFunding(queueItem.ReferenceId, request.ProductTypeId, token);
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

            if (provider.ProviderTypeId == (int)ProviderTypeEnum.Dashboard)
            {
                Serilog.Log.Information("SubmitFinalApprovalRequest provider is not integration");
                queueItem.SetError("provider is not integration");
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

            inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(queueItem.ExternalId, request.ProductTypeId, token);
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
