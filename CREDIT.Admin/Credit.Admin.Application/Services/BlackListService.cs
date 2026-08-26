//using ClosedXML.Excel;
//using CREDIT.Core.Global;
//using FastMember;
//using NQDI.Admin.Application.Services.Interfaces;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;

//namespace NQDI.Admin.Application.Services
//{
//	public class BlackListService : IBlackListService
//	{
//		private readonly IAuthUnitOfWork unitOfWork;
//		private readonly GlobalInfo globalInfo;
//		public BlackListService(IAuthUnitOfWork unitOfWork, GlobalInfo globalInfo)
//		{
//			this.unitOfWork = unitOfWork;
//			this.globalInfo = globalInfo;
//		}
//		public async Task<PagingInvoiceResultDto<BlackListDto>> GetAll(BlackListPagingInputDto pagingInputDto)
//		{
//			PagingInvoiceResultDto<BlackListDto> result = new PagingInvoiceResultDto<BlackListDto>();
//			var resultTuple = await GetAllData(pagingInputDto, true);
//			List<BlackListDto> userTicketDto = (List<BlackListDto>)resultTuple.Item1;
//			result.Total = resultTuple.Item2;
//			if (userTicketDto != null && userTicketDto.Count > 0)
//				result.Result = userTicketDto.Skip(pagingInputDto.PageNumber * pagingInputDto.PageSize - pagingInputDto.PageSize).Take(pagingInputDto.PageSize).ToList();
//			return result;
//		}
//		public async Task<byte[]> ExportAll(BlackListPagingInputDto pagingInputDto)
//		{
//			var resultTuple = await GetAllData(pagingInputDto, true);
//			List<BlackListDto> userTicketDto = (List<BlackListDto>)resultTuple.Item1;
//			DataTable table = GenerateDatatable(userTicketDto);
//			XLWorkbook wb = new XLWorkbook();
//			wb.Worksheets.Add(table, "Sheet 1");
//			string filename = "blackList_" + DateTime.Now.Ticks.ToString() + ".xlsx";
//			var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot", filename);
//			wb.SaveAs(filePath);
//			byte[] byteArr = File.ReadAllBytes(filePath).ToArray();
//			File.Delete(filePath);
//			return byteArr;
//		}
//		private async Task<Tuple<ICollection<BlackListDto>, int>> GetAllData(BlackListPagingInputDto pagingInputDto, bool? isExport = null)
//		{
//			List<BlackListDto> userTicketDto = new List<BlackListDto>();
//			var userTickets = await this.unitOfWork.BlackListServiceRequestRepository.GetAllAsync(pagingInputDto, isExport);
//			userTicketDto = Mapper.MapperObject.Mapper.Map<List<BlackListDto>>(userTickets.Item1);
//			return new Tuple<ICollection<BlackListDto>, int>(userTicketDto, userTickets.Item2);
//		}
//		private static DataTable GenerateDatatable(List<BlackListDto> list)
//		{
//			DataTable resultTable = new DataTable();
//			using (var reader = ObjectReader.Create(list,
//				"ReferenceID",
//				"ClientID",
//				"ClientFullNameEn",
//				"ClientFullNameAr",
//				"IsTheUserOnBlacklist",
//				"CreateDate",
//				"CreateUserName",
//				"UpdateDate",
//				"UpdateUserName"))
//			{
//				resultTable.Load(reader);
//				resultTable.Columns["ReferenceID"].ColumnName = "ReferenceID";
//				resultTable.Columns["ClientID"].ColumnName = "ClientID";
//				resultTable.Columns["ClientFullNameEn"].ColumnName = "ClientFullNameEn";
//				resultTable.Columns["ClientFullNameAr"].ColumnName = "ClientFullNameAr";
//				resultTable.Columns["IsTheUserOnBlacklist"].ColumnName = "IsTheUserOnBlacklist";
//				resultTable.Columns["CreateDate"].ColumnName = "Create Date";
//				resultTable.Columns["CreateUserName"].ColumnName = "Create Username";
//				resultTable.Columns["UpdateDate"].ColumnName = "Update Date";
//				resultTable.Columns["UpdateUserName"].ColumnName = "Update Username";
//			}
//			return resultTable;
//		}
//	}
//}