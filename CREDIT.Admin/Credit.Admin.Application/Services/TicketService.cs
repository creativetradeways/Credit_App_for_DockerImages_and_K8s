using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ClosedXML.Excel;
using CREDIT.Auth.Core.Dto.Tickets;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Permissions;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Dto.Integraion.Email;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Notifications;
using FastMember;
using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Dto.Notification;
using NQDI.Admin.Application.Services.Interfaces;
using NQDI.Admin.Core.IDto.Notification;
using DataTable = System.Data.DataTable;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Credit.Admin.Application.IDto.UserTicket;



namespace NQDI.Admin.Application.Services
{
    public class TicketService : ITicketService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IApplicationUserManager _userManager;
        private readonly IEmailNotification _emailSender;

        public TicketService(IUnitOfWork unitOfWork, GlobalInfo globalInfo, IApplicationUserManager userManger, IEmailNotification emailSender)
        {
            this.unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            this._userManager = userManger;
            _emailSender = emailSender;

        }
        public async Task<PagingUserTicketResultDto<GetAllUserTicketsForAdminOutputDto>> GetAllUserTicketsForAdmin(UserTicketPagingInputDto pagingInputDto, CancellationToken token)
        {
            var result = new PagingUserTicketResultDto<GetAllUserTicketsForAdminOutputDto>();

            var userTickets = await unitOfWork.UserTickets.GetAllUserTicketsForAdmin(token);

            if (userTickets == null)
                return result;

            //Working Code Start for User Roles Authentications
            var userRoles = await unitOfWork.UserTickets.GetCurrentUserRolesAsync(token);
            result.CanCreateTicket = userRoles.Any(r => TicketRolePermissions.CreateRoles.Contains(r));
            //Working Code Ends for User Roles Authentications

            var mappedList = Mapper.MapperObject.Mapper.Map<List<GetAllUserTicketsForAdminOutputDto>>(userTickets);

            result.Total = mappedList.Count;

            result.Result = mappedList.Skip((pagingInputDto.PageNumber - 1) * pagingInputDto.PageSize)
                .Take(pagingInputDto.PageSize)
                .ToList();

            return result;
        }


        public async Task<List<GenericEnums>> GetDepartmentsList(CancellationToken token)
        {
            var departments = await unitOfWork.UserDepartments.GetDepartmentsList(token);

            if (departments == null || !departments.Any())
                return new List<GenericEnums>();

            return departments.ToList();
        }


        public async Task<List<GenericEnums>> GetAvailableAssigneesList(CancellationToken token)
        {
            var availAssignees = await unitOfWork.UserTickets.GetAvailableAssigneesList(token);

            if (availAssignees == null || !availAssignees.Any())
                return new List<GenericEnums>();

            return availAssignees.ToList();
        }



        //public async Task<byte[]> ExportAll(ExportUserTicketsInputDto pagingInputDto, CancellationToken token)
        //{
        //    var resultTuple = await GetAllData(pagingInputDto, token, true);
        //    List<UserTicketDto> userTicketDto = (List<UserTicketDto>)resultTuple.Item1;
        //    DataTable table = GenerateDataTable(userTicketDto);
        //    XLWorkbook wb = new XLWorkbook();
        //    wb.Worksheets.Add(table, "Sheet 1");
        //    string filename = "ExportResult_" + DateTime.Now.Ticks.ToString() + ".xlsx";
        //    var filePath = System.IO.Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot", filename);
        //    wb.SaveAs(filePath);
        //    byte[] byteArr = File.ReadAllBytes(filePath).ToArray();
        //    File.Delete(filePath);
        //    return byteArr;
        //}

