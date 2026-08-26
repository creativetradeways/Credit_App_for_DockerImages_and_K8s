using Newtonsoft.Json;
using CREDIT.Integration.Core.Entities.Integeration.Notification;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Resources;
using CREDIT.Integration.Core.Global;
using MediatR;
using CREDIT.Integration.Infrastructure.Service;
using Microsoft.AspNetCore.Builder;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Entities.Logging;

namespace CREDIT.Integration.Application.Services.SMS
{
    
    public class SMSProvider : ISMSProvider
    {
        //private readonly IHttpClient _httpClient;
        private readonly ISmsHttp _smsHttp;
        private readonly IUtilities _utilities;
        public readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppSettingsConfiguration _setting;
        private readonly IMailSender _mailSender;
        
        private static System.Timers.Timer _timer;
        private static bool _isRunning = false;
        IApplicationBuilder _app;

        public SMSProvider(
            //IHttpClient httpClient,
            IUtilities utilities,
            IUnitOfWork unitOfWork,
             IMediator mediator,
            AppSettingsConfiguration setting,
            IMailSender mailSender,
            GlobalInfo globalInfo,
            ISmsHttp smsHttp)
        {
            //_httpClient = httpClient;
            _utilities = utilities;
            _unitOfWork = unitOfWork;
            _mediator = mediator;
            _setting = setting;
            _mailSender = mailSender;
            _smsHttp = smsHttp;
        }

		public async Task<SMSResponseDTO> SendSms(SMSRequestDTO model, CancellationToken token)
		{
			string messageBody = CreateMessage(model, out SMSResponseDTO output);
			bool isSent = false;			

			if (_setting.SmsRepositoryConstants.TestMode)
			{
				// TestMode = true: Send email instead of SMS (for testing)
				isSent = await _mailSender.SendMailAsync(model.Email, messageBody, "SMS - Email", CancellationToken.None);
				output.ErrorCode = isSent ? 0 : 1;
				output.ErrorDescription = isSent ? "Email sent successfully (Test Mode)" : "Failed to send email (Test Mode)";
			}
            else
            {
                // TestMode = false: Send SMS via Msegat (production)
                model.MessageBody = messageBody;
                var response = await SendSmsBySTC(model, token);//todo: uncomment these lines on production
                isSent = response?.ErrorCode == 0;
                output = response ?? output;
            }

            await SaveToDB(model, messageBody, isSent, token);
			return output;
		}

		private static string CreateMessage(SMSRequestDTO model, out SMSResponseDTO output)
        {
            output = new SMSResponseDTO();
            string messageBody = ResourcesHepler.GetMessage(model.SmsTemplate);
            if (model.ProductType > 0)
            {
                string productType = string.Empty;
                if (model.ProductType == 1)
                    productType = "PersonalLoan";
                else if (model.ProductType == 2)
                    productType = "PropertyLoan";
                else if (model.ProductType == 3)
                    productType = "AutoLeasing";
                else if (model.ProductType == 4)
                    productType = "CreditCard";

                messageBody = messageBody.Replace("#TYPE#", ResourcesHepler.GetMessage(productType));
            }
            messageBody = messageBody.Replace("#DEVICE#", model.DeviceName);
            messageBody = messageBody.Replace("#DAY#", GlobalInfo.lang.ToLower() == "en" ? DateTime.Now.DayOfWeek.ToString() :
                 DateTime.Now.ToString("dddd", new System.Globalization.CultureInfo("ar-AE")));
            messageBody = messageBody.Replace("#QUOTATIONNO#", model.QuotationNo);
            messageBody = messageBody.Replace("#DATE#", DateTime.Now.ToString("dd'-'MM'-'yyyy", new System.Globalization.CultureInfo("en")));
            messageBody = messageBody.Replace("#URL#", model.SystemUrl);
            messageBody = messageBody.Replace("#STATUS#", model.Status);
            messageBody = messageBody.Replace("#BANK#", model.BankName);
            messageBody = messageBody.Replace("#OTP#", model.Otp);
            messageBody = messageBody.Replace("#LOC#", model.Location);
            messageBody = messageBody.Replace("#NAME#", model.Email);
            messageBody = messageBody.Replace("#PROVIDER#", model.Provider);

            return messageBody;
        }

