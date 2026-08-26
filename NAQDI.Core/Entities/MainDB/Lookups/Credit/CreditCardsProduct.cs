using CREDIT.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities.CREDIT.Lookups.Credit
{
    [Table(nameof(CreditCardsProduct), Schema = "LkpCrd")]
    public class CreditCardsProduct : LookupEntity
    {
    }
}
