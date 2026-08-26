using MediatR;
using System;
using System.IO;

namespace CREDIT.PersonalLoan.Application.Services.FileServic.Commands.GetFileDownloadInfo
{

    public record GetFileDownloadInfoQuery(string fileUrl) : IRequest<Tuple<MemoryStream, string, string>>
    {
    }
}
