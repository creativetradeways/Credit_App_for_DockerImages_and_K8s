using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.InPut;
using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.OutPut;
using CREDIT.Integration.Core.Inegration.Elm;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Core.Entities.Integeration.Elm;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.Global;
using MediatR;
using CREDIT.Integration.Infrastructure.Service;
using Newtonsoft.Json;
using CREDIT.Integration.Core.Entities.Logging;

namespace CREDIT.Integration.Infrastructure.Integration.Elm
{
	public class MobileVerificationWebClient : IMobileVerificationWebClient
	{
		private readonly IMobileVerificationAuthHttp _mobileVerificationAuthHttp;
		private readonly IMobileVerificationHttp _mobileVerificationHttp;
		private readonly AppSettingsConfiguration _settings;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IUtilities _utilities;
		private readonly IMediator _mediator;
		private readonly GlobalInfo _globalInfo;

		public MobileVerificationWebClient(
			IMobileVerificationAuthHttp mobileVerificationAuthHttp,
			IMobileVerificationHttp mobileVerificationHttp,
			AppSettingsConfiguration settings,
			IUnitOfWork unitOfWork,
			IUtilities utilities,
			IMediator mediator,
			GlobalInfo globalInfo)
		{
			_mobileVerificationAuthHttp = mobileVerificationAuthHttp;
			_mobileVerificationHttp = mobileVerificationHttp;
			_settings = settings;
			_unitOfWork = unitOfWork;
			_utilities = utilities;
			_mediator = mediator;
			_globalInfo = globalInfo;
		}

		private async Task<string> GetMobileVerificationToken(CancellationToken token)
		{
			var lastActiveToken = await _unitOfWork.MobileVerificationToken.GetLastActiveToken(token);
			if (lastActiveToken == null || lastActiveToken.ExpiresAt <= DateTime.UtcNow)
			{
				var mobileVerificationToken = await GetTokenFromApi(token);
				return mobileVerificationToken?.access_token ?? string.Empty;
			}
			return lastActiveToken.Token;
		}

		private async Task<MobileVerificationTokenResponseDto> GetTokenFromApi(CancellationToken token)
		{
			var log = new MobileVerificationIntegration
			{
				CreateDate = DateTime.Now,
				Method = "MobileVerificationToken",
				UserAgent = _utilities.GetUserAgent(),
				ServerIP = _utilities.GetServerIP(),
				CreateUser = _globalInfo.UserId,
				UserIP = _utilities.GetUserIP()
			};

			// Create Basic Auth header: Base64 encode "username:password"
			var credentials = $"{_settings.MobileVerificationSettings.ClientId}:{_settings.MobileVerificationSettings.ClientSecret}";
			var credentialsBytes = System.Text.Encoding.UTF8.GetBytes(credentials);
			var base64Credentials = Convert.ToBase64String(credentialsBytes);
			var basicAuthHeader = $"Basic {base64Credentials}";

			// Body only contains grant_type for OAuth 2.0 client credentials flow
			var requestForm = new Dictionary<string, string>
			{
				{ "grant_type", "client_credentials" }
			};

			var response = await _mobileVerificationAuthHttp.GetToken(basicAuthHeader, requestForm, token);
			if (response.IsSuccessStatusCode && response?.Content?.access_token != null)
			{
				var accessToken = new MobileVerificationAccessToken
				{
					CreatedAt = DateTime.UtcNow,
					Token = response.Content.access_token,
					TokenType = response.Content.token_type ?? "Bearer",
					Scope = response.Content.scope ?? string.Empty,
					ExpiresAt = DateTime.UtcNow.AddSeconds(response.Content.expires_in)
				};

				await _unitOfWork.MobileVerificationToken.AddAsync(accessToken, token);
				await _unitOfWork.CompleteAsync(token);

				log.ErrorCode = "success";
				log.Response = JsonConvert.SerializeObject(response.Content);
			}
			else
			{
				log.ErrorCode = "Authentication Mobile Verification Failed";
				log.Response = JsonConvert.SerializeObject(
					response?.Content != null
					? response.Content
					: new { error = "no response" });
			}

			await _mediator.Publish(new IntegrationLogEvent(log), token);

			return response?.Content;
		}

		public async Task<MobileVerificationOutPutDTO> YakeenMobileVerification(MobileVerificationInPutDTO request, CancellationToken token)
		{
			if (_settings.MobileVerificationSettings.EnableIntegration)
			{
				if (request == null || string.IsNullOrEmpty(request.id) || string.IsNullOrEmpty(request.mobile))
				{
					throw new ArgumentException("PersonId and MobileNumber are required.", nameof(request));
				}

			// Step 1: Get Mobile Verification Access Token
			string accessToken = await GetMobileVerificationToken(token);
			if (string.IsNullOrWhiteSpace(accessToken))
			{
				return null;
			}

			// Step 2: Make the API Call with Bearer token and Service-identifier header
			var response = await _mobileVerificationHttp.YakeenMobileVerification(
				request.id,
				request.mobile,
				$"Bearer {accessToken}",
				_settings.MobileVerificationSettings.ServiceIdentifier,
				token);

			if (response.IsSuccessStatusCode)
			{
				var result = response.Content;
				return result;
			}
			else
			{
				return null;
			}
			}
			else
			{
				return new MobileVerificationOutPutDTO { id = request.id, mobile = request.mobile, isOwner = true };
			}
		}
	}
}

