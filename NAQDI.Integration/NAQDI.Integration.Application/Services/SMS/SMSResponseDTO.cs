//using Newtonsoft.Json;

namespace CREDIT.Integration.Application.Services.SMS
{
    public class SMSResponseDTO
    {
        /// <summary>
        /// error description
        /// </summary>
        //[JsonProperty("errorDescription")]
        public string ErrorDescription { get; set; }

        /// <summary>
        /// error code
        /// </summary>
        //[JsonProperty("errorCode")]
        public int ErrorCode { get; set; }


    }
}
