using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities. Lookups
{
    [Table(nameof(ClientIdType), Schema = "Lkp")]
    public class ClientIdType : LookupEntity
    {
    }
}
