namespace NAQDI.AutoLeasing.Core.Helpers
{
    public interface IUtilities
    {
        string ValidatePhoneNumber(string phoneNumber);
        bool ValidateIban(string iban);
        string GetUserIp();
        string GetServerIp();
        string GetUserAgent();
        string GetMacAddress();
        int GetOtpRandom();
        string GetNewReferenceId();
        string HashData(string plainText, string salt);
        void InitiateSslTrust();
    }
}
