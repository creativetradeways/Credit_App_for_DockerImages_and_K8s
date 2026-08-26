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
using System.IO;
using System.Net.Http;
using CREDIT.Infrastructure.File.UploadFileByte;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;

namespace CREDIT.CreditCard.Application.Services.Funding.Commands.GetFunding
{
    public class GetInitialFundingCommandHandler : IRequestHandler<GetInitialFundingCommand, GetInitialFundingOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IYakeenService _yakeenService;
        private readonly IFundingProviderFactory _fundingProviderFactory;
        private readonly IUtilities _utilities;
        private readonly GlobalInfo _globalInfo;
        private readonly IDakhleeService _dakhleeService;
        
        private readonly ISimahService _simahService;
        private readonly IMediator _mediator;


        public GetInitialFundingCommandHandler(
            IUnitOfWork unitOfWork,
            IYakeenService yakeenService,
            IFundingProviderFactory fundingProviderFactory,
            IUtilities utilities,
            GlobalInfo globalInfo,
            IDakhleeService dakhleeService,
            ISimahService simahService,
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
        public async Task<GetInitialFundingOutputDto> Handle(GetInitialFundingCommand request, CancellationToken token)
        {
            var output = new GetInitialFundingOutputDto();
            User user = await _unitOfWork.User.GetFirstOrDefault(request.input.ClientId, token);

            var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.input.ExternalId, request.input.ClientId, Constants.ProductTypeId, token);
            if (inquiry == null)
                throw new AppException(ExceptionEnum.InquiryNotFound);

            var provider = await _unitOfWork.Provider.GetById(request.input.ProviderId.Value, token);
            if (provider == null)
                throw new AppException(ExceptionEnum.ProviderNotFound);

            if (provider.ProviderTypeId == (int)ProviderTypeEnum.Integration)
            {
                var fundingProvider = _fundingProviderFactory.Create(provider);
                if (fundingProvider == null)
                    throw new AppException(ExceptionEnum.ProviderNotFound);

                //_unitOfWork.BeginTran();
                FundingRequest fundingRequest = await SaveFundingRequest(request.input, inquiry, Constants.ProductTypeId, token);

                string referenceId = _utilities.GetNewReferenceId();
                InitialFundingRequestDto requestModel = await FillInitialFundingRequestDto(request.input, user, inquiry, referenceId, token);

                InitialFundingResponseDto result = fundingProvider.GetInitialFunding(requestModel, user?.Id, GlobalInfo.Channel, request.input.ExternalId, ProductTypeEnum.CreditCard, token);
                if (result == null || result.StatusCode != StatusCodeEnum.Success)
                {
                    output.StatusCode = StatusCodeEnum.Failure;
                    return output;
                }
                FundingResponse fundingResponse = await SaveFundingResponse(request.input, provider, fundingRequest, referenceId, result, token);

                return await PrepareInitialOutput(provider, referenceId, fundingResponse, token);
            }
            return null;
        }

        private async Task<FundingRequest> SaveFundingRequest(GetInitialFundingInputDto input, InquiryRequest inquiry, int productId , CancellationToken token)
        {
            var fundingRequest = await _unitOfWork.FundingRequest.GetFirstOrDefault(input.ExternalId, input.ClientId, productId, token);
            if (fundingRequest == null)
            {
                fundingRequest = CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map<FundingRequest>(input);
                fundingRequest.SetCreditCardData(productId, inquiry.Id, _globalInfo.UserId, _globalInfo.UserName, true);

                await _unitOfWork.FundingRequest.AddAsync(fundingRequest , token);
                await _unitOfWork.CompleteAsync(token);
                if (fundingRequest.Id < 1)
                {
                    throw new AppException(ExceptionEnum.RecordUpdateFailed);
                }
            }

            return fundingRequest;
        }

        private async Task<InitialFundingRequestDto> FillInitialFundingRequestDto(GetInitialFundingInputDto input, User user, InquiryRequest inquiry, string referenceId, CancellationToken token)
        {
            InitialFundingRequestDto requestModel = CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map<InitialFundingRequestDto>(inquiry);
            requestModel.ReferenceId = referenceId;


            InitialFundingRequest initialRequest = CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map<InitialFundingRequest>(requestModel);
            initialRequest.ExternalId = input.ExternalId;
            initialRequest.InquiryRequestId = inquiry.Id;
            initialRequest.InquiryRequestId = inquiry.Id;
            initialRequest.ProductTypeId = inquiry.ProductTypeId;

            await _unitOfWork.InitialFundingRequest.AddAsync(initialRequest, token);
            await _unitOfWork.CompleteAsync(token);
            return requestModel;
        }

