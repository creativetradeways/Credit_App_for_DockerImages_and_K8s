using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAQDI.Core.Entities.Base;
using NAQDI.Core.Entities.PropertyLoan.Inquiry;

namespace NAQDI.Core.Entities.Aqar
{
    [Table("AqarRequest")]
    public class AqarRequest : AuditEntity
    {
        public string ReferenceId { set; get; }
        public string ExternalId { set; get; }
        public string ClientId { set; get; }
        public string PropertyTypeCode { set; get; }
        public int PropertyCityId { set; get; }
        public List<AqarResponse> AqarResponse { set; get; }


        [ForeignKey(nameof(InquiryRequest))]
        public long InquiryRequestId { get; set; }
        public InquiryRequest InquiryRequest { get; set; }
    }
}
