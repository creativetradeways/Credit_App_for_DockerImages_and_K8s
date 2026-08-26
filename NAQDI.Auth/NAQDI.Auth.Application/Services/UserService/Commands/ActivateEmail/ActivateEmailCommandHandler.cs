using MediatR;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Dto.Integeration.Email;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Infrastructure.Helpers;
using CREDIT.Auth.Infrastructure.Identity; 
using Newtonsoft.Json;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using CREDIT.Auth.Core.Dto.Email;
using Credit.Shared.Helpers;
using Credit.Shared.Models;

namespace CREDIT.Auth.Application.Services.UserService.Commands.ActivateEmail
{


    public class ActivateEmailCommandHandler : IRequestHandler<ActivateEmailCommand, ActivateEmailOutput>
    {        
      
        private readonly ApplicationUserManager _userManager;      
        private readonly GlobalInfo _globalInfo; 
        private readonly AuthAppSettingsConfiguration _settings;
        private readonly IMediator _mediator;        
        public ActivateEmailCommandHandler(ApplicationUserManager userManager           
            , GlobalInfo globalInfo
            , AuthAppSettingsConfiguration settings
            , IMediator mediator)
        {
            this._userManager = userManager;  
            this._globalInfo = globalInfo; 
            this._settings = settings;
            _mediator = mediator;        
          
        }
        public async Task<ActivateEmailOutput> Handle(ActivateEmailCommand request, CancellationToken token)
        {
            var result = new ActivateEmailOutput();

            string decodedKey = HttpUtility.UrlDecode(request.request.Key);
            if (decodedKey.Length % 4 != 0)
            {
                decodedKey = decodedKey.PadRight(decodedKey.Length + (4 - decodedKey.Length % 4), '=');
            }

            var decrypted = AESEncryption.Decrypt(decodedKey, _settings.Settings.SecurityManager);
            var decryptedKey = JsonConvert.DeserializeObject<KeyModel>(decrypted);

            if (decryptedKey.CreatedDate.AddHours(_settings.Settings.ActivateEmailExpiry) < DateTime.Now)
                throw new AppException(AuthExceptionEnum.EmailExpired);

            if (decryptedKey.ClientId == null)
                throw new AppException(AuthExceptionEnum.UserNotFound);

            var user = await _userManager.GetUserByNin(decryptedKey.ClientId);
            if (user == null)
                throw new AppException(AuthExceptionEnum.UserNotFound);

            //if(user.UserTypeId == (int)UserTypeEnum.CreditUser &&
            //    user.ClientId != decryptedKey.Nin && 
            //    user.Email != decryptedKey.UserEmail)
            //    throw new AppException(AuthExceptionEnum.InvalidActivationKey);

            if (user.UserTypeId == (int)UserTypeEnum.CreditUser && user.ClientId != decryptedKey.ClientId)
                throw new AppException(AuthExceptionEnum.InvalidActivationKey);

            //if (user.UserTypeId == (int)UserTypeEnum.CreditAdminUser &&
            //    user.PhoneNumber != decryptedKey.Phone &&
            //    user.Email != decryptedKey.UserEmail)
            //    throw new AppException(ExceptionEnum.InvalidActivationKey);


            user.EmailConfirmed = true;
            //user.PhoneNumberConfirmed = true;
            user.LastSuccessLogin = DateTime.Now;
            var res = await _userManager.UpdateAsync(user);
            if (!res.Succeeded)
                throw new AppException(AuthExceptionEnum.RecordUpdateFailed);

            var messageNotification_en = $"Dear {user.Email} Welcome to CREDIT portal, your account was created successfully in CREDIT platform on {DateTime.Today.DayOfWeek} {DateTime.Now.Date}";
            var messageNotification_ar = $"عزيزي {user.Email}" + $" مرحبا بك في منصة كردت، تم إنشاء حسابك بنجاح في منصة كردت في {DateTime.Today.DayOfWeek} {DateTime.Now.Date}";

            await _mediator.Send(new SentToUserQuery(messageNotification_ar, messageNotification_en, user.Id,
                Notification_Type.AccountCreation.GetHashCode(),"" ,""), token);
            result.Success = true;
            return result;
        }
    }
}
