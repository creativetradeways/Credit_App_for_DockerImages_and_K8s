using CREDIT.Application.Calculators.CreditAssessment.Queries.CheckInitialUserElegibilityForProvider;
using CREDIT.Application.Calculators;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Application.DTO.Dto.Providers.Output;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Integration.Application.Services.Interfaces;
using MediatR;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Threading;
using System;
using CREDIT.Core.UnitOfWork;
using CREDIT.Core.Helpers;
using CREDIT.Core.Global;
using CREDIT.Core;
using System.Linq;
using CREDIT.PropertyLoan.Application.Services.FileService.Commands.GetFile;
using System.Net.Http;
using CREDIT.Infrastructure.File.UploadFileByte;
using CREDIT.Core.Dto.Integraion.Akar;
using CREDIT.Core.Dto.Integraion.Wathq;
using CREDIT.Core.Entities.Property;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore;
using Nest;
using CREDIT.Core.Entities.Lookups;
using Serilog;
using Microsoft.AspNetCore.Http;
using CREDIT.Infrastructure.Resources;

namespace CREDIT.PropertyLoan.Application.Services.Funding.Commands.GetAllInitialFundings
{
	public class GetAllInitialFundingCommandHandler : IRequestHandler<GetAllInitialFundingCommand>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IYakeenService _yakeenService;
		private readonly IFundingProviderFactory _fundingProviderFactory;
		private readonly IUtilities _utilities;
		private readonly GlobalInfo _globalInfo;
		private readonly IDakhleeService _dakhleeService;
		private readonly ISimahService _simahService;
		private readonly AppSettingsConfiguration _settings;
		private readonly IMediator _mediator;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private static readonly SemaphoreSlim _dbLock = new(1, 1);
        public GetAllInitialFundingCommandHandler(
            IUnitOfWork unitOfWork,
            IYakeenService yakeenService,
            IFundingProviderFactory fundingProviderFactory,
            IUtilities utilities,
            GlobalInfo globalInfo,
            IDakhleeService dakhleeService,
            ISimahService simahService,
            AppSettingsConfiguration settings,
            IMediator mediator,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _yakeenService = yakeenService;
            _fundingProviderFactory = fundingProviderFactory;
            _utilities = utilities;
            _globalInfo = globalInfo;
            _dakhleeService = dakhleeService;
            _simahService = simahService;
            _settings = settings;
            _mediator = mediator;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task Handle(GetAllInitialFundingCommand request, CancellationToken token)
		{
            Log.Information("request:" + JsonConvert.SerializeObject(request));

            var output = new List<GetAllInitialFundingOutputDto>();
			User user = await _unitOfWork.User.GetFirstOrDefault(request.input.ClientId, token);
			if (user is null)
				throw new AppException(ExceptionEnum.UserNotFound);

			var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.input.ExternalId, request.input.ClientId, Constants.ProductTypeId, token);
			if (inquiry == null)
				throw new AppException(ExceptionEnum.InquiryNotFound);

			List<Provider> providers = await _unitOfWork.Provider.GetAllAsync(token);
			providers = providers.Where(x => x.IsDeleted == false && x.IsActive).ToList();
            var tasks = providers.Select(provider => GetQuotation(request, user, inquiry, provider, token)).ToList();
            bool hasValidQuotation = false;
            while (tasks.Any())
            {
                var completedTask = await Task.WhenAny(tasks);
                tasks.Remove(completedTask);
                var result = await completedTask;

                if (result == null || result.statusCode == StatusCodeEnum.Failure || result.amountFinancing <= 0 || result.providerId <= 0)
                    continue;
                hasValidQuotation = true;

                await _httpContextAccessor.HttpContext.Response.WriteAsync($"data: ");
                await System.Text.Json.JsonSerializer.SerializeAsync(_httpContextAccessor.HttpContext.Response.Body, result);
                await _httpContextAccessor.HttpContext.Response.WriteAsync($"\n\n");
                await _httpContextAccessor.HttpContext.Response.Body.FlushAsync();
            }

            if (!hasValidQuotation)
            {
                var errorResponse = new
                {
                    //statusCode = StatusCodeEnum.Failure,
                    //message = "No quotations available."

                    errorMsg = ResourcesHepler.GetMessage("NoOfferAgainstCreditAssessment"),
                    // "No Offers Available\r\nNo financing offers match your request.",
                    errorNo = 12
                }
            ;

                await _httpContextAccessor.HttpContext.Response.WriteAsync("data: ");
                await System.Text.Json.JsonSerializer.SerializeAsync(
                    _httpContextAccessor.HttpContext.Response.Body,
                    errorResponse);

                await _httpContextAccessor.HttpContext.Response.WriteAsync("\n\n");
                await _httpContextAccessor.HttpContext.Response.Body.FlushAsync();
            }
            await _httpContextAccessor.HttpContext.Response.CompleteAsync();
        }

