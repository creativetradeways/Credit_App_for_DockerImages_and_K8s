using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.Logging;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Core.Dto.Integraion.Email;
using CREDIT.Core.Enum;
using CREDIT.Core.Notifications;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;

namespace CREDIT.Auth.Application.Admin.AdminServices.Authenticate.Commands.ChangeAdminUserPassword
{
    public class ChangeAdminUserPasswordCommandHandler : IRequestHandler<ChangeAdminUserPasswordCommand, bool>
    {
        private readonly UserManager<ApplicationUser<string>> _userManager;
        private readonly IUserPasswordService _userPasswordService;
        private readonly IEmailNotification _emailSender;

        public ChangeAdminUserPasswordCommandHandler(UserManager<ApplicationUser<string>> userManager, IUserPasswordService userPasswordService, IEmailNotification emailSender)
        {
            _userManager = userManager;
            _userPasswordService = userPasswordService;
            _emailSender = emailSender;
        }

        public async Task<bool> Handle(ChangeAdminUserPasswordCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Get user by Id           
                var user = await _userManager.FindByEmailAsync(request.email);

                if (user == null)
                    throw new AppException(AuthExceptionEnum.UserNotFound);

                // Check if current password is correct
                var isCurrentPasswordValid = await _userManager.CheckPasswordAsync(user, request.changePasswordInput.Password);
                if (!isCurrentPasswordValid)
                    throw new AppException(AuthExceptionEnum.PasswordMismatch); //"Current password is incorrect."

                // check against old passwords using UserPasswordService
                var isOldPassword = await _userPasswordService.CheckIsOldPassword(request.changePasswordInput.NewPassword, user.Id, cancellationToken);
                if (isOldPassword)
                    throw new AppException(AuthExceptionEnum.PasswordIdentical); //"You cannot reuse an old password."

                // Change password Identity
                var result = await _userManager.ChangePasswordAsync(user, request.changePasswordInput.Password, request.changePasswordInput.NewPassword);
                if (!result.Succeeded)
                    throw new AppException(result.Errors.FirstOrDefault()?.Description ?? "Password change failed.");

                //  Store encrypted password
                await _userPasswordService.AddUserPassword(request.changePasswordInput.NewPassword, user.Id, cancellationToken);

                await SendEmailNotification(user.Email, user.ClientId, user.Name, MailMethodsEnum.EmailChangePassword, cancellationToken);

                return true;
            }
            catch (Exception ex)
            {
                Serilog.Log.Information("OS: Change password attempt failed: " + ex.InnerException);
                throw;
            }

        }

        public async Task<bool> SendEmailNotification(string? emailTo, string? userId, string userFullName, MailMethodsEnum method, CancellationToken token)
        {
            try
            {
                var model = SendEmailInput.CreateChangePassword(
                    DateTime.Now.Date.ToString("MM/dd/yyyy"),
                    method,
                    emailTo,
                    userId,
                    userFullName, 
                    "en" 
                    );

                var emailRes = await _emailSender.SendMailAsync(model, token);

                Serilog.Log.Information("Email API Response: {@Response}", emailRes);

                return emailRes.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "OS: Email Sending Failed");
                throw new AppException("Send Email Notification Failed");
            }

        }

    }
}
