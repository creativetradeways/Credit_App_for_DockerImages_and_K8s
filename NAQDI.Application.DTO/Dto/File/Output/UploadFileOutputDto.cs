namespace CREDIT.Application.DTO.Dto.File.Output
{
    public class UploadFileOutputDto
    {
        public string FileName { get; }

        public UploadFileOutputDto(string fileName)
        {
            FileName = fileName;
        }
    }
}
