using NAQDI.Core.Entities.Base;
using NAQDI.Core.Entities.PropertyLoan.Funding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.Core.Entities.Aqar
{

    [Table("AqarProvider")]
    public class AqarProvider : FullAuditEntity
    {
        [StringLength(50)]
        public string NameAr { set; get; }
        [StringLength(50)]
        public string NameEn { set; get; }

        [StringLength(10)]
        public string Key { get; set; }
        
        [StringLength(500)]
        public string ServiceUrl { set; get; }       

        [StringLength(250)]
        public string Token { set; get; }        
        public bool IsActive { get; set; }
        public string Email { set; get; }
        public string PhoneNumber { set; get; }  
    }
}
