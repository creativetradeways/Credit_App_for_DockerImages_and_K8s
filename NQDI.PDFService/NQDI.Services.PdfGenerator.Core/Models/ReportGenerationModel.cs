using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NQDI.Services.PdfGenerator.Core.Models
{
    public class ReportGenerationModel
    {
        public string ReportType { get; set; }
        public string ReportDataAsJsonString { get; set; }
    }
}
