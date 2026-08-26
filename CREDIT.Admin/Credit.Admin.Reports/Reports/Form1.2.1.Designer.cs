using DevExpress.Export;
using DevExpress.Utils;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Drawing;

namespace Credit.Admin.Reports.Reports
{
	partial class Form121
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary> 
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            DevExpress.DataAccess.Sql.CustomSqlQuery customSqlQuery1 = new DevExpress.DataAccess.Sql.CustomSqlQuery();
            DevExpress.DataAccess.Sql.QueryParameter queryParameter1 = new DevExpress.DataAccess.Sql.QueryParameter();
            DevExpress.DataAccess.Sql.QueryParameter queryParameter2 = new DevExpress.DataAccess.Sql.QueryParameter();
            DevExpress.DataAccess.Sql.QueryParameter queryParameter3 = new DevExpress.DataAccess.Sql.QueryParameter();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form121));
            DevExpress.DataAccess.Sql.CustomSqlQuery customSqlQuery2 = new DevExpress.DataAccess.Sql.CustomSqlQuery();
            DevExpress.DataAccess.Sql.QueryParameter queryParameter4 = new DevExpress.DataAccess.Sql.QueryParameter();
            DevExpress.XtraReports.Parameters.DynamicListLookUpSettings dynamicListLookUpSettings1 = new DevExpress.XtraReports.Parameters.DynamicListLookUpSettings();
            this.sqlDataSource1 = new DevExpress.DataAccess.Sql.SqlDataSource(this.components);
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.xrTable2 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow10 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell176 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell177 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell178 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell179 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell180 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell181 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell182 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell183 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell184 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell185 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell186 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell187 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell188 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell189 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell190 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell191 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell192 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell193 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell194 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell195 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell196 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell197 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell198 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell199 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell200 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell201 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell202 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell203 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell204 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell205 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell206 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell207 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell208 = new DevExpress.XtraReports.UI.XRTableCell();
            this.GroupHeader1 = new DevExpress.XtraReports.UI.GroupHeaderBand();
            this.xrTable1 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow1 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell1 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell2 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell3 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell5 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell121 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableRow2 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell17 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell18 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell19 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell21 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell25 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell29 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell20 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell66 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell74 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell82 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell90 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell98 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell106 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell114 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell122 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableRow3 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell33 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell34 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell35 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell37 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell39 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell41 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell43 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell45 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell47 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell22 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell67 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell75 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell83 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell91 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell99 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell107 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell115 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell123 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableRow4 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell49 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell50 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell51 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell52 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell53 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell54 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell55 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell56 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell57 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell58 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell59 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell60 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell61 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell62 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell63 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell64 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell23 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell40 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell68 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell72 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell76 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell80 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell84 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell88 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell92 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell96 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell100 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell104 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell108 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell112 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell116 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell120 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell124 = new DevExpress.XtraReports.UI.XRTableCell();
            this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            this.ReportFooter = new DevExpress.XtraReports.UI.ReportFooterBand();
            this.xrTable3 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow7 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell139 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell140 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell141 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell142 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell143 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell144 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell145 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell146 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell147 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell148 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell149 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell150 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell151 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell152 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell153 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell154 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell155 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell156 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell157 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell158 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell159 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell160 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell161 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell162 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell163 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell164 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell165 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell166 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell167 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell168 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell169 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell170 = new DevExpress.XtraReports.UI.XRTableCell();
            this.DateFrom = new DevExpress.XtraReports.Parameters.Parameter();
            this.DateTo = new DevExpress.XtraReports.Parameters.Parameter();
            this.ProviderId = new DevExpress.XtraReports.Parameters.Parameter();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // sqlDataSource1
            // 
            this.sqlDataSource1.ConnectionName = "NAQDIDB";
            this.sqlDataSource1.Name = "sqlDataSource1";
            customSqlQuery1.Name = "Query";
            queryParameter1.Name = "DateFrom";
            queryParameter1.Type = typeof(global::DevExpress.DataAccess.Expression);
            queryParameter1.Value = new DevExpress.DataAccess.Expression("?DateFrom", typeof(System.DateTime));
            queryParameter2.Name = "DateTo";
            queryParameter2.Type = typeof(global::DevExpress.DataAccess.Expression);
            queryParameter2.Value = new DevExpress.DataAccess.Expression("?DateTo", typeof(System.DateTime));
            queryParameter3.Name = "ProviderId";
            queryParameter3.Type = typeof(global::DevExpress.DataAccess.Expression);
            queryParameter3.Value = new DevExpress.DataAccess.Expression("Join(?ProviderId, \',\')", typeof(string));
            customSqlQuery1.Parameters.AddRange(new DevExpress.DataAccess.Sql.QueryParameter[] {
            queryParameter1,
            queryParameter2,
            queryParameter3});
            customSqlQuery1.Sql = resources.GetString("customSqlQuery1.Sql");
            customSqlQuery2.Name = "Query_1";
            queryParameter4.Name = "ProviderId";
            queryParameter4.Type = typeof(int);
            queryParameter4.ValueInfo = "0";
            customSqlQuery2.Parameters.AddRange(new DevExpress.DataAccess.Sql.QueryParameter[] {
            queryParameter4});
            customSqlQuery2.Sql = "SELECT Id, NameEn \r\nFROM [Prv].[Provider]\r\nORDER BY NameEn;";
            this.sqlDataSource1.Queries.AddRange(new DevExpress.DataAccess.Sql.SqlQuery[] {
            customSqlQuery1,
            customSqlQuery2});
            this.sqlDataSource1.ResultSchemaSerializable = resources.GetString("sqlDataSource1.ResultSchemaSerializable");
            // 
            // TopMargin
            // 
            this.TopMargin.Dpi = 96F;
            this.TopMargin.HeightF = 95.99999F;
            this.TopMargin.Name = "TopMargin";
            // 
            // BottomMargin
            // 
            this.BottomMargin.Dpi = 96F;
            this.BottomMargin.HeightF = 96F;
            this.BottomMargin.Name = "BottomMargin";
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable2});
            this.Detail.Dpi = 96F;
            this.Detail.HeightF = 46.40001F;
            this.Detail.HierarchyPrintOptions.Indent = 19.2F;
            this.Detail.KeepTogether = true;
            this.Detail.Name = "Detail";
            // 
            // xrTable2
            // 
            this.xrTable2.BackColor = System.Drawing.Color.White;
            this.xrTable2.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTable2.Dpi = 96F;
            this.xrTable2.Font = new DevExpress.Drawing.DXFont("Arial", 8.5F);
            this.xrTable2.KeepTogether = true;
            this.xrTable2.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrTable2.Name = "xrTable2";
            this.xrTable2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96F);
            this.xrTable2.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow10});
            this.xrTable2.SizeF = new System.Drawing.SizeF(2479.32F, 46.40001F);
            this.xrTable2.StylePriority.UseBackColor = false;
            this.xrTable2.StylePriority.UseBorders = false;
            this.xrTable2.StylePriority.UseFont = false;
            this.xrTable2.StylePriority.UseTextAlignment = false;
            this.xrTable2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrTableRow10
            // 
            this.xrTableRow10.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTableRow10.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell176,
            this.xrTableCell177,
            this.xrTableCell178,
            this.xrTableCell179,
            this.xrTableCell180,
            this.xrTableCell181,
            this.xrTableCell182,
            this.xrTableCell183,
            this.xrTableCell184,
            this.xrTableCell185,
            this.xrTableCell186,
            this.xrTableCell187,
            this.xrTableCell188,
            this.xrTableCell189,
            this.xrTableCell190,
            this.xrTableCell191,
            this.xrTableCell192,
            this.xrTableCell193,
            this.xrTableCell194,
            this.xrTableCell195,
            this.xrTableCell196,
            this.xrTableCell197,
            this.xrTableCell198,
            this.xrTableCell199,
            this.xrTableCell200,
            this.xrTableCell201,
            this.xrTableCell202,
            this.xrTableCell203,
            this.xrTableCell204,
            this.xrTableCell205,
            this.xrTableCell206,
            this.xrTableCell207,
            this.xrTableCell208});
            this.xrTableRow10.Dpi = 96F;
            this.xrTableRow10.Name = "xrTableRow10";
            this.xrTableRow10.StylePriority.UseBorders = false;
            this.xrTableRow10.Weight = 1D;
            // 
            // xrTableCell176
            // 
            this.xrTableCell176.BackColor = System.Drawing.Color.Gainsboro;
            this.xrTableCell176.Dpi = 96F;
            this.xrTableCell176.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[#]")});
            this.xrTableCell176.Multiline = true;
            this.xrTableCell176.Name = "xrTableCell176";
            this.xrTableCell176.StylePriority.UseBackColor = false;
            this.xrTableCell176.Text = "xrTableCell4";
            this.xrTableCell176.Weight = 0.38834942395099881D;
            // 
            // xrTableCell177
            // 
            this.xrTableCell177.BackColor = System.Drawing.Color.Gainsboro;
            this.xrTableCell177.Dpi = 96F;
            this.xrTableCell177.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Financier]")});
            this.xrTableCell177.Multiline = true;
            this.xrTableCell177.Name = "xrTableCell177";
            this.xrTableCell177.StylePriority.UseBackColor = false;
            this.xrTableCell177.Text = "xrTableCell6";
            this.xrTableCell177.Weight = 0.81553401251250524D;
            // 
            // xrTableCell178
            // 
            this.xrTableCell178.BackColor = System.Drawing.Color.Silver;
            this.xrTableCell178.Dpi = 96F;
            this.xrTableCell178.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[TotalApproved_Count]")});
            this.xrTableCell178.Multiline = true;
            this.xrTableCell178.Name = "xrTableCell178";
            this.xrTableCell178.StylePriority.UseBackColor = false;
            this.xrTableCell178.Text = "xrTableCell7";
            this.xrTableCell178.Weight = 0.97087387097906774D;
            // 
            // xrTableCell179
            // 
            this.xrTableCell179.BackColor = System.Drawing.Color.Silver;
            this.xrTableCell179.Dpi = 96F;
            this.xrTableCell179.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[TotalApproved_Amount]")});
            this.xrTableCell179.Multiline = true;
            this.xrTableCell179.Name = "xrTableCell179";
            this.xrTableCell179.StylePriority.UseBackColor = false;
            this.xrTableCell179.Text = "xrTableCell8";
            this.xrTableCell179.TextFormatString = "{0:N0}";
            this.xrTableCell179.Weight = 1.0873785648351229D;
            // 
            // xrTableCell180
            // 
            this.xrTableCell180.Dpi = 96F;
            this.xrTableCell180.Multiline = true;
            this.xrTableCell180.Name = "xrTableCell180";
            this.xrTableCell180.Text = "Not Applicable.";
            this.xrTableCell180.Weight = 0.97087360432057845D;
            // 
            // xrTableCell181
            // 
            this.xrTableCell181.Dpi = 96F;
            this.xrTableCell181.Multiline = true;
            this.xrTableCell181.Name = "xrTableCell181";
            this.xrTableCell181.Text = "Not Applicable.";
            this.xrTableCell181.Weight = 0.99029149772740288D;
            // 
            // xrTableCell182
            // 
            this.xrTableCell182.Dpi = 96F;
            this.xrTableCell182.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[HomeLoan_Count]")});
            this.xrTableCell182.Multiline = true;
            this.xrTableCell182.Name = "xrTableCell182";
            this.xrTableCell182.Text = "xrTableCell11";
            this.xrTableCell182.Weight = 1.1844647430812123D;
            // 
            // xrTableCell183
            // 
            this.xrTableCell183.Dpi = 96F;
            this.xrTableCell183.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[HomeLoan_Amount]")});
            this.xrTableCell183.Multiline = true;
            this.xrTableCell183.Name = "xrTableCell183";
            this.xrTableCell183.Text = "xrTableCell12";
            this.xrTableCell183.TextFormatString = "{0:N0}";
            this.xrTableCell183.Weight = 1.0000014221786087D;
            // 
            // xrTableCell184
            // 
            this.xrTableCell184.Dpi = 96F;
            this.xrTableCell184.Multiline = true;
            this.xrTableCell184.Name = "xrTableCell184";
            this.xrTableCell184.Text = "Not Applicable.";
            this.xrTableCell184.Weight = 1.0000014221786087D;
            // 
            // xrTableCell185
            // 
            this.xrTableCell185.Dpi = 96F;
            this.xrTableCell185.Multiline = true;
            this.xrTableCell185.Name = "xrTableCell185";
            this.xrTableCell185.Text = "Not Applicable.";
            this.xrTableCell185.Weight = 1.0000014221786087D;
            // 
            // xrTableCell186
            // 
            this.xrTableCell186.Dpi = 96F;
            this.xrTableCell186.Multiline = true;
            this.xrTableCell186.Name = "xrTableCell186";
            this.xrTableCell186.Text = "Not Applicable.";
            this.xrTableCell186.Weight = 1.0000014221786087D;
            // 
            // xrTableCell187
            // 
            this.xrTableCell187.Dpi = 96F;
            this.xrTableCell187.Multiline = true;
            this.xrTableCell187.Name = "xrTableCell187";
            this.xrTableCell187.Text = "Not Applicable.";
            this.xrTableCell187.Weight = 1.0000014221786087D;
            // 
            // xrTableCell188
            // 
            this.xrTableCell188.Dpi = 96F;
            this.xrTableCell188.Multiline = true;
            this.xrTableCell188.Name = "xrTableCell188";
            this.xrTableCell188.Text = "Not Applicable.";
            this.xrTableCell188.Weight = 1.0000014221786087D;
            // 
            // xrTableCell189
            // 
            this.xrTableCell189.Dpi = 96F;
            this.xrTableCell189.Multiline = true;
            this.xrTableCell189.Name = "xrTableCell189";
            this.xrTableCell189.Text = "Not Applicable.";
            this.xrTableCell189.Weight = 1.0000014221786087D;
            // 
            // xrTableCell190
            // 
            this.xrTableCell190.Dpi = 96F;
            this.xrTableCell190.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[AutoLeaseLoan_Count]")});
            this.xrTableCell190.Multiline = true;
            this.xrTableCell190.Name = "xrTableCell190";
            this.xrTableCell190.Text = "xrTableCell27";
            this.xrTableCell190.Weight = 1.0000014221786087D;
            // 
            // xrTableCell191
            // 
            this.xrTableCell191.Dpi = 96F;
            this.xrTableCell191.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[AutoLeaseLoan_Amount]")});
            this.xrTableCell191.Multiline = true;
            this.xrTableCell191.Name = "xrTableCell191";
            this.xrTableCell191.Text = "xrTableCell28";
            this.xrTableCell191.TextFormatString = "{0:N0}";
            this.xrTableCell191.Weight = 1.0000014221786087D;
            // 
            // xrTableCell192
            // 
            this.xrTableCell192.Dpi = 96F;
            this.xrTableCell192.Multiline = true;
            this.xrTableCell192.Name = "xrTableCell192";
            this.xrTableCell192.Text = "Not Applicable.";
            this.xrTableCell192.Weight = 1.0000014221786087D;
            // 
            // xrTableCell193
            // 
            this.xrTableCell193.Dpi = 96F;
            this.xrTableCell193.Multiline = true;
            this.xrTableCell193.Name = "xrTableCell193";
            this.xrTableCell193.Text = "Not Applicable.";
            this.xrTableCell193.Weight = 1.0000014221786087D;
            // 
            // xrTableCell194
            // 
            this.xrTableCell194.Dpi = 96F;
            this.xrTableCell194.Multiline = true;
            this.xrTableCell194.Name = "xrTableCell194";
            this.xrTableCell194.Text = "Not Applicable.";
            this.xrTableCell194.Weight = 1.0000014221786087D;
            // 
            // xrTableCell195
            // 
            this.xrTableCell195.Dpi = 96F;
            this.xrTableCell195.Multiline = true;
            this.xrTableCell195.Name = "xrTableCell195";
            this.xrTableCell195.Text = "Not Applicable.";
            this.xrTableCell195.Weight = 1.0000014221786087D;
            // 
            // xrTableCell196
            // 
            this.xrTableCell196.Dpi = 96F;
            this.xrTableCell196.Multiline = true;
            this.xrTableCell196.Name = "xrTableCell196";
            this.xrTableCell196.Text = "Not Applicable.";
            this.xrTableCell196.Weight = 1.0000014221786087D;
            // 
            // xrTableCell197
            // 
            this.xrTableCell197.Dpi = 96F;
            this.xrTableCell197.Multiline = true;
            this.xrTableCell197.Name = "xrTableCell197";
            this.xrTableCell197.Text = "Not Applicable.";
            this.xrTableCell197.Weight = 1.0000014221786087D;
            // 
            // xrTableCell198
            // 
            this.xrTableCell198.Dpi = 96F;
            this.xrTableCell198.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[PersonalLoan_Count]")});
            this.xrTableCell198.Multiline = true;
            this.xrTableCell198.Name = "xrTableCell198";
            this.xrTableCell198.Text = "xrTableCell44";
            this.xrTableCell198.Weight = 1.0000014221786087D;
            // 
            // xrTableCell199
            // 
            this.xrTableCell199.Dpi = 96F;
            this.xrTableCell199.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[PersonalLoan_Amount]")});
            this.xrTableCell199.Multiline = true;
            this.xrTableCell199.Name = "xrTableCell199";
            this.xrTableCell199.Text = "xrTableCell46";
            this.xrTableCell199.TextFormatString = "{0:N0}";
            this.xrTableCell199.Weight = 1.0000014221786087D;
            // 
            // xrTableCell200
            // 
            this.xrTableCell200.Dpi = 96F;
            this.xrTableCell200.Multiline = true;
            this.xrTableCell200.Name = "xrTableCell200";
            this.xrTableCell200.Text = "Not Applicable.";
            this.xrTableCell200.Weight = 1.0000014221786087D;
            // 
            // xrTableCell201
            // 
            this.xrTableCell201.Dpi = 96F;
            this.xrTableCell201.Multiline = true;
            this.xrTableCell201.Name = "xrTableCell201";
            this.xrTableCell201.Text = "Not Applicable.";
            this.xrTableCell201.Weight = 1.0000014221786087D;
            // 
            // xrTableCell202
            // 
            this.xrTableCell202.Dpi = 96F;
            this.xrTableCell202.Multiline = true;
            this.xrTableCell202.Name = "xrTableCell202";
            this.xrTableCell202.Text = "Not Applicable.";
            this.xrTableCell202.Weight = 1.0000014221786087D;
            // 
            // xrTableCell203
            // 
            this.xrTableCell203.Dpi = 96F;
            this.xrTableCell203.Multiline = true;
            this.xrTableCell203.Name = "xrTableCell203";
            this.xrTableCell203.Text = "Not Applicable.";
            this.xrTableCell203.Weight = 1.0000014221786087D;
            // 
            // xrTableCell204
            // 
            this.xrTableCell204.Dpi = 96F;
            this.xrTableCell204.Multiline = true;
            this.xrTableCell204.Name = "xrTableCell204";
            this.xrTableCell204.Text = "Not Applicable.";
            this.xrTableCell204.Weight = 1.0000014221786087D;
            // 
            // xrTableCell205
            // 
            this.xrTableCell205.Dpi = 96F;
            this.xrTableCell205.Multiline = true;
            this.xrTableCell205.Name = "xrTableCell205";
            this.xrTableCell205.Text = "Not Applicable.";
            this.xrTableCell205.Weight = 1.0000014221786087D;
            // 
            // xrTableCell206
            // 
            this.xrTableCell206.Dpi = 96F;
            this.xrTableCell206.Multiline = true;
            this.xrTableCell206.Name = "xrTableCell206";
            this.xrTableCell206.Text = "Not Applicable.";
            this.xrTableCell206.Weight = 1.0000014221786087D;
            // 
            // xrTableCell207
            // 
            this.xrTableCell207.Dpi = 96F;
            this.xrTableCell207.Multiline = true;
            this.xrTableCell207.Name = "xrTableCell207";
            this.xrTableCell207.Text = "Not Applicable.";
            this.xrTableCell207.Weight = 1.0000014221786087D;
            // 
            // xrTableCell208
            // 
            this.xrTableCell208.Dpi = 96F;
            this.xrTableCell208.Multiline = true;
            this.xrTableCell208.Name = "xrTableCell208";
            this.xrTableCell208.Weight = 1.0000014221786087D;
            // 
            // GroupHeader1
            // 
            this.GroupHeader1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable1});
            this.GroupHeader1.Dpi = 96F;
            this.GroupHeader1.HeightF = 191.2F;
            this.GroupHeader1.KeepTogether = true;
            this.GroupHeader1.Name = "GroupHeader1";
            // 
            // xrTable1
            // 
            this.xrTable1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(207)))), ((int)(((byte)(145)))));
            this.xrTable1.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTable1.Dpi = 96F;
            this.xrTable1.Font = new DevExpress.Drawing.DXFont("Arial", 9.75F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrTable1.KeepTogether = true;
            this.xrTable1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 5.6F);
            this.xrTable1.Name = "xrTable1";
            this.xrTable1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96F);
            this.xrTable1.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow1,
            this.xrTableRow2,
            this.xrTableRow3,
            this.xrTableRow4});
            this.xrTable1.SizeF = new System.Drawing.SizeF(2479.32F, 185.6F);
            this.xrTable1.StylePriority.UseBackColor = false;
            this.xrTable1.StylePriority.UseBorders = false;
            this.xrTable1.StylePriority.UseFont = false;
            this.xrTable1.StylePriority.UseTextAlignment = false;
            this.xrTable1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrTableRow1
            // 
            this.xrTableRow1.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell1,
            this.xrTableCell2,
            this.xrTableCell3,
            this.xrTableCell5,
            this.xrTableCell121});
            this.xrTableRow1.Dpi = 96F;
            this.xrTableRow1.Font = new DevExpress.Drawing.DXFont("Arial", 9F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrTableRow1.Name = "xrTableRow1";
            this.xrTableRow1.StylePriority.UseFont = false;
            this.xrTableRow1.Weight = 1D;
            // 
            // xrTableCell1
            // 
            this.xrTableCell1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(207)))), ((int)(((byte)(145)))));
            this.xrTableCell1.Dpi = 96F;
            this.xrTableCell1.Multiline = true;
            this.xrTableCell1.Name = "xrTableCell1";
            this.xrTableCell1.RowSpan = 4;
            this.xrTableCell1.StylePriority.UseBackColor = false;
            this.xrTableCell1.Text = "#";
            this.xrTableCell1.Weight = 0.38834942395099881D;
            // 
            // xrTableCell2
            // 
            this.xrTableCell2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(207)))), ((int)(((byte)(145)))));
            this.xrTableCell2.Dpi = 96F;
            this.xrTableCell2.Multiline = true;
            this.xrTableCell2.Name = "xrTableCell2";
            this.xrTableCell2.RowSpan = 4;
            this.xrTableCell2.StylePriority.UseBackColor = false;
            this.xrTableCell2.Text = "Financier";
            this.xrTableCell2.Weight = 0.81553401251250524D;
            // 
            // xrTableCell3
            // 
            this.xrTableCell3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(207)))), ((int)(((byte)(145)))));
            this.xrTableCell3.Dpi = 96F;
            this.xrTableCell3.Multiline = true;
            this.xrTableCell3.Name = "xrTableCell3";
            this.xrTableCell3.RowSpan = 3;
            this.xrTableCell3.StylePriority.UseBackColor = false;
            this.xrTableCell3.Text = "Total Financing Contracts through the platform\n(For the reporting period)";
            this.xrTableCell3.Weight = 2.0582524358141905D;
            // 
            // xrTableCell5
            // 
            this.xrTableCell5.BackColor = System.Drawing.Color.DarkGreen;
            this.xrTableCell5.BorderColor = System.Drawing.Color.Black;
            this.xrTableCell5.Dpi = 96F;
            this.xrTableCell5.ForeColor = System.Drawing.Color.White;
            this.xrTableCell5.Multiline = true;
            this.xrTableCell5.Name = "xrTableCell5";
            this.xrTableCell5.StylePriority.UseBackColor = false;
            this.xrTableCell5.StylePriority.UseBorderColor = false;
            this.xrTableCell5.StylePriority.UseForeColor = false;
            this.xrTableCell5.Text = "Total Financing Contracts through the platform\n(For the reporting period)";
            this.xrTableCell5.Weight = 28.145665399594417D;
            // 
            // xrTableCell121
            // 
            this.xrTableCell121.Dpi = 96F;
            this.xrTableCell121.Multiline = true;
            this.xrTableCell121.Name = "xrTableCell121";
            this.xrTableCell121.RowSpan = 4;
            this.xrTableCell121.Scripts.OnAfterPrint = "xrTableCell121_AfterPrint";
            this.xrTableCell121.Text = "Explanatory Notes Reference - Form B";
            this.xrTableCell121.Weight = 1.0000014221786087D;
            // 
            // xrTableRow2
            // 
            this.xrTableRow2.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell17,
            this.xrTableCell18,
            this.xrTableCell19,
            this.xrTableCell21,
            this.xrTableCell25,
            this.xrTableCell29,
            this.xrTableCell20,
            this.xrTableCell66,
            this.xrTableCell74,
            this.xrTableCell82,
            this.xrTableCell90,
            this.xrTableCell98,
            this.xrTableCell106,
            this.xrTableCell114,
            this.xrTableCell122});
            this.xrTableRow2.Dpi = 96F;
            this.xrTableRow2.Name = "xrTableRow2";
            this.xrTableRow2.Weight = 1D;
            // 
            // xrTableCell17
            // 
            this.xrTableCell17.Dpi = 96F;
            this.xrTableCell17.Multiline = true;
            this.xrTableCell17.Name = "xrTableCell17";
            this.xrTableCell17.Text = "xrTableCell17";
            this.xrTableCell17.Weight = 0.38834942395099881D;
            // 
            // xrTableCell18
            // 
            this.xrTableCell18.Dpi = 96F;
            this.xrTableCell18.Multiline = true;
            this.xrTableCell18.Name = "xrTableCell18";
            this.xrTableCell18.Text = "xrTableCell18";
            this.xrTableCell18.Weight = 0.81553401251250524D;
            // 
            // xrTableCell19
            // 
            this.xrTableCell19.Dpi = 96F;
            this.xrTableCell19.Multiline = true;
            this.xrTableCell19.Name = "xrTableCell19";
            this.xrTableCell19.Text = "xrTableCell19";
            this.xrTableCell19.Weight = 2.0582524358141905D;
            // 
            // xrTableCell21
            // 
            this.xrTableCell21.Dpi = 96F;
            this.xrTableCell21.Multiline = true;
            this.xrTableCell21.Name = "xrTableCell21";
            this.xrTableCell21.Text = "Residential Real Estate Finance";
            this.xrTableCell21.Weight = 4.1456312673078024D;
            // 
            // xrTableCell25
            // 
            this.xrTableCell25.Dpi = 96F;
            this.xrTableCell25.Multiline = true;
            this.xrTableCell25.Name = "xrTableCell25";
            this.xrTableCell25.Text = "Commercial Real Estate Finance";
            this.xrTableCell25.Weight = 4.0000056887144346D;
            // 
            // xrTableCell29
            // 
            this.xrTableCell29.Dpi = 96F;
            this.xrTableCell29.Multiline = true;
            this.xrTableCell29.Name = "xrTableCell29";
            this.xrTableCell29.Text = "Auto Finance - Retail";
            this.xrTableCell29.Weight = 4.0000056887144346D;
            // 
            // xrTableCell20
            // 
            this.xrTableCell20.Dpi = 96F;
            this.xrTableCell20.Multiline = true;
            this.xrTableCell20.Name = "xrTableCell20";
            this.xrTableCell20.RowSpan = 2;
            this.xrTableCell20.Text = "Other Financial Lease\n (Non Auto and Non real estate)";
            this.xrTableCell20.Weight = 2.0000028443572173D;
            // 
            // xrTableCell66
            // 
            this.xrTableCell66.Dpi = 96F;
            this.xrTableCell66.Multiline = true;
            this.xrTableCell66.Name = "xrTableCell66";
            this.xrTableCell66.RowSpan = 2;
            this.xrTableCell66.Text = "Consumer Finance (Excluding Credit Cards)";
            this.xrTableCell66.Weight = 2.0000028443572173D;
            // 
            // xrTableCell74
            // 
            this.xrTableCell74.Dpi = 96F;
            this.xrTableCell74.Multiline = true;
            this.xrTableCell74.Name = "xrTableCell74";
            this.xrTableCell74.RowSpan = 2;
            this.xrTableCell74.Text = "Credit Card Finance";
            this.xrTableCell74.Weight = 2.0000028443572173D;
            // 
            // xrTableCell82
            // 
            this.xrTableCell82.Dpi = 96F;
            this.xrTableCell82.Multiline = true;
            this.xrTableCell82.Name = "xrTableCell82";
            this.xrTableCell82.RowSpan = 2;
            this.xrTableCell82.Text = "Other Personal Finance (excluding Real Estate, Auto, Lease, consumer finance, cre" +
    "dit cards)";
            this.xrTableCell82.Weight = 2.0000028443572173D;
            // 
            // xrTableCell90
            // 
            this.xrTableCell90.Dpi = 96F;
            this.xrTableCell90.Multiline = true;
            this.xrTableCell90.Name = "xrTableCell90";
            this.xrTableCell90.RowSpan = 2;
            this.xrTableCell90.Text = "SME Finance";
            this.xrTableCell90.Weight = 2.0000028443572173D;
            // 
            // xrTableCell98
            // 
            this.xrTableCell98.Dpi = 96F;
            this.xrTableCell98.Multiline = true;
            this.xrTableCell98.Name = "xrTableCell98";
            this.xrTableCell98.RowSpan = 2;
            this.xrTableCell98.StylePriority.UseTextAlignment = false;
            this.xrTableCell98.Text = "Productive Assets Finance";
            this.xrTableCell98.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableCell98.Weight = 2.0000028443572173D;
            // 
            // xrTableCell106
            // 
            this.xrTableCell106.Dpi = 96F;
            this.xrTableCell106.Multiline = true;
            this.xrTableCell106.Name = "xrTableCell106";
            this.xrTableCell106.RowSpan = 2;
            this.xrTableCell106.Text = "Microfinance";
            this.xrTableCell106.Weight = 2.0000028443572173D;
            // 
            // xrTableCell114
            // 
            this.xrTableCell114.Dpi = 96F;
            this.xrTableCell114.Multiline = true;
            this.xrTableCell114.Name = "xrTableCell114";
            this.xrTableCell114.RowSpan = 2;
            this.xrTableCell114.Text = "Other financing (Provide details in Form B)";
            this.xrTableCell114.Weight = 2.0000028443572173D;
            // 
            // xrTableCell122
            // 
            this.xrTableCell122.Dpi = 96F;
            this.xrTableCell122.Multiline = true;
            this.xrTableCell122.Name = "xrTableCell122";
            this.xrTableCell122.Text = "xrTableCell122";
            this.xrTableCell122.Weight = 1.0000014221786087D;
            // 
            // xrTableRow3
            // 
            this.xrTableRow3.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell33,
            this.xrTableCell34,
            this.xrTableCell35,
            this.xrTableCell37,
            this.xrTableCell39,
            this.xrTableCell41,
            this.xrTableCell43,
            this.xrTableCell45,
            this.xrTableCell47,
            this.xrTableCell22,
            this.xrTableCell67,
            this.xrTableCell75,
            this.xrTableCell83,
            this.xrTableCell91,
            this.xrTableCell99,
            this.xrTableCell107,
            this.xrTableCell115,
            this.xrTableCell123});
            this.xrTableRow3.Dpi = 96F;
            this.xrTableRow3.Name = "xrTableRow3";
            this.xrTableRow3.Weight = 1D;
            // 
            // xrTableCell33
            // 
            this.xrTableCell33.Dpi = 96F;
            this.xrTableCell33.Multiline = true;
            this.xrTableCell33.Name = "xrTableCell33";
            this.xrTableCell33.Text = "xrTableCell33";
            this.xrTableCell33.Weight = 0.38834942395099881D;
            // 
            // xrTableCell34
            // 
            this.xrTableCell34.Dpi = 96F;
            this.xrTableCell34.Multiline = true;
            this.xrTableCell34.Name = "xrTableCell34";
            this.xrTableCell34.Text = "xrTableCell34";
            this.xrTableCell34.Weight = 0.81553401251250524D;
            // 
            // xrTableCell35
            // 
            this.xrTableCell35.Dpi = 96F;
            this.xrTableCell35.Multiline = true;
            this.xrTableCell35.Name = "xrTableCell35";
            this.xrTableCell35.Text = "xrTableCell35";
            this.xrTableCell35.Weight = 2.0582524358141905D;
            // 
            // xrTableCell37
            // 
            this.xrTableCell37.Dpi = 96F;
            this.xrTableCell37.Multiline = true;
            this.xrTableCell37.Name = "xrTableCell37";
            this.xrTableCell37.Text = "Financial Lease";
            this.xrTableCell37.Weight = 1.9611651020479814D;
            // 
            // xrTableCell39
            // 
            this.xrTableCell39.Dpi = 96F;
            this.xrTableCell39.Multiline = true;
            this.xrTableCell39.Name = "xrTableCell39";
            this.xrTableCell39.Text = "Non Financial Lease";
            this.xrTableCell39.Weight = 2.184466165259821D;
            // 
            // xrTableCell41
            // 
            this.xrTableCell41.Dpi = 96F;
            this.xrTableCell41.Multiline = true;
            this.xrTableCell41.Name = "xrTableCell41";
            this.xrTableCell41.Text = "Financial Lease";
            this.xrTableCell41.Weight = 2.0000028443572173D;
            // 
            // xrTableCell43
            // 
            this.xrTableCell43.Dpi = 96F;
            this.xrTableCell43.Multiline = true;
            this.xrTableCell43.Name = "xrTableCell43";
            this.xrTableCell43.Text = "Non Financial Lease";
            this.xrTableCell43.Weight = 2.0000028443572173D;
            // 
            // xrTableCell45
            // 
            this.xrTableCell45.Dpi = 96F;
            this.xrTableCell45.Multiline = true;
            this.xrTableCell45.Name = "xrTableCell45";
            this.xrTableCell45.Text = "Financial Lease";
            this.xrTableCell45.Weight = 2.0000028443572173D;
            // 
            // xrTableCell47
            // 
            this.xrTableCell47.Dpi = 96F;
            this.xrTableCell47.Multiline = true;
            this.xrTableCell47.Name = "xrTableCell47";
            this.xrTableCell47.Text = "Non Financial Lease";
            this.xrTableCell47.Weight = 2.0000028443572173D;
            // 
            // xrTableCell22
            // 
            this.xrTableCell22.Dpi = 96F;
            this.xrTableCell22.Multiline = true;
            this.xrTableCell22.Name = "xrTableCell22";
            this.xrTableCell22.Text = "xrTableCell22";
            this.xrTableCell22.Weight = 2.0000028443572173D;
            // 
            // xrTableCell67
            // 
            this.xrTableCell67.Dpi = 96F;
            this.xrTableCell67.Multiline = true;
            this.xrTableCell67.Name = "xrTableCell67";
            this.xrTableCell67.Text = "xrTableCell67";
            this.xrTableCell67.Weight = 2.0000028443572173D;
            // 
            // xrTableCell75
            // 
            this.xrTableCell75.Dpi = 96F;
            this.xrTableCell75.Multiline = true;
            this.xrTableCell75.Name = "xrTableCell75";
            this.xrTableCell75.Text = "xrTableCell75";
            this.xrTableCell75.Weight = 2.0000028443572173D;
            // 
            // xrTableCell83
            // 
            this.xrTableCell83.Dpi = 96F;
            this.xrTableCell83.Multiline = true;
            this.xrTableCell83.Name = "xrTableCell83";
            this.xrTableCell83.Text = "xrTableCell83";
            this.xrTableCell83.Weight = 2.0000028443572173D;
            // 
            // xrTableCell91
            // 
            this.xrTableCell91.Dpi = 96F;
            this.xrTableCell91.Multiline = true;
            this.xrTableCell91.Name = "xrTableCell91";
            this.xrTableCell91.Text = "xrTableCell91";
            this.xrTableCell91.Weight = 2.0000028443572173D;
            // 
            // xrTableCell99
            // 
            this.xrTableCell99.Dpi = 96F;
            this.xrTableCell99.Multiline = true;
            this.xrTableCell99.Name = "xrTableCell99";
            this.xrTableCell99.Text = "xrTableCell99";
            this.xrTableCell99.Weight = 2.0000028443572173D;
            // 
            // xrTableCell107
            // 
            this.xrTableCell107.Dpi = 96F;
            this.xrTableCell107.Multiline = true;
            this.xrTableCell107.Name = "xrTableCell107";
            this.xrTableCell107.Text = "xrTableCell107";
            this.xrTableCell107.Weight = 2.0000028443572173D;
            // 
            // xrTableCell115
            // 
            this.xrTableCell115.Dpi = 96F;
            this.xrTableCell115.Multiline = true;
            this.xrTableCell115.Name = "xrTableCell115";
            this.xrTableCell115.Text = "xrTableCell115";
            this.xrTableCell115.Weight = 2.0000028443572173D;
            // 
            // xrTableCell123
            // 
            this.xrTableCell123.Dpi = 96F;
            this.xrTableCell123.Multiline = true;
            this.xrTableCell123.Name = "xrTableCell123";
            this.xrTableCell123.Text = "xrTableCell123";
            this.xrTableCell123.Weight = 1.0000014221786087D;
            // 
            // xrTableRow4
            // 
            this.xrTableRow4.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell49,
            this.xrTableCell50,
            this.xrTableCell51,
            this.xrTableCell52,
            this.xrTableCell53,
            this.xrTableCell54,
            this.xrTableCell55,
            this.xrTableCell56,
            this.xrTableCell57,
            this.xrTableCell58,
            this.xrTableCell59,
            this.xrTableCell60,
            this.xrTableCell61,
            this.xrTableCell62,
            this.xrTableCell63,
            this.xrTableCell64,
            this.xrTableCell23,
            this.xrTableCell40,
            this.xrTableCell68,
            this.xrTableCell72,
            this.xrTableCell76,
            this.xrTableCell80,
            this.xrTableCell84,
            this.xrTableCell88,
            this.xrTableCell92,
            this.xrTableCell96,
            this.xrTableCell100,
            this.xrTableCell104,
            this.xrTableCell108,
            this.xrTableCell112,
            this.xrTableCell116,
            this.xrTableCell120,
            this.xrTableCell124});
            this.xrTableRow4.Dpi = 96F;
            this.xrTableRow4.Name = "xrTableRow4";
            this.xrTableRow4.Weight = 1D;
            // 
            // xrTableCell49
            // 
            this.xrTableCell49.Dpi = 96F;
            this.xrTableCell49.Multiline = true;
            this.xrTableCell49.Name = "xrTableCell49";
            this.xrTableCell49.Text = "xrTableCell49";
            this.xrTableCell49.Weight = 0.38834942395099881D;
            // 
            // xrTableCell50
            // 
            this.xrTableCell50.Dpi = 96F;
            this.xrTableCell50.Multiline = true;
            this.xrTableCell50.Name = "xrTableCell50";
            this.xrTableCell50.Text = "xrTableCell50";
            this.xrTableCell50.Weight = 0.81553401251250524D;
            // 
            // xrTableCell51
            // 
            this.xrTableCell51.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(207)))), ((int)(((byte)(145)))));
            this.xrTableCell51.Dpi = 96F;
            this.xrTableCell51.Multiline = true;
            this.xrTableCell51.Name = "xrTableCell51";
            this.xrTableCell51.StylePriority.UseBackColor = false;
            this.xrTableCell51.Text = "Number of Contracts";
            this.xrTableCell51.Weight = 0.97087387097906774D;
            // 
            // xrTableCell52
            // 
            this.xrTableCell52.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(207)))), ((int)(((byte)(145)))));
            this.xrTableCell52.Dpi = 96F;
            this.xrTableCell52.Multiline = true;
            this.xrTableCell52.Name = "xrTableCell52";
            this.xrTableCell52.StylePriority.UseBackColor = false;
            this.xrTableCell52.Text = "Total Contract Value";
            this.xrTableCell52.Weight = 1.0873785648351229D;
            // 
            // xrTableCell53
            // 
            this.xrTableCell53.Dpi = 96F;
            this.xrTableCell53.Multiline = true;
            this.xrTableCell53.Name = "xrTableCell53";
            this.xrTableCell53.Text = "Number of Contracts";
            this.xrTableCell53.Weight = 0.97087360432057845D;
            // 
            // xrTableCell54
            // 
            this.xrTableCell54.Dpi = 96F;
            this.xrTableCell54.Multiline = true;
            this.xrTableCell54.Name = "xrTableCell54";
            this.xrTableCell54.Text = "Total Contract Value";
            this.xrTableCell54.Weight = 0.99029149772740288D;
            // 
            // xrTableCell55
            // 
            this.xrTableCell55.Dpi = 96F;
            this.xrTableCell55.Multiline = true;
            this.xrTableCell55.Name = "xrTableCell55";
            this.xrTableCell55.Text = "Number of Contracts";
            this.xrTableCell55.Weight = 1.1844647430812123D;
            // 
            // xrTableCell56
            // 
            this.xrTableCell56.Dpi = 96F;
            this.xrTableCell56.Multiline = true;
            this.xrTableCell56.Name = "xrTableCell56";
            this.xrTableCell56.Text = "Total Contract Value";
            this.xrTableCell56.Weight = 1.0000014221786087D;
            // 
            // xrTableCell57
            // 
            this.xrTableCell57.Dpi = 96F;
            this.xrTableCell57.Multiline = true;
            this.xrTableCell57.Name = "xrTableCell57";
            this.xrTableCell57.Text = "Number of Contracts";
            this.xrTableCell57.Weight = 1.0000014221786087D;
            // 
            // xrTableCell58
            // 
            this.xrTableCell58.Dpi = 96F;
            this.xrTableCell58.Multiline = true;
            this.xrTableCell58.Name = "xrTableCell58";
            this.xrTableCell58.Text = "Total Contract Value";
            this.xrTableCell58.Weight = 1.0000014221786087D;
            // 
            // xrTableCell59
            // 
            this.xrTableCell59.Dpi = 96F;
            this.xrTableCell59.Multiline = true;
            this.xrTableCell59.Name = "xrTableCell59";
            this.xrTableCell59.Text = "Number of Contracts";
            this.xrTableCell59.Weight = 1.0000014221786087D;
            // 
            // xrTableCell60
            // 
            this.xrTableCell60.Dpi = 96F;
            this.xrTableCell60.Multiline = true;
            this.xrTableCell60.Name = "xrTableCell60";
            this.xrTableCell60.Text = "Total Contract Value";
            this.xrTableCell60.Weight = 1.0000014221786087D;
            // 
            // xrTableCell61
            // 
            this.xrTableCell61.Dpi = 96F;
            this.xrTableCell61.Multiline = true;
            this.xrTableCell61.Name = "xrTableCell61";
            this.xrTableCell61.Text = "Number of Contracts";
            this.xrTableCell61.Weight = 1.0000014221786087D;
            // 
            // xrTableCell62
            // 
            this.xrTableCell62.Dpi = 96F;
            this.xrTableCell62.Multiline = true;
            this.xrTableCell62.Name = "xrTableCell62";
            this.xrTableCell62.Text = "Total Contract Value";
            this.xrTableCell62.Weight = 1.0000014221786087D;
            // 
            // xrTableCell63
            // 
            this.xrTableCell63.Dpi = 96F;
            this.xrTableCell63.Multiline = true;
            this.xrTableCell63.Name = "xrTableCell63";
            this.xrTableCell63.Text = "Number of Contracts";
            this.xrTableCell63.Weight = 1.0000014221786087D;
            // 
            // xrTableCell64
            // 
            this.xrTableCell64.Dpi = 96F;
            this.xrTableCell64.Multiline = true;
            this.xrTableCell64.Name = "xrTableCell64";
            this.xrTableCell64.Text = "Total Contract Value";
            this.xrTableCell64.Weight = 1.0000014221786087D;
            // 
            // xrTableCell23
            // 
            this.xrTableCell23.Dpi = 96F;
            this.xrTableCell23.Multiline = true;
            this.xrTableCell23.Name = "xrTableCell23";
            this.xrTableCell23.Text = "Number of Contracts";
            this.xrTableCell23.Weight = 1.0000014221786087D;
            // 
            // xrTableCell40
            // 
            this.xrTableCell40.Dpi = 96F;
            this.xrTableCell40.Multiline = true;
            this.xrTableCell40.Name = "xrTableCell40";
            this.xrTableCell40.Text = "Total Contract Value";
            this.xrTableCell40.Weight = 1.0000014221786087D;
            // 
            // xrTableCell68
            // 
            this.xrTableCell68.Dpi = 96F;
            this.xrTableCell68.Multiline = true;
            this.xrTableCell68.Name = "xrTableCell68";
            this.xrTableCell68.Text = "Number of Contracts";
            this.xrTableCell68.Weight = 1.0000014221786087D;
            // 
            // xrTableCell72
            // 
            this.xrTableCell72.Dpi = 96F;
            this.xrTableCell72.Multiline = true;
            this.xrTableCell72.Name = "xrTableCell72";
            this.xrTableCell72.Text = "Total Contract Value";
            this.xrTableCell72.Weight = 1.0000014221786087D;
            // 
            // xrTableCell76
            // 
            this.xrTableCell76.Dpi = 96F;
            this.xrTableCell76.Multiline = true;
            this.xrTableCell76.Name = "xrTableCell76";
            this.xrTableCell76.Text = "Number of Contracts";
            this.xrTableCell76.Weight = 1.0000014221786087D;
            // 
            // xrTableCell80
            // 
            this.xrTableCell80.Dpi = 96F;
            this.xrTableCell80.Multiline = true;
            this.xrTableCell80.Name = "xrTableCell80";
            this.xrTableCell80.Text = "Total Contract Value";
            this.xrTableCell80.Weight = 1.0000014221786087D;
            // 
            // xrTableCell84
            // 
            this.xrTableCell84.Dpi = 96F;
            this.xrTableCell84.Multiline = true;
            this.xrTableCell84.Name = "xrTableCell84";
            this.xrTableCell84.Text = "Number of Contracts";
            this.xrTableCell84.Weight = 1.0000014221786087D;
            // 
            // xrTableCell88
            // 
            this.xrTableCell88.Dpi = 96F;
            this.xrTableCell88.Multiline = true;
            this.xrTableCell88.Name = "xrTableCell88";
            this.xrTableCell88.Text = "Total Contract Value";
            this.xrTableCell88.Weight = 1.0000014221786087D;
            // 
            // xrTableCell92
            // 
            this.xrTableCell92.Dpi = 96F;
            this.xrTableCell92.Multiline = true;
            this.xrTableCell92.Name = "xrTableCell92";
            this.xrTableCell92.Text = "Number of Contracts";
            this.xrTableCell92.Weight = 1.0000014221786087D;
            // 
            // xrTableCell96
            // 
            this.xrTableCell96.Dpi = 96F;
            this.xrTableCell96.Multiline = true;
            this.xrTableCell96.Name = "xrTableCell96";
            this.xrTableCell96.Text = "Total Contract Value";
            this.xrTableCell96.Weight = 1.0000014221786087D;
            // 
            // xrTableCell100
            // 
            this.xrTableCell100.Dpi = 96F;
            this.xrTableCell100.Multiline = true;
            this.xrTableCell100.Name = "xrTableCell100";
            this.xrTableCell100.Text = "Number of Contracts";
            this.xrTableCell100.Weight = 1.0000014221786087D;
            // 
            // xrTableCell104
            // 
            this.xrTableCell104.Dpi = 96F;
            this.xrTableCell104.Multiline = true;
            this.xrTableCell104.Name = "xrTableCell104";
            this.xrTableCell104.Text = "Total Contract Value";
            this.xrTableCell104.Weight = 1.0000014221786087D;
            // 
            // xrTableCell108
            // 
            this.xrTableCell108.Dpi = 96F;
            this.xrTableCell108.Multiline = true;
            this.xrTableCell108.Name = "xrTableCell108";
            this.xrTableCell108.Text = "Number of Contracts";
            this.xrTableCell108.Weight = 1.0000014221786087D;
            // 
            // xrTableCell112
            // 
            this.xrTableCell112.Dpi = 96F;
            this.xrTableCell112.Multiline = true;
            this.xrTableCell112.Name = "xrTableCell112";
            this.xrTableCell112.Text = "Total Contract Value";
            this.xrTableCell112.Weight = 1.0000014221786087D;
            // 
            // xrTableCell116
            // 
            this.xrTableCell116.Dpi = 96F;
            this.xrTableCell116.Multiline = true;
            this.xrTableCell116.Name = "xrTableCell116";
            this.xrTableCell116.Text = "Number of Contracts";
            this.xrTableCell116.Weight = 1.0000014221786087D;
            // 
            // xrTableCell120
            // 
            this.xrTableCell120.Dpi = 96F;
            this.xrTableCell120.Multiline = true;
            this.xrTableCell120.Name = "xrTableCell120";
            this.xrTableCell120.Text = "Total Contract Value";
            this.xrTableCell120.Weight = 1.0000014221786087D;
            // 
            // xrTableCell124
            // 
            this.xrTableCell124.Dpi = 96F;
            this.xrTableCell124.Multiline = true;
            this.xrTableCell124.Name = "xrTableCell124";
            this.xrTableCell124.Text = "xrTableCell124";
            this.xrTableCell124.Weight = 1.0000014221786087D;
            // 
            // ReportHeader
            // 
            this.ReportHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel1});
            this.ReportHeader.Dpi = 96F;
            this.ReportHeader.HeightF = 96F;
            this.ReportHeader.Name = "ReportHeader";
            // 
            // xrLabel1
            // 
            this.xrLabel1.Dpi = 96F;
            this.xrLabel1.Font = new DevExpress.Drawing.DXFont("Arial", 16F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(9.599805F, 34.71997F);
            this.xrLabel1.Multiline = true;
            this.xrLabel1.Name = "xrLabel1";
            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96F);
            this.xrLabel1.SizeF = new System.Drawing.SizeF(956.5187F, 51.68F);
            this.xrLabel1.StylePriority.UseFont = false;
            this.xrLabel1.StylePriority.UseTextAlignment = false;
            this.xrLabel1.Text = "Financing Contracts Through The Platform\t                                        " +
    "  Form 1.2.1";
            this.xrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // ReportFooter
            // 
            this.ReportFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable3});
            this.ReportFooter.Dpi = 96F;
            this.ReportFooter.HeightF = 97.59995F;
            this.ReportFooter.KeepTogether = true;
            this.ReportFooter.Name = "ReportFooter";
            // 
            // xrTable3
            // 
            this.xrTable3.BackColor = System.Drawing.Color.White;
            this.xrTable3.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTable3.Dpi = 96F;
            this.xrTable3.Font = new DevExpress.Drawing.DXFont("Arial", 8.5F);
            this.xrTable3.KeepTogether = true;
            this.xrTable3.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrTable3.Name = "xrTable3";
            this.xrTable3.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96F);
            this.xrTable3.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow7});
            this.xrTable3.SizeF = new System.Drawing.SizeF(2479.32F, 46.40001F);
            this.xrTable3.StylePriority.UseBackColor = false;
            this.xrTable3.StylePriority.UseBorders = false;
            this.xrTable3.StylePriority.UseFont = false;
            this.xrTable3.StylePriority.UseTextAlignment = false;
            this.xrTable3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrTableRow7
            // 
            this.xrTableRow7.BackColor = System.Drawing.Color.Gainsboro;
            this.xrTableRow7.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTableRow7.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell139,
            this.xrTableCell140,
            this.xrTableCell141,
            this.xrTableCell142,
            this.xrTableCell143,
            this.xrTableCell144,
            this.xrTableCell145,
            this.xrTableCell146,
            this.xrTableCell147,
            this.xrTableCell148,
            this.xrTableCell149,
            this.xrTableCell150,
            this.xrTableCell151,
            this.xrTableCell152,
            this.xrTableCell153,
            this.xrTableCell154,
            this.xrTableCell155,
            this.xrTableCell156,
            this.xrTableCell157,
            this.xrTableCell158,
            this.xrTableCell159,
            this.xrTableCell160,
            this.xrTableCell161,
            this.xrTableCell162,
            this.xrTableCell163,
            this.xrTableCell164,
            this.xrTableCell165,
            this.xrTableCell166,
            this.xrTableCell167,
            this.xrTableCell168,
            this.xrTableCell169,
            this.xrTableCell170});
            this.xrTableRow7.Dpi = 96F;
            this.xrTableRow7.Name = "xrTableRow7";
            this.xrTableRow7.StylePriority.UseBackColor = false;
            this.xrTableRow7.StylePriority.UseBorders = false;
            this.xrTableRow7.Weight = 1D;
            // 
            // xrTableCell139
            // 
            this.xrTableCell139.BackColor = System.Drawing.Color.Gainsboro;
            this.xrTableCell139.Dpi = 96F;
            this.xrTableCell139.Multiline = true;
            this.xrTableCell139.Name = "xrTableCell139";
            this.xrTableCell139.StylePriority.UseBackColor = false;
            this.xrTableCell139.Text = "Total";
            this.xrTableCell139.Weight = 1.2038824033440005D;
            // 
            // xrTableCell140
            // 
            this.xrTableCell140.BackColor = System.Drawing.Color.Silver;
            this.xrTableCell140.Dpi = 96F;
            this.xrTableCell140.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Sum([TotalApproved_Count])")});
            this.xrTableCell140.Multiline = true;
            this.xrTableCell140.Name = "xrTableCell140";
            this.xrTableCell140.StylePriority.UseBackColor = false;
            this.xrTableCell140.Text = "xrTableCell7";
            this.xrTableCell140.Weight = 0.97087387097906774D;
            // 
            // xrTableCell141
            // 
            this.xrTableCell141.BackColor = System.Drawing.Color.Silver;
            this.xrTableCell141.Dpi = 96F;
            this.xrTableCell141.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Sum([TotalApproved_Amount])")});
            this.xrTableCell141.Multiline = true;
            this.xrTableCell141.Name = "xrTableCell141";
            this.xrTableCell141.StylePriority.UseBackColor = false;
            this.xrTableCell141.Text = "xrTableCell8";
            this.xrTableCell141.TextFormatString = "{0:N0}";
            this.xrTableCell141.Weight = 1.0873785648351229D;
            // 
            // xrTableCell142
            // 
            this.xrTableCell142.Dpi = 96F;
            this.xrTableCell142.Multiline = true;
            this.xrTableCell142.Name = "xrTableCell142";
            this.xrTableCell142.Text = "0";
            this.xrTableCell142.Weight = 0.97087360432057845D;
            // 
            // xrTableCell143
            // 
            this.xrTableCell143.Dpi = 96F;
            this.xrTableCell143.Multiline = true;
            this.xrTableCell143.Name = "xrTableCell143";
            this.xrTableCell143.Text = "0";
            this.xrTableCell143.Weight = 0.99029149772740288D;
            // 
            // xrTableCell144
            // 
            this.xrTableCell144.Dpi = 96F;
            this.xrTableCell144.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Sum([HomeLoan_Count])")});
            this.xrTableCell144.Multiline = true;
            this.xrTableCell144.Name = "xrTableCell144";
            this.xrTableCell144.Text = "xrTableCell11";
            this.xrTableCell144.Weight = 1.1844647430812123D;
            // 
            // xrTableCell145
            // 
            this.xrTableCell145.Dpi = 96F;
            this.xrTableCell145.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Sum([HomeLoan_Amount])")});
            this.xrTableCell145.Multiline = true;
            this.xrTableCell145.Name = "xrTableCell145";
            this.xrTableCell145.Text = "xrTableCell12";
            this.xrTableCell145.TextFormatString = "{0:N0}";
            this.xrTableCell145.Weight = 1.0000014221786087D;
            // 
            // xrTableCell146
            // 
            this.xrTableCell146.Dpi = 96F;
            this.xrTableCell146.Multiline = true;
            this.xrTableCell146.Name = "xrTableCell146";
            this.xrTableCell146.Text = "0";
            this.xrTableCell146.Weight = 1.0000014221786087D;
            // 
            // xrTableCell147
            // 
            this.xrTableCell147.Dpi = 96F;
            this.xrTableCell147.Multiline = true;
            this.xrTableCell147.Name = "xrTableCell147";
            this.xrTableCell147.Text = "0";
            this.xrTableCell147.Weight = 1.0000014221786087D;
            // 
            // xrTableCell148
            // 
            this.xrTableCell148.Dpi = 96F;
            this.xrTableCell148.Multiline = true;
            this.xrTableCell148.Name = "xrTableCell148";
            this.xrTableCell148.Text = "0";
            this.xrTableCell148.Weight = 1.0000014221786087D;
            // 
            // xrTableCell149
            // 
            this.xrTableCell149.Dpi = 96F;
            this.xrTableCell149.Multiline = true;
            this.xrTableCell149.Name = "xrTableCell149";
            this.xrTableCell149.Text = "0";
            this.xrTableCell149.Weight = 1.0000014221786087D;
            // 
            // xrTableCell150
            // 
            this.xrTableCell150.Dpi = 96F;
            this.xrTableCell150.Multiline = true;
            this.xrTableCell150.Name = "xrTableCell150";
            this.xrTableCell150.Text = "0";
            this.xrTableCell150.Weight = 1.0000014221786087D;
            // 
            // xrTableCell151
            // 
            this.xrTableCell151.Dpi = 96F;
            this.xrTableCell151.Multiline = true;
            this.xrTableCell151.Name = "xrTableCell151";
            this.xrTableCell151.Text = "0";
            this.xrTableCell151.Weight = 1.0000014221786087D;
            // 
            // xrTableCell152
            // 
            this.xrTableCell152.Dpi = 96F;
            this.xrTableCell152.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Sum([AutoLeaseLoan_Count])")});
            this.xrTableCell152.Multiline = true;
            this.xrTableCell152.Name = "xrTableCell152";
            this.xrTableCell152.Text = "xrTableCell27";
            this.xrTableCell152.Weight = 1.0000014221786087D;
            // 
            // xrTableCell153
            // 
            this.xrTableCell153.Dpi = 96F;
            this.xrTableCell153.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Sum([AutoLeaseLoan_Amount])")});
            this.xrTableCell153.Multiline = true;
            this.xrTableCell153.Name = "xrTableCell153";
            this.xrTableCell153.Text = "xrTableCell28";
            this.xrTableCell153.TextFormatString = "{0:N0}";
            this.xrTableCell153.Weight = 1.0000014221786087D;
            // 
            // xrTableCell154
            // 
            this.xrTableCell154.Dpi = 96F;
            this.xrTableCell154.Multiline = true;
            this.xrTableCell154.Name = "xrTableCell154";
            this.xrTableCell154.Text = "0";
            this.xrTableCell154.Weight = 1.0000014221786087D;
            // 
            // xrTableCell155
            // 
            this.xrTableCell155.Dpi = 96F;
            this.xrTableCell155.Multiline = true;
            this.xrTableCell155.Name = "xrTableCell155";
            this.xrTableCell155.Text = "0";
            this.xrTableCell155.Weight = 1.0000014221786087D;
            // 
            // xrTableCell156
            // 
            this.xrTableCell156.Dpi = 96F;
            this.xrTableCell156.Multiline = true;
            this.xrTableCell156.Name = "xrTableCell156";
            this.xrTableCell156.Text = "0";
            this.xrTableCell156.Weight = 1.0000014221786087D;
            // 
            // xrTableCell157
            // 
            this.xrTableCell157.Dpi = 96F;
            this.xrTableCell157.Multiline = true;
            this.xrTableCell157.Name = "xrTableCell157";
            this.xrTableCell157.Text = "0";
            this.xrTableCell157.Weight = 1.0000014221786087D;
            // 
            // xrTableCell158
            // 
            this.xrTableCell158.Dpi = 96F;
            this.xrTableCell158.Multiline = true;
            this.xrTableCell158.Name = "xrTableCell158";
            this.xrTableCell158.Text = "0";
            this.xrTableCell158.Weight = 1.0000014221786087D;
            // 
            // xrTableCell159
            // 
            this.xrTableCell159.Dpi = 96F;
            this.xrTableCell159.Multiline = true;
            this.xrTableCell159.Name = "xrTableCell159";
            this.xrTableCell159.Text = "0";
            this.xrTableCell159.Weight = 1.0000014221786087D;
            // 
            // xrTableCell160
            // 
            this.xrTableCell160.Dpi = 96F;
            this.xrTableCell160.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Sum([PersonalLoan_Count])")});
            this.xrTableCell160.Multiline = true;
            this.xrTableCell160.Name = "xrTableCell160";
            this.xrTableCell160.Text = "xrTableCell44";
            this.xrTableCell160.Weight = 1.0000014221786087D;
            // 
            // xrTableCell161
            // 
            this.xrTableCell161.Dpi = 96F;
            this.xrTableCell161.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Sum([PersonalLoan_Amount])")});
            this.xrTableCell161.Multiline = true;
            this.xrTableCell161.Name = "xrTableCell161";
            this.xrTableCell161.Text = "xrTableCell46";
            this.xrTableCell161.TextFormatString = "{0:N0}";
            this.xrTableCell161.Weight = 1.0000014221786087D;
            // 
            // xrTableCell162
            // 
            this.xrTableCell162.Dpi = 96F;
            this.xrTableCell162.Multiline = true;
            this.xrTableCell162.Name = "xrTableCell162";
            this.xrTableCell162.Text = "0";
            this.xrTableCell162.Weight = 1.0000014221786087D;
            // 
            // xrTableCell163
            // 
            this.xrTableCell163.Dpi = 96F;
            this.xrTableCell163.Multiline = true;
            this.xrTableCell163.Name = "xrTableCell163";
            this.xrTableCell163.Text = "0";
            this.xrTableCell163.Weight = 1.0000014221786087D;
            // 
            // xrTableCell164
            // 
            this.xrTableCell164.Dpi = 96F;
            this.xrTableCell164.Multiline = true;
            this.xrTableCell164.Name = "xrTableCell164";
            this.xrTableCell164.Text = "0";
            this.xrTableCell164.Weight = 1.0000014221786087D;
            // 
            // xrTableCell165
            // 
            this.xrTableCell165.Dpi = 96F;
            this.xrTableCell165.Multiline = true;
            this.xrTableCell165.Name = "xrTableCell165";
            this.xrTableCell165.Text = "0";
            this.xrTableCell165.Weight = 1.0000014221786087D;
            // 
            // xrTableCell166
            // 
            this.xrTableCell166.Dpi = 96F;
            this.xrTableCell166.Multiline = true;
            this.xrTableCell166.Name = "xrTableCell166";
            this.xrTableCell166.Text = "0";
            this.xrTableCell166.Weight = 1.0000014221786087D;
            // 
            // xrTableCell167
            // 
            this.xrTableCell167.Dpi = 96F;
            this.xrTableCell167.Multiline = true;
            this.xrTableCell167.Name = "xrTableCell167";
            this.xrTableCell167.Text = "0";
            this.xrTableCell167.Weight = 1.0000014221786087D;
            // 
            // xrTableCell168
            // 
            this.xrTableCell168.Dpi = 96F;
            this.xrTableCell168.Multiline = true;
            this.xrTableCell168.Name = "xrTableCell168";
            this.xrTableCell168.Text = "0";
            this.xrTableCell168.Weight = 1.0000014221786087D;
            // 
            // xrTableCell169
            // 
            this.xrTableCell169.Dpi = 96F;
            this.xrTableCell169.Multiline = true;
            this.xrTableCell169.Name = "xrTableCell169";
            this.xrTableCell169.Text = "0";
            this.xrTableCell169.Weight = 1.0000014221786087D;
            // 
            // xrTableCell170
            // 
            this.xrTableCell170.Dpi = 96F;
            this.xrTableCell170.Multiline = true;
            this.xrTableCell170.Name = "xrTableCell170";
            this.xrTableCell170.Weight = 1.0000014221786087D;
            // 
            // DateFrom
            // 
            this.DateFrom.Description = "From";
            this.DateFrom.ExpressionBindings.AddRange(new DevExpress.XtraReports.Expressions.BasicExpressionBinding[] {
            new DevExpress.XtraReports.Expressions.BasicExpressionBinding("Value", "LocalDateTimeNow()")});
            this.DateFrom.Name = "DateFrom";
            this.DateFrom.Type = typeof(global::System.DateTime);
            this.DateFrom.ValueInfo = "2025-09-16";
            // 
            // DateTo
            // 
            this.DateTo.Description = "To";
            this.DateTo.ExpressionBindings.AddRange(new DevExpress.XtraReports.Expressions.BasicExpressionBinding[] {
            new DevExpress.XtraReports.Expressions.BasicExpressionBinding("Value", "LocalDateTimeNow()")});
            this.DateTo.Name = "DateTo";
            this.DateTo.Type = typeof(global::System.DateTime);
            this.DateTo.ValueInfo = "2025-09-16";
            // 
            // ProviderId
            // 
            this.ProviderId.AllowNull = true;
            this.ProviderId.Description = "Provider";
            this.ProviderId.MultiValue = true;
            this.ProviderId.Name = "ProviderId";
            this.ProviderId.SelectAllValues = true;
            dynamicListLookUpSettings1.DataMember = "Query_1";
            dynamicListLookUpSettings1.DataSource = this.sqlDataSource1;
            dynamicListLookUpSettings1.DisplayMember = "NameEn";
            dynamicListLookUpSettings1.ValueMember = "Id";
            this.ProviderId.ValueSourceSettings = dynamicListLookUpSettings1;
            // 
            // Form121
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.TopMargin,
            this.BottomMargin,
            this.Detail,
            this.GroupHeader1,
            this.ReportHeader,
            this.ReportFooter});
            this.ComponentStorage.AddRange(new System.ComponentModel.IComponent[] {
            this.sqlDataSource1});
            this.DataMember = "Query";
            this.DataSource = this.sqlDataSource1;
            this.Dpi = 96F;
            this.ExportOptions.Xls.SheetName = "Form 1.2.1";
            this.ExportOptions.Xlsx.SheetName = "Form 1.2.1";
            this.Font = new DevExpress.Drawing.DXFont("Arial", 9.75F);
            this.Landscape = true;
            this.Margins = new DevExpress.Drawing.DXMargins(7.68F, 3F, 95.99999F, 96F);
            this.PageHeight = 1123;
            this.PageWidth = 2500;
            this.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
            this.ParameterPanelLayoutItems.AddRange(new DevExpress.XtraReports.Parameters.ParameterPanelLayoutItem[] {
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.DateFrom, DevExpress.XtraReports.Parameters.Orientation.Horizontal),
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.DateTo, DevExpress.XtraReports.Parameters.Orientation.Horizontal),
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.ProviderId, DevExpress.XtraReports.Parameters.Orientation.Horizontal)});
            this.Parameters.AddRange(new DevExpress.XtraReports.Parameters.Parameter[] {
            this.DateFrom,
            this.DateTo,
            this.ProviderId});
            this.ReportUnit = DevExpress.XtraReports.UI.ReportUnit.Pixels;
            this.SnapGridSize = 12.5F;
            this.Version = "24.2";
            ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

		}

		#endregion

		private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
		private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
		private DevExpress.XtraReports.UI.DetailBand Detail;
		private DevExpress.XtraReports.UI.GroupHeaderBand GroupHeader1;
		private DevExpress.XtraReports.UI.ReportHeaderBand ReportHeader;
		private DevExpress.XtraReports.UI.ReportFooterBand ReportFooter;
		private DevExpress.XtraReports.UI.XRLabel xrLabel1;
		private DevExpress.XtraReports.UI.XRTable xrTable1;
		private DevExpress.XtraReports.UI.XRTableRow xrTableRow1;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell1;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell2;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell3;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell5;
		private DevExpress.XtraReports.UI.XRTableRow xrTableRow2;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell17;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell18;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell19;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell25;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell29;
		private DevExpress.XtraReports.UI.XRTableRow xrTableRow3;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell33;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell34;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell35;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell41;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell43;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell45;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell47;
		private DevExpress.XtraReports.UI.XRTableRow xrTableRow4;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell49;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell50;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell51;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell52;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell53;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell54;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell55;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell56;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell57;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell58;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell59;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell60;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell61;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell62;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell63;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell64;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell21;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell20;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell37;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell39;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell22;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell66;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell67;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell23;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell40;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell68;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell121;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell74;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell82;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell90;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell98;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell106;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell114;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell122;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell75;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell83;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell91;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell99;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell107;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell115;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell123;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell72;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell76;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell80;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell84;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell88;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell92;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell96;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell100;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell104;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell108;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell112;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell116;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell120;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell124;
		private DevExpress.XtraReports.UI.XRTable xrTable2;
		private DevExpress.XtraReports.UI.XRTableRow xrTableRow10;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell176;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell177;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell178;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell179;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell180;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell181;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell182;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell183;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell184;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell185;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell186;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell187;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell188;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell189;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell190;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell191;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell192;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell193;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell194;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell195;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell196;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell197;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell198;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell199;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell200;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell201;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell202;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell203;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell204;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell205;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell206;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell207;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell208;
		private DevExpress.DataAccess.Sql.SqlDataSource sqlDataSource1;
		private DevExpress.XtraReports.Parameters.Parameter DateFrom;
		private DevExpress.XtraReports.Parameters.Parameter DateTo;
		private DevExpress.XtraReports.Parameters.Parameter ProviderId;
		private DevExpress.XtraReports.UI.XRTable xrTable3;
		private DevExpress.XtraReports.UI.XRTableRow xrTableRow7;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell139;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell140;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell141;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell142;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell143;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell144;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell145;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell146;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell147;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell148;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell149;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell150;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell151;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell152;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell153;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell154;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell155;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell156;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell157;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell158;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell159;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell160;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell161;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell162;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell163;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell164;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell165;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell166;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell167;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell168;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell169;
		private DevExpress.XtraReports.UI.XRTableCell xrTableCell170;
	}
}
