using CREDIT.Core.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Entities.Providers
{
    [Table(nameof(CommissionType), Schema = "Prv")]
    public class CommissionType : LookupEntity
    {

    }
}
