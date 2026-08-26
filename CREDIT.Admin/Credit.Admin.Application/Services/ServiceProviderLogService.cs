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
//	public class ServiceProviderLogService : IServiceProviderLogService
//	{
//		private readonly IUnitOfWork unitOfWork;
//        private readonly IAuthUnitOfWorkLog authUnitOfWork;

//        private readonly AppSettingsConfiguration appSettings;
//		public ServiceProviderLogService(IUnitOfWork unitOfWork, IAuthUnitOfWorkLog authUnitOfWork , AppSettingsConfiguration appSettings)
//		{
//			this.unitOfWork = unitOfWork;
//            this.authUnitOfWork = authUnitOfWork;
//            this.appSettings = appSettings;
//		}
//		public async Task<PagingResultDto<ServiceProviderLogDto>> GetAll(ServiceProviderLogPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			var result = new PagingResultDto<ServiceProviderLogDto>();
//			var serviceProviderLogDto = await GetAllData(pagingInputDto);
//			result.Total = serviceProviderLogDto.Count();
//			if (serviceProviderLogDto!= null && serviceProviderLogDto.Count > 0)
//				result.Result =serviceProviderLogDto.Skip(pagingInputDto.PageNumber * pagingInputDto.PageSize - pagingInputDto.PageSize).Take(pagingInputDto.PageSize).ToList();
//			return result;
//		}
//		public async Task<byte[]> ExportAll(ServiceProviderLogPagingInputDto pagingInputDto)
//		{
//			var serviceProviderLogDto = await GetAllData(pagingInputDto, true);
//			DataTable table = GenerateDatatable(serviceProviderLogDto); 
//			XLWorkbook wb = new XLWorkbook();
//			wb.Worksheets.Add(table, "Sheet 1");
//			string filename = "ExportResult_" + DateTime.Now.Ticks.ToString() + ".xlsx";
//			var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot", filename);
//			wb.SaveAs(filePath);
//			byte[] byteArr = File.ReadAllBytes(filePath).ToArray();
//			File.Delete(filePath);
//			return byteArr;
//		}
//		private async Task<List<ServiceProviderLogDto>> GetAllData(ServiceProviderLogPagingInputDto input, CancellationToken token, bool? isExport = null)
//		{
//            var logs = new List<ServiceProviderLogDto>();
//            switch (input.serviceNum)
//            {
//                case serviceEnum.Nafath:
//                    var Ahlialogs = authUnitOfWork.NafathIntegration.Find(x => true);
//                    if (input.ErrorCode.HasValue)
//                        Ahlialogs = Ahlialogs.Where(x => x.ErrorCode == input.ErrorCode.ToString());
//                    if (input.FromDate.HasValue)
//                        Ahlialogs = Ahlialogs.Where(x => x.CreateDate >= input.FromDate);
//                    if (input.ToDate.HasValue)
//                        Ahlialogs = Ahlialogs.Where(x => x.CreateDate <= input.ToDate);
//                    logs = Ahlialogs.Select(x => new ServiceProviderLogDto()
//                    {
//                        CreateDate = x.CreateDate,
//                        ErrorCode = x.ErrorCode,
//                        ErrorDescription = x.ErrorDescription,
//                        Id = x.Id,
//                        Method = x.Method,                        
//                        Request = x.Request,
//                        Response = x.Response,
//                        ReadOnly = true
//                    }).ToList();
//                    break;
//                case serviceEnum.Yakeen:
//                    var yakeenlogs = authUnitOfWork.YakeenIntegration.Find(x => true);
//                    if (input.ErrorCode.HasValue)
//                        yakeenlogs = yakeenlogs.Where(x => x.ErrorCode == input.ErrorCode.ToString());
//                    if (input.FromDate.HasValue)
//                        yakeenlogs = yakeenlogs.Where(x => x.CreateDate >= input.FromDate);
//                    if (input.ToDate.HasValue)
//                        yakeenlogs = yakeenlogs.Where(x => x.CreateDate <= input.ToDate);
//                    logs = yakeenlogs.Select(x => new ServiceProviderLogDto()
//                    {
//                        CreateDate = x.CreateDate,
//                        ErrorCode = x.ErrorCode,
//                        ErrorDescription = x.ErrorDescription,
//                        Id = x.Id,
//                        Method = x.Method,
//                        Request = x.Request,
//                        Response = x.Response,
//                        ReadOnly = true
//                    }).ToList();
//                    break;

//                case serviceEnum.BlackList:
//                    var blacklistlogs = authUnitOfWork.BlackListIntegration.Find(x => true);
//                    if (input.ErrorCode.HasValue)
//                        blacklistlogs = blacklistlogs.Where(x => x.ErrorCode == input.ErrorCode.ToString());
//                    if (input.FromDate.HasValue)
//                        blacklistlogs = blacklistlogs.Where(x => x.CreateDate >= input.FromDate);
//                    if (input.ToDate.HasValue)
//                        blacklistlogs = blacklistlogs.Where(x => x.CreateDate <= input.ToDate);
//                    logs = blacklistlogs.Select(x => new ServiceProviderLogDto()
//                    {
//                        CreateDate = x.CreateDate,
//                        ErrorCode = x.ErrorCode,
//                        ErrorDescription = x.ErrorDescription,
//                        Id = x.Id,
//                        Method = x.Method,
//                        Request = x.Request,
//                        Response = x.Response,
//                        ReadOnly = true
//                    }).ToList();
//                    break;

