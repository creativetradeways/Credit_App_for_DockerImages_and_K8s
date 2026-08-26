using Newtonsoft.Json;

namespace CREDIT.Core.Dto.Integraion.SMS
{
    public class StcsmsResponseDto
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
