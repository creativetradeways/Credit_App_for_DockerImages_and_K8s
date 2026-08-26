using MediatR;
using System;
using System.IO;

namespace CREDIT.CreditCard.Application.Services.FileServic.Commands.GetTempAttachmentPath
{

    public record GetTempAttachmentPathQuery() : IRequest<string>
    {
    }
}
