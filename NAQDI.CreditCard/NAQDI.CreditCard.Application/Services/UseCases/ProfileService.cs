using CREDIT.Auth.Core.Dto.IDto; 
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Core;
using CREDIT.Core.Dto.Funding.Output;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Notifications;
using CREDIT.CreditCard.Application.Services.UseCases;
using CREDIT.Core.UnitOfWork;
using CREDIT.Infrastructure.Resources;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
using System.Threading;
using CREDIT.Application.DTO.Dto.Profile.Output;
using CREDIT.Auth.Infrastructure.Notification;
using CREDIT.Integration.Application.Services.Interfaces;

using IEmailNotification = CREDIT.Core.Notifications.IEmailNotification;
using ISmsNotification = CREDIT.Core.Notifications.ISmsNotification;
using CREDIT.Auth.Application.Services;
namespace CREDIT.CreditCard.Application.Services.UseCases
{
    //public class ProfileService : IProfileService
    //{
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly GlobalInfo _globalInfo;
    //    private readonly AppSettingsConfiguration _settings;
    //    private readonly CREDIT.Auth.Core.UnitOfWork.IUnitOfWork _unitOfWorkAuth;
    //    private readonly CREDIT.Auth.Core.Helpers.IUtilities _utilities;
    //    private readonly IOtpService _oTpService;
    //    private readonly IEmailNotification _mailSender;
    //    private readonly INotificationService _notificationService;
    //    private readonly IMobileVerificationService mobileVerificationService;
    //    public ProfileService(IUnitOfWork unitOfWork
    //        , GlobalInfo globalInfo
    //        , CREDIT.Auth.Core.UnitOfWork.IUnitOfWork unitOfWorkAuth
    //        , AppSettingsConfiguration settings         
    //        , CREDIT.Auth.Core.Helpers.IUtilities utilities
    //        , IOtpService oTpService
    //        , IEmailNotification mailSender
    //        , INotificationService notificationService
    //        , IMobileVerificationService mobileVerificationService
    //        )
    //    {
    //        this._unitOfWork = unitOfWork;
    //        this._globalInfo = globalInfo;
    //        this._unitOfWorkAuth = unitOfWorkAuth;
    //        this._settings = settings; 
    //        this._utilities = utilities;
    //        _oTpService = oTpService;
    //        _mailSender = mailSender;
    //        _notificationService = notificationService;
    //        this.mobileVerificationService = mobileVerificationService;
    //    }


