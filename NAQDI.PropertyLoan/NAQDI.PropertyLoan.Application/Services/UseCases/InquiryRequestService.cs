using NAQDI.Core.Global;
using NAQDI.PropertyLoan.Application.Services.UseCases;
using NAQDI.Core.UnitOfWork;
using System;
using System.IO;
using System.Threading.Tasks;
using NAQDI.Core.Repositories.Base;
using NAQDI.Core;
using NAQDI.Auth.Core.Helpers;
using NAQDI.Core.Enum;
using NAQDI.Core.Entities.Inquiry;
using NAQDI.Core.Entities.Users;
using NAQDI.Core.Dto;
using NAQDI.Core.Dto.Integraion;
using System.Collections.Generic;
using System.Net;
using System.Linq;
using NAQDI.Core.Dto.Integraion.Wathq;
using Org.BouncyCastle.Asn1.Ocsp;
using NAQDI.Core.Entities.Watheq;
using NAQDI.Core.Dto.Integraion.Akar;
using NAQDI.Core.Inegration.Akar;
using NAQDI.Core.Entities.Property;
using System.Globalization;
using NAQDI.Application.DTO.Dto.NQDI.Inquiry.Input;
using NAQDI.Application.DTO.Dto.NQDI.Inquiry.Output;
using NAQDI.Application.DTO.Dto.NQDI.Funding.Input;
using System.Threading;
using NAQDI.Integration.Application.Integration.Services.Integration.Interfaces;
using NAQDI.Integration.Core.Dto.BlackList;
using NAQDI.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using NAQDI.Integration.Core.Entities.Integeration.Dakhlee;
using NAQDI.Integration.Core.Dto.IDto;
using NAQDI.Core.Entities.Lookups;
using NAQDI.Core.Utilities;
using NAQDI.Core.Services.UserEligibility;

namespace NAQDI.PropertyLoan.Application.Services.UseCases
{

    public class InquiryRequestService : IInquiryRequestService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<User> _userRepository;
        private readonly GlobalInfo _globalInfo;
        private readonly IYakeenService _yakeenService;
        private readonly IDakhleeService _dakhleeService;
        private readonly AppSettingsConfiguration _settings;
        private readonly IUtilities _utilities;
        private readonly IFundingRequestService _fundingRequestService;
        private readonly IAqarInegrationService _aqarInegrationService;
        private readonly IFileService _fileService;
        private readonly IWatheqInegrationService _watheqInegrationService;
        private readonly IBlackListService _blackListService;
        private readonly IUserEligibility _userEligibility;

        public InquiryRequestService(IUnitOfWork unitOfWork,
            IRepository<User> userRepository,
            GlobalInfo globalInfo,
            IYakeenService yakeenService,
            AppSettingsConfiguration settings,
            IDakhleeService dakhleeService,
            IUtilities utilities,
            IFundingRequestService fundingRequestService,
            IAqarInegrationService aqarInegrationService,
            IFileService fileService,
            IWatheqInegrationService watheqInegrationService,
            IBlackListService blackListService,
            IUserEligibility userEligibility)
        {
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _globalInfo = globalInfo;
            _yakeenService = yakeenService;
            _settings = settings;
            _dakhleeService = dakhleeService;
            _utilities = utilities;
            _fundingRequestService = fundingRequestService;
            _aqarInegrationService = aqarInegrationService;
            _fileService = fileService;
            _watheqInegrationService = watheqInegrationService;
            _blackListService = blackListService;
            _userEligibility = userEligibility;
        }


        //public async Task<InitInquiryOutputDto> GetInquiryDetails(GetInquiryDetailsInputDto model, int productId, CancellationToken token)
        //{
        //    var inquiryRequest = await _unitOfWork.InquiryRequest.GetFirstOrDefault(model.ExternalId, productId , token);
        //    if (inquiryRequest == null)
        //        throw new AppException(ExceptionEnum.InquiryNotFound);
        //    return Mapper.MapperObject.Mapper.Map<InitInquiryOutputDto>(inquiryRequest);

        //}

        //public async Task<InitInquiryOutputDto> InitInquiry(InitInquiryInputDto input, int ProductTypeId, CancellationToken token)
        //{
        //    var output = new InitInquiryOutputDto();
        //    InitInquiry initInquiry = CreateInitInquiry(input);

