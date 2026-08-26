using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Dto.Integeration.Simah.InPut
{
    public class SimahInputDTO
    {
        public string ClientId { get; set; }
        public string ClientDOB { get; set; }
        public decimal? Amount { get; set; }
        public decimal? TotalMonthlyIncome { get; set; }
        public string UserId { get; set; }
        public int? ProductType { get; set; } // Simah product type: 8=CRC, 34=PLN, 31=MTG, 60=VIN
    }
        public class SimahRequestInputDTO
    {
        public int productType { get; set; } = 23;
        public decimal amount { get; set; }
        public List<Applicant> applicants { get; set; }
        public bool accept { get; set; }
        public string referenceNumber { get; set; }
    }

    public class Applicant
    {
        public IdentityInfo identityInfo { get; set; }
        public DemographicInfo demographicInfo { get; set; }
    }

    public class DemographicInfo
    {
        public bool isHijriIDExpiryDate { get; set; }
        public string idExpiryDate { get; set; }
        public int nationality { get; set; }
        public int maritalStatus { get; set; }
        public bool isHijriDateOfBirth { get; set; }
        public string dateOfBirth { get; set; }
        public string firstName { get; set; }
        public int gender { get; set; }
        public string familyName { get; set; }
        public int applicantType { get; set; } = 1;
        public decimal totalMonthlyIncome { get; set; }
        public string mobileNumber { get; set; }
        public int city { get; set; } = 436;
    }

    public class IdentityInfo
    {
        public int idType { get; set; }
        public string idNumber { get; set; }
    }

    


}
