using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.CREDIT.Funding.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Entities.CREDIT.Lookups.Credit
{ 

    [Table(nameof(FeesType), Schema = "LkpCrd")]
    public class FeesType : LookupEntity
    {
        public ICollection<FundingFees> FundingFees { set; get; }
    }
}
