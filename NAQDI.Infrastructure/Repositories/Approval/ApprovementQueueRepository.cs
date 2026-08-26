using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core;
using CREDIT.Core.Dto;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.CREDIT.Lookups.Property;
using CREDIT.Core.Entities.CREDIT.Lookups.Vehicle;
using CREDIT.Core.Entities.Dto;
using CREDIT.Core.Entities.Logs.Logging;
using CREDIT.Core.Entities.NQDI.Statistics;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Approval;
using CREDIT.Core.Resources;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Helpers;
using CREDIT.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;

namespace CREDIT.Infrastructure.Repositories.Approval
{
    public class ApprovementQueueRepository : Repository<ApprovementQueue>, IApprovementQueueRepository
    {
        private readonly DbSet<ApprovementQueue> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;
        private readonly string _securityManager; // Store SecurityManager securely

        public ApprovementQueueRepository(NaqdiContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<ApprovementQueue>();
            this._globalInfo = globalInfo;
            this._globalInfo = globalInfo;
            _settings = settings;
            _securityManager = _settings?.Settings?.SecurityManager
                ?? throw new InvalidOperationException("SecurityManager configuration is missing");

            if (string.IsNullOrWhiteSpace(_securityManager))
            {
                throw new InvalidOperationException("SecurityManager cannot be empty");
            }
        }
        public async Task<ApprovementQueue> GetFirstOrDefault(string refId, CancellationToken token)
        {
            return await Context.ApprovementQueue.Where(p => p.ReferenceId == refId).FirstOrDefaultAsync(token);
        }
        public async Task<ApprovementQueue> GetFirstOrDefault(long Id, CancellationToken token)
        {
            return await Context.ApprovementQueue.Where(p => p.Id == Id).FirstOrDefaultAsync(token);
        }

        public async Task<List<ApprovementQueue>> GetListOfQueueItemByProvider(int ProductTypeId, CancellationToken token)
        {
            return await Context.ApprovementQueue.Where(p =>
            p.ErrorCode != (int)StatusCodeEnum.Success &&
            //p.ErrorCode != 0 && 
            p.ProcessingTries < _settings.BackgroundServiceSettings.MaxTries &&
            p.ProccessedOn == null &&
            p.ProductTypeId == ProductTypeId &&
            p.Provider.ProviderTypeId == (int)ProviderTypeEnum.Integration //|| p.Provider.ProviderTypeId == (int)ProviderTypeEnum.Dashboard
            ).OrderByDescending(x => x.CreateDate).ToListAsync(token);
        }

        public async Task<List<ApprovementQueue>> GetActiveFundings(string clientId, int CanGetFundingHours, CancellationToken token)
        {
            var logs = await (from q in Context.ApprovementQueue
                              join i in Context.InquiryRequest
                              on q.ExternalId equals i.ExternalId

                              where i.ClientId == clientId
                              where q.CreateDate.AddHours(CanGetFundingHours) > System.DateTime.Now

                              orderby q.CreateDate descending
                              select q).Include(x => x.ProductType).ToListAsync(token);

            return logs;
        }
        public async Task<List<ApprovementQueue>> GetListOfQueueItemByUserId(string userId, CancellationToken token)
        {
            return await Context.ApprovementQueue.Where(x => x.CreateUser == userId).ToListAsync(token);
        }
        public async Task<ApprovementQueue> GetListOfLast24HoursQueueItemByUserIdProductId(string userId, int productTypeId, CancellationToken token)
        {
            var last24Hours = DateTime.Now.AddHours(-24);
            // return await Context.ApprovementQueue.Where(x => x.CreateUser == userId && x.CreateDate >= last24Hours && x.ProductTypeId == productTypeId).FirstOrDefaultAsync(token);
            return await Context.ApprovementQueue.Where(x => x.CreateUser == userId && x.ProductTypeId == productTypeId && x.RequestStatus == null).FirstOrDefaultAsync(token);
        }


        //public async Task<int> UpdateRequestStatusByExternalIdAsync(string referenceId, string RejectionReason, RequestStatusEnum status, CancellationToken token)
        //{
        //    var updatedCount = await Context.Database.ExecuteSqlInterpolatedAsync(
        //        $"UPDATE ApprovementQueue SET RequestStatus = {status},ReasonOfDecision={RejectionReason} WHERE ReferenceId = {externalId}",
        //        token);

        //    return updatedCount; // Number of rows affected
        //}

        public async Task<int> UpdateRequestStatusByExternalIdAsync(string refrenceId, string rejectionReason, RequestStatusEnum status, CancellationToken token)
        {
            // Find the entity by ExternalId
            var queueItem = await Context.ApprovementQueue
                .SingleOrDefaultAsync(q => q.ReferenceId == refrenceId, token);

            if (queueItem == null)
            {
                return 0; // No row found
            }

            // Update properties
            queueItem.RequestStatus = status.ToString();
            queueItem.ReasonOfDecision = rejectionReason;

            // Save changes
            return await Context.SaveChangesAsync(token); // Returns number of rows affected
        }
        //public async Task<int> UpdatePaymentStatusByExternalIdAsync(string externalId,bool isPaymentUsed,CancellationToken token)
        //{
        //    var updatedCount = await Context.Database.ExecuteSqlInterpolatedAsync(
        //      $@"UPDATE [Aprv].[ApprovementQueue] SET IsPaymentUsedForRequest = {isPaymentUsed} WHERE ExternalId = {externalId}", token);

