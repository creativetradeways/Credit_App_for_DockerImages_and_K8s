using DevExpress.XtraReports.Parameters;
using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace Credit.Admin.Reports.Reports
{
    public partial class Form124 : DevExpress.XtraReports.UI.XtraReport
    {
        public Form124()
        {
            InitializeComponent();
            this.DetailReport1.BeforePrint += DetailReport1_BeforePrint;
            this.DetailReport.BeforePrint += DetailReport_BeforePrint;
        }
        private void DetailReport1_BeforePrint(object sender, CancelEventArgs e)
        {
            var detailReport = sender as DetailReportBand;
            bool show = this.Parameters["ContractType"].Value.ToString() == "NonRetail" || this.Parameters["ContractType"].Value.ToString() == "All";
            detailReport.Visible = show;
        }

        private void DetailReport_BeforePrint(object sender, CancelEventArgs e)
        {
            var detailReport = sender as DetailReportBand;
            bool show = this.Parameters["ContractType"].Value.ToString() == "Retail" || this.Parameters["ContractType"].Value.ToString() == "All";
            detailReport.Visible = show;
        }
    }
}
