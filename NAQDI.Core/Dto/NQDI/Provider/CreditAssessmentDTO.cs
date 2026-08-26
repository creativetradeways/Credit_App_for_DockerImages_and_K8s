using CREDIT.Core.Entities.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Dto.NQDI.Provider
{
    public class CreditAssessmentDTO
    {
        public CreditAssessment CreditAssessment { get; set; }
        public List<CreditAssessmentJobSector> CreditAssessmentJobSectors { get; set; }
        public List<CreditAssessmentMilitaryJobTitles> CreditAssessmentMilitaryJobTitles { get; set; } = new();
    }
}
