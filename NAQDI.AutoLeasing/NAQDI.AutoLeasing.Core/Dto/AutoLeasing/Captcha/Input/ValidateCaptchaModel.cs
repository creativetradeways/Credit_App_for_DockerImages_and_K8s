using Newtonsoft.Json;

namespace NAQDI.AutoLeasing.Core.Dto.PersonalLoan.Captcha.Input
{
    public class ValidateCaptchaModel
    {
        [JsonProperty("token")]
        public string Token { get; set; }
        [JsonProperty("input")]
        public string Input { get; set; }
    }
}