        //    var clientStatus = await _blackListService.GetClientStatus(input.ClientId, GlobalInfo.Channel, GlobalInfo.Lang,token);
        //    if (clientStatus.ErrorCode == BaseOutput<GetClientStatusOutput>.ErrorCodes.Success)
        //    {
        //        initInquiry.BlackListServiceRequestId = clientStatus.Result.BlackListServiceRequestId;

        //        if (clientStatus.Result.Blocked)
        //        {
        //            await SaveInitInquiry(initInquiry, token);
        //            throw new AppException(ExceptionEnum.UserBlackListed);
        //        }
        //    }

        //    var yakeenClientOutput = await _yakeenService.SaudiOrNonSaudiByNin(input.ClientId, input.ClientDateOfBirth, token);
        //    if (yakeenClientOutput.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
        //    {
        //        await SaveInitInquiry(initInquiry, token);
        //        throw new NAQDI.Auth.Core.Global.AppException(NAQDI.Auth.Core.Enum.ExceptionEnum.YakeenClientNotFound);
        //    }

        //    initInquiry.YakeenId = yakeenClientOutput.Result.YakeenClientId;

        //    User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
        //    if (user != null)
        //    {
        //        user.YakeenClientId = yakeenClientOutput.Result?.personIdInfo?.Id;
        //        //user.YakeenAddressId = yakeenAddressOutput.Result?.personNationalAddressInfo?.Addresses[0]?.Id;
        //        initInquiry.DakhleeId = await GetDakhleeData(output, user,token);
        //    }

        //    await SaveInitInquiry(initInquiry,token);
        //    return output;
        //}

        //public async Task<SubmitInquiryOutputDto> SubmitInquiry(SubmitInquiryInputDto input, int productTypeId, CancellationToken token)
        //{
        //    var output = new SubmitInquiryOutputDto();
        //    if (!input.Disclaimer)
        //        throw new AppException(ExceptionEnum.DisclaimerError);

        //    CanGetFundingInputDto model = new CanGetFundingInputDto() { ClientId = input.ClientId, ProductId = productTypeId };
        //    var canGetFunding = await _fundingRequestService.CanGetFunding(model, token);
        //    if (!canGetFunding.CanGetFunding)
        //    {
        //        output.Status = canGetFunding.CanGetFunding;
        //        output.Remaining = canGetFunding.RemainingHoursToGetFunding;
        //        return output;
        //    }

        //    var yakeenClient = await _yakeenService.SaudiOrNonSaudiByNin(input.ClientId, input.ClientDateOfBirth, token);
        //    if (yakeenClient.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
        //    {
        //        throw new NAQDI.Auth.Core.Global.AppException(NAQDI.Auth.Core.Enum.ExceptionEnum.YakeenClientNotFound);
        //    }

        //    var date = DateUtilities.ParseCustomDateString(input.ClientDateOfBirth);
        //    if (date is null)
        //        throw new AppException(ExceptionEnum.BirthDateNotValid);

        //    var age = DateUtilities.CalculateAge(date.Value);

        //    _userEligibility.ValidateUserEligibilityForLoan(
        //        input.ClientId,
        //        input.BaiscMonthlySalary,
        //        yakeenClient.Result.personIdInfo.idExpirationDate,
        //        yakeenClient.Result.personBasicInfo.firstNameT,
        //        age,
        //        _settings.QuotationEligibility,
        //        _settings.YakeenSettings);

        //    var dakhleeClient = new DakhleeClient();
        //    User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
        //    if (user != null)
        //    {
        //        if (!(yakeenClient is null))
        //            user.YakeenClientId = yakeenClient.Result.personIdInfo.Id;
                
        //        dakhleeClient = await _dakhleeService.GetDakhleeClientByNin(user.ClientId, token);
        //        if (!(dakhleeClient is null))
        //            user.DakhleeClientId = (int)dakhleeClient?.Id;

        //        await _unitOfWork.CompleteAsync(token);
        //    }

        //    var inquiry = new InquiryRequest();
        //    Mapper.MapperObject.Mapper.Map(input, inquiry, typeof(SubmitInquiryInputDto), typeof(InquiryRequest));

