using CREDIT.YarpGateway.Api.Settings;

namespace CREDIT.YarpGateway.Api.RateLimiter
{
	public interface IRateLimitingRuleProvider
	{
		RateLimitRule GetRule(HttpContext context);
		string GetPartitionKey(HttpContext context);
	}
}
