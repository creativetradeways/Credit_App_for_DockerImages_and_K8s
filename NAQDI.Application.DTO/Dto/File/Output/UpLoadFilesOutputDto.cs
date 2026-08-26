using System.Collections.Generic;

namespace CREDIT.Application.DTO.Dto.File.Output
{
    public class UpLoadFilesOutputDto
    {
        public List<string> FileNames { get; }

        public UpLoadFilesOutputDto(List<string> fileNames)
        {
            FileNames = fileNames;
        }
    }
}
