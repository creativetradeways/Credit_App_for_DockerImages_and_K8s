using CREDIT.Application.Calculators.CreditAssessment.Queries.CheckFinalUserElegibilityForProvider;
using CREDIT.Application.Calculators.CreditAssessment.Queries.CheckInitialUserElegibilityForProvider;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;
using CREDIT.Core.Dto.NQDI.Provider;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.Core.Utilities;
using CREDIT.Infrastructure.Migrations;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using Microsoft.AspNetCore.Identity;
using System.Globalization;


namespace CREDIT.Application.Calculators.CreditAssessment
{
    public class CreditAssessmentProcess
    {
        public static async Task<List<CreditAssessmentProvidersOutputDto>> DoTheFinalAssessment(
             CheckFinalUserElegibilityForProviderQuery request,
             User user,
             YakeenSaudiOrNonSauidiByNinOutPutDTO yakeen,
             DakhleeResponseModel dakhlee,
             SimahClient simah,
             InquiryRequest inquiry,
             bool isSaudi,
             bool isGoverment,
             IUnitOfWork unitOfWork,
             string userId,
             CancellationToken token)
        {
            List<CreditAssessmentProvidersOutputDto> output = new List<CreditAssessmentProvidersOutputDto>();


            if (!string.IsNullOrWhiteSpace(yakeen?.personBasicInfo?.nationalityCode))
            {

                var countries = await unitOfWork.Country.GetAllAsync(token);

                if (!int.TryParse(yakeen.personBasicInfo.nationalityCode, out int nationalityCode))
                {
                    Serilog.Log.Warning(
                        "Credit Assessment FAILED for ProviderId {ProviderId}, ClientId {ClientId}: Invalid nationality code {NationalityCode}.",
                        request.providerId, user.ClientId, yakeen.personBasicInfo.nationalityCode);

                    //  return output;
                }

                var yakeenCountry = countries.FirstOrDefault(x => x.Code == nationalityCode);

                if (yakeenCountry == null)
                {
                    Serilog.Log.Warning(
                        "Credit Assessment FAILED for ProviderId {ProviderId}, ClientId {ClientId}: Country not found for nationality code {NationalityCode}.",
                        request.providerId, user.ClientId, nationalityCode);

                    //  return output;
                }

                var providerForbiddenCountries =
                    await unitOfWork.ProviderForbiddenCountry.FindAsync(
                        x => x.ProviderId == request.providerId,
                        token);

                if (providerForbiddenCountries.Any(x => x.CountryId == yakeenCountry.Id))
                {
                    Serilog.Log.Warning(
                        "Credit Assessment FAILED for ProviderId {ProviderId}, ClientId {ClientId}: " +
                        "Country {Country} is in the forbidden list for this provider.",
                        request.providerId, user.ClientId, yakeenCountry.NameEn);
                    output.Add(new CreditAssessmentProvidersOutputDto
                    {
                        ProviderId = request.providerId,
                        IsEligible = false
                    });
                    return output;
                }

            }

            else
            {
                Serilog.Log.Information(
           "Credit Assessment skipped for ProviderId {ProviderId}, ClientId {ClientId}: Nationality code is null or empty.",
           request.providerId, user.ClientId);


            }
            //ffk//

            //List<CreditAssessmentDTO> lst_creditAssesments =
            //                await unitOfWork.CreditAssessment.GetCreditAssessmentsByProvider(
            //                    request.providerId,
            //                    isSaudi,
            //                    request.productTypeId,
            //                    isGoverment,
            //                    token);

            List<CreditAssessmentDTO> lst_creditAssesments;

            if (request.productTypeId != (int)ProductTypeEnum.PropertyLoan)
            {
                lst_creditAssesments =
                    await unitOfWork.CreditAssessment.GetCreditAssessmentsByProvider(
                        request.providerId,
                        isSaudi,
                        request.productTypeId,
                        isGoverment,
                        inquiry.IsEmployerAccreditedWithBank,
                        token);
                if (lst_creditAssesments == null || lst_creditAssesments.Count == 0)
                {
                    Serilog.Log.Information($"No Credit Assessment Found, for clientid {user.ClientId},{request.providerId},{request.productTypeId},for IsEmployerAccreditedWithBank{inquiry.IsEmployerAccreditedWithBank}");
                    lst_creditAssesments =
                   await unitOfWork.CreditAssessment.GetCreditAssessmentsByProvider(
                       request.providerId,
                       isSaudi,
                       request.productTypeId,
                       isGoverment,
                      !inquiry.IsEmployerAccreditedWithBank,
                       token);
                }
            }
            else
            {
                lst_creditAssesments =
                    await unitOfWork.CreditAssessment.GetPropertyFinanceCreditAssessmentsByProvider(
                        request.providerId,
                        isSaudi,
                        request.productTypeId,
                        isGoverment,
                        inquiry.HasMortgageSupport,
                        inquiry.IsEmployerAccreditedWithBank,
                        token);


                if (lst_creditAssesments == null || lst_creditAssesments.Count == 0)
                {
                    Serilog.Log.Information($"No Credit Assessment Found, for clientid {user.ClientId},{request.providerId},{request.productTypeId},for IsEmployerAccreditedWithBank{inquiry.IsEmployerAccreditedWithBank}");
                    lst_creditAssesments =
                                       await unitOfWork.CreditAssessment.GetPropertyFinanceCreditAssessmentsByProvider(
                                           request.providerId,
                                           isSaudi,
                                           request.productTypeId,
                                           isGoverment,
                                           inquiry.HasMortgageSupport,
                                          !inquiry.IsEmployerAccreditedWithBank,
                                           token);
                }
            }

                if (lst_creditAssesments == null || lst_creditAssesments.Count == 0)
                {
                    Serilog.Log.Information($"No Credit Assessment Found, for clientid={user.ClientId},providerid={request.providerId}, IsSaudi={isSaudi},ProductTypeId={request.productTypeId},isGoverment={isGoverment}");
                    return output;
                }

                foreach (var assessment in lst_creditAssesments)
                {
                    UserCreditAssessment userCrdtAsses = CreateUserCreditAssessment(
                        request,
                        user,
                        inquiry,
                        isSaudi,
                        assessment.CreditAssessment.Id,
                        userId);

                    if (!inquiry.LoanAmountAccepted(assessment.CreditAssessment.MinLoanAmount, assessment.CreditAssessment.MaxLoanAmount))
                    {
                        Serilog.Log.Warning("Credit Assessment FAILED (Final) for ProviderId {ProviderId}, ClientId {ClientId}: " +
                            "LoanAmount check failed. LoanAmount={LoanAmount}, VehicleValue={VehicleValue}, " +
                            "MinLoanAmount={MinLoanAmount}, MaxLoanAmount={MaxLoanAmount}, ProductTypeId={ProductTypeId}",
                            request.providerId, user.ClientId, inquiry.LoanAmount, inquiry.VehicleValue,
                            assessment.CreditAssessment.MinLoanAmount, assessment.CreditAssessment.MaxLoanAmount, inquiry.ProductTypeId);
                        userCrdtAsses.MaxLoanAmountAccepted = false;
                        userCrdtAsses.MinLoanAmountAccepted = false;
                        await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                        continue;
                    }
                    else
                    {
                        Serilog.Log.Information("Credit Assessment PASSED (Final) for ProviderId {ProviderId}, ClientId {ClientId}: LoanAmount check passed.",
                            request.providerId, user.ClientId);
                        userCrdtAsses.MaxLoanAmountAccepted = true;
                        userCrdtAsses.MinLoanAmountAccepted = true;
                    }


                    if (!dakhlee.SalaryIsAccepted(assessment.CreditAssessment.MinSalary))
                    {
                        Serilog.Log.Warning("Credit Assessment FAILED for ProviderId {ProviderId}, ClientId {ClientId}: " +
                            "MinSalary check failed. CalculatedNetSalary={CalculatedNetSalary}, MinSalary={MinSalary}",
                            request.providerId, user.ClientId, dakhlee.CalculatedNetSalary, assessment.CreditAssessment.MinSalary);
                        userCrdtAsses.MinSalaryAccepted = false;
                        await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                        continue;
                    }
                    else
                    {
                        Serilog.Log.Information("Credit Assessment PASSED for ProviderId {ProviderId}, ClientId {ClientId}: MinSalary check passed.",
                            request.providerId, user.ClientId);
                        userCrdtAsses.MinSalaryAccepted = true;
                    }

                    if (!dakhlee.WorkingMonthsAccepted(assessment.CreditAssessment.MinWorkingMonths))
                    {
                        Serilog.Log.Warning("Credit Assessment FAILED for ProviderId {ProviderId}, ClientId {ClientId}: " +
                            "MinWorkingMonths check failed. Required={Required} months.",
                            request.providerId, user.ClientId, assessment.CreditAssessment.MinWorkingMonths);
                        userCrdtAsses.MinWorkingMonthsAccepted = false;
                        await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                        continue;
                    }
                    else
                    {
                        Serilog.Log.Information("Credit Assessment PASSED for ProviderId {ProviderId}, ClientId {ClientId}: MinWorkingMonths check passed.",
                            request.providerId, user.ClientId);
                        userCrdtAsses.MinWorkingMonthsAccepted = true;
                    }


                    if (!inquiry.FinancePeriodAccepted(assessment.CreditAssessment.MinFinancingPeriodMonths,
                        assessment.CreditAssessment.MaxFinancingPeriodMonths))
                    {
                        Serilog.Log.Warning("Credit Assessment FAILED for ProviderId {ProviderId}, ClientId {ClientId}: " +
                            "FinancePeriod check failed. FinancePeriod={FinancePeriod} months, " +
                            "MinFinancingPeriodMonths={MinFinancingPeriodMonths}, MaxFinancingPeriodMonths={MaxFinancingPeriodMonths}, ProductTypeId={ProductTypeId}",
                            request.providerId, user.ClientId, inquiry.FinancePeriod,
                            assessment.CreditAssessment.MinFinancingPeriodMonths, assessment.CreditAssessment.MaxFinancingPeriodMonths, inquiry.ProductTypeId);
                        userCrdtAsses.MinFinancingPeriodMonthsAccepted = false;
                        userCrdtAsses.MaxFinancingPeriodMonthsAccepted = false;
                        await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                        continue;
                    }
                    else
                    {
                        Serilog.Log.Information("Credit Assessment PASSED for ProviderId {ProviderId}, ClientId {ClientId}: FinancePeriod check passed.",
                            request.providerId, user.ClientId);
                        userCrdtAsses.MinFinancingPeriodMonthsAccepted = true;
                        userCrdtAsses.MaxFinancingPeriodMonthsAccepted = true;
                    }


                    if (inquiry.MilitaryJobTitle != null && inquiry.MilitaryJobTitle.RetirementAge <= inquiry.GetAge())
                    {
                        Serilog.Log.Warning("Credit Assessment FAILED for ProviderId {ProviderId}, ClientId {ClientId}: " +
                            "MilitaryRetirementAge check failed. UserAge={UserAge}, RetirementAge={RetirementAge}",
                            request.providerId, user.ClientId, inquiry.GetAge(), inquiry.MilitaryJobTitle.RetirementAge);
                        userCrdtAsses.MilitaryRetirementAgeAccepted = false;
                        await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                        continue;
                    }
                    else
                    {
                        if (inquiry.MilitaryJobTitle != null)
                        {
                            Serilog.Log.Information("Credit Assessment PASSED for ProviderId {ProviderId}, ClientId {ClientId}: " +
                                "MilitaryRetirementAge check passed. UserAge={UserAge}, RetirementAge={RetirementAge}",
                                request.providerId, user.ClientId, inquiry.GetAge(), inquiry.MilitaryJobTitle.RetirementAge);
                        }
                        userCrdtAsses.MilitaryRetirementAgeAccepted = true;
                    }


                    // Try parsing DateOfBirth with multiple formats - use Yakeen first, fallback to Inquiry
                    DateTime DateOfBirth;
                    string dateOfBirthToParse = yakeen.personIdInfo.DateOfBirth;
                 bool dOBReadedFromInquiry = false;
                if (string.IsNullOrWhiteSpace(dateOfBirthToParse))
                    {
                        dateOfBirthToParse = inquiry.ClientDateOfBirth;
                       dOBReadedFromInquiry = true;
                        Serilog.Log.Information("Credit Assessment (Initial): Yakeen DateOfBirth is null, using Inquiry ClientDateOfBirth={ClientDateOfBirth} for ProviderId {ProviderId}, ClientId {ClientId}",
                            dateOfBirthToParse, request.providerId, user.ClientId);
                    }

                    //if (!TryParseDateOfBirth(dateOfBirthToParse, out DateOfBirth))
                    //{
                    //    Serilog.Log.Warning("Credit Assessment FAILED (Initial) for ProviderId {ProviderId}, ClientId {ClientId}: " +
                    //        "DateOfBirth parsing failed. YakeenDateOfBirth={YakeenDateOfBirth}, InquiryClientDateOfBirth={InquiryClientDateOfBirth}",
                    //        request.providerId, user.ClientId, yakeen.personIdInfo.DateOfBirth, inquiry.ClientDateOfBirth);
                    //    userCrdtAsses.MaxAgeYearsAccepted = false;
                    //    userCrdtAsses.MinAgeYearsAccepted = false;
                    //    await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                    //    continue;
                    //}

                    if (!isSaudi)
                    {
                        if (!TryParseDateOfBirth(dateOfBirthToParse, out DateOfBirth))
                        {
                            Serilog.Log.Warning("Credit Assessment FAILED for ProviderId {ProviderId}, ClientId {ClientId}: " +
                                "DateOfBirth parsing failed. YakeenDateOfBirth={YakeenDateOfBirth}, InquiryClientDateOfBirth={InquiryClientDateOfBirth}",
                                request.providerId, user.ClientId, yakeen.personIdInfo.DateOfBirth, inquiry.ClientDateOfBirth);
                            userCrdtAsses.MinAgeYearsAccepted = false;
                            userCrdtAsses.MaxAgeYearsAccepted = false;
                            await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                            continue;
                        }
                    }
                else if (dOBReadedFromInquiry)
                {
                    if (!TryParseDateOfBirth(dateOfBirthToParse, out DateOfBirth))
                    {
                        Serilog.Log.Warning("Credit Assessment FAILED for ProviderId {ProviderId}, ClientId {ClientId}: " +
                            "DateOfBirth parsing failed. YakeenDateOfBirth={YakeenDateOfBirth}, InquiryClientDateOfBirth={InquiryClientDateOfBirth} Readed from Inquiry",
                            request.providerId, user.ClientId, yakeen.personIdInfo.DateOfBirth, inquiry.ClientDateOfBirth);
                        userCrdtAsses.MinAgeYearsAccepted = false;
                        userCrdtAsses.MaxAgeYearsAccepted = false;
                        await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                        continue;
                    }
                }
                else
                    {

                        if (!TryParseDateOfBirthWithHijra(dateOfBirthToParse, out DateOfBirth))
                        {
                            Serilog.Log.Warning("Credit Assessment FAILED for ProviderId {ProviderId}, ClientId {ClientId}: " +
                                "DateOfBirth parsing failed. YakeenDateOfBirth={YakeenDateOfBirth}, InquiryClientDateOfBirth={InquiryClientDateOfBirth}",
                                request.providerId, user.ClientId, yakeen.personIdInfo.DateOfBirth, inquiry.ClientDateOfBirth);
                            userCrdtAsses.MinAgeYearsAccepted = false;
                            userCrdtAsses.MaxAgeYearsAccepted = false;
                            await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                            continue;
                        }

                    }


                    int userAge = Age.CalculateAgeYears(DateOfBirth);
                    if (userAge >= assessment.CreditAssessment.MaxAgeYears)
                    {
                        Serilog.Log.Warning("Credit Assessment FAILED for ProviderId {ProviderId}, ClientId {ClientId}: " +
                            "MaxAgeYears check failed. UserAge={UserAge}, MaxAgeYears={MaxAgeYears}, DateOfBirth={DateOfBirth}",
                            request.providerId, user.ClientId, userAge, assessment.CreditAssessment.MaxAgeYears, DateOfBirth.ToString("yyyy-MM-dd"));
                        userCrdtAsses.MaxAgeYearsAccepted = false;
                        await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                        continue;
                    }
                    else
                    {
                        Serilog.Log.Information("Credit Assessment PASSED for ProviderId {ProviderId}, ClientId {ClientId}: MaxAgeYears check passed. UserAge={UserAge}, MaxAgeYears={MaxAgeYears}",
                            request.providerId, user.ClientId, userAge, assessment.CreditAssessment.MaxAgeYears);
                        userCrdtAsses.MaxAgeYearsAccepted = true;
                    }


                    if (userAge <= assessment.CreditAssessment.MinAgeYears)
                    {
                        Serilog.Log.Warning("Credit Assessment FAILED for ProviderId {ProviderId}, ClientId {ClientId}: " +
                            "MinAgeYears check failed. UserAge={UserAge}, MinAgeYears={MinAgeYears}, DateOfBirth={DateOfBirth}",
                            request.providerId, user.ClientId, userAge, assessment.CreditAssessment.MinAgeYears, DateOfBirth.ToString("yyyy-MM-dd"));
                        userCrdtAsses.MinAgeYearsAccepted = false;
                        await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                        continue;
                    }
                    else
                    {
                        Serilog.Log.Information("Credit Assessment PASSED for ProviderId {ProviderId}, ClientId {ClientId}: MinAgeYears check passed. UserAge={UserAge}, MinAgeYears={MinAgeYears}",
                            request.providerId, user.ClientId, userAge, assessment.CreditAssessment.MinAgeYears);
                        userCrdtAsses.MinAgeYearsAccepted = true;
                    }

                    // MinSimahScore evaluation is now handled by RAC criteria only (duplicate removed)
                    //if(int.Parse(simah.Score) <= assessment.CreditAssessment.MinSimahScore)
                    //{
                    //	userCrdtAsses.MinSimahScoreAccepted = false;
                    //	await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                    //	continue;
                    //}
                    //else
                    //	userCrdtAsses.MinSimahScoreAccepted = true;
                    // Default to true since evaluation is now in RAC only
                    //userCrdtAsses.MinSimahScoreAccepted = true;

                    //todo: this credit assessment should be checked after selecting vehicle from marketplace
                    //var fundingRequest = await _unitOfWork.FundingRequest.FindFirstAsync(x => x.ExternalId == request.externalId, token);
                    //var selectedVehicle = await _unitOfWork.VehicleDetail.GetVehicleValueById(fundingRequest.SelectedVehicleId.Value, token);
                    //decimal vehicleValue = selectedVehicle.VehicleValue;

                    //var selectedProperty = await _unitOfWork.AqarDetail.FindFirstAsync(x => x.Id == fundingRequest.AqarDetailId, token);

                    userCrdtAsses.AssessmentSuccess = true;
                    Serilog.Log.Information("Credit Assessment SUCCESS (Initial) for ProviderId {ProviderId}, ClientId {ClientId}: " +
                        "All checks passed. AssessmentId={AssessmentId}",
                        request.providerId, user.ClientId, assessment.CreditAssessment.Id);
                    await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                }

                try
                {
                    if (output.Count > 0)
                    {
                        await unitOfWork.CompleteAsync(token);
                    }
                }
                catch (Exception ex)
                {
                    Serilog.Log.Error(ex, $"Error saving credit assessments for clientid {user.ClientId}: {ex.Message}");
                }

                return output;
            }

