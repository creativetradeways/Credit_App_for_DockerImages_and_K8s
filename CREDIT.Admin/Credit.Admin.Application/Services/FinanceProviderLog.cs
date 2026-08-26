//using ClosedXML.Excel;
//using CREDIT.Core;
//using CREDIT.Core.UnitOfWork;
//using FastMember;
//using Microsoft.Data.SqlClient;
//using NQDI.Admin.Application.Dto;
//using NQDI.Admin.Application.Dto.Notification;
//using NQDI.Admin.Application.Enums;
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
//	public class FinanceProviderLog : IFinanceProviderLog
//	{
//		private readonly IUnitOfWork unitOfWork;
//        private readonly IUnitOfWorkLog _unitOfWorkLog;

//        private readonly AppSettingsConfiguration appSettings;
//		public FinanceProviderLog(IUnitOfWork unitOfWork, IUnitOfWorkLog  unitOfWorkLog,  AppSettingsConfiguration appSettings)
//		{
//			this.unitOfWork = unitOfWork;
//			this.appSettings = appSettings;
//            _unitOfWorkLog = unitOfWorkLog;

//        }
//		public async Task<PagingResultDto<FinanceProviderLogDto>> GetAll(FinanceProviderLogPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			var result = new PagingResultDto<FinanceProviderLogDto>();
//			var FinanceProviderLogDto = await GetAllData(pagingInputDto, token);
//			result.Total = FinanceProviderLogDto.Count();
//			if (FinanceProviderLogDto!= null && FinanceProviderLogDto.Count > 0)
//				result.Result =FinanceProviderLogDto.Skip(pagingInputDto.PageNumber * pagingInputDto.PageSize - pagingInputDto.PageSize).Take(pagingInputDto.PageSize).ToList();
//			return result;
//		}
//		public async Task<byte[]> ExportAll(FinanceProviderLogPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			var FinanceProviderLogDto = await GetAllData(pagingInputDto, token, true);
//			DataTable table = GenerateDatatable(FinanceProviderLogDto);
//			XLWorkbook wb = new XLWorkbook();
//			wb.Worksheets.Add(table, "Sheet 1");
//			string filename = "blackList_" + DateTime.Now.Ticks.ToString() + ".xlsx";
//			var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot", filename);
//			wb.SaveAs(filePath);
//			byte[] byteArr = File.ReadAllBytes(filePath).ToArray();
//			File.Delete(filePath);
//			return byteArr; 
//		}
//		//private async Task<List<FinanceProviderLogDto>> GetAllData(FinanceProviderLogPagingInputDto input, CancellationToken token, bool? isExport = null)
//		//{
//  //          var logs = new List<FinanceProviderLogDto>();
//  //          switch (input.ProviderId)
//  //          {
//  //              case  FinanceProvidersEnum.Alahli:
//  //                  var Ahlialogs = _unitOfWorkLog.AlahliIntegration.Find(x => true);
//  //                  if (input.ErrorCode.HasValue)
//  //                      Ahlialogs = Ahlialogs.Where(x => x.ErrorCode == input.ErrorCode.ToString());
//  //                  if (input.FromDate.HasValue)
//  //                      Ahlialogs = Ahlialogs.Where(x => x.CreateDate >= input.FromDate);
//  //                  if (input.ToDate.HasValue)
//  //                      Ahlialogs = Ahlialogs.Where(x => x.CreateDate <= input.ToDate);
//  //                  logs = Ahlialogs.Select(x => new FinanceProviderLogDto()
//  //                  {
//  //                      CreateDate = x.CreateDate,
//  //                      ErrorCode = x.ErrorCode,
//  //                      ErrorDescription = x.ErrorDescription,
//  //                      Id = x.Id,
//  //                      Method = x.Method,
//  //                      ProviderId = FinanceProvidersEnum.Alahli.GetHashCode(),
//  //                      ProviderName = x.ProviderName,
//  //                      ReferenceId = x.ReferenceId,
//  //                      Request = x.Request,
//  //                      Response = x.Response,
//  //                      ReadOnly = true
//  //                  }).ToList();
//  //                  break;
//  //              case  FinanceProvidersEnum.Aljazira:
//  //                  var Aljaziralogs = _unitOfWorkLog.AljaziraIntegration.Find(x => true);
//  //                  if (input.ErrorCode.HasValue)
//  //                      Aljaziralogs = Aljaziralogs.Where(x => x.ErrorCode == input.ErrorCode.ToString());
//  //                  if (input.FromDate.HasValue)
//  //                      Aljaziralogs = Aljaziralogs.Where(x => x.CreateDate >= input.FromDate);
//  //                  if (input.ToDate.HasValue)
//  //                      Aljaziralogs = Aljaziralogs.Where(x => x.CreateDate <= input.ToDate);
//  //                  logs = Aljaziralogs.Select(x => new FinanceProviderLogDto()
//  //                  {
//  //                      CreateDate = x.CreateDate,
//  //                      ErrorCode = x.ErrorCode,
//  //                      ErrorDescription = x.ErrorDescription,
//  //                      Id = x.Id,
//  //                      Method = x.Method,
//  //                      ProviderId = FinanceProvidersEnum.Aljazira.GetHashCode(),
//  //                      ProviderName = x.ProviderName,
//  //                      ReferenceId = x.ReferenceId,
//  //                      Request = x.Request,
//  //                      Response = x.Response,
//  //                      ReadOnly = true
//  //                  }).ToList();
//  //                  break;
//  //              case  FinanceProvidersEnum.Sbn:
//  //                  var sbnlogs = _unitOfWorkLog.SbnIntegration.Find(x => true);
//  //                  if (input.ErrorCode.HasValue)
//  //                      sbnlogs = sbnlogs.Where(x => x.ErrorCode == input.ErrorCode.ToString());
//  //                  if (input.FromDate.HasValue)
//  //                      sbnlogs = sbnlogs.Where(x => x.CreateDate >= input.FromDate);
//  //                  if (input.ToDate.HasValue)
//  //                      sbnlogs = sbnlogs.Where(x => x.CreateDate <= input.ToDate);
//  //                  logs = sbnlogs.Select(x => new FinanceProviderLogDto()
//  //                  {
//  //                      CreateDate = x.CreateDate,
//  //                      ErrorCode = x.ErrorCode,
//  //                      ErrorDescription = x.ErrorDescription,
//  //                      Id = x.Id,
//  //                      Method = x.Method,
//  //                      ProviderId = FinanceProvidersEnum.Sbn.GetHashCode(),
//  //                      ProviderName = x.ProviderName,
//  //                      ReferenceId = x.ReferenceId,
//  //                      Request = x.Request,
//  //                      Response = x.Response,
//  //                      ReadOnly = true
//  //                  }).ToList();
//  //                  break;
//  //              case  FinanceProvidersEnum.Sab:
//  //                  var sablogs = _unitOfWorkLog.SabIntegration.Find(x => true);
//  //                  if (input.ErrorCode.HasValue)
//  //                      sablogs = sablogs.Where(x => x.ErrorCode == input.ErrorCode.ToString());
//  //                  if (input.FromDate.HasValue)
//  //                      sablogs = sablogs.Where(x => x.CreateDate >= input.FromDate);
//  //                  if (input.ToDate.HasValue)
//  //                      sablogs = sablogs.Where(x => x.CreateDate <= input.ToDate);
//  //                  logs = sablogs.Select(x => new FinanceProviderLogDto()
//  //                  {
//  //                      CreateDate = x.CreateDate,
//  //                      ErrorCode = x.ErrorCode,
//  //                      ErrorDescription = x.ErrorDescription,
//  //                      Id = x.Id,
//  //                      Method = x.Method,
//  //                      ProviderId = FinanceProvidersEnum.Sab.GetHashCode(),
//  //                      ProviderName = x.ProviderName,
//  //                      ReferenceId = x.ReferenceId,
//  //                      Request = x.Request,
//  //                      Response = x.Response,
//  //                      ReadOnly = true
//  //                  }).ToList();
//  //                  break;
//  //              case  FinanceProvidersEnum.Albilad:
//  //                  var Albiladlogs = _unitOfWorkLog.AlbiladIntegration.Find(x => true);
//  //                  if (input.ErrorCode.HasValue)
//  //                      Albiladlogs = Albiladlogs.Where(x => x.ErrorCode == input.ErrorCode.ToString());
//  //                  if (input.FromDate.HasValue)
//  //                      Albiladlogs = Albiladlogs.Where(x => x.CreateDate >= input.FromDate);
//  //                  if (input.ToDate.HasValue)
//  //                      Albiladlogs = Albiladlogs.Where(x => x.CreateDate <= input.ToDate);
//  //                  logs = Albiladlogs.Select(x => new FinanceProviderLogDto()
//  //                  {
//  //                      CreateDate = x.CreateDate,
//  //                      ErrorCode = x.ErrorCode,
//  //                      ErrorDescription = x.ErrorDescription,
//  //                      Id = x.Id,
//  //                      Method = x.Method,
//  //                      ProviderId = FinanceProvidersEnum.Albilad.GetHashCode(),
//  //                      ProviderName = x.ProviderName,
//  //                      ReferenceId = x.ReferenceId,
//  //                      Request = x.Request,
//  //                      Response = x.Response,
//  //                      ReadOnly = true
//  //                  }).ToList();
//  //                  break;
//  //              case FinanceProvidersEnum.Alinma:
//  //                  var Alinmalogs = _unitOfWorkLog.AlinmaIntegration.Find(x => true);
//  //                  if (input.ErrorCode.HasValue)
//  //                      Alinmalogs = Alinmalogs.Where(x => x.ErrorCode == input.ErrorCode.ToString());
//  //                  if (input.FromDate.HasValue)
//  //                      Alinmalogs = Alinmalogs.Where(x => x.CreateDate >= input.FromDate);
//  //                  if (input.ToDate.HasValue)
//  //                      Alinmalogs = Alinmalogs.Where(x => x.CreateDate <= input.ToDate);
//  //                  logs = Alinmalogs.Select(x => new FinanceProviderLogDto()
//  //                  {
//  //                      CreateDate = x.CreateDate,
//  //                      ErrorCode = x.ErrorCode,
//  //                      ErrorDescription = x.ErrorDescription,
//  //                      Id = x.Id,
//  //                      Method = x.Method,
//  //                      ProviderId = FinanceProvidersEnum.Alinma.GetHashCode(),
//  //                      ProviderName = x.ProviderName,
//  //                      ReferenceId = x.ReferenceId,
//  //                      Request = x.Request,
//  //                      Response = x.Response,
//  //                      ReadOnly = true
//  //                  }).ToList();
//  //                  break;

