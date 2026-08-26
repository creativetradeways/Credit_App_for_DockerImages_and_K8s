using ClosedXML.Excel;
using CREDIT.Core;
using CREDIT.Core.Dto.NQDI.Provider;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using FastMember;
using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Dto.Notification;
using NQDI.Admin.Application.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace NQDI.Admin.Application.Services
{
    public class ProviderService : IProviderService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly GlobalInfo globalInfo;
        private readonly AppSettingsConfiguration appSettings;
        public ProviderService(IUnitOfWork unitOfWork, GlobalInfo globalInfo, AppSettingsConfiguration appSettings)
        {
            this.unitOfWork = unitOfWork;
            this.globalInfo = globalInfo;
            this.appSettings = appSettings;
        }
        public async Task<PagingResultDto<ProviderDto>> GetAll(ProviderPagingInputDto pagingInputDto, CancellationToken token)
        {
            var result = new PagingResultDto<ProviderDto>();
            List<ProviderDto> ProviderDto = await GetAllData(pagingInputDto, token);
            result.Total = ProviderDto.Count;
            if (ProviderDto != null && ProviderDto.Count > 0)
                result.Result = ProviderDto.Skip(pagingInputDto.PageNumber * pagingInputDto.PageSize - pagingInputDto.PageSize).Take(pagingInputDto.PageSize).ToList();
            return result;
        }
        public async Task<byte[]> ExportAll(ProviderPagingInputDto pagingInputDto, CancellationToken token)
        {
            List<ProviderDto> ProviderDto = await GetAllData(pagingInputDto, token, true);
            DataTable table = GenerateDatatable(ProviderDto);
            XLWorkbook wb = new XLWorkbook();
            wb.Worksheets.Add(table, "Sheet 1");
            string filename = "ExportResult_" + DateTime.Now.Ticks.ToString() + ".xlsx";
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot", filename);
            wb.SaveAs(filePath);
            byte[] byteArr = File.ReadAllBytes(filePath).ToArray();
            File.Delete(filePath);
            return byteArr;
        }
        private async Task<List<ProviderDto>> GetAllData(ProviderPagingInputDto pagingInputDto, CancellationToken token, bool? isExport = null)
        {
            List<ProviderDto> ProviderDto = new List<ProviderDto>();
            var PersonalLoanProviders = await this.unitOfWork.Provider.GetAllAsync(pagingInputDto, token);
            ProviderDto = Mapper.MapperObject.Mapper.Map<List<ProviderDto>>(PersonalLoanProviders.Item1);
            return ProviderDto;
        }
        public async Task<ProviderDto> GetProviderById(long Id, CancellationToken token)
        {
            ProviderDto ProviderDto = new ProviderDto();
            var PersonalLoanProviders = await this.unitOfWork.Provider.GetByIdAsync(Id, token);
            ProviderDto = Mapper.MapperObject.Mapper.Map<ProviderDto>(PersonalLoanProviders);

            return ProviderDto;
        }

        private static DataTable GenerateDatatable(List<ProviderDto> list)
        {
            DataTable resultTable = new DataTable();
            using (var reader = ObjectReader.Create(list,
                "NameAr",
                "NameEn",
                "Key",
                "BankCode",
                "DescriptionAr",
                "DescriptionEn",
                "MaxTrials",
                "QuotaionUrl",
                "ApprovalUrl",
                "InitialQuotaionUrl",
                "LastEnd",
                "LastStart",
                "LastSuccess"))
            {
                resultTable.Load(reader);
                resultTable.Columns["NameAr"].ColumnName = "Name in Arabic";
                resultTable.Columns["NameEn"].ColumnName = "Name in English";
                resultTable.Columns["Key"].ColumnName = "Key";
                resultTable.Columns["BankCode"].ColumnName = "Bank Code";
                resultTable.Columns["DescriptionAr"].ColumnName = "Description in Arabic";
                resultTable.Columns["DescriptionEn"].ColumnName = "Description in English";
                resultTable.Columns["MaxTrials"].ColumnName = "Maximum Trials";
                resultTable.Columns["QuotaionUrl"].ColumnName = "Quotaion Url";
                resultTable.Columns["ApprovalUrl"].ColumnName = "Approval Url";
                resultTable.Columns["InitialQuotaionUrl"].ColumnName = "Initial Quotaion Url";
                resultTable.Columns["LastEnd"].ColumnName = "Last End";
                resultTable.Columns["LastStart"].ColumnName = "Last Start";
                resultTable.Columns["LastSuccess"].ColumnName = "Last Success";
            }
            return resultTable;
        }
        public async Task<ProviderDto> ActivateDeactivate(long id, CancellationToken token)
        {
            ProviderDto ProviderDto = new ProviderDto();
            var Provider = await this.unitOfWork.Provider.GetByIdAsync(id, token);
            Provider.IsActive = Provider.IsActive ? false : true;
            await unitOfWork.CompleteAsync(token);
            ProviderDto = Mapper.MapperObject.Mapper.Map<ProviderDto>(Provider);
            return ProviderDto;
        }

        public async Task<ProviderDto> Save(ProviderDto providerDto, CancellationToken token)
        {
            ProviderDto ProviderDto = new ProviderDto();
            var provider = Mapper.MapperObject.Mapper.Map<Provider>(providerDto);
            provider.Id = 0;
            provider.IsActive = true;
            var key = (providerDto.NameEn ?? "").Replace(" ", "").ToLower();
            provider.Key = key.Length > 10 ? key.Substring(0, 10) : key;
            provider.MaxTrials = 1;
            await this.unitOfWork.Provider.AddAsync(provider, token);
            await this.unitOfWork.CompleteAsync(token);
            ProviderDto = Mapper.MapperObject.Mapper.Map<ProviderDto>(provider);
            return ProviderDto; 
        }
        public async Task<ProviderDto> Update(ProviderDto providerDto, CancellationToken token)
        {
            ProviderDto ProviderDto = new ProviderDto();
            var provider = await this.unitOfWork.Provider.GetByIdAsync(providerDto.Id, token);
            Mapper.MapperObject.Mapper.Map(providerDto, provider, typeof(ProviderDto), typeof(Provider));
            await unitOfWork.CompleteAsync(token);
            ProviderDto = Mapper.MapperObject.Mapper.Map<ProviderDto>(provider);
            return ProviderDto;
        }
    }
}