        //    return updatedCount; // Number of rows affected
        //}

        public async Task<int> UpdatePaymentStatusByExternalIdAsync(string externalId, bool isPaymentUsed, CancellationToken token)
        {
            // Find the matching record
            var queueItem = await Context.ApprovementQueue
                .SingleOrDefaultAsync(q => q.ExternalId == externalId, token);

            if (queueItem == null)
                return 0; // Nothing to update

            // Update the property
            queueItem.IsPaymentUsedForRequest = isPaymentUsed;

            // Save changes to database
            return await Context.SaveChangesAsync(token);
        }

        public async Task<bool> GetIsPaymentUsedByUserIdAsync(string userId, CancellationToken token)
        {
            var resultOfQuery = await Context.ApprovementQueue
               .Where(q => q.CreateUser == userId && q.IsPaymentUsedForRequest == false)
               // cast to nullable in case not found
               .ToListAsync(token);
            return resultOfQuery.Count > 0 ? false : true; // returns true, false, or null if not found
        }

        public async Task<ApprovementQueue> GetQueueItemByExternalId(string externalId, CancellationToken token)
        {
            return await Context.ApprovementQueue.Where(p => p.ExternalId == externalId).FirstOrDefaultAsync(token);

        }
        public async Task<ApprovementQueue> GetQueueItemByExternalAndReferenceId(string externalId, string referenceId, CancellationToken token)
        {
            return await Context.ApprovementQueue.Where(p => p.ExternalId == externalId && p.ReferenceId == referenceId).FirstOrDefaultAsync(token);

        }
        public async Task<ApprovementQueue> GetByClientId(string clientID, CancellationToken token)
        {
            return await Context.ApprovementQueue.Where(p => p.User.ClientId == clientID).FirstOrDefaultAsync(token);
        }

