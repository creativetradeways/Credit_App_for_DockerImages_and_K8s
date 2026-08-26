using Credit.Dashboard.Reports.PredefinedReports;
using CREDIT.Core;
using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace Credit.Dashboard.Reports.Server.Reports
{
    public partial class RequestsReport : XtraReport
    {

        public RequestsReport()
        {
            try
            {
                InitializeComponent();
                
                //sqlDataSource1.Connection.ConnectionString = connection;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());                
            }
        }

        private void RequestsReport_BeforePrint(object sender, CancelEventArgs e)
        {
            (sender as RequestsReport).Parameters["ProviderParam"].Value = Constants.ProviderId;
        }
    }
}
