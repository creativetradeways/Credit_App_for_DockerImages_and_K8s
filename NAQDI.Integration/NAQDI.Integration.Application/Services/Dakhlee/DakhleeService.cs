using AutoMapper;
using Credit.Shared.Helpers;
using CREDIT.Integration.Application.Mapper;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.Input;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Providers;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Integration.Core.Entities.Logging;
using CREDIT.Integration.Core.Enum;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.Inegration;
using CREDIT.Integration.Core.Repositories.Base;
using CREDIT.Integration.Core.Resources;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Infrastructure.Integration.Elm;
using CREDIT.Integration.Infrastructure.Service;
using Elasticsearch.Net;
using MediatR;
using Nest;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Mozilla;
using Org.BouncyCastle.Asn1.Ocsp;
using Refit;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security;
using System.Threading.Tasks;

namespace CREDIT.Integration.Application.Services.Dakhlee
{
    public class DakhleeService : IDakhleeService
    {
        private readonly IDakhleeWebClient _dakhleeWebClient;
        public readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUtilities _utilities;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public DakhleeService(
             IDakhleeWebClient dakhleeWebClient,
             IMediator mediator,
             IUnitOfWork unitOfWork,
             IUtilities utilities,
             GlobalInfo globalInfo,
            AppSettingsConfiguration settings)
        {
            _dakhleeWebClient = dakhleeWebClient;
            _unitOfWork = unitOfWork;
            _utilities = utilities;
            _mediator = mediator;
            _globalInfo = globalInfo;
            _settings = settings;
        }

        string[] SaudiIds = new string[8] { "1042803880", "1048801607", "1012024426", "1027987997", "1089985897", "1033038504", "1061351066", "1054251069" };
        string[] NonSaudiIds = new string[6] { "2041524055", "2340874508", "2055939975", "2156327419", "2198737088", "2122513605" };
        #region public
        public async Task<BaseOutput<DakhleeResponseModel>> GetClientDakhleeData(DakhleeInfoRequestModel request, CancellationToken token)
        {
            DakhleeIntegration log = CreateDakhleeIntegrationLog(request);
            var output = new BaseOutput<DakhleeResponseModel>();
            try
            {

                var dakhleeClient = await _unitOfWork.DakhleeClient.GetDakhleeClient(request.ClientId, token);
                if (dakhleeClient == null)
                {
                    log.Request = JsonConvert.SerializeObject(request);
                    DakhleeResponseModel result = await _dakhleeWebClient.GetClientDakhleeData(request, token);
                    if (result == null)
                    {
                        SetOutputAndLogError(log, output, "NotFound",
                            BaseOutput<DakhleeResponseModel>.ErrorCodes.NotFound);
                        SaveDakhleeIntegrationLog(log, token);
                        return output;
                    }

                    dakhleeClient = MapperObject.Mapper.Map<DakhleeClient>(result);
                    await SaveDakhleeClient(dakhleeClient, token);

                    // Decrypt values before mapping to DakhleeResponseModel (which expects decimals)
                    DecryptDakhleeClientForMapping(dakhleeClient);
                    output.Result = MapperObject.Mapper.Map<DakhleeResponseModel>(dakhleeClient);

                    log.Response = JsonConvert.SerializeObject(result);
                    SaveDakhleeIntegrationLog(log, token);
                    output.ErrorCode = BaseOutput<DakhleeResponseModel>.ErrorCodes.Success;
                    output.ErrorDescription = "Success";
                    return output;
                }
                #region commented decryption
                //dakhleeClient.BasicWage= dakhleeClient.BasicWage!="0"?AESEncryption.Decrypt(dakhleeClient.BasicWage,_settings.Settings.SecurityManager):"0";
                //dakhleeClient.HousingAllowance = dakhleeClient.HousingAllowance!="0"?AESEncryption.Decrypt(dakhleeClient.HousingAllowance, _settings.Settings.SecurityManager):"0";
                //dakhleeClient.OtherAllowance = dakhleeClient.OtherAllowance!="0"?AESEncryption.Decrypt(dakhleeClient.OtherAllowance, _settings.Settings.SecurityManager):"0";
                //dakhleeClient.AgencyCode = AESEncryption.Decrypt(dakhleeClient.AgencyCode, _settings.Settings.SecurityManager);
                //dakhleeClient.AgencyName = AESEncryption.Decrypt(dakhleeClient.AgencyName, _settings.Settings.SecurityManager);
                //dakhleeClient.AccountNumber = AESEncryption.Decrypt(dakhleeClient.AccountNumber, _settings.Settings.SecurityManager);
                //dakhleeClient.BankCode = AESEncryption.Decrypt(dakhleeClient.BankCode, _settings.Settings.SecurityManager);
                //dakhleeClient.BankName = AESEncryption.Decrypt(dakhleeClient.BankName, _settings.Settings.SecurityManager);
                //dakhleeClient.EmployeeJobNumber = AESEncryption.Decrypt(dakhleeClient.EmployeeJobNumber, _settings.Settings.SecurityManager);
                //dakhleeClient.EmployeeJobTitle = AESEncryption.Decrypt(dakhleeClient.EmployeeJobTitle, _settings.Settings.SecurityManager);
                //dakhleeClient.PayMonth = dakhleeClient.PayMonth!="0"?AESEncryption.Decrypt(dakhleeClient.PayMonth, _settings.Settings.SecurityManager):"0";
                //dakhleeClient.BasicSalary = dakhleeClient.BasicSalary!="0"?AESEncryption.Decrypt(dakhleeClient.BasicSalary, _settings.Settings.SecurityManager):"0";
                //dakhleeClient.TotalAllownces = dakhleeClient.TotalAllownces!="0"?AESEncryption.Decrypt(dakhleeClient.TotalAllownces, _settings.Settings.SecurityManager):"0";
                //dakhleeClient.TotalDeductions = dakhleeClient.TotalDeductions != "0" ? AESEncryption.Decrypt(dakhleeClient.TotalDeductions, _settings.Settings.SecurityManager):"0";
                //dakhleeClient.NetSalary = dakhleeClient.NetSalary!="0"?AESEncryption.Decrypt(dakhleeClient.NetSalary, _settings.Settings.SecurityManager):"0";
                //dakhleeClient.AgencyEmploymentDate = AESEncryption.Decrypt(dakhleeClient.AgencyEmploymentDate, _settings.Settings.SecurityManager);
                #endregion
                // Decrypt values before mapping to DakhleeResponseModel (which expects decimals)
                DecryptDakhleeClientForMapping(dakhleeClient);

                output.Result = MapperObject.Mapper.Map<DakhleeResponseModel>(dakhleeClient);
                SetOutputAndLogError(log, output, "Success",
                    BaseOutput<DakhleeResponseModel>.ErrorCodes.Success);
                SaveDakhleeIntegrationLog(log, token);
                return output;
            }
            catch (Exception ex)
            {
                SetOutputAndLogError(log, output, ex.ToString(),
                    BaseOutput<DakhleeResponseModel>.ErrorCodes.ServerException);
                SaveDakhleeIntegrationLog(log, token);
                Serilog.Log.Error(ex, ex.ToString());

                return output;
            }
        }