        private async Task<GetAllInitialFundingOutputDto> GetQuotation(GetAllInitialFundingCommand request, User user, InquiryRequest inquiry, Provider provider, CancellationToken token)
        {
            try
            {
                await _dbLock.WaitAsync(token);
                var output = new GetAllInitialFundingOutputDto();

                //_unitOfWork.BeginTran();
                FundingRequest fundingRequest = await SaveFundingRequestEntity(request.input, inquiry, Constants.ProductTypeId, token);

                string referenceId = _utilities.GetNewReferenceId();

                InitialFundingRequestDto requestModel = FillInitialFundingRequestDto(request.input, inquiry, referenceId, out requestModel, token);
                requestModel.ReferenceId = referenceId;

                await SaveInitialFundingRequest(request.input, inquiry, referenceId, token);

                InitialFundingResponseDto result = null;
                if (provider.ProviderTypeId == (int)ProviderTypeEnum.Integration)
                {
                    var fundingProvider = _fundingProviderFactory.Create(provider);
                    if (fundingProvider == null)
                    {
                        output.key = provider.Key;
                        output.statusCode = StatusCodeEnum.Failure;
                        return output;
                        //throw new AppException(ExceptionEnum.ProviderNotFound);
                    }

                    result = fundingProvider.GetInitialFunding(requestModel, user?.Id, GlobalInfo.Channel, request.input.ExternalId, ProductTypeEnum.PropertyLoan, token);
                    if (result == null || result.StatusCode != StatusCodeEnum.Success)
                    {
                        output.key = provider.Key;
                        output.referenceId = referenceId;
                        output.statusCode = StatusCodeEnum.Failure;
                        return output;
                    }

                    output = PrepareOutput4IntegrationProvider(provider, referenceId, result);
                }
                else if (provider.ProviderTypeId == (int)ProviderTypeEnum.Dashboard)
                {
                    List<CreditAssessmentProvidersOutputDto> lst_matchedCreditAssessments =
                        await _mediator.Send(new CheckInitialUserElegibilityForProviderQuery(
                            provider.Id, user.Id, inquiry.ProductTypeId, inquiry.ExternalId, fundingRequest.Id), token);

                    //if (lst_matchedCreditAssessments == null || lst_matchedCreditAssessments.Count < 1)
                   // if (lst_matchedCreditAssessments == null || lst_matchedCreditAssessments.Count < 1 || lst_matchedCreditAssessments.Any(item => item.IsEligible == false))
                    if (lst_matchedCreditAssessments == null || lst_matchedCreditAssessments.Count < 1 || !lst_matchedCreditAssessments.Any(item => item.IsEligible == true))
                    {
                        output.referenceId = referenceId;
                        output.statusCode = StatusCodeEnum.Failure;
                        //throw new AppException(ExceptionEnum.CreditAssessmentFailed);
                        return output;
                    }

                    // var calculatorSettings = await _unitOfWork.CalculatorSettings.GetByProviderIdByJobSectorId(provider.Id, (long)(inquiry.JobSectorCode ?? 0), token);
                    var calculatorSettings = await _unitOfWork.CalculatorSettings.GetCalculatorSettingsRecordByAllFactors(provider.Id, (long)inquiry.JobSectorCode, inquiry.BasicMonthlySalary + inquiry.HousingAllowance + inquiry.TransportationAllowance + inquiry.OtherAllowance , user.ClientTypeId, (long?)inquiry.MilitaryRankCode, token);
                    decimal flatRate = calculatorSettings?.Ml_FlatRate ?? 0;

                    result = ProvidersCalc.DashboardProviderSelectionForInitialFunding(inquiry, provider, result, flatRate);
                    output = PrepareOutput4DashboardProvider(inquiry, provider, referenceId, result);
                }

                await SaveInitialFundingResponse(request.input, provider, fundingRequest, referenceId, result, Constants.ProductTypeId, token);
                return output;

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return null;
            }
            finally
            {
                _dbLock.Release();
            }
        }

