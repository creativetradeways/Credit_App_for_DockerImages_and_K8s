using System;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Helpers
{
    public interface ICacheHandler<TYpe>
    {
        Task<TYpe> GetOrCreate(object key, TYpe value, DateTime? expiration);
        Task Set(object key, TYpe value, DateTime expiration);
        Task Remove(object key);
        Task<TYpe> Get(object key);
    }
}
