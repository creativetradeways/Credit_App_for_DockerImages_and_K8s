using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Services.UserEligibility
{
    public class UserEligibility : IUserEligibility
    {
        public void ValidateUserEligibilityForLoan(string ClientId, decimal BaiscMonthlySalary, string idExpirationDate, string firstNameT, double age,
            QuotationEligibility QuotationEligibility, YakeenSettings YakeenSettings)
        {

            //if (ClientId.StartsWith("1") && age < QuotationEligibility.MinAgeSaudi)
            //    throw new AppException(ExceptionEnum.MinAgeSaudi);

            //if (ClientId.StartsWith("2") && age < QuotationEligibility.MinAgeNonSaudi)
            //    throw new AppException(ExceptionEnum.MinAgeNonSaudi);

            //if (BaiscMonthlySalary < QuotationEligibility.MinSalary)
            //    throw new AppException(ExceptionEnum.MinSalary);

            if (idExpirationDate != null)
            {
                if (!DateTime.TryParse(idExpirationDate, out DateTime expirydate))
                    if (!DateTime.TryParseExact(idExpirationDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out expirydate))
                        DateTime.TryParseExact(idExpirationDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out expirydate);


                if (expirydate == DateTime.MinValue)
                    throw new AppException($"idExpirationDate {idExpirationDate} is invalid");
                //Log.Information(expirydate.ToString());
                //if (expirydate != null)
                //{
                if (ClientId.StartsWith("1") && expirydate.Subtract(DateTime.Now).Days <= YakeenSettings.SaudiExpiration)
                    throw new AppException(ExceptionEnum.YakeenDataExpired, firstNameT, ClientId);

                else if (!ClientId.StartsWith("1") && expirydate.Subtract(DateTime.Now).Days <= YakeenSettings.NonSaudiExpiration)
                    throw new AppException(ExceptionEnum.YakeenDataExpired, firstNameT, ClientId);
                //}
            }
        }
    }
}
