
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.Auth.Application.Services.FileServic.Commands.GetFileDownloadInfo;
using CREDIT.Auth.Application.Services.FileServic.Commands.UploadFiles;
using CREDIT.PropertyLoan.Application.Services.FileServic.Commands.UploadFile;
using CREDIT.PropertyLoan.Application.Services.UseCases;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.File.Output;

namespace CREDIT.PropertyLoan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[AppAuthorize]
    public class FileController : ControllerBase
    {
        private readonly IMediator _service;

        public FileController(IMediator service)
        {
            this._service = service;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<UploadFileOutputDto> UploadFile(IFormFile file, CancellationToken token)
        {
            return new UploadFileOutputDto(await _service.Send(new  UploadFileCommand(file), token));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<UpLoadFilesOutputDto> UploadFiles(List<IFormFile> files, CancellationToken token)
        {
            return new UpLoadFilesOutputDto(await _service.Send(new UploadFilesCommand(files), token));
        }

        [HttpGet, DisableRequestSizeLimit]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<FileStreamResult> Download([FromQuery] string fileUrl, CancellationToken token)
        {
            var result = await _service.Send(new GetFileDownloadInfoQuery(fileUrl), token);
            return File(result.Item1, result.Item2, result.Item3);
        }


         
    }
}
