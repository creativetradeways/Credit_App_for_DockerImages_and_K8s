using System;

namespace CREDIT.Auth.Core
{
    public class AuthAppSettingsConfiguration //: IAppSettingsConfiguration
    {
        public string Environment { get; set; }
        public ConnectionStrings ConnectionStrings { get; set; }
        public JWT JWT { get; set; }
        public AttachmentSettings AttachmentSettings { get; set; }
        public EnvironmentSettings EnvironmentSettings { get; set; }
        public MailSettings MailSettings { get; set; }
        public Settings Settings { get; set; }

        public IdentityUrl IdentityUrl { set; get; }

        public YakeenSettings YakeenSettings { get; set; }
        public DakhleeSettings DakhleeSettings { set; get; }
        public SmsRepositoryConstant SmsRepositoryConstants { set; get; }

        public SimahSettings SimahSettings { get; set; }
        public MobileVerificationSettings MobileVerificationSettings { set; get; }
        public BackgroundServiceSettings BackgroundServiceSettings { set; get; }

        public NafathSettings NafathSettings { get; set; }
        public NafathBgJobSettings NafathBgJobSettings { get; set; }
        public BlackListSettings BlackListSettings { set; get; }

        public AuthenticationSettings AuthenticationSettings { set; get; }
        public RedisSettings RedisSettings { set; get; }
        public SystemUrl SystemUrl { set; get; }
        public ElasticConfiguration ElasticConfiguration { get; set; }

    }
    public class ElasticConfiguration
    {
        public string Url { get; set; }
        public string CronExpression { get; set; }
    }
    public class SystemUrl
    {
        public string IntegrationApiKeyName { get; set; }
        public string IntegrationApiKeyValue { get; set; }
        public string SendEmail { set; get; }
        public string SendSms { set; get; }

    }

    public class RedisSettings
    {
        public string ConnectionString { get; set; }
    }
    public class AuthenticationSettings
    {
        public string MaxDevicesForUser { get; set; }
    }

    public class BlackListSettings
    {
        public string Url { set; get; }
        public string URL1 { set; get; }
        public string Apikey { set; get; }
    }

    public class NafathSettings
    {
        public string BaseUrl { set; get; }        
        public string APPKEY { set; get; }
        public string APPID { set; get; }
        public bool EnableIntegeration { set; get; }
        public bool Development { set; get; }
        public int MaxTries { set; get; }


    }
    public class BackgroundServiceSettings
    {
        public int DueDayes { set; get; }

    }
    public class SmsRepositoryConstant
    {
        public string StcSmsAccountUsername { set; get; }
        public string StcSmsAccountPassword { set; get; }
        public string StcSmsAccountSender { set; get; }
        public string StcSmsServiceUrl { set; get; }
        public string StcSmsApiKey { set; get; }
        public bool TestMode { set; get; }
        public string RunEvery { get; set; }
    }

    public class ConnectionStrings
    {
        public string NAQDIAuthDB { get; set; }
        public string NAQDIAuthLogDB { get; set; }
     

    }
    public class AttachmentSettings
    {
        public string TempAttachment { get; set; }
        public string ActualAttachment { get; set; }
    }
    public class EnvironmentSettings
    {
        public bool EnableSwagger { get; set; }
        public string LocationServiceKey { get; set; }
        public string LocationServiceURL { get; set; }
    }
    public class JWT
    {
        public string Audience { get; set; }
        public string Issuer { get; set; }
        public string SecretKey { get; set; }
        public string EncryptionKey { get; set; }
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
        public string RunEvery { get; set; }
        public string SupportEmail { set; get; }
        public int MaxRequestTime { set; get; }

    }

    public class Settings
    {
        public string SecurityManager { get; set; }
        public int OtpExpiryDateMinutes { get; set; }
        public int TokenExpiryMinutes { get; set; }
        public int ActivateEmailExpiry { get; set; }
        public int ForgetpasswordEmailExpiry { get; set; }
        public int OldPassword { set; get; }
        public int OtpResendExpiryMinutes { get; set; }
        public int RecactivateEmailPeriod { set; get; }
        public int YakeenExpiryData { set; get; }
        public int MaxUsersForProvider { set; get; }
        public bool IsRunningOnLocalhost { get; set; }
        public int MaxAttempts { get; set; }
        public int CreditUserLockoutMinutes { get; set; }

	}
    public class IdentityUrl
    {
        public string BaseUrl { set; get; }
        public string BaseUrlCC { set; get; }
        public string BaseUrlVL { set; get; }
        public string BaseUrlHL { set; get; }
        public string VerifyNewLoginUrl { set; get; }
        public string ForgetPasswordUrl { set; get; }
        public string ProfileUrl { set; get; }

        public string ImagesUrl { set; get; }
        public string ActivateDashboardUser { get; set; }
        public string ActivateAdminUser { get; set; }
    }
    public class YakeenSettings
    {
        public bool EnableIntegeration { set; get; }

        public string Password { get; set; }
        public string Username { get; set; }
        //public string LoginURL { get; set; }
        public string BaseURL { get; set; }
        public string appid { get; set; }
        public string appkey { get; set; }
        public string usagecode { get; set; }
        public string saudisServiceidentifier { get; set; }
        public string nonSaudisServiceidentifier { get; set; }
        public string saudisAddressServiceidentifier { get; set; }
        public string nonSaudisAddressServiceidentifier { get; set; }
    }
    public class DakhleeSettings
    {
        public int DakhleeDataNumberOfDaysToInvalidate { set; get; }
        public int PhoneDataNumberOfDaysToInvalidate { set; get; }
        public string BaseUrl { get; set; }        
        public bool IsFakeData { get; set; }
        //public int JoinDateMinMonthsCitizen { get; set; }
        //public int JoinDateMinMonthsIqama { get; set; }        
    }


    public class SimahSettings
    {
        public string Password { get; set; }
        public string Username { get; set; }
        public string LoginURL { get; set; }
        public string BaseURL { get; set; }
        public string RefernceNumber { get; set; }
        public bool IsFakeData { set; get; }
        public int SimahExpiryData { set; get; }
    }

    public class MobileVerificationSettings
    {
		public bool EnableIntegration { set; get; }
		public string URL { get; set; }
    }

    public class NafathBgJobSettings
    {
        public string RunEvery { get; set; }
        public int QueuePollInterval { get; set; }
        public int SlidingInvisibilityTimeout { get; set; }
    }

    public class ApplicationSettings
    {
        public int MaxFailedAccessAttempts { get; set; }
        public TimeSpan DefaultLockoutTimeSpan { get; set; }
 
    }
}
