using Credit.Admin.Application.Dto.InvoiceDto;
using Credit.Admin.Application.Services.Interfaces;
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
	//[AppAuthorize]
	public class InvoiceController : ControllerBase
	{
		private readonly IInvoiceService service;
		private readonly ICustomerInvoice customerInvoiceservice;
		public InvoiceController(IInvoiceService service, ICustomerInvoice customerInvoiceservice)
		{
			this.service = service;
			this.customerInvoiceservice = customerInvoiceservice;

        }
		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize(Permissions = "Invoice")]
		public async Task<PagingInvoiceResultDto<InvoiceDto>> GetAll([FromQuery] InvoicePagingInputDto pagingInputDto, CancellationToken token)
		{
			return await service.GetAll(pagingInputDto, token);
		}
		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize(Permissions = "Invoice")]
		public async Task<List<CustomerInvoiceDto>> GetAllCustomerInvoice( CancellationToken token)
		{
			return await customerInvoiceservice.GetAll(token);
		}
		[HttpPost]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize(Permissions = "Invoice")]
		public async Task<string> ExportAllToExcel([FromQuery] InvoicePagingInputDto pagingInputDto, CancellationToken token)
		{
			var file = await service.ExportAll(pagingInputDto, token);
			return "data:image/png;base64," + Convert.ToBase64String(file);
		}
		[HttpPost]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize(Permissions = "Invoice")]
		public async Task<bool> UpdateInvoiceStatus([FromBody] UpdateInvoiceStatusDto request, CancellationToken token)
		{
			return await service.UpdateInvoiceStatus(request, token);
        }
		[HttpPost]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize(Permissions = "Invoice")]
		public IActionResult DownloadInvoice(string filePath, CancellationToken token)
		{
			return Ok(new { data = Convert.ToBase64String(System.IO.File.ReadAllBytes(filePath)) });
		}
	}
}
