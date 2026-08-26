namespace CREDIT.Integration.Core.Dto.Integeration.Dakhlee.OutPut
{
    public class DakhleeTokenResponseDTO
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public int expires_in { get; set; }
        public string scope { get; set; }
    }
}
