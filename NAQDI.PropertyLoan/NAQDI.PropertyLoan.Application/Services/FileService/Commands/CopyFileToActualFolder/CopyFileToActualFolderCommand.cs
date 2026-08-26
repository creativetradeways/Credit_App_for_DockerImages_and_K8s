using MediatR;

namespace CREDIT.PropertyLoan.Application.Services.FileServic.Commands.CopyFileToActualFolder
{

    public record CopyFileToActualFolderCommand(string fileName, string tempPath, string pathToMove) : IRequest<bool>
    {
    }
}