        //public async Task<BaseOutput<DakhleeResponseModel>> GetClientDakhleeCachedData(DakhleeInputDTO request, CancellationToken token)
        //{
        //    var output = new BaseOutput<DakhleeResponseModel>();
        //    var dakhleeClient = await _unitOfWork.DakhleeClient.GetDakhleeClient(request.Nin, token);
        //    if (dakhleeClient == null)
        //    {
        //        output.ErrorCode = BaseOutput<DakhleeResponseModel>.ErrorCodes.NotFound;
        //        output.ErrorDescription = "NotFound";
        //        return output;
        //    }

        //    output.Result = Mapper.MapperObject.Mapper.Map<DakhleeResponseModel>(dakhleeClient);
        //    output.ErrorCode = BaseOutput<DakhleeResponseModel>.ErrorCodes.Success;
        //    output.ErrorDescription = "Success";
        //    return output;
        //}

        public async Task<BaseOutput<DakhleeClient>> GetDakhlee(DakhleeInputDTO model, CancellationToken token)
        {
            var log = CreateDakhleeLog(model.Nin, model.UserId, "DakhleeGosi");
            var output = new BaseOutput<DakhleeClient>();

            DakhleeErrorOutPutDTO dakhleeError = new DakhleeErrorOutPutDTO();

            var dakhleedata = await _unitOfWork.DakhleeClient.GetDakhleeClient(model.Nin, token);
            if (dakhleedata != null && !DakhleeDataIsExpired(dakhleedata))
            {
                output.ErrorCode = BaseOutput<DakhleeClient>.ErrorCodes.Success;
                output.Result = dakhleedata;
                return output;
            }

            Random random = new Random();
            int index = random.Next(0, SaudiIds.Length);
            string id = SaudiIds[index];

            model.BirthDate = model.BirthDate;
            // model.Nin = id;

            var jsondmodel = JsonConvert.SerializeObject(model);
            log.Request = jsondmodel;
            var timeBeforecall = DateTime.Now;

            DakhleeGosiOutPutDTO gosiResponse = null;
            DakhleeGovernmentOutPutDTO govResponse = null;
            if (!model.IsGovernment)
                gosiResponse = await _dakhleeWebClient.DakhleGosi(model, token);
            else
            {

                model.BirthDate = DateFormatterforAPIs(model.Nin, model.BirthDate);
                govResponse = await _dakhleeWebClient.DakhleGovernment(model, token);
            }

            //var stringresponse = await response.Content.ReadAsStringAsync(token);
            log.ServiceResponseTimeInSeconds = (DateTime.Now - timeBeforecall).ToString();
            //log.Response = model.IsGovernment? JsonConvert.SerializeObject(govResponse) :
            //    JsonConvert.SerializeObject(gosiResponse);

            var dakhleeClient = new DakhleeClient();

            if (
                (!model.IsGovernment && (gosiResponse?.employmentStatusInfo == null ||
                gosiResponse.employmentStatusInfo?.Count < 1)) ||
                (model.IsGovernment && (govResponse?.data == null ||
                govResponse.data?.Count < 1)))
            {
                output.Result = null;
                output.ErrorCode = BaseOutput<DakhleeClient>.ErrorCodes.Failed;
                log.ErrorCode = dakhleeError.errorCode;
                log.ErrorDescription = dakhleeError.errorMessage;
                SaveDakhleeIntegrationLog(log, token);

                //if (output?.ErrorCode != BaseOutput<DakhleeClient>.ErrorCodes.Success)
                throw new AppException(ExceptionEnum.DakhleeDataNotFound);
            }

            if (!model.IsGovernment)
            {

                foreach (var item in gosiResponse.employmentStatusInfo)
                {
                    SetGosiDakhleeClientData(model, dakhleeClient, item, _settings.Settings.SecurityManager);
                }
            }
            else if (model.IsGovernment)
            {
                foreach (var item in govResponse.data)
                {
                    SetDakhleeClientWithGovernmentData(model, dakhleeClient, item, _settings.Settings.SecurityManager);
                }
            }

            await SaveDakhleeClient(dakhleeClient, token);
            output.Result = dakhleeClient;
            output.ErrorCode = BaseOutput<DakhleeClient>.ErrorCodes.Success;
            log.ErrorCode = "success";

            SaveDakhleeIntegrationLog(log, token);
            output.Result = dakhleeClient;

            return output;


            //var joinDate = JoinDateAccepted(dakhleeoutput.Result, token);
            //if (!joinDate.accepted)
            //{
            //    string msg = ResourcesHepler.GetMessage(ExceptionEnum.JoinDateNotAccepted.ToString()).
            //        Replace("{0}", _globalInfo.UserName).
            //        Replace("{1}", joinDate.months.ToString());
            //    throw new AppException(msg);
            //}
        }

