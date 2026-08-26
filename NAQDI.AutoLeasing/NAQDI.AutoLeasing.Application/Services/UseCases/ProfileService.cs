using Microsoft.AspNetCore.Mvc;
using CREDIT.Core;
using CREDIT.Core.Dto.Funding.Output;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Notifications;
using CREDIT.AutoLeasing.Application.Services.UseCases;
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
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Auth.Application.Services;
using CREDIT.Auth.Infrastructure.Notification;

namespace CREDIT.AutoLeasing.Application.Services.UseCases
{
    //public class ProfileService : IProfileService
    //{
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly GlobalInfo _globalInfo;
    //    private readonly AppSettingsConfiguration _settings;
    //    private readonly CREDIT.Auth.Core.UnitOfWork.IUnitOfWork _unitOfWorkAuth;        
    //    private readonly CREDIT.Auth.Core.Helpers.IUtilities _utilities;
    //    private readonly IOtpService _oTpService;  
    //    private readonly INotificationService _notificationService;
    //    private readonly IMobileVerificationService mobileVerificationService;
    //    public ProfileService(IUnitOfWork unitOfWork
    //        , GlobalInfo globalInfo
    //        , CREDIT.Auth.Core.UnitOfWork.IUnitOfWork unitOfWorkAuth            
    //        , AppSettingsConfiguration settings
    //        , CREDIT.Auth.Core.Helpers.IUtilities utilities
    //        , IOtpService oTpService 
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
    //        _notificationService = notificationService;
    //        this.mobileVerificationService = mobileVerificationService;
    //    }


