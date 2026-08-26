using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using CREDIT.Core;
using CREDIT.Core.Dto.Integraion.Approval;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Dto.Integraion.SMS;
using CREDIT.Core.Dto.Funding.Output;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Notifications;
using CREDIT.Core.UnitOfWork;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections.Generic;
using System.Configuration.Provider;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
using CREDIT.Application.DTO.Dto.Profile.Output;
using System.Threading;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Infrastructure.Notification;
using CREDIT.Integration.Core.Enum;

using IEmailNotification = CREDIT.Core.Notifications.IEmailNotification;
using ISmsNotification = CREDIT.Core.Notifications.ISmsNotification;
using CREDIT.Auth.Application.Services;
using static QRCoder.PayloadGenerator;

namespace CREDIT.PersonalLoan.Application.Services.UseCases
{
    //public class ProfileService : IProfileService
    //{
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly GlobalInfo _globalInfo;
    //    private readonly AppSettingsConfiguration _settings;
    //    private readonly CREDIT.Auth.Core.UnitOfWork.IUnitOfWork _unitOfWorkAuth;
    //    private readonly CREDIT.Integration.Core.UnitOfWork.IUnitOfWork _unitOfWorkIntg;
    //    private readonly ISmsNotification _smsProvider;
    //    private readonly CREDIT.Auth.Core.Helpers.IUtilities _utilities;
    //    private readonly IOtpService _oTpService;
    //    private readonly IEmailNotification _mailSender;
    //    private readonly IMailCreator _mailCreator;
    //    private readonly INotificationService _notificationService;
    //    private readonly IMobileVerificationService mobileVerificationService;
    //    public ProfileService(IUnitOfWork unitOfWork
    //        , GlobalInfo globalInfo
    //        , CREDIT.Auth.Core.UnitOfWork.IUnitOfWork unitOfWorkAuth
    //        , CREDIT.Integration.Core.UnitOfWork.IUnitOfWork unitOfWorkIntg
    //        , AppSettingsConfiguration settings
    //        , ISmsNotification smsProvider
    //        , CREDIT.Auth.Core.Helpers.IUtilities utilities
    //        , IOtpService oTpService
    //        , IMailCreator mailCreator
    //        , IEmailNotification mailSender
    //        , INotificationService notificationService
    //        , IMobileVerificationService mobileVerificationService
    //        )
    //    {
    //        this._unitOfWork = unitOfWork;
    //        this._globalInfo = globalInfo;
    //        this._unitOfWorkAuth = unitOfWorkAuth;
    //        _unitOfWorkIntg = unitOfWorkIntg;
    //        this._settings = settings;
    //        this._smsProvider = smsProvider;
    //        this._utilities = utilities;
    //        _oTpService = oTpService;
    //        _mailCreator = mailCreator;
    //        _mailSender = mailSender;
    //        _notificationService = notificationService;
    //        this.mobileVerificationService = mobileVerificationService;
    //    }


    //    public async Task<IList<GetActiveUserFundingRequestOutputDto>> GetActiveUserFundingRequest(int ProductTypeId , CancellationToken token)
    //    {
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //        if (user == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);

    //        var userFinalApprovalResponses = await _unitOfWork.FinalApprovalResponse.GetFinalApprovalResponsesByUser(user.Id, ProductTypeId, token);
    //        var activeFundingsData = new List<GetActiveUserFundingRequestOutputDto>();

    //        if (userFinalApprovalResponses is null)
    //            return activeFundingsData;

    //        List<string> referncesList = new List<string>();

    //        var activeUserLoans = await _unitOfWork.UserLoan.GetUserActiveFunding(user.Id, ProductTypeId, token);

    //        if (!(activeUserLoans is null))
    //            activeUserLoans.ToList().ForEach(x => referncesList.Add(x.ReferenceId));

    //        var activeUserFinalApprovalResponses = userFinalApprovalResponses.Where(item => referncesList.Any(x => item.ReferenceId.Equals(x)));// has a user loan recored.
    //        var userFundingResponses = await _unitOfWork.FundingResponse.GetAllFundingByUserIdAndReference(user.Id, referncesList, ProductTypeId , token);
    //        List<long> FundingResponsesIds = new List<long>();
    //        activeUserFinalApprovalResponses.ToList().ForEach(x => FundingResponsesIds.Add(x.Id));
    //        var providerattachments = await _unitOfWork.FundingResponseAttachment.GetFundingResponseAttachmentsByFundingResponseId(FundingResponsesIds,token);

