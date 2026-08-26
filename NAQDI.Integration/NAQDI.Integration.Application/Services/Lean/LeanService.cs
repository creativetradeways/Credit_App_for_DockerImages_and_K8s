using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Lean.Input;
using CREDIT.Integration.Core.Dto.Integeration.Lean.Output;
using CREDIT.Integration.Core.Entities.Integeration.Lean;
using CREDIT.Integration.Core.Entities.Logging;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.Inegration;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Infrastructure.Helpers;
using CREDIT.Integration.Infrastructure.Service;
using MediatR;
using Newtonsoft.Json;

namespace CREDIT.Integration.Application.Services.Lean
{
	public class LeanService : ILeanService
	{
		private readonly ILeanWebClient _leanClient;
		private readonly IUnitOfWork _unitOfWork;
		public readonly  IMediator _mediator;
		private readonly IUtilities _utilities;
		private readonly GlobalInfo _globalInfo;
		private readonly AppSettingsConfiguration _settings;

        public LeanService(
			ILeanWebClient leanClient,
			IUnitOfWork unitOfWork,
			IMediator mediator,
			IUtilities utilities,
			GlobalInfo globalInfo,
            AppSettingsConfiguration settings)
		{
			_leanClient = leanClient;
			_unitOfWork = unitOfWork;
			_mediator = mediator;
			_utilities = utilities;
			_globalInfo = globalInfo;
			_settings = settings;

        }
		public async Task<BaseOutput<LeanIbanVerificationResponse>> VerifyIbanAsync(LeanIbanVerificationRequest request, CancellationToken token)
		{
			var output = new BaseOutput<LeanIbanVerificationResponse>();
			var nationalId = request.Identifications?.FirstOrDefault()?.Value;

			// Step 1: Check existing IBAN record in DB
			var existingIban = await _unitOfWork.LeanIbanVerification
				.GetByIbanAndNationalIdAsync(request.Iban, nationalId, token);

			if (existingIban != null)
			{
				// If already verified, return success
				if (existingIban.IbanOwnershipVerified)
				{
					output.Result = Mapper.MapperObject.Mapper.Map<LeanIbanVerificationResponse>(existingIban);
					output.ErrorCode = BaseOutput<LeanIbanVerificationResponse>.ErrorCodes.Success;
					return output;
				}

				// If ownership is false, return failed without calling Lean again
				output.Result = Mapper.MapperObject.Mapper.Map<LeanIbanVerificationResponse>(existingIban);
				output.ErrorCode = BaseOutput<LeanIbanVerificationResponse>.ErrorCodes.Failed;
				output.ErrorDescription = "IBAN ownership previously failed.";
				return output;
			}

			// Step 2: Create log for Lean verification
			var log = CreateLeanLog(request.Iban, nationalId, "VerifyIban");
			log.Request = JsonConvert.SerializeObject(request);

			try
			{
				// Step 3: Call Lean API
				var response = await _leanClient.VerifyIban(request, token);
				log.Response = JsonConvert.SerializeObject(response);

				if (response?.Verifications != null)
				{
					// Step 3a: Ownership verification failed
					if (!response.Verifications.IbanOwnershipVerified)
					{
						output.ErrorCode = BaseOutput<LeanIbanVerificationResponse>.ErrorCodes.Failed;
						output.ErrorDescription = "IBAN ownership could not be verified by Lean.";
						log.ErrorCode = "Failed";
						log.ErrorDescription = output.ErrorDescription;

						// Save failed verification to DB
						var failedIban = Mapper.MapperObject.Mapper.Map<LeanIbanVerification>(response);
						failedIban.IdentificationNumber = nationalId;
						failedIban.Iban = AESEncryption.Encrypt(request.Iban,_settings.Settings.SecurityManager);
                        failedIban.AccountHolderName = AESEncryption.Encrypt(failedIban.AccountHolderName, _settings.Settings.SecurityManager);
                        failedIban.SwiftCode = AESEncryption.Encrypt(failedIban.SwiftCode, _settings.Settings.SecurityManager);
                        failedIban.BankNameEn = AESEncryption.Encrypt(failedIban.BankNameEn, _settings.Settings.SecurityManager);
                        failedIban.BankNameAr = AESEncryption.Encrypt(failedIban.BankNameAr, _settings.Settings.SecurityManager);
                        failedIban.IbanOwnershipVerified = false;

						await _unitOfWork.LeanIbanVerification.AddAsync(failedIban, token);
						await _unitOfWork.CompleteAsync(token);

						return output;
					}

					// Step 3b: Ownership verified
					var newIban = Mapper.MapperObject.Mapper.Map<LeanIbanVerification>(response);
					newIban.IdentificationNumber = nationalId;
					newIban.Iban = AESEncryption.Encrypt(request.Iban, _settings.Settings.SecurityManager);
                    newIban.AccountHolderName = AESEncryption.Encrypt(newIban.AccountHolderName, _settings.Settings.SecurityManager);
                    newIban.SwiftCode  = AESEncryption.Encrypt(newIban.SwiftCode, _settings.Settings.SecurityManager);
					newIban.BankNameEn = AESEncryption.Encrypt(newIban.BankNameEn, _settings.Settings.SecurityManager);
					newIban.BankNameAr = AESEncryption.Encrypt(newIban.BankNameAr, _settings.Settings.SecurityManager);

                    newIban.IbanOwnershipVerified = true;

					await _unitOfWork.LeanIbanVerification.AddAsync(newIban, token);
					await _unitOfWork.CompleteAsync(token);

					output.Result = Mapper.MapperObject.Mapper.Map<LeanIbanVerificationResponse>(newIban);
					output.ErrorCode = BaseOutput<LeanIbanVerificationResponse>.ErrorCodes.Success;
					log.ErrorCode = "Success";
				}
				else
				{
					output.ErrorCode = BaseOutput<LeanIbanVerificationResponse>.ErrorCodes.Failed;
					output.ErrorDescription = "IBAN verification failed or returned no data.";
					log.ErrorCode = "Failed";
					log.ErrorDescription = output.ErrorDescription;
				}
			}
			catch (Exception ex)
			{
				log.ErrorCode = "Exception";
				log.ErrorDescription = ex.Message;
				output.ErrorCode = BaseOutput<LeanIbanVerificationResponse>.ErrorCodes.Failed;
				output.ErrorDescription = "Lean API exception: " + ex.Message;
			}

			// Step 4: Publish log
			var logEvent = new IntegrationLogEvent { Log = log };
			await _mediator.Publish(logEvent, token);

			return output;
		}
		private LeanIntegration CreateLeanLog(string iban, string nationalId, string methodName)
		{

			return new LeanIntegration
			{
				ServerIP = _utilities.GetServerIP(),
				ClientId = nationalId,
				CreateDate = DateTime.UtcNow,
				Method = methodName,
				UserAgent = _utilities.GetUserAgent(),
				CreateUser = _globalInfo.UserId,
				UserIP = _utilities.GetUserIP(),
				Iban = iban
			};
		}
	}
}
