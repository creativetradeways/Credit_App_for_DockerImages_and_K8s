using Newtonsoft.Json;

namespace CREDIT.Integration.Application.Services.SMS
{
    public class STCSMSResponseDto
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
