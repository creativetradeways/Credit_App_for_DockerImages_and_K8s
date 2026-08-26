using MediatR;
using CREDIT.Auth.Application.Services.FileServic.Commands.CopyFileToActualFolder;
using System.IO;
using System.Threading;
using System.Threading.Tasks;


namespace CREDIT.Auth.Application.Services.FileServic.Commands.CopyFileToActualFolder
{
    public class CopyFileToActualFolderCommandHandler : IRequestHandler<CopyFileToActualFolderCommand, bool>
    {     
        public CopyFileToActualFolderCommandHandler( )
        {   
        }

        public async Task<bool> Handle(CopyFileToActualFolderCommand request, CancellationToken token)
        {
            if (!Directory.Exists(request.pathToMove))
                Directory.CreateDirectory(request.pathToMove);
            var tempFilePath = Path.Combine(request.tempPath, request.fileName);
            var destinationFilePath = Path.Combine(request.pathToMove, request.fileName);
            if (File.Exists(tempFilePath))
            {
                if (!File.Exists(destinationFilePath))
                    File.Copy(tempFilePath, destinationFilePath);
                return true;
            }
            return false;
        }
    }
}

