using System.ComponentModel.DataAnnotations;

namespace CREDIT.Application.DTO.Dto.RacCriteria.Input
{
    public class DelinquencyRuleInput
    {
        [Required(ErrorMessage = "Time Period is required")]
        [StringLength(50)]
        public string TimePeriod { get; set; } // "Past 1 month", "Past 3 months", "Past 6 months", "Past 12 months"

        [Required(ErrorMessage = "Bucket is required")]
        [StringLength(20)]
        public string Bucket { get; set; } // "30d", "60d", "90d", "120d", "150d", "180+"

        [Required(ErrorMessage = "Min Occurrences is required")]
        public int? MinOccurrences { get; set; }
    }
}
