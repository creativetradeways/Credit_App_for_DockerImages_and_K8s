using MediatR;
using CREDIT.Auth.Core.Dto.Captcha;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Infrastructure.Helpers;
using Newtonsoft.Json;
using System;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Core;
using Credit.Shared.Helpers;

namespace CREDIT.Auth.Application.Services.Captcha.Queries.GenerateBase64Captcha
{


    public class ValidateCaptchaQueryHandler : IRequestHandler<ValidateCaptchaQuery, BaseOutput<bool>>
    {
        AuthAppSettingsConfiguration _settings;
        public ValidateCaptchaQueryHandler(AuthAppSettingsConfiguration settings)
        {
            _settings = settings;
        }

        public async Task<BaseOutput<bool>> Handle(ValidateCaptchaQuery request, CancellationToken token)
        {
            var encryptedCaptcha = AESEncryption.Decrypt(request.request.Token, _settings.Settings.SecurityManager);
            BaseOutput<bool> output = new BaseOutput<bool>();
            try
            {
                var captchaToken = JsonConvert.DeserializeObject<CaptchaToken>(encryptedCaptcha);
                if (captchaToken.ExpiryDate.CompareTo(DateTime.Now.AddSeconds(-600)) < 0)
                {
                    output.ErrorCode = BaseOutput<bool>.ErrorCodes.InvalidData;
                    output.ErrorDescription = "Expired Captcha";
                    output.Result = false;
                }

                if (captchaToken.Captcha.Equals(request.request.Input, StringComparison.Ordinal))
                {
                    output.ErrorCode = BaseOutput<bool>.ErrorCodes.Success;
                    output.Result = true;
                }
                if (!captchaToken.Captcha.Equals(request.request.Input, StringComparison.Ordinal))
                {
                    output.ErrorCode = BaseOutput<bool>.ErrorCodes.InvalidData;
                    output.ErrorDescription = "Wrong Captcha";
                    output.Result = false;
                }
            }
            catch (Exception ex)
            {
                output.ErrorCode = BaseOutput<bool>.ErrorCodes.InvalidData;
                output.ErrorDescription = ex.ToString();
                output.Result = false;
                Serilog.Log.Error(ex, ex.ToString());

            }
            return output;
        }
    }
}
