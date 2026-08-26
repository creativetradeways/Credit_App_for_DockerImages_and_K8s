
using Credit.Shared.Helpers;
using Credit.Shared.Models;
using CREDIT.Core.Dto.Integraion.Email;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Enum;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.Resources;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace CREDIT.Integration.Application.Services.Email
{

    // I Need to replace back in this document
    // "EN_MailMethodsEnum" with "EN_EN_MailMethodsEnum" to avoid projects dependency
    public class MailCreator : IMailCreator
    {
        private readonly AppSettingsConfiguration _appSettings;
        private readonly IUtilities _utilities;
        private readonly IYakeenService _YakeenService;

        public MailCreator(
            AppSettingsConfiguration mailSetting,
            IUtilities utilities,
            IYakeenService YakeenService
            )
        {
            _appSettings = mailSetting;
            _utilities = utilities;
            _YakeenService = YakeenService;
        }
        public async Task<string> CreateMailBody(CancellationToken t, string lang, string userId, string clientId, string UserName, EN_MailMethodsEnum method, int productType, string key = "")
        {

            var yakeenClient = await _YakeenService.GetYakeenClient(clientId, t);
            var clientName = "";
            if (yakeenClient != null)
            {
                clientName = yakeenClient?.FirstNameAr + " " + yakeenClient?.MiddelNameAr + " " + yakeenClient?.LastNameAr;
            }
            try
            {
                var url = GetEmailButtonUrl(t, userId, clientId, UserName, method, productType, key);
                string emailBody = GetEmailBody(t, method);
                emailBody = emailBody.Replace("#NAME#", !string.IsNullOrEmpty(clientName) ? clientName : UserName);
                emailBody = emailBody.Replace("#URL#", url);
                emailBody = emailBody.Replace("#DAY#", lang.ToLower() == "en" ? DateTime.Now.DayOfWeek.ToString() :
                 DateTime.Now.ToString("dddd", new System.Globalization.CultureInfo("ar-AE")));
                emailBody = emailBody.Replace("#DATE#", DateTime.Now.ToString("dd'-'MM'-'yyyy", new System.Globalization.CultureInfo("en")));
                emailBody = emailBody.Replace("#IMGURL#", _appSettings.IdentityUrl.ImagesUrl);
                emailBody = emailBody.Replace("#DEVICE#", _utilities._deviceName);
                emailBody = emailBody.Replace("#Location#", key);

                emailBody = emailBody.Replace("#MSG#", key);
                return emailBody;
            }
            catch
            {
                return "";
            }
        }
        public async Task<string> CreateMailBody(CancellationToken t, SendEmailInput model)
        {
            string emailBody = "";

            if (model.Method == EN_MailMethodsEnum.TicketAssigned || model.Method == EN_MailMethodsEnum.TicketClosed)
            {
                emailBody = GetEmailBody(t, model.Method);

                emailBody = emailBody.Replace("#TO#", model.To);
                emailBody = emailBody.Replace("#TICKETNO#", model.TicketNo);
                emailBody = emailBody.Replace("#TICKETSTATUS#", model.TicketStatus);

            }
            else if(model.Method == EN_MailMethodsEnum.EmailChangePassword) 
            {
                emailBody = GetEmailBody(t, model.Method);

                emailBody = emailBody.Replace("#NAME#", model.UserName);
                emailBody = emailBody.Replace("#DATE#", model.CreationDate);
                DateTime date = DateTime.ParseExact("02/01/2026", "MM/dd/yyyy", null);
                emailBody = emailBody.Replace("#DAY#", date.DayOfWeek.ToString());
            }
            else
            {
                string msg = string.Empty;
                if (model.Method == EN_MailMethodsEnum.EmailMessage)
                    msg = $"your password is {model.RandomPassword.Split('|')[0]} \r\n" +
                                   $"activation link is {model.RandomPassword.Split('|')[1]}";
                else if (model.Method == EN_MailMethodsEnum.Support)
                    msg = $"request takes {model.RandomPassword.Split('|')[0]}, which exceeds max request time {model.RandomPassword.Split('|')[1]} seconds";
                else if (model.Method == EN_MailMethodsEnum.PendingRequestReminder)
                    msg = model.PendingCount;
                else if (model.ReasonOfDecision != null)
                    msg = model.ReasonOfDecision;

                var yakeenClient = await _YakeenService.GetYakeenClient(model.ClientId, t);

                var clientName = "";
                if (yakeenClient != null)
                {
                    clientName = string.Format("{0} {1} {2}",
                      yakeenClient.FirstNameAr ?? string.Empty,
                      yakeenClient.MiddelNameAr ?? string.Empty,
                      yakeenClient.LastNameAr ?? string.Empty);
                }
                var url = GetEmailButtonUrl(t, model.UserId, model.ClientId, model.UserName, model.Method, model.ProductTypeId, model.Token);
                emailBody = GetEmailBody(t, model.Method);
                emailBody = emailBody.Replace("#NAME#", !string.IsNullOrEmpty(clientName) ? clientName : model.UserName ?? string.Empty);
                emailBody = emailBody.Replace("#URL#", url);
                emailBody = emailBody.Replace("#QUOTATIONNO#", model.QuotationNo);
                emailBody = emailBody.Replace("#CREATIONDATE#", DateTime.Now.ToString("dd'-'MM'-'yyyy", new System.Globalization.CultureInfo("en")));
                emailBody = emailBody.Replace("#DAY#", DateTime.Now.ToString("dddd", new System.Globalization.CultureInfo("ar-AE")));
                emailBody = emailBody.Replace("#DATE#", DateTime.Now.ToString("dd'-'MM'-'yyyy", new System.Globalization.CultureInfo("en")));
                emailBody = emailBody.Replace("#DEVICE#", _utilities.GetMacAddress());
                emailBody = emailBody.Replace("#BANKNAME#", model.Provider);
                emailBody = emailBody.Replace("#TYPE#", model.Type);
                emailBody = emailBody.Replace("#STATUS#", model.Status);
                emailBody = emailBody.Replace("#IMGURL#", _appSettings.IdentityUrl.ImagesUrl);
                emailBody = emailBody.Replace("#MESSAGE#", msg);
                emailBody = emailBody.Replace(@"\n", "<br/>");    
            }

            return emailBody;
        }
        public async Task<string> CreateMailSubject(CancellationToken t, EN_MailMethodsEnum MailMethods)
        {
            switch (MailMethods)
            {
                case EN_MailMethodsEnum.Support:
                    return ResourcesHepler.GetTranslation("EmailSubjectSupport");

                case EN_MailMethodsEnum.EmailActivated:
                    return ResourcesHepler.GetTranslation("EmailSubjectEmailActivated");

                case EN_MailMethodsEnum.BlackList:
                    return ResourcesHepler.GetTranslation("EmailSubjectBlackList");

                case EN_MailMethodsEnum.ActivationEmail:
                    return ResourcesHepler.GetTranslation("EmailSubjectVerifyRegisteration");

                case EN_MailMethodsEnum.UpdateUserInfo:
                    return ResourcesHepler.GetTranslation("EmailSubjectUpdateUserInfo");

                case EN_MailMethodsEnum.ReactivationEmail:
                    return ResourcesHepler.GetTranslation("EmailSubjectReSendactivate");

                case EN_MailMethodsEnum.DecactivateEmail:
                    return ResourcesHepler.GetTranslation("EmailSubjectDecactivateEmail");


                case EN_MailMethodsEnum.ForgetPassword:
                    return ResourcesHepler.GetTranslation("EmailSubjectForgetpassword");

                case EN_MailMethodsEnum.ConfirmPasswordChange:
                    return ResourcesHepler.GetTranslation("EmailSubjectConfirmPasswordChange");

                case EN_MailMethodsEnum.NewLogin:
                    return ResourcesHepler.GetTranslation("EmailSubjectNewLogin");

                case EN_MailMethodsEnum.ResendOTP:
                    return ResourcesHepler.GetTranslation("EmailSubjectResendOTP");


                case EN_MailMethodsEnum.SubmittedLoanRequest:
                    return ResourcesHepler.GetTranslation("EmailSubjectSubmittedLoanRequest");

                case EN_MailMethodsEnum.LoanDone:
                    return ResourcesHepler.GetTranslation("EmailSubjectLoanDone");

                case EN_MailMethodsEnum.Complaint:
                    return ResourcesHepler.GetTranslation("EmailSubjectComplaint");

                case EN_MailMethodsEnum.AccountLockedOut:
                    return ResourcesHepler.GetTranslation("EmailSubjectAccountLockedOut");

                case EN_MailMethodsEnum.Awareness:
                    return ResourcesHepler.GetTranslation("EmailSubjectAwareness");


                case EN_MailMethodsEnum.NewGeoLocation:
                    return ResourcesHepler.GetTranslation("EmailSubjectNewGeoLocation");

                case EN_MailMethodsEnum.BlockAccount:
                    return ResourcesHepler.GetTranslation("EmailSubjectBlockAccount");

                case EN_MailMethodsEnum.DeleteDevice:
                    return ResourcesHepler.GetTranslation("DeleteDeviceEmailSubject");

                case EN_MailMethodsEnum.MaxDevicesForUserReached:
                    return ResourcesHepler.GetTranslation("MaxDevicesForUserReachedEmailSubject");

                case EN_MailMethodsEnum.AcceptLoanRequest:
                case EN_MailMethodsEnum.RejectLoanRequest:
                case EN_MailMethodsEnum.ModifyLoanRequest:
                    return ResourcesHepler.GetTranslation("LoanRequestEmailSubject");                   
                
                case EN_MailMethodsEnum.PendingRequestReminder:
                    return ResourcesHepler.GetTranslation("PendingRequestReminderSubject");   
                    
                case EN_MailMethodsEnum.NewDashboardRequest:
                    return ResourcesHepler.GetTranslation("NewDashboardRequestSubject");

                case EN_MailMethodsEnum.TicketAssigned:
                    return ResourcesHepler.GetTranslation("TicketAssignedSubject");

                case EN_MailMethodsEnum.TicketClosed:
                    return ResourcesHepler.GetTranslation("TicketClosedSubject");

                case EN_MailMethodsEnum.EmailChangePassword:
                    return ResourcesHepler.GetTranslation("EmailChangePasswordSubject");

                default:
                    return "";
            }

        }
        private string GetEmailButtonUrl(CancellationToken t, string userId, string clientId, string email, EN_MailMethodsEnum method, int ProductType, string key = "")
        {
            string url = _appSettings.IdentityUrl.BaseUrl;
            switch (ProductType)
            {
                case (int)AppEnum.PersonalLoan:
                    {
                        url = _appSettings.IdentityUrl.VerifyRegistrationUrlPL; 
                        //url = _appSettings.IdentityUrl.BaseUrl; 
                        break;
                    }
                case (int)AppEnum.CreditCard:
                    {
                        url = _appSettings.IdentityUrl.VerifyRegistrationUrlCC;
                        break;
                    }
                case (int)AppEnum.CarLoan:
                    {
                        url = _appSettings.IdentityUrl.VerifyRegistrationUrlVL;
                        break;
                    }
                case (int)AppEnum.HomeLoan:
                    {
                        url = _appSettings.IdentityUrl.VerifyRegistrationUrlHL;
                        break;
                    }
            }

            if (string.IsNullOrEmpty(key))
            {
                key = AESEncryption.Encrypt(JsonConvert.SerializeObject(
                                       new KeyModel
                                       {
                                           //UserId = userId,
                                           CreatedDate = DateTime.Now,
                                           ClientId = clientId,
                                           UserEmail = email,
                                       }
                                   ), _appSettings.Settings.SecurityManager);
                key = HttpUtility.UrlEncode(key);
            }

            switch (method)
            {
                case EN_MailMethodsEnum.ActivationEmail:
                    url = _appSettings.IdentityUrl.VerifyRegistrationUrlPL;
                    key = key + "&type=" + URLRouteKeysEnum.AvtivationEmail.ToString();
                    return url + "?key=" + key;
                //return url;
                case EN_MailMethodsEnum.UpdateUserInfo:
                    key = key + "&type=" + URLRouteKeysEnum.ChangeEmail.ToString();
                    return url + "?key=" + key;

                case EN_MailMethodsEnum.ReactivationEmail:
                    url = _appSettings.IdentityUrl.VerifyRegistrationUrlPL;
                    key = key + "&type=" + URLRouteKeysEnum.AvtivationEmail.ToString();
                    return url + "?key=" + key;

                case EN_MailMethodsEnum.DecactivateEmail:
                    url = _appSettings.IdentityUrl.VerifyRegistrationUrlPL;
                    key = key + "&type=" + URLRouteKeysEnum.AvtivationEmail.ToString();
                    return url + "?key=" + key;
                case EN_MailMethodsEnum.ForgetPassword:
                    url = _appSettings.IdentityUrl.ForgetPasswordUrl;
                    key = key + "&type=" + URLRouteKeysEnum.ResetPassword.ToString();
                    return url + "?key=" + key;

                case EN_MailMethodsEnum.AccountLockedOut:
                    url = _appSettings.IdentityUrl.ForgetPasswordUrl;
                    key = key + "&type=" + URLRouteKeysEnum.ResetPassword.ToString();
                    return url + "?key=" + key;

                case EN_MailMethodsEnum.ConfirmPasswordChange:
                    url = _appSettings.IdentityUrl.ForgetPasswordUrl;
                    key = key + "&type=" + URLRouteKeysEnum.ResetPassword.ToString();
                    return url + "?key=" + key;
                case EN_MailMethodsEnum.NewGeoLocation:
                case EN_MailMethodsEnum.NewLogin:
                    {
                        url = _appSettings.IdentityUrl.ForgetPasswordUrl;
                        key = key + "&type=" + URLRouteKeysEnum.ResetPassword.ToString();
                        return url + "?key=" + key;
                    }

                case EN_MailMethodsEnum.LoanDone:
                case EN_MailMethodsEnum.Complaint:
                case EN_MailMethodsEnum.SubmittedLoanRequest:
                    return _appSettings.IdentityUrl.ProfileUrl;

                default:
                    return "";
            }
        }
        private string GetEmailBody(CancellationToken t, EN_MailMethodsEnum MailMethods)
        {
            switch (MailMethods)
            {
                case EN_MailMethodsEnum.Support:
                    return ResourcesHepler.GetTranslation("EmailBodySupport");

                case EN_MailMethodsEnum.EmailActivated:
                    return ResourcesHepler.GetTranslation("EmailBodyEmailActivated");

                case EN_MailMethodsEnum.BlackList:
                    return ResourcesHepler.GetTranslation("EmailBodyBlackList");

                case EN_MailMethodsEnum.ActivationEmail:
                    return ResourcesHepler.GetTranslation("EmailBodyVerifyRegisteration");

                case EN_MailMethodsEnum.UpdateUserInfo:
                    return ResourcesHepler.GetTranslation("EmailBodyUpdateUserInfo");

                case EN_MailMethodsEnum.ReactivationEmail:
                    return ResourcesHepler.GetTranslation("EmailBodyRecactivateEmail");

                case EN_MailMethodsEnum.DecactivateEmail:
                    return ResourcesHepler.GetTranslation("EmailBodyDecactivateEmail");


                case EN_MailMethodsEnum.ForgetPassword:
                    return ResourcesHepler.GetTranslation("EmailBodyForgetpassword");

                case EN_MailMethodsEnum.ConfirmPasswordChange:
                    return ResourcesHepler.GetTranslation("EmailBodyConfirmPasswordChange");

                case EN_MailMethodsEnum.NewLogin:
                    return ResourcesHepler.GetTranslation("EmailBodyNewLogin");

                case EN_MailMethodsEnum.ResendOTP:
                    return ResourcesHepler.GetTranslation("EmailBodyResendOtp");

                case EN_MailMethodsEnum.LoanDone:
                    return ResourcesHepler.GetTranslation("EmailBodyLoanDone");

                case EN_MailMethodsEnum.SubmittedLoanRequest:
                    return ResourcesHepler.GetTranslation("EmailBodySubmittedLoanRequest");

                case EN_MailMethodsEnum.Complaint:
                case EN_MailMethodsEnum.Awareness:
                    return ResourcesHepler.GetTranslation("EmailBodyComplaint");

                case EN_MailMethodsEnum.AccountLockedOut:
                    return ResourcesHepler.GetTranslation("EmailBodyAccountLockedOut");

                case EN_MailMethodsEnum.NewGeoLocation:
                    return ResourcesHepler.GetTranslation("EmailBodyNewGeoLocation");
                case EN_MailMethodsEnum.BlockAccount:
                    return ResourcesHepler.GetTranslation("EmailBodyBlockAccount");

                case EN_MailMethodsEnum.DeleteDevice:
                    return ResourcesHepler.GetTranslation("DeleteDeviceEmailBody");

                case EN_MailMethodsEnum.MaxDevicesForUserReached:
                    return ResourcesHepler.GetTranslation("MaxDevicesForUserReachedEmailBody");

                case EN_MailMethodsEnum.EmailMessage:
                    return ResourcesHepler.GetTranslation("EmailMessage");

                case EN_MailMethodsEnum.AcceptLoanRequest:
                    return ResourcesHepler.GetTranslation("AcceptLoanRequest");

                case EN_MailMethodsEnum.RejectLoanRequest:
                    return ResourcesHepler.GetTranslation("RejectLoanRequest");

                case EN_MailMethodsEnum.ModifyLoanRequest:
                    return ResourcesHepler.GetTranslation("ModifyLoanRequest");                
                
                case EN_MailMethodsEnum.PendingRequestReminder:
                    return ResourcesHepler.GetTranslation("PendingRequestReminder");

                case EN_MailMethodsEnum.NewDashboardRequest:
                    return ResourcesHepler.GetTranslation("NewDashboardRequest");

                case EN_MailMethodsEnum.TicketAssigned:
                    return ResourcesHepler.GetTranslation("TicketAssigned");

                case EN_MailMethodsEnum.TicketClosed:
                    return ResourcesHepler.GetTranslation("TicketClosed");

                case EN_MailMethodsEnum.EmailChangePassword:
                    return ResourcesHepler.GetTranslation("EmailChangePassword");

                default:
                    return "";
            }
        }

        //public async Task<string> CreateMailBodyForTickets(CancellationToken t, SendEmailInput model)
        //{
        //    string messageBody = GetEmailBody(t, model.Method);

        //    messageBody = messageBody.Replace("#TO#", model.To);
        //    messageBody = messageBody.Replace("#TICKETNO#", model.TicketNo);
        //    messageBody = messageBody.Replace("#TICKETSTATUS#", model.TicketStatus);

        //    return messageBody;
        //}
    }
}
