using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Credit.Admin.Reports.Reports;
using Credit.Admin.Reports.Reports.FinanceReports;

//using Credit.Dashboard.Reports.Server;
//using Credit.Dashboard.Reports.Server.Reports;
using CREDIT.Core;
using CREDIT.Infrastructure.Data;
using DevExpress.DataAccess.Sql;
using DevExpress.XtraReports;
using DevExpress.XtraReports.UI;

namespace Credit.Admin.Reports.PredefinedReports
{

    public static class ReportsFactory
    {
        public static NaqdiContext _nqdiContext { get; set; }

        public static Dictionary<string, Func<XtraReport>> Reports = new Dictionary<string, Func<XtraReport>>()
        {
            ["testReport"] = () =>
            {

                var report = new TestReport();
                //report.RequestParameters = false;
                //report.DataSource = null;
                //report.Parameters["ProviderId"].Value = Constants.ProviderId;               

                SetDataSourceConnection(report);

                return report;
            },
            ["requestsReport"] = () => {
                var report = new RequestsReport();
                SetDataSourceConnection(report);
                return report;
            },
            ["requestsReport2"] = () => {
                var report = new RequestsReport2(_nqdiContext);
                SetDataSourceConnection(report);
                return report;
            },
            ["summaryReport"] = () => {
                var report = new SummaryReport();
                SetDataSourceConnection(report);
                return report;
            },

            ["Form1.2.4"] = () => {
                var report = new Form124();
                SetDataSourceConnection(report);
                return report;
            },
            ["UserJourneyReport"] = () => {
                var report = new UserJourneyReport();
                SetDataSourceConnection(report);
                return report;
            },
            ["Form2.4"] = () => {
                var report = new Form2();
                SetDataSourceConnection(report);
                return report;
            }
            ,
            ["FinanceReport_Apr_Rej"] = () => {
                var report = new FinanceReport_Apr_Rej();
                SetDataSourceConnection(report);
                return report;
            
            },
			["ApplicationsSubmitted"] = () => {
				var report = new Form122();
				SetDataSourceConnection(report);
				return report;
			},
			["FinancingContracts"] = () => {
				var report = new Form121();
				SetDataSourceConnection(report);
				return report;
			},
			["ComissionInvoice"] = () => {
                var report = new ComissionInvoice();
                SetDataSourceConnection(report);
                return report;
            },
            ["CustomerInvoice"] = () => {
                var report = new CustomerInvoice();
                SetDataSourceConnection(report);
                return report;
            },
            ["FinanceRequestsReport"] = () => {
                var report = new FinanceRequestsReport();
                SetDataSourceConnection(report);
                return report;
            },
            ["CustomerFeeReport"] = () => {
                var report = new CustomerFeeReport();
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