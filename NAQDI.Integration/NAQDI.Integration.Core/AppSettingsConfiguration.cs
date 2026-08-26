namespace CREDIT.Integration.Core
{
    public class AppSettingsConfiguration
    {
        public string Environment { get; set; }
        public string ApiKey { get; set; }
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
        public LeanSettings LeanSettings { set; get; }
        public MobileVerificationSettings MobileVerificationSettings { set; get; }
        public BackgroundServiceSettings BackgroundServiceSettings { set; get; }

        public NafathSettings NafathSettings { get; set; }
        public NafathBgJobSettings NafathBgJobSettings { get; set; }
        public BlackListSettings BlackListSettings { set; get; }

        public AuthenticationSettings AuthenticationSettings { set; get; }
        public RedisSettings RedisSettings { set; get; }
        public ElasticConfiguration ElasticConfiguration { get; set; }

        public HyperPaySettings HyperPaySettings { get; set; }
        public RiyadBankSettings RiyadBankSettings { get; set; }

        
    }
    public class ElasticConfiguration
    {
        public string Url { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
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
        public string NAQDIDB { get; set; }
        public string NAQDILogDB { get; set; }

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
        public decimal VATRatio { set; get; }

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
        public string VerifyRegistrationUrlPL { set; get; }
        public string VerifyRegistrationUrlCC { set; get; }
        public string VerifyRegistrationUrlVL { set; get; }
        public string VerifyRegistrationUrlHL { set; get; }
    }
    public class YakeenSettings
    {
        public bool EnableIntegeration { set; get; }

        public string Password { get; set; }
        public string Username { get; set; }
        //public string LoginURL { get; set; }
        public string BaseURL { get; set; }
        public string LoginBaseURL { get; set; }
      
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
        public int JoinDateMinMonthsCitizen { get; set; }
        public int JoinDateMinMonthsIqama { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string TokenUrl { get; set; }
        public string GosiServiceIdentifier { get; set; }
        public string GovServiceIdentifier { get; set; }
        public string SecretsFilePath { get; set; }
        public string TestNationalNumber { get; set; }
        public string TestBirthDate { get; set; }
        public string TestCustomerId { get; set; }
    }


    public class SimahSettings
    {
        public string Password { get; set; }
        public string Username { get; set; }
        public string BaseURL { get; set; }
        public string RefernceNumber { get; set; }
        public bool IsFakeData { set; get; }
        public int SimahExpiryData { set; get; }
        public string TestNationalId { get; set; }
    }
    public class LeanSettings
    {
        public bool EnableIntegeration { set; get; }
        public string TokenURL { get; set; }
        public string VerifyIbanURL { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string TestIban { get; set; }
        public string TestNin { get; set; }
    }
    public class MobileVerificationSettings
    {
        public bool EnableIntegration { set; get; }
        public string URL { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string ServiceIdentifier { get; set; }
        public string AuthorizationUrl { get; set; }
    }

    public class NafathBgJobSettings
    {
        public string RunEvery { get; set; }
        public int QueuePollInterval { get; set; }
        public int SlidingInvisibilityTimeout { get; set; }
    }

    public class HyperPaySettings
    {
        public string BaseURL { get; set; }
        public string EntityId { get; set; }
        public string ApplePayEntityId { get; set; }
        public string AccessToken { get; set; }
        public string ConfigId { get; set; }
        public string PaymentType { get; set; }
        public string Integrity { get; set; }
        public string Currency { get; set; }
        public string TransferOption { get; set; }
        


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