        public static async Task<List<CreditAssessmentProvidersOutputDto>> DoTheInitialAssessment(
             CheckInitialUserElegibilityForProviderQuery request,
             User user,
             YakeenSaudiOrNonSauidiByNinOutPutDTO yakeen,
             InquiryRequest inquiry,
             bool isGovernment,
             bool isSaudi,
             IUnitOfWork unitOfWork,
             string userId,
             CancellationToken token)
        {
            var output = new List<CreditAssessmentProvidersOutputDto>();

            List<CreditAssessmentDTO> lst_creditAssesments;

            if (request.productTypeId != (int)ProductTypeEnum.PropertyLoan)
            {
                lst_creditAssesments =
                    await unitOfWork.CreditAssessment.GetCreditAssessmentsByProvider(
                        request.providerId,
                        isSaudi,
                        request.productTypeId,
                        isGovernment,
                        inquiry.IsEmployerAccreditedWithBank,
                        token);
                if (lst_creditAssesments == null || lst_creditAssesments.Count == 0)
                {
                    Serilog.Log.Information($"No Credit Assessment Found, for clientid {user.ClientId},{request.providerId},{request.productTypeId},for IsEmployerAccreditedWithBank{inquiry.IsEmployerAccreditedWithBank}");
                    await unitOfWork.CreditAssessment.GetCreditAssessmentsByProvider(
                         request.providerId,
                         isSaudi,
                         request.productTypeId,
                         isGovernment,
                         !inquiry.IsEmployerAccreditedWithBank,
                         token);
                }

            }
            else
            {
                lst_creditAssesments =
                    await unitOfWork.CreditAssessment.GetPropertyFinanceCreditAssessmentsByProvider(
                        request.providerId,
                        isSaudi,
                        request.productTypeId,
                        isGovernment,
                        inquiry.HasMortgageSupport,
                        inquiry.IsEmployerAccreditedWithBank,
                        token);

                if (lst_creditAssesments == null || lst_creditAssesments.Count == 0)
                {
                    Serilog.Log.Information($"No Credit Assessment Found for Property Finance, for clientid {user.ClientId},{request.providerId},{request.productTypeId},for IsEmployerAccreditedWithBank{inquiry.IsEmployerAccreditedWithBank}");
                    await unitOfWork.CreditAssessment.GetPropertyFinanceCreditAssessmentsByProvider(
                        request.providerId,
                        isSaudi,
                        request.productTypeId,
                        isGovernment,
                        inquiry.HasMortgageSupport,
                        !inquiry.IsEmployerAccreditedWithBank,
                        token);
                }
            }
                if (lst_creditAssesments == null || lst_creditAssesments.Count == 0)
                {
                    Serilog.Log.Information($"No Credit Assessment Found, for clientid {user.ClientId},{request.providerId},{request.productTypeId},{isSaudi},{isGovernment}");
                    Serilog.Log.Information($"No Credit Assessment Found, for clientid {user.ClientId}");
                    return output;
                }

                foreach (var assessment in lst_creditAssesments)
                {
                    UserCreditAssessment userCrdtAsses = CreateUserCreditAssessment(
                        request,
                        user,
                        inquiry,
                        isSaudi,
                        assessment.CreditAssessment.Id,
                        userId);

                    if (!inquiry.LoanAmountAccepted(assessment.CreditAssessment.MinLoanAmount, assessment.CreditAssessment.MaxLoanAmount))
                    {
                        userCrdtAsses.MaxLoanAmountAccepted = false;
                        userCrdtAsses.MinLoanAmountAccepted = false;
                    Serilog.Log.Information("Credit Assessment: Loan Amount not Accepted");
                    await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                        continue;
                    }
                    else
                    {
                        userCrdtAsses.MaxLoanAmountAccepted = true;
                        userCrdtAsses.MinLoanAmountAccepted = true;
                    }


                    if (!inquiry.SalaryIsAccepted(assessment.CreditAssessment.MinSalary))
                    {
                        userCrdtAsses.MinSalaryAccepted = false;
                    Serilog.Log.Information("Credit Assessment: Salary not Accepted");
                    await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                        continue;
                    }
                    else
                        userCrdtAsses.MinSalaryAccepted = true;


                    if (!inquiry.WorkingMonthsAccepted(inquiry.DateOfJoiningWork, assessment.CreditAssessment.MinWorkingMonths))
                    {
                        userCrdtAsses.MinWorkingMonthsAccepted = false;
                    Serilog.Log.Information("Credit Assessment: Working Months not Accepted");
                    await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                        continue;
                    }
                    else
                        userCrdtAsses.MinWorkingMonthsAccepted = true;


                    if (!inquiry.FinancePeriodAccepted(assessment.CreditAssessment.MinFinancingPeriodMonths,
                        assessment.CreditAssessment.MaxFinancingPeriodMonths))
                    {
                        userCrdtAsses.MinFinancingPeriodMonthsAccepted = false;
                        userCrdtAsses.MaxFinancingPeriodMonthsAccepted = false;
                    Serilog.Log.Information("Credit Assessment: Finance Period not Accepted");
                    await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                        continue;
                    }
                    else
                    {
                        userCrdtAsses.MinFinancingPeriodMonthsAccepted = true;
                        userCrdtAsses.MaxFinancingPeriodMonthsAccepted = true;
                    }


                    if (inquiry.MilitaryJobTitle != null && inquiry.MilitaryJobTitle.RetirementAge <= inquiry.GetAge())
                    {
                        userCrdtAsses.MilitaryRetirementAgeAccepted = false;
                    Serilog.Log.Information("Credit Assessment: MilitaryJobTitle not Accepted");
                    await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                        continue;
                    }
                    else
                        userCrdtAsses.MilitaryRetirementAgeAccepted = true;


                    // Try parsing DateOfBirth with multiple formats - use Yakeen first, fallback to Inquiry
                    DateTime DateOfBirth;
                    string dateOfBirthToParse = yakeen.personIdInfo.DateOfBirth;
                 bool dOBReadedFromInquiry = false;
                    if (string.IsNullOrWhiteSpace(dateOfBirthToParse))
                    {
                        dateOfBirthToParse = inquiry.ClientDateOfBirth;
                        dOBReadedFromInquiry = true;
                        Serilog.Log.Information("Credit Assessment: Yakeen DateOfBirth is null, using Inquiry ClientDateOfBirth={ClientDateOfBirth} for ProviderId {ProviderId}, ClientId {ClientId}",
                            dateOfBirthToParse, request.providerId, user.ClientId);
                    }

                    if (!isSaudi)
                    {
                        if (!TryParseDateOfBirth(dateOfBirthToParse, out DateOfBirth))
                        {
                            Serilog.Log.Warning("Credit Assessment FAILED for ProviderId {ProviderId}, ClientId {ClientId}: " +
                                "DateOfBirth parsing failed. YakeenDateOfBirth={YakeenDateOfBirth}, InquiryClientDateOfBirth={InquiryClientDateOfBirth}",
                                request.providerId, user.ClientId, yakeen.personIdInfo.DateOfBirth, inquiry.ClientDateOfBirth);
                            userCrdtAsses.MinAgeYearsAccepted = false;
                            userCrdtAsses.MaxAgeYearsAccepted = false;
                            await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                            continue;
                        }
                    }
                else if(dOBReadedFromInquiry)
                {
                    if (!TryParseDateOfBirth(dateOfBirthToParse, out DateOfBirth))
                    {
                        Serilog.Log.Warning("Credit Assessment FAILED for ProviderId {ProviderId}, ClientId {ClientId}: " +
                            "DateOfBirth parsing failed. YakeenDateOfBirth={YakeenDateOfBirth}, InquiryClientDateOfBirth={InquiryClientDateOfBirth} Readed from Inquiry",
                            request.providerId, user.ClientId, yakeen.personIdInfo.DateOfBirth, inquiry.ClientDateOfBirth);
                        userCrdtAsses.MinAgeYearsAccepted = false;
                        userCrdtAsses.MaxAgeYearsAccepted = false;
                        await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                        continue;
                    }
                }

                    else
                    {

                        if (!TryParseDateOfBirthWithHijra(dateOfBirthToParse, out DateOfBirth))
                        {
                            Serilog.Log.Warning("Credit Assessment FAILED for ProviderId {ProviderId}, ClientId {ClientId}: " +
                                "DateOfBirth parsing failed. YakeenDateOfBirth={YakeenDateOfBirth}, InquiryClientDateOfBirth={InquiryClientDateOfBirth}",
                                request.providerId, user.ClientId, yakeen.personIdInfo.DateOfBirth, inquiry.ClientDateOfBirth);
                            userCrdtAsses.MinAgeYearsAccepted = false;
                            userCrdtAsses.MaxAgeYearsAccepted = false;
                            await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                            continue;
                        }

                    }

                    int userAge = Age.CalculateAgeYears(DateOfBirth);
                    if (userAge > assessment.CreditAssessment.MaxAgeYears)
                    {
                        Serilog.Log.Warning("Credit Assessment FAILED for ProviderId {ProviderId}, ClientId {ClientId}: " +
                            "MaxAgeYears check failed. UserAge={UserAge}, MaxAgeYears={MaxAgeYears}, DateOfBirth={DateOfBirth}",
                            request.providerId, user.ClientId, userAge, assessment.CreditAssessment.MaxAgeYears, DateOfBirth.ToString("yyyy-MM-dd"));
                        userCrdtAsses.MaxAgeYearsAccepted = false;
                        await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                        continue;
                    }
                    else
                    {
                        Serilog.Log.Information("Credit Assessment PASSED for ProviderId {ProviderId}, ClientId {ClientId}: MaxAgeYears check passed. UserAge={UserAge}, MaxAgeYears={MaxAgeYears}",
                            request.providerId, user.ClientId, userAge, assessment.CreditAssessment.MaxAgeYears);
                        userCrdtAsses.MaxAgeYearsAccepted = true;
                    }


                    if (userAge < assessment.CreditAssessment.MinAgeYears)
                    {
                        Serilog.Log.Warning("Credit Assessment FAILED for ProviderId {ProviderId}, ClientId {ClientId}: " +
                            "MinAgeYears check failed. UserAge={UserAge}, MinAgeYears={MinAgeYears}, DateOfBirth={DateOfBirth}",
                            request.providerId, user.ClientId, userAge, assessment.CreditAssessment.MinAgeYears, DateOfBirth.ToString("yyyy-MM-dd"));
                        userCrdtAsses.MinAgeYearsAccepted = false;
                        await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                        continue;
                    }
                    else
                    {
                        Serilog.Log.Information("Credit Assessment PASSED for ProviderId {ProviderId}, ClientId {ClientId}: MinAgeYears check passed. UserAge={UserAge}, MinAgeYears={MinAgeYears}",
                            request.providerId, user.ClientId, userAge, assessment.CreditAssessment.MinAgeYears);
                        userCrdtAsses.MinAgeYearsAccepted = true;
                    }


                    //todo: this credit assessment should be checked after selecting vehicle from marketplace
                    //var fundingRequest = await _unitOfWork.FundingRequest.FindFirstAsync(x => x.ExternalId == request.externalId, token);
                    //var selectedVehicle = await _unitOfWork.VehicleDetail.GetVehicleValueById(fundingRequest.SelectedVehicleId.Value, token);
                    //decimal vehicleValue = selectedVehicle.VehicleValue;

                    //var selectedProperty = await _unitOfWork.AqarDetail.FindFirstAsync(x => x.Id == fundingRequest.AqarDetailId, token);

                    userCrdtAsses.AssessmentSuccess = true;
                    Serilog.Log.Information("Credit Assessment SUCCESS (Final) for ProviderId {ProviderId}, ClientId {ClientId}: " +
                        "All checks passed. AssessmentId={AssessmentId}",
                        request.providerId, user.ClientId, assessment.CreditAssessment.Id);
                    await SaveUserCreditAssessment(unitOfWork, output, assessment, userCrdtAsses, token);
                }

                try
                {
                    if (output.Count > 0)
                    {
                        await unitOfWork.CompleteAsync(token);
                    }
                }
                catch (Exception ex)
                {
                    Serilog.Log.Error(ex, $"Error saving credit assessments for clientid {user.ClientId}: {ex.Message}");
                }

                return output;
            }

