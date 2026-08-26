using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Utilities
{
    public class Age
    {
        public static int CalculateAgeYears(DateTime birthDate)
        {
            DateTime today = DateTime.Today;

            // Calculate the difference in years
            int age = today.Year - birthDate.Year;

            // Adjust if the birthday hasn't occurred yet this year
            if (birthDate.Date > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }

        public static DateTime ConvertStringToDate_dd_MM_yyyy(string date)
        {
            return DateTime.ParseExact(date, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None);
        }
    }
}
