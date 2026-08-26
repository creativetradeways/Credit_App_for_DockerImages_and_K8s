using ClosedXML.Excel;
using Credit.Admin.Application.Dto.FinanceDto;
using Credit.Admin.Application.Dto.InvoiceDto;
using CREDIT.Core;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using FastMember;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Dto.Notification;
using NQDI.Admin.Application.Services.Interfaces;
using NQDI.Admin.Core.IDto.Notification;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace NQDI.Admin.Application.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly GlobalInfo globalInfo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppSettingsConfiguration appSettings;
        public InvoiceService(IUnitOfWork unitOfWork, GlobalInfo globalInfo, AppSettingsConfiguration appSettings)
        {
            this._unitOfWork = unitOfWork;
            this.globalInfo = globalInfo;
            this.appSettings = appSettings;
        }
        public async Task<PagingInvoiceResultDto<InvoiceDto>> GetAll(InvoicePagingInputDto pagingInputDto, CancellationToken token)
        {
            //var result = new PagingInvoiceResultDto<InvoiceDto>();
            //List<InvoiceDto> InvoiceDto = await GetAllData(pagingInputDto);
            //result.Total = InvoiceDto.Count;
            //if (InvoiceDto != null && InvoiceDto.Count > 0)
            //    result.Result = InvoiceDto.Skip(pagingInputDto.PageNumber * pagingInputDto.PageSize - pagingInputDto.PageSize).Take(pagingInputDto.PageSize).ToList();
            //return result;

            var result = await _unitOfWork.Invoice.GetAllAsync(pagingInputDto, token);
            var list = Mapper.MapperObject.Mapper.Map<List<InvoiceDto>>(result.Item1);
            var response = new PagingInvoiceResultDto<InvoiceDto>
            {
                Result = list,
                Total = result.Item2,
            };
            return response;
        }
        public async Task<byte[]> ExportAll(InvoicePagingInputDto pagingInputDto, CancellationToken token)
        {
            //List<InvoiceDto> InvoiceDto = await GetAllData(pagingInputDto);
            var result = await _unitOfWork.Invoice.GetAllAsync(pagingInputDto, token);
            DataTable table = GenerateDatatable(result.Item1);
            //return GenerateFileData(resultTable);
            XLWorkbook wb = new XLWorkbook();
            wb.Worksheets.Add(table, "Sheet 1");
            string filename = "ExportResult_" + DateTime.Now.Ticks.ToString() + ".xlsx";
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot", filename);
            wb.SaveAs(filePath);
            byte[] byteArr = File.ReadAllBytes(filePath).ToArray();
            File.Delete(filePath);
            return byteArr;

        }


        public async Task<bool> UpdateInvoiceStatus(UpdateInvoiceStatusDto request, CancellationToken token)
        {

            try
            {
                var selectedInvoice = await _unitOfWork.Invoice.FindFirstAsync(item=>item.Id==request.InvoiceID, token);

                selectedInvoice.InvoiceStatus = (int)request.InvoiceStatus;
                await _unitOfWork.CompleteAsync(token);
                return true;
            }
            catch (System.Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                throw;
            }
        }


        //private async Task<List<InvoiceDto>> GetAllData(InvoicePagingInputDto pagingInputDto, CancellationToken token)
        //{
        //    //here 
        //    var data = (from i in _unitOfWork.Invoice.Find(x => true).Include(x => x.InvoiceFile)
        //                join r in _unitOfWork.FundingResponse.Find(x => true) on i.ReferenceId equals r.ReferenceId
        //                join q in _unitOfWork.ApprovementQueue.Find(x => true) on i.ReferenceId equals q.ReferenceId
        //                select new InvoiceDto
        //                {
        //                    Id = i.Id,
        //                    ReferenceId = r.ReferenceId,
        //                    CreateDate = i.CreateDate,
        //                    ProviderName = i.ProviderName,
        //                    SerialNo = i.SerialNo,
        //                    ServerIp = i.InvoiceFile[0].ServerIp,
        //                    FilePath = i.InvoiceFile[0].FilePath,
        //                    FileName = i.InvoiceFile[0].FileName,
        //                    ServiceRequest = q.ServiceRequest,
        //                    ServiceResponse = q.ServiceResponse,
        //                    ProviderId = r.ProviderId,
        //                }).AsQueryable();
        //    if (pagingInputDto.ReferenceID != null)
        //        data = data.Where(x => x.ReferenceId == pagingInputDto.ReferenceID);
        //    if (pagingInputDto.FinanceProvider != null)
        //        data = data.Where(x => x.ProviderId == pagingInputDto.FinanceProvider);
        //    if (pagingInputDto.MemberID != null)
        //        data = data.Where(x => x.ClientId == pagingInputDto.MemberID);
        //    if (pagingInputDto.FromDate != null)
        //        data = data.Where(x => x.CreateDate >= pagingInputDto.FromDate);
        //    if (pagingInputDto.ToDate != null)
        //        data = data.Where(x => x.CreateDate <= pagingInputDto.ToDate);
        //    var d = data.ToList();
        //    return d;
        //}

        private static ExportedFileDto GenerateFileData(DataTable resultTable)
        {
            ExportedFileDto exportedFileDto = new ExportedFileDto();
            using (XLWorkbook wb = new XLWorkbook())
            {
                resultTable.TableName = "Sheet1";
                wb.Worksheets.Add(resultTable);
                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    exportedFileDto.FileContents = stream.ToArray();
                }
            }
            exportedFileDto.FileName = "ExportedInvoice" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
            exportedFileDto.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            return exportedFileDto;
        }
        private static DataTable GenerateDatatable(ICollection<Invoice> list)
        {
            DataTable resultTable = new DataTable();
            using (var reader = ObjectReader.Create(list,
                "CreateDate",
                "ReferenceId",
                "ClientId",
                "ProviderName",
                "SerialNo",
                "ServiceRequest",
                "ServiceResponse"))
            {
                resultTable.Load(reader);
                resultTable.Columns["CreateDate"].ColumnName = "Create Date";
                resultTable.Columns["ReferenceId"].ColumnName = "Reference Id";
                resultTable.Columns["ClientId"].ColumnName = "Client Id";
                resultTable.Columns["ProviderName"].ColumnName = "Provider Name";
                resultTable.Columns["SerialNo"].ColumnName = "Invoice No";
                resultTable.Columns["ServiceRequest"].ColumnName = "Service Request";
                resultTable.Columns["ServiceResponse"].ColumnName = "Service Response";
            }
            return resultTable;
        }
        //private string GetSourceDatabaseName()
        //{
        //    System.Data.Common.DbConnectionStringBuilder builder = new System.Data.Common.DbConnectionStringBuilder();
        //    switch (GlobalInfo.productTypeId)
        //    {
        //        case "1":
        //            builder.ConnectionString = appSettings.ConnectionStrings.NAQDIDB;
        //            break;
        //        case "2":
        //            builder.ConnectionString = appSettings.ConnectionStrings.NAQDIDB;
        //            break;
        //        case "3":
        //            builder.ConnectionString = appSettings.ConnectionStrings.NAQDIDB;
        //            break;
        //        default:
        //            break;
        //    }
        //    string databaseNamee = builder["Initial Catalog"] as string;
        //    return databaseNamee;
        //}
    }
}