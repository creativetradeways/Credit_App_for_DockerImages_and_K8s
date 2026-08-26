namespace CREDIT.Integration.Core.Entities.Base
{
    public interface IFullAuditEntity : IAuditEntity, IFullAudit
    {

    }

    public interface IFullAuditEntity<TKey> : IAuditEntity<TKey>, IFullAudit
    {

    }

    public interface IFullAudit : ISoftDelete, IAudit
    {
    }
}
