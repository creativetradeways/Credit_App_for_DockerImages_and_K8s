using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Repositories.Base;
using System.Collections.Generic;

namespace CREDIT.Core.Repositories.Providers
{
	public interface ICreditAssessmentJobSectorRepository : IRepository<CreditAssessmentJobSector>
	{
		public void DetachJobSectors(ICollection<CreditAssessmentJobSector> jobSectors);
	}
}
