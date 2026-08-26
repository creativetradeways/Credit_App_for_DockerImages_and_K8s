using AutoMapper;
using Credit.Admin.Application.Dto.ComplaintsDto;
using Credit.Admin.Application.Dto.Provider;
using CREDIT.Auth.Core.Entities.Complains;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Core.Enum;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Notifications;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Global;
using Microsoft.AspNetCore.Identity;
using NQDI.Admin.Application.Dto;
using NQDI.Admin.Core.IDto.Notification;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using CREDIT.Auth.Core.Enum;
using CREDIT.Integration.Core.Entities.Integeration.HyperPay;
using Credit.Admin.Application.Dto.CustomerFeesDto;
//using Notification = NQDI.Dashboard.Core.Entities.Auth.Notification;
namespace NQDI.Admin.Application.Mapper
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
            CreateMap<Invoice, InvoiceDto>().ReverseMap();

            CreateMap<Provider, ProviderDto>()
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive ? "Active" : "InActive"));
            CreateMap<ProviderDto, Provider>()
                 .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive != null && src.IsActive.ToLower() == "active"));
            CreateMap<EmailNotification, EmailNotificationDto>().ReverseMap();
            CreateMap<SmsNotification, SmsNotificationDto>().ReverseMap();
            CreateMap<ProviderCommission, ProviderCommissionDto>()
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive ? "Active" : "InActive"));
            CreateMap<ProviderCommissionDto, ProviderCommission>()
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive.ToLower() == "active" ? 1 : 0));
            //CREDIT.Core.Entities.Notifications.SmsNotification
            //NQDI.Admin.Core.IDto.Notification.SmsNotificationDto,
            //identity user
            //CreateMap<UserDto, ApplicationUser>()
            //.ForMember(m => m.UserRoles, op => op.Ignore())
            //.ForMember(m => m.Id, op => op.Ignore());
            //CreateMap<ApplicationUser, UserDto>();
            //CreateMap<ApplicationUser, UserAllDto>();
            //.ForMember(s => s.ManagerName, o => o.MapFrom(s => s.Manager.FullName))
            //.ForMember(s => s.DepartmentName, o => o.MapFrom(s => GlobalInfo.lang == "ar" ? s.Department.NameAr : s.Department.NameEn))
            //.ForMember(s => s.Status, o => o.MapFrom(s => s.IsStopped ? "Stopped" : "Active"));
            //CreateMap<UserUpdateDto, ApplicationUser>()
            //.ForMember(m => m.UserRoles, op => op.Ignore())
            //.ForMember(m => m.Id, op => op.Ignore());
            //CreateMap<ApplicationUser, UserUpdateDto>();
            //identity userRoles
            //CreateMap<IdentityUserRole<string>, UserRoleDto>().ReverseMap();
            //CreateMap<ApplicationRole, UserRoleDto>()
            //.ForMember(m => m.RoleId, op => op.MapFrom(mp => mp.Id))
            //.ForMember(m => m.RoleName, op => op.MapFrom(mp => mp.Name))
            //.ReverseMap();
            //identity role
            //CreateMap<ApplicationRole, RoleDto>();
            //CreateMap<RoleDto, ApplicationRole>()
            //    .ForMember(m => m.Id, op => op.Condition(con=> !string.IsNullOrEmpty(con.Id)))
            //    ;
            //CreateMap<RolePermission, RolePermissionDto>()
            //    .ForMember(m => m.PermissionName, op => op.MapFrom(mp => mp.Permission.Name));
            //CreateMap<RolePermissionDto, RolePermission>();
            //CreateMap<RoleDto, ApplicationRole>()
            //	.ForMember(m => m.Id, op => op.Ignore())
            //	.ForMember(m => m.RolePermissions, op => op.Ignore())
            //	;
            //CreateMap<ApplicationRole, RoleDto>();
            //CreateMap<RolePermissionDto, RolePermission>();
            //.ForMember(m => m.RoleId, op => op.Ignore())
            //.ForMember(m => m.Role, op => op.Ignore());
            //CreateMap<RolePermission, RolePermissionDto>();
            //CreateMap<Permission, PermissionDto>().ReverseMap();
            //entities
            //CreateMap<Department, DepartmentDto>();
            //CreateMap<DepartmentDto, Department>();			

            //CreateMap<ProviderDto, Provider>();

            //Provider
            //CreateMap<UserLoan, UserLoanDto>().ReverseMap();
            //Member
            //CreateMap<User, MemberDto>()
            //	.ForMember(dest => dest.HasProduct, opt => opt.MapFrom(src => src.IsActive ? "Yes" : "No"))
            //	.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive ? "Enabled" : "Disabled"));
            //MemberCredit

            //Member
            //CreateMap<UserWithLoans, MemberDto>()
            //	.ForMember(dest => dest.HasProduct, opt => opt.MapFrom(src => src.UserLoans.Count < 1 ? "No" : "Yes"))
            //	.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive.Value ? "Enabled" : "Disabled"))
            //	.ForMember(dest => dest.UserProducts, opt => opt.MapFrom(src => src.UserLoans));
            //MemberCredit
            //CreateMap<UserWithCreditCards, MemberDto>()
            //	.ForMember(dest => dest.HasProduct, opt => opt.MapFrom(src => src.UserCreditCards.Count < 1 ? "No" : "Yes"))
            //	.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive.Value ? "Enabled" : "Disabled"))
            //	.ForMember(dest => dest.UserProducts, opt => opt.MapFrom(src => src.UserCreditCards));
            //MemberAutoLeasing
            //CreateMap<UserWithVehcile, MemberDto>()
            //	.ForMember(dest => dest.HasProduct, opt => opt.MapFrom(src => src.UserVehicls.Count < 1 ? "No" : "Yes"))
            //	.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive.Value ? "Enabled" : "Disabled"))
            //	.ForMember(dest => dest.UserProducts, opt => opt.MapFrom(src => src.UserVehicls));
            //
            //CreateMap<UserProducts, UserLoanWithDates>().ReverseMap();
            //CreateMap<UserProducts, UserCreditCardWithDates>().ReverseMap();
            //CreateMap<UserProducts, UserVehcileWithDates>().ReverseMap();




            //Member
            //CreateMap<User, NaqdiUserDto>();
            //MemberCredit

            //Member
            //CreateMap<ApprovementQueue, FinanceDto>()
            //	.ForMember(d => d.ErrorCode, o => o.MapFrom(s => Enum.GetName(typeof(ErrorCodes), s.ErrorCode)))
            //	.ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.User.ClientId))
            //	.ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.UserName));

            //SessionDto
            ////CreateMap<ApplicationUser, SessionDto>()
            //	.ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id));
            //.ForMember(dest => dest.UserDepartment, opt => opt.MapFrom(src => src.DepartmentId))
            //.ForMember(dest => dest.IsAdmin, opt => opt.MapFrom(src => src.UserRoles.Any(r => r.IsAdmin == true)));
            //CreateMap<NotificationDto, Notification>().ReverseMap();
            CreateMap<UserTicketDto, UserTicket>();
            CreateMap<UserTicketComment, UserTicketCommentDto>();
            CreateMap<UserTicketCommentDto, UserTicketComment>();
            CreateMap<CustomerInvoice, CustomerInvoiceDto>();
            CreateMap<CustomerInvoiceDto, CustomerInvoice>();
            CreateMap<ComplainComment, ComplainCommentDto>();
            CreateMap<ComplainCommentDto, ComplainComment>();
            CreateMap<HyperPayAmount, CustomerFeesDto>()
                 .ForMember(dest => dest.Id,
                 opt => opt.MapFrom(src => (long)src.Id))
              .ForMember(dest => dest.ProductType,
                 opt => opt.MapFrom(src => src.ProductTypeId))
              ;
            CreateMap<CustomerFeesDto, HyperPayAmount>()
               .ForMember(dest => dest.ProductTypeId,
                 opt => opt.MapFrom(src => src.ProductType))
                .ForMember(dest => dest.Id,
                 opt => opt.MapFrom(src => (int)src.Id))
                ;
            CreateMap<ComplaintsDto, Complain>();
            CreateMap<Complain, ComplaintsDto>()
                 .ForMember(dest => dest.CreateDate,
                 opt => opt.MapFrom(src => src.CreateDate.ToString("dd-MM-yyyy")));

            //CreateMap<UserTicket, UserTicketDto>()
            //    .ForMember(d => d.StatusName, o => o.MapFrom(s => Enum.GetName(typeof(TicketStatusEnum), s.TicketStatusId)));

            CreateMap<UserTicket, UserTicketDto>()

             .ForMember(dest => dest.TicketStatus,
                 opt => opt.MapFrom(s => Enum.GetName(typeof(TicketStatusEnum), s.TicketStatusId)))

             .ForMember(dest => dest.TicketType,
                 opt => opt.MapFrom(src => src.TicketType != null ? src.TicketType.NameEn : ""))

             .ForMember(dest => dest.TicketPriority,
                 opt => opt.MapFrom(src => src.TicketPriority != null
                     ? src.TicketPriority.NameEn
                     : (src.TicketPriorityId.HasValue ? Enum.GetName(typeof(TicketPriorityEnum), src.TicketPriorityId.Value) : "")))

             .ForMember(dest => dest.TicketSource,
                 opt => opt.MapFrom(src => src.TicketSource != null
                     ? src.TicketSource.NameEn
                     : (src.TicketSourceId.HasValue ? Enum.GetName(typeof(TicketSourceEnum), src.TicketSourceId.Value) : "")))

             .ForMember(dest => dest.ProductType,
                 opt => opt.MapFrom(src => Enum.GetName(typeof(ProductTypeEnum), src.ProductTypeId) ?? ""))

             .ForMember(dest => dest.AssignedDepartment,
                 opt => opt.MapFrom(src => src.AssignedDepartment != null
                     ? src.AssignedDepartment.NameEn
                     : (src.AssignedDepartmentId.HasValue ? Enum.GetName(typeof(DepartmentEnum), src.AssignedDepartmentId.Value) : "")))

            // .ForMember(dest => dest.CreateDate,
            //    opt => opt.MapFrom(src => src.CreateDate))
            //.ForMember(dest => dest.UpdateDate,
            //    opt => opt.MapFrom(src => src.UpdateDate))

            .ForMember(dest => dest.TktCreateByClientId,
                       opt => opt.MapFrom(src => src.TktCreateByUser.ClientId))
            .ForMember(dest => dest.TktCreateByName,
                       opt => opt.MapFrom(src => src.TktCreateByUser.Name ?? src.TktCreateByUser.UserName))
            .ForMember(dest => dest.TktCreateByEmail,
                       opt => opt.MapFrom(src => src.TktCreateByUser.Email))
            .ForMember(dest => dest.TktCreateByPhoneNumber,
                       opt => opt.MapFrom(src => src.TktCreateByUser.PhoneNumber))

            .ForMember(dest => dest.TicketRequesterClientId,
                       opt => opt.MapFrom(src => src.TicketRequesterClientId ?? src.TktCreateByUser.ClientId))
            .ForMember(dest => dest.TicketRequesterName,
                       opt => opt.MapFrom(src => src.TicketRequesterName ?? src.TktCreateByUser.Name ?? src.TktCreateByUser.UserName))
            .ForMember(dest => dest.TicketRequesterEmail,
                       opt => opt.MapFrom(src => src.TicketRequesterEmail ?? src.TktCreateByUser.Email))
            .ForMember(dest => dest.TicketRequesterPhoneNumber,
                       opt => opt.MapFrom(src => src.TicketRequesterPhoneNumber ?? src.TktCreateByUser.PhoneNumber))

             .ForMember(dest => dest.AssignedManagerName,
                       opt => opt.MapFrom(src => src.AssignedManager != null ? src.AssignedManager.Name : src.AssignedManager.UserName))
            .ForMember(dest => dest.AssignedUserName,
                       opt => opt.MapFrom(src => src.AssignedUser != null ? src.AssignedUser.Name : src.AssignedUser.UserName));

        }
    }
}