        public async Task<DakhleeClient> GetDakhleeClientByNin(string ClientId, CancellationToken token)
        {
            var dakhleeClient = await _unitOfWork.DakhleeClient.GetDakhleeClient(ClientId, token);
            return dakhleeClient;
        }

        public async Task<List<DakhleeClient>> GetAllDakhleeData(string ClientId, CancellationToken token)
        {
            var dakhleeClient = await _unitOfWork.DakhleeClient.GetAllDakhleeData(ClientId, token);
            return dakhleeClient;
        }
        //public (bool accepted, int months) JoinDateAccepted(DakhleeClient dakhleeClient, CancellationToken token)
        //{
        //    if (dakhleeClient == null || string.IsNullOrEmpty(dakhleeClient.ClientId))
        //        return (true, 0);

        //    if (dakhleeClient.IsGoverment && _globalInfo.IsSaudi(dakhleeClient.ClientId))
        //        return (
        //            DateTime.Now.Subtract(DateTime.ParseExact(dakhleeClient.AgencyEmploymentDate, "yyyy-MM-dd", CultureInfo.InvariantCulture)).Days > _settings.DakhleeSettings.JoinDateMinMonthsCitizen * 30,
        //            _settings.DakhleeSettings.JoinDateMinMonthsCitizen);

