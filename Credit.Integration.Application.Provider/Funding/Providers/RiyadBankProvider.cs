using CREDIT.Core.Dto.Integraion;
using CREDIT.Core.Dto.Integraion.Approval;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using CREDIT.Core.Utilities;
using CREDIT.Infrastructure.Repositories.Inquiry;
using CREDIT.Integeration.Application.Providers.Services.Interfaces;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.RiyadBank;
using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.InPut;
using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.OutPut;
using Microsoft.AspNetCore.Http;
using Nest;
using System;
using System.Configuration;
using System.Threading;


namespace CREDIT.Integeration.Application.Providers.Funding.Providers
{
    public class RiyadBankProvider : RestfulInsuranceProvider
    {
        private readonly IHttpClient _httpClient;
        private readonly IUtilities _utilities;
        private readonly IFundingProviderLogFactory _providerLogFactory;
        private readonly IRiyadBankService _riyadBankService;
        private readonly IUnitOfWork _unitOfWork;

        public RiyadBankProvider(
             Provider provider,
            IUtilities utilities,
            IFundingProviderLogFactory providerLogFactory,
            IHttpClient httpClient,
            IUnitOfWork unitOfWork,
            IRiyadBankService riyadBankService) : base(provider, utilities, providerLogFactory, httpClient)
        {
            _utilities = utilities;
            _providerLogFactory = providerLogFactory;
            _httpClient = httpClient;
            _unitOfWork = unitOfWork;
            _riyadBankService = riyadBankService;

        }

        //protected override FundingResponseDto GetfundingResponseObject(FundingResponseDto response)
        //{
        //    return base.GetfundingResponseObject(response);
        //}
        //protected override FundingRequestDto HandleGetFundingRequest(FundingRequestDto request)
        //{
        //    return base.HandleGetFundingRequest(request);
        //}

        private long GetTimeStamp()
        {
            DateTimeOffset now = DateTimeOffset.UtcNow;

            // Convert to Unix timestamp
            long unixTimestamp = now.ToUnixTimeSeconds();
            return unixTimestamp;

        }

        public override InitialFundingResponseDto GetInitialFunding(InitialFundingRequestDto request, string userId, string channel, string externalId, ProductTypeEnum ProductTypeId, CancellationToken token)
        {
            InitialFundingResponseDto result = new InitialFundingResponseDto();
            try
            {
                // request = HandleGetInitialFundingRequest(request);
                result = SubmitInitialFundingRequest(request, userId, channel, externalId, ProductTypeId, token).Output;
                if (result == null)
                    return null;
                //  result = GetInitialfundingResponseObject(response);
                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.ToString());

                return result;
            }
        }

        //public InitialFundingRequestDto HandleGetInitialFundingRequest(InitialFundingRequestDto request)
        //{
        //   // return base.HandleGetFundingRequest(request);
        //}

