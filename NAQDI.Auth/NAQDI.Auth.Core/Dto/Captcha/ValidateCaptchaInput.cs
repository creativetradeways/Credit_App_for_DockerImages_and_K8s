using Newtonsoft.Json;

namespace CREDIT.Auth.Core.Dto.Captcha
{
    public class ValidateCaptchaInput
    {
        [JsonProperty("token")]
        public string Token { get; set; }
        
        [JsonProperty("input")]
        public string Input { get; set; }
    }
}
