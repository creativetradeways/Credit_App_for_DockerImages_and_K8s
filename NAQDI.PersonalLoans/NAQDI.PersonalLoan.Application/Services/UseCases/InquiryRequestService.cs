using NAQDI.Core.Global;
using NAQDI.PersonalLoan.Application.Services.UseCases;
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
using Microsoft.AspNetCore.Http;
using System.Globalization;
using NAQDI.Auth.Core.Dto.Authentication.OutPut;
using System.Linq;
using Microsoft.VisualBasic;
using Serilog;
using NAQDI.Application.DTO.Dto.NQDI.Inquiry.Input;
using NAQDI.Application.DTO.Dto.NQDI.Inquiry.Output;
using NAQDI.Application.DTO.Dto.NQDI.Funding.Input;
using System.Threading;
using NAQDI.Integration.Application.Integration.Services.Integration.Interfaces;
using NAQDI.Integration.Core.Dto.BlackList;
using NAQDI.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using NAQDI.Integration.Core.Entities.Integeration.Dakhlee;
using NAQDI.Integration.Core.Dto.IDto;
using NAQDI.Core.Utilities;
using NAQDI.Core.Services.UserEligibility;

namespace NAQDI.PersonalLoan.Application.Services.UseCases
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
            _blackListService = blackListService;
            _userEligibility = userEligibility;
        }

        //public async Task<InitInquiryOutputDto> GetInquiryDetails(GetInquiryDetailsInputDto model, int ProductTypeId, CancellationToken token)
        //{
        //    var inquiryRequest = await _unitOfWork.InquiryRequest.GetFirstOrDefault(model.ExternalId, ProductTypeId, token);
        //    if (inquiryRequest == null)
        //        throw new AppException(ExceptionEnum.InquiryNotFound);
        //    return Mapper.MapperObject.Mapper.Map<InitInquiryOutputDto>(inquiryRequest);

        //}

        //public async Task<InitInquiryOutputDto> InitInquiry(InitInquiryInputDto input, int ProductTypeId, CancellationToken token)
        //{
        //    var output = new InitInquiryOutputDto();
        //    InitInquiry initInquiry = NAQDI.Core.Entities.Inquiry.InitInquiry.CreateInquiry(input.ClientId, input.ClientDateOfBirth, ProductTypeId, _globalInfo.UserId);                                                        
        //    await SaveInitInquiry(initInquiry, token);

        //    var clientStatus = await _blackListService.GetClientStatus(input.ClientId, GlobalInfo.Channel , GlobalInfo.Lang, token);
        //    if (clientStatus.ErrorCode == BaseOutput<GetClientStatusOutput>.ErrorCodes.Success)
        //    {
        //        initInquiry.BlackListServiceRequestId = clientStatus.Result.BlackListServiceRequestId;
        //        if (clientStatus.Result.Blocked)
        //            throw new AppException(ExceptionEnum.UserBlackListed);
        //    }

        //    var yakeenClientOutput = await _yakeenService.SaudiOrNonSaudiByNin(input.ClientId, input.ClientDateOfBirth, token);
        //    if (yakeenClientOutput.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)            
        //        throw new NAQDI.Auth.Core.Global.AppException(NAQDI.Auth.Core.Enum.ExceptionEnum.YakeenClientNotFound);            

        //    User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
        //    if (user != null)
        //    {
        //        user.YakeenClientId = yakeenClientOutput.Result?.personIdInfo?.Id;
        //        //user.YakeenAddressId = yakeenAddressOutput.Result?.personNationalAddressInfo?.Addresses[0]?.Id;
        //        initInquiry.DakhleeId = await GetDakhleeData(output, user, token);
        //    }

        //    await SaveInitInquiry(initInquiry   ,token);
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
        //    if (!input.Disclaimer)
        //        throw new AppException(ExceptionEnum.DisclaimerError);

        //    var output = new SubmitInquiryOutputDto();
        //    CanGetFundingInputDto model = new CanGetFundingInputDto() { ClientId = input.ClientId, ProductId = input.ProductTypeId };
        //    var canGetFunding = await _fundingRequestService.CanGetFunding(model, token);
        //    if (!canGetFunding.CanGetFunding)
        //    {
        //        output.Status = canGetFunding.CanGetFunding;
        //        output.Remaining = canGetFunding.RemainingHoursToGetFunding;
        //        return output;
        //    }

        //    var yakeenClientOutput = await _yakeenService.SaudiOrNonSaudiByNin(input.ClientId, input.ClientDateOfBirth, token);
        //    if (yakeenClientOutput.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)            
        //        throw new NAQDI.Auth.Core.Global.AppException(NAQDI.Auth.Core.Enum.ExceptionEnum.YakeenClientNotFound);            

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

            
        //    var inquiry = new InquiryRequest();
        //    Mapper.MapperObject.Mapper.Map(input, inquiry, typeof(SubmitInquiryInputDto), typeof(InquiryRequest));

            
        //    var dakhleeClient = new DakhleeClient();
        //    User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
        //    if (user != null)
        //    {
        //        if (!(yakeenClientOutput is null))
        //            user.YakeenClientId = yakeenClientOutput.Result.personIdInfo.Id;

        //        dakhleeClient = await _dakhleeService.GetDakhleeClientByNin(user.ClientId, token);
        //        if (!(dakhleeClient is null))
        //            user.DakhleeClientId = (int)dakhleeClient?.Id;

        //        await _unitOfWork.CompleteAsync(token);
        //        if (dakhleeClient != null)
        //        {
        //            Mapper.MapperObject.Mapper.Map(dakhleeClient, inquiry, typeof(DakhleeClient), typeof(InquiryRequest));
        //        }
        //    }

        //    Mapper.MapperObject.Mapper.Map(yakeenClientOutput.Result.personBasicInfo, inquiry, typeof(personBasicInfo), typeof(InquiryRequest));
        //    inquiry.ClientIdTypeCode = input.ClientId.StartsWith("1") ? 1 : 2;
        //    inquiry.SocialStatusCode = 1;
        //    inquiry.Id = 0;
        //    inquiry.UserId = _globalInfo.UserId;
        //    inquiry.CreateUser = _globalInfo.UserId;
        //    inquiry.CreateDate = DateTime.Now;
        //    inquiry.ExternalId = _utilities.GetNewReferenceId();
        //    inquiry.JobSectorCode = input.JobSectorCode;
        //    inquiry.ProductTypeId = ProductTypeId;

        //    await _unitOfWork.InquiryRequest.AddAsync(inquiry,token);
        //    await _unitOfWork.CompleteAsync(token);

        //    if(dakhleeClient != null)
        //    {
        //        var joinDate = _dakhleeService.JoinDateAccepted(dakhleeClient, token);
        //        if (!joinDate.accepted)
        //        {
        //            string msg = NAQDI.Core.Resources.ResourcesHepler.GetMessage(ExceptionEnum.JoinDateNotAccepted.ToString()).
        //                Replace("{0}", _globalInfo.UserName).
        //                Replace("{1}", joinDate.months.ToString());
        //            throw new AppException(msg);
        //        }
        //    }

        //    output.ExternalId = inquiry.ExternalId;
        //    output.IsInitial = dakhleeClient?.Id > 0 ? false : true;
        //    return output;
        //}

        //private async Task SaveInitInquiry(InitInquiry initInquiry, CancellationToken token)
        //{
        //    await _unitOfWork.InitInquiry.AddAsync(initInquiry, token);
        //    await _unitOfWork.CompleteAsync(token);
        //}
    }
}