        private GetAllInitialFundingOutputDto PrepareOutput4DashboardProvider(InquiryRequest inquiry, Provider provider, string referenceId,
			InitialFundingResponseDto result)
		{
			GetAllInitialFundingOutputDto output = Mapper.MapperObject.Mapper.Map<GetAllInitialFundingOutputDto>(result);
			output.referenceId = referenceId; //for testing only 
			output.amountFinancing = result.AmountFinancing;
			output.maxLimitOfFinancing = result.MaxLimitOfFinancing;
			output.monthlyPayment = result.MonthlyPayment;
			output.loanStartDate = result.LoanStartDate;
			output.loanEndDate = result.LoanEndDate;
			output.key = provider.Key;
			output.quotationNo = result.QuotationNo;
			output.statusCode = StatusCodeEnum.Success;

			output.provider = Mapper.MapperObject.Mapper.Map<GetProviderListOutputSmallDto>(provider);
			output.providerId = provider.Id;
            output.isInitialOffer = true;

            return output;
		}

		private async Task<FundingRequest> SaveFundingRequestEntity(GetInitialFundingInputDto input, InquiryRequest inquiry, int ProductTypeId, CancellationToken token)
		{
			var fundingRequest = await _unitOfWork.FundingRequest.GetFirstOrDefault(input.ExternalId, input.ClientId, ProductTypeId, token);
			if (fundingRequest == null)
			{
				fundingRequest = Mapper.MapperObject.Mapper.Map<FundingRequest>(input);
				fundingRequest.SetPropertyData(ProductTypeId, inquiry.Id, input.AqarId, _globalInfo.UserId, _globalInfo.UserName, true);
                fundingRequest.IsInititalRequest = true;

                await _unitOfWork.FundingRequest.AddAsync(fundingRequest, token);
				await _unitOfWork.CompleteAsync(token);
				if (fundingRequest.Id < 1)
				{
					throw new AppException(ExceptionEnum.RecordUpdateFailed);
				}
			}

			return fundingRequest;
		}

		private InitialFundingRequestDto FillInitialFundingRequestDto(GetInitialFundingInputDto input, InquiryRequest inquiry,string referenceId, out InitialFundingRequestDto requestModel, CancellationToken token)
		{
			requestModel = Mapper.MapperObject.Mapper.Map<InitialFundingRequestDto>(inquiry);
			requestModel.ReferenceId = referenceId;

			if (input.AqarId.HasValue)
			{
				AqarDetail aqarDetail = _unitOfWork.AqarDetail.Find(x => x.Id == input.AqarId.Value, token)
					.Include(x => x.ContentsOFProperty)
					.Include(x => x.AdditionalInformation)
					.Include(x => x.FeaturesAndAmenities)
					.Include(x => x.LocationandNearby).FirstOrDefault();

				AqarDetailDto dto = Mapper.MapperObject.Mapper.Map<AqarDetailDto>(aqarDetail);
				requestModel.ContentsOfProperty = dto.ContentsOFProperty;
				requestModel.AdditionalInformation = dto.AdditionalInformation;
				requestModel.FeaturesAndAmenities = dto.FeaturesAndAmenities;
				requestModel.LocationAndNearby = dto.LocationandNearby;
				requestModel.FixturesAndFittings = dto.FixturesandFittings;
				requestModel.PropertyFile = dto.PropertyFile;
				requestModel.PropertyPicture = dto.PropertyPicture;
			}
			else
			{
				var watheqDetails = _unitOfWork.WatheqDetail.Find(x => x.SaqNo == inquiry.SAQNo, token)
					.Include(x => x.DeedDetails)
					.Include(x => x.CourtDetails)
					.Include(x => x.DeedInfo)
					.Include(x => x.OwnerDetails)
					.Include(x => x.DeedLimitsDetails)
					.Include(x => x.RealEstateDetails)
					.FirstOrDefault();

				WatheqResponseDto dto = Mapper.MapperObject.Mapper.Map<WatheqResponseDto>(watheqDetails);
				requestModel.RealEstateDeedDetials = JsonConvert.SerializeObject(dto);
			}

			requestModel.OwnerMobileNumber = inquiry.OwnerPhoneNo;
			return requestModel;
		}

