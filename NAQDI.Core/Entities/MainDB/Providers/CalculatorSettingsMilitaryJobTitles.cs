using CREDIT.Core.Entities.Lookups;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CREDIT.Core.Entities.Providers
{
    [Table(nameof(CalculatorSettingsMilitaryJobTitles), Schema = "Prv")]
    public class CalculatorSettingsMilitaryJobTitles
    {
        [ForeignKey(nameof(CalculatorSettings))]
        public long CalculatorSettingId { get; set; }
        [JsonIgnore]
        public virtual CalculatorSettings CalculatorSettings { get; set; }

        [ForeignKey(nameof(MilitaryJobTitle))]
        public int MilitaryJobTitleId { get; set; }
        [JsonIgnore]
        public virtual MilitaryJobTitle MilitaryJobTitle { get; set; }

    }
}
