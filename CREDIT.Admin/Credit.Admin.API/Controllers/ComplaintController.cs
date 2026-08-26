using Credit.Admin.Application.Dto.ComplaintsDto;
using Credit.Admin.Application.Dto.Provider;
using Credit.Admin.Application.Services.Interfaces;
using CREDIT.Auth.Core.Dto.Complains.Input;
using CREDIT.Core.Dto.NQDI.Provider;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NQDI.Admin.API.Filters;
using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Dto.Notification;
using NQDI.Admin.Application.Services.Interfaces;
using NQDI.Admin.Core.IDto.Notification;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace NQDI.Admin.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]
    public class ComplaintController : ControllerBase
    {
        private readonly IComplaintsService service;
        public ComplaintController(IComplaintsService service)
        {
            this.service = service;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Provider")]
        public async Task<PagingResultDto<ComplaintsDto>> GetAll([FromQuery] ComplaintsPagingInputDto pagingInputDto, CancellationToken token)
       {
            return await service.GetAll(pagingInputDto, token);
        }
       
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Provider")]
        public async Task<List<ComplainCommentDto>> GetComplainCommentByTicketId(int complainID, CancellationToken token)
        {
            return await service.GetComplainComment(complainID, token);
        }



        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Provider")]
        public async Task<bool> AddComplainComment(string commentInput, int complainID, CancellationToken token)
        {
            return await service.AddComplainComment(commentInput, complainID, token);
        }

    }
}

