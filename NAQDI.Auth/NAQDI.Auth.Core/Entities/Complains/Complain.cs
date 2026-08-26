
using CREDIT.Auth.Core.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Entities.Complains
{
    [Table(nameof(Complain))]
    public class Complain : AuditEntity
    {
        public string Name { set; get; }
        public string Email { set; get; }
        public string Phone { set; get; }
        public int ProductType { set; get; }
        public string Text { set; get; }

    }
}
