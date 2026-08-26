using MediatR;
using Microsoft.AspNetCore.Hosting;
using CREDIT.Auth.Application.Services.Devices.Commands;
using CREDIT.Auth.Application.Services.Devices.Queries;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Infrastructure.Resources;
using CREDIT.Core.Enum;
using CREDIT.Integration.Core.Dto.BlackList;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Enum;
using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using Notification_Type = CREDIT.Auth.Core.Enum.Notification_Type;
using CREDIT.Auth.Core.Dto.SMS;

namespace CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands.ChangePassword
{
    public class CheckPasswordCommandHandler : IRequestHandler<CheckPasswordCommand, bool>
    {
        private readonly ProviderUserManager _userManager;
        private readonly ApplicationSignInManager _signInManager;
        private readonly AuthAppSettingsConfiguration _settings;
        private readonly IUnitOfWork _unitOfWork;
       
        private readonly IMediator _mediator;

        public CheckPasswordCommandHandler(
            ProviderUserManager userManager,
            ApplicationSignInManager signInManager,
            IUnitOfWork unitOfWork,
            AuthAppSettingsConfiguration settings,
            IWebHostEnvironment env,
            IAuthEmailNotification mailSender,
            IAuthUtilities utilities,
            IAuthSmsNotification smsProvider,
            IMediator mediator)
        {
            this._userManager = userManager;
            this._signInManager = signInManager;
            this._unitOfWork = unitOfWork;
            this._settings = settings;
            _mediator = mediator;
        }
        public async Task<bool> Handle(CheckPasswordCommand request, CancellationToken token)
        {

            var user = await _userManager.GetProviderUserByEmail(request.request.Email.Trim());
            if (user == null)
                throw new AppException(AuthExceptionEnum.UserNotFound);

            if (user.UserTypeId == Constants.CreditUserType)
                throw new AppException(AuthExceptionEnum.InvalidUserType);

            if (user.IsDeleted)
                throw new AppException(AuthExceptionEnum.UserDeleted);

            if (user.IsBlocked)
            {
                throw new AppException(AuthExceptionEnum.UserBlocked);
            }

            if (!user.PhoneNumberConfirmed)
                throw new AppException(AuthExceptionEnum.UserPhoneNotActiveConfirmed);

            if (!user.EmailConfirmed)
                throw new AppException(AuthExceptionEnum.UserEmailNotconfirmed);
            return await _userManager.CheckPasswordAsync(user, request.request.Password);
        }
    }
}
