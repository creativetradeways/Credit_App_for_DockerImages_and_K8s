using System;
using AutoMapper;
using CREDIT.Auth.Application.Services.UseCases.DTO;
using CREDIT.Auth.Core.Dto.Authentication;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Complains.Input;
using CREDIT.Auth.Core.Dto.IDto.Notification;
using CREDIT.Auth.Core.Dto.Tickets;
using CREDIT.Auth.Core.Dto.User;
using CREDIT.Auth.Core.Entities;
using CREDIT.Auth.Core.Entities.Complains;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.Integeration.Notification;
using CREDIT.Auth.Core.Entities.Profile;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Core.Enum;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Integration.Core.Dto.Integeration.Nafath;
using CREDIT.Integration.Core.Entities.Integeration.Nafath;
using CREDIT.Auth.Core.Enum;

namespace CREDIT.Auth.Application.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //identity user

            CreateMap<BeginRegisterInput, ApplicationUser<string>>()
                .ForMember(m => m.Id, op => op.Ignore())
                .ForMember(dest => dest.UserName, input => input.MapFrom(i => i.Email));



            CreateMap<ApplicationUser<string>, BeginRegisterInput>();
            CreateMap<ApplicationUser<string>, UserAllDto>();

            CreateMap<UserUpdateInput, ApplicationUser<string>>()
                .ForMember(m => m.Id, op => op.Ignore());

            CreateMap<ApplicationUser<string>, UserUpdateInput>();


            //SessionDto
            CreateMap<ApplicationUser<string>, SessionDto>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id));

            CreateMap<NotificationDto, Notification>().ReverseMap();

            CreateMap<Complain, CreateComplainInputDto>().ReverseMap();

            CreateMap<UserTicket, GetAllUserTicketsOutputDto>()
                .ForMember(dest => dest.Id, input => input.MapFrom(i => i.Id))
                .ForMember(dest => dest.Status, input => input.MapFrom(i => Enum.GetName(typeof(TicketStatusEnum), i.TicketStatusId)))
                .ForMember(dest => dest.UserDescription, input => input.MapFrom(i => i.UserDescription))
                .ForMember(dest => dest.Details, input => input.MapFrom(i => i.Details))
                .ForMember(dest => dest.LoanNo, input => input.MapFrom(i => i.LoanNo))
                .ReverseMap();

            CreateMap<GetTicketTypeOutPutDto, TicketType>().ReverseMap();

            CreateMap<Device, DeviceDTO>().ReverseMap();
            CreateMap<SendNafathResponseModel, NafathRequest>().ReverseMap();            

        }
    }
}
