using MediatR;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Simah.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using CREDIT.CreditCard.Application.Services.UseCases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.Input;
using System.IO;
using System.Net.Http;
using CREDIT.CreditCard.Application.Services.FileServic.Commands.GetFile;
using CREDIT.Infrastructure.File.UploadFileByte;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;

namespace CREDIT.CreditCard.Application.Services.Funding.Commands.GetFunding
{
    public class GetFundingCommandHandler : IRequestHandler<GetFundingCommand, GetFundingOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IYakeenService _yakeenService;
        private readonly IFundingProviderFactory _fundingProviderFactory;
        private readonly IUtilities _utilities;
        private readonly GlobalInfo _globalInfo;
        private readonly IDakhleeService _dakhleeService;
        
        private readonly ISimahService _simahService;
        private readonly IMediator _mediator;


        public GetFundingCommandHandler(
            IUnitOfWork unitOfWork,
            IYakeenService yakeenService,
            IFundingProviderFactory fundingProviderFactory,
            IUtilities utilities,
            GlobalInfo globalInfo,
            IDakhleeService dakhleeService,
            ISimahService simahService ,
            IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _yakeenService = yakeenService;
            _fundingProviderFactory = fundingProviderFactory;
            _utilities = utilities;
            _globalInfo = globalInfo;
            _dakhleeService = dakhleeService;
            
            _simahService = simahService;
            _mediator = mediator;
        }
        public async Task<GetFundingOutputDto> Handle(GetFundingCommand request, CancellationToken token)
        {
            var output = new GetFundingOutputDto();
            User user = await _unitOfWork.User.GetFirstOrDefault(request.input.ClientId, token);
            if (user is null)
                throw new AppException(ExceptionEnum.UserNotFound);

            var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.input.ExternalId, request.input.ClientId, Constants.ProductTypeId, token);
            if (inquiry == null)
                throw new AppException(ExceptionEnum.InquiryNotFound);

            var provider = await _unitOfWork.Provider.GetById(request.input.ProviderId, token);
            if (provider == null)
                throw new AppException(ExceptionEnum.ProviderNotFound);

