using Credit.Admin.Application.Dto.Provider;
using Credit.Admin.Application.Services.Interfaces;
using CREDIT.Core.Dto.NQDI.Provider;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NQDI.Admin.API.Filters;
using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Dto.Notification;
using NQDI.Admin.Application.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace NQDI.Admin.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]
    public class ProviderCommissionController : ControllerBase
    {
        private readonly IProviderCommissionService service;
        public ProviderCommissionController(IProviderCommissionService service)
        {
            this.service = service;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Provider")]
        public async Task<PagingResultDto<ProviderCommissionDto>> GetAll([FromQuery] ProviderCommissionPagingInputDto pagingInputDto, CancellationToken token)
        {
            return await service.GetAll(pagingInputDto, token);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Provider")]
        public async Task<ProviderCommissionDto> ActivateDeactivate(long id, CancellationToken token)
        {
            return await service.ActivateDeactivate(id, token);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Provider")]
        public async Task<ProviderCommissionDto> Update(ProviderCommissionDto providerDto, CancellationToken token)
        {
            return await service.Update(providerDto, token);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Provider")]
        public async Task<bool> SaveData(ProviderCommissionDto informations, CancellationToken token)
        {
            return await service.SaveData(informations, token);
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Provider")]
        public async Task<List<ProductType>> GetAllProductTypes(CancellationToken token)
        {
            return await service.GetAllProductTypes(token);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Provider")]
        public async Task<List<CommissionType>> GetAllCommissionTypes (CancellationToken token)
        {
            return await service.GetAllCommissionTypes(token);
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Provider")]
        public async Task<List<ProviderCommissionDto>> GetByProviderId([FromQuery] long providerId, CancellationToken token)
        {
            return await service.GetProviderCommissionById(providerId, token);
        }

    }
}

