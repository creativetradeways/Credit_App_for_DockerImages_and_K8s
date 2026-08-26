using Serilog;
using System.Globalization;
using System.Linq;

namespace CREDIT.Core.Utilities
{
    public class SimahUtilities
    {
        /// <summary>
        /// Safely converts Simah string values to decimal, handling Arabic decimal separator (٫) and other edge cases.
        /// </summary>
        /// <returns>Converted decimal value or defaultValue if conversion fails</returns>
        public static decimal SafeConvertToDecimal(string? value, string fieldName, decimal defaultValue = 0)
        {
            if (string.IsNullOrWhiteSpace(value))
                return defaultValue;

            string normalized = value.Replace('٫', '.').Replace('،', '.');

            if (decimal.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal result))
                return result;

            // If that fails, try cleaning (remove non-numeric characters except decimal point and minus)
            string cleaned = new string(normalized.Where(c => char.IsDigit(c) || c == '.' || c == '-').ToArray());

            if (decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal cleanedResult))
                return cleanedResult;

            Log.Error("Failed to convert Simah {FieldName} value '{Value}' to decimal. Using default: {DefaultValue}", fieldName, value, defaultValue);
            return defaultValue;
        }
    }
}

