using MediatR;
using System;
using System.IO;

namespace Credit.Dashboard.Application.Services.Requests.Queries.DownloadQuotationFile
{
    public record DownloadQuotationFileQuery(string fileUrl) : IRequest<Tuple<MemoryStream, string, string>>
    {

    }
}
