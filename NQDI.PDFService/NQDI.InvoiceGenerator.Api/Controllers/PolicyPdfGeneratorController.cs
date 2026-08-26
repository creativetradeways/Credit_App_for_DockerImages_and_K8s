using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks; 
using NQDI.Services.PdfGenerator.Core.implementation;
using NQDI.Services.PdfGenerator.Core.Models;
using NQDI.Services.PdfGenerator.Core.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace NQDI.InvoiceGenerator.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class PolicyPdfGeneratorController : Controller
    {
        public readonly IHostingEnvironment _hostingEnvironment;
        public PolicyPdfGeneratorController(IHostingEnvironment _hostingEnvironment)
        {
            this._hostingEnvironment = _hostingEnvironment;
        }
         
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ReportGenerationModel reportGenerationData)
        {
            IPdfGeneratorServices pdfGeneratorServices = new PdfGeneratorServices(this._hostingEnvironment);           
            try
            {
                var result = await pdfGeneratorServices.GenerateReport(reportGenerationData);
                return Ok (result);
            }
            catch (Exception ex)            
            {
                Serilog.Log.Error(ex, ex.ToString());

                return BadRequest(ex.GetBaseException().ToString());
            }

        } 
    }
}