        public new ServiceDto<InitialFundingResponseDto> SubmitInitialFundingRequest(InitialFundingRequestDto request, string userId, string channel, string externalId, ProductTypeEnum productType, CancellationToken token)
        {

            RBDataModels rbModels = new RBDataModels();
            rbModels = _unitOfWork.InquiryRequest.GetRBDataMapping(request.EducationId ?? 0, request.SocialStatusId ?? 0, request.SecondaryIncomeTypeId ?? 0, request.MilitaryRankCode ?? 0, token).Result;

            //var education = _unitOfWork.Education.GetByIdAsync(Convert.ToInt64(request.EducationId), token);
            //var socialStatus = _unitOfWork.SocialStatus.GetByIdAsync(request.SocialStatusId.ToString(), token);
            //var secondaryIncomeType = _unitOfWork.SecondaryIncomeType.GetByIdAsync(request.SecondaryIncomeTypeId.ToString(), token);
            var generateInitialOfferrequest = new RiyadBankGenerateInitialOfferInPut
            {
                Header = new RiyadBankHeader
                {
                    Sender = "Fintech",
                    Receiver = "RB",
                    Timestamp = GetTimeStamp()//123456789
                },
                ProductCode = "PL-001",
                GosiTimeStamp = DateTime.Parse("2024-02-15T14:30:00Z"),
                HasRbRelationship = "N",
                RelationshipName = "",
                MilitaryRank = rbModels.MilitaryRank.ToString(),//"",
                MilitaryRankDescription = rbModels.MilitaryRankDescription,//"",
                CustomerDetails = new CustomerDetails
                {
                    IdInformation = request.ClientID,//"1234567891",
                    EducationLevel = rbModels.Education,
                    MaritalStatus = rbModels.SocialStatus,//_unitOfWork.SocialStatus.GetByIdAsync(request.SocialStatusId.ToString(), token).Result.NameEn,//"Single",
                    DateOfBirth = DateTime.Parse(request.ClientDateOfBirth),   //DateTime.Parse("1990-05-15"),
                    MobilePhoneNumber = request.OwnerMobileNumber,//"+966580584033",
                    Email = request.ClientEmailAddress,//"customer@example.com",
                    City = 2,
                    PostCode = "12123",
                    NumberOfDependents = request.NoOfDependents ?? 0//2
                },
                CustomerExpenses = new CustomerExpenses
                {
                    FoodExpense = request.FoodBeverageExpenses ?? 0,//1000,
                    HousingExpense = request.HousingRentalMonthly ?? 0,//1000,
                    Utilities = request.ServiceExpenses ?? 0,//500,
                    Insurance = request.InsuranceExpenses ?? 0,//300,
                    HealthcareService = request.HealthCareExpenses ?? 0,//600,
                    TransportationExpense = request.TransportationExpenses ?? 0,//500,
                    EducationExpense = request.EducationExpenses ?? 0,//1000,
                    DomesticHelp = request.HouseAidExpenses ?? 0,//500,
                    FutureExpense = 0, //1000,
                    Mps = request.OtherExpenses ?? 0,//400,
                    TotalExpenses = (request.FoodBeverageExpenses ?? 0) +
                                     (request.HousingRentalMonthly ?? 0) +
                                     (request.ServiceExpenses ?? 0) +
                                     (request.InsuranceExpenses ?? 0) +
                                     (request.HealthCareExpenses ?? 0) +
                                     (request.TransportationExpenses ?? 0) +
                                     (request.EducationExpenses ?? 0) +
                                     (request.HouseAidExpenses ?? 0) + // DomesticHelp
                                     0 + // FutureExpense
                                     (request.OtherExpenses ?? 0)   // Mps//6800
                },
                CustomerSecondaryIncome = new CustomerSecondaryIncome
                {
                    SecondaryIncomeType = rbModels.SecondaryIncomeType,//_unitOfWork.SecondaryIncomeType.GetByIdAsync(request.SecondaryIncomeTypeId.ToString(), token).Result.NameEn,//"Rental",
                    SecondaryIncomeAmount = request.AnnualNetAdditionalIncome ?? 0,//10000,
                    SecondaryIncomeFrequency = "1"
                },
                LoanDetails = new LoanDetails
                {
                    PurposeOfLoan = request.PersonalLoansProductTypeId ?? 0,//2,
                    HomeOwnership = request.TypeOfDwellingCode,
                    ResidentialType = request.ResidentialTypeId ?? 1//1
                }
            };


            //var log = _providerLogFactory.InitServiceLog(Provider);
            ServiceDto<InitialFundingResponseDto> output = new ServiceDto<InitialFundingResponseDto>();
            BaseOutput<RiyadBankGenerateInitialOfferOutPut> initialRBOffer = _riyadBankService.GenerateInitialRBOffer(generateInitialOfferrequest, token).Result;

            string offerID = initialRBOffer.Result.Response.InitialOffer.OfferId;




            var input = new RiyadBankAcceptRejectOfferInPut
            {
                Header = new RiyadBankHeader
                {
                    Sender = "Fintech",
                    Receiver = "RB",
                    Timestamp = GetTimeStamp() //123456789
                },
                DecisionStatus = "ACCEPTED",
                RejectionReason = "",
                LoanAmount = request.LoanAmount,///30000,
                LoanPeriod = request.FinancePeriod//24
            };




            BaseOutput<RiyadBankAcceptRejectOfferOutPut> initialAccetpRBOffer = _riyadBankService.AcceptRejectRBOffer(offerID, input, token).Result;

            output.Output = new InitialFundingResponseDto();
            output.Output.AdminFees = initialAccetpRBOffer.Result.Response.UpdateOffer.AdminFees;
            output.Output.ProfitRate = initialAccetpRBOffer.Result.Response.UpdateOffer.ProfitRate;
            output.Output.MonthlyPayment = initialAccetpRBOffer.Result.Response.UpdateOffer.MonthlyInstallment;
            output.Output.FinancePeriod = initialAccetpRBOffer.Result.Response.UpdateOffer.FinancePeriodInMonths;
            output.Output.TotalAmountFinancing = initialAccetpRBOffer.Result.Response.UpdateOffer.LoanAmount;
            output.Output.TotalFees = initialAccetpRBOffer.Result.Response.UpdateOffer.TotalFees;
            output.Output.ProfitAmount = initialAccetpRBOffer.Result.Response.UpdateOffer.ProfitAmount;
            output.Output.RepaymentAmount = initialAccetpRBOffer.Result.Response.UpdateOffer.RepaymentAmount;
            output.Output.OfferValidity = initialAccetpRBOffer.Result.Response.UpdateOffer.OfferValidity;
            output.Output.OfferID = offerID;

            return output;

        }


