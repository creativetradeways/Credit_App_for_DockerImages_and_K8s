using MediatR;

namespace CREDIT.Infrastructure.File.UploadFileByte
{

    public record UploadFileByteCommand(byte[] file, string filename) : IRequest<string>
    {
    }
}