            if (provider.ProviderTypeId == (int)ProviderTypeEnum.Integration)
            {
                var fundingProvider = _fundingProviderFactory.Create(provider);
                if (fundingProvider == null)
                    throw new AppException(ExceptionEnum.ProviderNotFound);

                string referenceId;
                FundingRequestDto requestModel;
                FillFundingRequestDto(inquiry, out referenceId, out requestModel);

                SimahClient simahClient = await GetSimahDetails(user, inquiry, token);
                BaseOutput<DakhleeClient> dakhleeoutput = await GetDakhleeDetails(user, inquiry, requestModel, simahClient, token);

                FundingRequest fundingRequest = await SaveFundingRequest(request.input, inquiry, Constants.ProductTypeId, simahClient.Id, dakhleeoutput.Result.Id, token);

                //await FillFundingRequestAttachments(inquiry, provider, requestModel, token);

                FundingResponseDto result = await fundingProvider.GetFunding(requestModel, user?.Id, GlobalInfo.Channel, request.input.ExternalId, ProductTypeEnum.CreditCard, token);
                if (result == null || result.StatusCode != StatusCodeEnum.Success)
                {
                    output.StatusCode = StatusCodeEnum.Failure;
                    return output;
                }

                FundingResponse fundingResponse = await CreateFundingResponse(provider, fundingRequest, referenceId, result, token);

                return await PrepareOutput(provider, referenceId, fundingResponse, token);
            }
            return null;
        }

        private async Task<FundingRequest> SaveFundingRequest(GetFundingInputDto input, InquiryRequest inquiry, int productId, long simahClientId, long dakhleeId, CancellationToken token)
        {
            var fundingRequest = await _unitOfWork.FundingRequest.GetFirstOrDefault(input.ExternalId, input.ClientId, productId, token);
            if (fundingRequest == null)
            {
                fundingRequest = CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map<FundingRequest>(input);
                fundingRequest.SetCreditCardData(productId, inquiry.Id, _globalInfo.UserId, _globalInfo.UserName, false);

                await _unitOfWork.FundingRequest.AddAsync(fundingRequest, token);
            }
            else
            {
                fundingRequest.SimahClientId = simahClientId;
                fundingRequest.DakhleeId = dakhleeId;
            }

            await _unitOfWork.CompleteAsync(token);
            if (fundingRequest.Id < 1)
            {
                throw new AppException(ExceptionEnum.RecordUpdateFailed);
            }

            return fundingRequest;
        }

        private void FillFundingRequestDto(InquiryRequest inquiry, out string referenceId, out FundingRequestDto requestModel)
        {
            referenceId = _utilities.GetNewReferenceId();
            requestModel = CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map<FundingRequestDto>(inquiry);
            requestModel.ReferenceId = referenceId;
            requestModel.ClientSalary = new ClientSalary();
        }

        private async Task<BaseOutput<DakhleeClient>> GetDakhleeDetails(User user, InquiryRequest inquiry, FundingRequestDto requestModel, SimahClient simahClient, CancellationToken token)
        {
            // Use IsGovernment from Simah employer data, fallback to inquiry.JobSector if Simah doesn't have it
            bool isGovernment = simahClient?.IsGovernment ?? inquiry.JobSector?.IsGovernment ?? false;

            var dakhleeReqMdl = new Integration.Core.Dto.Integeration.Dakhlee.Input.DakhleeInputDTO
            {
                Nin = _globalInfo.ClientId,
                BirthDate = inquiry.ClientDateOfBirth,
                UserId = _globalInfo.UserId,
                IsGovernment = isGovernment
            };
            var dakhleeoutput = await _dakhleeService.GetDakhlee(dakhleeReqMdl, token);

            DakhleeClient dakhleeEntity = dakhleeoutput.Result;
            user.DakhleeClientId = (int)dakhleeEntity.Id;
            await _unitOfWork.CompleteAsync(token);

            CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map(dakhleeEntity, requestModel.ClientSalary, typeof(DakhleeClient), typeof(ClientSalary));
            return dakhleeoutput;
        }

        private async Task<SimahClient> GetSimahDetails(User user, InquiryRequest inquiry, CancellationToken token)
        {
            SimahClient SimahReport = null;

            var simahinput = new SimahInputDTO()
            {
                ClientDOB = inquiry?.ClientDateOfBirth,
                ClientId = inquiry?.ClientId,
                TotalMonthlyIncome = inquiry?.BasicMonthlySalary,
                UserId = _globalInfo.UserId,
                Amount = inquiry?.LoanAmount ?? 0,
                ProductType = 8 // CRC - Credit Card
            };
            var SimahNewEntity = await _simahService.GetClientSimahReport(simahinput, token);
            if (SimahNewEntity != null)
            {
                SimahReport = SimahNewEntity?.Result;
                user.SimahReportId = (int)SimahNewEntity?.Result?.Id;
                await _unitOfWork.CompleteAsync(token);
            }

            if (SimahReport is null)
                throw new AppException(ExceptionEnum.SimahReportNotFound);

            return SimahReport;
        }

        //private async Task FillFundingRequestAttachments(InquiryRequest inquiry, Provider provider, FundingRequestDto requestModel, CancellationToken token)
        //{
        //    var requiredToUploadAttachments = await _unitOfWork.RequestedProviderAttachment.GetAllRequestedFiles((int)provider.Id, inquiry.ExternalId, token);
        //    if (requiredToUploadAttachments?.Count > 0)
        //    {
        //        requestModel.AttachmentToUploadByClient = new List<AttachmentDto>();

        //        requiredToUploadAttachments.ForEach(item =>
        //        {
        //            requestModel.AttachmentToUploadByClient.Add(new AttachmentDto()
        //            {
        //                AttachmentCode = item.AttachmentCode.GetHashCode(),
        //                AttachmentFile = _mediator.Send(new GetFileQuery(item.ActualPath), token).Result ,
        //                AttachmentNameEn = item.ActualFileName
        //            });

        //        });
        //    }
        //}

        private async Task<FundingResponse> CreateFundingResponse(Provider provider, FundingRequest fundingRequest, string referenceId, FundingResponseDto result, CancellationToken token)
        {
            var fundingResponse = CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map<FundingResponse>(result);
            fundingResponse.ReferenceId = referenceId;
            fundingResponse.ProviderId = provider.Id;
            fundingResponse.ProviderName = provider.Key;
            fundingResponse.FundingRequestId = fundingRequest.Id;
            fundingResponse.ExternalId = fundingRequest.ExternalId;
            fundingResponse.CreateUser = _globalInfo.UserId;
            fundingResponse.CreateUserName = _globalInfo.UserName;
            fundingResponse.CreateDate = DateTime.Now;
            fundingResponse.ProductTypeId = Constants.ProductTypeId; ;
            fundingResponse.CreditCardsProductTypeId = _unitOfWork.CreditCardsProduct.GetAllAsync(token).Result.FirstOrDefault(x => x.Code == result.CreditCardType).Id;

            var feesTypes = await _unitOfWork.FeesType.GetAllAsync(token);
            int i = 0;
            foreach (var item in result.CreditCardFees)
            {
                fundingResponse.CreditCardFees.ToList()[i].FeesTypeId = feesTypes.Where(f => f.Code == item.FeesCode).FirstOrDefault().Id;
                i++;
            }

            //AddAttachmentfromfinanceprovider(result, fundingResponse);
            //requested files to upload from client, but provider will send to naqdi files codes which provider needs.
             // AddAttachmentToUploadByClient(result, fundingResponse);

            await SaveFundingResponse(fundingResponse, token);
            if (fundingResponse.Id < 1)
                throw new AppException(ExceptionEnum.FailedToSavefundingResponse);

            return fundingResponse;
        }

        private async Task<GetFundingOutputDto> PrepareOutput(Provider provider, string referenceId, FundingResponse fundingResponse, CancellationToken token)
        {
            GetFundingOutputDto output = CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map<GetFundingOutputDto>(fundingResponse);
            var fees = await _unitOfWork.FeesType.GetAllAsync(token);
            output.CreditCardFees = output.CreditCardFees.Select(f =>
            {
                f.FeesNameAr = fees.FirstOrDefault(x => x.Id == f.FeesTypeId).NameAr;
                f.FeesNameEn = fees.FirstOrDefault(x => x.Id == f.FeesTypeId).NameEn;
                return f;
            }).ToList();

            output.ReferenceId = referenceId;
            output.Key = provider.Key;
            return output;
        }

        private async Task SaveFundingResponse(FundingResponse fundingResponse, CancellationToken token)
        {
            await _unitOfWork.FundingResponse.AddAsync(fundingResponse, token);
            await _unitOfWork.CompleteAsync(token);
        }

        private void AddAttachmentfromfinanceprovider(FundingResponseDto result, FundingResponse fundingResponse)
        {
            fundingResponse.Attachmentfromfinanceprovider = new List<FundingResponseAttachment>();
            if (result?.Attachmentfromfinanceprovider != null)
            {
                foreach (var item in result?.Attachmentfromfinanceprovider)
                {
                    var attach = new FundingResponseAttachment
                    {
                        AttachmentCode = item.AttachmentCode,
                        CreateUser = _globalInfo.UserId,
                        CreateDate = DateTime.Now,
                        AttachmentType = FromAttachmentTypeEnum.FromProvider
                    };
                    attach.AttachmentName = UploadfundingResponseFile(item);
                    if (string.IsNullOrEmpty(attach.AttachmentName))
                    {
                        throw new AppException(ExceptionEnum.FailedToSavefundingResponse);
                    }
                    fundingResponse.Attachmentfromfinanceprovider.Add(attach);
                }
            }
        }

        private void AddAttachmentToUploadByClient(FundingResponseDto result, FundingResponse fundingResponse)
        {
            if (fundingResponse?.AttachmentToUploadByClient?.Count > 0)
            {
                fundingResponse.AttachmentToUploadByClient = new List<RequestedProviderAttachment>();
                foreach (var item in result.AttachmentToUploadByClient)
                {
                    var attach = RequestedProviderAttachment.Create(Convert.ToInt32(fundingResponse.ProviderId), item.AttachmentCode.Value, _globalInfo.UserId,
                        item.AttachmentNameAr, item.AttachmentNameEn, fundingResponse?.ExternalId, fundingResponse?.ReferenceId);

                    fundingResponse.AttachmentToUploadByClient.Add(attach);
                }
            }
        }

        private string UploadfundingResponseFile(AttachmentDto item)
        {
            if (item.AttachmentFile == null && item.AttachmentFileName != null)
            {
                using (MemoryStream ms = new MemoryStream())
                using (HttpClient client = new HttpClient())
                {
                    client.GetStreamAsync(item.AttachmentFileName).Result.CopyTo(ms);
                    item.AttachmentFile = ms.ToArray();
                }
            }
            if (item.AttachmentFile == null)
                return null;

            var attachName = _mediator.Send(new UploadFileByteCommand(item.AttachmentFile, item.AttachmentNameEn)).Result;
            return attachName;
        }

    }
}