        #region private
        private static async Task SaveUserCreditAssessment(IUnitOfWork unitOfWork, List<CreditAssessmentProvidersOutputDto> output, CreditAssessmentDTO assessment, UserCreditAssessment userCrdtAsses, CancellationToken token)
        {
            await unitOfWork.UserCreditAssessment.AddAsync(userCrdtAsses, token);
            output.Add(new CreditAssessmentProvidersOutputDto { ProviderId = assessment.CreditAssessment.ProviderId, IsEligible = userCrdtAsses.AssessmentSuccess == true });
        }
        private static UserCreditAssessment CreateUserCreditAssessment(
            CheckFinalUserElegibilityForProviderQuery request,
            User user,
            InquiryRequest inquiry,
            bool isSaudi,
            long creditAssessmentId,
            string userId)
        {
            return new UserCreditAssessment(
                inquiry.Id,
                request.fundingRequestId,
                request.providerId,
                request.externalId,
                user.ClientId,
                user.ClientTypeId,
                isSaudi,
                request.productTypeId,
                creditAssessmentId,
                userId);
        }

        private static UserCreditAssessment CreateUserCreditAssessment(
              CheckInitialUserElegibilityForProviderQuery request,
              User user,
              InquiryRequest inquiry,
              bool isSaudi,
              long creditAssessmentId,
              string userId)
        {
            return new UserCreditAssessment(
                inquiry.Id,
                request.fundingRequestId,
                request.providerId,
                request.externalId,
                user.ClientId,
                user.ClientTypeId,
                isSaudi,
                request.productTypeId,
                creditAssessmentId,
                userId);
        }