        //    else if (dakhleeClient.IsGoverment && _globalInfo.IsNonSaudi(dakhleeClient.ClientId))
        //        return (
        //            DateTime.Now.Subtract(DateTime.ParseExact(dakhleeClient.AgencyEmploymentDate, "yyyy-MM-dd", CultureInfo.InvariantCulture)).Days > _settings.DakhleeSettings.JoinDateMinMonthsIqama * 30,
        //            _settings.DakhleeSettings.JoinDateMinMonthsIqama);


        //    else if (!dakhleeClient.IsGoverment && _globalInfo.IsSaudi(dakhleeClient.ClientId))
        //        return (
        //            Convert.ToInt32(dakhleeClient.WorkingMonths) > _settings.DakhleeSettings.JoinDateMinMonthsCitizen,
        //            _settings.DakhleeSettings.JoinDateMinMonthsCitizen);

        //    else if (!dakhleeClient.IsGoverment && _globalInfo.IsNonSaudi(dakhleeClient.ClientId))
        //        return (
        //            Convert.ToInt32(dakhleeClient.WorkingMonths) > _settings.DakhleeSettings.JoinDateMinMonthsIqama,
        //            _settings.DakhleeSettings.JoinDateMinMonthsIqama);

        //    else
        //        return (false, 0);
        //}

        #endregion

        #region private



