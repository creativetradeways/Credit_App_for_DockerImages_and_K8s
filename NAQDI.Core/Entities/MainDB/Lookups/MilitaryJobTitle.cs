using CREDIT.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities. Lookups
{
	[Table(nameof(MilitaryJobTitle), Schema = "Lkp")]
	public class MilitaryJobTitle : LookupEntity
	{
		public int? RetirementAge { get; set; }
	}
}
