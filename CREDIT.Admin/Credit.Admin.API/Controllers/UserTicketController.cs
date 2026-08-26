using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Credit.Admin.Application.IDto.UserTicket;
using CREDIT.Auth.Core.Dto.Tickets;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Core.Enum;
using CREDIT.Core.Enum;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NQDI.Admin.API.Filters;
using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Dto.Notification;
using NQDI.Admin.Application.Enums;
using NQDI.Admin.Application.Services.Interfaces;
using NQDI.Admin.Core.IDto.Notification;

namespace NQDI.Admin.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[AppAuthorize]
	public class UserTicketController : ControllerBase
	{
		private readonly ITicketService service;
		public UserTicketController(ITicketService service)
		{
			this.service = service;
		}
		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		public async Task<PagingUserTicketResultDto<GetAllUserTicketsForAdminOutputDto>> GetAll([FromQuery] UserTicketPagingInputDto pagingInputDto, CancellationToken token)
		{
			return await service.GetAllUserTicketsForAdmin(pagingInputDto, token);
		}

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<List<GenericEnums>> GetDepartmentsList(CancellationToken token)
        {
            return await service.GetDepartmentsList(token);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<List<GenericEnums>> GetAvailableAssigneesList(CancellationToken token)
        {
            return await service.GetAvailableAssigneesList(token);
        }

        [HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		//[AppAuthorize(Permissions = "UserTicket")]
		public async Task<UserTicketDto> GetTicketById(int ticketId, CancellationToken token)
		{
			return await service.GetTicketById(ticketId, token);
		}
		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		//[AppAuthorize(Permissions = "UserTicket")]
		public async Task<List<UserTicketCommentDto>> GetTicketCommentByTicketId(int ticketId, CancellationToken token)
		{
			return await service.GetTicketComment(ticketId, token);
		}
		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		public async Task<List<GenericEnums>> GetTicketStatusEnum(CancellationToken token)
		{
			return await service.GetTicketStatusEnum(token);
		}
		[HttpPost]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		public async Task<UserTicketDto> ChangeAssigneeAndStatus(int ticketId, string newAssigneeId, CancellationToken token)
		{
			return await service.ChangeAssigneeAndStatus(ticketId, newAssigneeId, token);

		}
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        //[AppAuthorize(Permissions = "UserTicket")]
        public async Task<bool> AddTicketComment(string commentInput, int ticketID, CancellationToken token)
        {
            return await service.AddTicketComment(commentInput, ticketID, token);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<bool> AddNewTicketByAdmin(int ticketTypeId, int ticketPriorityId, int productTypeId, int assignedDepartmentId, string userDescription,string ticketRequesterId ,string ticketRequesterName ,string ticketRequesterEmail ,string ticketRequesterPhoneNo, CancellationToken token)
        {
         
            return await service.AddNewTicketByAdmin(ticketTypeId,  ticketPriorityId,  productTypeId,  assignedDepartmentId,  userDescription, ticketRequesterId, ticketRequesterName, ticketRequesterEmail, ticketRequesterPhoneNo, token);
        }
        [HttpPost]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		public async Task<UserTicketDto> Create(UserTicketDto ticket, CancellationToken token)
		{
			return await service.CreateTicket(ticket, token);
		}

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<bool> CloseTicket(int ticketId, CancellationToken token)
        {
            return await service.CloseTicket(ticketId, token);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<IActionResult> ExportTickets([FromQuery] ExportUserTicketsInputDto inputDto, CancellationToken token)
        {
            var file = await service.ExportAll(inputDto, token);

            string extension = inputDto.Format?.ToLower() switch
            {
                "pdf" => "pdf",
                "excel" => "xlsx",  
                "xlsx" => "xlsx",
                _ => "xlsx"
            };

            string contentType = extension switch
            {
                "pdf" => "application/pdf",
                "xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                _ => "application/octet-stream"
            };

            string fileName = $"UserTickets_{DateTime.Now:yyyyMMddHHmmss}.{extension}";
            //string fileName = $"Users Tickets." + extension;

            return File(file, contentType, fileName);
        }
    }
}