        public async Task<List<ApprovementQueue>> GetNewRequests(int? productTypeId, int? providerId, CancellationToken token)
        {
            var data = await (from q in Context.ApprovementQueue

                              where (providerId.HasValue ? q.ProviderId == providerId : true)
                              where (productTypeId.HasValue ? q.ProductTypeId == productTypeId : true)
                              where q.ProccessedOn == null
                              where q.IsCancelled == false

                              orderby q.CreateDate descending
                              select q).ToListAsync(token);

            return data;
        }
        public async Task<List<ApprovementQueue>> GetDoneRequests(int? productTypeId, int? providerId, CancellationToken token)
        {
            var data = await (from q in Context.ApprovementQueue

                              where (providerId.HasValue ? q.ProviderId == providerId : true)
                              where (productTypeId.HasValue ? q.ProductTypeId == productTypeId : true)
                              where q.ProccessedOn.HasValue
                              where q.IsCancelled == false

                              orderby q.CreateDate descending
                              select q).ToListAsync(token);

            return data;
        }
        public async Task<List<ApprovementQueue>> GetCanceledRequests(int? productTypeId, int? providerId, CancellationToken token)
        {
            var data = await (from q in Context.ApprovementQueue

                              where (providerId.HasValue ? q.ProviderId == providerId : true)
                              where (productTypeId.HasValue ? q.ProductTypeId == productTypeId : true)
                              where q.IsCancelled == true

                              orderby q.CreateDate descending
                              select q).ToListAsync(token);

            return data;
        }
        private IQueryable<dynamic> BuildApprovementQueueDashboardUSerQuery(int? providerId = null, string referenceId = null, string productIds = null)
        {
            Serilog.Log.Information("OS: BuildApprovementQueueDashboardUSerQuery is going to be execute with Provider Id: " + providerId);
            try
            {
                var query =

                from q in Context.ApprovementQueue

                where (providerId == null || q.ProviderId == providerId) &&
                      (referenceId == null || q.ReferenceId == referenceId) && (productIds.Contains(q.ProductTypeId.ToString()))

                join f in Context.FundingResponse
                    on q.FundingResponseId equals f.Id

                join u in Context.User
                    on q.CreateUser equals u.CreateUser

                join p in Context.ProductType
                    on q.ProductTypeId equals p.Id

                // 👇 FIRST Yakeen record per user
                let y = Context.YakeenClients
                    .Where(x => x.ClientId == u.ClientId)
                    .FirstOrDefault()

                // 👇 FIRST Dakhlee record per user
                let d = Context.DakhleeClients
                    .Where(x => x.ClientId == u.ClientId)
                    .FirstOrDefault()

                // 👇 FIRST request user per queue
                let requestUser = Context.ApprovementRequestUser
                    .Where(x => x.ApprovementQueueId == q.Id)
                    .Select(x => x.UserId)
                    .FirstOrDefault()

                // CONDITIONAL joins 
                join fr in Context.FundingRequest
                    on f.FundingRequestId equals fr.Id into frGroup
                from fr in frGroup.DefaultIfEmpty()

                join i in Context.InquiryRequest
                    on fr.InquiryId equals i.Id into iGroup
                from i in iGroup.DefaultIfEmpty()

                join vm in Context.VehicleModel.AsNoTracking()
                    on i.VehicleModelId equals vm.Id into vmGroup
                from vm in vmGroup.DefaultIfEmpty()

                join maker in Context.VehicleMaker.AsNoTracking()
                    on i.VehicleMakerId equals maker.Id into makerGroup
                from maker in makerGroup.DefaultIfEmpty()

                join supplier in Context.VehicleSupplier.AsNoTracking()
                    on i.VehicleSupplierId equals supplier.Id into supplierGroup
                from supplier in supplierGroup.DefaultIfEmpty()


                join propertyType in Context.ResidentialType.AsNoTracking()
                   on i.ResidentialTypeId equals propertyType.Id into propertyTypeGroup
                from propertyType in propertyTypeGroup.DefaultIfEmpty()


                    // Added Loan Purpose//

                join personalPurpose in Context.PersonalLoansProduct.AsNoTracking()
                on i.PersonalLoansProductTypeId equals personalPurpose.Id into personalPurposeGroup
                from personalPurpose in personalPurposeGroup.DefaultIfEmpty()

                join propertyPurpose in Context.PropertyLoansProduct.AsNoTracking()
                on i.PropertyLoansProductTypeId equals propertyPurpose.Id into propertyPurposeGroup
                from propertyPurpose in propertyPurposeGroup.DefaultIfEmpty()


                    // Added Loan Purpose//

                where (providerId == null || q.ProviderId == providerId) &&
                              (referenceId == null || q.ReferenceId == referenceId)
                              && requestUser == _globalInfo.UserId

                let driver = Context.AdditionalDriver
                             .Where(x => x.InquiryRequestId == i.Id)
                             .Select(x => new
                             {
                                 x.DriverId,
                                 x.DateOfBirth,
                             })
                             .FirstOrDefault()

                select new
                {
                    Id = q.Id,
                    ProductTypeId = q.ProductTypeId,
                    ProcessedOn = q.ProccessedOn,
                    IsCancelled = q.IsCancelled,
                    CancelationDate = q.CancelationDate,
                    FundingResponseId = q.FundingResponseId,
                    ExternalId = q.ExternalId,
                    ReferenceId = q.ReferenceId,

                    QuotationNo = f.QuotationNo,
                    QuotationExpiryDate = f.QuotationExpiryDate,
                    MaxLimitOfFinancing = f.MaxLimitOfFinancing,
                    AdminFees = f.AdminFees,
                    LoanStartDate = f.LoanStartDate,
                    LoanEndDate = f.LoanEndDate,
                    AnnualInterest = f.AnnualInterest,
                    AmountFinancing = f.AmountFinancing,
                    TotalAmountFinancing = f.TotalAmountFinancing,
                    MonthlyPayment = f.MonthlyPayment,
                    ProfitRate = f.ProfitRate,
                    FinancePeriod = i.FinancePeriod,//f.FinancePeriod,
                    InterestRateType = f.InterestRateType,
                    ThereIsAccount = f.ThereIsAccount,
                    SalaryAccount = f.SalaryAccount,
                    RequiredOpenAccount = f.RequierdOpenAccount,
                    CreditCardDescription = f.CreditCardDescription,
                    CreditCardFeatures = f.CreditCardFeatures,
                    CreditCardName = f.CreditCardName,
                    CreditCardsProductTypeId = f.CreditCardsProductTypeId,
                    // DownPayments = f.DownPayments,
                    FinalPayments = f.FinalPayments,
                    FirstPayment = f.FirstPayment,

                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,

                    ClientId = y.ClientId,
                    FirstNameT = y.FirstNameT,
                    FatherNameT = y.FatherNameT,
                    GrandFatherNameT = y.GrandFatherNameT,
                    FamilyNameT = y.FamilyNameT,
                    SexDescEn = y.SexDescEn,
                    DateOfBirth = y.DateOfBirth,
                    MaritalStatusDescEn = y.MaritalStatusDescEn,
                    IdIssuePlaceDescEN = y.IdIssuePlaceDescEN,
                    IdIssueDate = y.IdIssueDate,
                    IdExpirationDate = y.IdExpirationDate,

                    IsGovernment = d.IsGoverment,
                    // Keep encrypted strings - will decrypt after materialization
                    BasicWage = d.BasicWage,
                    HousingAllowance = d.HousingAllowance,
                    OtherAllowance = d.OtherAllowance,
                    WorkingMonths = d.WorkingMonths ?? "0",
                    EmploymentStatus = d.IsActive.HasValue ? (d.IsActive.Value ? "Active" : "Inactive") : "Unknown",
                    AgencyCode = d.AgencyCode,//
                    AgencyName = d.AgencyName,//
                    AccountNumber = d.AccountNumber,//
                    BankCode = d.BankCode,//
                    BankName = d.BankName,//
                    EmployeeJobNumber = d.EmployeeJobNumber,//
                    EmployeeJobTitle = d.EmployeeJobTitle,//
                    AgencyEmploymentDate = d.AgencyEmploymentDate,//
                    PayMonth = d.PayMonth,
                    BasicSalary = d.BasicSalary,
                    TotalAllowences = d.TotalAllownces,
                    TotalDeductions = d.TotalDeductions,
                    NetSalary = d.NetSalary,

                    ProductTypeName = p.NameEn,
                    RequestStatus = q.RequestStatus,
                    //UserName = s.UserId ?? null
                    UserName = requestUser ?? null,

                    //Vehicle Financing Details//
                    VehicleModel = vm.NameEn ?? null,
                    VehicleMaker = maker.NameEn ?? null,
                    VehicleSupplier = supplier.NameEn ?? null,
                    VehicleModelYear = i.VehicleModelYear ?? null,
                    VehicleColor = i.VehicleColor ?? null,
                    DownPayments = i.DownPaymentAmount,
                    //Property Financing details//
                                
                    PropertyValue = i.PropertyValue,
                    PropertyType = propertyType.NameEn ?? null,
                    OwnerNationalId = i.OwnerNationalId,
                    OwnerPhoneNo = i.OwnerPhoneNo,
                    SAQNo = i.SAQNo,
                    SAQDate = i.SAQDate,
                    DriverId = driver.DriverId ?? null,
                    DriverDOB = driver.DateOfBirth ?? null,

                    PersonalLoanPurpose = personalPurpose.NameEn ?? null,
                    PropertyLoanPurpose = propertyPurpose.NameEn ?? null
                };

                return query.Distinct();

            }
            catch (Exception ex)
            {
                Serilog.Log.Error("OS: BuildApprovementQueueDashboardUSerQuery Exception is " + ex.InnerException);
                throw;
            }
            
        }
        private IQueryable<dynamic> BuildApprovementQueueQuery(int? providerId = null, string referenceId = null, string productIds = null)
        {
            Serilog.Log.Information("OS: BuildApprovementQueueQuery is going to be execute with Provider Id: " + providerId);
            try
            {
                dynamic query;
                {
                    query = from q in Context.ApprovementQueue

                            where (providerId == null || q.ProviderId == providerId) &&
                                  (referenceId == null || q.ReferenceId == referenceId) && (productIds.Contains(q.ProductTypeId.ToString()))

                            join f in Context.FundingResponse
                                on q.FundingResponseId equals f.Id

                            join u in Context.User
                                on q.CreateUser equals u.CreateUser

                            join p in Context.ProductType
                                on q.ProductTypeId equals p.Id

                            // 👇 FIRST Yakeen record per user
                            let y = Context.YakeenClients
                                .Where(x => x.ClientId == u.ClientId)
                                .FirstOrDefault()

                            // 👇 FIRST Dakhlee record per user
                            let d = Context.DakhleeClients
                                .Where(x => x.ClientId == u.ClientId)
                                .FirstOrDefault()

                            // 👇 FIRST request user per queue
                            let requestUser = Context.ApprovementRequestUser
                                .Where(x => x.ApprovementQueueId == q.Id)
                                .Select(x => x.UserId)
                                .FirstOrDefault()

                            // CONDITIONAL joins
                            join fr in Context.FundingRequest
                                on f.FundingRequestId equals fr.Id into frGroup
                            from fr in frGroup.DefaultIfEmpty()

                            join i in Context.InquiryRequest
                                on fr.InquiryId equals i.Id into iGroup
                            from i in iGroup.DefaultIfEmpty()

                            join vm in Context.VehicleModel.AsNoTracking()
                                on i.VehicleModelId equals vm.Id into vmGroup
                            from vm in vmGroup.DefaultIfEmpty()

                            join maker in Context.VehicleMaker.AsNoTracking()
                                on i.VehicleMakerId equals maker.Id into makerGroup
                            from maker in makerGroup.DefaultIfEmpty()

                            join supplier in Context.VehicleSupplier.AsNoTracking()
                                on i.VehicleSupplierId equals supplier.Id into supplierGroup
                            from supplier in supplierGroup.DefaultIfEmpty()

                                //join propertyType in Context.ProductType.AsNoTracking()
                                //   on i.ProductTypeId equals propertyType.Id into propertyTypeGroup
                                //from propertyType in propertyTypeGroup.DefaultIfEmpty()

                            join propertyType in Context.ResidentialType.AsNoTracking()
                            on i.ResidentialTypeId equals propertyType.Id into propertyTypeGroup
                            from propertyType in propertyTypeGroup.DefaultIfEmpty()


                                // Added Loan Purpose//

                            join personalPurpose in Context.PersonalLoansProduct.AsNoTracking()
                            on i.PersonalLoansProductTypeId equals personalPurpose.Id into personalPurposeGroup
                            from personalPurpose in personalPurposeGroup.DefaultIfEmpty()

                            join propertyPurpose in Context.PropertyLoansProduct.AsNoTracking()
                            on i.PropertyLoansProductTypeId equals propertyPurpose.Id into propertyPurposeGroup
                            from propertyPurpose in propertyPurposeGroup.DefaultIfEmpty()


                            // Added Loan Purpose//
                            
                            
                            let driver = Context.AdditionalDriver
                                .Where(x => x.InquiryRequestId == i.Id)
                                .Select(x => new
                                {
                                   x.DriverId,
                                   x.DateOfBirth,
                                })
                                .FirstOrDefault()

                            select new
                            {
                                Id = q.Id,
                                ProductTypeId = q.ProductTypeId,
                                ProcessedOn = q.ProccessedOn,
                                IsCancelled = q.IsCancelled,
                                CancelationDate = q.CancelationDate,
                                FundingResponseId = q.FundingResponseId,
                                ExternalId = q.ExternalId,
                                ReferenceId = q.ReferenceId,

                                QuotationNo = f.QuotationNo,
                                QuotationExpiryDate = f.QuotationExpiryDate,
                                MaxLimitOfFinancing = f.MaxLimitOfFinancing,
                                AdminFees = f.AdminFees,
                                LoanStartDate = f.LoanStartDate,
                                LoanEndDate = f.LoanEndDate,
                                AnnualInterest = f.AnnualInterest,
                                AmountFinancing = f.AmountFinancing,
                                TotalAmountFinancing = f.TotalAmountFinancing,
                                MonthlyPayment = f.MonthlyPayment,
                                ProfitRate = f.ProfitRate,
                                FinancePeriod = i.FinancePeriod,//f.FinancePeriod,
                                InterestRateType = f.InterestRateType,
                                ThereIsAccount = f.ThereIsAccount,
                                SalaryAccount = f.SalaryAccount,
                                RequiredOpenAccount = f.RequierdOpenAccount,
                                CreditCardDescription = f.CreditCardDescription,
                                CreditCardFeatures = f.CreditCardFeatures,
                                CreditCardName = f.CreditCardName,
                                CreditCardsProductTypeId = f.CreditCardsProductTypeId,
                                // DownPayments = f.DownPayments,
                                FinalPayments = f.FinalPayments,
                                FirstPayment = f.FirstPayment,

                                Email = u.Email,
                                PhoneNumber = u.PhoneNumber,

                                ClientId = y.ClientId,
                                FirstNameT = y.FirstNameT,
                                FatherNameT = y.FatherNameT,
                                GrandFatherNameT = y.GrandFatherNameT,
                                FamilyNameT = y.FamilyNameT,
                                SexDescEn = y.SexDescEn,
                                DateOfBirth = y.DateOfBirth,
                                MaritalStatusDescEn = y.MaritalStatusDescEn,
                                IdIssuePlaceDescEN = y.IdIssuePlaceDescEN,
                                IdIssueDate = y.IdIssueDate,
                                IdExpirationDate = y.IdExpirationDate,

                                IsGovernment = d.IsGoverment,
                                // Keep encrypted strings - will decrypt after materialization
                                BasicWage = d.BasicWage,
                                HousingAllowance = d.HousingAllowance,
                                OtherAllowance = d.OtherAllowance,
                                WorkingMonths = d.WorkingMonths ?? "0",
                                EmploymentStatus = d.IsActive.HasValue ? (d.IsActive.Value ? "Active" : "Inactive") : "Unknown",
                                AgencyCode = d.AgencyCode,//
                                AgencyName = d.AgencyName,//
                                AccountNumber = d.AccountNumber,//
                                BankCode = d.BankCode,//
                                BankName = d.BankName,//
                                EmployeeJobNumber = d.EmployeeJobNumber,//
                                EmployeeJobTitle = d.EmployeeJobTitle,//
                                AgencyEmploymentDate = d.AgencyEmploymentDate,//
                                PayMonth = d.PayMonth,
                                BasicSalary = d.BasicSalary,
                                TotalAllowences = d.TotalAllownces,
                                TotalDeductions = d.TotalDeductions,
                                NetSalary = d.NetSalary,

                                ProductTypeName = p.NameEn,
                                RequestStatus = q.RequestStatus,
                                //UserName = s.UserId ?? null
                                UserName = requestUser ?? null,

                                //Vehicle Financing Details//
                                VehicleModel = vm.NameEn ?? null,
                                VehicleMaker = maker.NameEn ?? null,
                                VehicleSupplier = supplier.NameEn ?? null,
                                VehicleModelYear = i.VehicleModelYear ?? null,
                                VehicleColor = i.VehicleColor ?? null,
                                DownPayments = i.DownPaymentAmount
                               //Property Financing details//
                               ,
                                PropertyValue = i.PropertyValue,
                                PropertyType = propertyType.NameEn ?? null,
                                OwnerNationalId = i.OwnerNationalId,
                                OwnerPhoneNo = i.OwnerPhoneNo,
                                SAQNo = i.SAQNo,
                                SAQDate = i.SAQDate,
                                QuotationPdf = i.QuotationPdf ?? null,
                                DriverId = driver.DriverId ?? null,
                                DriverDOB = driver.DateOfBirth ?? null,
                                PersonalLoanPurpose = personalPurpose.NameEn ?? null,
                                PropertyLoanPurpose = propertyPurpose.NameEn ?? null


                            };
                }

                return query;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error("OS: BuildApprovementQueueQuery Exception is " + ex.InnerException);
                throw;
            }
        }
        public async Task<PagingOutput<ApprovementQueueDTO>> GetRequestsByProviderIdAsync(int? providerId, int pageNumber, int pageSize, string orderType, string orderByField, string productIds, CancellationToken token)
        {
            var query = BuildApprovementQueueQuery(providerId: providerId, productIds: productIds);
            var order = query.OrderBy(orderByField + " " + orderType);
            var loanRequestsPages = await order.Skip((pageNumber * pageSize) - pageSize).Take(pageSize).ToListAsync(token);
            var totalCount = await query.CountAsync(token);

            Serilog.Log.Information("OS: GetRequestsByProviderIdAsync totalCount of requests is " + totalCount + " with provider id:" + providerId);

            // Convert to DTO and decrypt - explicitly specify types
            List<ApprovementQueueDTO> convertedResults = loanRequestsPages
                .Select<dynamic, ApprovementQueueDTO>(item => ConvertToApprovementQueueDTO(item))
                .ToList();

            foreach (var request in convertedResults)
            {
                if (request.RequestStatus == null)
                {
                    request.RequestStatus = "In Progress";
                }
            }

            return new PagingOutput<ApprovementQueueDTO>
            {
                Total = totalCount,
                Result = convertedResults
            };
        }
        public async Task<PagingOutput<ApprovementQueueDTO>> GetRequestsByProviderUserIdAsync(int? providerId, int pageNumber, int pageSize, string orderType, string orderByField, string productIds, CancellationToken token)
        {
            var query = BuildApprovementQueueDashboardUSerQuery(providerId: providerId, productIds: productIds);
            var order = query.OrderBy(orderByField + " " + orderType);
            var loanRequestsPages = await order.Skip((pageNumber * pageSize) - pageSize).Take(pageSize).ToListAsync(token);
            var totalCount = await query.CountAsync(token);

            Serilog.Log.Information("OS: GetRequestsByProviderUserIdAsync totalCount of requests is " + totalCount + " with provider id:" + providerId);

            // Convert to DTO and decrypt - explicitly specify types
            List<ApprovementQueueDTO> convertedResults = loanRequestsPages
                .Select<dynamic, ApprovementQueueDTO>(item => ConvertToApprovementQueueDTO(item))
                .ToList();

            foreach (var request in convertedResults)
            {
                if (request.RequestStatus == null)
                {
                    request.RequestStatus = "In Progress";
                }
            }

            return new PagingOutput<ApprovementQueueDTO>
            {
                Total = totalCount,
                Result = convertedResults
            };
        }
        public async Task<ApprovementQueueDTO> GetRequestByReferenceIdAsync(string referenceId, string productIds, CancellationToken token)
        {
            var query = BuildApprovementQueueQuery(referenceId: referenceId, productIds: productIds);
            var loanRequest = await query.FirstOrDefaultAsync(token);

            if (loanRequest == null)
            {
                throw new AppException(ExceptionEnum.RecordNotExist);
            }

            // Convert to DTO and decrypt
            return ConvertToApprovementQueueDTO(loanRequest);
        }

