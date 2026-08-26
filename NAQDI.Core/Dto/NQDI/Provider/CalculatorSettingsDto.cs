using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Dto.NQDI.Provider
{
    public class CalculatorSettingsDto
    {
        public int JobSectorId { get; set; }
        public int? MilitaryJobTitleId { get; set; }
        public long Id { get; set; }
        public int ClientTypeId { get; set; }
        public decimal? Pl_FlatRate { get; set; }
        public decimal? Al_FlatRate { get; set; }
        public decimal? Ml_FlatRate { get; set; }
        public decimal FromSalaryRange { get; set; }
        public decimal ToSalaryRange { get; set; }
        public List<int> CalculatorSettingMilitaryJobTitleIds { get; set; }
    }
}
