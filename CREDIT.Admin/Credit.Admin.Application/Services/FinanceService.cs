
using Credit.Admin.Application.Dto.FinanceDto;
using CREDIT.Auth.Core.Dto.User;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Core.Global;
using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Services.Interfaces;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
namespace NQDI.Admin.Application.Services
{
    public class FinanceService : IFinanceService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly GlobalInfo globalInfo;
        public FinanceService(IUnitOfWork unitOfWork, GlobalInfo globalInfo)
        {
            this.unitOfWork = unitOfWork;
            this.globalInfo = globalInfo;
        }

        public Task<IList<FinanceUserDto>> GetAllFinanceUsers(CancellationToken token) 
        {
            return unitOfWork.FinanceUser.GetAllFinanceUser(token);

            
        }
        public async Task<FinanceUser> GetAllFinanceUsersByID(CancellationToken token) 
        {
           
            return await unitOfWork.FinanceUser.GetFinanceUserByID(this.globalInfo.UserId, token);


        }
        public async Task<bool> UpdateFinanceUserRole (UpdateFinanceUserRoleDto request, CancellationToken token) 
        {

            try
            {
                var selectedFinanceUser = await unitOfWork.FinanceUser.GetFinanceUserByID(request.UserId, token);

                selectedFinanceUser.FinanceUserRole = request.Role;
                await unitOfWork.CompleteAsync(token);
                return true;
            }
            catch (System.Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                throw;
            }
        }

        //public async Task<PagingResultDto<FinanceDto>> GetAll(FinancePagingInputDto pagingInputDto, CancellationToken token)
        //{
        //    var result = new PagingResultDto<FinanceDto>();
        //    var allData = await GetAllData(pagingInputDto, token);
        //    List<FinanceDto> FinanceDto = (List<FinanceDto>)allData.Result;
        //    result.Total = allData.Total;
        //    if (FinanceDto != null && FinanceDto.Count > 0)
        //        result.Result = FinanceDto.Skip(pagingInputDto.PageNumber * pagingInputDto.PageSize - pagingInputDto.PageSize).Take(pagingInputDto.PageSize).ToList();
        //    return result;
        //}
        //public async Task<byte[]> ExportAll(FinancePagingInputDto pagingInputDto, CancellationToken token)
        //{
        //    var allData = await GetAllData(pagingInputDto, token);
        //    List<FinanceDto> FinanceDto = (List<FinanceDto>)allData.Result;
        //    DataTable table = GenerateDatatable(FinanceDto);
        //    XLWorkbook wb = new XLWorkbook();
        //    wb.Worksheets.Add(table, "Sheet 1");
        //    string filename = "blackList_" + DateTime.Now.Ticks.ToString() + ".xlsx";
        //    var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot", filename);
        //    wb.SaveAs(filePath);
        //    byte[] byteArr = File.ReadAllBytes(filePath).ToArray();
        //    File.Delete(filePath);
        //    return byteArr;
        //}
        //private async Task<PagingResultDto<FinanceDto>> GetAllData(FinancePagingInputDto pagingInputDto, CancellationToken token, bool? isExport = null)
        //{
        //    PagingResultDto<FinanceDto> result = new PagingResultDto<FinanceDto>();
        //    var res = await unitOfWork.ApprovementQueue.GetAllAsync(pagingInputDto, GlobalInfo.productTypeId, isExport, token);
        //    result.Result = Mapper.MapperObject.Mapper.Map<List<FinanceDto>>(res.Item1);
        //    result.Total = res.Item2;
        //    return result;
        //}

        //private static DataTable GenerateDatatable(List<FinanceDto> list)
        //{
        //    DataTable resultTable = new DataTable();
        //    using (var reader = ObjectReader.Create(list,
        //        "ProviderName",
        //        "Key",
        //        "QuotationNo",
        //        "ProcessingTries",
        //        "ReferenceId",
        //        "ExternalId",
        //        "ServiceRequest",
        //        "ServiceResponse",
        //        "ErrorDescription",
        //        "ProccessedOn",
        //        "UserName",
        //        "CreateUserName",
        //        "CreateDate"))
        //    {
        //        resultTable.Load(reader);
        //        resultTable.Columns["ProviderName"].ColumnName = "Provider Name";
        //        resultTable.Columns["Key"].ColumnName = "Key";
        //        resultTable.Columns["QuotationNo"].ColumnName = "Quotation Number";
        //        resultTable.Columns["ProcessingTries"].ColumnName = "Processing Tries";
        //        resultTable.Columns["ReferenceId"].ColumnName = "Reference Id";
        //        resultTable.Columns["ExternalId"].ColumnName = "External Id";
        //        resultTable.Columns["ServiceRequest"].ColumnName = "Service Request";
        //        resultTable.Columns["ServiceResponse"].ColumnName = "Service Response";
        //        resultTable.Columns["ErrorDescription"].ColumnName = "Error Description";
        //        resultTable.Columns["ProccessedOn"].ColumnName = "Proccessed On";
        //        resultTable.Columns["UserName"].ColumnName = "UserName";
        //        resultTable.Columns["CreateUserName"].ColumnName = "Create UserName";
        //        resultTable.Columns["CreateDate"].ColumnName = "Create Date";
        //    }
        //    return resultTable;
        //}
    }
}