        public async Task<List<ApprovementQueue>> GetPendingFundingRequests(CancellationToken token)
        {
            return await Context.ApprovementQueue
                .Where(fr => fr.RequestStatus == null)
                .ToListAsync(token);
        }

        public async Task<RequestStatisticsResult> GetRequestStatisticsAsync(
            TimeFrame? timeFrame,
            int? timeValue,
            DateTime? startDate,
            DateTime? endDate,
            int providerId,
            CancellationToken token)
        {
            var query = _dbSet.AsQueryable();

            query = query.Where(q => q.ProviderId == providerId);

            DateTime start = DateTime.UtcNow.Date;
            DateTime end = start.AddDays(1);

            if (startDate.HasValue) start = startDate.Value.Date;
            if (endDate.HasValue) end = endDate.Value.Date.AddDays(1);

            if (timeFrame.HasValue)
            {
                switch (timeFrame.Value)
                {
                    case TimeFrame.LastXDays:
                        if (timeValue.HasValue) start = DateTime.UtcNow.AddDays(-timeValue.Value).Date;
                        end = DateTime.UtcNow.Date.AddDays(1);
                        break;
                    case TimeFrame.LastXWeeks:
                        if (timeValue.HasValue) start = DateTime.UtcNow.AddDays(-7 * timeValue.Value).Date;
                        end = DateTime.UtcNow.Date.AddDays(1);
                        break;
                    case TimeFrame.LastXMonths:
                        if (timeValue.HasValue) start = DateTime.UtcNow.AddMonths(-timeValue.Value).Date;
                        end = DateTime.UtcNow.Date.AddDays(1);
                        break;
                    case TimeFrame.Day:
                        start = DateTime.UtcNow.Date;
                        end = start.AddDays(1);
                        break;
                    case TimeFrame.Week:
                        start = DateTime.UtcNow.AddDays(-(int)DateTime.UtcNow.DayOfWeek);
                        end = start.AddDays(7);
                        break;
                    case TimeFrame.Month:
                        start = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
                        end = start.AddMonths(1);
                        break;
                    case TimeFrame.Quarter:
                        int quarterStartMonth = ((DateTime.UtcNow.Month - 1) / 3) * 3 + 1;
                        start = new DateTime(DateTime.UtcNow.Year, quarterStartMonth, 1);
                        end = start.AddMonths(3);
                        break;
                    case TimeFrame.Year:
                        start = new DateTime(DateTime.UtcNow.Year, 1, 1);
                        end = start.AddYears(1);
                        break;
                    case TimeFrame.LastYear:
                        start = new DateTime(DateTime.UtcNow.Year - 1, 1, 1);
                        end = new DateTime(DateTime.UtcNow.Year, 1, 1);
                        break;
                }
            }

            query = query.Where(q => q.CreateDate >= start && q.CreateDate < end);

            var totalRequests = await query.CountAsync(token);
            var totalAcceptedRequests = await query.Where(x => x.RequestStatus == RequestStatusEnum.Approved.ToString()).CountAsync(token);
            var totalRejectedRequests = await query.Where(x => x.RequestStatus == RequestStatusEnum.Rejected.ToString()).CountAsync(token);
            var totalModificationRequests = await query.Where(x => x.RequestStatus == RequestStatusEnum.ModificationRequested.ToString()).CountAsync(token);

            var requestsPerProduct = await query.GroupBy(q => q.ProductTypeId)
                                                .Select(g => new { ProductTypeId = g.Key, Count = g.Count() })
                                                .ToListAsync(token);

            var requestsPerStatus = await query.GroupBy(q => q.RequestStatus ?? "Pending")
                                               .Select(g => new { Status = g.Key, Count = g.Count() })
                                               .ToListAsync(token);

            var result = new RequestStatisticsResult
            {
                TotalRequests = totalRequests,
                TotalAcceptedRequests = totalAcceptedRequests,
                TotalRejectedRequests = totalRejectedRequests,
                TotalModificationRequests = totalModificationRequests,

                RequestsPerProduct = requestsPerProduct.Select(r => new RequestPerProduct
                {
                    ProductTypeId = r.ProductTypeId,
                    ProductType = Enum.GetName(typeof(ProductTypeEnum), r.ProductTypeId),
                    Count = r.Count
                }).ToList(),

                RequestsPerStatus = requestsPerStatus.Select(r => new RequestPerStatus
                {
                    Status = r.Status,
                    Count = r.Count
                }).ToList()
            };

            return result;
        }


