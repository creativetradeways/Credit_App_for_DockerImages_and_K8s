using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities.Base
{
    public interface IBaseTransactionEntity
    {
        [Column(Order = 0)]
        string Id { get; set; }
    }

    public interface IEntity
    {
        [Column(Order = 0)]
        long Id { get; set; }
    }
    public interface IEntity<TKey>
    {
        [Column(Order = 0)]
        TKey Id { get; set; }
    }
}
