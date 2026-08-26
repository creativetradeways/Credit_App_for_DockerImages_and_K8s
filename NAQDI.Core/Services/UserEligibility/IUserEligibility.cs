namespace CREDIT.Core.Services.UserEligibility
{
    public interface IUserEligibility
    {
        void ValidateUserEligibilityForLoan(string ClientId, decimal BaiscMonthlySalary, string idExpirationDate, string firstNameT, double age, QuotationEligibility QuotationEligibility, YakeenSettings YakeenSettings);
    }
}