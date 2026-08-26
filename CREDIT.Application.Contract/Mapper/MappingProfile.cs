using AutoMapper;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Dto;
using System.Linq;
using CREDIT.Application.DTO.Dto.CreditAssessment;
using CREDIT.Core.Global;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;
using CREDIT.Application.DTO.Dto.Statistics;
using CREDIT.Core.Entities.NQDI.Statistics;
using CREDIT.Core.Dto.Integraion.Approval;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Core.Entities.Funding;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Application.DTO.Dto.Providers.Output;

namespace CREDIT.Application.Contract.Mapper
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
            CreateMap<UserLoan, FundingResponse>()
                .ForMember(dest => dest.AmountFinancing,
                    src => src.MapFrom(x => x.LoanAmount))
                .ReverseMap();

            CreateMap<GetProviderListOutputDto, Provider>().ReverseMap();
            CreateMap<FinalApprovalRequestDto, FinalApprovalRequest>().ReverseMap();

            CreateMap<FinalApprovalResponse, FinalApprovalResponseDto>().ReverseMap();
            CreateMap<FundingRequestDto, InquiryRequest>()
             .ForMember(dest => dest.JobSectorCode, src => src.MapFrom(x => x.JobSector))
             .ForMember(dest => dest.ProductTypeId, src => src.MapFrom(x => x.ProductTypes)).ReverseMap()
             .ForMember(dest => dest.QuotationPDF, opt => opt.Ignore());
            CreateMap<InitInquiryOutputDto, InquiryRequest>().ReverseMap();
            CreateMap<FinalApprovalRequest, InquiryRequest>().ReverseMap();
            CreateMap<FinalApprovalRequest, Provider>()
             .ForMember(dest => dest.Key, src => src.MapFrom(x => x.Key))
             .ForMember(dest => dest.Id, src => src.MapFrom(x => x.ProviderId))
             .ForMember(dest => dest.NameEn, src => src.MapFrom(x => x.ProviderName)).ReverseMap();
            CreateMap<FinalApprovalRequestDto, FinalApprovalRequest>().ReverseMap();
            CreateMap<YakeenAddress, FinalApprovalRequestDto>().ReverseMap();
            CreateMap<FinalApprovalResponse, FinalApprovalResponseDto>().ReverseMap();

        }
    }
}
