namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.File.Output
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
