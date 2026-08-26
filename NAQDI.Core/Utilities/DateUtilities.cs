using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Utilities
{
    public class DateUtilities
    {
        public static DateTime? ParseCustomDateString(string dateString)
        {            
            var parts = dateString.Split('-');
            if (parts.Count() == 3)
            {
                int.TryParse(parts[2], out int year);
                int.TryParse(parts[1], out int month);
                int.TryParse(parts[0], out int day);
                if (year > 0 && month > 0 && day > 0)
                {
                    return new DateTime(year, month, day);
                }
            }
            return null;
        }

        public static double CalculateAge(DateTime bithDate)
        {
            return DateTime.Now.Subtract(bithDate).TotalDays / 365;
        }
    }
}
