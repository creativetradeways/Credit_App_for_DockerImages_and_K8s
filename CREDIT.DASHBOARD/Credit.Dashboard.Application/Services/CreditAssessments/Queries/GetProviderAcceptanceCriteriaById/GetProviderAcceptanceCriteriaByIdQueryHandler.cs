using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using MediatR;

namespace Credit.Dashboard.Application.Services.CreditAssessments.Queries.GetProviderAcceptanceCriteriaById
{
	public class GetProviderAcceptanceCriteriaByIdQueryHandler : IRequestHandler<GetProviderAcceptanceCriteriaByIdQuery, ProviderAcceptanceCriteriaOutput>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly GlobalInfo _globalInfo;
		private readonly IProviderUserManager _userManager;

		public GetProviderAcceptanceCriteriaByIdQueryHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo, IProviderUserManager userManager)
		{
			_unitOfWork = unitOfWork;
			_globalInfo = globalInfo;
			_userManager = userManager;
		}

		public async Task<ProviderAcceptanceCriteriaOutput> Handle(GetProviderAcceptanceCriteriaByIdQuery request, CancellationToken token)
		{

			var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);

			if (!loggedInUser.ProviderId.HasValue)
				throw new AppException(ExceptionEnum.ProviderIdIsRequired);

			var result = await _unitOfWork.CreditAssessment.GetCreditAssessmentDetailsById(request.id, token);
			if (result == null)
				throw new AppException(ExceptionEnum.EmptyResponse);

            //return Mapper.MapperObject.Mapper.Map<ProviderAcceptanceCriteriaOutput>(result); 

            var mapped = Mapper.MapperObject.Mapper.Map<ProviderAcceptanceCriteriaOutput>(result);

            if (result?.CreditAssessmentMilitaryJobTitles != null &&
                result.CreditAssessmentMilitaryJobTitles.Any())
            {
                mapped.CreditAssessmentMilitaryJobTitleIdList = result.CreditAssessmentMilitaryJobTitles
                    .Select(x => x.MilitaryJobTitleId.ToString())
                    .ToList();

                mapped.CreditAssessmentMilitaryJobTitleIds = result.CreditAssessmentMilitaryJobTitles
                    .Select(x =>
                        GlobalInfo.Lang == "ar"
                            ? x.MilitaryJobTitle.NameAr
                            : x.MilitaryJobTitle.NameEn)
                    .ToList();
            }
            else
            {
                mapped.CreditAssessmentMilitaryJobTitleIdList = new List<string>();
                mapped.CreditAssessmentMilitaryJobTitleIds = new List<string>();
            }

            return mapped;
		}
	}
}
