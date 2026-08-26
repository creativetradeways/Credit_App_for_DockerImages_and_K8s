using CREDIT.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities. Lookups
{
	[Table(nameof(MilitaryJobTitleRiaydhBankMapping), Schema = "Lkp")]
	public class MilitaryJobTitleRiaydhBankMapping
	{                
        public int MilitaryJobTitleId { get; set; }
        public int MilitaryJobTitleRiaydhBankId { get; set; }
	}
}