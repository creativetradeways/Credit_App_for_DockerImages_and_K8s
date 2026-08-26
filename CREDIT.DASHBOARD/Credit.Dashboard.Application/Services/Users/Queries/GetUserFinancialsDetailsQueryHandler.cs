using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Integration.Core.UnitOfWork;
using MediatR;
using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Credit.Shared.Helpers;
using CREDIT.Integration.Core;
namespace Credit.Dashboard.Application.Services.Users.Queries
{
    public class GetUserFinancialsDetailsQueryHandler : IRequestHandler<GetUserFinancialsDetailsQuery, DakhleeClient>
    {
        private readonly IProviderUserManager _userManager;
        private readonly GlobalInfo _globalInfo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppSettingsConfiguration _settings;
        public GetUserFinancialsDetailsQueryHandler(IProviderUserManager userManager, GlobalInfo globalInfo, AppSettingsConfiguration settings, IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _globalInfo = globalInfo;
            _settings = settings;
            _unitOfWork = unitOfWork;
        }

        public async Task<DakhleeClient> Handle(GetUserFinancialsDetailsQuery request, CancellationToken token)
        {
            var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);
            if (!loggedInUser.ProviderId.HasValue)
                throw new AppException(ExceptionEnum.ProviderIdIsRequired);

            var dakhleeClient = await _unitOfWork.DakhleeClient.GetDakhleeClient(request.clientid, token);

            DecryptDakhleeClientForMapping(dakhleeClient);
            return dakhleeClient;
        }

        private void DecryptDakhleeClientForMapping(DakhleeClient client)
        {
            if (client == null) return;

            string SafeDecryptDecimal(string value)
            {
                // Return "0" for null, empty, or "0" values
                if (string.IsNullOrEmpty(value) || value == "0")
                    return "0";

                string decryptedValue = value;

                if (IsBase64String(value))
                {
                    try
                    {
                        decryptedValue = AESEncryption.Decrypt(value, _settings.Settings.SecurityManager);
                    }
                    catch
                    {
                        decryptedValue = value;
                    }
                }

                return NormalizeDecimalString(decryptedValue);
            }

            string SafeDecryptString(string value)
            {
                // Return empty string for null or empty values
                if (string.IsNullOrEmpty(value))
                    return string.Empty;

                // Check if the value looks like Base64 (encrypted)
                if (IsBase64String(value))
                {
                    try
                    {
                        return AESEncryption.Decrypt(value, _settings.Settings.SecurityManager);
                    }
                    catch
                    {
                        // If decryption fails, assume it's already decrypted
                        return value;
                    }
                }

                // Not Base64, assume it's already decrypted
                return value;
            }

            // Decrypt GOSI fields (for decimal conversion in mapping)
            client.BasicWage = SafeDecryptDecimal(client.BasicWage);
            client.HousingAllowance = SafeDecryptDecimal(client.HousingAllowance);
            client.OtherAllowance = SafeDecryptDecimal(client.OtherAllowance);

            // Decrypt Gold service fields (strings - dates and activity code)
            client.DateOfJoining = SafeDecryptString(client.DateOfJoining);
            client.SalaryStartingDate = SafeDecryptString(client.SalaryStartingDate);
            client.EstablishmentActivity = SafeDecryptString(client.EstablishmentActivity);

            // Decrypt Government fields (for decimal conversion in mapping)
            client.BasicSalary = SafeDecryptDecimal(client.BasicSalary);
            client.TotalAllownces = SafeDecryptDecimal(client.TotalAllownces);
            client.TotalDeductions = SafeDecryptDecimal(client.TotalDeductions);
            client.NetSalary = SafeDecryptDecimal(client.NetSalary);

            // PayMonth is a string (date format like "2025-11")
            client.PayMonth = SafeDecryptString(client.PayMonth);

            // AgencyEmploymentDate is a string (date format like "2024-11-01")
            client.AgencyEmploymentDate = SafeDecryptString(client.AgencyEmploymentDate);
        }
        private static bool IsBase64String(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length % 4 != 0)
                return false;

            try
            {
                Convert.FromBase64String(value);
                return true;
            }
            catch
            {
                return false;
            }
        }
        private static string NormalizeDecimalString(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "0";

            if (decimal.TryParse(
                value,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out var result))
            {

                return result.ToString(CultureInfo.InvariantCulture);
            }

            return "0";
        }

       
    }

}

