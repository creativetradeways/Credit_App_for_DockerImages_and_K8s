using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Dto.Integeration.Lean.Input;
using CREDIT.Integration.Core.Dto.Integeration.Lean.Output;
using CREDIT.Integration.Core.Entities.Integeration.Lean;
using CREDIT.Integration.Core.Entities.Logging;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.Inegration;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Infrastructure.Service;
using MediatR;
using Newtonsoft.Json;

namespace CREDIT.Integration.Infrastructure.Integration.Lean
{
	public class LeanWebClient : ILeanWebClient
	{
		public readonly IMediator _mediator;
		private readonly IUnitOfWork unitOfWork;
		private readonly IUtilities _utilities;
		private readonly ILeanAuthHttp _leanAuthHttp;
		private readonly ILeanIbanHttp _leanIbanHttp;
		private readonly AppSettingsConfiguration _configuration;

		public LeanWebClient(
			ILeanIbanHttp leanHttp,
			IUnitOfWork unitOfWork,
			IUtilities utilities,
			IMediator mediator,
			ILeanAuthHttp leanAuthHttp,
			AppSettingsConfiguration configuration)
		{
			_leanIbanHttp = leanHttp;
			this.unitOfWork = unitOfWork;
			_utilities = utilities;
			_mediator = mediator;
			_leanAuthHttp = leanAuthHttp;
			_configuration = configuration;
		}
		private async Task<string> GetLeanToken(CancellationToken token)
		{
			var lastActiveToken = await unitOfWork.LeanToken.GetLastActiveToken(token);
			if (lastActiveToken == null || lastActiveToken.ExpiresAt <= DateTime.UtcNow)
			{
				var leanToken = await LeanToken(token);
				return leanToken?.access_token ?? string.Empty;
			}
			return lastActiveToken.Token;
		}
		private async Task<LeanTokenResponseDto> LeanToken(CancellationToken token)
		{
			LeanIntegration log = new LeanIntegration()
			{
				CreateDate = DateTime.Now,
				Method = "LeanToken",
				UserAgent = _utilities.GetUserAgent(),
				ServerIP = _utilities.GetServerIP()
			};

			var requestForm = new Dictionary<string, string>
			{
				{ "client_id", _configuration.LeanSettings.ClientId },
				{ "client_secret", _configuration.LeanSettings.ClientSecret },
				{ "grant_type", "client_credentials" },
				{ "scope", "api" }
			};

			var response = await _leanAuthHttp.LeanToken(requestForm, token);
			if (response.IsSuccessStatusCode && response?.Content?.access_token != null)
			{
				var accessToken = new LeanAccessToken
				{
					CreatedAt = DateTime.UtcNow,
					Token = response.Content.access_token,
					TokenType = response.Content.token_type ?? "Bearer",
					Scope = response.Content.scope ?? "api",
					ExpiresAt = DateTime.UtcNow.AddSeconds(response.Content.expires_in)
				};

				await unitOfWork.LeanToken.AddAsync(accessToken, token);
				await unitOfWork.CompleteAsync(token);

				log.ErrorCode = "success";
				log.Response = JsonConvert.SerializeObject(response.Content);
			}
			else
			{
				log.ErrorCode = "Authentication Lean Failed";
				log.Response = JsonConvert.SerializeObject(
					response?.Content != null
					? response.Content
					: new { error = "no response" });
			}

			await _mediator.Publish(new IntegrationLogEvent(log), token);

			return response?.Content;
		}
		public async Task<LeanIbanVerificationResponse> VerifyIban(LeanIbanVerificationRequest request, CancellationToken token)
		{
			// Step 1: Get Lean Access Token
			string accessToken = await GetLeanToken(token);
			if (string.IsNullOrWhiteSpace(accessToken))
			{
				throw new AppException(Core.Enum.ExceptionEnum.EmptyResponse, "Failed to retrieve Lean authentication token.");
			}

			// Apply test data if needed
			ApplyTestDataIfEnabled(request);

			// Step 2: Make the API Call
			var response = await _leanIbanHttp.VerifyIban(request, "Bearer " + accessToken);

			// Step 3: Handle Success
			if (response.IsSuccessStatusCode)
			{
				var result = response.Content;
				return result == null
					? throw new AppException(Core.Enum.ExceptionEnum.EmptyResponse, "Received empty response from Lean IBAN verification.")
					: result;
			}

			// Step 4: Handle Failure
			var errorMessage = response.Error?.Content ?? "Unknown error";
			throw new AppException(Core.Enum.ExceptionEnum.LeanIbanVerificationFailed, //todo: create message
				$"Lean API returned error: {(int)response.StatusCode} - {errorMessage}");
		}

		private void ApplyTestDataIfEnabled(LeanIbanVerificationRequest request)
		{
			if (!_configuration.LeanSettings.EnableIntegeration)
			{
				request.Iban = _configuration.LeanSettings.TestIban;
				request.Identifications =
		[
			new() {
				Type = "national_id",
				Value = _configuration.LeanSettings.TestNin
			}
		];
			}
		}
	}
}