        public async Task<byte[]> ExportAll(ExportUserTicketsInputDto inputDto, CancellationToken token)
        {
            // 1️⃣ Get data using existing async method
            var resultTuple = await unitOfWork.UserTickets.GetAllAsync(inputDto, token);
            List<UserTicketDto> tickets = Mapper.MapperObject.Mapper.Map<List<UserTicketDto>>(resultTuple.Item1);

            // 2️⃣ Apply StartDate/EndDate filter in memory
            if (inputDto.StartDate.HasValue)
                tickets = tickets.Where(t => t.CreateDate >= inputDto.StartDate.Value).ToList();

            if (inputDto.EndDate.HasValue)
                tickets = tickets.Where(t => t.CreateDate <= inputDto.EndDate.Value).ToList();

            // 3️⃣ Export in selected format
            if (inputDto.Format?.ToLower() == "pdf")
                return GeneratePdf(tickets);
            else // Excel by default
                return GenerateExcel(tickets);
        }



        //private async Task<Tuple<ICollection<UserTicketDto>, int>> GetAllData(ExportUserTicketsInputDto pagingInputDto, CancellationToken token, bool? isExport = null)
        //{
        //    List<UserTicketDto> userTicketDto = new List<UserTicketDto>();
        //    var userTickets = await this.unitOfWork.UserTickets.GetAllAsync(pagingInputDto, token);
        //    userTicketDto = Mapper.MapperObject.Mapper.Map<List<UserTicketDto>>(userTickets.Item1);
        //    return new Tuple<ICollection<UserTicketDto>, int>(userTicketDto, userTickets.Item2);
        //}

