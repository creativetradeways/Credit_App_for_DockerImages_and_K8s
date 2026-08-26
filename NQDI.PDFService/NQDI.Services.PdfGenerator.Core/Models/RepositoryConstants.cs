using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NQDI.Services.PdfGenerator.Core.Models
{
    public class RepositoryConstants
    {
        private const string _reportTemplatesRelativeBasePath = "Templates";
        private const string _generatedReportsRelativePath = "RuntimeTempGeneratedReports";
        public static readonly string ReportTemplatesBasePath;
        public const string DocxExtension = "docx";
        public const string PdfExtension = "pdf";
        public const string HtmlExtension = "html";
        public const string DocxWSchema = "http://schemas.openxmlformats.org/wordprocessingml/2006/main"; 
        public static string GeneratedReportsBasePath
        {
            get
            {
                return Path.Combine( _generatedReportsRelativePath, DateTime.Now.ToString("yyyy-MM-dd"));
            }
        }

        static RepositoryConstants()
        {
            ReportTemplatesBasePath =   _reportTemplatesRelativeBasePath;
        }
    }
}