    //        foreach (var item in userFinalApprovalResponses)
    //        {
    //            var activeFundItem = new GetActiveUserFundingRequestOutputDto();
    //            activeFundItem.ProviderAttachments = new List<string>();
    //            if (providerattachments.Any())
    //            {
    //                foreach (var attachmentitem in providerattachments)
    //                {
    //                    activeFundItem.ProviderAttachments.Add(attachmentitem.AttachmentName);
    //                }
    //            }
    //            activeFundItem.FundingStartDate = item.LoanStartDate;
    //            activeFundItem.FundingEndDate = item.LoanEndDate;
    //            activeFundItem.FundingNo = item.QuotationNo;
    //            if (!(activeUserLoans is null))
    //            {
    //                activeFundItem.FundingStatusEnum = activeUserLoans.Any(x => x.ReferenceId.Equals(item.ReferenceId)) ?
    //                                              FundingStatusEnum.ActiveFunding : FundingStatusEnum.NotActive;
    //            }
    //            activeFundItem.ProviderName = item.FinalApprovalRequest.ProviderName;
    //            activeFundItem.FundingAmount = item.TotalAmountFinancing;
    //            Agreement agreement =await _unitOfWork.Agreement.GetByRefIdAsync(item.ReferenceId, token);
    //            if (agreement != null)
    //                activeFundItem.AgreementFileUrl = Path.Combine(agreement.FilePath, agreement.FileName);
    //            activeFundingsData.Add(activeFundItem);
    //        }
    //        return activeFundingsData.ToList();
    //    }
    //    public async Task<GetUserStatisticsOutputDto> GetUserStatistics(int ProductTypeId, CancellationToken token)
    //    {
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //        if (user == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);

    //        var UserFundingResponses = await _unitOfWork.FundingResponse.GetAllFundingByUserIdAsync(user.Id, ProductTypeId, token);
    //        var UserTickets = await _unitOfWorkAuth.UserTickets.GetAllUserTickets(user.Id, token);
    //        var UserActiveLonas = await _unitOfWork.UserLoan.GetUserActiveFunding(user.Id, ProductTypeId, token);

    //        return new GetUserStatisticsOutputDto
    //        {
    //            UserActiveLoanCount = UserActiveLonas?.Count ?? 0,//signed by nafath.
    //            EndedPersonalLoanCount = "Soon",
    //            NewProductLoansCount = "Soon",
    //            UserLatestQuotationsCount = UserFundingResponses?.Count() ?? 0,
    //            UserTicketsCount = UserTickets?.Count() ?? 0,
    //        };
    //    }
    //    public async Task<GetUserInfoOutputDto> GetUserInfo(CancellationToken token)
    //    {
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //        if (user == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);

    //        var yakeenClient = await _unitOfWorkIntg.YakeenClient.GetYakeenClient(user.ClientId, token);
    //        GetUserInfoOutputDto getUserInfo = new GetUserInfoOutputDto
    //        {
    //            UserMail = user.Email,
    //            UserName = yakeenClient is null ? string.Empty : yakeenClient?.FirstNameT + " " + yakeenClient?.FatherNameT,
    //            UserPhone = user?.PhoneNumber?.Substring(4, 8),
    //        };
    //        return getUserInfo;
    //    }
    //    private async Task<bool> SendOtpSms(string nin, string email, string mobile, string otp, SMSMethodEnum method, CancellationToken token)
    //    {
    //        try
    //        {
    //            UserOTP newOtp = UserOTP.CreateUserOTP(method.ToString(), nin, mobile, email, otp, _settings.ExpirySettings.OtpExpiryDateMinutes);
    //            var smsModel = SmsRequestDto.Create(
    //                    Email: email,
    //                    ProductType: (int)ProductTypeEnum.PersonalLoan,
    //                    QuotationNo: "",
    //                    SystemUrl: _settings.SystemUrl.ProfileUrl,
    //                    PhoneNumber: mobile,
    //                    MessageBody: otp,
    //                    SmsTemplate: "SMSUpdateUserInfo",
    //                    Otp: otp,
    //                    Provider: "",
    //                    Method: method.ToString(),
    //                    Module: ProductTypeEnum.PersonalLoan.ToString(),
    //                    Channel: "",
    //                    ReferenceId: nin,
    //                    LinkToBeShortened: "",
    //                    Status: "",
    //                    BankName: "");                 
    //            var smsOutput = await _smsProvider.SendSmsAsync(smsModel, token);
    //            if (smsOutput)
    //            {
    //                await _unitOfWorkAuth.UserOTP.AddAsync(newOtp, token);
    //                await _unitOfWorkAuth.CompleteAsync(token);
    //                return true;
    //            }
    //            return false;
    //        }
    //        catch (Exception e)
    //        {
    //            throw new AppException(ExceptionEnum.SendSmsFailed);
    //        }
    //    }

