using NQDI.Services.PdfGenerator.Core.Exceptions;
using NQDI.Services.PdfGenerator.Core.Helpers;
using NQDI.Services.PdfGenerator.Core.implementation;
using NQDI.Services.PdfGenerator.Core.Models;
using NQDI.Services.PdfGenerator.Core.Services;
using Microsoft.AspNetCore.Hosting; 
using System.IO;
using System.Threading.Tasks;

namespace NQDI.Services.PdfGenerator.Core.implementation
{
    public class PdfGeneratorServices : IPdfGeneratorServices
    {
        public readonly IHostingEnvironment _hostingEnvironment;
        public PdfGeneratorServices(IHostingEnvironment _host)
        {
            this._hostingEnvironment = _host;
        }

        public async Task<byte[]> GenerateReport(ReportGenerationModel reportGenerationModel)
        {
            IPdfGeneratorUnitOfWork reportTemplatesUow = new PdfGeneratorUnitOfWork(_hostingEnvironment);
            var reportTemplate = reportTemplatesUow.ReportTemplateRepository.GetReportTemplateByReportType(reportGenerationModel.ReportType);
            if (reportTemplate == null)
                throw new ReportTypeNotFoundException(reportGenerationModel.ReportType);
            if (string.IsNullOrEmpty(reportTemplate.TemplateRelativePath))
                throw new TemplateNotFoundException(reportGenerationModel.ReportType);
            var reportTemplatePath = Path.Combine(_hostingEnvironment.ContentRootPath, RepositoryConstants.ReportTemplatesBasePath,
                reportTemplate.TemplateRelativePath);
            var generatedReortFilePath = await DocxGeneratorHelper.GenerateDocxReport(reportTemplatePath, reportGenerationModel.ReportType, reportGenerationModel.ReportDataAsJsonString, this._hostingEnvironment);
            var generatedPdfFilePath = await DocxToPdfConverterHelper.ConvertDocxToPfd(generatedReortFilePath);
            return File.ReadAllBytes(generatedPdfFilePath);
        }

    }
}
