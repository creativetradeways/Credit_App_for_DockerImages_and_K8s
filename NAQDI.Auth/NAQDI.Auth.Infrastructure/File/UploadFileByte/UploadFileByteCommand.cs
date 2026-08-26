using MediatR;

namespace CREDIT.Auth.Infrastructure.File.UploadFileByte
{

    public record UploadFileByteCommand(byte[] file, string filename) : IRequest<string>
    {
    }
}
