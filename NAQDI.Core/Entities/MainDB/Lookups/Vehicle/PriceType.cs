using CREDIT.Core.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Entities.CREDIT.Lookups.Vehicle
{ 
    [Table(nameof(PriceType), Schema = "LkpVcl")]
    public class PriceType : LookupEntity
    {

    }
}