        //    if (dakhleeClient != null)
        //    {
        //        Mapper.MapperObject.Mapper.Map(dakhleeClient, inquiry, typeof(DakhleeClient), typeof(InquiryRequest));
        //    }
        //    Mapper.MapperObject.Mapper.Map(yakeenClient.Result.personBasicInfo, inquiry, typeof(personBasicInfo), typeof(InquiryRequest));

        //    inquiry.ClientIdTypeCode = input.ClientId.StartsWith("1") ? 1 : 2;
        //    inquiry.SocialStatusCode = 1;
        //    inquiry.Id = 0;
        //    inquiry.UserId = _globalInfo.UserId;
        //    inquiry.CreateUser = _globalInfo.UserId;
        //    inquiry.ProductTypeId = productTypeId;
        //    inquiry.CreateDate = DateTime.Now;
        //    inquiry.ExternalId = _utilities.GetNewReferenceId();
        //    inquiry.ProductTypeId = productTypeId;
        //    if (input.SourceOfProperty == SourceOfPropertyEnum.Client)
        //    {
        //        //todo: validate saqNo is not null, and this validation should occur at the begining of this method
        //        //todo: no relation or link between table WatheqDetails & inquiryRequest, it should be one watheqDetail to many inquiryRequest
        //        //call watheq to validate saq , taqeem  
        //        var saqDetails = _unitOfWork.WatheqDetail.Find(x => x.SaqNo == input.SAQNo && x.OwnerNationalId == input.OwnerNationalId, token).FirstOrDefault();
        //        if (saqDetails == null)
        //            saqDetails = await CreateWatheqDetail(input, token);
        //    }
        //    else if (input.SourceOfProperty == SourceOfPropertyEnum.NQDIMarketPlace)
        //    {
        //        AqarRequestDTO aqarRequestDto = CreateAqarRequestDto(input);
        //        NAQDI.Core.Entities.Property.AqarRequest aqarRequest = await CreateAqarRequest(inquiry, aqarRequestDto , token);

        //        var aqarProviders = await _unitOfWork.AqarProvider.GetAllAsync(token);
        //        List<NAQDI.Core.Entities.Property.AqarDetail> AqarDetails = new List<NAQDI.Core.Entities.Property.AqarDetail>();
        //        foreach (var provider in aqarProviders)
        //        {
        //            var aqarResponseDTO = _aqarInegrationService.GetAqarInformationService(aqarRequestDto, provider, inquiry.ExternalId, _globalInfo.UserId, GlobalInfo.Channel , token);
        //            if (aqarResponseDTO.ErrorCode != Core.Dto.Integraion.ServiceDto<AqarInfoResponseDTO>.ErrorCodes.Success)
        //            {
        //                continue;
        //            }
        //            else
        //            {
        //                var AqarResponse = Mapper.MapperObject.Mapper.Map<NAQDI.Core.Entities.Property.AqarResponse>(aqarResponseDTO.Output);
        //                AqarResponse.AqarRequestId = aqarRequest.Id;
        //                AqarResponse.CreateDate = DateTime.Now;
        //                AqarResponse.CreateUser = _globalInfo.UserId;
        //                AqarResponse.CreateUserName = _globalInfo.UserName;
        //                AqarResponse.ProviderId = provider.Id;

        //                FillAqarDetailWithData(AqarResponse, token);

        //                await _unitOfWork.AqarResponse.AddAsync(AqarResponse, token);
        //                await _unitOfWork.CompleteAsync(token);
        //                AqarDetails.AddRange(await _unitOfWork.AqarDetail.GetAqarDetailsListById(AqarResponse.AqarDetails.Select(x => x.Id), token));
        //            }
        //        }
        //        output.AqarDetails = Mapper.MapperObject.Mapper.Map<List<AqarDetailsOutputDto>>(AqarDetails);
        //    }
        //    inquiry.Id = 0;
        //    await _unitOfWork.InquiryRequest.AddAsync(inquiry, token);
        //    await _unitOfWork.CompleteAsync(token);