        private static string DateFormatterforAPIs(string Nin, string DOB)
        {
            try
            {
                bool success = DateTime.TryParseExact(DOB, "dd-MM-yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var date);

                if (!success)
                    return null;

                if (!Nin.StartsWith('2'))
                {
                    var hijriCalendar = new HijriCalendar();

                    int year = hijriCalendar.GetYear(date);
                    int month = hijriCalendar.GetMonth(date);
                    int day = hijriCalendar.GetDayOfMonth(date);

                    return $"{year:D4}-{month:D2}-{day:D2}";
                }

                // Gregorian case
                return date.ToString("yyyy-MM-dd");
            }
            catch (Exception)
            {
                Serilog.Log.Error("DateFormatterforYakeenAPIs Error with Nin: {Nin} and DOB: {DOB}", Nin, DOB);
                return null;
            }
        }



        private static void SetGosiDakhleeClientData(DakhleeInputDTO model, DakhleeClient dakhleeClient, EmploymentStatusInfo item, string securityManager)
        {
            if (item.employmentStatus != "نشيط")
                return;

            dakhleeClient.IsActive = true;
            dakhleeClient.ClientId = model.Nin;
            dakhleeClient.IsGoverment = false;



            //dakhleeClient.BasicWage += item.basicWage;
            //dakhleeClient.HousingAllowance += item.housingAllowance;
            //dakhleeClient.OtherAllowance += item.otherAllowance;



            dakhleeClient.BasicWage = AESEncryption.Encrypt(AddToStringDecimal(dakhleeClient.BasicWage, item.basicWage), securityManager);
            dakhleeClient.HousingAllowance = AESEncryption.Encrypt(AddToStringDecimal(dakhleeClient.HousingAllowance, item.housingAllowance), securityManager);
            dakhleeClient.OtherAllowance = AESEncryption.Encrypt(AddToStringDecimal(dakhleeClient.OtherAllowance, item.otherAllowance), securityManager);

            // dateOfJoining - Format: "01/07/2013" (dd/MM/yyyy) or can be "NA"
            if (!string.IsNullOrWhiteSpace(item.dateOfJoining) && item.dateOfJoining != "NA")
            {
                dakhleeClient.DateOfJoining = AESEncryption.Encrypt(item.dateOfJoining, securityManager);
            }

            // salaryStartingDate - Format: "01/01/2021" or "NA"
            if (!string.IsNullOrWhiteSpace(item.salaryStartingDate) && item.salaryStartingDate != "NA")
            {
                dakhleeClient.SalaryStartingDate = AESEncryption.Encrypt(item.salaryStartingDate, securityManager);
            }

            // establishmentActivity - Activity code/description or "NA"
            if (!string.IsNullOrWhiteSpace(item.establishmentActivity) && item.establishmentActivity != "NA")
            {
                dakhleeClient.EstablishmentActivity = AESEncryption.Encrypt(item.establishmentActivity, securityManager);
            }

            // Use dateOfJoining for more accurate working months calculation if available
            bool shouldUpdateWorkingMonths = false;
            if (!string.IsNullOrWhiteSpace(item.dateOfJoining) && item.dateOfJoining != "NA")
            {
                try
                {
                    // Parse dateOfJoining (dd/MM/yyyy format)
                    var joinDate = DateTime.ParseExact(item.dateOfJoining, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    var monthsSinceJoining = (DateTime.Now.Year - joinDate.Year) * 12 + (DateTime.Now.Month - joinDate.Month);

                    // Compare with existing working months
                    int existingMonths = 0;
                    if (!string.IsNullOrEmpty(dakhleeClient.WorkingMonths) && int.TryParse(dakhleeClient.WorkingMonths, out existingMonths))
                    {
                        if (monthsSinceJoining > existingMonths)
                        {
                            dakhleeClient.WorkingMonths = monthsSinceJoining.ToString();
                            shouldUpdateWorkingMonths = true;
                        }
                    }
                    else
                    {
                        dakhleeClient.WorkingMonths = monthsSinceJoining.ToString();
                        shouldUpdateWorkingMonths = true;
                    }
                }
                catch (Exception ex)
                {
                    Serilog.Log.Warning(ex, "Failed to parse dateOfJoining: {DateOfJoining}, falling back to workingMonths", item.dateOfJoining);
                    // Fall back to workingMonths if date parsing fails
                    if (Convert.ToInt32(dakhleeClient.WorkingMonths ?? "0") < Convert.ToInt32(item.workingMonths ?? "0"))
                    {
                        dakhleeClient.WorkingMonths = item.workingMonths;
                        shouldUpdateWorkingMonths = true;
                    }
                }
            }
            else
            {
                // Fall back to workingMonths if dateOfJoining is not available
                if (Convert.ToInt32(dakhleeClient.WorkingMonths ?? "0") < Convert.ToInt32(item.workingMonths ?? "0"))
                {
                    dakhleeClient.WorkingMonths = item.workingMonths;
                    shouldUpdateWorkingMonths = true;
                }
            }

            // Update employer name when we update working months (take oldest job)
            if (shouldUpdateWorkingMonths)
            {
                dakhleeClient.EmployeeNameAr = item.employerName;
                dakhleeClient.EmployerName = item.employerName;
            }

            dakhleeClient.CreateUser = model.UserId;
            dakhleeClient.CreateDate = DateTime.Now;
        }
        private static void SetDakhleeClientWithGovernmentData(DakhleeInputDTO model, DakhleeClient dakhleeClient, Datum item, string securityManager)
        {

            dakhleeClient.IsActive = true;
            dakhleeClient.ClientId = model.Nin;
            dakhleeClient.IsGoverment = true;

            dakhleeClient.EmployeeNameAr = item.personalInfo.employeeNameAr;
            dakhleeClient.EmployeeNameEn = item.personalInfo.employeeNameEn;

            dakhleeClient.AgencyCode = AESEncryption.Encrypt(item.employerInfo.agencyCode, securityManager);
            dakhleeClient.AgencyName = AESEncryption.Encrypt(item.employerInfo.agencyName, securityManager);

            dakhleeClient.AccountNumber = AESEncryption.Encrypt(item.bankInfo.accountNumber, securityManager);
            dakhleeClient.BankCode = AESEncryption.Encrypt(item.bankInfo.bankCode, securityManager);
            dakhleeClient.BankName = AESEncryption.Encrypt(item.bankInfo.bankName, securityManager);

            dakhleeClient.EmployeeJobNumber = AESEncryption.Encrypt(item.employmentInfo.employeeJobNumber, securityManager);
            dakhleeClient.EmployeeJobTitle = AESEncryption.Encrypt(item.employmentInfo.employeeJobTitle, securityManager);
            dakhleeClient.AgencyEmploymentDate = AESEncryption.Encrypt(item.employmentInfo.agencyEmploymentDate, securityManager);

            dakhleeClient.PayMonth = AESEncryption.Encrypt(item.payslipInfo.payMonth, securityManager);
            dakhleeClient.BasicSalary = AESEncryption.Encrypt(item.payslipInfo.basicSalary.ToString(), securityManager);
            dakhleeClient.TotalAllownces = AESEncryption.Encrypt(item.payslipInfo.totalAllownces.ToString(), securityManager);
            dakhleeClient.TotalDeductions = AESEncryption.Encrypt(item.payslipInfo.totalDeductions.ToString(), securityManager);
            dakhleeClient.NetSalary = AESEncryption.Encrypt(item.payslipInfo.netSalary.ToString(), securityManager);


            dakhleeClient.CreateUser = model.UserId;
            dakhleeClient.CreateDate = DateTime.Now;
        }
        private DakhleeIntegration CreateDakhleeLog(string ClientId, string UserId, string MethodName)
        {
            var log = new DakhleeIntegration
            {
                ServerIP = _utilities.GetServerIP(),
                //Channel = request.Channel,
                ClientId = ClientId,
                CreateDate = DateTime.Now,
                Method = MethodName,
                UserAgent = _utilities.GetUserAgent(),
                CreateUser = UserId,
                UserIP = _utilities.GetUserIP()
            };
            return log;
        }
        private async Task SaveDakhleeClient(DakhleeClient dakhleeClient, CancellationToken token)
        {
            try
            {
                await _unitOfWork.DakhleeClient.AddAsync(dakhleeClient, token);
                await _unitOfWork.CompleteAsync(token);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.ToString());
            }
        }
        private void SaveDakhleeIntegrationLog(DakhleeIntegration log, CancellationToken token)
        {

            var logEvent = new IntegrationLogEvent
            {
                Log = log
            };
            _mediator.Publish(logEvent, token);

            //await _unitOfWorkLog.DakhleeIntegration.AddAsync(log, token);
            //await _unitOfWorkLog.CompleteAsync(token);
        }
        private static void SetOutputAndLogError(DakhleeIntegration log, BaseOutput<DakhleeResponseModel> output,
            string errorDescription, BaseOutput<DakhleeResponseModel>.ErrorCodes errorCode)
        {
            output.ErrorCode = errorCode;
            output.ErrorDescription = errorDescription;
            log.ErrorCode = output.ErrorCode.ToString();
            log.ErrorDescription = output.ErrorDescription;
        }
        private DakhleeIntegration CreateDakhleeIntegrationLog(DakhleeInfoRequestModel request)
        {
            DakhleeIntegration log = new DakhleeIntegration()
            {
                // Channel = request.Channel.ToString(),
                // CreateUser = request.UserId,
                CreateDate = DateTime.Now,
                Method = "GetClientDakhleeData",
                ClientId = request.ClientId,
                UserAgent = _utilities.GetUserAgent(),
                ServerIP = _utilities.GetServerIP(),
                UserIP = _utilities.GetUserIP()
            };
            return log;
        }
        private bool DakhleeDataIsExpired(DakhleeClient dakhleedata)
        {
            return (DateTime.Now - dakhleedata.CreateDate).TotalDays > _settings.DakhleeSettings.DakhleeDataNumberOfDaysToInvalidate;
        }


        private static string AddToStringDecimal(string existingValue, decimal valueToAdd)
        {
            decimal current = 0m;
            if (!string.IsNullOrEmpty(existingValue))
                decimal.TryParse(existingValue, NumberStyles.Any, CultureInfo.InvariantCulture, out current);

            return (current + valueToAdd).ToString(CultureInfo.InvariantCulture);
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

        /// <summary>
        /// Normalizes a decimal string to ensure proper format for AutoMapper conversion.
        /// Preserves decimal places for calculations (e.g., "1500.6" stays "1500.6", "1500.0" becomes "1500").
        /// </summary>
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

        public decimal SafeParseDecimalFromEncryptedString(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value == "0")
                return 0m;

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

            decryptedValue = decryptedValue?.Trim();
            if (string.IsNullOrWhiteSpace(decryptedValue) || decryptedValue == "0")
                return 0m;

            if (decimal.TryParse(decryptedValue, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
                return result;

            // Try parsing with current culture as fallback
            if (decimal.TryParse(decryptedValue, NumberStyles.Any, CultureInfo.CurrentCulture, out result))
                return result;

            // Remove common formatting characters and try again
            string cleanedValue = decryptedValue
                .Replace(",", "")
                .Replace(" ", "")
                .Replace("SAR", "", StringComparison.OrdinalIgnoreCase)
                .Replace("ر.س", "")
                .Trim();

            if (!string.IsNullOrWhiteSpace(cleanedValue) && cleanedValue != "0")
            {
                if (decimal.TryParse(cleanedValue, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
                    return result;

                if (decimal.TryParse(cleanedValue, NumberStyles.Any, CultureInfo.CurrentCulture, out result))
                    return result;
            }

            return 0m;
        }
        #endregion
    }
}