        private async Task SaveToDB(SMSRequestDTO model, string messageBody, bool isSent, CancellationToken token)
        {
            var sms = new SmsNotification
            {
				PhoneNumber = model.PhoneNumber ?? model.Email, // Use phone number, fallback to email
				MessageBody = messageBody,
                CreateDate = DateTime.Now,
                UserId = model.UserId,
                ClientId = model.ClientId,
                IsSent = isSent,
                ProductTypeId = model.ProductType
            };

            if(isSent)
                sms.SentDate = DateTime.Now;

            await _unitOfWork.SmsNotification.AddAsync(sms, token);
            await _unitOfWork.CompleteAsync(token);
        }

        async Task<SMSResponseDTO> SendSmsBySTC(SMSRequestDTO model, CancellationToken token)
        {
            SMSIntegeration log = new SMSIntegeration();
            SMSResponseDTO output = new SMSResponseDTO();
            log.UserIP = _utilities.GetUserIP();
            log.ServerIP = _utilities.GetServerIP();
            log.UserAgent = _utilities.GetUserAgent();
            log.SMSProvider = "STC";
            log.ServiceURL = _setting.SmsRepositoryConstants.StcSmsServiceUrl;
            log.Method = model.Method;
            log.Module = model.Module;
            log.Channel = model.Channel;
            try
            {
                if (!string.IsNullOrEmpty(model.LinkToBeShortened))
                {
                    model.MessageBody += model.LinkToBeShortened;
                }
				log.MobileNumber = model.PhoneNumber;
				log.SMSMessage = model.MessageBody;

				// Map from internal SMSRequestDTO to Msegat API format
				var msegatRequest = new MsegatSmsRequestDto
				{
					UserName = _setting.SmsRepositoryConstants.StcSmsAccountUsername,
					Numbers = model.PhoneNumber,  // From your SMSRequestDTO
					UserSender = _setting.SmsRepositoryConstants.StcSmsAccountSender,
					ApiKey = _setting.SmsRepositoryConstants.StcSmsApiKey,
					Msg = model.MessageBody  // From your SMSRequestDTO
				};

				string requestJson = JsonConvert.SerializeObject(msegatRequest);
				log.Request = requestJson;
				System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
				DateTime dtBeforeCalling = DateTime.Now;

				var response = await _smsHttp.Send(msegatRequest, token);
				log.ServiceResponseTimeInSeconds = DateTime.Now.Subtract(dtBeforeCalling).TotalSeconds.ToString();

				if (response == null || response.Content == null)
                {
                    log.ErrorCode = 13.ToString();
                    log.ErrorDescription = "response from STCSmsProvider is null";
                }
                else
                {
					// Refit already deserialized the response, so response.Content is the DTO object
					STCSMSResponseDto stcResponse = response.Content;
					if (stcResponse == null || string.IsNullOrEmpty(stcResponse.Code))
					{
						log.ErrorCode = ESTCSmsResponse.GenericError.ToString();
						log.ErrorDescription = "Invalid response from Msegat API";
						output.ErrorDescription = log.ErrorDescription;
						return output;
					}
					string responseString = JsonConvert.SerializeObject(stcResponse);
					log.Response = responseString;
                    switch (stcResponse.Code)
                    {
                        case "1":
                        case "M0000": //Success
                            {
                                log.ErrorCode = ESTCSmsResponse.Success.ToString();
                                break;
                            }
                        case "M0001":
                            {
                                log.ErrorCode = ESTCSmsResponse.VariablesMissing.ToString();
                                break;
                            }
                        case "1010"://Variables missing
                            {
                                log.ErrorCode = ESTCSmsResponse.VariablesMissing.ToString();
                                break;
                            }
                        case "M0002":
                        case "1020"://Invalid login info
                            {
                                log.ErrorCode = ESTCSmsResponse.InvalidLoginInfo.ToString();
                                break;
                            }
                        case "M0022": //Exceed number of senders allowed
                            {
                                log.ErrorCode = ESTCSmsResponse.ExceedNumberOfSendersAllowed.ToString();
                                break;
                            }
                        case "M0023": //Exceed number of senders allowed
                            {
                                log.ErrorCode = ESTCSmsResponse.SenderNameIsActiveOrUnderActivationOrRefused.ToString();
                                break;
                            }
                        case "M0024": //Sender Name should be in English or number
                            {
                                log.ErrorCode = ESTCSmsResponse.SenderNameShouldBeInEnglishOrNumber.ToString();
                                break;
                            }
                        case "M0025": //Invalid Sender Name Length
                            {
                                log.ErrorCode = ESTCSmsResponse.InvalidSenderNameLength.ToString();
                                break;
                            }
                        case "M0026": //Sender Name is already activated or not found
                            {
                                log.ErrorCode = ESTCSmsResponse.SenderNameIsAlreadyActivatedOrNotFound.ToString();
                                break;
                            }
                        case "M0027": //Activation Code is not Correct
                            {
                                log.ErrorCode = ESTCSmsResponse.ActivationCodeIsNotCorrect.ToString();
                                break;
                            }
                        case "M0028": //You reach maximum number of attempts. Sender name is locked
                            {
                                log.ErrorCode = ESTCSmsResponse.YouReachMaximumNumberOfAttemptsSenderNameIsLocked.ToString();
                                break;
                            }
                        case "M0050": //MSG body is empty
                            {
                                log.ErrorCode = ESTCSmsResponse.MsgBodyIsEmpty.ToString();
                                break;
                            }
                        case "M0060": //Balance is not enough
                            {
                                log.ErrorCode = ESTCSmsResponse.BalanceIsNotEnough.ToString();
                                break;
                            }
                        case "M0061": //MSG duplicated
                            {
                                log.ErrorCode = ESTCSmsResponse.MsgDuplicated.ToString();
                                break;
                            }
                        case "1110": //Sender name is missing or incorrect
                            {
                                log.ErrorCode = ESTCSmsResponse.SenderNameIsMissingOrIncorrect.ToString();
                                break;
                            }
                        case "1120": //Mobile numbers is not correct
                            {
                                log.ErrorCode = ESTCSmsResponse.MobileNumbersIsNotCorrect.ToString();
                                break;
                            }
                        case "1140": //MSG length is too long
                            {
                                log.ErrorCode = ESTCSmsResponse.MsgLengthIsTooLong.ToString();
                                break;
                            }
                        case "M0029": //Invalid Sender Name
                            {
                                log.ErrorCode = ESTCSmsResponse.InvalidSenderName.ToString();
                                break;
                            }
                        case "M0030": //Sender Name should ended with AD
                            {
                                log.ErrorCode = ESTCSmsResponse.SenderNameShouldEndedWithAD.ToString();
                                break;
                            }
                        case "M0031": //Maximum allowed size of uploaded file is 5 MB
                            {
                                log.ErrorCode = ESTCSmsResponse.MaximumAllowedSizeOfUploadedFileIs5MB.ToString();
                                break;
                            }
                        case "M0032": //Only pdf,png,jpg and jpeg files are allowed!
                            {
                                log.ErrorCode = ESTCSmsResponse.FileExtensionNotAllowed.ToString();
                                break;
                            }
                        case "M0033": //Sender Type should be normal or whitelist only
                            {
                                log.ErrorCode = ESTCSmsResponse.SenderTypeShouldBeNormalOrWhitelistOnly.ToString();
                                break;
                            }
                        case "M0034": //Please Use POST Method
                            {
                                log.ErrorCode = ESTCSmsResponse.PleaseUsePOSTMethod.ToString();
                                break;
                            }
                        default:
                            {
                                log.ErrorCode = ESTCSmsResponse.GenericError.ToString();
                                break;
                            }
                    }
                    log.ErrorDescription = stcResponse.Message;
                }
                //output.ErrorCode = log.ErrorCode;
                output.ErrorDescription = log.ErrorDescription;
                var logEvent = new IntegrationLogEvent
                {
                    Log = log
                };
                await _mediator.Publish(logEvent, token);
                return output;
            }
            catch (Exception exp)
            {
                output.ErrorCode = 12;
                output.ErrorDescription = log.ErrorDescription;
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = exp.ToString();
                var logEvent = new IntegrationLogEvent
                {
                    Log = log
                };
                await _mediator.Publish(logEvent, token);
                return output;
            }
        }

    }

}
