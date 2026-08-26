using NAQDI.Core.Global;
using NAQDI.AutoLeasing.Application.Services.UseCases;
using NAQDI.Core.UnitOfWork;
using System;
using System.IO;
using System.Threading.Tasks;
using NAQDI.Core.Repositories.Base;
using NAQDI.AutoLeasing.Core;
using NAQDI.Auth.Core.Helpers;
using NAQDI.Core.Enum;
using NAQDI.Core.Entities.Inquiry;
using NAQDI.Core.Entities.Users;
using NAQDI.Core.Inegration.Sayarah;
using NAQDI.Infrastructure.Integration.Sayarah;
using NAQDI.Core.Dto.Integraion.Sayarah;
using NAQDI.Core.Dto.Integraion;
using System.Collections.Generic;
using NAQDI.Core.Entities.NQDI.Vehicle;
using System.Linq;
using System.Net;
using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Drawing;
using NAQDI.Core;
using NAQDI.Core.Entities.Lookups;
using System.Threading;
using NAQDI.Application.DTO.Dto.NQDI.Inquiry.Input;
using NAQDI.Application.DTO.Dto.NQDI.Inquiry.Output;
using NAQDI.Application.DTO.Dto.NQDI.Funding.Input;
using NAQDI.Integration.Application.Integration.Services.Integration.Interfaces;
using NAQDI.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using NAQDI.Integration.Core.Entities.Integeration.Dakhlee;
using NAQDI.Integration.Core.Dto.BlackList;
using NAQDI.Integration.Core.Dto.IDto;
using NAQDI.Integration.Core.Helpers;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NAQDI.Core.Utilities;
using NAQDI.Core.Services.UserEligibility;

namespace NAQDI.AutoLeasing.Application.Services.UseCases
{

    public class InquiryRequestService : IInquiryRequestService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<User> _userRepository;
        private readonly GlobalInfo _globalInfo;
        private readonly IYakeenService _yakeenService;
        private readonly IFileService _fileService;
        private readonly IDakhleeService _dakhleeService;
        private readonly AppSettingsConfiguration _settings;
        private readonly NAQDI.Core.Helpers.IUtilities _utilities;
        private readonly IFundingRequestService _fundingRequestService;
        private readonly ISayarahInegrationService _sayarahInegrationService;
        private readonly IBlackListService _blackListService;
        private readonly IUserEligibility _userEligibility;

        public InquiryRequestService(IUnitOfWork unitOfWork,
            IRepository<User> userRepository,
            GlobalInfo globalInfo,
            IYakeenService yakeenService,
            AppSettingsConfiguration settings,
            IDakhleeService dakhleeService,
            NAQDI.Core.Helpers.IUtilities utilities,
            IFundingRequestService fundingRequestService,
            ISayarahInegrationService sayarahInegrationService,
            IFileService fileService,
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
            _sayarahInegrationService = sayarahInegrationService;
            _fileService = fileService;
            _blackListService = blackListService;
            _userEligibility = userEligibility;
        }

        //public async Task<AdditionalDriverOutputDto> AddAdditionalDriver(AdditionalDriverInputDto model, int ProductTypeId,CancellationToken token)
        //{
        //    var output = new AdditionalDriverOutputDto();
        //    var inquiryRequest = await _unitOfWork.InquiryRequest.GetFirstOrDefault(model.ExternalId, ProductTypeId, token);
        //    if (inquiryRequest == null)
        //    {
        //        throw new AppException(ExceptionEnum.InquiryNotFound);
        //    }
        //    var driver = Mapper.MapperObject.Mapper.Map<AdditionalDriver>(model);
        //    driver.CreateDate = DateTime.Now;
        //    driver.CreateUser = _globalInfo.UserId;
        //    driver.CreateUserName = _globalInfo.UserName;
        //    driver.InquiryRequestId = inquiryRequest.Id;
        //    await _unitOfWork.AdditionalDriver.AddAsync(driver, token);
        //    await _unitOfWork.CompleteAsync(token);
        //    output.Added = true;
        //    return output;

        //}

        //public async Task<InitInquiryOutputDto> GetInquiryDetails(GetInquiryDetailsInputDto model, int ProductTypeId , CancellationToken token)
        //{
        //    var inquiryRequest = await _unitOfWork.InquiryRequest.GetFirstOrDefault(model.ExternalId, ProductTypeId , token);
        //    if (inquiryRequest == null)
        //        throw new AppException(ExceptionEnum.InquiryNotFound);
        //    return Mapper.MapperObject.Mapper.Map<InitInquiryOutputDto>(inquiryRequest);
        //}

        //public async Task<InitInquiryOutputDto> InitInquiry(InitInquiryInputDto input, int ProductTypeId, CancellationToken token)
        //{
        //    var output = new InitInquiryOutputDto();
        //    InitInquiry initInquiry = CreateInitInquiry(input, ProductTypeId);

