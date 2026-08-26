using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups
{
    [Table(nameof(ErrorCode))]
    public class ErrorCode
    {
        [Key]
        public string Code { get; set; }
        [StringLength(250)]
        public string EnglishText { get; set; }
        [StringLength(250)]
        public string ArabicText { get; set; }
        public string EnglishDescription { get; set; }
        public string ArabicDescription { get; set; }
    }
}
