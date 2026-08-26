using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities. Funding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities. Providers
{
    [Table(nameof(ProviderType), Schema = "Prv")]
    public class ProviderType : LookupEntity
    {
      
    }
}
