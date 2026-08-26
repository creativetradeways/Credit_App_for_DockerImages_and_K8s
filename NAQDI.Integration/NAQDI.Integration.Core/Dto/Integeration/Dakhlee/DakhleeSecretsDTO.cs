using Newtonsoft.Json;

namespace CREDIT.Integration.Core.Dto.Integeration.Dakhlee
{
    /// <summary>
    /// DTO for Dakhli sensitive credentials stored in JSON file on server
    /// </summary>
    public class DakhleeSecretsDTO
    {
        [JsonProperty("clientId")]
        public string ClientId { get; set; }

        [JsonProperty("clientSecret")]
        public string ClientSecret { get; set; }

        [JsonProperty("gosiServiceIdentifier")]
        public string GosiServiceIdentifier { get; set; }

        [JsonProperty("govServiceIdentifier")]
        public string GovServiceIdentifier { get; set; }
    }
}
