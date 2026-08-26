namespace CREDIT.Auth.Core.Helpers
{
    public interface IAuthUtilities
    {
        string _deviceName { get; }
        
        string ValidatePhoneNumber(string phoneNumber);
        string GetUserIP();
        string GetServerIP();
        string GetUserAgent();
        string GetMacAddress();

        string GetDeviceName();
        string GetDeviceName(string userAgeent);

        int GetOtpRandom();
        string GetNewReferenceId();
        string HashData(string plainText, string salt);
        (string OS, string OSBreif, string device, string brand, string model, string browser) GetDeviceData(string userAgent);
    }
}