//                case serviceEnum.Dakhlee:
//                    var Dakhleelogs = authUnitOfWork.DakhleeIntegration.Find(x => true);
//                    if (input.ErrorCode.HasValue)
//                        Dakhleelogs = Dakhleelogs.Where(x => x.ErrorCode == input.ErrorCode.ToString());
//                    if (input.FromDate.HasValue)
//                        Dakhleelogs = Dakhleelogs.Where(x => x.CreateDate >= input.FromDate);
//                    if (input.ToDate.HasValue)
//                        Dakhleelogs = Dakhleelogs.Where(x => x.CreateDate <= input.ToDate);
//                    logs = Dakhleelogs.Select(x => new ServiceProviderLogDto()
//                    {
//                        CreateDate = x.CreateDate,
//                        ErrorCode = x.ErrorCode,
//                        ErrorDescription = x.ErrorDescription,
//                        Id = x.Id,
//                        Method = x.Method,
//                        Request = x.Request,
//                        Response = x.Response,
//                        ReadOnly = true
//                    }).ToList();
//                    break;

//                case serviceEnum.Elm:
//                    var elmlogs = authUnitOfWork.ElmIntegration.Find(x => true);
//                    if (input.ErrorCode.HasValue)
//                        elmlogs = elmlogs.Where(x => x.ErrorCode == input.ErrorCode.ToString());
//                    if (input.FromDate.HasValue)
//                        elmlogs = elmlogs.Where(x => x.CreateDate >= input.FromDate);
//                    if (input.ToDate.HasValue)
//                        elmlogs = elmlogs.Where(x => x.CreateDate <= input.ToDate);
//                    logs = elmlogs.Select(x => new ServiceProviderLogDto()
//                    {
//                        CreateDate = x.CreateDate,
//                        ErrorCode = x.ErrorCode,
//                        ErrorDescription = x.ErrorDescription,
//                        Id = x.Id,
//                        Method = x.Method,
//                        Request = x.Request,
//                        Response = x.Response,
//                        ReadOnly = true
//                    }).ToList();
//                    break;

//                case serviceEnum.Sima:
//                    var Simalogs = authUnitOfWork.SimahIntegration.Find(x => true);
//                    if (input.ErrorCode.HasValue)
//                        Simalogs = Simalogs.Where(x => x.ErrorCode == input.ErrorCode.ToString());
//                    if (input.FromDate.HasValue)
//                        Simalogs = Simalogs.Where(x => x.CreateDate >= input.FromDate);
//                    if (input.ToDate.HasValue)
//                        Simalogs = Simalogs.Where(x => x.CreateDate <= input.ToDate);
//                    logs = Simalogs.Select(x => new ServiceProviderLogDto()
//                    {
//                        CreateDate = x.CreateDate,
//                        ErrorCode = x.ErrorCode,
//                        ErrorDescription = x.ErrorDescription,
//                        Id = x.Id,
//                        Method = x.Method,
//                        Request = x.Request,
//                        Response = x.Response,
//                        ReadOnly = true
//                    }).ToList();
//                    break;

                 

//            }

//            return logs;
//        }
 
//		private static DataTable GenerateDatatable(List<ServiceProviderLogDto> list)
//		{
//			DataTable resultTable = new DataTable();
//			using (var reader = ObjectReader.Create(list,
//				"Request",
//				"Response",
//				"ClientId",
//				"UserAgent",
//				"Method",
//				"QueryString",
//				"Input",
//				"CreateDate",
//				"ServerIp",
//				"Channel",
//				"UserIp",
//				"ServiceResponseTimeInSeconds",
//				"ErrorDescription",
//				"InnerException",
//				"serviceType",
//				"serviceNum"))
//			{
//				resultTable.Load(reader);
//				resultTable.Columns["Request"].ColumnName = "Request";
//				resultTable.Columns["Response"].ColumnName = "Response";
//				resultTable.Columns["ClientId"].ColumnName = "Client Id";
//				resultTable.Columns["UserAgent"].ColumnName = "User Agent";
//				resultTable.Columns["Method"].ColumnName = "Method";
//				resultTable.Columns["QueryString"].ColumnName = "Query String";
//				resultTable.Columns["Input"].ColumnName = "Input";
//				resultTable.Columns["CreateDate"].ColumnName = "Create Date";
//				resultTable.Columns["ServerIp"].ColumnName = "Server Ip";
//				resultTable.Columns["Channel"].ColumnName = "Channel";
//				resultTable.Columns["UserIp"].ColumnName = "User Ip";
//				resultTable.Columns["ServiceResponseTimeInSeconds"].ColumnName = "Service Response Time In Seconds";
//				resultTable.Columns["ErrorDescription"].ColumnName = "Error Description";
//				resultTable.Columns["InnerException"].ColumnName = "Inner Exception";
//				resultTable.Columns["serviceType"].ColumnName = "service Type";
//				resultTable.Columns["serviceNum"].ColumnName = "service Number";
//			}
//			return resultTable;
//		}
	 
//	}
//}