        public async Task<RequestStatisticsResult> GetRequestStatisticsByUserIDAsync(
            string UserID, int ProductType, CancellationToken token)
        {
            var query = _dbSet.AsQueryable();

            query = query.Where(q => q.UserId == UserID && q.ProductTypeId == ProductType);

            var totalRequests = await query.CountAsync(token);
            var totalAcceptedRequests = await query.Where(x => x.RequestStatus == RequestStatusEnum.Approved.ToString()).CountAsync(token);
            var totalRejectedRequests = await query.Where(x => x.RequestStatus == RequestStatusEnum.Rejected.ToString()).CountAsync(token);
            var totalModificationRequests = await query.Where(x => x.RequestStatus == RequestStatusEnum.ModificationRequested.ToString()).CountAsync(token);

            var requestsPerProduct = await query.GroupBy(q => q.ProductTypeId)
                                                .Select(g => new { ProductTypeId = g.Key, Count = g.Count() })
                                                .ToListAsync(token);

            var requestsPerStatus = await query.GroupBy(q => q.RequestStatus ?? RequestStatusEnum.Pending.ToString())
                                               .Select(g => new { Status = g.Key ?? RequestStatusEnum.Pending.ToString(), Count = g.Count() })
                                               .ToListAsync(token);



            var result = new RequestStatisticsResult
            {
                TotalRequests = totalRequests,
                TotalAcceptedRequests = totalAcceptedRequests,
                TotalRejectedRequests = totalRejectedRequests,
                TotalModificationRequests = totalModificationRequests,

                RequestsPerProduct = requestsPerProduct.Select(r => new RequestPerProduct
                {
                    ProductTypeId = r.ProductTypeId,
                    ProductType = Enum.GetName(typeof(ProductTypeEnum), r.ProductTypeId),
                    Count = r.Count
                }).ToList(),

                RequestsPerStatus = requestsPerStatus.Select(r => new RequestPerStatus
                {
                    Status = ResourcesHepler.GetTranslation(r.Status),
                    Count = r.Count
                }).ToList()
            };

            return result;
        }