		private async Task SaveInitialFundingRequest(GetInitialFundingInputDto input, InquiryRequest inquiry, string referenceId, CancellationToken token)
		{
            InitialFundingRequest initialRequest = new InitialFundingRequest();
            initialRequest.ExternalId = input.ExternalId;
			initialRequest.InquiryRequestId = inquiry.Id;
			initialRequest.ProductTypeId = inquiry.ProductTypeId;
			initialRequest.ReferenceId = referenceId;
			initialRequest.UserId = _globalInfo.UserId;

            await _unitOfWork.InitialFundingRequest.AddAsync(initialRequest, token);
			await _unitOfWork.CompleteAsync(token);
		}

		private async Task<FundingResponse> SaveInitialFundingResponse(GetInitialFundingInputDto input, Provider provider, FundingRequest fundingRequest, string referenceId, InitialFundingResponseDto result, int ProductTypeId, CancellationToken token)
		{
			var fundingResponse = Mapper.MapperObject.Mapper.Map<FundingResponse>(result);
			fundingResponse.ReferenceId = referenceId;
			fundingResponse.ProviderId = provider.Id;
			fundingResponse.ProviderName = provider.Key;
			fundingResponse.FundingRequestId = fundingRequest.Id;
			fundingResponse.ExternalId = input.ExternalId;
			fundingResponse.CreateUserName = _globalInfo.UserName;
			fundingResponse.CreateDate = DateTime.Now;
			fundingResponse.CreateUser = _globalInfo.UserId;
			fundingResponse.ProductTypeId = ProductTypeId;
            fundingResponse.IsInititalFunding = true;

            //files which provider will give to naqdi
            //if (fundingResponse?.Attachmentfromfinanceprovider?.Count > 0)
            //{
            //    fundingResponse.Attachmentfromfinanceprovider = new List<FundingResponseAttachment>();
            //    foreach (var item in result.Attachmentfromfinanceprovider)
            //    {
            //        var attach = new FundingResponseAttachment
            //        {
            //            AttachmentName = item.AttachmentNameEn,
            //            AttachmentCode = item.AttachmentCode,
            //            CreateUser = _globalInfo.UserId,
            //            CreateDate = DateTime.Now,
            //            AttachmentType = FromAttachmentTypeEnum.FromClient
            //        };
            //        //attach.AttachmentName = UploadfundingResponseFile(item);
            //        //todo: commented till we run the staging
            //        if (string.IsNullOrEmpty(attach.AttachmentName))
            //            throw new AppException(ExceptionEnum.FailedToSavefundingResponse);
            //        fundingResponse.Attachmentfromfinanceprovider.Add(attach);
            //    }
            //}
            //requested files to upload from client, but provider will send to naqdi files codes which provider needs.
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

		private GetAllInitialFundingOutputDto PrepareOutput4IntegrationProvider(Provider provider, string referenceId, InitialFundingResponseDto result)
		{
			GetAllInitialFundingOutputDto output = Mapper.MapperObject.Mapper.Map<GetAllInitialFundingOutputDto>(result);
			output.referenceId = referenceId; //for testing only 
			//output.amountFinancing = inquiry.LoanAmount;
			//output.maxLimitOfFinancing = inquiry.BasicMonthlySalary * 17;
			//output.monthlyPayment = Math.Ceiling(inquiry.BasicMonthlySalary / inquiry.FinancePeriod);
			output.key = provider.Key;
			output.provider = Mapper.MapperObject.Mapper.Map<GetProviderListOutputSmallDto>(provider);
			output.providerId = provider.Id;
            output.isInitialOffer = true;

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
