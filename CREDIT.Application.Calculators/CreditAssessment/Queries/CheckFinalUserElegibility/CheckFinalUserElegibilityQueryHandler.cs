//using MediatR;
//using CREDIT.Application.DTO.Dto.CREDIT.Providers.Output;
//using CREDIT.Core.Entities.Providers;
//using CREDIT.Core.Global;
//using CREDIT.Core.UnitOfWork;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
//using CREDIT.Application.DTO.Dto.NQDI.CreditAssessment.Output;
//using CREDIT.Core.Enum;
//using CREDIT.Core.Entities.Users;
//using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
//using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
//using CREDIT.Integration.Application.Integration.Services.Integration.Interfaces;
//using CREDIT.Integration.Application.Integration.Services.Integration;
//using CREDIT.Integration.Core.Dto.IDto;
//using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
//using CREDIT.Core;
//using CREDIT.Core.Entities.Lookups;
//using System;
//using CREDIT.Core.Utilities;
//using CREDIT.Core.Entities.Inquiry;
//using System.Globalization;
//using CREDIT.Core.Dto.NQDI.Provider;

//namespace CREDIT.Application.Calculators.CreditAssessment.Queries.CheckFinalUserElegibility
//{
//    public class CheckFinalUserElegibilityQueryHandler : IRequestHandler<CheckFinalUserElegibilityQuery, List<CreditAssessmentProvidersOutputDto>>
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly IYakeenService _yakeenService;
//        private readonly IDakhleeService _dakhleeService;
//        private readonly GlobalInfo _globalInfo;
//        private readonly AppSettingsConfiguration _settings;

//        public CheckFinalUserElegibilityQueryHandler(
//            IUnitOfWork unitOfWork, 
//            IYakeenService yakeenService, 
//            IDakhleeService dakhleeService, 
//            GlobalInfo globalInfo, 
//            AppSettingsConfiguration settings)
//        {
//            _unitOfWork = unitOfWork;
//            _yakeenService = yakeenService;
//            _dakhleeService = dakhleeService;
//            _globalInfo = globalInfo;
//            _settings = settings;
//        }

//        public async Task<List<CreditAssessmentProvidersOutputDto>> Handle(CheckFinalUserElegibilityQuery request, CancellationToken token)
//        {
//            User user = await GetUser(request, token);
//            YakeenSaudiOrNonSauidiByNinOutPutDTO yakeen = await GetYakeen(user, token);
//            DakhleeResponseModel dakhlee = await GetDakhlee(token);
//            InquiryRequest inquiry = await Inquiry(request, token);

//            //List<Provider> lst_dashboardProviders = await _unitOfWork.Provider.GetProvidersByType((int)ProviderTypeEnum.Dashboard, token);
//            List<CreditAssessmentDTO> lst_creditAssesments =
//                await _unitOfWork.CreditAssessment.GetCreditAssessmentsByProviderType(
//                    (int)ProviderTypeEnum.Dashboard,
//                    _globalInfo.IsSaudi(user.ClientId),
//                    request.productTypeId,
//                    dakhlee.IsGoverment,
//                    token);

//            var output = new List<CreditAssessmentProvidersOutputDto>();
//            foreach (var assessment in lst_creditAssesments)
//            {
//                if (!inquiry.LoanAmountAccepted(assessment.CreditAssessment.MinLoanAmount, assessment.CreditAssessment.MaxLoanAmount))
//                    continue;

//                if (!dakhlee.SalaryIsAccepted(assessment.CreditAssessment.MinSalary))
//                    continue;

//                if (!dakhlee.WorkingMonthsAccepted(assessment.CreditAssessment.MinWorkingMonths))
//                    continue;


//                if (!DateTime.TryParseExact(yakeen.personIdInfo.DateOfBirth, "dd-MM-yyyy",
//                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime DateOfBirth))
//                    continue;

//                if (Age.CalculateAgeYears(DateOfBirth) >= assessment.CreditAssessment.MaxAgeYears)
//                {
//                    Serilog.Log.Warning("age not Accepted");
//                    continue;
//                }

//                if (Age.CalculateAgeYears(DateOfBirth) <= assessment.CreditAssessment.MinAgeYears)
//                {
//                    Serilog.Log.Warning("age not Accepted");
//                    continue;
//                }

//                if (!inquiry.FinancePeriodAccepted(assessment.CreditAssessment.MinFinancingPeriodMonths,
//                    assessment.CreditAssessment.MaxFinancingPeriodMonths))
//                    continue;

//                if (inquiry.MilitaryJobTitle != null && inquiry.MilitaryJobTitle.RetirementAge <= inquiry.GetAge())
//                {
//                    Serilog.Log.Warning("Military Job Retirement Age not accepted");
//                    continue;
//                }

//                //todo: this credit assessment should be checked after selecting vehicle from marketplace
//                //var fundingRequest = await _unitOfWork.FundingRequest.FindFirstAsync(x => x.ExternalId == request.externalId, token);
//                //var selectedVehicle = await _unitOfWork.VehicleDetail.GetVehicleValueById(fundingRequest.SelectedVehicleId.Value, token);
//                //decimal vehicleValue = selectedVehicle.VehicleValue;

//                //var selectedProperty = await _unitOfWork.AqarDetail.FindFirstAsync(x => x.Id == fundingRequest.AqarDetailId, token);

//                output.Add(new CreditAssessmentProvidersOutputDto { ProviderId = assessment.CreditAssessment.ProviderId });
//            }
//            return output;
//        }

//        private async Task<InquiryRequest> Inquiry(CheckFinalUserElegibilityQuery request, CancellationToken token)
//        {
//            var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.externalId, request.productTypeId, token);
//            if (inquiry == null)
//                throw new AppException(ExceptionEnum.ItemNotFound);

//            return inquiry;
//        }

//        private async Task<User> GetUser(CheckFinalUserElegibilityQuery request, CancellationToken token)
//        {
//            User user = await _unitOfWork.User.FindFirstAsync(x => x.Id == request.userId, token);
//            if (user is null)
//                throw new AppException(ExceptionEnum.UserNotFound);

//            return user;
//        }

//        private async Task<YakeenSaudiOrNonSauidiByNinOutPutDTO> GetYakeen(User user, CancellationToken token)
//        {
//            var yakeen = await _yakeenService.SaudiOrNonSaudiByNin(user.ClientId, user.DateOfBirth, token);
//            if (yakeen.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
//                throw new CREDIT.Core.Global.AppException(CREDIT.Core.Enum.ExceptionEnum.YakeenClientNotFound);

//            return yakeen.Result;
//        }

//        private async Task<DakhleeResponseModel> GetDakhlee(CancellationToken token)
//        {
//            BaseOutput<DakhleeResponseModel> dakhleeOutput = new BaseOutput<DakhleeResponseModel>();

//            var reqModel = new DakhleeInfoRequestModel
//            {
//                ClientId = _globalInfo.ClientId,
//                DakhleeDataNumberOfDaysToInvalidate = _settings.IntegrationSettings.ElmDataThresholdNumberOfDaysToInvalidate
//            };

//            dakhleeOutput = await _dakhleeService.GetClientDakhleeData(reqModel, token);
//            if (dakhleeOutput.ErrorCode != BaseOutput<DakhleeResponseModel>.ErrorCodes.Success)
//                throw new AppException(ExceptionEnum.ElmClientNotFound);

//            return dakhleeOutput.Result;
//        }
//    }
//}
