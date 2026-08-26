using ClosedXML.Excel;
using CREDIT.Core.Entities.Notifications;
using CREDIT.Core.UnitOfWork;
using FastMember;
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
    public class EmailNotificationService : IEmailNotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        public EmailNotificationService(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }
        public async Task<PagingNotificationResultDto<EmailNotificationDto>> GetAll(EmailNotificationPagingInputDto model, CancellationToken token)
        {
            var result = await _unitOfWork.EmailNotification.GetAllAsync(model, token);
            var list = Mapper.MapperObject.Mapper.Map<List<EmailNotificationDto>>(result.Item1);
            var response = new PagingNotificationResultDto<EmailNotificationDto>
            {
                Result = list,
                Total = result.Item2,
            };
            return response;
        }
        public async Task<byte[]> ExportAll(EmailNotificationPagingInputDto pagingInputDto, CancellationToken token)
        {
            var result = await _unitOfWork.EmailNotification.GetAllAsync(pagingInputDto, token);
            DataTable table = GenerateDatatable(result.Item1, token);
            XLWorkbook wb = new XLWorkbook();
            wb.Worksheets.Add(table, "Sheet 1");
            string filename = "ExportResult_" + DateTime.Now.Ticks.ToString() + ".xlsx";
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot", filename);
            wb.SaveAs(filePath);
            byte[] byteArr = File.ReadAllBytes(filePath).ToArray();
            File.Delete(filePath);
            return byteArr;
        }
        private static DataTable GenerateDatatable(ICollection<EmailNotification> list, CancellationToken token)
        {
            DataTable resultTable = new DataTable();
            using (var reader = ObjectReader.Create(list,
                "Email",
                "EmailSubject",
                "ClientId",
                "IsSent",
                "SentDate",
                "CreateDate",
                "EmailBody"))
            {
                resultTable.Load(reader);
                resultTable.Columns["Email"].ColumnName = "Email";
                resultTable.Columns["EmailSubject"].ColumnName = "EmailSubject";
                resultTable.Columns["ClientId"].ColumnName = "ClientId";
                resultTable.Columns["IsSent"].ColumnName = "IsSent";
                resultTable.Columns["SentDate"].ColumnName = "SentDate";
                resultTable.Columns["CreateDate"].ColumnName = "CreateDate";
                resultTable.Columns["EmailBody"].ColumnName = "EmailBody";

            }
            return resultTable;
        }

    }
}