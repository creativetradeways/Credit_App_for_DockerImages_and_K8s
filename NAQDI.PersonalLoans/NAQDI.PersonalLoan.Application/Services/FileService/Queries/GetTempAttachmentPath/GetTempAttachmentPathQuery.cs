using MediatR;
using System;
using System.IO;

namespace CREDIT.PersonalLoan.Application.Services.FileServic.Commands.GetTempAttachmentPath
{

    public record GetTempAttachmentPathQuery() : IRequest<string>
    {
    }
}
