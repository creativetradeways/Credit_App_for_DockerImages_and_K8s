using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities.CREDIT.Lookups.Vehicle
{
    [Table(nameof(VehicleMarketPlace), Schema = "LkpVcl")]
    public class VehicleMarketPlace : LookupEntity
    {
    }
}
