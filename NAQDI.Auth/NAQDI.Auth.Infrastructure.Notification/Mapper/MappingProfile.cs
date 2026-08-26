using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Core.Dto.IDto.Notification;
using CREDIT.Auth.Core.Dto.User;
using CREDIT.Auth.Core.Entities;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication;
using CREDIT.Auth.Core.Entities.Integeration.Notification;
using CREDIT.Auth.Core.Dto.Complains.Input;
using CREDIT.Auth.Core.Entities.Complains;
using CREDIT.Auth.Core.Dto.Tickets;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.Profile;
using AutoMapper;

namespace CREDIT.Auth.Infrastructure.Notification.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            CreateMap<NotificationDto, CREDIT.Auth.Core.Entities.Integeration.Notification.Notification>().ReverseMap();

        }
    }
}
