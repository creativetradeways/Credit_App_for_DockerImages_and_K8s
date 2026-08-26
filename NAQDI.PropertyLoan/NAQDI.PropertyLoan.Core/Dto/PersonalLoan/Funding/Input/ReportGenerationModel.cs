using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.Core.Dto.Funding.Input
{
    public class ReportGenerationModel
    {
        public string ReportType { get; set; }
        public string ReportDataAsJsonString { get; set; }
    }
}