    //    public async Task<IList<GetActiveUserFundingRequestOutputDto>> GetActiveUserFundingRequest(int productId , CancellationToken token)
    //    {
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId,token);
    //        if (user == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);

    //        var userLoans = await _unitOfWork.UserCreditCard. GetUserActiveFunding(user.Id, token);
    //        var activeFundingsData = new List<GetActiveUserFundingRequestOutputDto>();
    //        if (userLoans is null)
    //            return activeFundingsData;

    //        List<string> referncesList = new List<string>();
    //        userLoans.ToList().ForEach(x => referncesList.Add(x.ReferenceId));

    //        var activeFinalUserResponse = await _unitOfWork.FinalApprovalResponse.GetFinalApprovalReqAndResByUserId(user.Id, referncesList, productId , token);

    //        if (activeFinalUserResponse == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.RecordNotExist);


    //        activeFundingsData = userLoans.ToList().Select(x => new GetActiveUserFundingRequestOutputDto
    //        {
    //            FundingNo = x.QuotationNo,
    //            FundingStatusEnum = FundingStatusEnum.ActiveFunding,
    //            ProviderName = x.ProviderName,
    //            ReferenceId = x.ReferenceId

    //        }).ToList();

    //        foreach (var item in activeFundingsData)
    //        {
    //            Agreement agreement =await _unitOfWork.Agreement.GetByRefIdAsync(item.ReferenceId, token);
    //            if (agreement != null)
    //                item.AgreementFileUrl = Path.Combine(agreement.FilePath, agreement.FileName);

    //        }
    //        return activeFundingsData.ToList();
    //    }
    //    public async Task<GetUserStatisticsOutputDto> GetUserStatistics(int productId,CancellationToken token )
    //    {
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //        if (user == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);

    //        var UserFundingResponses = await _unitOfWork.FundingResponse.GetAllFundingByUserIdAsync(user.Id, productId, token);
    //        var UserSelectedFundingResponses = await _unitOfWork.ApprovementQueue.GetListOfQueueItemByUserId(user.Id, token);
    //        var UserTickets = await _unitOfWorkAuth.UserTickets.GetAllUserTickets(user.Id, token);
    //        var UserActiveLonas = await _unitOfWork.UserCreditCard. GetUserActiveFunding(user.Id, token);

    //        return new GetUserStatisticsOutputDto
    //        {
    //            UserActiveLoanCount = UserActiveLonas?.Count ?? 0,//signed by nafath.
    //            EndedPersonalLoanCount = "Soon",
    //            NewProductLoansCount = "Soon",
    //            UserSelectedQuotationsCount = UserSelectedFundingResponses?.Count() ?? 0,
    //            UserLatestQuotationsCount = UserFundingResponses?.Count() ?? 0,
    //            UserTicketsCount = UserTickets?.Count() ?? 0,
    //        };
    //    }
    //    public async Task<GetUserInfoOutputDto> GetUserInfo(CancellationToken token)
    //    {
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //        if (user == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);

    //        GetUserInfoOutputDto getUserInfo = new GetUserInfoOutputDto
    //        {
    //            UserMail = user.Email,
    //            UserName = user.UserName,
    //            UserPhone = user?.PhoneNumber?.Substring(4, 8),
    //        };
    //        return getUserInfo;
    //    }

    //    public async Task<List<GetProfileFundingOutPutDto>> GetLastUserFundingResponses(int productId, CancellationToken token)
    //    {
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //        if (user == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);

    //        var lastinquiry = await _unitOfWork.InquiryRequest.GetLastInquiryForClient(user.ClientId, productId, token);
    //        if (lastinquiry == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.InquiryNotFound);

    //        var LastclientQuotations = await _unitOfWork.FundingResponse.GetUserLastFundingByExternalId(lastinquiry.ExternalId, productId, token);
    //        if (LastclientQuotations == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.CanNotGetFunding);

    //        var quotations = new List<GetProfileFundingOutPutDto>();

    //        Mapper.MapperObject.Mapper.Map(LastclientQuotations, quotations, typeof(List<FundingResponse>), typeof(List<GetProfileFundingOutPutDto>));
    //        foreach (var item in quotations)
    //        {
    //            item.InquiryOutPut = new ProfileQuotationInquiryOutPut()
    //            {
    //                Allowances = lastinquiry.Allowances,
    //                ExternalId = lastinquiry.ExternalId,
    //                BaiscMonthlySalary = lastinquiry.BaiscMonthlySalary,
    //                ClientDateOfBirth = lastinquiry.ClientDateOfBirth,
    //                ClientIdExpiryDate = lastinquiry.ClientIdExpiryDate,
    //                ClientIdIssuePlace = lastinquiry.ClientIdIssuePlace,
    //                EducationCode = lastinquiry.EducationCode,
    //                OtherExpenses = lastinquiry.OtherExpenses,
    //                TypeOfSalary = lastinquiry.TypeOfSalary,
    //                JobSectorCode = lastinquiry.JobSectorCode,
    //                ClientId = lastinquiry.ClientId,
    //                TypeOfDwellingCode = lastinquiry.TypeOfDwellingCode
    //            };
    //        }
    //        return quotations;
    //    }

    //    public async Task<GetProfileFundingOutPutDto> GetLastUserFundingResponse(string referenceId, int productId, CancellationToken token)
    //    {
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //        if (user == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);

    //        var lastinquiry = await _unitOfWork.InquiryRequest.GetLastInquiryForClient(user.ClientId, productId, token);
    //        if (lastinquiry == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.InquiryNotFound);

    //        var LastclientQuotation = await _unitOfWork.FundingResponse.GetUserLastFundingByExternalIdAndReferenceId(lastinquiry.ExternalId, referenceId, productId, token);
    //        if (LastclientQuotation == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.CanNotGetFunding);

    //        var quotation = new GetProfileFundingOutPutDto();

    //        Mapper.MapperObject.Mapper.Map(LastclientQuotation, quotation, typeof(FundingResponse), typeof(GetProfileFundingOutPutDto));

    //        quotation.InquiryOutPut = new ProfileQuotationInquiryOutPut()
    //        {
    //            Allowances = lastinquiry.Allowances,
    //            ExternalId = lastinquiry.ExternalId,
    //            BaiscMonthlySalary = lastinquiry.BaiscMonthlySalary,
    //            ClientDateOfBirth = lastinquiry.ClientDateOfBirth,
    //            ClientIdExpiryDate = lastinquiry.ClientIdExpiryDate,
    //            ClientIdIssuePlace = lastinquiry.ClientIdIssuePlace,
    //            EducationCode = lastinquiry.EducationCode,
    //            OtherExpenses = lastinquiry.OtherExpenses,
    //            TypeOfSalary = lastinquiry.TypeOfSalary,
    //            JobSectorCode = lastinquiry.JobSectorCode,
    //            ClientId = lastinquiry.ClientId,
    //            TypeOfDwellingCode = lastinquiry.TypeOfDwellingCode
    //        };

    //        return quotation;
    //    }
    //}
}
