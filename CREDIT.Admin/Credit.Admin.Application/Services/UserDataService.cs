using Credit.Admin.Application.Dto.Provider;
using Credit.Admin.Application.Dto.UserDataDto;
using Credit.Admin.Application.Services.Interfaces;
using CREDIT.Core;
using CREDIT.Core.Dto.NQDI.Provider;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using DocumentFormat.OpenXml.Spreadsheet;
using Nest;
using NQDI.Admin.Application.Dto;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NQDI.Admin.Application.Services
{
    public class UserDataService : IUserDataService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo globalInfo;
        private readonly AppSettingsConfiguration appSettings;
        private readonly IYakeenService _YakeenService;
        private readonly IDakhleeService _dakhliService;
        private readonly ISimahService _simahService;
        public UserDataService(IUnitOfWork unitOfWork, GlobalInfo globalInfo, AppSettingsConfiguration appSettings, IYakeenService yakeenService, IDakhleeService dakhleeService, IDakhleeService dakhliService, ISimahService simahService)
        {
            this._unitOfWork = unitOfWork;
            this.globalInfo = globalInfo;
            this.appSettings = appSettings;
            _YakeenService = yakeenService;
            _dakhliService = dakhliService;
            _simahService = simahService;
        }

        public async Task<UserMainDataDTO> GetUserDataByClientId(string clientId, CancellationToken token)
        {
            UserMainDataDTO output = new UserMainDataDTO();
            User user = await GetUserMainData(clientId, output, token);
            await GetUserYakeenData(clientId, output, token);
            output.FullName = output.Yakeen.FirstNameT + " " + output.Yakeen.FatherNameT + " " + output.Yakeen.GrandFatherNameT + " " + output.Yakeen.FamilyNameT;
            await GetUserYakeenAddresses(clientId, output.Yakeen.DateOfBirth, output, token);
            await GetDakhli(clientId, output, token);
            await GetSimah(clientId, output, token);
            await GetInquiries(clientId, output, token);
            await GetInititalFundings(output, user.Id, token);
            await GetFinalFundings(output, user.Id, token);
            await GetSubmittedRequests(output, user.Id, token);
            return output;
        }



        private async Task GetInquiries(string clientId, UserMainDataDTO output, CancellationToken token)
        {
            List<InquiryRequest> inquiries = await _unitOfWork.InquiryRequest.GetInquiriesForClient(clientId, token);
            output.Inquiries = new List<InquiryRequest>();

            foreach (var item in inquiries)
            {
                InquiryRequest inquiry = new InquiryRequest
                {
                    ExternalId = item.ExternalId,
                    CreateDate = item.CreateDate,
                    BasicMonthlySalary = item.BasicMonthlySalary,
                    ClientDateOfBirth = item.ClientDateOfBirth,
                    ClientIdExpiryDate = item.ClientIdExpiryDate,
                    DateOfJoiningWork = item.DateOfJoiningWork,
                    FinancePeriod = item.FinancePeriod,
                    JobTitle = item.JobTitle,
                    LoanAmount = item.LoanAmount
                };
                output.Inquiries.Add(inquiry);
            }
        }
        private async Task GetInititalFundings(UserMainDataDTO output, string userId, CancellationToken token)
        {
            List<FundingResponse> inititalFundings = await _unitOfWork.FundingResponse.GetAllFundingsByUserIdAndTypeAsync(userId, true, token);
            output.InitialFundings = new List<FundingResponse>();

            foreach (var item in inititalFundings)
            {
                FundingResponse initialFunding = SetFundingResponse(item);
                output.InitialFundings.Add(initialFunding);
            }
        }
        private async Task GetFinalFundings(UserMainDataDTO output, string userId, CancellationToken token)
        {
            List<FundingResponse> inititalFundings = await _unitOfWork.FundingResponse.GetAllFundingsByUserIdAndTypeAsync(userId, false, token);
            output.FinalFundings = new List<FundingResponse>();

            foreach (var item in inititalFundings)
            {
                FundingResponse initialFunding = SetFundingResponse(item);
                output.FinalFundings.Add(initialFunding);
            }
        }
        private async Task GetSubmittedRequests(UserMainDataDTO output, string userId, CancellationToken token)
        {
            List<ApprovementQueue> requests = await _unitOfWork.ApprovementQueue.GetListOfQueueItemByUserId(userId, token);
            output.Requests = new List<ApprovementQueue>();

            foreach (var item in requests)
            {
                ApprovementQueue request = new ApprovementQueue {
                    CreateDate = item.CreateDate,
                    RequestStatus = item.RequestStatus,
                    ProviderName = item.ProviderName,                    
                };
                request.SetProcessedOn(item.ProccessedOn);

                output.Requests.Add(request);
            }
        }
        private static FundingResponse SetFundingResponse(FundingResponse item)
        {
            return new FundingResponse
            {
                ReferenceId = item.ReferenceId,
                ExternalId = item.ExternalId,
                CreateDate = item.CreateDate,
                ProviderName = item.ProviderName,

                MonthlyPayment = item.MonthlyPayment,
                AmountFinancing = item.AmountFinancing,
                TotalAmountFinancing = item.TotalAmountFinancing,
                MaxLimitOfFinancing = item.MaxLimitOfFinancing,
                AdminFees = item.AdminFees,
                AnnualInterest = item.AnnualInterest,
                FinancePeriod = item.FinancePeriod,
                ProfitRate = item.ProfitRate,
                LoanStartDate = item.LoanStartDate,
                LoanEndDate = item.LoanEndDate,
            };
        }
        private async Task<User> GetUserMainData(string clientId, UserMainDataDTO output, CancellationToken token)
        {
            var user = await this._unitOfWork.User.GetFirstOrDefault(clientId, token);

            output.ClientId = user.ClientId;
            output.Email = user.Email;
            output.Phone = user.PhoneNumber;

            return user;
        }
        private async Task GetUserYakeenData(string clientId, UserMainDataDTO output, CancellationToken token)
        {
            var yakeen = await _YakeenService.GetYakeenClient(clientId, token);
            output.Yakeen = new CREDIT.Integration.Application.Services.Yakeen.YakeenClientDTO();

            output.Yakeen.IdIssueDate = yakeen.IdIssueDate;
            output.Yakeen.IdExpirationDate = yakeen.IdExpirationDate;
            output.Yakeen.DateOfBirth = yakeen.DateOfBirth;            
            
            output.Yakeen.FirstNameT = yakeen.FirstNameT;
            output.Yakeen.FatherNameT = yakeen.FatherNameT;
            output.Yakeen.GrandFatherNameT = yakeen.GrandFatherNameT;            
            output.Yakeen.MiddelNameAr = yakeen.MiddelNameAr;
            output.Yakeen.LastNameAr = yakeen.LastNameAr;
            output.Yakeen.FamilyNameT = yakeen.FamilyNameT;

            output.Yakeen.MaritalStatusDescEn = yakeen.MaritalStatusDescEn;
            output.Yakeen.SexDescEn = yakeen.SexDescEn;            

        }
        private async Task GetUserYakeenAddresses(string clientId, string dateOfBirth, UserMainDataDTO output, CancellationToken token)
        {
            var yakeen = await _YakeenService.SaudiOrNonSaudiAddressByNin(clientId, dateOfBirth, token);
            output.Addresses = new List<Address>();

            foreach (var item in yakeen.Result.personNationalAddressInfo.Addresses)
            {
                Address address = new Address
                {
                    BuildingNumber = item.BuildingNumber,
                    City = item.City,
                    District = item.District,
                    Street = item.Street,
                    UnitNumber = item.UnitNumber,
                    
                };
                output.Addresses.Add(address);
            }
        }
        private async Task GetDakhli(string clientId, UserMainDataDTO output, CancellationToken token)
        {
            var dakhleeClient = await _dakhliService.GetAllDakhleeData(clientId, token);
            output.Dakhli = new List<DakhleeClient>();

            foreach (var item in dakhleeClient)
            {
                DakhleeClient dakhli = new DakhleeClient
                {                    
                    AgencyEmploymentDate = item.AgencyEmploymentDate,
                    AgencyName = item.AgencyName,
                    BankName = item.BankName,
                    BasicSalary = item.BasicSalary,
                    BasicWage = item.BasicWage,
                    CreateDate = item.CreateDate,
                    EmployeeJobTitle = item.EmployeeJobTitle,
                    HousingAllowance = item.HousingAllowance,
                    IsGoverment = item.IsGoverment,
                    NetSalary = item.NetSalary,
                    OtherAllowance = item.OtherAllowance,
                    TotalAllownces = item.TotalAllownces,
                    TotalDeductions = item.TotalDeductions,
                    WorkingMonths = item.WorkingMonths
                };
                output.Dakhli.Add(dakhli);
            }
        }

        private async Task GetSimah(string clientId, UserMainDataDTO output, CancellationToken token)
        {
            var simah = await _simahService.GetAllClientSimahReportsFromDB(clientId, token);
            output.simah = new List<SimahClient>();

            foreach (var report in simah)
            {
                SimahClient simahClient = new SimahClient
                {
                    CreateDate = report.CreateDate,
                    Score = report.Score,
                    CreditCardLoan = report.CreditCardLoan,
                    AutoleaseLoan = report.AutoleaseLoan,
                    BuyNowPayLater = report.BuyNowPayLater,
                    PersonalLoan = report.PersonalLoan,
                    PropertyLoan = report.PropertyLoan,
                    TotalLiablilites = report.TotalLiablilites,
                };
                output.simah.Add(simahClient);
            }
        }
    }
}
