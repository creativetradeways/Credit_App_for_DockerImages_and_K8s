using MediatR;
using Microsoft.AspNetCore.Identity;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Helpers;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Enum;
using CREDIT.Integration.Core.Enum;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Application.Services.Register.Commands.EndRegisteration;
using CREDIT.Integration.Core.Dto.Integeration.Nafath;
using Nest;
using CREDIT.Auth.Application.Services.Register.Queries.VerifyRegisteration;
using CREDIT.Integration.Application.Services.Nafath.Queries.SendRequest;

namespace CREDIT.Auth.Application.Services.Register.Commands.VerifyRegisteration
{


    public class VerifyRegisterationCommandHandler : IRequestHandler<VerifyRegisterationCommand, VerifyRegisterOutput>
    { 
         
        private readonly ApplicationUserManager _userManager;
        private readonly IUnitOfWork _unitOfWork; 
        private readonly IAuthEmailNotification _mailSender; 
        private readonly IAuthSmsNotification _smsProvider; 
        private readonly IAuthOtpService _otpService;
        private readonly IUserPasswordService _userPasswordService;
        private readonly IMediator _mediator;
        private readonly GlobalInfo _globalInfo;

        public VerifyRegisterationCommandHandler(
              ApplicationUserManager userManager
            , IUnitOfWork unitOfWork
            , IUserOTPRepository otpRepository
            , IAuthEmailNotification mailSender
            , IAuthSmsNotification smsProvider
            , IAuthOtpService oTpService
            , IUserPasswordService userPasswordService
            , IMediator mediator
            , GlobalInfo globalInfo)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _mailSender = mailSender;
            _smsProvider = smsProvider;
            _otpService = oTpService;
            _userPasswordService = userPasswordService;
            _mediator = mediator;
            _globalInfo = globalInfo;
        }
        public async Task<VerifyRegisterOutput> Handle(VerifyRegisterationCommand request, CancellationToken token)
        {
            if (!request.request.Disclaimer)
                throw new AppException(AuthExceptionEnum.DisclaimerError);

            var userOtp = await _otpService.VerifyCreditUserOtpOnVerifyRegistration(SMSMethodEnum.RegisterOTP, request.request.PhoneNumber, request.request.Otp, request.request.ClientId, token);
            var nafathOutput = await _mediator.Send(new SendNafathRequestQuery(new SendNafathRequestModel { nationalId = userOtp.ClientId, service = "OpenAccount" }), token);
                    
            if(nafathOutput.ErrorCode == Integration.Core.Dto.IDto.BaseOutput<SendNafathResponseModel>.ErrorCodes.Success)
                return new VerifyRegisterOutput { Success = true, NafathCode = nafathOutput.Result.Random, TransId = nafathOutput.Result.TransId };
            else
                return new VerifyRegisterOutput { Success = false, NafathCode = nafathOutput.Result.Random, TransId = nafathOutput.Result.TransId };
        }
    }
}