        //    var clientStatus = await _blackListService.GetClientStatus(input.ClientId, GlobalInfo.Channel, GlobalInfo.Lang, token);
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
        //        initInquiry.DakhleeId = await GetDakhleeData(output, user, token);
        //    }

        //    await SaveInitInquiry(initInquiry, token);
        //    return output;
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

        //public async Task<SubmitInquiryOutputDto> SubmitInquiry(SubmitInquiryInputDto input, int ProductTypeId, CancellationToken token)
        //{
        //    var output = new SubmitInquiryOutputDto();
        //    if (!input.Disclaimer)
        //        throw new AppException(ExceptionEnum.DisclaimerError);

        //    CanGetFundingInputDto model = new CanGetFundingInputDto() { ClientId = input.ClientId, ProductId = input.ProductTypeId };
        //    var canGetFunding = await _fundingRequestService.CanGetFunding(model, token);
        //    if (!canGetFunding.CanGetFunding)
        //    {
        //        output.Status = canGetFunding.CanGetFunding;
        //        output.Remaining = canGetFunding.RemainingHoursToGetFunding;
        //        return output;
        //    }

        //    var yakeenClientOutput = await _yakeenService.SaudiOrNonSaudiByNin(input.ClientId, input.ClientDateOfBirth,token);
        //    if (yakeenClientOutput.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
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
        //        yakeenClientOutput.Result.personIdInfo.idExpirationDate,
        //        yakeenClientOutput.Result.personBasicInfo.firstNameT,
        //        age,
        //        _settings.QuotationEligibility,
        //        _settings.YakeenSettings);

        //    DakhleeClient dakhleeClient = null;
        //    User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
        //    if (user != null)
        //    {
        //        if (!(yakeenClientOutput is null))
        //            user.YakeenClientId = yakeenClientOutput.Result.personIdInfo.Id;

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
        //    Mapper.MapperObject.Mapper.Map(yakeenClientOutput.Result.personBasicInfo, inquiry, typeof(personBasicInfo), typeof(InquiryRequest));
        //    Mapper.MapperObject.Mapper.Map(yakeenClientOutput.Result.personIdInfo, inquiry, typeof(PersonIdInfo), typeof(InquiryRequest));
        //    inquiry.ClientIdTypeCode = input.ClientId.StartsWith("1") ? 1 : 2;
        //    inquiry.SocialStatusCode = 1;
        //    inquiry.UserId = _globalInfo.UserId;
        //    inquiry.CreateUser = _globalInfo.UserId;
        //    inquiry.CreateDate = DateTime.Now;
        //    inquiry.ExternalId = _utilities.GetNewReferenceId();
        //    inquiry.ProductTypeId = ProductTypeId;

        //    output.IsSayarahData = false;

        //    var sayarahResponseDto = new ServiceDto<CarInformationResponseDto>();

        //    //todo: validate required input fields, and this validation should occur at the begining of this method

        //    if (string.IsNullOrEmpty(input.QuotationPdf))//todo: frontend should send QuotationMethod combobox value
        //    {
        //        CarInformationRequestDto sayarahRequestDto = CreateSayarahRequestDto(input);
        //        SayarahRequest sayarahRequest = await SaveSayarahRequest(inquiry, sayarahRequestDto, token);

        //        sayarahResponseDto = _sayarahInegrationService.GetCarInformationService(sayarahRequestDto, inquiry.ExternalId, _globalInfo.UserId, GlobalInfo.Channel , token);
        //        if (sayarahResponseDto.ErrorCode  != ServiceDto<CarInformationResponseDto>.ErrorCodes.Success)
        //            throw new AppException(ExceptionEnum.FailedToGetVehicleData);

        //        var sayarahResponse = Mapper.MapperObject.Mapper.Map<SayarahResponse>(sayarahResponseDto.Output);
        //        sayarahResponse.SayarahRequestId = sayarahRequest.Id;
        //        sayarahResponse.CreateDate = DateTime.Now;
        //        sayarahResponse.CreateUser = _globalInfo.UserId;
        //        sayarahResponse.CreateUserName = _globalInfo.UserName;
        //        SetExtraDataForVehicleDetails(sayarahResponse, token);

        //        await _unitOfWork.SayarahResponse.AddAsync(sayarahResponse, token);
        //        await _unitOfWork.CompleteAsync(token);

        //        List<VehicleDetail> VehicleDetails = _unitOfWork.VehicleDetail.Find(x => x.SayarahResponseId == sayarahResponse.Id, token , null, "VehicleMaker,VehicleModel,City,VehicleBodyType,VehicleColor,VehicleIdType" ).ToList();
        //        output.VehicleDetails = Mapper.MapperObject.Mapper.Map<List<VehicleDetailOutputDto>>(VehicleDetails);

