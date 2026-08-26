using System.Numerics;

namespace CREDIT.Core
{
	public class AppSettingsConfiguration
	{
        public string Environment { get; set; }
        public ConnectionStrings ConnectionStrings { get; set; }
		public Jwt Jwt { get; set; }
		public AttachmentSettings AttachmentSettings { get; set; }
		public EnvironmentSettings EnvironmentSettings { get; set; }
		public MailSettings MailSettings { get; set; }
		public virtual Settings Settings { get; set; }
		public SystemUrl SystemUrl { set; get; }
		public IntegrationSettings IntegrationSettings { set; get; }
		public BackgroundServiceSettings BackgroundServiceSettings { set; get; }
		public SmsRepositoryConstant SmsRepositoryConstants { set; get; }
		public IdentityUrl IdentityUrl { get; set; }
		public virtual YakeenSettings YakeenSettings { set; get; }
        public Testing Testing { set; get; }
        public FinalApprovalBackgroundServiceSetting FinalApprovalBackgroundServiceSetting { get; set; }
        public WeeklyLoanRequestsReminderSettings WeeklyLoanRequestsReminderSettings { get; set; }
        public BlackListSettings BlackListSettings { set; get; }

		public virtual QuotationEligibility QuotationEligibility { set; get; }
        public SayarahSettings SayarahSettings { set; get; }
        public AqarSettings AqarSettings { set; get; }
        public WatheqSettings WatheqSettings { set; get; }
        public RedisSettings RedisSettings { set; get; }
        public ElasticConfiguration ElasticConfiguration { get; set; }
        public DakhleeSettings DakhleeSettings { get; set; }
        public MobileVerificationSettings MobileVerificationSettings { get; set; }
        public virtual HyperPaySettings HyperPaySettings { set; get; }
        public virtual RiyadBankSettings RiyadBankSettings { set; get; }
    }
	public class MobileVerificationSettings
	{
		public bool EnableIntegration { set; get; }
		public string URL { get; set; }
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
    public class ElasticConfiguration
	{
		public string Url { get; set; }
		public string CronExpression { get; set; }
	}
    public class RedisSettings
	{
		public string ConnectionString { get; set; }
		public int LookupsExpiration { get; set; }
	}

	public class WatheqSettings
    {
        public string ServiceUrl { set; get; }
    }


    public class AqarSettings
    {
        public string GetAqarInformationServiceUrl { get; set; }
        public bool IsFakeData { set; get; }

    }
    public class SayarahSettings
    {
        public string GetCarInformationServiceUrl { get; set; }
        public string ReserveTheCarServiceUrl { get; set; }
        public string AmountTransferNotificationServiceUtl { set; get; }
        public bool IsFakeData { set; get; }

    }
    public class QuotationEligibility
    {
		public virtual int MinAgeSaudi { set; get; }
		public virtual int MinAgeNonSaudi { set; get; }
		public virtual int MinSalary { set; get; }

    }

    public class BlackListSettings
    {
        public string Url { set; get; }
        public string URL1 { set; get; }
        public string Apikey { set; get; }
    }

    public class FinalApprovalBackgroundServiceSetting
    {
        public string CronExpression { get; set; }
        public int QueuePollInterval { get; set; }
        public int SlidingInvisibilityTimeout { get; set; }
    }
	public class WeeklyLoanRequestsReminderSettings
	{
		public string CronExpression { get; set; }
		public bool IsEnabled { get; set; }
	}

	public class Testing
    {
        public bool Mode { get; set; }
    }
    public class YakeenSettings
	{
		public virtual int SaudiExpiration { set; get; }
		public virtual int NonSaudiExpiration { set; get; }
        public string YakeenProxyUrl { set; get; }
        public string YakeenProxyUserName { set; get; }
        public string YakeenProxyPassword { set; get; }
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
		public string NAQDIDB { get; set; }
		public string NAQDILogDB { get; set; }
		 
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
        public string Agreement { set; get; }

        public string QrCode { set; get; }
		public string PdfGenerateUrl { set; get; }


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

	}

	public class Settings
	{
		public int OtpExpiryDateMinutes { get; set; }
		public int TokenExpiryMinutes { get; set; }
		public int EmailExpiryMinutes { get; set; }
		public int OldPassword { set; get; }
		public virtual int CanGetFunding { set; get; }
        public decimal VATRatio { set; get; }
        public string SecurityManager { get; set; }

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
        public string IntegrationApiKeyName { get; set; }
        public string IntegrationApiKeyValue { get; set; }
    }

    public class IdentityUrl
	{
		public string BaseUrl { set; get; }
		public string VerifyNewLoginUrl { set; get; }
		public string ForgetPasswordUrl { set; get; }
		public string ProfileUrl { set; get; }
		public string ImagesUrl { set; get; }
		public string DashboardLoginForm { set; get; }
	}


    public class HyperPaySettings
    {
        public string BaseURL { get; set; }
        public string EntityId { get; set; }
        public string ApplePayEntityId { get; set; }
        public string AccessToken { get; set; }
        public string ConfigId { get; set; }
    }
    public class RiyadBankSettings
    {
        public string BaseURL { get; set; }
        public string TokenBaseURL { get; set; }
        public string Integrity { get; set; }
        public string ClientID { get; set; }
        public string ClientSecret { get; set; }
        public string Scope { get; set; }
        public string RequestClientId { get; set; }
        public string AcceptLanguage { get; set; }
    }
}
