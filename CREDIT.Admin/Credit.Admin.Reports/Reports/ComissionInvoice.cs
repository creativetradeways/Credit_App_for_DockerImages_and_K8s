using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using DevExpress.XtraReports.UI;

namespace Credit.Admin.Reports.Reports
{
    public partial class ComissionInvoice : DevExpress.XtraReports.UI.XtraReport
    {
        public ComissionInvoice()
        {
            InitializeComponent();

            // Example: show the InvoiceID in a label
            //this.BeforePrint += (s, e) =>
            //{
            //    var idParam = this.Parameters["InvoiceID"];


            //    //if (idParam != null)
            //    //{
            //    //    // You can display it in a label
            //    //    lblshowid.Text = idParam.Value.ToString();
            //    //}
            //    //else
            //    //{
            //    //    lblshowid.Text = "ID not set";
            //    //}
            //};
        }
    }
}
