using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Repositories.Base;

namespace NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Approval
{
    public interface INationalityRepository : IRepository<Nationality>
    {
        Nationality GetByCode(string code);
    }
}
