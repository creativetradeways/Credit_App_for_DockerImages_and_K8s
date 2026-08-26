using System.Collections.Generic;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.File.Output
{
    public class UpLoadFilesOutput
    {
        public List<string> FileNames { get; }

        public UpLoadFilesOutput(List<string> fileNames)
        {
            FileNames = fileNames;
        }
    }
}
