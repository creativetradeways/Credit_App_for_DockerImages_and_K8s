namespace NAQDI.Core.Dto.File.Output
{
    public class UploadFileOutput
    {
        public string FileName { get; }

        public UploadFileOutput(string fileName)
        {
            FileName = fileName;
        }
    }
}
