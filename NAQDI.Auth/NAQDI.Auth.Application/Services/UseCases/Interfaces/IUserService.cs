//using System.Collections.Generic;
//using System.Threading;
//using System.Threading.Tasks;
//using CREDIT.Auth.Core.Dto.Authentication;
//using CREDIT.Auth.Core.Dto.Authentication.Input;
//using CREDIT.Auth.Core.Dto.Authentication.OutPut;
//using CREDIT.Integration.Core.Dto.IDto;
//using CREDIT.Integration.Core.Dto.Integeration.Nafath;
//using CREDIT.Integration.Core.Dto.Nafath.Input;
//using CREDIT.Integration.Core.Entities.Integeration.Nafath;

//namespace CREDIT.Auth.Application.Services.UseCases
//{
//    public interface IUserService
//    {
//        Task<BeginRegisterOutput> BeginRegisteration(BeginRegisterInput input, CancellationToken token);
//        Task<EndRegisterOutput> EndRegisteration(EndRegisterInput model,CancellationToken token);
//        Task<ResetPasswordOutput> ResetPassword(ResetPasswordInput input,CancellationToken token);
//        Task<CompleteResetPasswordOutput> CompleteResetPassword(CompleteResetPasswordInput input,CancellationToken token);

//        Task<ResendOTPOutput> ResendOtp(ResendOtpInPut input,CancellationToken token);
//        Task<VerifyOTPOutput> VerifyOtp(VerifyOtpInPut input,CancellationToken token);

//        Task<SessionDto> GetUserSession(CancellationToken token);
//        Task<ActivateEmailOutput> ActivateEmail(ActivateEmailInput input,CancellationToken token);
//        Task<ResendActivateEmailOutput> ResendActivationEmail(ResendActivateEmailInput input,CancellationToken token);
//        Task<ForgetPasswordOutput> ForgetPassword(ForgetPasswordInput input,CancellationToken token);
//        Task<BaseOutput<bool>> IsExpiredForgetPasswordLink(string key,CancellationToken token);
//        Task<CompleteForgetPasswordOutput> CompleteForgetPassword(CompleteForgetPasswordInput input,CancellationToken token);

//        Task<BeginUpdateUserInfoOutput> BeginUpdateUserInfo(BeginUpdateUserInfoInput input,CancellationToken token);
//        Task<EndUpdateUserInfoOutput> EndUpdateUserInfo(EndUpdateUserInfoInput input,CancellationToken token);
//        Task<DeteleAccountOutput> StartDeleteAccount(DeleteAccountInput input,CancellationToken token);
//        Task<CompleteDeleteAccountOutput> CompleteDeleteAccount(CompleteDeleteAccountInput input,CancellationToken token);
//        Task<GenerateForgetPasswordUserOtpOutPut> GenerateForgetPasswordUserOtp(GenerateForgetPasswordUserOtpInPut input,CancellationToken token);
//        Task<BaseOutput<bool>> CheckUserPassword(string password,CancellationToken token);
//        Task<GetUserInfoOutput> GetUserInfo(CancellationToken token);
//        Task<ActivateEmailOutput> ChangeEmail(ActivateEmailInput input,CancellationToken token);
//        Task<bool> BlockUser(string userid , int productType,CancellationToken token);
//        Task GetPendingStatus(CancellationToken token);
//    }
//}
