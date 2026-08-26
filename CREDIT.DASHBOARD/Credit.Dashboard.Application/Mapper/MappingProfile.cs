using AutoMapper;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Dto;
using System.Linq;
using CREDIT.Core.Global;
using CREDIT.Core.Entities.NQDI.Statistics;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Dto.NQDI.Provider;
using CREDIT.Application.DTO.Dto.CreditAssessment.Input;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;
using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Application.DTO.Dto.Providers.Output;
using CREDIT.Application.DTO.Dto.Statistics.Output;

namespace Credit.Dashboard.Application.Mapper
{
    public class MappingProfile : Profile
    {
        private readonly GlobalInfo _globalInfo;

        public MappingProfile(GlobalInfo globalInfo)
        {
            _globalInfo = globalInfo;
        }

        public MappingProfile()
        {

            CreateMap<GetForbiddenCountriesOutputDto, Country>().ReverseMap();
            CreateMap<GetForbiddenCountriesOutputDto, ForbiddenCountryDTO>().ReverseMap();

            CreateMap<GetProviderListOutputDto, Provider>().ReverseMap();

            CreateMap<CreditAssessment, CreditAssessmentDTO>();

            //CreateMap<CalculatorSettings, CalculatorSettingsDto>();

            CreateMap<CalculatorSettings, CalculatorSettingsDto>()
                .ForMember(
                    dest => dest.CalculatorSettingMilitaryJobTitleIds,
                    opt => opt.MapFrom(src =>
                        src.CalculatorSettingsMilitaryJobTitles
                            .Select(x => x.MilitaryJobTitleId)
                            .ToList()
                    )
                );

            CreateMap<CreditAssessment, ProviderAcceptanceCriteriaInput>()
                .ForMember(dest => dest.CreditAssessmentJobSectorIds, opt => opt.MapFrom(src => src.CreditAssessmentJobSectors.Select(c => c.JobSectorId).ToList()))
                .ForMember(dest => dest.NameAr, opt => opt.MapFrom(src => src.NameAr))
                .ForMember(dest => dest.NameEn, opt => opt.MapFrom(src => src.NameEn))
                .ForMember(dest => dest.ProductTypeId, opt => opt.MapFrom(src => src.ProductTypeId))
                .ForMember(dest => dest.ClientIdTypeId, opt => opt.MapFrom(src => src.ClientIdTypeId))
                //.ForMember(dest => dest.MinLoanAmount, opt => opt.MapFrom(src => src.MinLoanAmount))
                //.ForMember(dest => dest.MaxLoanAmount, opt => opt.MapFrom(src => src.MaxLoanAmount))
                .ForMember(dest => dest.MinSalary, opt => opt.MapFrom(src => src.MinSalary))
                .ForMember(dest => dest.MinFinancingPeriodMonths, opt => opt.MapFrom(src => src.MinFinancingPeriodMonths))
                //.ForMember(dest => dest.DPR, opt => opt.MapFrom(src => src.DPR))
                .ForMember(dest => dest.MinAgeYears, opt => opt.MapFrom(src => src.MinAgeYears))
                .ForMember(dest => dest.MaxAgeYears, opt => opt.MapFrom(src => src.MaxAgeYears))
                .ForMember(dest => dest.MinWorkingMonths, opt => opt.MapFrom(src => src.MinWorkingMonths));
            //.ForMember(dest => dest.MinSimahScore, opt => opt.MapFrom(src => src.MinSimahScore));


            CreateMap<CreditAssessment, CreditAssessmentDTO>()
           .ForMember(dest => dest.CreditAssessmentJobSectors, opt => opt.MapFrom(src => src.CreditAssessmentJobSectors));

            CreateMap<CreditAssessmentDTO, ProviderAcceptanceCriteriaOutput>()
                       .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.CreditAssessment.Id))
                       .ForMember(dest => dest.IsSupportedFinance, opt => opt.MapFrom(src => src.CreditAssessment.IsSupportedFinance))
                       .ForMember(dest => dest.IsEmployerAccreditedWithBank, opt => opt.MapFrom(src => src.CreditAssessment.IsEmployerAccreditedWithBank))
                       .ForMember(dest => dest.NameAr, opt => opt.MapFrom(src => src.CreditAssessment.NameAr))
                       .ForMember(dest => dest.NameEn, opt => opt.MapFrom(src => src.CreditAssessment.NameEn))
                       .ForMember(dest => dest.ProductTypeId, opt => opt.MapFrom(src => src.CreditAssessment.ProductTypeId))
                       .ForMember(dest => dest.ClientIdTypeId, opt => opt.MapFrom(src => src.CreditAssessment.ClientIdTypeId))
                       .ForMember(dest => dest.ProductType, opt => opt.MapFrom(src => GlobalInfo.Lang == "ar" ? src.CreditAssessment.ProductType.NameAr : src.CreditAssessment.ProductType.NameEn))
                       .ForMember(dest => dest.ClientIdType, opt => opt.MapFrom(src => GlobalInfo.Lang == "ar" ? src.CreditAssessment.ClientIdType.NameAr : src.CreditAssessment.ClientIdType.NameEn))
                       .ForMember(dest => dest.MinLoanAmount, opt => opt.MapFrom(src => src.CreditAssessment.MinLoanAmount))
                       .ForMember(dest => dest.MaxLoanAmount, opt => opt.MapFrom(src => src.CreditAssessment.MaxLoanAmount))
                       .ForMember(dest => dest.MinSalary, opt => opt.MapFrom(src => src.CreditAssessment.MinSalary))
                       .ForMember(dest => dest.MinFinancingPeriodMonths, opt => opt.MapFrom(src => src.CreditAssessment.MinFinancingPeriodMonths))
                       .ForMember(dest => dest.MaxFinancingPeriodMonths, opt => opt.MapFrom(src => src.CreditAssessment.MaxFinancingPeriodMonths))
                       //.ForMember(dest => dest.DPR, opt => opt.MapFrom(src => src.CreditAssessment.DPR))
                       .ForMember(dest => dest.MinAgeYears, opt => opt.MapFrom(src => src.CreditAssessment.MinAgeYears))
                       .ForMember(dest => dest.MaxAgeYears, opt => opt.MapFrom(src => src.CreditAssessment.MaxAgeYears))
                       .ForMember(dest => dest.MinWorkingMonths, opt => opt.MapFrom(src => src.CreditAssessment.MinWorkingMonths))
                       .ForMember(dest => dest.MinSimahScore, opt => opt.MapFrom(src => src.CreditAssessment.MinSimahScore))
                       .ForMember(dest => dest.CreditAssessmentJobSectorIds, opt => opt.MapFrom(src => src.CreditAssessment.CreditAssessmentJobSectors
                               .Select(cajs => GlobalInfo.Lang == "ar" ? cajs.JobSector.NameAr : cajs.JobSector.NameEn).ToList()))
                         .ForMember(dest => dest.CreditAssessmentJobSectorIdList, opt => opt.MapFrom(src => src.CreditAssessment.CreditAssessmentJobSectors
                               .Select(cajs => cajs.JobSectorId).ToList()));

            CreateMap<PagingOutput<CreditAssessmentDTO>, PagingOutput<ProviderAcceptanceCriteriaOutput>>()
                .ForMember(dest => dest.Result, opt => opt.MapFrom(src => src.Result))
                .ForMember(dest => dest.Total, opt => opt.MapFrom(src => src.Total));

            CreateMap<PagingOutput<CreditAssessment>, PagingOutput<CreditAssessmentDTO>>()
                .ForMember(dest => dest.Result, opt => opt.MapFrom(src => src.Result.Select(ca => new CreditAssessmentDTO
                {
                    CreditAssessment = ca,
                    CreditAssessmentJobSectors = ca.CreditAssessmentJobSectors.ToList()
                }).ToList()))
                .ForMember(dest => dest.Total, opt => opt.MapFrom(src => src.Total));

            CreateMap<RequestStatisticsResult, RequestStatisticsResultOutput>()
                .ForMember(dest => dest.RequestsPerProduct, opt => opt.MapFrom(src => src.RequestsPerProduct))
                .ForMember(dest => dest.RequestsPerStatus, opt => opt.MapFrom(src => src.RequestsPerStatus));

        }
    }
}
