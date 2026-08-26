using Newtonsoft.Json;

namespace CREDIT.Integration.Core.Dto.Integeration.Dakhlee.OutPut
{
    /// <summary>
    /// Error response format as per Dakhli Integration Guide v2.0.2
    /// </summary>
    public class DakhleeErrorResponseDTO
    {
        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("requestNumber")]
        public string RequestNumber { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
