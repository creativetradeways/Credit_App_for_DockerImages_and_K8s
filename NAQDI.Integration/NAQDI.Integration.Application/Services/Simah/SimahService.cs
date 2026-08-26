using MediatR;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Simah.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Simah.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Integration.Core.Entities.Logging;
using CREDIT.Integration.Core.Enum;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.Inegration;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Infrastructure.Helpers;
using CREDIT.Integration.Infrastructure.Service;
using Newtonsoft.Json;
using System.Globalization;
using System.Text.RegularExpressions;

namespace CREDIT.Integration.Application.Services.Simah
{
    public class SimahService : ISimahService
    {
        private readonly ISimahWebClient _simahWebClient;
        public readonly IMediator _mediator;
        private readonly IUtilities _utilities;
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IYakeenService _yakeenService;
        private readonly AppSettingsConfiguration _settings;
        public SimahService(
            ISimahWebClient simahWebClient,
            IUnitOfWork unitOfWork,
           IMediator mediator,
            IUtilities utilities,
            GlobalInfo _globalInfo,
            IYakeenService yakeenService,
            AppSettingsConfiguration settings)
        {
            _simahWebClient = simahWebClient;
            _mediator = mediator;
            _utilities = utilities;
            _unitOfWork = unitOfWork;
            this._globalInfo = _globalInfo;
            _yakeenService = yakeenService;
            _settings = settings;
        }

        public async Task<BaseOutput<SimahClient>> GetClientSimahReport(SimahInputDTO input, CancellationToken t)
        {
            var output = new BaseOutput<SimahClient>();
            SimahIntegration log = CreateSimahIntegrationLog(input, t);
            try
            {
                SimahRequestInputDTO request = CreateSimahRequestInputDTO(input, t);

                var simahEntity = await _unitOfWork.SimahClient.GetClientSimahReportByClientIdAsync(input.ClientId, t);
                if (simahEntity is null || SimahDataIsExpired(simahEntity, t))
                {
                    output.Result = await DoTheProcessOfSimahClientIsNull(input, output, log, request, t);
                    return output;
                }

                output.Result = simahEntity;
                output.ErrorCode = BaseOutput<SimahClient>.ErrorCodes.Success;
                return output;
            }
            catch (Exception ex)
            {
                log.ErrorDescription = ex.ToString();
                log.ErrorCode = "failure exception";
                output.Result = null;
                output.ErrorCode = BaseOutput<SimahClient>.ErrorCodes.ServerException;
                Serilog.Log.Error(ex, ex.ToString());

            }
            return output;
        }

        //public async Task<SimahClient> GetClientSimahObject(SimahInputDTO input, CancellationToken t)
        //{
        //    SimahClient output = new();
        //    var simahOutput = new BaseOutput<SimahClient>();

        //    SimahIntegration log = CreateSimahIntegrationLog(input, t);
        //    try
        //    {
        //        SimahRequestInputDTO request = CreateSimahRequestInputDTO(input, t);

        //        var simahcliententity = await _unitOfWork.SimahClient.GetClientSimahReportByClientIdAsync(input.ClientId, t);
        //        if (simahcliententity is null)
        //        {
        //            output = await DoTheProcessOfSimahClientIsNull(input, simahOutput, log, request, t);
        //            //return output;
        //        }
        //        else if (simahcliententity is not null && SimahDataIsExpired(simahcliententity, t))
        //        {
        //            output = await DoTheProcessOfSimahClientIsNull(input, simahOutput, log, request, t);
        //            //return output;
        //        }
        //        else
        //            output = JsonConvert.DeserializeObject<SimahResponseOutPutDTO>(simahcliententity.ClientReport);

        //        simahOutput.Result = simahcliententity;
        //        simahOutput.ErrorCode = BaseOutput<SimahClient>.ErrorCodes.Success;
        //    }
        //    catch (Exception ex)
        //    {
        //        log.ErrorDescription = ex.ToString();
        //        log.ErrorCode = "failure exception";
        //        simahOutput.Result = null;
        //        simahOutput.ErrorCode = BaseOutput<SimahClient>.ErrorCodes.ServerException;
        //        Serilog.Log.Error(ex, ex.ToString());

        //    }
        //    return output;
        //}
        public Task<List<SimahClient>> GetAllClientSimahReportsFromDB(string ClientId, CancellationToken t)
        {
            return _unitOfWork.SimahClient.GetAllClientSimahReportsByClientIdAsync(ClientId, t);
        }
        public async Task<SimahClient> GetClientSimahReportById(int Id, CancellationToken t)
        {
            return await _unitOfWork.SimahClient.GetByIdAsync(Id, t);
        }

        #region private

        private async Task<SimahClient> DoTheProcessOfSimahClientIsNull(
            SimahInputDTO input,
            BaseOutput<SimahClient> simahOutput,
            SimahIntegration log,
            SimahRequestInputDTO request,
            CancellationToken t)
        {
            SimahResponseOutPutDTO output = new SimahResponseOutPutDTO();
            var yakeenclient = await _yakeenService.SaudiOrNonSaudiByNin(input.ClientId, input.ClientDOB, t);
            await SetDataOfSimahRequestInputDTO(input, request, yakeenclient, t);

            var jsondmodel = JsonConvert.SerializeObject(request);
            log.Request = jsondmodel;

            var response = await _simahWebClient.SimahReport(request, "en", t);
            var stringresponse = await response.Content.ReadAsStringAsync(t);

            log.Response = stringresponse;
            SimahClient simahClient = new();
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                if (string.IsNullOrWhiteSpace(stringresponse))
                {
                    log.ErrorCode = "Simah Failed - Empty response";
                    log.ErrorDescription = "Received empty response from Simah API";
                    simahOutput.Result = null;
                    simahOutput.ErrorCode = BaseOutput<SimahClient>.ErrorCodes.Failed;
                    await SaveSimahIntegration(log, t);
                    return simahClient;
                }

                try
                {
                    output = JsonConvert.DeserializeObject<SimahResponseOutPutDTO>(stringresponse);
                }
                catch (JsonException ex)
                {
                    log.ErrorCode = "Simah Failed - JSON deserialization error";
                    log.ErrorDescription = $"Failed to parse response: {ex.Message}";
                    simahOutput.Result = null;
                    simahOutput.ErrorCode = BaseOutput<SimahClient>.ErrorCodes.Failed;
                    await SaveSimahIntegration(log, t);
                    return simahClient;
                }

                if (output != null && output.IsSuccess)
                {
                    simahClient = CollectSimahReportData(output);

                    // Determine IsGovernment from Simah employer data
                    simahClient.IsGovernment = DetermineIsGovernmentFromSimahResponse(output);

                    simahClient = await SaveSimahClient(simahClient, input, stringresponse, t);
                    simahOutput.Result = simahClient;
                    simahOutput.ErrorCode = BaseOutput<SimahClient>.ErrorCodes.Success;
                    log.ErrorCode = "Success";
                }
                else//success without data                
                    SetOutputAndLogError(simahOutput, log, t);
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(stringresponse))
                {
                    try
                    {
                        var simaherrors = JsonConvert.DeserializeObject<SimahErrorResponseOutPut>(stringresponse);
                        log.ErrorCode = simaherrors?.detail ?? "Simah Failed - Unknown error";
                        string stringsimaherrors = SetStringSimahErrors(simaherrors, t);
                        log.ErrorDescription = stringsimaherrors;
                    }
                    catch (JsonException)
                    {
   
                            log.ErrorCode = $"Simah Failed - Status: {response.StatusCode}";
                            log.ErrorDescription = $"Non-JSON error response: {stringresponse.Substring(0, Math.Min(200, stringresponse.Length))}";
                            await SaveSimahIntegration(log, t);
                    }
                    }
                
