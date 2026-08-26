using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Dto.Integeration.Yakeen.InPut
{
    public class SaudiByNinRequestDTO
    {
        public string nin { get; set; }
        public string dateString { get; set; }
    }

    public class NonSaudiByNinRequestDTO
    {
        public string iqama { get; set; }
        public string birthDateG { get; set; }
    }
}
