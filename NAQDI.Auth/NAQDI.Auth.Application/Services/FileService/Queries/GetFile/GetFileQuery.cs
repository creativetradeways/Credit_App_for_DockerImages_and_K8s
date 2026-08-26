using MediatR;

namespace CREDIT.Auth.Application.Services.FileServic.Commands.GetFile
{

    public record GetFileQuery(string filePath) : IRequest<byte[]>
    {
    }
}
