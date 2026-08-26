using MediatR;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Core.Dto.SMS;
using System;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Integration.Application.Services.Interfaces;

namespace CREDIT.Auth.Application.Services.UserService.Commands.BlockUser
{


    public class BlockUserCommandHandler : IRequestHandler<BlockUserCommand, bool>
    {
        
        private readonly ApplicationUserManager _userManager;  
        private readonly IAuthEmailNotification _mailSender;  
        private readonly IAuthSmsNotification _smsProvider;   
        private readonly INafathService _service;
        public  BlockUserCommandHandler(ApplicationUserManager userManager           
            , IAuthEmailNotification mailSender
            , IAuthSmsNotification smsProvider,INafathService service)
        {
            this._userManager = userManager;        
            this._mailSender = mailSender;        
            this._smsProvider = smsProvider;          
            _service = service;
        }
       
        
        public async Task<bool> Handle(BlockUserCommand request, CancellationToken token)
        {
            var user = await _userManager.FindByIdAsync(request.userid);
            if (user == null)
                throw new AppException(AuthExceptionEnum.UserNotFound);
            user.IsBlocked = true;
            user.BlockDate = DateTime.Now;
            var updateRes = await _userManager.UpdateAsync(user);
            if (!updateRes.Succeeded)
                throw new AppException(AuthExceptionEnum.RecordUpdateFailed);

            var model = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create(
                Lang: GlobalInfo.lang,
                 UserId: user.Id,
                 QuotationNo: "",
                 CreateionDate: "",
                 Status: "",
                 Type: CREDIT.Core.Enum.ProductTypeEnum.PersonalLoan.ToString(),
                 Provider: "",
                 Method: Integration.Core.Enum.EN_MailMethodsEnum.BlockAccount,
                To: user.Email,
                 ClientId: user.ClientId,
                 ProductTypeId: request.productType,
                 Token: ""//,
              //   Message: ""
                );
            await _mailSender.SendMailAsync(model, token);


            var smsModel = new AuthSMSRequestDTO
            {
                PhoneNumber = user.PhoneNumber,
                ReferenceId = user.ClientId,
                Method = string.Empty,
                Otp = string.Empty,
                Email = user.Email,
                SmsTemplate = "SMSBlockAccount",
                Module = string.Empty,
                ProductType = request.productType
            };
            var smsOutput = await _smsProvider.SendSmsAsync(smsModel, token);
            return smsOutput.IsSuccessStatusCode;
        }
    }
}
