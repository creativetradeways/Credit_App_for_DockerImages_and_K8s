using AutoMapper;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Entities.Identity;

namespace CREDIT.Auth.Application.Dashboard.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //identity user

            CreateMap<BeginDashboardRegisterInput, ApplicationUser<string>>()
                .ForMember(m => m.Id, op => op.Ignore())
                .ForMember(dest => dest.Email, input => input.MapFrom(i => i.CompanyEmail))
                .ForMember(dest => dest.UserName, input => input.MapFrom(i => i.CompanyEmail));

            CreateMap<ApplicationUser<string>, BeginDashboardRegisterInput>();       

        }
    }
}