    //    public async Task<IList<GetActiveUserFundingRequestOutputDto>> GetActiveUserFundingRequest(int ProductTypeId, CancellationToken token)
    //    {
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId,token);
    //        if (user == null)
    //            throw new AppException(ExceptionEnum.UserNotFound);

    //        var userLoans = await _unitOfWork.UserVehcile.GetActiveUserVehcile(user.Id, ProductTypeId, token);
    //        var activeFundingsData = new List<GetActiveUserFundingRequestOutputDto>();
    //        if (userLoans is null)
    //            return activeFundingsData;

    //        List<string> referncesList = new List<string>();
    //        userLoans.ToList().ForEach(x => referncesList.Add(x.ReferenceId));

    //        var activeFinalUserResponse = await _unitOfWork.FinalApprovalResponse.GetFinalApprovalReqAndResByUserId(user.Id, referncesList, ProductTypeId, token);

    //        if (activeFinalUserResponse == null)
    //            throw new AppException( ExceptionEnum.RecordNotExist);


    //        //foreach (var item in activeFinalUserResponse)
    //        //{
    //            activeFundingsData = userLoans.ToList().Select(x => new GetActiveUserFundingRequestOutputDto
    //            {
    //                FundingNo = x.QuotationNo,
    //                FundingStatusEnum = FundingStatusEnum.ActiveFunding,
    //                ProviderName = x.ProviderName
    //            }).ToList();

    //        foreach (var item in activeFundingsData)
    //        {
    //            Agreement agreement =await _unitOfWork.Agreement.GetByRefIdAsync(item.ReferenceId, token);
    //            if (agreement != null)
    //                item.AgreementFileUrl = Path.Combine(agreement.FilePath, agreement.FileName);

    //        }
    //        //}
    //        return activeFundingsData.ToList();
    //    }
    //    public async Task<GetUserStatisticsOutputDto> GetUserStatistics(int ProductTypeId, CancellationToken token)
    //    {
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //        if (user == null)
    //            throw new AppException(ExceptionEnum.UserNotFound);

    //        var UserFundingResponses = await _unitOfWork.FundingResponse.GetAllFundingByUserIdAsync(user.Id, ProductTypeId, token);
    //        var UserTickets = await _unitOfWorkAuth.UserTickets.GetAllUserTickets(user.Id, token);
    //        var UserActiveLonas = await _unitOfWork.UserVehcile.GetActiveUserVehcile(user.Id, ProductTypeId, token);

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
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId , token);
    //        if (user == null)
    //            throw new AppException( ExceptionEnum.UserNotFound);

    //        GetUserInfoOutputDto getUserInfo = new GetUserInfoOutputDto
    //        {
    //            UserMail = user.Email,
    //            UserName = user.UserName,
    //            UserPhone = user?.PhoneNumber?.Substring(4, 8),
    //        };
    //        return getUserInfo;
    //    }

    //    public async Task<List<GetProfileFundingOutPutDto>> GetLastUserFundingResponses(int ProductTypeId, CancellationToken token)
    //    {
    //        List<GetProfileFundingOutPutDto> output = new List<GetProfileFundingOutPutDto>();
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //        if (user == null)
    //            throw new AppException(ExceptionEnum.UserNotFound);

    //        var lastinquiry = await _unitOfWork.InquiryRequest.GetLastInquiryWithRelatedDataForClient(user.ClientId, ProductTypeId, token);
    //        if (lastinquiry == null)
    //            throw new AppException(ExceptionEnum.InquiryNotFound);

    //        var LastclientQuotations = await _unitOfWork.FundingResponse.GetUserLastFundingByExternalId(lastinquiry.ExternalId, ProductTypeId , token);
    //        if (LastclientQuotations == null)
    //            throw new AppException(ExceptionEnum.CanNotGetFunding);

    //        Mapper.MapperObject.Mapper.Map(LastclientQuotations , output, typeof(FundingResponse) , typeof(GetProfileFundingOutPutDto));
    //        if ( (LastclientQuotations.Count > 0))
    //        {
    //            foreach (var item in LastclientQuotations)
    //            { 
    //                var vehicleId =item.FundingRequest.SelectedVehicleId.Value;
    //                var vehicleDetail = await _unitOfWork.VehicleDetail.GetVehicleDetailByRequestId(vehicleId, token);
    //                foreach (var detail in output)
    //                {
    //                    if (detail.ReferenceId  == item.ReferenceId)
    //                    {
    //                        detail.VehicleDetail = new VehicleDetailOutputDto
    //                        {
    //                            VehicleModelCode = vehicleDetail.VehicleModel.Code,
    //                            VehicleMakerCode = vehicleDetail.VehicleMaker.Code,
    //                            VehicleModelYear = vehicleDetail.VehicleModelYear,
    //                            VehicleValue = vehicleDetail.VehicleValue,
    //                            StructureNo = vehicleDetail.VehicleChassisNumber
    //                        };

    //                        detail.InquiryOutPut = new ProfileQuotationInquiryOutPut()
    //                        {
    //                            Allowances = lastinquiry.Allowances,
    //                            ExternalId = lastinquiry.ExternalId,
    //                            BaiscMonthlySalary = lastinquiry.BaiscMonthlySalary,
    //                            ClientDateOfBirth = lastinquiry.ClientDateOfBirth,
    //                            ClientIdExpiryDate = lastinquiry.ClientIdExpiryDate,
    //                            ClientIdIssuePlace = lastinquiry.ClientIdIssuePlace,
    //                            EducationCode = lastinquiry.EducationCode,
    //                            OtherExpenses = lastinquiry.OtherExpenses,
    //                            TypeOfSalary = lastinquiry.TypeOfSalary,
    //                            JobSectorCode = lastinquiry.JobSectorCode,
    //                            ClientId = lastinquiry.ClientId,
    //                            TypeOfDwellingCode = lastinquiry.TypeOfDwellingCode
    //                        };
    //                    }
    //                }
    //            }
    //        }
    //        return output;
    //    }

    //    public async Task<GetProfileFundingOutPutDto> GetLastUserFundingResponses(string referenceId, int ProductTypeId, CancellationToken token)
    //    {
    //        GetProfileFundingOutPutDto output = new GetProfileFundingOutPutDto();
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //        if (user == null)
    //            throw new AppException(ExceptionEnum.UserNotFound);

    //        var lastinquiry = await _unitOfWork.InquiryRequest.GetLastInquiryWithRelatedDataForClient(user.ClientId, ProductTypeId, token);
    //        if (lastinquiry == null)
    //            throw new AppException(ExceptionEnum.InquiryNotFound);

    //        var LastclientQuotation = await _unitOfWork.FundingResponse.GetUserLastFundingByExternalIdAndReferenceId(lastinquiry.ExternalId, referenceId, ProductTypeId , token);
    //        if (LastclientQuotation == null)
    //            throw new AppException(ExceptionEnum.CanNotGetFunding);

    //        Mapper.MapperObject.Mapper.Map(LastclientQuotation, output, typeof(FundingResponse), typeof(GetProfileFundingOutPutDto));


    //                var vehicleId = LastclientQuotation.FundingRequest.SelectedVehicleId.Value;
    //                var vehicleDetail = await _unitOfWork.VehicleDetail.GetVehicleDetailByRequestId(vehicleId, token);

    //                    if (output.ReferenceId == LastclientQuotation.ReferenceId)
    //                    {
    //            output.VehicleDetail = new VehicleDetailOutputDto
    //                        {
    //                            VehicleModelCode = vehicleDetail.VehicleModel.Code,
    //                            VehicleMakerCode = vehicleDetail.VehicleMaker.Code,
    //                            VehicleModelYear = vehicleDetail.VehicleModelYear,
    //                            VehicleValue = vehicleDetail.VehicleValue,
    //                            StructureNo = vehicleDetail.VehicleChassisNumber
    //                        };

    //            output.InquiryOutPut = new ProfileQuotationInquiryOutPut()
    //                        {
    //                            Allowances = lastinquiry.Allowances,
    //                            ExternalId = lastinquiry.ExternalId,
    //                            BaiscMonthlySalary = lastinquiry.BaiscMonthlySalary,
    //                            ClientDateOfBirth = lastinquiry.ClientDateOfBirth,
    //                            ClientIdExpiryDate = lastinquiry.ClientIdExpiryDate,
    //                            ClientIdIssuePlace = lastinquiry.ClientIdIssuePlace,
    //                            EducationCode = lastinquiry.EducationCode,
    //                            OtherExpenses = lastinquiry.OtherExpenses,
    //                            TypeOfSalary = lastinquiry.TypeOfSalary,
    //                            JobSectorCode = lastinquiry.JobSectorCode,
    //                            ClientId = lastinquiry.ClientId,
    //                            TypeOfDwellingCode = lastinquiry.TypeOfDwellingCode
    //                        };
    //                    }
                   
               
           
    //        return output;
    //    }

    //}
}