        protected override async Task<ServiceDto<FundingResponseDto>> SubmitFundingRequest(FundingRequestDto request, string userId, string channel, string externalId, ProductTypeEnum productType, CancellationToken token)
        {

            //Check Whether Customer having RB account Holder//


            var validateRBIBANRequest = new RiyadBankValidateIBANInPut
            {
                Header = new RiyadBankHeader
                {
                    Sender = "Fintech",
                    Receiver = "RB",
                    Timestamp = GetTimeStamp()//123456789
                },
                IBAN = "",
                UserID = request.ClientID

            };


            var validateRBIBANResponse = await _riyadBankService.ValidateRBIBAN(validateRBIBANRequest, token);

            BaseOutput<RiyadBankValidateIBANOutPut> IBANValidation = validateRBIBANResponse;

            bool isRiyadBankAccountHolder = IBANValidation.Result.Response.Valid;
            if (!isRiyadBankAccountHolder)
                return null;
            //Check Whether Customer having RB account Holder//

            RBDataModels rbModels = new RBDataModels();
            rbModels = await _unitOfWork.InquiryRequest.GetRBDataMapping(request.EducationId ?? 0, request.SocialStatusId ?? 0, request.SecondaryIncomeTypeId ?? 0, request.MilitaryRankCode ?? 0, token);

            var generateInitialOfferrequest = new RiyadBankGenerateInitialOfferInPut
            {
                Header = new RiyadBankHeader
                {
                    Sender = "Fintech",
                    Receiver = "RB",
                    Timestamp = GetTimeStamp()//123456789
                },
                ProductCode = "PL-001",
                GosiTimeStamp = DateTime.Parse("2024-02-15T14:30:00Z"),
                HasRbRelationship = "N",
                RelationshipName = "",
                MilitaryRank = rbModels.MilitaryRank.ToString(),//"",
                MilitaryRankDescription = rbModels.MilitaryRankDescription,//"",
                CustomerDetails = new CustomerDetails
                {
                    IdInformation = request.ClientID,//"1234567891",
                    EducationLevel = rbModels.Education,
                    MaritalStatus = rbModels.SocialStatus,//_unitOfWork.SocialStatus.GetByIdAsync(request.SocialStatusId.ToString(), token).Result.NameEn,//"Single",
                    DateOfBirth = Age.ConvertStringToDate_dd_MM_yyyy(request.ClientDateOfBirth),   //DateTime.Parse("1990-05-15"),
                    MobilePhoneNumber = request.OwnerMobileNumber,//"+966580584033",
                    Email = request.ClientEmailAddress,//"customer@example.com",
                    City = 2,
                    PostCode = "12123",
                    NumberOfDependents = request.NoOfDependents ?? 0//2
                },
                CustomerExpenses = new CustomerExpenses
                {
                    FoodExpense = request.FoodBeverageExpenses ?? 0,//1000,
                    HousingExpense = request.HouseAidExpenses ?? 0,//1000,
                    Utilities = request.OtherExpenses ?? 0,//500,
                    Insurance = request.InsuranceExpenses ?? 0,//300,
                    HealthcareService = request.HealthCareExpenses ?? 0,//600,
                    TransportationExpense = request.TransportationExpenses ?? 0,//500,
                    EducationExpense = request.EducationExpenses ?? 0,//1000,
                    DomesticHelp = 0,//500,
                    FutureExpense = 0, //1000,
                    Mps = 0,//400,
                    TotalExpenses = (request.FoodBeverageExpenses ?? 0) +
                                     (request.HouseAidExpenses ?? 0) +
                                     (request.OtherExpenses ?? 0) +
                                     (request.InsuranceExpenses ?? 0) +
                                     (request.HealthCareExpenses ?? 0) +
                                     (request.TransportationExpenses ?? 0) +
                                     (request.EducationExpenses ?? 0) +
                                     0 + // DomesticHelp
                                     0 + // FutureExpense
                                     0   // Mps//6800
                },
                CustomerSecondaryIncome = new CustomerSecondaryIncome
                {
                    SecondaryIncomeType = rbModels.SecondaryIncomeType,//_unitOfWork.SecondaryIncomeType.GetByIdAsync(request.SecondaryIncomeTypeId.ToString(), token).Result.NameEn,//"Rental",
                    SecondaryIncomeAmount = request.AnnualNetAdditionalIncome ?? 0,//10000,
                    SecondaryIncomeFrequency = "1"
                },
                LoanDetails = new LoanDetails
                {
                    PurposeOfLoan = request.PersonalLoansProductTypeId ?? 0,//2,
                    HomeOwnership = request.TypeOfDwellingCode,
                    ResidentialType = request.ResidentialTypeId ?? 1//1
                }
            };

            var finaloffer = await _riyadBankService.GenerateInitialRBOffer(generateInitialOfferrequest, token);

            BaseOutput<RiyadBankGenerateInitialOfferOutPut> initialRBOffer = finaloffer;

            string offerID = initialRBOffer.Result.Response.InitialOffer.OfferId;




            var input = new RiyadBankAcceptRejectOfferInPut
            {
                Header = new RiyadBankHeader
                {
                    Sender = "Fintech",
                    Receiver = "RB",
                    Timestamp = GetTimeStamp()//123456789
                },
                DecisionStatus = "ACCEPTED",
                RejectionReason = "",
                LoanAmount = request.LoanAmount,///30000,
                LoanPeriod = request.FinancePeriod//24
            };



            BaseOutput<RiyadBankAcceptRejectOfferOutPut> initialAccetpRBOffer = await _riyadBankService.AcceptRejectRBOffer(offerID, input, token);
            ServiceDto<FundingResponseDto> output = new ServiceDto<FundingResponseDto>();

            output.Output = new FundingResponseDto();
            output.Output.AdminFees = initialAccetpRBOffer.Result.Response.UpdateOffer.AdminFees;
            output.Output.ProfitRate = initialAccetpRBOffer.Result.Response.UpdateOffer.ProfitRate;
            output.Output.MonthlyPayment = initialAccetpRBOffer.Result.Response.UpdateOffer.MonthlyInstallment;
            output.Output.FinancePeriod = initialAccetpRBOffer.Result.Response.UpdateOffer.FinancePeriodInMonths;
            output.Output.TotalAmountFinancing = initialAccetpRBOffer.Result.Response.UpdateOffer.LoanAmount;
            output.Output.AmountFinancing = initialAccetpRBOffer.Result.Response.UpdateOffer.LoanAmount;
            output.Output.TotalFees = initialAccetpRBOffer.Result.Response.UpdateOffer.TotalFees;
            output.Output.ProfitAmount = initialAccetpRBOffer.Result.Response.UpdateOffer.ProfitAmount;
            output.Output.RepaymentAmount = initialAccetpRBOffer.Result.Response.UpdateOffer.RepaymentAmount;
            output.Output.OfferValidity = initialAccetpRBOffer.Result.Response.UpdateOffer.OfferValidity;
            output.Output.OfferID = offerID;

            return output;

        }



