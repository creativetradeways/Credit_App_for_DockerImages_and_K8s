using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using Credit.Admin.Reports.Server;


namespace Credit.Admin.Reports.Reports
{
	public partial class SummaryReport : DevExpress.XtraReports.UI.XtraReport
	{	
		public SummaryReport()
		{
			InitializeComponent();
		}

        private void SummaryReport_BeforePrint(object sender, CancelEventArgs e)
        {
			(sender as SummaryReport).Parameters["ProviderParam"].Value = Constants.ProviderId;
		}
    }
}
