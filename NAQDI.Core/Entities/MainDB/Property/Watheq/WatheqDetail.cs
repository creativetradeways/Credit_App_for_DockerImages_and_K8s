using CREDIT.Core.Entities.Base; 
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Entities.Watheq
{
    [Table("WatheqDetails", Schema ="Prp")]
    public class WatheqDetail : AuditEntity
    {
        public string SaqNo { set; get; }
        public string OwnerNationalId { set; get; }
        public string IdType { set; get; }
        public string Request { get; set; }
        public string DeedStatus { get; set; }
        public virtual DeedDetail DeedDetails { set; get; }
        public virtual CourtDetail CourtDetails { set; get; }
        public virtual DeedInfo DeedInfo { set; get; }
        public virtual List<OwnerDetail> OwnerDetails { set; get; }
        public virtual DeedLimitsDetail DeedLimitsDetails { set; get; }
        public virtual RealEstateDetail RealEstateDetails { set; get; }

    }
}
