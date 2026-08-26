using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Dto.Integraion.Akar
{
    public class AqarRequestDTO
    {
        public string ReferenceId { get; set; }
        public string PropertyTypeCode { get; set; }
        public int? PropertyCityId { get; set; }
        public int FinancePeriod { get; set; }
    }
}
