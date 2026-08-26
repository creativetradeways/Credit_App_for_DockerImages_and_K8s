
namespace CREDIT.YarpGateway.Api.Settings
{
	public class RateLimitingSettings
	{
		public RateLimitRule Default { get; set; } = new();
		public RateLimitRule FundingRequest { get; set; } = new();
		public RateLimitRule Calculator { get; set; } = new();
		public RateLimitRule DevExpressReports { get; set; } = new();
		
	}

	public class RateLimitRule
	{
		public int PermitLimit { get; set; }
		public int WindowSeconds { get; set; }
		public int QueueLimit { get; set; }
	}
}
