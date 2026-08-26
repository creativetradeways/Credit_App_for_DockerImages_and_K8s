using MediatR;
using Microsoft.AspNetCore.Http;

namespace CREDIT.Auth.Application.Services.FileServic.Commands.UploadFile
{

    public record UploadFileCommand(IFormFile file) : IRequest<string>
    {
    }
}
