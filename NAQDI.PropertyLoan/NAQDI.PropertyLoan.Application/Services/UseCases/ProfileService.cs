
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Core;
using CREDIT.Core.Dto.Integraion.SMS;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Notifications;
using CREDIT.PropertyLoan.Application.Services.UseCases;
using CREDIT.Core.UnitOfWork;
using CREDIT.Infrastructure.Resources;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Application.DTO.Dto.Profile.Output;
using System.Threading;
using CREDIT.Integration.Application.Services;
using CREDIT.Auth.Infrastructure.Notification;
using CREDIT.Integration.Core.Enum;

using IEmailNotification = CREDIT.Core.Notifications.IEmailNotification;
using ISmsNotification = CREDIT.Core.Notifications.ISmsNotification;
using CREDIT.Auth.Application.Services;
using CREDIT.Core.Entities.Providers;
using static QRCoder.PayloadGenerator;

namespace CREDIT.PropertyLoan.Application.Services.UseCases
{
    //public class ProfileService : IProfileService
    //{
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly GlobalInfo _globalInfo;
    //    private readonly AppSettingsConfiguration _settings;
    //    private readonly CREDIT.Integration.Core.UnitOfWork.IUnitOfWork _unitOfWorkIntegration;
    //    private readonly CREDIT.Auth.Core.UnitOfWork.IUnitOfWork _unitOfWorkAuth;
    //    private readonly ISmsNotification _smsProvider;
    //    private readonly CREDIT.Auth.Core.Helpers.IUtilities _utilities;
    //    private readonly IOtpService _oTpService;
    //    private readonly IEmailNotification _mailSender; 
    //    private readonly INotificationService _notificationService;
    //    private readonly IMobileVerificationService mobileVerificationService;
    //    public ProfileService(IUnitOfWork unitOfWork
    //        , GlobalInfo globalInfo
    //        , CREDIT.Integration.Core.UnitOfWork.IUnitOfWork unitOfWorkIntegration
    //        , CREDIT.Auth.Core.UnitOfWork.IUnitOfWork unitOfWorkAuth
    //        , AppSettingsConfiguration settings
    //        , ISmsNotification smsProvider
    //        , CREDIT.Auth.Core.Helpers.IUtilities utilities
    //        , IOtpService oTpService 
    //        , IEmailNotification mailSender
    //        , INotificationService notificationService
    //        , IMobileVerificationService mobileVerificationService
    //        )
    //    {
    //        this._unitOfWork = unitOfWork;
    //        this._globalInfo = globalInfo;
    //        this._unitOfWorkIntegration = unitOfWorkIntegration;
    //        this._unitOfWorkAuth = unitOfWorkAuth;
    //        this._settings = settings;
    //        this._smsProvider = smsProvider;
    //        this._utilities = utilities;
    //        _oTpService = oTpService; 
    //        _mailSender = mailSender;
    //        _notificationService = notificationService;
    //        this.mobileVerificationService = mobileVerificationService;
    //    }

     
    //    public async Task<IList<GetActiveUserFundingRequestOutputDto>> GetActiveUserFundingRequest(int ProductTypeId, CancellationToken token)
    //    {
    //        var user = await  _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //        if (user == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);

    //        var userLoans = await _unitOfWork.UserLoan.GetUserActiveFunding(user.Id, ProductTypeId , token);
    //        var activeFundingsData = new List<GetActiveUserFundingRequestOutputDto>();
    //        if (userLoans is null)
    //            return activeFundingsData;

    //        List<string> referncesList = new List<string>();
    //        userLoans.ToList().ForEach(x => referncesList.Add(x.ReferenceId));

    //        var activeFinalUserResponse = await _unitOfWork.FinalApprovalResponse.GetFinalApprovalReqAndResByUserId(user.Id, referncesList, ProductTypeId , token);

    //        if (activeFinalUserResponse == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.RecordNotExist);


    //        foreach (var item in activeFinalUserResponse)
    //        {
    //            activeFundingsData = (List<GetActiveUserFundingRequestOutputDto>)userLoans.ToList().Select(x => new GetActiveUserFundingRequestOutputDto
    //            {
    //                FundingStartDate = x.DeliverDate,
    //                FundingEndDate = x.DeliverDate.AddYears(5),
    //                FundingNo = x.QuotationNo,
    //                FundingStatusEnum = FundingStatusEnum.ActiveFunding,
    //                ProviderName = x.ProviderName,
    //                //RestDaysTillFundingEnd = (item.TimeOfDeposited.Day - x.AmountTransferedDate.Day),
    //                FundingAmount = x.LoanAmount
    //            });
    //        }
    //        return activeFundingsData.ToList();
    //    }
    //    public async Task<GetUserStatisticsOutputDto> GetUserStatistics(int productTypeId, CancellationToken token)
    //    {
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId,token);
    //        if (user == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);

    //        var UserFundingResponses = await _unitOfWork.FundingResponse.GetAllFundingByUserIdAsync(user.Id, productTypeId , token);
    //        var UserSelectedFundingResponses = await _unitOfWork.ApprovementQueue.GetListOfQueueItemByUserId(user.Id, token);
    //        var UserTickets = await _unitOfWorkAuth.UserTickets.GetAllUserTickets(user.Id, token);
    //        var UserActiveLonas = await _unitOfWork.UserLoan.GetUserActiveFunding(user.Id, productTypeId, token);

    //        return new GetUserStatisticsOutputDto
    //        {
    //            UserActiveLoanCount = UserActiveLonas?.Count ?? 0,//signed by nafath.
    //            EndedPropertyLoanCount = 0,
    //            NewProductLoansCount = "Soon", 
    //            UserSelectedQuotationsCount = UserSelectedFundingResponses?.Count() ?? 0,
    //            UserLatestQuotationsCount = UserFundingResponses?.Count() ?? 0,
    //            UserTicketsCount = UserTickets?.Count() ?? 0,
    //        };
    //    }
    //    public async Task<GetUserInfoOutputDto> GetUserInfo( CancellationToken token)
    //    {
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //        if (user == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);

    //        var yakeenClient = await _unitOfWorkIntegration.YakeenClient.GetYakeenClient(user.ClientId, token);
    //        GetUserInfoOutputDto getUserInfo = new GetUserInfoOutputDto
    //        {
    //            UserMail = user.Email,
    //            UserName = yakeenClient is null ? string.Empty : yakeenClient?.FirstNameT +" "+ yakeenClient?.FatherNameT,
    //            UserPhone =  user?.PhoneNumber?.Substring(4, 8),
    //        };
    //        return getUserInfo;
    //    }
    //      }
}
