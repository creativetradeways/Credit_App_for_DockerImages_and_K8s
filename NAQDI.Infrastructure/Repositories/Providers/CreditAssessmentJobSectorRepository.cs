using CREDIT.Core;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Providers;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace CREDIT.Infrastructure.Repositories.Providers
{
	public class CreditAssessmentJobSectorRepository : Repository<CreditAssessmentJobSector>, ICreditAssessmentJobSectorRepository
	{
		private readonly DbSet<CreditAssessmentJobSector> _dbSet;
		private readonly GlobalInfo _globalInfo;
		private readonly AppSettingsConfiguration _settings;

		public CreditAssessmentJobSectorRepository(NaqdiContext econtext, GlobalInfo globalInfo,
			AppSettingsConfiguration settings) : base(econtext)
		{
			_dbSet = Context.Set<CreditAssessmentJobSector>();
			_globalInfo = globalInfo;
			_globalInfo = globalInfo;
			_settings = settings;
		}
		public void DetachJobSectors(ICollection<CreditAssessmentJobSector> jobSectors)
		{
			foreach (var jobSector in jobSectors)
			{
				Context.Entry(jobSector).State = EntityState.Detached;
			}
		}
	}
}
