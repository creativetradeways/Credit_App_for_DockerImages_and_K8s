//using ClosedXML.Excel;
//using CREDIT.Core.UnitOfWork;
//using NQDI.Dashboard.Application.Dto;
//using NQDI.Dashboard.Application.Dto.Notification;
//using NQDI.Dashboard.Application.Services.Interfaces;
//using NQDI.Dashboard.Core.Entities.NAQDIAutoLeasing;
//using NQDI.Dashboard.Core.Entities.NAQDICreditCard;
//using NQDI.Dashboard.Core.Entities.NAQDIPersonalLoan;
//using NQDI.Dashboard.Core.Global;
//using NQDI.Dashboard.Core.UnitOfWork;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;
//namespace NQDI.Admin.Application.Services
//{
//	public class MemberService : IMemberService
//	{
//		private readonly IUnitOfWork unitOfWork;
//        private readonly IAuthUnitOfWork authUnitOfWork;

//        private readonly GlobalInfo globalInfo;
//		public MemberService(INQDIUnitOfWork unitOfWork, IAuthUnitOfWork authUnitOfWork, GlobalInfo globalInfo)
//		{
//			this.unitOfWork = unitOfWork;
//			this.globalInfo = globalInfo;
//			this.authUnitOfWork	= authUnitOfWork;
//		}
//		public async Task<PagingResultDto<MemberDto>> GetAll(MemeberPagingInputDto pagingInputDto)
//		{
//			var result = new PagingResultDto<MemberDto>();
//			var allData = await GetAllData(pagingInputDto, true);
//			List<MemberDto> MemberDto = (List<MemberDto>)allData.Result;
//			result.Total = allData.Total;
//			if (MemberDto!= null &&MemberDto.Count > 0)
//				result.Result =MemberDto.Skip(pagingInputDto.PageNumber * pagingInputDto.PageSize - pagingInputDto.PageSize).Take(pagingInputDto.PageSize).ToList();
//			return result;
//		}
//		private async Task<PagingResultDto<MemberDto>> GetAllData(MemeberPagingInputDto pagingInputDto, bool? isExport = null)
//		{
//			PagingResultDto<MemberDto> MemberDto = new PagingResultDto<MemberDto>();
//			switch (GlobalInfo.productTypeId)
//			{
//				case "1":
//					var PersonalLoanUsers = await unitOfWork.User.GetUserWithLoans(pagingInputDto, isExport);
//					var PersonalLoanYakeenClients = await unitOfWork.YakeenClient.GetAll(pagingInputDto);
//					var Loans = await unitOfWork.UserLoan.GetUserLoanWithDates(pagingInputDto);
//					List<UserWithLoans> resultSetLoans = new List<UserWithLoans>();
//					foreach (var user in PersonalLoanUsers.Item1)
//					{
//						user.UserLoans = Loans.Where(l => l.CreateUser == user.Id).ToList();
//						if (PersonalLoanYakeenClients.Any(a => a.ClientId == user.ClientId))
//						{
//							user.Gender = PersonalLoanYakeenClients.Where(l => l.ClientId == user.ClientId).Select(y => y.SexDescEn).FirstOrDefault();
//							user.SocialStatus = PersonalLoanYakeenClients.Where(l => l.ClientId == user.ClientId).Select(y => y.MaritalStatusDescEn).FirstOrDefault();
//							resultSetLoans.Add(user);
//						}
//						else
//						{
//							continue;
//						}
//					}
//					if (pagingInputDto.OrderByField.ToLower()=="gender")
//					{
//						var order = pagingInputDto.OrderType.ToLower()=="desc" ? resultSetLoans.OrderByDescending(a => a.Gender) : resultSetLoans.OrderBy(a => a.Gender);
//						MemberDto.Result = Mapper.MapperObject.Mapper.Map<List<MemberDto>>(order);
//					}
//					else
//					{
//						MemberDto.Result = Mapper.MapperObject.Mapper.Map<List<MemberDto>>(resultSetLoans);
//					}
//					MemberDto.Total = resultSetLoans.Count;
//					break;
//				case "2":
//					var CreditCardUsers = await unitOfWork.User.GetUserWithCreditCards(pagingInputDto, isExport);
//					var CreditCardYakeenClients = await unitOfWork.YakeenClient.GetAll(pagingInputDto);
//					var CreditCards = await unitOfWork.UserCreditCard.GetUserCreditCardWithDates(pagingInputDto);
//					List<UserWithCreditCards> resultSetCreditCards = new List<UserWithCreditCards>();
//					foreach (var user in CreditCardUsers.Item1)
//					{
//						user.UserCreditCards = CreditCards.Where(l => l.CreateUser == user.Id).ToList();
//						if (CreditCardYakeenClients.Any(a => a.ClientId == user.ClientId))
//						{
//							user.Gender = CreditCardYakeenClients.Where(l => l.ClientId == user.ClientId).Select(y => y.SexDescEn).FirstOrDefault();
//							user.SocialStatus = CreditCardYakeenClients.Where(l => l.ClientId == user.ClientId).Select(y => y.MaritalStatusDescEn).FirstOrDefault();
//							resultSetCreditCards.Add(user);
//						}
//						else
//						{
//							continue;
//						}
//					}
//					if (pagingInputDto.OrderByField.ToLower()=="gender")
//					{
//						var order = pagingInputDto.OrderType.ToLower()=="desc" ? resultSetCreditCards.OrderByDescending(a => a.Gender) : resultSetCreditCards.OrderBy(a => a.Gender);
//						MemberDto.Result = Mapper.MapperObject.Mapper.Map<List<MemberDto>>(order);
//					}
//					else
//					{
//						MemberDto.Result = Mapper.MapperObject.Mapper.Map<List<MemberDto>>(resultSetCreditCards);
//					}
//					MemberDto.Total = resultSetCreditCards.Count;
//					break;
//				case "3":
//					var AutoLeasingUsers = await unitOfWork.User.GetUserWithAutoLeasings(pagingInputDto, isExport);
//					var AutoLeasingYakeenClients = await unitOfWork.YakeenClient.GetAll(pagingInputDto);
//					var AutoLeasings = await unitOfWork.UserVehcile.GetUserVehcileWithDates(pagingInputDto);
//					List<UserWithVehcile> resultSetAutoLeasings = new List<UserWithVehcile>();
//					foreach (var user in AutoLeasingUsers.Item1)
//					{
//						user.UserVehicls = AutoLeasings.Where(l => l.CreateUser == user.Id).ToList();
//						if (AutoLeasingYakeenClients.Any(a => a.ClientId == user.ClientId))
//						{
//							user.Gender = AutoLeasingYakeenClients.Where(l => l.ClientId == user.ClientId).Select(y => y.SexDescEn).FirstOrDefault();
//							user.SocialStatus = AutoLeasingYakeenClients.Where(l => l.ClientId == user.ClientId).Select(y => y.MaritalStatusDescEn).FirstOrDefault();
//							resultSetAutoLeasings.Add(user);
//						}
//						else
//						{
//							continue;
//						}
//					}
//					if (pagingInputDto.OrderByField.ToLower()=="gender")
//					{
//						var order = pagingInputDto.OrderType.ToLower()=="desc" ? resultSetAutoLeasings.OrderByDescending(a => a.Gender) : resultSetAutoLeasings.OrderBy(a => a.Gender);
//						MemberDto.Result = Mapper.MapperObject.Mapper.Map<List<MemberDto>>(order);
//					}
//					else
//					{
//						MemberDto.Result = Mapper.MapperObject.Mapper.Map<List<MemberDto>>(resultSetAutoLeasings);
//					}
//					MemberDto.Total = resultSetAutoLeasings.Count;
//					break;
//				default:
//					break;
//			}
//			return MemberDto;
//		}
//		public async Task<byte[]> ExportAll(MemeberPagingInputDto pagingInputDto)
//		{
//			var allData = await GetAllData(pagingInputDto, true);
//			List<MemberDto> MemberDto = (List<MemberDto>)allData.Result;
//			DataTable table = GenerateDatatable(MemberDto);
//			//return GenerateFileData(resultTable);
//			XLWorkbook wb = new XLWorkbook();
//			wb.Worksheets.Add(table, "Sheet 1");
//			string filename = "ExportResult_" + System.DateTime.Now.Ticks.ToString() + ".xlsx";
//			var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot", filename);
//			wb.SaveAs(filePath);
//			byte[] byteArr = File.ReadAllBytes(filePath).ToArray();
//			File.Delete(filePath);
//			return byteArr;
//		}
 
