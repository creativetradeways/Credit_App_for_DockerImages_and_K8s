using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Repositories.Departments;
using CREDIT.Auth.Infrastructure.Data;
using CREDIT.Auth.Infrastructure.Repositories.Base;
using CREDIT.Core.Enum;
using Microsoft.EntityFrameworkCore;

namespace CREDIT.Auth.Infrastructure.Repositories.Department
{
    public class DepartmentRepository : Repository<GenericEnums>, IDepartmentRepository
    {
        private readonly DbSet<Core.Entities.Departments.Department> _dbSet;
        private readonly GlobalInfo _globalInfo;
        public DepartmentRepository(NAQDIAuthContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = context.Set<Core.Entities.Departments.Department>();
            this._globalInfo = globalInfo;
        }

        public async Task<IList<GenericEnums>> GetDepartmentsList(CancellationToken token)
        {
            var list = await context.Departments
                .Select(d => new GenericEnums
                {
                    Id = Convert.ToString(d.Id),
                    Value = d.NameEn,    
                })
                .ToListAsync(token);

            return list;
        }



    }
}
