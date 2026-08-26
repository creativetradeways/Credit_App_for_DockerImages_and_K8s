using CREDIT.Core.Entities.Lookups;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CREDIT.Core.Entities. Providers
{
    [Table(nameof(CreditAssessmentMilitaryJobTitles), Schema = "Prv")]
    public class CreditAssessmentMilitaryJobTitles
    {

        [ForeignKey(nameof(MilitaryJobTitle))]
        public int MilitaryJobTitleId { get; set; }
        public virtual MilitaryJobTitle MilitaryJobTitle { get; set; }


        [ForeignKey(nameof(CreditAssessment))]
        public long CreditAssessmentId { get; set; }
		[JsonIgnore]
		public virtual CreditAssessment CreditAssessment { get; set; }
	}
}