                else
                {
                    log.ErrorCode = $"Simah Failed - Status: {response.StatusCode}";
                    log.ErrorDescription = "Empty error response";
                }
                simahOutput.Result = null;
                simahOutput.ErrorCode = BaseOutput<SimahClient>.ErrorCodes.Failed;
            }
            await SaveSimahIntegration(log, t);
            return simahClient;
        }

        private static SimahClient CollectSimahReportData(SimahResponseOutPutDTO output)
        {
            List<string> lst_personalLoansCodes = new List<string>() { "PLN", "ADFL", "CDL", "DPLN", "DSTFM", "EDUF", "RPLN", "SLAN", "SME", "STFM", "TPLN", "MGLD", "PRL", "POD", "RSFM", "MFL", "PAF" };
            string buyNowPayLaterCode = "BNPL";
            List<string> lst_propertyLoansCodes = new List<string>() { "AMTG", "AQAR", "EMTG", "IMTG", "INPR", "MMTG", "MSKN", "MTG", "OMTG", "RMSKN", "RMTG", "SMTG", "TMTG" };
            List<string> lst_creditCardLoansCodes = new List<string>() { "CDC", "CHC", "CRC", "LCRC" };
            List<string> lst_autoLeaseLoansCodes = new List<string>() { "RSMEI", "RSMEL", "RVIN", "RVLS", "SMEI", "SMEL", "VEHE", "VESP", "VIN", "VLS", "VRA" };
            List<string> lst_insuranceCodes = new List<string>() { "IAC", "IEN", "ILB", "IMD", "IMR", "IMV", "IPR", "IPS", "VCLM", "HBIL" };
            List<string> lst_TelecomCodes = new List<string>() { "MBL", "LND", "NET" };
            List<string> lst_servicesCodes = new List<string>() { "ELCB", "PSER", "RCSR", "WAT", "RERA" };
            List<string> lst_checkCodes = new List<string>() { "CHCK" };
            List<string> lst_otherFinancialCodes = new List<string>() { "GFC", "UNFS", "TOD", "DSA" };

            SimahClient simahClient = new SimahClient();

            // Initialize accumulation variables OUTSIDE the loop to accumulate across ALL data items
            decimal PersonalLoan = 0, BuyNowPayLater = 0, PropertyLoan = 0, AutoleaseLoan = 0, CreditCardLoan = 0, TotalLiablilites = 0;
            decimal PersonalLoanOutstading = 0, PropertyLoanOutstading = 0, AutoleaseLoanOutstading = 0,
                CreditCardLoanOutstading = 0, InsuranceOutstading = 0, ServicesOutstading = 0,
                ChecksOutstading = 0, OtherFinancialOutstading = 0, TelecomOutstading = 0, TotalOutstanding = 0;

            // Variables for single-value fields (use last value or most recent)
            string lastScore = "0";
            DateTime? lastScoreDate = null;
            decimal? lastCurrentDelinquentBalance = null;
            string lastPaymentStatusSummariesJson = null;
            int? lastDelinquencyBucket1Count = null;
            int? lastDelinquencyBucket2Count = null;
            int? lastDelinquencyBucket3Count = null;
            int? lastDelinquencyBucket4PlusCount = null;
            decimal? lastWriteOffAmount = null;
            List<string> allPaymentStatusSummaries = new List<string>();

            // Variables for bounced cheques and court cases (accumulate across all data items)
            int totalReturnedChequesCount = 0;
            decimal totalBouncedChequesOutstandingBalance = 0;
            int totalCourtCasesCount = 0;
            decimal totalCourtCasesOutstandingBalance = 0;

            // Check if output.Data is null or empty
            if (output.Data == null || !output.Data.Any())
            {
                return simahClient; 
            }

            foreach (var data in output.Data)
            {
                // OLD CODE - Variables reset inside loop (causes overwrite bug)
                //decimal PersonalLoan = 0, BuyNowPayLater = 0, PropertyLoan = 0, AutoleaseLoan = 0, CreditCardLoan = 0, TotalLiablilites = 0;
                
                // Accumulate loans from ALL data items
                if (data.creditInstrumentDetails != null)
                {
                    foreach (var loan in data.creditInstrumentDetails.Where(x =>
                        x.ciStatus != null && (
                        x.ciStatus.creditInstrumentStatusCode == "A" ||
                        x.ciStatus.creditInstrumentStatusCode == "S")))
                    {
                        // OLD CODE - Direct assignment to simahClient (would overwrite)
                        //if (lst_personalLoansCodes.Contains(loan.ciProductTypeDesc.code))
                        //    simahClient.PersonalLoan += loan.ciInstallmentAmount;
                        //else if (loan.ciProductTypeDesc.code == buyNowPayLaterCode)
                        //    simahClient.BuyNowPayLater += loan.ciInstallmentAmount;
                        //else if (lst_propertyLoansCodes.Contains(loan.ciProductTypeDesc.code))
                        //    simahClient.PropertyLoan += loan.ciInstallmentAmount;
                        //else if (lst_autoLeaseLoansCodes.Contains(loan.ciProductTypeDesc.code))
                        //    simahClient.AutoleaseLoan += loan.ciInstallmentAmount;
                        //else if (lst_creditCardLoansCodes.Contains(loan.ciProductTypeDesc.code))
                        //    simahClient.CreditCardLoan += loan.ciLimit;
                        //simahClient.TotalLiablilites += loan.ciInstallmentAmount;

                        if (loan.ciProductTypeDesc != null && !string.IsNullOrEmpty(loan.ciProductTypeDesc.code))
                        {
                            if (lst_personalLoansCodes.Contains(loan.ciProductTypeDesc.code))
                                PersonalLoan += loan.ciInstallmentAmount;
                            else if (loan.ciProductTypeDesc.code == buyNowPayLaterCode)
                                BuyNowPayLater += loan.ciInstallmentAmount;
                            else if (lst_propertyLoansCodes.Contains(loan.ciProductTypeDesc.code))
                                PropertyLoan += loan.ciInstallmentAmount;
                            else if (lst_autoLeaseLoansCodes.Contains(loan.ciProductTypeDesc.code))
                                AutoleaseLoan += loan.ciInstallmentAmount;
                            else if (lst_creditCardLoansCodes.Contains(loan.ciProductTypeDesc.code))
                                CreditCardLoan += loan.ciLimit;
                            
                            TotalLiablilites += loan.ciInstallmentAmount;
                        }
                    }
                }

                // OLD CODE - Values assigned inside loop (overwrites previous values)
                //simahClient.PersonalLoan = PersonalLoan.ToString();
                //simahClient.BuyNowPayLater = BuyNowPayLater.ToString();
                //simahClient.PropertyLoan = PropertyLoan.ToString();
                //simahClient.AutoleaseLoan = AutoleaseLoan.ToString();
                //simahClient.CreditCardLoan = CreditCardLoan.ToString();
                //simahClient.TotalLiablilites = TotalLiablilites.ToString();

                // OLD CODE - CreditCardLoan calculation inside loop (would overwrite)
                //simahClient.CreditCardLoan = Convert.ToString(Convert.ToDecimal(simahClient.CreditCardLoan) * 0.05m);

                // OLD CODE - Variables reset inside loop (causes overwrite bug)
                //decimal PersonalLoanOutstading = 0, PropertyLoanOutstading = 0, AutoleaseLoanOutstading = 0,
                //    CreditCardLoanOutstading = 0, InsuranceOutstading = 0, ServicesOutstading = 0,
                //    ChecksOutstading = 0, OtherFinancialOutstading = 0, TelecomOutstading = 0, TotalOutstanding = 0;

                // Accumulate outstanding amounts from ALL data items
                if (data.primaryDefaults != null)
                {
                    foreach (var outstanding in data.primaryDefaults.Where(x =>
                        x.pDefaultStatuses != null && (
                        x.pDefaultStatuses.defaultStatusCode == "OS" ||
                        x.pDefaultStatuses.defaultStatusCode == "PP" ||
                        x.pDefaultStatuses.defaultStatusCode == "RG"))
                        )
                    {
                        if (outstanding.pDefOutstandingBalance <= 0)
                            continue;

                        if (outstanding.pDefProductTypeDesc != null && !string.IsNullOrEmpty(outstanding.pDefProductTypeDesc.code))
                        {
                            if (lst_personalLoansCodes.Contains(outstanding.pDefProductTypeDesc.code))
                                PersonalLoanOutstading += outstanding.pDefOutstandingBalance;
                            else if (lst_propertyLoansCodes.Contains(outstanding.pDefProductTypeDesc.code))
                                PropertyLoanOutstading += outstanding.pDefOutstandingBalance;
                            else if (lst_autoLeaseLoansCodes.Contains(outstanding.pDefProductTypeDesc.code))
                                AutoleaseLoanOutstading += outstanding.pDefOutstandingBalance;
                            else if (lst_creditCardLoansCodes.Contains(outstanding.pDefProductTypeDesc.code))
                                CreditCardLoanOutstading += outstanding.pDefOutstandingBalance;
                            else if (lst_insuranceCodes.Contains(outstanding.pDefProductTypeDesc.code))
                                InsuranceOutstading += outstanding.pDefOutstandingBalance;
                            else if (lst_TelecomCodes.Contains(outstanding.pDefProductTypeDesc.code))
                                TelecomOutstading += outstanding.pDefOutstandingBalance;
                            else if (lst_servicesCodes.Contains(outstanding.pDefProductTypeDesc.code))
                                ServicesOutstading += outstanding.pDefOutstandingBalance;
                            else if (lst_checkCodes.Contains(outstanding.pDefProductTypeDesc.code))
                                ChecksOutstading += outstanding.pDefOutstandingBalance;
                            else if (lst_otherFinancialCodes.Contains(outstanding.pDefProductTypeDesc.code))
                                OtherFinancialOutstading += outstanding.pDefOutstandingBalance;
                        }

                        TotalOutstanding += outstanding.pDefOutstandingBalance;
                    }
                }

                // OLD CODE - Values assigned inside loop (overwrites previous values)
                //simahClient.PersonalLoanOutstading = PersonalLoanOutstading.ToString();
                //simahClient.PropertyLoanOutstading = PropertyLoanOutstading.ToString();
                //simahClient.AutoleaseLoanOutstading = AutoleaseLoanOutstading.ToString();
                //simahClient.CreditCardLoanOutstading = CreditCardLoanOutstading.ToString();
                //simahClient.InsuranceOutstading = InsuranceOutstading.ToString();
                //simahClient.TelecomOutstading = TelecomOutstading.ToString();
                //simahClient.ServicesOutstading = ServicesOutstading.ToString();
                //simahClient.ChecksOutstading = ChecksOutstading.ToString();
                //simahClient.OtherFinancialOutstading = OtherFinancialOutstading.ToString();

                // Store single-value fields (use last/most recent value)
                if (data.score != null && data.score.Any())
                    lastScore = data.score.First().score.ToString();

                lastScoreDate = DateTime.Now;

                if (data.summaryInfo != null)
                {
                    lastCurrentDelinquentBalance = (decimal?)data.summaryInfo.summCurrentDelinquentBalance;
                }

                // Parse payment status summaries - accumulate from all data items
                if (data.creditInstrumentDetails != null && data.creditInstrumentDetails.Any())
                {
                    var totalInstruments = data.creditInstrumentDetails.Count;
                    var instrumentsWithSummary = data.creditInstrumentDetails.Count(ci => !string.IsNullOrWhiteSpace(ci.ciSummary));
                    Serilog.Log.Information("CollectSimahReportData: {TotalInstruments} credit instruments, {WithSummary} have ciSummary", totalInstruments, instrumentsWithSummary);

                    var paymentStatusSummaries = data.creditInstrumentDetails
                        .Where(ci => !string.IsNullOrWhiteSpace(ci.ciSummary))
                        .Select(ci => ci.ciSummary)
                        .ToList();

                    if (paymentStatusSummaries.Any())
                    {
                        allPaymentStatusSummaries.AddRange(paymentStatusSummaries);

                        var delinquencyBuckets = DelinquencyBucketParser.ParseDelinquencyBuckets(paymentStatusSummaries);
                        lastDelinquencyBucket1Count = (lastDelinquencyBucket1Count ?? 0) + delinquencyBuckets.Bucket1Count;
                        lastDelinquencyBucket2Count = (lastDelinquencyBucket2Count ?? 0) + delinquencyBuckets.Bucket2Count;
                        lastDelinquencyBucket3Count = (lastDelinquencyBucket3Count ?? 0) + delinquencyBuckets.Bucket3Count;
                        lastDelinquencyBucket4PlusCount = (lastDelinquencyBucket4PlusCount ?? 0) + delinquencyBuckets.Bucket4PlusCount;
                    }
                }

                // OLD CODE - Single values assigned inside loop (overwrites previous values)
                //simahClient.Score = data.score.First().score.ToString();
                //simahClient.ScoreDate = DateTime.Now;
                //if (data.summaryInfo != null)
                //{
                //    simahClient.CurrentDelinquentBalance = (decimal?)data.summaryInfo.summCurrentDelinquentBalance;
                //}
                //if (paymentStatusSummaries.Any())
                //{
                //    simahClient.PaymentStatusSummariesJson = JsonConvert.SerializeObject(paymentStatusSummaries);
                //    var delinquencyBuckets = DelinquencyBucketParser.ParseDelinquencyBuckets(paymentStatusSummaries);
                //    simahClient.DelinquencyBucket1Count = delinquencyBuckets.Bucket1Count;
                //    simahClient.DelinquencyBucket2Count = delinquencyBuckets.Bucket2Count;
                //    simahClient.DelinquencyBucket3Count = delinquencyBuckets.Bucket3Count;
                //    simahClient.DelinquencyBucket4PlusCount = delinquencyBuckets.Bucket4PlusCount;
                //}

                // Bounced Cheques (Returned Cheques) - accumulate from all data items
                if (data.bouncedCheques != null && data.bouncedCheques.Any())
                {
                    int returnedChequesCount = data.bouncedCheques
                        .Count(bc => bc.bcDefaultStatuses?.defaultStatusCode != "FS");
                    decimal bouncedChequesOutstandingBalance = (decimal)data.bouncedCheques
                        .Where(bc => bc.bcDefaultStatuses?.defaultStatusCode != "FS")
                        .Sum(bc => bc.bcOutstandingBalance);

                    totalReturnedChequesCount += returnedChequesCount;
                    totalBouncedChequesOutstandingBalance += bouncedChequesOutstandingBalance;
                }

                // Court Cases (Judgments) - accumulate from all data items
                if (data.judgements != null && data.judgements.Any())
                {
                    int courtCasesCount = data.judgements
                        .Count(j => j.statusCode == "NOTEX");
                    decimal courtCasesOutstandingBalance = (decimal)data.judgements
                        .Where(j => j.statusCode == "NOTEX")
                        .Sum(j => ParseDouble(j.outstandingBalance) ?? 0);

                    totalCourtCasesCount += courtCasesCount;
                    totalCourtCasesOutstandingBalance += courtCasesOutstandingBalance;
                }

                // Write-off Amount - accumulate from all data items
                if (data.primaryDefaults != null && data.primaryDefaults.Any())
                {
                    decimal writeOffForThisData = (decimal)data.primaryDefaults.Sum(pd => (double)pd.pDefOutstandingBalance);
                    lastWriteOffAmount = (lastWriteOffAmount ?? 0) + writeOffForThisData;
                }

                // OLD CODE - Write-off assigned inside loop (overwrites previous value)
                //if (data.primaryDefaults != null && data.primaryDefaults.Any())
                //{
                //    simahClient.WriteOffAmount = (decimal?)data.primaryDefaults
                //        .Sum(pd => (double)pd.pDefOutstandingBalance);
                //}
            }

            // Assign accumulated values ONCE after processing all data items
            simahClient.PersonalLoan = PersonalLoan.ToString();
            simahClient.BuyNowPayLater = BuyNowPayLater.ToString();
            simahClient.PropertyLoan = PropertyLoan.ToString();
            simahClient.AutoleaseLoan = AutoleaseLoan.ToString();
            
            // CreditCardLoan: Apply 5% calculation to accumulated limit
            simahClient.CreditCardLoan = Convert.ToString(Convert.ToDecimal(CreditCardLoan) * 0.05m);
            
            simahClient.TotalLiablilites = TotalLiablilites.ToString();

            simahClient.PersonalLoanOutstading = PersonalLoanOutstading.ToString();
            simahClient.PropertyLoanOutstading = PropertyLoanOutstading.ToString();
            simahClient.AutoleaseLoanOutstading = AutoleaseLoanOutstading.ToString();
            simahClient.CreditCardLoanOutstading = CreditCardLoanOutstading.ToString();
            simahClient.InsuranceOutstading = InsuranceOutstading.ToString();
            simahClient.TelecomOutstading = TelecomOutstading.ToString();
            simahClient.ServicesOutstading = ServicesOutstading.ToString();
            simahClient.ChecksOutstading = ChecksOutstading.ToString();
            simahClient.OtherFinancialOutstading = OtherFinancialOutstading.ToString();
            simahClient.TotalOutstanding = TotalOutstanding.ToString();

            // Assign single-value fields (use last/most recent)
            simahClient.Score = lastScore;
            simahClient.ScoreDate = lastScoreDate;
            simahClient.CurrentDelinquentBalance = lastCurrentDelinquentBalance;
            
            // Store combined payment status summaries as JSON
            if (allPaymentStatusSummaries.Any())
            {
                simahClient.PaymentStatusSummariesJson = JsonConvert.SerializeObject(allPaymentStatusSummaries);
            }
            
            simahClient.DelinquencyBucket1Count = lastDelinquencyBucket1Count;
            simahClient.DelinquencyBucket2Count = lastDelinquencyBucket2Count;
            simahClient.DelinquencyBucket3Count = lastDelinquencyBucket3Count;
            simahClient.DelinquencyBucket4PlusCount = lastDelinquencyBucket4PlusCount;
            simahClient.WriteOffAmount = lastWriteOffAmount;

            // Assign bounced cheques and court cases (accumulated from all data items)
            simahClient.ReturnedChequesCount = totalReturnedChequesCount > 0 ? totalReturnedChequesCount : (int?)null;
            simahClient.BouncedChequesOutstandingBalance = totalBouncedChequesOutstandingBalance > 0 ? totalBouncedChequesOutstandingBalance : (decimal?)null;
            simahClient.CourtCasesCount = totalCourtCasesCount > 0 ? totalCourtCasesCount : (int?)null;
            simahClient.CourtCasesOutstandingBalance = totalCourtCasesOutstandingBalance > 0 ? totalCourtCasesOutstandingBalance : (decimal?)null;

            return simahClient;
        }

        /// <summary>
        /// Helper method to parse string to double, returning null if parsing fails.
        /// Handles comma-separated numbers (e.g., "14,400.00").
        /// </summary>
        private static double? ParseDouble(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            // Remove commas and try parsing
            string cleanedValue = value?.Replace(",", "")?.Trim();
            
            if (string.IsNullOrWhiteSpace(cleanedValue))
                return null;

            if (double.TryParse(cleanedValue, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double result))
                return result;

            return null;
        }

        private static string SetStringSimahErrors(SimahErrorResponseOutPut simaherrors, CancellationToken t)
        {
            string stringsimaherrors = string.Empty;
            if (simaherrors?.errors?.errors.Count > 0)
            {
                foreach (var anerror in simaherrors?.errors?.errors)
                {
                    stringsimaherrors += anerror;
                    stringsimaherrors += ", ";
                }
            }

            return stringsimaherrors;
        }
        private static void SetOutputAndLogError(BaseOutput<SimahClient> output, SimahIntegration log, CancellationToken t)
        {
            output.Result = null;
            output.ErrorCode = BaseOutput<SimahClient>.ErrorCodes.IncompleteData;
            log.ErrorDescription = "Success, with empty data report";
        }
        private SimahIntegration CreateSimahIntegrationLog(SimahInputDTO input, CancellationToken t)
        {
            var log = new SimahIntegration
            {
                ServerIP = _utilities.GetServerIP(),
                //Channel = _globalInfo,
                ClientId = input.ClientId,
                CreateDate = DateTime.Now,
                Method = "SimahReport",
                UserAgent = _utilities.GetUserAgent(),
                CreateUser = input.UserId,
                UserIP = _utilities.GetUserIP()
            };
            return log;
        }
        private bool SimahDataIsExpired(SimahClient simahcliententity, CancellationToken t)
        {
            return (DateTime.Now - simahcliententity.CreateDate).TotalDays > _settings.SimahSettings.SimahExpiryData;
        }

        /// <summary>
        /// Determines if the client is a government employee based on Simah employer data.
        /// </summary>
        private static bool? DetermineIsGovernmentFromSimahResponse(SimahResponseOutPutDTO simahResponse)
        {
            if (simahResponse?.Data == null || simahResponse.Data.Count == 0)
                return null; // No data available, return null (will default to GOSI)

            foreach (var data in simahResponse.Data)
            {
                if (data.employers == null || data.employers.Count == 0)
                    continue;

                // Check for current employer (status code "C" or contains "C")
                var currentEmployers = data.employers.Where(e =>
                {
                    var statusCode = e.empStatusType?.employerStatusTypeCode?.Trim() ?? "";
                    return statusCode == "C" || statusCode.Contains("C");
                }).ToList();

                if (currentEmployers.Any())
                {
                    foreach (var employer in currentEmployers)
                    {
                        string employerName = employer.empEmployerNameDescEn?.ToLower() ?? "";
                        string occupation = employer.empOccupationDescEn?.ToLower() ?? "";

                        // Check if employer name or occupation contains "government"
                        if (employerName.Contains("government") || occupation.Contains("government employee"))
                        {
                            return true; // Government employee
                        }
                    }
                }
            }

            return false; // Has employer data but not government (default to GOSI)
        }
        private async Task SetDataOfSimahRequestInputDTO(SimahInputDTO input, SimahRequestInputDTO request, BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO> yakeenclient, CancellationToken t)
        {
            //request.productType = input.ProductType ?? 34; // Default was 34
            request.productType = 1; // Default to 1 for UAT testing
			request.amount = input.Amount.Value;
            
            // Always use English names from Yakeen API response
            request.applicants[0].demographicInfo.firstName = yakeenclient?.Result?.personBasicInfo?.firstNameT;
            request.applicants[0].demographicInfo.familyName = yakeenclient?.Result?.personBasicInfo?.familyNameT;
            
            // Convert dates to Simah required format (DD/MM/YYYY)
            bool isSaudi = _globalInfo.IsSaudi(input.ClientId);
            request.applicants[0].demographicInfo.idExpiryDate = ConvertDateToSimahFormat(
                yakeenclient?.Result?.personIdInfo?.idExpirationDate, 
                isHijri: false); // ID expiry is always Gregorian
            request.applicants[0].demographicInfo.isHijriDateOfBirth = isSaudi;
            request.applicants[0].demographicInfo.dateOfBirth = ConvertDateToSimahFormat(
                input.ClientDOB, 
                isHijri: isSaudi);
            
            request.applicants[0].demographicInfo.totalMonthlyIncome = input.TotalMonthlyIncome.Value;
            request.applicants[0].demographicInfo.isHijriIDExpiryDate = false; // Yakeen returns Gregorian dates (ISO format)
            request.applicants[0].demographicInfo.mobileNumber = NormalizeMobileNumberForSimah(_globalInfo.PhoneNumber);
            // Map nationality from Yakeen code to Simah couid using static dictionary (O(1) lookup)
            request.applicants[0].demographicInfo.nationality = GetSimahCouid(
                yakeenNationalityCode: yakeenclient?.Result?.personBasicInfo?.nationalityCode,
                isSaudi: _globalInfo.IsSaudi(input.ClientId));
            request.applicants[0].demographicInfo.maritalStatus = MapYakeenMaritalStatusToSimah(yakeenclient?.Result?.personBasicInfo?.maritalStatusCode);
            request.applicants[0].demographicInfo.gender = MapYakeenSexCodeToSimahGender(yakeenclient?.Result?.personBasicInfo?.sexCode);
            request.applicants[0].demographicInfo.applicantType = 1; // Always Primary (أساسي) 
            // Explicitly set consent flag: by reaching here, we confirm consumer approval is obtained
            request.accept = true;

            // Generate unique reference number using GetNewReferenceId() - 15 characters, ensures uniqueness
            request.referenceNumber = _utilities.GetNewReferenceId();
        }

        /// <summary>
        /// Normalizes a raw mobile number to Simah-required format.
        /// If contact type is Mobile, it must be 9 digits starting with 5 (5XXXXXXXX).
        /// </summary>
        private static string NormalizeMobileNumberForSimah(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return null;

            // Keep only digits
            var digits = new string(raw.Where(char.IsDigit).ToArray());

            // Handle 9665XXXXXXXX -> 5XXXXXXXX
            if (digits.StartsWith("9665") && digits.Length == 12)
            {
                digits = digits.Substring(3);
            }
            // Handle 05XXXXXXXX -> 5XXXXXXXX
            else if (digits.StartsWith("05") && digits.Length == 10)
            {
                digits = digits.Substring(1);
            }

            // At this point, for mobile, we expect 9 digits starting with 5
            if (digits.Length == 9 && digits.StartsWith("5"))
            {
                return digits;
            }

            // If format is unexpected, return as-is (or null) – we avoid throwing to not break flow
            return digits;
        }
        private async Task<SimahClient> SaveSimahClient(SimahClient simahClient, SimahInputDTO input, string stringresponse, CancellationToken t)
        {

            try
            {

                // Encryption Of Data  added here//
                simahClient.Score = AESEncryption.Encrypt(simahClient.Score, _settings.Settings.SecurityManager);
                simahClient.InsuranceOutstading = AESEncryption.Encrypt(simahClient.InsuranceOutstading, _settings.Settings.SecurityManager);
                simahClient.OtherFinancialOutstading = AESEncryption.Encrypt(simahClient.OtherFinancialOutstading, _settings.Settings.SecurityManager);
                simahClient.PersonalLoan = AESEncryption.Encrypt(simahClient.PersonalLoan, _settings.Settings.SecurityManager);
                simahClient.PersonalLoanOutstading = AESEncryption.Encrypt(simahClient.PersonalLoanOutstading, _settings.Settings.SecurityManager);
                simahClient.TotalOutstanding = AESEncryption.Encrypt(simahClient.TotalOutstanding, _settings.Settings.SecurityManager);
                simahClient.TotalLiablilites = AESEncryption.Encrypt(simahClient.TotalLiablilites, _settings.Settings.SecurityManager);
                simahClient.AutoleaseLoan = AESEncryption.Encrypt(simahClient.AutoleaseLoan, _settings.Settings.SecurityManager);
                simahClient.AutoleaseLoanOutstading = AESEncryption.Encrypt(simahClient.AutoleaseLoanOutstading, _settings.Settings.SecurityManager);
                simahClient.ChecksOutstading = AESEncryption.Encrypt(simahClient.ChecksOutstading, _settings.Settings.SecurityManager);
                simahClient.CreditCardLoan = AESEncryption.Encrypt(simahClient.CreditCardLoan, _settings.Settings.SecurityManager);
                simahClient.CreditCardLoanOutstading = AESEncryption.Encrypt(simahClient.CreditCardLoanOutstading, _settings.Settings.SecurityManager);
                simahClient.BuyNowPayLater = AESEncryption.Encrypt(simahClient.BuyNowPayLater, _settings.Settings.SecurityManager);
                simahClient.ServicesOutstading = AESEncryption.Encrypt(simahClient.ServicesOutstading, _settings.Settings.SecurityManager);
                simahClient.PropertyLoan = AESEncryption.Encrypt(simahClient.PropertyLoan, _settings.Settings.SecurityManager);
                simahClient.PropertyLoanOutstading = AESEncryption.Encrypt(simahClient.PropertyLoanOutstading, _settings.Settings.SecurityManager);
                simahClient.TelecomOutstading = AESEncryption.Encrypt(simahClient.TelecomOutstading, _settings.Settings.SecurityManager);


                // Encryption Of Data  added here//

                simahClient.ClientId = input.ClientId;
                simahClient.CreateUser = _globalInfo.UserId;
                simahClient.CreateDate = DateTime.Now;
                await _unitOfWork.SimahClient.AddAsync(simahClient, t);
                await _unitOfWork.CompleteAsync(t);
                return simahClient;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.ToString());
                throw;
            }

            }
        private async Task SaveSimahIntegration(SimahIntegration log, CancellationToken t)
        {
            //await _unitOfWorkLog.SimahIntegration.AddAsync(log, t);
            //await _unitOfWorkLog.CompleteAsync(t);
            var logEvent = new IntegrationLogEvent
            {
                Log = log
            };
            _mediator.Publish(logEvent, t);
        }
        private SimahRequestInputDTO CreateSimahRequestInputDTO(SimahInputDTO input, CancellationToken t)
        {
            SimahRequestInputDTO request = new SimahRequestInputDTO();
            request.applicants = new List<Applicant>
                {
                    new Applicant()
                    {
                        identityInfo = new IdentityInfo(),
                        demographicInfo = new DemographicInfo()
                    }
                };
            
            // Use test National ID from settings if available, otherwise use real ID
            string idNumberForApiCall;
            if (!string.IsNullOrWhiteSpace(_settings.SimahSettings.TestNationalId))
            {
                idNumberForApiCall = _settings.SimahSettings.TestNationalId;
                Serilog.Log.Information(
                    "Simah: Using test National ID for API call. Real ClientId: {RealClientId}, Test ID: {TestId}",
                    input.ClientId,
                    idNumberForApiCall
                );
            }
            else
            {
                idNumberForApiCall = input.ClientId;
            }
            
            bool isSaudiForApi = _globalInfo.IsSaudi(idNumberForApiCall);
            
            request.applicants[0].identityInfo = new IdentityInfo()
            {
                idType = isSaudiForApi ? 1 : 2,
                idNumber = idNumberForApiCall
            };
            return request;
        }

        /// <summary>
        /// Converts date to Simah required format (DD/MM/YYYY).
        /// Handles both Hijri (Saudi) and Gregorian (Non-Saudi) dates.
        /// </summary>
        private static string ConvertDateToSimahFormat(string date, bool isHijri = false)
        {
            if (string.IsNullOrWhiteSpace(date))
                return null;

            //Remove Unicode control marks (RTL/LTR marks, zero-width chars, BOM), trim
            date = Regex.Replace(date.Trim(), @"[\u200B-\u200F\u202A-\u202E\uFEFF]", "");

            // 2) Remove time part if exists (ISO timestamps)
            date = date.Split('T')[0].Split(' ')[0].Trim();

            // 3) Normalize separators to '/' for consistent parsing
            date = date.Replace('-', '/');

            // 4) If already DD/MM/YYYY -> validate then return
            if (Regex.IsMatch(date, @"^\d{2}/\d{2}/\d{4}$"))
            {
                if (isHijri)
                    return TryParseHijri(date) ? date : null;

                return DateTime.TryParseExact(
                    date,
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out _)
                    ? date
                    : null;
            }

            // 5) Handle YYYY/MM/DD -> convert to DD/MM/YYYY
            if (Regex.IsMatch(date, @"^\d{4}/\d{2}/\d{2}$"))
            {
                var parts = date.Split('/');
                var yyyy = parts[0];
                var mm = parts[1];
                var dd = parts[2];
                var normalized = $"{dd}/{mm}/{yyyy}";

                if (isHijri)
                    return TryParseHijri(normalized) ? normalized : null;

                return DateTime.TryParseExact(
                    normalized,
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out _)
                    ? normalized
                    : null;
            }

            // 6) Handle DD/MM/YY (rare) -> reject (SIMAH expects 4-digit year)
            if (Regex.IsMatch(date, @"^\d{2}/\d{2}/\d{2}$"))
                return null;

            // 7) Gregorian parsing attempts
            if (!isHijri)
            {
                // Common Yakeen format: dd-MM-yyyy (already normalized to dd/MM/yyyy above, but keep safe)
                if (DateTime.TryParseExact(date, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt1))
                    return dt1.ToString("dd/MM/yyyy");

                // ISO: yyyy/MM/dd (already handled by regex) or yyyy-MM-dd (normalized) -> try parse
                if (DateTime.TryParseExact(date, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt2))
                    return dt2.ToString("dd/MM/yyyy");

                // Last resort (invariant)
                if (DateTime.TryParse(date, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt3))
                    return dt3.ToString("dd/MM/yyyy");

                return null;
            }

            // 8) Hijri: support common patterns after normalization
            // - DD/MM/YYYY
            // - YYYY/MM/DD (already handled)
            // - D/M/YYYY -> pad
            var hijriParts = date.Split('/');
            if (hijriParts.Length == 3)
            {
                // If year is first
                if (hijriParts[0].Length == 4)
                {
                    var normalized = $"{hijriParts[2].PadLeft(2, '0')}/{hijriParts[1].PadLeft(2, '0')}/{hijriParts[0]}";
                    return TryParseHijri(normalized) ? normalized : null;
                }
                else
                {
                    var normalized = $"{hijriParts[0].PadLeft(2, '0')}/{hijriParts[1].PadLeft(2, '0')}/{hijriParts[2]}";
                    return TryParseHijri(normalized) ? normalized : null;
                }
            }

            return null;
        }

        /// <summary>
        /// Validates a Hijri date string in DD/MM/YYYY format using HijriCalendar.
        /// </summary>
        private static bool TryParseHijri(string ddMMyyyy)
        {
            if (string.IsNullOrWhiteSpace(ddMMyyyy))
                return false;

            var parts = ddMMyyyy.Split('/');
            if (parts.Length != 3) return false;

            if (!int.TryParse(parts[0], out var day) || day < 1 || day > 30) return false;
            if (!int.TryParse(parts[1], out var month) || month < 1 || month > 12) return false;
            if (!int.TryParse(parts[2], out var year) || year < 1000) return false;

            var hijri = new HijriCalendar();
            try
            {
                // Validate: throws if invalid Hijri date
                hijri.ToDateTime(year, month, day, 0, 0, 0, 0);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Maps Yakeen marital status code to Simah marital status ID
        /// </summary>
        private static int MapYakeenMaritalStatusToSimah(string yakeenMaritalStatusCode)
        {
            if (string.IsNullOrEmpty(yakeenMaritalStatusCode))
                return 11; // Unknown

            return yakeenMaritalStatusCode switch
            {
                "1" => 1,  // Single
                "2" => 2,  // Married
                "3" => 3,  // Divorced
                "4" => 10, // Widowed → Widow/Widower
                "5" => 6,  // Separated
                _ => 11    // Unknown
            };
        }

        /// <summary>
        /// Maps Yakeen sex code to Simah gender ID
        /// Yakeen: "M" or "1" = Male, "F" or "2" = Female
        /// </summary>
        private static int MapYakeenSexCodeToSimahGender(string yakeenSexCode)
        {
            return yakeenSexCode.ToUpper() switch
            {
                "M" => 1,  // Male
                "F" => 0,  // Female
                "1" => 1,  // Male (numeric)
                "2" => 0  // Female (numeric)
            };
        }

        /// <summary>
        /// Maps Yakeen nationality code (Country.Code) to Simah couid.
        /// </summary>
        private static int GetSimahCouid(string yakeenNationalityCode, bool isSaudi)
        {
            if (isSaudi)
                return 196;

            if (string.IsNullOrEmpty(yakeenNationalityCode))
            {
                Serilog.Log.Warning("Yakeen nationality code is null or empty for non-Saudi customer. Mapping to Simah 'Other' (167)");
                return 167; // Simah's "Other"
            }

            if (yakeenNationalityCode.Equals("UNKNOWN", StringComparison.OrdinalIgnoreCase))
            {
                Serilog.Log.Warning("Yakeen nationality code is 'UNKNOWN'. Mapping to Simah 'Other' (167)");
                return 167; // Simah's "Other"
            }

            string trimmedCode = yakeenNationalityCode?.Trim();
            if (string.IsNullOrEmpty(trimmedCode) || !int.TryParse(trimmedCode, out int yakeenCode))
            {
                Serilog.Log.Warning("Invalid Yakeen nationality code format: '{YakeenCode}'. Mapping to Simah 'Other' (167)", yakeenNationalityCode);
                return 167; // Simah's "Other"
            }

            try
            {
                if (YakeenToSimahMapping != null && YakeenToSimahMapping.TryGetValue(yakeenCode, out int couid))
                {
                    return couid;
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Error during nationality dictionary lookup for YakeenCode: {YakeenCode}. Mapping to Simah 'Other' (167)", yakeenCode);
                return 167; // Simah's "Other" - safe fallback
            }

            Serilog.Log.Warning(
                "Nationality mapping not found for YakeenCode: {YakeenCode} (original string: '{OriginalCode}'). Mapping to Simah 'Other' (167). " +
                "Please add mapping to YakeenToSimahMapping dictionary in SimahService if this is a valid nationality.",
                yakeenCode, yakeenNationalityCode);

            return 167; // Simah's "Other" - default fallback
        }

        /// <summary>
        /// Maps Yakeen nationality code (Country.Code) to Simah couid.
        /// Built from Seed.cs Country data and Simah nationalities lookup.
        /// </summary>
        private static readonly Dictionary<int, int> YakeenToSimahMapping = new()
        {
            // GCC Countries (Critical - most common)
            { 113, 196 },  // Saudi Arabia (SA)
            { 101, 234 },  // UAE (AE)
            { 103, 17 },   // Bahrain (BH)
            { 109, 118 },  // Kuwait (KW)
            { 106, 166 },  // Oman (OM)
            { 108, 181 },  // Qatar (QA)

            // Arab Countries
            { 102, 112 },  // Jordan (JO)
            { 207, 63 },   // Egypt (EG)
            { 110, 122 },  // Lebanon (LB)
            { 105, 104 },  // Iraq (IQ)
            { 104, 216 },  // Syria (SY)
            { 204, 210 },  // Sudan (SD)
            { 111, 247 },  // Yemen (YE)
            { 206, 125 },  // Libya (LY)
            { 208, 149 },  // Morocco (MA)
            { 201, 227 },  // Tunisia (TN)
            { 202, 3 },    // Algeria (DZ)
            { 209, 139 },  // Mauritania (MR)
            { 203, 59 },   // Djibouti (DJ)
            { 205, 205 },  // Somalia (SO)
            { 107, 170 },  // Palestine (PS)

            // South Asian Countries (High volume)
            { 321, 101 },  // India (IN)
            { 304, 168 },  // Pakistan (PK)
            { 315, 176 },  // Philippines (PH)
            { 305, 18 },   // Bangladesh (BD)
            { 313, 209 },  // Sri Lanka (LK)
            { 320, 154 },  // Nepal (NP)
            { 302, 102 },  // Indonesia (ID)

            // Southeast Asian
            { 319, 133 },  // Malaysia (MY)
            { 308, 220 },  // Thailand (TH)
            { 316, 244 },  // Vietnam (VN)
            { 317, 37 },   // Cambodia (KH)
            { 307, 151 },  // Myanmar (MM)
            { 312, 201 },  // Singapore (SG)
            { 306, 33 },   // Brunei (BN)
            { 310, 134 },  // Maldives (MV)
            { 324, 25 },   // Bhutan (BT)

            // East Asian
            { 325, 45 },   // China (CN)
            { 323, 110 },  // Japan (JP)
            { 318, 182 },  // South Korea (KR)
            { 328, 116 },  // North Korea (KP)
            { 322, 98 },   // Hong Kong (HK)
            { 330, 146 },  // Mongolia (MN)
            { 331, 129 },  // Macao (MO)

            // Central Asian
            { 336, 113 },  // Kazakhstan (KZ)
            { 337, 240 },  // Uzbekistan (UZ)
            { 340, 119 },  // Kyrgyzstan (KG)
            { 339, 218 },  // Tajikistan (TJ)
            { 338, 229 },  // Turkmenistan (TM)
            { 343, 15 },   // Azerbaijan (AZ)
            { 539, 11 },   // Armenia (AM)
            { 541, 81 },   // Georgia (GE)

            // Middle East (Non-Arab)
            { 309, 228 },  // Turkey (TR)
            { 303, 103 },  // Iran (IR)
            { 326, 56 },   // Cyprus (CY)

            // European
            { 506, 235 },  // United Kingdom (GB)
            { 516, 74 },   // France (FR)
            { 503, 82 },   // Germany (DE)
            { 505, 107 },  // Italy (IT)
            { 501, 208 },  // Spain (ES)
            { 507, 179 },  // Portugal (PT)
            { 519, 221 },  // Netherlands (NL)
            { 509, 21 },   // Belgium (BE)
            { 514, 214 },  // Sweden (SE)
            { 531, 165 },  // Norway (NO)
            { 512, 58 },   // Denmark (DK)
            { 517, 73 },   // Finland (FI)
            { 504, 105 },  // Ireland (IE)
            { 521, 85 },   // Greece (GR)
            { 510, 178 },  // Poland (PL)
            { 523, 14 },   // Austria (AT)
            { 515, 215 },  // Switzerland (CH)
            { 513, 185 },  // Romania (RO)
            { 525, 99 },   // Hungary (HU)
            { 552, 57 },   // Czech Republic (CZ)
            { 508, 34 },   // Bulgaria (BG)
            { 546, 54 },   // Croatia (HR)
            { 553, 202 },  // Slovakia (SK)
            { 547, 203 },  // Slovenia (SI)
            { 542, 127 },  // Lithuania (LT)
            { 544, 121 },  // Latvia (LV)
            { 543, 67 },   // Estonia (EE)
            { 536, 233 },  // Ukraine (UA)
            { 311, 186 },  // Russia (RU)
            { 527, 126 },  // Liechtenstein (LI)
            { 528, 128 },  // Luxembourg (LU)
            { 529, 136 },  // Malta (MT)
            { 530, 145 },  // Monaco (MC)
            { 522, 5 },    // Andorra (AD)
            { 526, 100 },  // Iceland (IS)
            { 518, 198 },  // Serbia (RS)
            { 524, 147 },  // Montenegro (ME)
            { 549, 130 },  // North Macedonia (MK)
            { 550, 117 },  // Kosovo (XK)
            { 534, 84 },   // Gibraltar (GI)
            { 554, 70 },   // Faroe Islands (FO)
            { 555, 75 },   // France Metropolitan (FX)

            // Americas
            { 601, 237 },  // USA (US)
            { 610, 39 },   // Canada (CA)
            { 622, 142 },  // Mexico (MX)
            { 604, 30 },   // Brazil (BR)
            { 602, 10 },   // Argentina (AR)
            { 627, 44 },   // Chile (CL)
            { 630, 175 },  // Peru (PE)
            { 609, 243 },  // Venezuela (VE)
            { 628, 62 },   // Ecuador (EC)
            { 626, 26 },   // Bolivia (BO)
            { 629, 174 },  // Paraguay (PY)
            { 631, 211 },  // Suriname (SR)
            { 606, 226 },  // Trinidad and Tobago (TT)
            { 607, 109 },  // Jamaica (JM)
            { 605, 171 },  // Panama (PA)
            { 613, 53 },   // Costa Rica (CR)
            { 614, 55 },   // Cuba (CU)
            { 615, 60 },   // Dominica (DM)
            { 617, 64 },   // El Salvador (SV)
            { 619, 90 },   // Guatemala (GT)
            { 620, 95 },   // Haiti (HT)
            { 621, 97 },   // Honduras (HN)
            { 623, 159 },  // Nicaragua (NI)
            { 603, 19 },   // Barbados (BB)
            { 612, 16 },   // Bahamas (BS)
            { 624, 190 },  // Saint Lucia (LC)
            { 652, 180 },  // Puerto Rico (PR)

            // African
            { 411, 206 },  // South Africa (ZA)
            { 435, 161 },  // Nigeria (NG)
            { 421, 83 },   // Ghana (GH)
            { 427, 114 },  // Kenya (KE)
            { 401, 68 },   // Ethiopia (ET)
            { 402, 232 },  // Uganda (UG)
            { 406, 219 },  // Tanzania (TZ)
            { 414, 187 },  // Rwanda (RW)
            { 419, 197 },  // Senegal (SN)
            { 420, 200 },  // Sierra Leone (SL)
            { 422, 92 },   // Guinea (GN)
            { 425, 38 },   // Cameroon (CM)
            { 426, 51 },   // Congo (CG)
            { 430, 135 },  // Mali (ML)
            { 432, 132 },  // Malawi (MW)
            { 433, 140 },  // Mauritius (MU)
            { 434, 150 }, // Mozambique (MZ)
            { 436, 160 },  // Niger (NE)
            { 438, 6 },    // Angola (AO)
            { 449, 66 },   // Eritrea (ER)
            { 403, 28 },   // Botswana (BW)
            { 404, 36 },   // Burundi (BI)
            { 405, 43 },   // Chad (TD)
            { 407, 223 },  // Togo (TG)
            { 409, 80 },   // Gambia (GM)
            { 410, 49 },   // Comoros (KM)
            { 412, 152 },  // Namibia (NA)
            { 413, 23 },   // Benin (BJ)
            { 415, 250 },  // Zimbabwe (ZW)
            { 417, 249 },  // Zambia (ZM)
            { 418, 108 },  // Ivory Coast (CI)
            { 424, 35 },   // Burkina Faso (BF)
            { 428, 123 },  // Lesotho (LS)
            { 429, 124 },  // Liberia (LR)
            { 440, 65 },   // Equatorial Guinea (GQ)
            { 444, 213 },  // Swaziland (SZ)
            { 454, 40 },   // Cape Verde (CV)
            { 437, 42 },   // Central African Republic (CF)
            { 416, 50 },   // Zaire (ZR) - Congo Democratic Republic

            // Oceania
            { 701, 13 },   // Australia (AU)
            { 702, 158 },  // New Zealand (NZ)
            { 801, 72 },   // Fiji Islands (FJ)
            { 802, 115 },  // Kiribati (KI)
            { 803, 153 },  // Nauru (NR)
            { 804, 204 },  // Solomon Islands (SB)
            { 805, 225 },  // Tonga (TO)
            { 806, 231 },  // Tuvalu (TV)
            { 807, 241 },  // Vanuatu (VU)
            { 809, 4 },    // American Samoa (AS)
            { 815, 77 },   // French Polynesia (PF)
            { 817, 157 },  // New Caledonia (NC)
            { 818, 131 },  // Madagascar (MG)

            // Other Asian
            { 327, 217 },  // Taiwan (TW)
            { 332, 120 },  // Laos (LA)
            { 333, 81 },   // Georgia (GE) - duplicate check
            { 334, 98 },   // Hong Kong (HK) - duplicate check

            // Special cases from Seed.cs
            { 120, 196 },  // Alien KSA Passport → Saudi Arabia
            { 350, 183 },  // Resident → Resident (Simah couid 183)
            { 900, 167 },  // Unknown → Other
            { 901, 167 },  // Other → Other
            { 112, 247 },  // Southern Yemen → Yemen
            { 114, 247 },  // Yemeni the sultans → Yemen
            { 121, 170 },  // Palestinian Egyptian → Palestine
            { 122, 170 },  // Palestinian Lebanese → Palestine
            { 123, 170 },  // Palestinian Jordan → Palestine
            { 124, 170 },  // Palestinian Iraqi → Palestine
            { 125, 170 },  // Palestinian Syria → Palestine
            { 146, 247 },  // ALMNAHIL AND ALMAHRH → Yemen
        };
        #endregion
    }
}