        public override FinalApprovalResponseDto GetFinalApprove(FinalApprovalRequestDto request, string userId, string channel, string externalId, ProductTypeEnum ProductTypeId, CancellationToken token)
        {
            FinalApprovalResponseDto result = new FinalApprovalResponseDto();
            try
            {
                request = HandleFinalApprovalRequest(request);
                var response = SubmitFinalApprovalRequest(request, userId, channel, externalId, ProductTypeId, token).Output;
                if (response == null)
                    return null;
                result = GetFinalApprovalResponseObject(response);
                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.ToString());

                return result;
            }
        }

        public new ServiceDto<FinalApprovalResponseDto> SubmitFinalApprovalRequest(FinalApprovalRequestDto request, string userId, string channel, string externalId, ProductTypeEnum productType, CancellationToken token)
        {

            string offerID = request.OfferID;
            var input = new RiyadBankAcceptRejectFinalOfferInPut
            {
                Header = new RiyadBankHeader
                {
                    Sender = "Fintech",
                    Receiver = "RB",
                    Timestamp = GetTimeStamp()//123456789
                },
                DecisionStatus = "ACCEPTED",
                RejectionReason = "",

            };



            BaseOutput<RiyadBankAcceptRejectFinalOfferOutPut> finalAccetpRBOffer = _riyadBankService.AcceptRejectFinalOffer(offerID, input, token).Result;
            ServiceDto<FinalApprovalResponseDto> output = new ServiceDto<FinalApprovalResponseDto>();

            if (finalAccetpRBOffer.Result.Status == 200)
            {
                output.Output = new FinalApprovalResponseDto();
                output.Output.AdminFees = request.FundingResponse.AdminFees;
                output.Output.ProfitRate = request.FundingResponse.ProfitRate;
                output.Output.MonthlyPayment = request.FundingResponse.MonthlyPayment;
                output.Output.FinancePeriod = request.FundingResponse.FinancePeriod;
                output.Output.TotalAmountFinancing = request.FundingResponse.TotalAmountFinancing;
                output.Output.AmountFinancing = request.FundingResponse.TotalAmountFinancing;
                output.Output.StatusCode = StatusCodeEnum.Success;
                var numberOfRows = _unitOfWork.ApprovementQueue.UpdatePaymentStatusByExternalIdAsync(externalId, true, token);

            }

            else
            {
                var numberOfRows = _unitOfWork.ApprovementQueue.UpdatePaymentStatusByExternalIdAsync(externalId, false, token);
                output.Output.StatusCode = StatusCodeEnum.Failure;
            }

            return output;


        }
    }
}
