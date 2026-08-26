using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Dto.Integeration.Simah.OutPut
{
    public class SimahResponseOutPutDTO
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("isSuccess")]
        public bool IsSuccess { get; set; }

        [JsonProperty("data")]
        public List<Datum> Data { get; set; }
    }

    public class Datum
    {
        [JsonProperty("creditInstrumentDetails")]
        public List<CreditInstrumentDetail> creditInstrumentDetails { get; set; }
        [JsonProperty("primaryDefaults")]
        public List<PrimaryDefault> primaryDefaults { get; set; }
        [JsonProperty("bouncedCheques")]
        public List<BouncedCheque> bouncedCheques { get; set; }
        [JsonProperty("judgements")]
        public List<Judgement> judgements { get; set; }
        [JsonProperty("employers")]
        public List<Employer> employers { get; set; }
        [JsonProperty("summaryInfo")]
        public SummaryInfo summaryInfo { get; set; }
        [JsonProperty("score")]
        public List<Score> score { get; set; }
    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Address
    {
        public string adrsDateLoaded { get; set; }
        public AdrsAddressTypes adrsAddressTypes { get; set; }
        public object adrsAddressLineFirstDescAr { get; set; }
        public string adrsAddressLineFirstDescEn { get; set; }
        public object adrsAddressLineSecondDescAr { get; set; }
        public string adrsAddressLineSecondDescEn { get; set; }
        public string adrsPOBox { get; set; }
        public string adrsPostalCode { get; set; }
        public string adrsCityDescAr { get; set; }
        public string adrsCityDescEn { get; set; }
        public NationalAddress nationalAddress { get; set; }
    }

    public class AdrsAddressTypes
    {
        public int addressID { get; set; }
        public string addressTypeCode { get; set; }
        public string addressNameAR { get; set; }
        public string addressNameEN { get; set; }
    }

    public class AvailableDemographicsInfo
    {
        public string demIDNumber { get; set; }
        public DemIDType demIDType { get; set; }
        public string demIDExpiryDate { get; set; }
        public DemApplicantType demApplicantType { get; set; }
        public string demCustomerName { get; set; }
        public string demFamilyName { get; set; }
        public string demFirstName { get; set; }
        public string demSecondName { get; set; }
        public string demThirdName { get; set; }
        public string demCustomerNameAr { get; set; }
        public string demFamilyNameAr { get; set; }
        public string demFirstNameAr { get; set; }
        public string demSecondNameAr { get; set; }
        public string demThirdNameAr { get; set; }
        public string demDateOfBirth { get; set; }
        public string demGender { get; set; }
        public DemMaritalStatus demMaritalStatus { get; set; }
        public DemNationality demNationality { get; set; }
    }

    public class CiConsumerSecurityType
    {
        public string consumerSecurityTypeDescEn { get; set; }
        public string consumerSecurityTypeDescAr { get; set; }
        public string consumerSecurityTypeCode { get; set; }
    }

    public class CiCreditor
    {
        public string memberCode { get; set; }
        public string memberNameEN { get; set; }
        public string memberNameAR { get; set; }
    }

    public class CiPaymentFrequency
    {
        public string paymentFrequencyCodeDescEn { get; set; }
        public string paymentFrequencyCodeDescAr { get; set; }
        public string paymentFrequencyCodeName { get; set; }
    }

    public class CiProductTypeDesc
    {
        public int productId { get; set; }
        public string code { get; set; }
        public string textEn { get; set; }
        public string textAr { get; set; }
    }

    public class CiSalaryAssignmentFlag
    {
        public string salaryAssignmentFlagDescEn { get; set; }
        public string salaryAssignmentFlagDescAr { get; set; }
        public string salaryAssignmentFlagCode { get; set; }
    }

    public class CiStatus
    {
        public string creditInstrumentStatusCode { get; set; }
        public string creditInstrumentStatusDescAr { get; set; }
        public string creditInstrumentStatusDescEn { get; set; }
    }

    public class CiSubProduct
    {
        public string nameEn { get; set; }
        public string nameAr { get; set; }
        public string code { get; set; }
    }

    public class ConNumberTypes
    {
        public string contactNumberTypeCode { get; set; }
        public string contactNumberTypeDescriptionAr { get; set; }
        public string contactNumberTypeDescriptionEn { get; set; }
    }

    public class Contact
    {
        public ConNumberTypes conNumberTypes { get; set; }
        public string conCode { get; set; }
        public string conAreaCode { get; set; }
        public string conPhoneNumber { get; set; }
        public string conExtension { get; set; }
    }

    public class CreditInstrumentDetail
    {
        [JsonProperty("ciCreditor")]
        public CiCreditor ciCreditor { get; set; }
        [JsonProperty("ciProductTypeDesc")]
        public CiProductTypeDesc ciProductTypeDesc { get; set; }
        [JsonProperty("ciAccountNumber")]
        public string ciAccountNumber { get; set; }
        [JsonProperty("ciLimit")]
        public decimal ciLimit { get; set; }
        [JsonProperty("ciIssuedDate")]
        public string ciIssuedDate { get; set; }
        [JsonProperty("ciExpirationDate")]
        public string ciExpirationDate { get; set; }
        [JsonProperty("ciStatus")]
        public CiStatus ciStatus { get; set; }
        [JsonProperty("ciClosingDate")]
        public string ciClosingDate { get; set; }
        [JsonProperty("ciTenure")]
        public int ciTenure { get; set; }
        [JsonProperty("ciPaymentFrequency")]
        public CiPaymentFrequency ciPaymentFrequency { get; set; }
        [JsonProperty("ciInstallmentAmount")]
        public decimal ciInstallmentAmount { get; set; }
        [JsonProperty("ciSalaryAssignmentFlag")]
        public CiSalaryAssignmentFlag ciSalaryAssignmentFlag { get; set; }
        [JsonProperty("ciConsumerSecurityType")]
        public CiConsumerSecurityType ciConsumerSecurityType { get; set; }
        [JsonProperty("ciOutstandingBalance")]
        public double ciOutstandingBalance { get; set; }
        [JsonProperty("ciPastDue")]
        public double ciPastDue { get; set; }
        [JsonProperty("ciLastAmountPaid")]
        public double ciLastAmountPaid { get; set; }
        [JsonProperty("ciLastPaymentDate")]
        public string ciLastPaymentDate { get; set; }
        [JsonProperty("ciAsOfDate")]
        public string ciAsOfDate { get; set; }
        [JsonProperty("ciNextDueDate")]
        public string ciNextDueDate { get; set; }
        [JsonProperty("ciSummary")]
        public string ciSummary { get; set; }
        [JsonProperty("ciBalloonPayment")]
        public string ciBalloonPayment { get; set; }
        [JsonProperty("ciDownPayment")]
        public double ciDownPayment { get; set; }
        [JsonProperty("ciDispensedAmount")]
        public double ciDispensedAmount { get; set; }
        [JsonProperty("ciMaxInstalmentAmount")]
        public double ciMaxInstalmentAmount { get; set; }
        [JsonProperty("ciSubProduct")]
        public CiSubProduct ciSubProduct { get; set; }
        [JsonProperty("multiInstalmentDetails")]
        public List<object> multiInstalmentDetails { get; set; }
        [JsonProperty("jointApplicantDetail")]
        public object jointApplicantDetail { get; set; }
        [JsonProperty("ciAverageInstallmentAmount")]
        public string ciAverageInstallmentAmount { get; set; }
        [JsonProperty("ciNumberOfApplicants")]
        public string ciNumberOfApplicants { get; set; }
        [JsonProperty("jointApplicantFlag")]
        public JointApplicantFlag jointApplicantFlag { get; set; }
    }

    public class DemApplicantType
    {
        public int applicantTypeID { get; set; }
        public string applicantTypeCode { get; set; }
        public string applicantTypeNameEN { get; set; }
        public string applicantTypeNameAR { get; set; }
    }

    public class DemIDType
    {
        public int typeID { get; set; }
        public string typeNameEN { get; set; }
        public string typeNameAR { get; set; }
        public string idTypeCode { get; set; }
    }

    public class DemMaritalStatus
    {
        public int matrialStatusId { get; set; }
        public string statusNameEN { get; set; }
        public string statusNameAR { get; set; }
        public string maritalStatusCode { get; set; }
    }

    public class DemNationality
    {
        public int couid { get; set; }
        public string couNameEN { get; set; }
        public string couNameAR { get; set; }
        public string couCode { get; set; }
    }

    public class DisclerText
    {
        public string discTextDescAr { get; set; }
        public string discTextDescEn { get; set; }
    }

    public class EmpAddress
    {
        public object adrsDateLoaded { get; set; }
        public AdrsAddressTypes adrsAddressTypes { get; set; }
        public string adrsAddressLineFirstDescAr { get; set; }
        public string adrsAddressLineFirstDescEn { get; set; }
        public string adrsAddressLineSecondDescAr { get; set; }
        public string adrsAddressLineSecondDescEn { get; set; }
        public string adrsPOBox { get; set; }
        public string adrsPostalCode { get; set; }
        public string adrsCityDescAr { get; set; }
        public string adrsCityDescEn { get; set; }
        public NationalAddress nationalAddress { get; set; }
    }

    public class Employer
    {
        public string empEmployerNameDescAr { get; set; }
        public string empEmployerNameDescEn { get; set; }
        public string empOccupationDescAr { get; set; }
        public string empOccupationDescEn { get; set; }
        public string empDateOfEmployment { get; set; }
        public string empDateLoaded { get; set; }
        public int empIncome { get; set; }
        public int empTotalIncome { get; set; }
        public EmpAddress empAddress { get; set; }
        public EmpStatusType empStatusType { get; set; }
    }

    public class EmpStatusType
    {
        public string employerStatusTypeCode { get; set; }
        public string employerStatusTypeDescAr { get; set; }
        public string employerStatusTypeDescEn { get; set; }
    }

    public class JointApplicantFlag
    {
        public string code { get; set; }
        public string textEn { get; set; }
        public string textAr { get; set; }
    }

    public class MemberType
    {
        public int id { get; set; }
        public string code { get; set; }
        public string nameAr { get; set; }
        public string name { get; set; }
    }

    public class NationalAddress
    {
        public object buildingNumber { get; set; }
        public object streetAr { get; set; }
        public object streetEn { get; set; }
        public object districtAr { get; set; }
        public object districtEn { get; set; }
        public object additionalNumber { get; set; }
        public object unitNumber { get; set; }
    }

    public class OtherReason
    {
        public string enquiryReasonCodeDescEn { get; set; }
        public string enquiryReasonCodeDescAr { get; set; }
        public string enquiryReasonCodeName { get; set; }
    }

    public class PDefaultStatuses
    {
        public string defaultStatusDescEn { get; set; }
        public string defaultStatusDescAr { get; set; }
        public string defaultStatusCode { get; set; }
    }

    public class PDefCreditor
    {
        public string memberCode { get; set; }
        public string memberNameEN { get; set; }
        public string memberNameAR { get; set; }
    }

    public class PDefProductTypeDesc
    {
        public int productId { get; set; }
        public string code { get; set; }
        public string textEn { get; set; }
        public string textAr { get; set; }
    }

    public class PreEnqType
    {
        public string enqTypeCode { get; set; }
        public string enqTypeDescriptionAr { get; set; }
        public string enqTypeDescriptionEn { get; set; }
    }

    public class PrevEnqEnquirer
    {
        public string memberCode { get; set; }
        public string memberNameEN { get; set; }
        public string memberNameAR { get; set; }
    }

    public class PrevEnqProductTypeDesc
    {
        public int productId { get; set; }
        public string code { get; set; }
        public string textEn { get; set; }
        public string textAr { get; set; }
    }

    public class PrevEnquiry
    {
        public string prevEnqDate { get; set; }
        public PreEnqType preEnqType { get; set; }
        public PrevEnqEnquirer prevEnqEnquirer { get; set; }
        public string prevEnqMemberRef { get; set; }
        public string prevEnquirerName { get; set; }
        public string prevEnquirerNameAr { get; set; }
        public PrevEnqProductTypeDesc prevEnqProductTypeDesc { get; set; }
        public double prevEnqAmount { get; set; }
        public OtherReason otherReason { get; set; }
    }

    public class PrimaryDefault
    {
        public PDefProductTypeDesc pDefProductTypeDesc { get; set; }
        public string pDefAccountNo { get; set; }
        public PDefCreditor pDefCreditor { get; set; }
        public string pDefDateLoaded { get; set; }
        public double pDefOriginalAmount { get; set; }
        public decimal pDefOutstandingBalance { get; set; }
        public PDefaultStatuses pDefaultStatuses { get; set; }
        public string pDefSetteledDate { get; set; }
    }

    public class ProvidedDemographicsInfo
    {
        public string demIDNumber { get; set; }
        public DemIDType demIDType { get; set; }
        public string demIDExpiryDate { get; set; }
        public DemApplicantType demApplicantType { get; set; }
        public string demCustomerName { get; set; }
        public string demFamilyName { get; set; }
        public string demFirstName { get; set; }
        public string demSecondName { get; set; }
        public string demThirdName { get; set; }
        public string demCustomerNameAr { get; set; }
        public string demFamilyNameAr { get; set; }
        public string demFirstNameAr { get; set; }
        public string demSecondNameAr { get; set; }
        public string demThirdNameAr { get; set; }
        public string demDateOfBirth { get; set; }
        public string demGender { get; set; }
        public DemMaritalStatus demMaritalStatus { get; set; }
        public DemNationality demNationality { get; set; }
    }

    public class ReasonCode
    {
        public string scoreReasonCodeName { get; set; }
        public string scoreReasonCodeDescAr { get; set; }
        public string scoreReasonCodeDescEn { get; set; }
    }

    public class ReportDetails
    {
        public string reportDate { get; set; }
        public string enquiryType { get; set; }
        public string productType { get; set; }
        public string enquiryNumber { get; set; }
        public string numberOfApplicants { get; set; }
        public string accountType { get; set; }
        public string referenceNumber { get; set; }
        public string amount { get; set; }
        public MemberType memberType { get; set; }
        public Status status { get; set; }
    }

    public class Score
    {
        public int score { get; set; }
        public List<ReasonCode> reasonCodes { get; set; }
        public ScoreCard scoreCard { get; set; }
        public int minimumScore { get; set; }
        public int maximumScore { get; set; }
        public int scoreIndex { get; set; }
        public object error { get; set; }
    }

    public class ScoreCard
    {
        public string scoreCardCode { get; set; }
        public string scoreCardDescAr { get; set; }
        public string scoreCardDescEn { get; set; }
    }

    public class Status
    {
        public int id { get; set; }
        public string code { get; set; }
        public string nameAr { get; set; }
        public string name { get; set; }
    }

    public class SummaryInfo
    {
        public int summActiveCreditInstruments { get; set; }
        public int summDefaults { get; set; }
        public string summEarliestIssueDate { get; set; }
        public double summTotalLimits { get; set; }
        public int summTotalGuaranteedLimits { get; set; }
        public double summTotalLiablilites { get; set; }
        public int summTotalGuaranteedLiablilites { get; set; }
        public double summTotalDefaults { get; set; }
        public double summCurrentDelinquentBalance { get; set; }
        public int summPreviousEnquires { get; set; }
        public int summPreviousEnquiresThisMonth { get; set; }
        public int summGuaranteedCreditInstruments { get; set; }
    }

    public class BouncedCheque
    {
        public string bcCheqDateLoaded { get; set; }
        public CiProductTypeDesc bcProductTypeDesc { get; set; }
        public CiCreditor bcCreditor { get; set; }
        public string bcChequeNumber { get; set; }
        public double bcBalance { get; set; }
        public double bcOutstandingBalance { get; set; }
        public PDefaultStatuses bcDefaultStatuses { get; set; }
        public string bcSetteledDate { get; set; }
    }

    public class Judgement
    {
        public string executionDate { get; set; }
        public string resolutionNumber { get; set; }
        public string cityNameEn { get; set; }
        public string cityNameAr { get; set; }
        public string courtNameEn { get; set; }
        public string courtNameAr { get; set; }
        public string legalCaseNumber { get; set; }
        public string loadedDate { get; set; }
        public string originalClaimedAmount { get; set; }
        public string outstandingBalance { get; set; }
        public string settlementDate { get; set; }
        public string statusNameEn { get; set; }
        public string statusNameAr { get; set; }
        public string executionType { get; set; }
        public string statusCode { get; set; }
        public string cityCode { get; set; }
    }


}
