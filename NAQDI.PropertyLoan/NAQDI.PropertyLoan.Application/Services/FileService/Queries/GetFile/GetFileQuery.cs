using MediatR;

namespace CREDIT.PropertyLoan.Application.Services.FileService.Commands.GetFile
{

    public record GetFileQuery(string filePath) : IRequest<byte[]>
    {
    }
}
