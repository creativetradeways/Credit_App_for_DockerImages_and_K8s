using MediatR;
using System.Threading.Tasks;
using System.Threading;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.Core.Enum;
using CREDIT.Dashboard.Application;
using CREDIT.Core.Entities.Providers;
using System.Linq;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Entities.Lookups;
using System.Collections.Generic;
using CREDIT.Application.DTO.Dto.CreditAssessment.Input;

namespace Credit.Dashboard.Application.Services.CreditAssessments.Commands
{
	public class UpdateProviderAcceptanceCriteriaCommandHandler : IRequestHandler<UpdateProviderAcceptanceCriteriaCommand, bool>
	{
		private readonly GlobalInfo _globalInfo;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IProviderUserManager _userManager;

		public UpdateProviderAcceptanceCriteriaCommandHandler(GlobalInfo globalInfo, IUnitOfWork unitOfWork, IProviderUserManager userManager)
		{
			_globalInfo = globalInfo;
			_unitOfWork = unitOfWork;
			_userManager = userManager;
		}
		public async Task<bool> Handle(UpdateProviderAcceptanceCriteriaCommand request, CancellationToken token)
		{
			var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);

			if (!loggedInUser.ProviderId.HasValue)
				throw new AppException(ExceptionEnum.ProviderIdIsRequired);

			var provider = await _unitOfWork.Provider.GetById(loggedInUser.ProviderId.Value, token);
			if (provider == null || loggedInUser.ProviderId.Value != provider.Id)
				throw new AppException(ExceptionEnum.ModelNotValid);

			if (_globalInfo.UserTypeId != Constants.ProviderAdminUser)
				throw new AppException(ExceptionEnum.UserMustBeAdmin);

			var creditAssessment = await _unitOfWork.CreditAssessment.GetCreditAssessmentDetailsById(request.id, token);
			if (creditAssessment == null)
				throw new AppException(ExceptionEnum.EmptyResponse);

			if (creditAssessment.CreditAssessment.ProviderId != loggedInUser.ProviderId.Value)
				throw new AppException(ExceptionEnum.ModelNotValid);

			await ValidateProductAndClientTypes(request.request, token);

			ValidateAgeAndLoanAmountRanges(request.request);

			var creditAssessmentToUpdate = creditAssessment.CreditAssessment;

			UpdateCreditAssessmentFields(creditAssessmentToUpdate, request.request);
			
			ValidateAgeAndLoanAmountRanges(new ProviderAcceptanceCriteriaInput
			{
				MinAgeYears = creditAssessmentToUpdate.MinAgeYears,
				MaxAgeYears = creditAssessmentToUpdate.MaxAgeYears,
				MinLoanAmount = creditAssessmentToUpdate.MinLoanAmount,
				MaxLoanAmount = creditAssessmentToUpdate.MaxLoanAmount
			});

			if (request.request.CreditAssessmentJobSectorIds != null && request.request.CreditAssessmentJobSectorIds.Any())
			{
				var jobSectors = await _unitOfWork.JobSectors.GetByIdsAsync(request.request.CreditAssessmentJobSectorIds, token);
				if (jobSectors.Any())
				{
					RemoveUnselectedJobSectors(creditAssessment.CreditAssessmentJobSectors, request.request.CreditAssessmentJobSectorIds, token);
					await AddNewJobSectors(creditAssessmentToUpdate, request.request.CreditAssessmentJobSectorIds, jobSectors, token);
				}
			}
		//ffk//
			creditAssessmentToUpdate.IsSupportedFinance = request.request.IsSupportedFinance;

            if (await _unitOfWork.CreditAssessment.IsDuplicateCreditAssessmentAsync(creditAssessmentToUpdate, false, token))
				throw new AppException(ExceptionEnum.RecordAlreadyExist);

			await _unitOfWork.CreditAssessment.UpdateAsync(creditAssessmentToUpdate, token);
			await _unitOfWork.CompleteAsync(token);

			return true;
		}

		private async Task ValidateProductAndClientTypes(ProviderAcceptanceCriteriaInput request, CancellationToken token)
		{
			if (request.ProductTypeId.HasValue)
			{
				var productType = await _unitOfWork.ProductType.GetProductByIdAsync(request.ProductTypeId.Value, token);
				if (productType == null)
					throw new AppException(ExceptionEnum.ModelNotValid);
			}

			if (request.ClientIdTypeId.HasValue)
			{
				var clientId = await _unitOfWork.ClientIdType.GetClientByIdAsync(request.ClientIdTypeId.Value, token);
				if (clientId == null)
					throw new AppException(ExceptionEnum.ModelNotValid);
			}
		}