        //    output.ExternalId = inquiry.ExternalId;
        //    output.IsInitial = dakhleeClient?.Id > 0 ? false : true;
        //    output.SourceOfProperty = input.SourceOfProperty;
        //    return output;
        //}

        //private void FillAqarDetailWithData(NAQDI.Core.Entities.Property.AqarResponse AqarResponse, CancellationToken token)
        //{
        //    foreach (var v in AqarResponse.AqarDetails)
        //    {
        //        v.CreateDate = DateTime.Now;
        //        v.CreateUser = _globalInfo.UserId;
        //        v.CreateUserName = _globalInfo.UserName;
        //        foreach (var item in v.FeaturesAndAmenities)
        //        {
        //            item.CreateDate = DateTime.Now;
        //            item.CreateUser = _globalInfo.UserId;
        //            item.CreateUserName = _globalInfo.UserName;
        //        }
        //        foreach (var item in v.LocationandNearby)
        //        {
        //            item.CreateDate = DateTime.Now;
        //            item.CreateUser = _globalInfo.UserId;
        //            item.CreateUserName = _globalInfo.UserName;
        //            item.CityId = _unitOfWork.City.Find(x => x.Code.ToString() == item.PropertyCityCode, token).FirstOrDefault().Id;
        //        }
        //        foreach (var item in v.ContentsOFProperty)
        //        {
        //            item.CreateDate = DateTime.Now;
        //            item.CreateUser = _globalInfo.UserId;
        //            item.CreateUserName = _globalInfo.UserName;
        //        }
        //        foreach (var item in v.AdditionalInformation)
        //        {
        //            item.CreateDate = DateTime.Now;
        //            item.CreateUser = _globalInfo.UserId;
        //            item.CreateUserName = _globalInfo.UserName;
        //            if (Int32.Parse(item.Age) >= 1 && Int32.Parse(item.Age) <= 10)
        //                item.PropertyAgeId = 1;
        //            else if (Int32.Parse(item.Age) >= 1 && Int32.Parse(item.Age) <= 20)
        //                item.PropertyAgeId = 2;
        //            else if (Int32.Parse(item.Age) > 20)
        //                item.PropertyAgeId = 3;
        //        }
        //        foreach (var item in v.FixturesandFittings)
        //        {
        //            item.CreateDate = DateTime.Now;
        //            item.CreateUser = _globalInfo.UserId;
        //            item.CreateUserName = _globalInfo.UserName;
        //        }
        //        if (!string.IsNullOrEmpty(v.PropertyFile))
        //        {
        //            using (var webClient = new WebClient())
        //            {
        //                var file = webClient.DownloadData(v.PropertyFile);
        //                v.PropertyFile = _fileService.UploadFile(file, "PropertyFile_" + DateTime.Now.Ticks + ".png");
        //            }
        //        }
        //        if (!string.IsNullOrEmpty(v.PropertyPicture))
        //        {
        //            using (var webClient = new WebClient())
        //            {
        //                var file = webClient.DownloadData(v.PropertyPicture);
        //                v.PropertyPicture = _fileService.UploadFile(file, "PropertyPicture_" + DateTime.Now.Ticks + ".png");
        //            }
        //        }

        //    }
        //}

        //private AqarRequestDTO CreateAqarRequestDto(SubmitInquiryInputDto input)
        //{
        //    return new AqarRequestDTO
        //    {
        //        ReferenceId = _utilities.GetNewReferenceId(),
        //        PropertyTypeCode = input.PropertyTypeId.ToString(),
        //        PropertyCityId = input.PropertyCityId,
        //        FinancePeriod = input.FinancePeriod
        //    };
        //}

        //private async Task<AqarRequest> CreateAqarRequest(InquiryRequest inquiry, AqarRequestDTO aqarRequestDto, CancellationToken token)
        //{
        //    //todo: no relation or link between table AqarRequest & inquiryRequest, it will be one inquiry to many aqarRequest.
        //    var aqarRequest = Mapper.MapperObject.Mapper.Map<AqarRequest>(aqarRequestDto);
        //    aqarRequest.ExternalId = inquiry.ExternalId;
        //    aqarRequest.ClientId = inquiry.ClientId;
        //    aqarRequest.CreateDate = DateTime.Now;
        //    aqarRequest.CreateUser = inquiry.CreateUser;
        //    aqarRequest.CreateUserName = inquiry.CreateUserName;
        //    aqarRequest.InquiryRequestId = inquiry.Id;

