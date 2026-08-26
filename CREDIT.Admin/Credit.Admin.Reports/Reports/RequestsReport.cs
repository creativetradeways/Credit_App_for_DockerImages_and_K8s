
using Credit.Admin.Reports.Server;
using CREDIT.Core;
using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace Credit.Admin.Reports.Reports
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
    }
}