        private ApprovementQueueDTO ConvertToApprovementQueueDTO(dynamic item)
        {
            if (item == null) return null;

            return new ApprovementQueueDTO
            {
                Id = item.Id,
                ProductTypeId = item.ProductTypeId,
                ProcessedOn = item.ProcessedOn,
                IsCancelled = item.IsCancelled,
                CancelationDate = item.CancelationDate,
                FundingResponseId = item.FundingResponseId,
                ExternalId = item.ExternalId,
                ReferenceId = item.ReferenceId,

                QuotationNo = item.QuotationNo,
                QuotationExpiryDate = item.QuotationExpiryDate,
                MaxLimitOfFinancing = item.MaxLimitOfFinancing,
                AdminFees = item.AdminFees,
                LoanStartDate = item.LoanStartDate,
                LoanEndDate = item.LoanEndDate,
                AnnualInterest = item.AnnualInterest,
                AmountFinancing = item.AmountFinancing,
                TotalAmountFinancing = item.TotalAmountFinancing,
                MonthlyPayment = item.MonthlyPayment,
                ProfitRate = item.ProfitRate,
                FinancePeriod = item.FinancePeriod,
                InterestRateType = item.InterestRateType,
                ThereIsAccount = item.ThereIsAccount,
                SalaryAccount = item.SalaryAccount,
                RequiredOpenAccount = item.RequiredOpenAccount,
                CreditCardDescription = item.CreditCardDescription,
                CreditCardFeatures = item.CreditCardFeatures,
                CreditCardName = item.CreditCardName,
                CreditCardsProductTypeId = item.CreditCardsProductTypeId,
                DownPayments = item.DownPayments,
                FinalPayments = item.FinalPayments,
                FirstPayment = item.FirstPayment,

                Email = item.Email,
                PhoneNumber = item.PhoneNumber,

                ClientId = item.ClientId,
                FirstNameT = item.FirstNameT,
                FatherNameT = item.FatherNameT,
                GrandFatherNameT = item.GrandFatherNameT,
                FamilyNameT = item.FamilyNameT,
                SexDescEn = item.SexDescEn,
                DateOfBirth = item.DateOfBirth,
                MaritalStatusDescEn = item.MaritalStatusDescEn,
                IdIssuePlaceDescEN = item.IdIssuePlaceDescEN,
                IdIssueDate = item.IdIssueDate,
                IdExpirationDate = item.IdExpirationDate,

                IsGovernment = item.IsGovernment,
                // Decrypt only the needed fields
                BasicWage = AesEncryption.DecryptNullableDecimal(item.BasicWage?.ToString(), _securityManager),
                HousingAllowance = AesEncryption.DecryptNullableDecimal(item.HousingAllowance?.ToString(), _securityManager),
                OtherAllowance = AesEncryption.DecryptNullableDecimal(item.OtherAllowance?.ToString(), _securityManager),
                WorkingMonths = item.WorkingMonths?.ToString() ?? "0",
                EmploymentStatus = item.EmploymentStatus?.ToString(),
                AgencyCode = AesEncryption.Decrypt(item.AgencyCode?.ToString(), _securityManager),
                AgencyName = AesEncryption.Decrypt(item.AgencyName?.ToString(), _securityManager),
                AccountNumber = AesEncryption.Decrypt(item.AccountNumber?.ToString(), _securityManager),
                BankCode = AesEncryption.Decrypt(item.BankCode?.ToString(), _securityManager),
                BankName = AesEncryption.Decrypt(item.BankName?.ToString(), _securityManager),
                EmployeeJobNumber = AesEncryption.Decrypt(item.EmployeeJobNumber?.ToString(), _securityManager),
                EmployeeJobTitle = AesEncryption.Decrypt(item.EmployeeJobTitle?.ToString(), _securityManager),
                AgencyEmploymentDate = AesEncryption.Decrypt(item.AgencyEmploymentDate?.ToString(), _securityManager),
                PayMonth = AesEncryption.DecryptDecimal(item.PayMonth?.ToString(), _securityManager),
                BasicSalary = AesEncryption.DecryptDecimal(item.BasicSalary?.ToString(), _securityManager),
                TotalAllowences = AesEncryption.DecryptDecimal(item.TotalAllowences?.ToString(), _securityManager),
                TotalDeductions = AesEncryption.DecryptDecimal(item.TotalDeductions?.ToString(), _securityManager),
                NetSalary = AesEncryption.DecryptDecimal(item.NetSalary?.ToString(), _securityManager),

                ProductTypeName = item.ProductTypeName?.ToString(),
                RequestStatus = item.RequestStatus?.ToString(),
                UserName = item.UserName?.ToString()
                //Vehicle finance specific fields//
                ,
                VehicleModel = item.VehicleModel?.ToString(),
                VehicleMaker = item.VehicleMaker?.ToString(),
                VehicleSupplier = item.VehicleSupplier?.ToString(),
                VehicleColor = item.VehicleColor?.ToString(),
                VehicleModelYear = item.VehicleModelYear?.ToString(),

                //Property finance specific fields//
                PropertyValue = item.PropertyValue,
                PropertyType = item.PropertyType?.ToString(),
                OwnerNationalId = item.OwnerNationalId?.ToString(),
                OwnerPhoneNo = item.OwnerPhoneNo?.ToString(),
                SAQDate = item.SAQDate,
                SAQNo = item.SAQNo,

                QuotationPdf = string.IsNullOrEmpty(item.QuotationPdf) ? null : item.QuotationPdf,

                //Drive Specific Details
                DriverId = item.DriverId?.ToString(),
                DriverDOB = item.DriverDOB?.ToString(),
                //Purpose of Loan Specific Details
                PersonalLoanPurpose = item.PersonalLoanPurpose?.ToString(),
                PropertyLoanPurpose = item.PropertyLoanPurpose?.ToString()

            };
        }
    }
}

