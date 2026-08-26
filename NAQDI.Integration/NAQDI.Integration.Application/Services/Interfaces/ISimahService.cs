using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Dto.Integeration.Simah.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Simah.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Application.Services.Interfaces
{
    public interface ISimahService
    {
        Task<BaseOutput<SimahClient>> GetClientSimahReport(SimahInputDTO input, CancellationToken t);
        //Task<SimahClient> GetClientSimahReportFromDB(string ClientId, CancellationToken t);
        Task<SimahClient> GetClientSimahReportById(int Id, CancellationToken t);
        Task<List<SimahClient>> GetAllClientSimahReportsFromDB(string ClientId, CancellationToken t);
        //Task<SimahClient> GetClientSimahObject(SimahInputDTO input, CancellationToken t);
    }
}