//  //              case FinanceProvidersEnum.Alrajhi:
//  //                  var Alrajhilogs = _unitOfWorkLog.AlrajhiIntegration.Find(x => true);
//  //                  if (input.ErrorCode.HasValue)
//  //                      Alrajhilogs = Alrajhilogs.Where(x => x.ErrorCode == input.ErrorCode.ToString());
//  //                  if (input.FromDate.HasValue)
//  //                      Alrajhilogs = Alrajhilogs.Where(x => x.CreateDate >= input.FromDate);
//  //                  if (input.ToDate.HasValue)
//  //                      Alrajhilogs = Alrajhilogs.Where(x => x.CreateDate <= input.ToDate);
//  //                  logs = Alrajhilogs.Select(x => new FinanceProviderLogDto()
//  //                  {
//  //                      CreateDate = x.CreateDate,
//  //                      ErrorCode = x.ErrorCode,
//  //                      ErrorDescription = x.ErrorDescription,
//  //                      Id = x.Id,
//  //                      Method = x.Method,
//  //                      ProviderId = FinanceProvidersEnum.Alinma.GetHashCode(),
//  //                      ProviderName = x.ProviderName,
//  //                      ReferenceId = x.ReferenceId,
//  //                      Request = x.Request,
//  //                      Response = x.Response,
//  //                      ReadOnly = true
//  //                  }).ToList();
//  //                  break;
//  //          }

//  //          return logs;
//  //      }
		 
//		private static DataTable GenerateDatatable(List<FinanceProviderLogDto> list)
//		{
//			DataTable resultTable = new DataTable();
//			using (var reader = ObjectReader.Create(list,
//				"ProviderId",
//				"ProviderName",
//				"Method",
//				"Request",
//				"Response",
//				"ErrorCode",
//				"CreateDate"))
//			{
//				resultTable.Load(reader);
//				resultTable.Columns["ProviderId"].ColumnName = "Provider Id";
//				resultTable.Columns["ProviderName"].ColumnName = "Provider Name";
//				resultTable.Columns["Method"].ColumnName = "Method";
//				resultTable.Columns["Request"].ColumnName = "Request";
//				resultTable.Columns["Response"].ColumnName = "Response";
//				resultTable.Columns["ErrorCode"].ColumnName = "Error Code";
//				resultTable.Columns["CreateDate"].ColumnName = "Create Date";
//			}
//			return resultTable;
//		}
		 
//	}
//}