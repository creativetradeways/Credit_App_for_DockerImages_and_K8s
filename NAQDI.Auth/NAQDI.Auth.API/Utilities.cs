using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Globalization;
using System.Security.Claims;

namespace CREDIT.Auth.API
{
    public class Utilities
    {
        
        public static void GetJwtClaims(
            AuthorizationFilterContext context, 
            ref string EmailAddress, 
            ref string PhoneNumber, 
            ref string ClientId, 
            ref string SessionId, 
            ref string ClientDateOfBirth,
            ref int ProviderId,
            ref int UserTypeId)
        {
            var identity = context.HttpContext.User.Identity as ClaimsIdentity;
            if (identity != null)
            {
                EmailAddress = identity.FindFirst("Email").Value;
                PhoneNumber = identity.FindFirst("MobileNumber").Value;
                ClientId = identity.FindFirst("ClientId").Value;
                SessionId = identity.FindFirst("SessionId").Value;
                var providerIdClaim = identity.FindFirst("ProviderId")?.Value;
                ProviderId = string.IsNullOrEmpty(providerIdClaim) ? 0 : Convert.ToInt32(providerIdClaim);
                ClientDateOfBirth = identity.FindFirst("ClientDateOfBirth").Value;
                UserTypeId = Convert.ToInt32( identity.FindFirst("UserTypeId").Value);
            }
        }

        //public static DateTime? DateFormatter(DateTime dob)
        //{
        //    try
        //    {
        //        var hijriCalendar = new HijriCalendar();

        //        int year = hijriCalendar.GetYear(dob);
        //        int month = hijriCalendar.GetMonth(dob);
        //        int day = hijriCalendar.GetDayOfMonth(dob);

        //        return hijriCalendar.ToDateTime(year, month, day, 0, 0, 0, 0);
        //    }
        //    catch (Exception ex)
        //    {
        //        Serilog.Log.Error(ex, "DateFormatter Error with DOB: {DOB}", dob);
        //        return null;
        //    }
        //}

        public static string DateFormatter(string dob)
        {
            try
            {
                bool success = DateTime.TryParseExact(
                    dob,
                    "dd-MM-yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var date);

                if (!success)
                    return null;

                return date.ToString("yyyy-MM");
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "DateFormatter Error in Date Conversion for DOB: {DOB}", dob);
                return null;
            }
        }
        public static string ConvertHijriToGregorian(string hijriDob)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(hijriDob))
                    return null;

                var parts = hijriDob.Split('-');

                if (parts.Length != 3)
                    return null;

                int day = int.Parse(parts[0]);
                int month = int.Parse(parts[1]);
                int year = int.Parse(parts[2]);

                var hijriCalendar = new HijriCalendar();

                DateTime gregorianDate = hijriCalendar.ToDateTime(
                    year, month, day,
                    0, 0, 0, 0);

                return gregorianDate.ToString("dd-MM-yyyy");
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Error converting Hijri DOB to Gregorian: {HijriDob}", hijriDob);
                return null;
            }
        }
    }
}
