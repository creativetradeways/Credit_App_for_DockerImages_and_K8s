using MediatR;

namespace CREDIT.Auth.Application.Services.FileServic.Commands.DeleteFileFromTempFolder
{

    public record DeleteFileFromTempFolderCommand(string fileName) : IRequest<bool>
    {
    }
}
