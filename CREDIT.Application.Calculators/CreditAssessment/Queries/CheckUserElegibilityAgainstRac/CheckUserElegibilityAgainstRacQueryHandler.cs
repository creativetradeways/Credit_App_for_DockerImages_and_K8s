using MediatR;
using CREDIT.Application.Calculators.RacEvaluation;
using CREDIT.Application.DTO.Dto.RacCriteria.Output;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using Newtonsoft.Json;
using System;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core;

namespace CREDIT.Application.Calculators.CreditAssessment.Queries.CheckUserElegibilityAgainstRac
{
    public class CheckUserElegibilityAgainstRacQueryHandler : IRequestHandler<CheckUserElegibilityAgainstRacQuery, RacEvaluationResultOutput>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;

        public CheckUserElegibilityAgainstRacQueryHandler(
            IUnitOfWork unitOfWork,
            GlobalInfo globalInfo)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
        }

        public async Task<RacEvaluationResultOutput> Handle(CheckUserElegibilityAgainstRacQuery request, CancellationToken token)
        {
            // Get user
            User user = await _unitOfWork.User.FindFirstAsync(x => x.Id == request.userId, token);
            if (user == null)
                throw new AppException(ExceptionEnum.UserNotFound);

            // Determine nationality
            bool isSaudi = _globalInfo.IsSaudi(user.ClientId);

            // Get job sector from inquiry (or from dakhlee if not in inquiry)
            int? jobSectorId = request.inquiry?.JobSectorCode;
            int? militaryRankCode = request.inquiry?.MilitaryRankCode;
            if (!jobSectorId.HasValue)
            {
                // Try to get from Dakhlee JobSectorCode
                jobSectorId = request.dakhleeClient?.JobSectorCode;
            }

            if (!jobSectorId.HasValue)
            {
                // If still no job sector, cannot evaluate RAC
                return new RacEvaluationResultOutput
                {
                    IsEligible = false,
                    EvaluationDetails = JsonConvert.SerializeObject(new { Error = "Job sector not found" })
                };
            }

            // Get RAC criteria for provider/sector/nationality/product type
            //FFK //
            //var racCriteria = jobSectorId == 4 ?
            //    await _unitOfWork.RacCriteria.GetByNationalityAndSectorAsync(
            //    request.providerId,
            //    jobSectorId.Value,
            //    isSaudi,
            //    request.productTypeId,
            //    token) : await _unitOfWork.RacCriteria.GetByNationalityAndMilitarySectorAsync(request.providerId,
            //    jobSectorId.Value,
            //    militaryRankCode ?? 0,
            //    isSaudi,
            //    request.productTypeId,
            //    token);
            var racCriteria = jobSectorId == 4 ?
                await _unitOfWork.RacCriteria.GetByNationalitySalaryAndSectorAsync(
                request.providerId,
                jobSectorId.Value,
                isSaudi,
                request.productTypeId,
               request.dakhleeClient?.CalculatedNetSalary ?? 0m,
                token) : await _unitOfWork.RacCriteria.GetByNationalitySalaryAndMilitarySectorAsync(request.providerId,
                jobSectorId.Value,
                militaryRankCode ?? 0,
                isSaudi,
                request.productTypeId,
                request.dakhleeClient?.CalculatedNetSalary ?? 0m,
                token);

            if (racCriteria == null)
            {

                racCriteria = jobSectorId == 4 ?
                await _unitOfWork.RacCriteria.GetByNationalityAndSectorAsync(
                request.providerId,
                jobSectorId.Value,
                isSaudi,
                request.productTypeId,
                token) : await _unitOfWork.RacCriteria.GetByNationalityAndMilitarySectorAsync(request.providerId,
                jobSectorId.Value,
                militaryRankCode ?? 0,
                isSaudi,
                request.productTypeId,
                token);
            }
            if (racCriteria == null || racCriteria.IsDeleted || !racCriteria.IsActive)
            {
                // No RAC criteria found - treat as eligible (provider doesn't have RAC configured)
                return new RacEvaluationResultOutput
                {
                    IsEligible = true,
                    EvaluationDetails = JsonConvert.SerializeObject(new { Message = "No RAC criteria configured for this provider/sector/nationality combination" })
                };
            }

            // Evaluate against RAC criteria
            if (request.inquiry == null)
            {
                return new RacEvaluationResultOutput
                {
                    IsEligible = false,
                    EvaluationDetails = JsonConvert.SerializeObject(new { Error = "Inquiry not found" })
                };
            }

            var evaluationResult = RacEvaluationEngine.Evaluate(
                racCriteria,
                user,
                request.yakeenUser,
                request.dakhleeClient,
                request.simahClient,
                request.inquiry);

            // Save evaluation results
            var userRacEvaluation = new UserRacEvaluation(
                request.inquiry.Id,
                request.fundingRequestId,
                request.providerId,
                request.externalId,
                user.ClientId,
                user.ClientTypeId,
                isSaudi,
                request.productTypeId,
                racCriteria.Id,
                _globalInfo.UserId);

            userRacEvaluation.IsEligible = evaluationResult.IsEligible;
            userRacEvaluation.MinSalaryAccepted = evaluationResult.MinSalaryAccepted;
            userRacEvaluation.LengthOfServiceAccepted = evaluationResult.LengthOfServiceAccepted;
            userRacEvaluation.BasicToGrossAccepted = evaluationResult.BasicToGrossAccepted;
            userRacEvaluation.SimahScoreAccepted = evaluationResult.SimahScoreAccepted;
            userRacEvaluation.ChequesAccepted = evaluationResult.ChequesAccepted;
            userRacEvaluation.CourtCasesAccepted = evaluationResult.CourtCasesAccepted;
            userRacEvaluation.WriteOffAccepted = evaluationResult.WriteOffAccepted;
            userRacEvaluation.MaxFinanceAmountAccepted = evaluationResult.MaxFinanceAmountAccepted;
            userRacEvaluation.DelinquencyRulesAccepted = evaluationResult.DelinquencyRulesAccepted;
            userRacEvaluation.EvaluationDetails = JsonConvert.SerializeObject(evaluationResult.EvaluationDetails);
            userRacEvaluation.EvaluatedDate = DateTime.Now;

            await _unitOfWork.UserRacEvaluation.AddAsync(userRacEvaluation, token);
            await _unitOfWork.CompleteAsync(token);

            // Map to output DTO
            return new RacEvaluationResultOutput
            {
                IsEligible = evaluationResult.IsEligible,
                RacCriteriaId = racCriteria.Id,
                MinSalaryAccepted = evaluationResult.MinSalaryAccepted,
                LengthOfServiceAccepted = evaluationResult.LengthOfServiceAccepted,
                BasicToGrossAccepted = evaluationResult.BasicToGrossAccepted,
                SimahScoreAccepted = evaluationResult.SimahScoreAccepted,
                ChequesAccepted = evaluationResult.ChequesAccepted,
                CourtCasesAccepted = evaluationResult.CourtCasesAccepted,
                WriteOffAccepted = evaluationResult.WriteOffAccepted,
                MaxFinanceAmountAccepted = evaluationResult.MaxFinanceAmountAccepted,
                DelinquencyRulesAccepted = evaluationResult.DelinquencyRulesAccepted,
                MaxFinanceAmount = evaluationResult.MaxFinanceAmount,
                EvaluationDetails = JsonConvert.SerializeObject(evaluationResult.EvaluationDetails)
            };
        }
    }
}
