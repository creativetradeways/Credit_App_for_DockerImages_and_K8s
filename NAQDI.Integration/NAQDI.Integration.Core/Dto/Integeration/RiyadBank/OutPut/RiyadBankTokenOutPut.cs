using Newtonsoft.Json;

namespace CREDIT.Integration.Core.Dto.Integeration.RiyadBank.OutPut
{
    public class RiyadBankTokenOutPut
    {
    
            [JsonProperty("access_token")]
            public string AccessToken { get; set; }

            [JsonProperty("expires_in")]
            public int ExpiresIn { get; set; }

            [JsonProperty("token_type")]
            public string TokenType { get; set; }

            [JsonProperty("scope")]
            public string Scope { get; set; }
        
    }
}