		private void ValidateAgeAndLoanAmountRanges(ProviderAcceptanceCriteriaInput request)
		{
			if (request.MinAgeYears.HasValue && request.MaxAgeYears.HasValue)
			{
				if (request.MinAgeYears > request.MaxAgeYears)
					throw new AppException(ExceptionEnum.ModelNotValid); 
			}

			if (request.MinLoanAmount.HasValue && request.MaxLoanAmount.HasValue)
			{
				if (request.MinLoanAmount > request.MaxLoanAmount)
					throw new AppException(ExceptionEnum.ModelNotValid); 
			}
		}

		private void UpdateCreditAssessmentFields(CreditAssessment creditAssessmentToUpdate, ProviderAcceptanceCriteriaInput request)
		{
			creditAssessmentToUpdate.NameAr = request.NameAr ?? creditAssessmentToUpdate.NameAr;
			creditAssessmentToUpdate.NameEn = request.NameEn ?? creditAssessmentToUpdate.NameEn;
			creditAssessmentToUpdate.ProductTypeId = request.ProductTypeId ?? creditAssessmentToUpdate.ProductTypeId;
			creditAssessmentToUpdate.IsSaudi = request.ClientIdTypeId switch
			{
				1 => true,
				2 => false,
				_ => creditAssessmentToUpdate.IsSaudi
			};
			creditAssessmentToUpdate.ClientIdTypeId = request.ClientIdTypeId ?? creditAssessmentToUpdate.ClientIdTypeId;
			creditAssessmentToUpdate.MinLoanAmount = request.MinLoanAmount ?? creditAssessmentToUpdate.MinLoanAmount;
			creditAssessmentToUpdate.MaxLoanAmount = request.MaxLoanAmount ?? creditAssessmentToUpdate.MaxLoanAmount;
			creditAssessmentToUpdate.MinSalary = request.MinSalary ?? creditAssessmentToUpdate.MinSalary;
			creditAssessmentToUpdate.MinFinancingPeriodMonths = request.MinFinancingPeriodMonths ?? creditAssessmentToUpdate.MinFinancingPeriodMonths;
			creditAssessmentToUpdate.MaxFinancingPeriodMonths = request.MaxFinancingPeriodMonths ?? creditAssessmentToUpdate.MaxFinancingPeriodMonths;
			//creditAssessmentToUpdate.DPR = request.DPR ?? creditAssessmentToUpdate.DPR;
			creditAssessmentToUpdate.MinAgeYears = request.MinAgeYears ?? creditAssessmentToUpdate.MinAgeYears;
			creditAssessmentToUpdate.MaxAgeYears = request.MaxAgeYears ?? creditAssessmentToUpdate.MaxAgeYears;
			creditAssessmentToUpdate.MinWorkingMonths = request.MinWorkingMonths ?? creditAssessmentToUpdate.MinWorkingMonths;
			//creditAssessmentToUpdate.MinSimahScore = request.MinSimahScore ?? creditAssessmentToUpdate.MinSimahScore;
			creditAssessmentToUpdate.IsSupportedFinance=request.IsSupportedFinance;
			creditAssessmentToUpdate.IsEmployerAccreditedWithBank=request.IsEmployerAccreditedWithBank;
            //creditAssessmentToUpdate.IsEmployerAccreditedWithBank= request.IsEmployerAccreditedWithBank;

        }

		// Removes job sectors that are no longer part of the request
		private void RemoveUnselectedJobSectors(List<CreditAssessmentJobSector> existingJobSectors, List<int> newJobSectorIds, CancellationToken token)
		{
			var sectorsToRemove = existingJobSectors.Where(sector => !newJobSectorIds.Contains(sector.JobSectorId)).ToList();
			foreach (var sector in sectorsToRemove)
			{
				_unitOfWork.CreditAssessmentJobSector.DeleteAsync(sector, token);
			}
		}

		private async Task AddNewJobSectors(CreditAssessment creditAssessmentToUpdate, List<int> jobSectorIds, IEnumerable<JobSector> jobSectors, CancellationToken token)
		{
			var existingJobSectors = creditAssessmentToUpdate.CreditAssessmentJobSectors.Select(js => js.JobSectorId).ToList();
			foreach (var jobSectorId in jobSectorIds)
			{
				if (!existingJobSectors.Contains(jobSectorId))
				{
					var jobSector = jobSectors.FirstOrDefault(js => js.Id == jobSectorId);
					if (jobSector != null)
					{
						creditAssessmentToUpdate.CreditAssessmentJobSectors.Add(new CreditAssessmentJobSector
						{
							//ProviderId = creditAssessmentToUpdate.ProviderId,
							JobSectorId = jobSector.Id,
							JobSector = jobSector 
						});
					}
				}
			}
		}
	}
}
