//using ClosedXML.Excel;
//using CREDIT.Core.Global;
//using CREDIT.Core.UnitOfWork;
//using FastMember;
//using NQDI.Admin.Application.Dto;
//using NQDI.Admin.Application.Dto.Notification;
//using NQDI.Admin.Application.Services.Interfaces;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.IO;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//namespace NQDI.Admin.Application.Services
//{
//	public class FinanceReportService : IFinanceReportService
//	{
//		private readonly IUnitOfWork unitOfWork;
//		private readonly GlobalInfo globalInfo;
//		public FinanceReportService(IUnitOfWork unitOfWork, GlobalInfo globalInfo)
//		{
//			this.unitOfWork = unitOfWork;
//			this.globalInfo = globalInfo;
//		}
//		public async Task<PagingResultDto<FinanceReportDto>> GetAll(FinanceReportPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			var result = new PagingResultDto<FinanceReportDto>();
//			var allData = await GetAllData(pagingInputDto, token);
//			List<FinanceReportDto> FinanceReportDto = (List<FinanceReportDto>)allData.Result;
//			result.Total = allData.Total;
//			if (FinanceReportDto!= null && FinanceReportDto.Count > 0)
//				result.Result =FinanceReportDto.Skip(pagingInputDto.PageNumber * pagingInputDto.PageSize - pagingInputDto.PageSize).Take(pagingInputDto.PageSize).ToList();
//			return result;
//		}
//		public async Task<byte[]> ExportAll(FinanceReportPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			var allData = await GetAllData(pagingInputDto, token);
//			List<FinanceReportDto> FinanceReportDto = (List<FinanceReportDto>)allData.Result;
//			DataTable table = GenerateDatatable(FinanceReportDto);
//			XLWorkbook wb = new XLWorkbook();
//			wb.Worksheets.Add(table, "Sheet 1");
//			string filename = "blackList_" + DateTime.Now.Ticks.ToString() + ".xlsx";
//			var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot", filename);
//			wb.SaveAs(filePath);
//			byte[] byteArr = File.ReadAllBytes(filePath).ToArray();
//			File.Delete(filePath);
//			return byteArr;
//			//return GenerateFileData(resultTable);
//		}
//		private async Task<PagingResultDto<FinanceReportDto>> GetAllData(FinanceReportPagingInputDto pagingInputDto, CancellationToken token, bool? isExport = null)
//		{
//			PagingResultDto<FinanceReportDto> result = new PagingResultDto<FinanceReportDto>();
//			switch (GlobalInfo.productTypeId)
//			{
//				case "1":
//					var PersonalLoanRequests = await unitOfWork.UserLoan.GetFinanceReport(pagingInputDto);
//					result.Result = Mapper.MapperObject.Mapper.Map<List<FinanceReportDto>>(PersonalLoanRequests);
//					result.Total = PersonalLoanRequests.Count;
//					break;
//				case "2":
//					var CreditCardRequests = await unitOfWork.UserCreditCard.GetFinanceReport(pagingInputDto);
//					result.Result = Mapper.MapperObject.Mapper.Map<List<FinanceReportDto>>(CreditCardRequests);
//					result.Total = CreditCardRequests.Count;
//					break;
//				case "3":
//					var AutoLeasingRequests = await unitOfWork.UserVehcile.GetFinanceReport(pagingInputDto);
//					result.Result = Mapper.MapperObject.Mapper.Map<List<FinanceReportDto>>(AutoLeasingRequests);
//					result.Total = AutoLeasingRequests.Count;
//					break;
//				default:
//					break;
//			}
//			return result;
//		}
	 
//		private static DataTable GenerateDatatable(List<FinanceReportDto> list)
//		{
//			try
//			{
//				DataTable resultTable = new DataTable();
//				using (var reader = ObjectReader.Create(list,
//					"Id",
//					"LoanIssueDate",
//					"FinanceInvoice",
//					"LoanReferenceId",
//					"FinanceProviderId",
//					"FinanceProviderName",
//					"Commission",
//					"Request",
//					"Response"))
//				{
//					resultTable.Load(reader);
//					resultTable.Columns["Id"].ColumnName = "Id";
//					resultTable.Columns["LoanIssueDate"].ColumnName = "LoanIssueDate";
//					resultTable.Columns["FinanceInvoice"].ColumnName = "FinanceInvoice";
//					resultTable.Columns["LoanReferenceId"].ColumnName = "LoanReferenceId";
//					resultTable.Columns["FinanceProviderId"].ColumnName = "FinanceProviderId";
//					resultTable.Columns["FinanceProviderName"].ColumnName = "FinanceProviderName";
//					resultTable.Columns["Commission"].ColumnName = "Commission";
//					resultTable.Columns["Request"].ColumnName = "Request";
//					resultTable.Columns["Response"].ColumnName = "Response";
//				}
//				return resultTable;
//			}
//			catch (Exception ex)
//			{
//				throw;
//			}
//		}
//	}
//}