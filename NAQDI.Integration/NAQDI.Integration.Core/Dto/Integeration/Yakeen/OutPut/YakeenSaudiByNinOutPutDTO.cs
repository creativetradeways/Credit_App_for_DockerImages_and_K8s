using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut
{
    public class YakeenSaudiOrNonSauidiByNinOutPutDTO
    {
        public long? YakeenClientId { get; set; }
        public personBasicInfo personBasicInfo { get; set; }

        public PersonIdInfo personIdInfo { get; set; }
    }
    public class personBasicInfo
    {
        public string sexDescAr { get; set; }
        public string maritalStatusDescAr { get; set; }
        public string sexDescEn { get; set; }
        public string grandFatherNameT { get; set; }
        public string familyNameT { get; set; }
        public string maritalStatusDescEn { get; set; }
        public string firstNameT { get; set; }
        public string fatherNameT { get; set; }
        public string maritalStatusCode { get; set; }
        public string sexCode { get; set; }
        public string nationalityCode { get; set; }


    }
    public class PersonIdInfo
    {
        public string idIssueDate { get; set; }
        public string idExpirationDate { get; set; }
        public string idIssuePlaceDescEN { get; set; }
        public string idIssuePlaceDescAR { get; set; }
        public int Id { get; set; }
        public string DateOfBirth { set; get; }


    }
}
