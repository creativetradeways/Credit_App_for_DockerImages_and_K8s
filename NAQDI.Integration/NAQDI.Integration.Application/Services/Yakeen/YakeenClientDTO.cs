using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Application.Services.Yakeen
{
    public class YakeenClientDTO
    {
        public string ClientId { get; set; }
        public string DateOfBirth { set; get; }
        public string FirstNameAr { set; get; }
        public string MiddelNameAr { set; get; }
        public string FatherNameT { set; get; }
        public string FamilyNameT { set; get; }
        public string LastNameAr { set; get; }
        public string FirstNameT { set; get; }
        public string GrandFatherNameT { get; set; }
        public string NationalityCode { set; get; }
        public string GenderCode { set; get; }
        public string SexDescAr { get; set; }
        public string SexDescEn { get; set; }
        public string MaritalStatusDescAr { set; get; }
        public string MaritalStatusDescEn { get; set; }
        public string IdIssuePlaceDescEN { set; get; }
        public string IdIssuePlaceDescAR { set; get; }
        public bool Expired { set; get; }
        public string IdIssueDate { set; get; }
        public string IdExpirationDate { get; set; }
        public int ClientIDTypeCode { set; get; }

        public string MaritalStatusCode { get; set; }
        public string SexCode { get; set; }

    }
}
