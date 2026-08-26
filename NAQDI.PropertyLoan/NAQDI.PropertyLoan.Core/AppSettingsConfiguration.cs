
using NAQDI.Auth.Core;

namespace NAQDI.Core
{
    public class AppSettingsConfiguration
    {
        public ConnectionStrings ConnectionStrings { get; set; }
        public Jwt Jwt { get; set; }
        public AttachmentSettings AttachmentSettings { get; set; }
        public EnvironmentSettings EnvironmentSettings { get; set; }
        public MailSettings MailSettings { get; set; }
        public ExpirySettings ExpirySettings { get; set; }
        public SystemUrl SystemUrl { set; get; }
        public IntegrationSettings IntegrationSettings { set; get; }
        public BackgroundServiceSettings BackgroundServiceSettings { set; get; }
        public SmsRepositoryConstant SmsRepositoryConstants { set; get; }
        public IdentityUrl IdentityUrl { get; set; }

        public AqarSettings AqarSettings { set; get; }
        public WatheqSettings WatheqSettings { set; get; }

        public QuotationEligibility QuotationEligibility { set; get; }
        public YakeenSettings YakeenSettings { set; get; }

        public FinalApprovalBackgroundServiceSetting FinalApprovalBackgroundServiceSetting { get; set; }


    }
    public class YakeenSettings
    {
        public int SaudiExpiration { set; get; }
        public int NonSaudiExpiration { set; get; }
    }
    public class QuotationEligibility
    {
        public int MinAgeSaudi { set; get; }
        public int MinAgeNonSaudi { set; get; }
        public int MinSalary { set; get; }

    }
    public class WatheqSettings
    {
        public string ServiceUrl { set; get; }
    }
    public class BackgroundServiceSettings
    {
        public int MaxTries { set; get; }
        public int DueSeconds { set; get; }
    }
    public class ConnectionStrings
    {
        public string NaqdiAuthDb { get; set; }
        public string NaqdiAuthLogDb { get; set; }
        public string NaqdiPropertyLoanDb { get; set; }
        public string NaqdiPropertyLoanLogDb { get; set; }

        public string NAQDIPersonalLoanDB { get; set; }
        public string NAQDICreditCardDB { get; set; }
        public string NAQDIAutoLeasingDB { get; set; }
        public string NAQDIPropertyLoanDB { get; set; }
    }
    public class AttachmentSettings
    {
        public string TempAttachment { get; set; }
        public string ActualAttachment { get; set; }
        public string FundingResponseAttachment { set; get; }
        public string NotificationAttachment { set; get; }
        public string Invoice { set; get; }
        public string QrCode { set; get; }

    }
    public class EnvironmentSettings
    {
        public bool EnableSwagger { get; set; }
    }
    public class Jwt
    {
        public string Audience { get; set; }
        public string Issuer { get; set; }
        public string SecretKey { get; set; }
    }
    public class MailSettings
    {
        public string Mail { get; set; }
        public string Password { get; set; }
        public string Host { get; set; }
        public string TemplatePath { get; set; }
        public int Port { get; set; }
        public bool EnableSsl { get; set; }
        public int Timeout { get; set; }
        public bool UseDefaultCredentials { get; set; }
        public string OperationTeamMail { get; set; }

    }

    public class ExpirySettings
    {
        public int OtpExpiryDateMinutes { get; set; }
        public int TokenExpiryMinutes { get; set; }
        public int EmailExpiryMinutes { get; set; }
        public int OldPassword { set; get; }
        public int CanGetFunding { set; get; }


    }


    public class IntegrationSettings
    {
        public int ElmDataThresholdNumberOfDaysToInvalidate { set; get; }
    }

    public class SmsRepositoryConstant
    {
        public int YakeenDataThresholdNumberOfDaysToInvalidate { set; get; }
        public string StcSmsAccountUsername { set; get; }
        public string StcSmsAccountPassword { set; get; }
        public string StcSmsAccountSender { set; get; }
        public string StcSmsServiceUrl { set; get; }
        public string StcSmsApiKey { set; get; }
    }

    public class SystemUrl
    {
        public string VerifyRegisterationUrl { set; get; }
        public string VerifyNewLoginUrl { set; get; }
        public string ForgetPasswordUrl { set; get; }
        public string ProfileUrl { set; get; }

        public string ImagesUrl { set; get; }
        public string DownloadFile { set; get; }
        public string SendEmail { set; get; }
        public string SendSms { set; get; }

    }

    public class IdentityUrl
    {
        public string BaseUrl { set; get; }
        public string VerifyNewLoginUrl { set; get; }
        public string ForgetPasswordUrl { set; get; }
        public string ProfileUrl { set; get; }

        public string ImagesUrl { set; get; }
    }

    public class AqarSettings
    {
        public string GetAqarInformationServiceUrl { get; set; }
        public bool IsFakeData { set; get; }

    }

    public class FinalApprovalBackgroundServiceSetting
    {
        public string CronExpression { get; set; }
        public int QueuePollInterval { get; set; }
        public int SlidingInvisibilityTimeout { get; set; }
    }

}
