using Credit.Dashboard.Reports.Server;
using Credit.Dashboard.Reports.Server.Reports;
using CREDIT.Auth.Core.Global;
using CREDIT.Core;
using DevExpress.DataAccess.Sql;
using DevExpress.XtraReports;
using DevExpress.XtraReports.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Credit.Dashboard.Reports.PredefinedReports
{

    public static class ReportsFactory
    {
        public static Dictionary<string, Func<XtraReport>> Reports = new Dictionary<string, Func<XtraReport>>()
        {
            ["TestReport"] = () =>
            {

                var report = new TestReport();
                //report.RequestParameters = false;
                //report.DataSource = null;
                //report.Parameters["ProviderId"].Value = Constants.ProviderId;               

                SetDataSourceConnection(report);

                return report;
            },
            ["RequestsReport"] = () => {
                var report = new RequestsReport();
                SetDataSourceConnection(report);
                return report;
            },
            ["SummaryReport"] = () => {
                var report = new SummaryReport();
                SetDataSourceConnection(report);
                return report;
            },

            ["Form1.2.4"] = () => {
                var report = new Form1();
                SetDataSourceConnection(report);
                return report;
            }
        };

        private static void SetDataSourceConnection(XtraReport report)
        {
            var dataSources = DataSourceManager.GetDataSources(report, includeSubReports: false);
            foreach (var dataSource in dataSources)
            {
                if (dataSource is SqlDataSource)
                {
                    (dataSource as SqlDataSource).ConnectionName = "NAQDIDB";
                }
            }
        }
    }
}