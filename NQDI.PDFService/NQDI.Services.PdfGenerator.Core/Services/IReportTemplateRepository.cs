using NQDI.Services.PdfGenerator.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NQDI.Services.PdfGenerator.Core.Services
{
    public interface IReportTemplateRepository
    {
        ReportTemplate GetReportTemplate(int id);
        ReportTemplate GetReportTemplateByReportType(string reportType);
    }
}