        private byte[] GenerateExcel(List<UserTicketDto> tickets)
        {
            DataTable table = GenerateDataTable(tickets); 
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(table, "Tickets");
                using (var ms = new MemoryStream())
                {
                    wb.SaveAs(ms);
                    return ms.ToArray();
                }
            }
        }

        private byte[] GeneratePdf(List<UserTicketDto> tickets)
        {
            using (var ms = new MemoryStream())
            {
                var doc = QuestPDF.Fluent.Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(20);
                        page.Content().Table(table =>
                        {
                            var props = typeof(UserTicketDto).GetProperties();

                            // Columns
                            table.ColumnsDefinition(columns =>
                            {
                                foreach (var _ in props) columns.RelativeColumn();
                            });

                            // Header
                            table.Header(header =>
                            {
                                foreach (var p in props) header.Cell().Text(p.Name);
                            });

                            // Data rows
                            foreach (var ticket in tickets)
                                foreach (var p in props)
                                {
                                    var val = p.GetValue(ticket)?.ToString() ?? "";
                                    table.Cell().Text(val);
                                }
                        });
                    });
                });

                doc.GeneratePdf(ms);
                return ms.ToArray();
            }
        }

        public async Task<UserTicketDto> GetTicketById(int ticketId, CancellationToken token)
        {
            UserTicketDto userTicketDto = new UserTicketDto();
            var userTickets = await this.unitOfWork.UserTickets.GetByIdAsync(ticketId, token);
            userTicketDto = Mapper.MapperObject.Mapper.Map<UserTicketDto>(userTickets);
            return userTicketDto;
        }

        public async Task<UserTicketDto> ChangeAssigneeAndStatus(int ticketId, string newAssigneeId, CancellationToken token)
        {
            UserTicketDto userTicketDto = new UserTicketDto();
            var ticket = await this.unitOfWork.UserTickets.ChangeAssigneeAndStatus(ticketId, newAssigneeId, token);

            await unitOfWork.CompleteAsync(token);

            var updatedTicket = await this.unitOfWork.UserTickets.GetUserTicketsByID(ticketId, token);

            string assigneeEmail = "";
            bool sendEmail = false;

            if (updatedTicket.TicketStatusId == (int)TicketStatusEnum.Assigned || updatedTicket.TicketStatusId == (int)TicketStatusEnum.PendingReview) //Assigned to Dep Manager
            {
                if (updatedTicket.AssignedManagerId != null)
                    assigneeEmail = await this.unitOfWork.UserTickets.GetUserEmail(updatedTicket.AssignedManagerId, false, token);
                else if (updatedTicket.AssignedUserId != null)
                    assigneeEmail = await this.unitOfWork.UserTickets.GetUserEmail(updatedTicket.AssignedUserId, false, token);

            }
            else if (updatedTicket.TicketStatusId == (int)TicketStatusEnum.InProgress) 
            {
                if (updatedTicket.AssignedUserId != null)
                    assigneeEmail = await this.unitOfWork.UserTickets.GetUserEmail(updatedTicket.AssignedUserId, false, token);
                else if (updatedTicket.AssignedManagerId != null)
                    assigneeEmail = await this.unitOfWork.UserTickets.GetUserEmail(updatedTicket.AssignedManagerId, false, token);
            }
            else if (updatedTicket.TicketStatusId == (int)TicketStatusEnum.Resolved) 
            {
                if (updatedTicket.TicketSourceId == (int)TicketSourceEnum.App) //Created by App
                    assigneeEmail = await unitOfWork.UserTickets.GetUserEmail(null, true, token);
                else                                                           //Created by Internal/Web
                    assigneeEmail = await unitOfWork.UserTickets.GetUserEmail(updatedTicket.CreateUser, false, token);
            }
            else if (updatedTicket.TicketStatusId == (int)TicketStatusEnum.Closed) 
            {
                assigneeEmail = await this.unitOfWork.UserTickets.GetUserEmail(updatedTicket.CreateUser, false, token);
            }

            if (assigneeEmail == "")
                throw new AppException("Manager or any user associated with the specific department could not be found.");

            try
            {
                if (updatedTicket.TicketStatusId == (int)TicketStatusEnum.Closed) 
                {
                    sendEmail = await SendEmailNotification(assigneeEmail, updatedTicket.TicketNumber, updatedTicket.TicketStatus.NameEn, MailMethodsEnum.TicketClosed, token);
                    //await SendEmailNotification("osadiq@neomtech.com", updatedTicket.TicketNumber, updatedTicket.TicketStatus.NameEn + " email sent to (" + assigneeEmail + ")", MailMethodsEnum.TicketClosed, token);
                }
                else
                {
                    sendEmail = await SendEmailNotification(assigneeEmail, updatedTicket.TicketNumber, updatedTicket.TicketStatus.NameEn, MailMethodsEnum.TicketAssigned, token);
                    //await SendEmailNotification("osadiq@neomtech.com", updatedTicket.TicketNumber, updatedTicket.TicketStatus.NameEn + " email sent to (" + assigneeEmail + ")", MailMethodsEnum.TicketAssigned, token);
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Information("OS: Email Sending Exception is " + ex.InnerException);
            }

            userTicketDto = Mapper.MapperObject.Mapper.Map<UserTicketDto>(updatedTicket);

            return userTicketDto;

        }

        public async Task<bool> AddNewTicketByAdmin(int ticketTypeId, int ticketPriorityId, int productTypeId, int assignedDepartmentId, string userDescription, string ticketRequesterId, string ticketRequesterName, string ticketRequesterEmail, string ticketRequesterPhoneNo, CancellationToken token)
        {

            ApplicationUser<string>? depManager = null;
            ApplicationUser<string>? depUser = null;

            depManager = await unitOfWork.UserTickets.GetDepartmentManager(assignedDepartmentId, token);

            if (depManager == null)
            {
                depUser = await unitOfWork.UserTickets.GetAnyUserOfDepartment(assignedDepartmentId, token);
            }

            if (depManager == null && depUser == null)
                throw new AppException("Manager or any user associated with the selected department could not be found.");


            var usrTicket = new UserTicket();

            var RegisteredTktRequester = await unitOfWork.UserTickets.IsTicketRequesterRegisteredUser(ticketRequesterId, ticketRequesterEmail, ticketRequesterPhoneNo , token);

            usrTicket = new UserTicket
            {
                TicketPriorityId = ticketPriorityId,
                ProductTypeId = productTypeId,
                TicketTypeId = ticketTypeId,
                CreateDate = DateTime.Now,
                TicketStatusId = (int)TicketStatusEnum.Assigned,
                TicketSourceId = (int)TicketSourceEnum.Internal,
                AssignedDepartmentId = assignedDepartmentId,
                UserDescription = userDescription ?? string.Empty,
                CreateUserName = _globalInfo.UserName ?? string.Empty,
                CreateUser = _globalInfo.UserId,
                AssignedManagerId = depManager != null ? depManager.Id : null,
                AssignedUserId = depUser != null ? depUser.Id : null,
                //TicketRequesterClientId = RegisteredTktRequester != null ? RegisteredTktRequester.ClientId : ticketRequesterIqama,
                //TicketRequesterName = RegisteredTktRequester != null ? RegisteredTktRequester.Name : ticketRequesterName,
                //TicketRequesterEmail = RegisteredTktRequester != null ? RegisteredTktRequester.Email : ticketRequesterEmail,
                //TicketRequesterPhoneNumber = RegisteredTktRequester != null ? RegisteredTktRequester.PhoneNumber: ticketRequesterPhoneNo,
                TicketRequesterClientId = RegisteredTktRequester?.ClientId ?? ticketRequesterId,
                TicketRequesterName = RegisteredTktRequester?.Name ?? ticketRequesterName ?? _globalInfo.UserName,
                TicketRequesterEmail = RegisteredTktRequester?.Email ?? ticketRequesterEmail,
                TicketRequesterPhoneNumber = RegisteredTktRequester?.PhoneNumber ?? ticketRequesterPhoneNo,
            };

            await unitOfWork.UserTickets.AddAsync(usrTicket, token);
            await unitOfWork.CompleteAsync(token);

            usrTicket.TicketNumber = $"TKT-{usrTicket.Id:D4}";

            await unitOfWork.CompleteAsync(token);

            try
            {
                if (depManager != null)
                {
                    await SendEmailNotification(depManager.Email, usrTicket.TicketNumber, "Assigned", MailMethodsEnum.TicketAssigned, token);
                    //await SendEmailNotification("osadiq@neomtech.com", usrTicket.TicketNumber, "Assigned" + " email sent to (" + depManager.Email + ")", MailMethodsEnum.TicketAssigned, token);
                }
                else
                {
                    await SendEmailNotification(depUser.Email, usrTicket.TicketNumber, "Assigned", MailMethodsEnum.TicketAssigned, token);
                    //await SendEmailNotification("osadiq@neomtech.com", usrTicket.TicketNumber, "Assigned" + " email sent to (" + depUser.Email + ")", MailMethodsEnum.TicketAssigned, token);
                }

                return true;
            }
            catch (Exception ex)
            {
                Serilog.Log.Information("OS: Email Sending Exception is " + ex.InnerException);
                return false;
            }

        }

        public async Task<bool> AddTicketComment(string commentInput, int ticketID, CancellationToken token)
        {
            var ticketComment = new UserTicketComment
            {
                CreateDate = DateTime.Now,
                Comment = commentInput,
                TicketId = ticketID,
                CreateUserName = _globalInfo.UserName,
                CreateUser = _globalInfo.UserId
            };

            await unitOfWork.UserTicketComment.AddAsync(ticketComment, token);
            await unitOfWork.CompleteAsync(token);
            return true;
        }
        public async Task<List<UserTicketCommentDto>> GetTicketComment(int ticketId, CancellationToken token)
        {
            List<UserTicketCommentDto> userTicketCommentDto = new List<UserTicketCommentDto>();
            var userTicketsComment = await unitOfWork.UserTicketComment.GetAllUserTicketComment(ticketId, token);
            userTicketCommentDto = Mapper.MapperObject.Mapper.Map<List<UserTicketCommentDto>>(userTicketsComment);
            return userTicketCommentDto;
        }
        public async Task<List<GenericEnums>> GetTicketStatusEnum(CancellationToken token)
        {
            var typeList = Enum.GetValues(typeof(CREDIT.Integration.Core.Enum.TicketStatusEnum))
               .Cast<TicketStatusEnum>()
               .Select(t => new GenericEnums
               {
                   Id = t.ToString(),
                   Value = t.ToString()
               });
            return typeList.ToList();
        }

        //private static DataTable GenerateDataTable(List<UserTicketDto> list)
        //{
        //    DataTable resultTable = new DataTable();
        //    using (var reader = ObjectReader.Create(list,
        //        "LoanNo",
        //        "StatusName",
        //        "UserDescription",
        //        "Details",
        //        "CreateDate",
        //        "CreateUserName",
        //        "UpdateDate",
        //        "UpdateUserName"))
        //    {
        //        resultTable.Load(reader);
        //        resultTable.Columns["LoanNo"].ColumnName = "Loan Number";
        //        resultTable.Columns["StatusName"].ColumnName = "Status";
        //        resultTable.Columns["UserDescription"].ColumnName = "Description";
        //        resultTable.Columns["Details"].ColumnName = "Details";
        //        resultTable.Columns["CreateDate"].ColumnName = "Create Date";
        //        resultTable.Columns["CreateUserName"].ColumnName = "Create Username";
        //        resultTable.Columns["UpdateDate"].ColumnName = "Update Date";
        //        resultTable.Columns["UpdateUserName"].ColumnName = "Update Username";
        //    }
        //    return resultTable;
        //}

        //private static DataTable GenerateDataTable(List<UserTicketDto> list)
        //{
        //    DataTable resultTable = new DataTable();

        //    using (var reader = ObjectReader.Create(list,
        //        "TicketNumber",
        //        "TicketRequesterClientId",
        //        "TicketRequesterName",
        //        "TicketRequesterEmail",
        //        "TicketRequesterPhoneNumber",
        //        "TicketPriority",
        //        "ProductType",
        //        "TicketType",
        //        "UserDescription",
        //        "CreateDate",
        //        "Status",
        //        "Department",
        //        "AssignedManagerName",
        //        "AssignedUserName"))
        //    {
        //        resultTable.Load(reader);
        //        resultTable.Columns["TicketNumber"].ColumnName = "Ticket No.";
        //        resultTable.Columns["TicketRequesterClientId"].ColumnName = "Customer ID";
        //        resultTable.Columns["TicketRequesterName"].ColumnName = "Customer Name";
        //        resultTable.Columns["TicketRequesterEmail"].ColumnName = "Customer Contact";
        //        resultTable.Columns["TicketRequesterPhoneNumber"].ColumnName = "Customer Email";
        //        resultTable.Columns["TicketPriority"].ColumnName = "Ticket Priority";
        //        resultTable.Columns["ProductType"].ColumnName = "Product";
        //        resultTable.Columns["TicketType"].ColumnName = "Ticket Category";
        //        resultTable.Columns["UserDescription"].ColumnName = "Ticket Description";
        //        resultTable.Columns["CreateDate"].ColumnName = "Ticket Date";
        //        resultTable.Columns["Status"].ColumnName = "Ticket Status";
        //        resultTable.Columns["Department"].ColumnName = "Assigned Department";
        //        resultTable.Columns["AssignedManagerName"].ColumnName = "Assigned Department Manager";
        //        resultTable.Columns["AssignedUserName"].ColumnName = "Assigned Department User";

        //        //foreach (DataRow row in resultTable.Rows)
        //        //{
        //        //    if (row["Ticket Date"] != DBNull.Value)
        //        //        row["Ticket Date"] = ((DateTime)row["Ticket Date"]).ToString("dd-MM-yyyy");
        //        //}
        //    }

        //    return resultTable;
        //}
        private static DataTable GenerateDataTable(List<UserTicketDto> list)
        {
            DataTable resultTable = new DataTable();

            // Create columns in the same order as your ObjectReader example
            resultTable.Columns.Add("Ticket No.", typeof(string));
            resultTable.Columns.Add("Customer ID", typeof(string));
            resultTable.Columns.Add("Customer Name", typeof(string));
            resultTable.Columns.Add("Customer Email", typeof(string));
            resultTable.Columns.Add("Customer Contact", typeof(string));
            resultTable.Columns.Add("Ticket Priority", typeof(string));
            resultTable.Columns.Add("Ticket Source", typeof(string));
            resultTable.Columns.Add("Product", typeof(string));
            resultTable.Columns.Add("Ticket Category", typeof(string));
            resultTable.Columns.Add("Ticket Description", typeof(string));
            resultTable.Columns.Add("Ticket Date", typeof(string));
            resultTable.Columns.Add("Ticket Status", typeof(string));
            resultTable.Columns.Add("Assigned Department", typeof(string));
            resultTable.Columns.Add("Assigned Department Manager", typeof(string));
            resultTable.Columns.Add("Assigned Department User", typeof(string));
            resultTable.Columns.Add("Created By", typeof(string));

            foreach (var ticket in list)
            {
                resultTable.Rows.Add(
                    ticket.TicketNumber ?? "",
                    ticket.TicketRequesterClientId ?? "",
                    ticket.TicketRequesterName ?? "",
                    ticket.TicketRequesterEmail ?? "",
                    ticket.TicketRequesterPhoneNumber ?? "",
                    ticket.TicketPriority,         
                    ticket.TicketSource,
                    ticket.ProductType,
                    ticket.TicketType,
                    ticket.UserDescription ?? "",
                    ticket.CreateDate.ToString("dd-MM-yyyy"),
                    ticket.TicketStatus,                  
                    ticket.AssignedDepartment,                
                    ticket.AssignedManagerName ?? "",
                    ticket.AssignedUserName ?? "",
                    ticket.TktCreateByName ?? ""
                );
            }

            return resultTable;
        }

        public async Task<UserTicketDto> CreateTicket(UserTicketDto ticket, CancellationToken token)
        {
            var entity = Mapper.MapperObject.Mapper.Map<UserTicket>(ticket);
            await unitOfWork.UserTickets.AddAsync(entity, token);
            await unitOfWork.CompleteAsync(token);
            var response = Mapper.MapperObject.Mapper.Map<UserTicketDto>(entity);
            return response;
        }

        public async Task<bool> CloseTicket(int ticketId, CancellationToken token)
        {
            try
            {
                UserTicketDto userTicketDto = new UserTicketDto();
                var ticket = await this.unitOfWork.UserTickets.CloseTicket(ticketId, token);
                await unitOfWork.CompleteAsync(token);

                var assigneeEmail = await this.unitOfWork.UserTickets.GetUserEmail(ticket.CreateUser, false, token);
                bool sendEmail = await SendEmailNotification(assigneeEmail, ticket.TicketNumber, ticket.TicketStatus.NameEn, MailMethodsEnum.TicketClosed, token);

                return sendEmail;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<bool> SendEmailNotification(string emailTo, string tktNo, string tktStatus, MailMethodsEnum method, CancellationToken token)
        {
            try
            {
                SendEmailInput model = SendEmailInput.CreateTicketInfo(
                    DateTime.Now.Date.ToString("MM/dd/yyyy"),
                    method,
                    tktNo,
                    tktStatus,
                    emailTo,
                    Lang: "en");

                var emailRes = await _emailSender.SendMailAsync(model, token);

                Serilog.Log.Information("OS: Email API Response: {Response}", emailRes);

                return emailRes.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error("OS: Email Sending Error is : ", ex.ToString());
                Serilog.Log.Information("OS: Email Sending Exception is " + ex.InnerException);
                throw new AppException("Send Email Notification Failed");
            }

        }


    }
}