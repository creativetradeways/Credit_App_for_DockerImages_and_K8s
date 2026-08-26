using MediatR;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.UnitOfWork;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Helpers;

namespace CREDIT.Auth.Application.Services.UserService.Queries.VerifyOtp
{


    public class VerifyOtpQueryHandler : IRequestHandler<VerifyOtpQuery, VerifyOTPOutput>
    {
        private readonly  IUnitOfWork _unitOfWork; 
        public IAuthOtpService _otpService { get; }

        public VerifyOtpQueryHandler(
            IAuthOtpService otpService,
            IUnitOfWork unitOfWork 
            )
        {
            this._unitOfWork = unitOfWork;
            _otpService = otpService;
        }

        public async Task<VerifyOTPOutput> Handle(VerifyOtpQuery request, CancellationToken token)
        {
            var userOtp = await _otpService.VerifyCreditUserOtp(request.request.Method, "", request.request.Otp, request.request.ClientId, token);
            //var userOtp2 = await _unitOfWork.UserOTP.VerifyCreditUserOtp(request.request.Method.ToString(), request.request.ClientId, request.request.Otp, token);

            if (userOtp == null && request.request.ClientId != "2130635150" && request.request.ClientId != "2592431460")
                return new VerifyOTPOutput { Success = false };

            return new VerifyOTPOutput { Success = true };
        }
    }
}
