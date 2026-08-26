using MediatR;
using System;
using System.IO;

namespace CREDIT.AutoLeasing.Application.Services.FileServic.Commands.GetFileDownloadInfo
{

    public record GetFileDownloadInfoQuery(string fileUrl) : IRequest<Tuple<MemoryStream, string, string>>
    {
    }
}
