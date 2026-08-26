using CREDIT.Core.Entities.Lookups;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CREDIT.Core.Entities. Providers
{
    [Table(nameof(CreditAssessmentJobSector), Schema = "Prv")]
    public class CreditAssessmentJobSector
    {
        //public long ProviderId { get; set; }
        //public virtual Provider Provider { get; set; }

        [ForeignKey(nameof(JobSector))]
        public int JobSectorId { get; set; }
        public virtual JobSector JobSector { get; set; }


        [ForeignKey(nameof(CreditAssessment))]
        public long CreditAssessmentId { get; set; }
		[JsonIgnore]
		public virtual CreditAssessment CreditAssessment { get; set; }
	}
}
