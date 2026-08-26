
using CREDIT.Application.DTO.Dto.File.Output;
using CREDIT.Application.DTO.Dto.Users.Output;
using CREDIT.PersonalLoan.Application.Services.FileServic.Commands.GetFileDownloadInfo;
using CREDIT.PersonalLoan.Application.Services.FileServic.Commands.UploadFile;
using CREDIT.PersonalLoan.Application.Services.FileServic.Commands.UploadFiles;
using CREDIT.PersonalLoan.Application.Services.Profile.Queries.ApplicationVersion.Command;
using CREDIT.PersonalLoan.Application.Services.Profile.Queries.ApplicationVersion.Queries;

using MediatR;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.API.Controllers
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


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<ApplicationVersionDto>> GetApplicationVersion([FromQuery] string platform, CancellationToken token)
        {
            return Ok(await _service.Send(new GetApplicationVersionQuery(platform), token));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<bool>> UpdateApplicationVersion([FromQuery] string platform, string version, CancellationToken token)
        {
            return Ok(await _service.Send(new UpdateApplicationVersionQuery(platform, version), token));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<UploadFileOutputDto> UploadFile(IFormFile file, CancellationToken token)
        {
            return new UploadFileOutputDto(await _service.Send (new  UploadFileCommand(file), token));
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
            var result = await _service.Send(new GetFileDownloadInfoQuery(fileUrl), token) ;
            return File(result.Item1, result.Item2, result.Item3);
        } 
        
    }
}
