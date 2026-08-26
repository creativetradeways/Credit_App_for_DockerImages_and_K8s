using MediatR;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace CREDIT.Auth.Application.Services.FileServic.Commands.UploadFiles
{

    public record UploadFilesCommand(List<IFormFile> files) : IRequest<List<string>>
    {
    }
}
