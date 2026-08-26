using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Dto;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using MediatR;

namespace Credit.Dashboard.Application.Services.CreditAssessments.Queries
{
	public class GetAllProviderAcceptanceCriteriaQueryHandler : IRequestHandler<GetAllProviderAcceptanceCriteriaQuery, PagingOutput<ProviderAcceptanceCriteriaOutput>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly GlobalInfo _globalInfo;
		private readonly IProviderUserManager _userManager;

		public GetAllProviderAcceptanceCriteriaQueryHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo, IProviderUserManager userManager)
		{
			_unitOfWork = unitOfWork;
			_globalInfo = globalInfo;
			_userManager = userManager;
		}

		public async Task<PagingOutput<ProviderAcceptanceCriteriaOutput>> Handle(GetAllProviderAcceptanceCriteriaQuery request, CancellationToken token)
		{

			var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);

			if (!loggedInUser.ProviderId.HasValue)
				throw new AppException(ExceptionEnum.ProviderIdIsRequired);

			var result = await _unitOfWork.CreditAssessment.GetAllCreditAssessmentsWithRelatedData(loggedInUser.ProviderId.Value, request.request.PageNumber, request.request.PageSize, token);
			if (result == null)
				throw new AppException(ExceptionEnum.EmptyResponse);

            //return Mapper.MapperObject.Mapper.Map<PagingOutput<ProviderAcceptanceCriteriaOutput>>(result);
            var mapped = Mapper.MapperObject.Mapper.Map<PagingOutput<ProviderAcceptanceCriteriaOutput>>(result);

            foreach (var item in mapped.Result)
            {
                var source = result.Result.FirstOrDefault(x => x.CreditAssessment.Id == item.id);

                if (source?.CreditAssessment.CreditAssessmentMilitaryJobTitles != null &&
                    source.CreditAssessment.CreditAssessmentMilitaryJobTitles.Any())
                {
                    item.CreditAssessmentMilitaryJobTitleIdList = source.CreditAssessment.CreditAssessmentMilitaryJobTitles
                        .Select(x => x.MilitaryJobTitleId.ToString())
                        .ToList();

                    item.CreditAssessmentMilitaryJobTitleIds = source.CreditAssessment.CreditAssessmentMilitaryJobTitles
                        .Select(x =>
                            GlobalInfo.Lang == "ar"
                                ? x.MilitaryJobTitle.NameAr
                                : x.MilitaryJobTitle.NameEn)
                        .ToList();
                }
                else
                {
                    item.CreditAssessmentMilitaryJobTitleIdList = new List<string>();
                    item.CreditAssessmentMilitaryJobTitleIds = new List<string>();
                }
            }

            return mapped;

        }
	}
}