        //    await _unitOfWork.AqarRequest.AddAsync(aqarRequest,token);
        //    await _unitOfWork.CompleteAsync(token);
        //    return aqarRequest;
        //}

        //private async Task<long?> GetDakhleeData(InitInquiryOutputDto output, User user, CancellationToken token)
        //{
        //    var dakhleeClientOutput = await _dakhleeService.GetDakhleeClientByNin(user.ClientId, token);
        //    if (dakhleeClientOutput == null)
        //        return null;

        //    user.DakhleeClientId = (int)dakhleeClientOutput.Id;
        //    if (dakhleeClientOutput.IsGoverment == true)
        //    {
        //        output.Allowances = string.IsNullOrEmpty(dakhleeClientOutput.TotalAllownces) ? null : decimal.Parse(dakhleeClientOutput.TotalAllownces);
        //        output.BaiscMonthlySalary = string.IsNullOrEmpty(dakhleeClientOutput.BasicSalary) ? null : decimal.Parse(dakhleeClientOutput.BasicSalary);
        //        output.Totalcurrentloansdeduction = string.IsNullOrEmpty(dakhleeClientOutput.TotalDeductions) ? null : decimal.Parse(dakhleeClientOutput.TotalDeductions);
        //        output.JobSectorCode = 1;
        //    }
        //    else
        //    {
        //        output.Allowances = (dakhleeClientOutput.OtherAllowance.HasValue || dakhleeClientOutput.HousingAllowance.HasValue) ? (dakhleeClientOutput.OtherAllowance + dakhleeClientOutput.HousingAllowance) : null;
        //        output.BaiscMonthlySalary = dakhleeClientOutput.BasicWage.HasValue ? dakhleeClientOutput.BasicWage : null;
        //        output.JobSectorCode = 2;
        //    }

        //    return dakhleeClientOutput.Id;
        //}

        //private async Task SaveInitInquiry(InitInquiry initInquiry,  CancellationToken token)
        //{
        //    await _unitOfWork.InitInquiry.AddAsync(initInquiry, token);
        //    await _unitOfWork.CompleteAsync(token);
        //}
        //private InitInquiry CreateInitInquiry(InitInquiryInputDto input)
        //{
        //    InitInquiry initInquiry = NAQDI.Core.Entities.Inquiry.InitInquiry.CreateInquiry(input.ClientId, input.ClientDateOfBirth, (int)ProductTypeEnum.PropertyLoan, _globalInfo.UserId);
        //    return initInquiry;
        //}
        //private async Task<WatheqDetail> CreateWatheqDetail(SubmitInquiryInputDto input, CancellationToken token)
        //{
        //    WatheqDetail saqDetails;
        //    var response = _watheqInegrationService.CheckSaqStatus(new Core.Dto.Integraion.Wathq.WatheqRequestDto
        //    {
        //        SaqNo = input.SAQNo,
        //        OwnerNationalId = input.OwnerNationalId,
        //    }, 
        //    _globalInfo.UserId, 
        //    GlobalInfo.Lang, token);

        //    if (response.ErrorCode != ServiceDto<Core.Dto.Integraion.Wathq.WatheqResponseDto>.ErrorCodes.Success)            
        //        throw new AppException(ExceptionEnum.WatheqResponseNotFound);
            
        //    if (response.Output != null && response.Output.DeedStatus.ToLower() != "active")            
        //        throw new AppException(ExceptionEnum.WatheqResponseNotFound);
            
        //    saqDetails = Mapper.MapperObject.Mapper.Map<WatheqDetail>(response.Output);
        //    saqDetails.SaqNo = input.SAQNo;
        //    saqDetails.OwnerNationalId = input.OwnerNationalId;
        //    saqDetails.CreateDate = DateTime.Now;
        //    saqDetails.CreateUser = _globalInfo.UserId;
            
        //    await _unitOfWork.WatheqDetail.AddAsync(saqDetails,token);
        //    await _unitOfWork.CompleteAsync(token);
        //    return saqDetails;
        //}
      
    }
}
