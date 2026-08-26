using CREDIT.YarpGateway.Api.Settings;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;

namespace CREDIT.YarpGateway.Api.RateLimiter
{
	public class RateLimitingRuleProvider : IRateLimitingRuleProvider
	{
		private readonly RateLimitingSettings _settings;
		public RateLimitingRuleProvider(IOptions<RateLimitingSettings> settings)
		{
			_settings = settings.Value;
		}
		public RateLimitRule GetRule(HttpContext context)
		{
			var path = context.Request.Path.Value ?? "";

			if (path.Contains("FundingRequest", StringComparison.OrdinalIgnoreCase))
				return _settings.FundingRequest;

			if (path.Contains("Calculate", StringComparison.OrdinalIgnoreCase))
				return _settings.Calculator;

			if (path.Contains("/DXXRDV", StringComparison.OrdinalIgnoreCase))
			{
				// 300 requests per 2 minutes PER USER (mobile number or IP)
				return _settings.DevExpressReports;
			}

			return _settings.Default;
		}

		public string GetPartitionKey(HttpContext context)
		{
			var path = context.Request.Path.Value ?? "";

			// For calculator use IP-based partition
			if (path.Contains("Calculate", StringComparison.OrdinalIgnoreCase))
				return $"ip-{context.Connection.RemoteIpAddress?.ToString() ?? "unknown"}";

			var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Replace("Bearer ", "");
			if (!string.IsNullOrEmpty(token))
			{
				var mobileNo = ExtractMobileNumberFromToken(token);
				if (!string.IsNullOrEmpty(mobileNo))
				{
					return $"mobileNumber-{mobileNo}";
				}

				var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
				logger.LogWarning("Invalid or missing MobileNumber in JWT token for rate limiter.");
			}
			return $"ip-{context.Connection.RemoteIpAddress?.ToString() ?? "unknown"}";
		}

		private string? ExtractMobileNumberFromToken(string token)
		{
			try
			{
				var handler = new JwtSecurityTokenHandler();
				var jwtToken = handler.ReadJwtToken(token);
				return jwtToken.Claims.FirstOrDefault(c => c.Type == "MobileNumber")?.Value;
			}
			catch (Exception ex)
			{
				return null;
			}
		}
	}
}
