//using Newtonsoft.Json;

namespace CREDIT.Core.Dto.Integraion.SMS
{
    public class SmsResponseDto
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
