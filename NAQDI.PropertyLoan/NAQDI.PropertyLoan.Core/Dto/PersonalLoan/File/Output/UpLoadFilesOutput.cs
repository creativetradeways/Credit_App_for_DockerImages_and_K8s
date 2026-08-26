using System.Collections.Generic;

namespace NAQDI.Core.Dto.File.Output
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