        /// <summary>
        /// Tries to parse DateOfBirth from Yakeen, handling multiple formats:
        /// - "dd-MM-yyyy" (e.g., "15-08-1984")
        /// - "yyyy-MM" (e.g., "1984-08") - uses first day of month as fallback
        /// </summary>
        private static bool TryParseDateOfBirth(string dateOfBirth, out DateTime result)
        {
            result = default;

            if (string.IsNullOrWhiteSpace(dateOfBirth))
                return false;

            if (DateTime.TryParseExact(dateOfBirth, "dd-MM-yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
            {
                return true;
            }

            if (DateTime.TryParseExact(dateOfBirth, "yyyy-MM",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
            {
                result = new DateTime(result.Year, result.Month, 1);
                return true;
            }

            if (DateTime.TryParseExact(dateOfBirth, "yyyy/MM",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
            {
                result = new DateTime(result.Year, result.Month, 1);
                return true;
            }

            return false;
        }

        private static bool TryParseDateOfBirthWithHijra(string dateOfBirth, out DateTime result)
        {
            result = default;

            try
            {
                if (string.IsNullOrWhiteSpace(dateOfBirth))
                    return false;

                // Format: yyyy-MM
                if (DateTime.TryParseExact(
                        dateOfBirth,
                        "yyyy-MM",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out var tempDate))
                {
                    var umAlQura = new UmAlQuraCalendar();

                    result = umAlQura.ToDateTime(
                        tempDate.Year,
                        tempDate.Month,
                        1,
                        0, 0, 0, 0);

                    return true;
                }
                if (DateTime.TryParseExact(
                        dateOfBirth,
                        "dd-MM-yyyy",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out tempDate))
                {
                    var umAlQura = new UmAlQuraCalendar();

                    result = umAlQura.ToDateTime(
                        tempDate.Year,
                        tempDate.Month,
                        1,
                        0, 0, 0, 0);

                    return true;
                }

                // Format: yyyy/MM
                if (DateTime.TryParseExact(
                        dateOfBirth,
                        "yyyy/MM",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out tempDate))
                {
                    var umAlQura = new UmAlQuraCalendar();

                    result = umAlQura.ToDateTime(
                        tempDate.Year,
                        tempDate.Month,
                        1,
                        0, 0, 0, 0);

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex,
                    "Error converting Hijri DOB to Gregorian. DOB: {DOB}",
                    dateOfBirth);

                return false;
            }
        }

        #endregion

    }
}