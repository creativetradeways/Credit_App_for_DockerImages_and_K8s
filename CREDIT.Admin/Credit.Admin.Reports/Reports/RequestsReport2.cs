
using CREDIT.Core;
using CREDIT.Core.Entities.Approval;
using CREDIT.Infrastructure.Data;
using DevExpress.ReportServer.ServiceModel.DataContracts;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.Web.ReportDesigner.Native.DataContracts;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using DevExpress.Data.Filtering;

using DevExpress.Utils;
using DevExpress.DataAccess.ObjectBinding;


namespace Credit.Admin.Reports.Reports
{
    public partial class RequestsReport2 : XtraReport
    {

        public NaqdiContext _context;
        List<RequestsReportModel> data;
        public RequestsReport2()
        {
        }
        public RequestsReport2(NaqdiContext context)
        {
            try
            {
                InitializeComponent();

                data = (from Aprv in context.ApprovementQueue
                        join Fnd in context.FundingResponse
                        on Aprv.FundingResponseId equals Fnd.Id
                        join user in context.User
                        on Aprv.UserId equals user.Id
                        join yak in context.YakeenClients
                        on user.ClientId equals yak.ClientId
                        //where Aprv.ProviderId == Constants.ProviderId
                        select new RequestsReportModel
                        {
                            FirstNameT = yak.FirstNameT,
                            FatherNameT = yak.FatherNameT,
                            ClientId = yak.ClientId,
                            SexDescEn = yak.SexDescEn,
                            MaritalStatusDescEn = yak.MaritalStatusDescEn,
                            PhoneNumber = user.PhoneNumber,
                            ProccessedOn = Aprv.ProccessedOn,
                            RequestStatus = Aprv.RequestStatus,
                            LoanStartDate = Fnd.LoanStartDate,
                            LoanEndDate = Fnd.LoanEndDate,
                            AnnualInterest = Fnd.AnnualInterest,
                            AmountFinancing = Fnd.AmountFinancing,
                            TotalAmountFinancing = Fnd.TotalAmountFinancing,
                            MonthlyPayment = Fnd.MonthlyPayment,
                            ProfitRate = Fnd.ProfitRate
                        }).ToList();

                ObjectDataSource dataSource = new ObjectDataSource();
                dataSource.Name = "EmployeeObjectDS";
                dataSource.DataSource = data;                
                this.DataSource = DataSource;
                
                c_clientId.DataBindings.Add("Text", this.DataSource, "ClientId");
                c_sex.DataBindings.Add("Text", this.DataSource, "SexDescEn");
                //c_matrital.DataBindings.Add("Text", this.DataSource, "MaritalStatusDescEn");
                //c_phone.DataBindings.Add("Text", this.DataSource, "PhoneNumber");
                //c_responseTime.DataBindings.Add("Text", this.DataSource, "ProccessedOn", "{0:dd/MM/yyyy HH:mm:ss}");
                c_status.DataBindings.Add("Text", this.DataSource, "RequestStatus");
                c_startDate.DataBindings.Add("Text", this.DataSource, "LoanStartDate", "{0:dd/MM/yyyy}");
                c_endDate.DataBindings.Add("Text", this.DataSource, "LoanEndDate", "{0:dd/MM/yyyy}");
                c_profit.DataBindings.Add("Text", this.DataSource, "AnnualInterest", "{0:#,0.00}");
                c_amountFinancing.DataBindings.Add("Text", this.DataSource, "AmountFinancing", "{0:#,0.00}");
                c_totalAmountFinancing.DataBindings.Add("Text", this.DataSource, "TotalAmountFinancing", "{0:#,0.00}");
                c_monthlPAymenty.DataBindings.Add("Text", this.DataSource, "MonthlyPayment", "{0:#,0.00}");


            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
            }
        }

        private void RequestsReport_BeforePrint(object sender, CancelEventArgs e)
        {
            if (data != null)
                this.DataSource = data;
            //(sender as RequestsReport).Parameters["ProviderParam"].Value = Constants.ProviderId;
        }
    }

    [DisplayName("RequestsReport")]
    [HighlightedClass]
    public class RequestsReportModel
    {
        public string FirstNameT { get; set; }
        public string LastNameT { get; set; }
        public string FatherNameT { get; set; }
        public string ClientId { get; set; }
        public string SexDescEn { get; set; }
        public string MaritalStatusDescEn { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime? ProccessedOn { get; set; }
        public string RequestStatus { get; set; }
        public string Status { get; set; }
        public DateTime LoanStartDate { get; set; }
        public DateTime LoanEndDate { get; set; }
        public decimal AnnualInterest { get; set; }
        public decimal AmountFinancing { get; set; }
        public decimal AngularInterest { get; set; }
        public decimal TotalAmountFinancing { get; set; }
        public decimal MonthlyPayment { get; set; }
        public decimal ProfitRate { get; set; }

    }
}
