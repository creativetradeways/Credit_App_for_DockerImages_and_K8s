using MediatR;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity; 
using System;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Helpers;

namespace CREDIT.Auth.Application.Services.UserService.Commands.CompleteDeleteAccount
{


    public class CompleteDeleteAccountCommandHandler : IRequestHandler<CompleteDeleteAccountCommand, CompleteDeleteAccountOutput>
    {      
        private readonly ApplicationUserManager _userManager;
        private readonly IUnitOfWork _unitOfWork;  
        private readonly IAuthOtpService _oTpService;
        private readonly GlobalInfo _globalInfo;
        private readonly IMediator _mediator;
        public CompleteDeleteAccountCommandHandler(ApplicationUserManager userManager 
            , IUnitOfWork unitOfWork
			, GlobalInfo globalInfo
			, IAuthOtpService oTpService
            , IMediator mediator
         )
        {
            this._userManager = userManager;
			_globalInfo = globalInfo;
			this._unitOfWork = unitOfWork;            
            this._oTpService = oTpService;
            _mediator = mediator;
        }
        public async Task<CompleteDeleteAccountOutput> Handle(CompleteDeleteAccountCommand request, CancellationToken token)
        {
            var output = new CompleteDeleteAccountOutput();
            var userInAuth = await _userManager.FindByIdAsync(_globalInfo.UserId);

            if (request.request?.OTP is null)
                throw new AppException(AuthExceptionEnum.OtpNotFound);

            await _oTpService.VerifyCreditUserOtp(request.request.SmsMethod.Value, userInAuth.PhoneNumber, request.request.OTP, userInAuth.ClientId, token);

            userInAuth.IsDeleted = true;
            userInAuth.DeleteDate = DateTime.Now;
            await _unitOfWork.CompleteAsync(token);

            var messageNotification_ar = $"Dear {userInAuth.Email} you received email Deleteing your account";
            var messageNotification_en = $"Dear {userInAuth.Email} you received email Deleteing your account";

            await _mediator.Send(new SentToUserQuery(messageNotification_ar, messageNotification_en, userInAuth.Id, Notification_Type.DeleteAccount.GetHashCode(), "",""), token);

            output.Status = true;
            return output;
        }
    }
}