    //    public async Task<List<GetProfileFundingOutPutDto>> GetLastUserFundingResponses(int ProductTypeId, CancellationToken token)
    //    {
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //        if (user == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);

    //        var lastinquiry = await _unitOfWork.InquiryRequest.GetLastInquiryForClient(user.ClientId, ProductTypeId, token);
    //        if (lastinquiry == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.InquiryNotFound);

    //        var LastclientQuotations = await _unitOfWork.FundingResponse.GetUserLastFundingByExternalId(lastinquiry.ExternalId, ProductTypeId, token);
    //        if (LastclientQuotations == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.CanNotGetFunding);

    //        var quotations = new List<GetProfileFundingOutPutDto>();

    //        Mapper.MapperObject.Mapper.Map(LastclientQuotations, quotations, typeof(List<FundingResponse>), typeof(List<GetProfileFundingOutPutDto>));

    //        //foreach (var item in LastclientQuotations)
    //        //{
    //        //    foreach (var item2 in quotations)
    //        //    {
    //        //        if (item.ReferenceId == item2.ReferenceId)
    //        //        {
    //        //            //Mapper.MapperObject.Mapper.Map(item.Provider, item2, typeof(Provider), typeof(GetProfileFundingOutPut));
    //        //            item2.ProviderId = item.ProviderId;
    //        //        }
    //        //    }
    //        //}

    //        //var quotations =  Mapper.MapperObject.Mapper.Map<List<GetProfileFundingOutPut>>(LastclientQuotations);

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
    //                LoanAmount = lastinquiry.LoanAmount,
    //                ClientId = lastinquiry.ClientId,
    //                TypeOfDwellingCode = lastinquiry.TypeOfDwellingCode
    //            };
    //        }
    //        return quotations;
    //    }


    //    public async Task<GetProfileFundingOutPutDto> GetLastUserFundingResponse(string referenceId, int ProductTypeId, CancellationToken token)
    //    {
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId , token);
    //        if (user == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);

    //        var lastinquiry = await _unitOfWork.InquiryRequest.GetLastInquiryForClient(user.ClientId, ProductTypeId, token);
    //        if (lastinquiry == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.InquiryNotFound);

    //        var LastclientQuotation = await _unitOfWork.FundingResponse.GetUserLastFundingByExternalIdAndReferenceId(lastinquiry.ExternalId, referenceId, ProductTypeId, token);
    //        if (LastclientQuotation == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.CanNotGetFunding);

    //        var quotation = new GetProfileFundingOutPutDto();

    //        Mapper.MapperObject.Mapper.Map(LastclientQuotation, quotation, typeof(FundingResponse), typeof(GetProfileFundingOutPutDto));

    //        //foreach (var item in LastclientQuotations)
    //        //{
    //        //    foreach (var item2 in quotations)
    //        //    {
    //        //        if (item.ReferenceId == item2.ReferenceId)
    //        //        {
    //        //            //Mapper.MapperObject.Mapper.Map(item.Provider, item2, typeof(Provider), typeof(GetProfileFundingOutPut));
    //        //            item2.ProviderId = item.ProviderId;
    //        //        }
    //        //    }
    //        //}

    //        //var quotations =  Mapper.MapperObject.Mapper.Map<List<GetProfileFundingOutPut>>(LastclientQuotations);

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
    //            LoanAmount = lastinquiry.LoanAmount,
    //            ClientId = lastinquiry.ClientId,
    //            TypeOfDwellingCode = lastinquiry.TypeOfDwellingCode
    //        };

    //        return quotation;
    //    }
    //}
}
