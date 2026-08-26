
using Credit.Admin.Reports.Server;
using CREDIT.Core;
using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace Credit.Admin.Reports.Reports.FinanceReports
{
    public partial class FinanceRequestsReport : XtraReport
    {

        public FinanceRequestsReport()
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
    }
}
