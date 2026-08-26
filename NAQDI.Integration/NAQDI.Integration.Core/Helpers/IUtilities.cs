namespace CREDIT.Integration.Core.Helpers
{
    public interface IUtilities
    {
        string _deviceName { get; }
        
        string ValidatePhoneNumber(string phoneNumber);
        string GetUserIP();
        string GetServerIP();
        string GetUserAgent();
        string GetMacAddress();

        string GetDeviceName();

        int GetOtpRandom();
        string GetNewReferenceId();
        string HashData(string plainText, string salt);
        int MapProductTypeForSimah(int productType);

  }
}
