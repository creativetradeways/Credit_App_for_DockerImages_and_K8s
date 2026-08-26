using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Funding.Input
{
    public class GenerateAgreementInput
    {
        public string ClientName { set; get; }
        public string Nationality { set; get; }
        public string BirthDate { set; get; }
        public string Phone { set; get; }
        public string Address { set; get; }
        public string ProviderName { set; get; }
        public string ProviderNameEn { set; get; }
        public string ProviderCR { set; get; }
        public string ProviderAddress { set; get; }
        public string ProductName { set; get; }
        public string ProductDesc { set; get; }
        public DateTime StartDate { set; get; }
        public DateTime EndDate { set; get; }
        public DateTime CreatedDate { set; get; }

    }
}