        //        output.IsSayarahData = true;
        //    }

        //    inquiry.Id = 0;
        //    await _unitOfWork.InquiryRequest.AddAsync(inquiry, token);
        //    await _unitOfWork.CompleteAsync(token);

        //    output.ExternalId = inquiry.ExternalId;
        //    output.IsInitial = dakhleeClient != null ? false : true;
        //    return output;
        //}

        //private void SetExtraDataForVehicleDetails(SayarahResponse sayarahResponse, CancellationToken token)
        //{
        //    foreach (var v in sayarahResponse.VehicleDetails)
        //    {
        //        v.VehicleIdTypeId = _unitOfWork.VehicleIdType.Find(x => x.Code == v.VehicleIdTypeCode, token).FirstOrDefault()?.Id;
        //        v.VehicleMakerId = _unitOfWork.VehicleMaker.Find(x => x.Code == v.VehicleMakerCode, token).FirstOrDefault()?.Id;
        //        v.VehicleModelId = _unitOfWork.VehicleModel.Find(x => x.Code == v.VehicleModelCode, token).FirstOrDefault()?.Id;
        //        v.VehicleMajorColorId = _unitOfWork.VehicleColor.Find(x => x.Code == v.VehicleMajorColorCode, token).FirstOrDefault()?.Id;
        //        v.VehicleFuel = v.VehicleFuel;

        //        v.CreateDate = DateTime.Now;
        //        v.CreateUser = _globalInfo.UserId;
        //        v.CreateUserName = _globalInfo.UserName;
        //        foreach (var s in v.VehicleSpecifications)
        //        {
        //            s.CreateDate = DateTime.Now;
        //            s.CreateUser = _globalInfo.UserId;
        //            s.CreateUserName = _globalInfo.UserName;
        //        }
        //        if (!string.IsNullOrEmpty(v.VehiclePicture))
        //        {
        //            using (var webClient = new WebClient())
        //            {
        //                var file = webClient.DownloadData(v.VehiclePicture);
        //                v.VehiclePicture = _fileService.UploadFile(file, "VehiclePicture_" + DateTime.Now.Ticks + ".png");
        //            }
        //        }
        //        if (!string.IsNullOrEmpty(v.VehicleMakerLogo))
        //        {
        //            using (var webClient = new WebClient())
        //            {
        //                var file = webClient.DownloadData(v.VehicleMakerLogo);
        //                v.VehicleMakerLogo = _fileService.UploadFile(file, "VehicleMakerLogo_" + DateTime.Now.Ticks + ".png");
        //            }
        //        }
        //    }
        //}

        //private async Task<SayarahRequest> SaveSayarahRequest(InquiryRequest inquiry, CarInformationRequestDto sayarahRequestDto, CancellationToken token)
        //{
        //    //todo: f.k relation required for SayarahRequest & inquiryRequest, it should be one SayarahRequest to many inquiryRequest

        //    var sayarahRequest = Mapper.MapperObject.Mapper.Map<SayarahRequest>(sayarahRequestDto);
        //    sayarahRequest.ExternalId = inquiry.ExternalId;
        //    sayarahRequest.ClientId = inquiry.ClientId;
        //    sayarahRequest.CreateDate = DateTime.Now;
        //    sayarahRequest.CreateUser = inquiry.CreateUser;
        //    sayarahRequest.CreateUserName = inquiry.CreateUserName;

        //    await _unitOfWork.SayarahRequest.AddAsync(sayarahRequest, token);
        //    await _unitOfWork.CompleteAsync(token);
        //    return sayarahRequest;
        //}

        //private CarInformationRequestDto CreateSayarahRequestDto(SubmitInquiryInputDto input)
        //{
        //    return new CarInformationRequestDto
        //    {
        //        ReferenceId = _utilities.GetNewReferenceId(),
        //        VehicleMakerCode = input.VehicleMakerId.ToString(),
        //        VehicleModelCode = input.VehicleModelId.ToString(),
        //        VehicleModelYear = input.VehicleModelYear.Value,
        //        NewVehicle = true
        //    };
        //}

        //private InitInquiry CreateInitInquiry(InitInquiryInputDto input, int ProductTypeId)
        //{
        //    InitInquiry initInquiry = NAQDI.Core.Entities.Inquiry.InitInquiry.CreateInquiry(input.ClientId, input.ClientDateOfBirth, ProductTypeId, _globalInfo.UserId);
        //    return initInquiry;
        //}
        //private async Task SaveInitInquiry(InitInquiry initInquiry, CancellationToken token)
        //{
        //    await _unitOfWork.InitInquiry.AddAsync(initInquiry, token);
        //    await _unitOfWork.CompleteAsync(token);
        //}
    }
}
