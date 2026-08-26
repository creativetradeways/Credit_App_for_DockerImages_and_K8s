using Newtonsoft.Json;

namespace CREDIT.Integration.Application.Services.SMS
{
	public class MsegatSmsRequestDto
	{
		[JsonProperty("userName")]
		public string UserName { get; set; }

		[JsonProperty("numbers")]
		public string Numbers { get; set; }

		[JsonProperty("userSender")]
		public string UserSender { get; set; }

		[JsonProperty("apiKey")]
		public string ApiKey { get; set; }

		[JsonProperty("msg")]
		public string Msg { get; set; }
	}
}