        private async Task<FundingResponse> SaveFundingResponse(GetInitialFundingInputDto input, Provider provider, FundingRequest fundingRequest, string referenceId, InitialFundingResponseDto result, CancellationToken token)
        {
            var fundingResponse = CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map<FundingResponse>(result);
            fundingResponse.ReferenceId = referenceId;
            fundingResponse.ProviderId = provider.Id;
            fundingResponse.ProviderName = provider.Key;
            fundingResponse.FundingRequestId = fundingRequest.Id;
            fundingResponse.ExternalId = input.ExternalId;
            fundingResponse.CreateUserName = _globalInfo.UserName;
            fundingResponse.ProductTypeId = Constants.ProductTypeId;
            fundingResponse.CreditCardsProductTypeId = _unitOfWork.CreditCardsProduct.GetAllAsync(token).Result.FirstOrDefault(x => x.Code == result.CreditCardType).Id;

            int i = 0;
            var feesTypes = await _unitOfWork.FeesType.GetAllAsync(token);
            foreach (var item in result.CreditCardFees)
            {
                fundingResponse.CreditCardFees.ToList()[i].FeesTypeId = feesTypes.Where(f => f.Code == item.FeesCode).FirstOrDefault().Id;
                i++;
            }

            //files which provider will give to naqdi
            //if (result?.Attachmentfromfinanceprovider?.Count > 0)
            //{
            //    fundingResponse.Attachmentfromfinanceprovider = new List<FundingResponseAttachment>();
            //    foreach (var item in result.Attachmentfromfinanceprovider)
            //    {
            //        var attach = new FundingResponseAttachment
            //        {
            //            AttachmentCode = item.AttachmentCode,
            //            CreateUser = _globalInfo.UserId,
            //            CreateDate = DateTime.Now,
            //            AttachmentType = FromAttachmentTypeEnum.FromClient,

            //        };
            //        attach.AttachmentName = "test.pdf";//todo: commented till we run staging env UploadfundingResponseFile(item);
            //        if (string.IsNullOrEmpty(attach.AttachmentName))
            //        {
            //            throw new AppException(ExceptionEnum.FailedToSavefundingResponse);
            //        }
            //        fundingResponse.Attachmentfromfinanceprovider.Add(attach);
            //    }
            //}
            ////requested files to upload from client, but provider will send to naqdi files codes which provider needs.
            //if (result?.AttachmentToUploadByClient?.Count > 0)
            //{
            //    fundingResponse.AttachmentToUploadByClient = new List<RequestedProviderAttachment>();
            //    foreach (var item in result.AttachmentToUploadByClient)
            //    {
            //        var attach = RequestedProviderAttachment.Create((int)provider.Id, item.AttachmentCode.Value, _globalInfo.UserId,
            //            item.AttachmentNameAr, item.AttachmentNameEn, fundingResponse?.ExternalId, fundingResponse?.ReferenceId);

            //        fundingResponse.AttachmentToUploadByClient.Add(attach);
            //    }
            //}

            await _unitOfWork.FundingResponse.AddAsync(fundingResponse, token);
            await _unitOfWork.CompleteAsync(token);
            return fundingResponse;
        }

        private async Task<GetInitialFundingOutputDto> PrepareInitialOutput(Provider provider, string referenceId, FundingResponse fundingResponse, CancellationToken token)
        {
            GetInitialFundingOutputDto output = CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map<GetInitialFundingOutputDto>(fundingResponse);
            var fees = await _unitOfWork.FeesType.GetAllAsync(token);
            output.CreditCardFees = output.CreditCardFees.Select(f =>
            {
                f.FeesNameAr = fees.FirstOrDefault(x => x.Id == f.FeesTypeId).NameAr;
                f.FeesNameEn = fees.FirstOrDefault(x => x.Id == f.FeesTypeId).NameEn;
                return f;
            }).ToList();

            output.ReferenceId = referenceId; //for testing only 
            output.Key = provider.Key;
            //_unitOfWork.CommitTran();
            return output;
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
