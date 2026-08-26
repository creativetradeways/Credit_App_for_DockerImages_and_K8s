using CREDIT.Integration.Core.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Entities.Integeration.Nafath
{
    [Table(nameof(NafathRequest), Schema = "Intg")]
    public class NafathRequest : AuditEntity
    {

        [StringLength(10)]
        public string NationalId { set; get; }
        public string Service { set; get; }
        public string RequestId { set; get; } 
        public string TransId { set; get; }
        public string Random { set; get; }
        public string Status { set; get; }
        public string Token { set; get; } 


    }
}
