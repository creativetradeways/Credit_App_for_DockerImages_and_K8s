using NQDI.Services.PdfGenerator.Core.Models;
using NQDI.Services.PdfGenerator.Core.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Hosting;

namespace NQDI.Services.PdfGenerator.Core.implementation
{
    public class PdfGeneratorUnitOfWork : IPdfGeneratorUnitOfWork
    {
        private readonly string jsonFilePath; 

        public IReportTemplateRepository ReportTemplateRepository { get; private set; }

        public PdfGeneratorUnitOfWork(IHostingEnvironment _env)
        { 
            jsonFilePath =Path.Combine(_env.ContentRootPath , "ReportTemplates.json");
            string jsonFileContent = File.ReadAllText(jsonFilePath);
            IEnumerable<ReportTemplate> reportTemplates = JsonConvert.DeserializeObject<IEnumerable<ReportTemplate>>(jsonFileContent);
            ReportTemplateRepository = new ReportTemplateRepository(reportTemplates);
        }
    }
}