//		private static DataTable GenerateDatatable(List<MemberDto> list)
//		{
//			DataTable resultTable = new DataTable();
//			resultTable.Columns.Add("ClientId");
//			resultTable.Columns.Add("UserName");
//			resultTable.Columns.Add("Email");
//			resultTable.Columns.Add("PhoneNumber");
//			resultTable.Columns.Add("ProviderName");
//			resultTable.Columns.Add("LoanAmount");
//			resultTable.Columns.Add("Commission");
//			resultTable.Columns.Add("IsAmountTransfered");
//			resultTable.Columns.Add("AmountTransferedDate");
//			resultTable.Columns.Add("IsCommissionTransfered");
//			resultTable.Columns.Add("CommissionTransferedDate");
//			resultTable.Columns.Add("QuotationNo");
//			resultTable.Columns.Add("TransferAmount");
//			resultTable.Columns["ClientId"].ColumnName = "Client Id";
//			resultTable.Columns["UserName"].ColumnName = "UserName";
//			resultTable.Columns["Email"].ColumnName = "Email";
//			resultTable.Columns["PhoneNumber"].ColumnName = "Phone Number";
//			resultTable.Columns["ProviderName"].ColumnName = "Provider Name";
//			resultTable.Columns["LoanAmount"].ColumnName = "Loan Amount";
//			resultTable.Columns["Commission"].ColumnName = "Commission";
//			resultTable.Columns["IsAmountTransfered"].ColumnName = "Is Amount Transfered";
//			resultTable.Columns["AmountTransferedDate"].ColumnName = "Amount Transfered Date";
//			resultTable.Columns["IsCommissionTransfered"].ColumnName = "Is Commission Transfered";
//			resultTable.Columns["CommissionTransferedDate"].ColumnName = "Commission Transfered Date";
//			resultTable.Columns["QuotationNo"].ColumnName = "Quotation Number";
//			resultTable.Columns["TransferAmount"].ColumnName = "Transfer Amount";
//			foreach (MemberDto member in list)
//			{
//				if (member.UserProducts.Count>0)
//				{
//					foreach (var loan in member.UserProducts)
//					{
//						resultTable.Rows.Add(new Object[]{
//				member.ClientId,
//				member.UserName,
//				member.Email,
//				member.PhoneNumber,
//				loan.ProviderName,
//				loan.LoanAmount,
//				loan.Commission,
//				loan.IsAmountTransfered,
//				loan.AmountTransferedDate,
//				loan.IsCommissionTransfered,
//				loan.CommissionTransferedDate,
//				loan.QuotationNo,
//				loan.TransferAmount
//					});
//					}
//				}
//				else
//				{
//					resultTable.Rows.Add(new Object[]{
//				member.ClientId,
//				member.UserName,
//				member.Email,
//				member.PhoneNumber
//					});
//				}
//			}
//			return resultTable;
//		}
//		public async Task<MemberDto> DisableEnable(string id)
//		{
//			MemberDto memberDto = new MemberDto();
//			var member = await this.unitOfWork.User.GetByIdAsync(id);
//			member.IsActive = member.IsActive ? false : true;
//			await unitOfWork.CompleteAsync();
//			memberDto = Mapper.MapperObject.Mapper.Map<MemberDto>(member);
//			return memberDto;
//		}
//		public async Task<List<SocialStatusDto>> GetMaritalStatusCodeLookup()
//		{
//			List<SocialStatusDto> socialStatusDtos = new List<SocialStatusDto>();
//			var Users = await unitOfWork.SocialStatus.GetAllAsync();
//			return socialStatusDtos;
//		}
//	}
//}