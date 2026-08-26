using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using Credit.Admin.Reports.Data;
using Credit.Admin.Reports.PredefinedReports;
using Credit.Admin.Reports.Reports;
using CREDIT.Infrastructure.Data;
using DevExpress.XtraReports.Services;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.UI;


namespace Credit.Admin.Reports.Services
{
    public class CustomReportProvider : IReportProvider
    {
        protected ReportDbContext DbContext { get; set; }
        public XtraReport GetReport(string id, ReportProviderContext context)
        {
            
            // Parse the string with the report name and parameter values.
            string[] parts = id.Split('?');
            string reportName = parts[0];
            string parametersQueryString = parts.Length > 1 ? parts[1] : String.Empty;

            // Create a report instance.
            XtraReport report = null;


            // 2. Create report instance from ReportsFactory
            if (!ReportsFactory.Reports.ContainsKey(reportName))
            {
                throw new DevExpress.XtraReports.Web.ClientControls.FaultException(
                    $"Could not find report '{reportName}'.");
            }

            report = ReportsFactory.Reports[reportName]();

            

            //if (context.ContainsKey("InvoiceID"))
            //{
            //    report.Parameters["InvoiceID"].Value =
            //        Convert.ToInt32(context.Parameters["InvoiceID"]);
            //}


            // Apply the parameter values to the report.
            var parameters = HttpUtility.ParseQueryString(parametersQueryString);

            foreach (string parameterName in parameters.AllKeys)
            {
                report.Parameters[parameterName].Value = Convert.ChangeType(
                    parameters.Get(parameterName), report.Parameters[parameterName].Type);
            }

            // Disable the Visible property for all report parameters
            // to hide the Parameters Panel in the viewer.
            foreach (var parameter in report.Parameters)
            {
                parameter.Visible = true;
            }

            // If you do not hide the panel, disable the report's RequestParameters property.
            // report.RequestParameters = false;

            return report;

        }
    }
}
