using MediatR;

namespace CREDIT.Auth.Application.Services.FileServic.Commands.GetActualAttachmentPath
{

    public record GetActualAttachmentPathQuery() : IRequest<string>
    {
    }
}
