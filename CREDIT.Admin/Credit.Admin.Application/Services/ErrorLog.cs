//using ClosedXML.Excel;
//using CREDIT.Core;
//using CREDIT.Core.Global;
//using CREDIT.Core.UnitOfWork;
//using FastMember;
//using Microsoft.Data.SqlClient;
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
//	public class ErrorLog : IErrorLog
//	{
//		private readonly IUnitOfWork unitOfWork;
//		private readonly AppSettingsConfiguration appSettings;
//		public ErrorLog(IUnitOfWork unitOfWork, AppSettingsConfiguration appSettings)
//		{
//			this.unitOfWork = unitOfWork;
//			this.appSettings = appSettings;
//		}
//		public async Task<PagingResultDto<ErrorLogDto>> GetAll(ErrorLogPagingInputDto pagingInputDtoEmailNotification, CancellationToken token)
//		{
//			PagingResultDto<ErrorLogDto> pagingResultDto = new PagingResultDto<ErrorLogDto>();
//			var ErrorLogDto = await GetAllData(pagingInputDto);
//			pagingResultDto.Total = ErrorLogDto.Count;
//			if (ErrorLogDto!= null && ErrorLogDto.Count > 0)
//				pagingResultDto.Result =ErrorLogDto.Skip(pagingInputDto.PageNumber * pagingInputDto.PageSize - pagingInputDto.PageSize).Take(pagingInputDto.PageSize).ToList();
//			return pagingResultDto;
//		}
//		public async Task<PagingResultDto<ErrorLogDto>> GetErrorCounts(ErrorLogPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			PagingResultDto<ErrorLogDto> pagingResultDto = new PagingResultDto<ErrorLogDto>();
//			pagingInputDto.FromDate = DateTime.Now.AddHours(-24);
//			pagingInputDto.ToDate = DateTime.Now;
//            //var ErrorLogDto = await GetAllData(pagingInputDto);
//            List<ErrorLogDto> ErrorLogDto = new List<ErrorLogDto>();

//            if (ErrorLogDto!= null && ErrorLogDto.Count > 0)
//			{
//				pagingResultDto.TotalInPast24Hours = ErrorLogDto.Count;
//				pagingResultDto.TotalInPastHour = ErrorLogDto.Where(a => a.CreateDate >= pagingInputDto.ToDate.Value.AddMinutes(-60)).ToList().Count;
//			}
//			return pagingResultDto;
//		}
//		public async Task<byte[]> ExportAll(ErrorLogPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			var ErrorLogDto = await GetAllData(pagingInputDto);
//			DataTable table = GenerateDatatable(ErrorLogDto.ToList());
//			XLWorkbook wb = new XLWorkbook();
//			wb.Worksheets.Add(table, "Sheet 1");
//			string filename = "ExportResult_" + DateTime.Now.Ticks.ToString() + ".xlsx";
//			var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot", filename);
//			wb.SaveAs(filePath);
//			byte[] byteArr = File.ReadAllBytes(filePath).ToArray();
//			File.Delete(filePath);
//			return byteArr;
//			//return GenerateFileData(resultTable);
//		}
//		private async Task<List<ErrorLogDto>> GetAllData(ErrorLogPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			string databaseName = GetSourceDatabaseName();
//			List<ErrorLogDto> ErrorLogDto = new List<ErrorLogDto>();
//			var logs = await unitOfWork.ExecStoredProcedure("getAllErrorLog"
//				, new SqlParameter("@fromDate", SqlDbType.DateTime) { Value = pagingInputDto.FromDate }
//				, new SqlParameter("@toDate", SqlDbType.DateTime) { Value = pagingInputDto.ToDate }
//				, new SqlParameter("@dbName", SqlDbType.NVarChar) { Value = databaseName }
//				);
//			foreach (DataRow row in logs.Rows)
//			{
//				ErrorLogDto errorLogDto = new ErrorLogDto();
//				errorLogDto.Id = long.Parse(row["Id"]?.ToString());
//				errorLogDto.MethodName = row["Method"]?.ToString();
//				errorLogDto.EntityName = row["EntityName"]?.ToString();
//				errorLogDto.CreateUser = row["CreateUser"]?.ToString();
//				errorLogDto.ErrorCode = row["ErrorCode"]?.ToString();
//				errorLogDto.ErrorDescription = row["ErrorDescription"]?.ToString();
//				errorLogDto.CreateDate = (DateTime)row["CreateDate"];
//				ErrorLogDto.Add(errorLogDto);
//			}
//			return ErrorLogDto;
//		}
//		private static ExportedFileDto GenerateFileData(DataTable resultTable)
//		{
//			ExportedFileDto exportedFileDto = new ExportedFileDto();
//			using (XLWorkbook wb = new XLWorkbook())
//			{
//				resultTable.TableName = "Sheet1";
//				wb.Worksheets.Add(resultTable);
//				using (MemoryStream stream = new MemoryStream())
//				{
//					wb.SaveAs(stream);
//					exportedFileDto.FileContents = stream.ToArray();
//				}
//			}
//			exportedFileDto.FileName = "ExportedErrorLog"+ DateTime.Now.ToString("yyyyMMddHHmmss")+".xlsx";
//			exportedFileDto.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
//			return exportedFileDto;
//		}
//		private static DataTable GenerateDatatable(List<ErrorLogDto> list)
//		{
//			DataTable resultTable = new DataTable();
//			using (var reader = ObjectReader.Create(list,
//				"CreateDate",
//				"EntityName",
//				"MethodName",
//				"ErrorCode",
//				"ErrorDescription",
//				"CreateUser"))
//			{
//				resultTable.Load(reader);
//				resultTable.Columns["CreateDate"].ColumnName = "Create Date";
//				resultTable.Columns["EntityName"].ColumnName = "Entity Name";
//				resultTable.Columns["MethodName"].ColumnName = "Method Name";
//				resultTable.Columns["ErrorCode"].ColumnName = "Error Code";
//				resultTable.Columns["ErrorDescription"].ColumnName = "Error Description";
//				resultTable.Columns["CreateUser"].ColumnName = "User Id";
//			}
//			return resultTable;
//		}
//		private string GetSourceDatabaseName()
//		{
//			System.Data.Common.DbConnectionStringBuilder builder = new System.Data.Common.DbConnectionStringBuilder();
//			switch (GlobalInfo.productTypeId)
//			{
//				case "1":
//					builder.ConnectionString = appSettings.ConnectionStrings.NAQDILogDB;
//					break;
//				case "2":
//					builder.ConnectionString = appSettings.ConnectionStrings.NAQDILogDB;
//					break;
//				case "3":
//					builder.ConnectionString = appSettings.ConnectionStrings.NAQDILogDB;
//					break;
//				default:
//					break;
//			}
//			string databaseNamee = builder["Initial Catalog"] as string;
//			return databaseNamee;
//		}
//	}
//}