using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace NQDI.Admin.Application.BaseServices.Interfaces
{
	public interface IFileService
	{
		string UploadFile(IFormFile file);
		List<string> UploadFiles(List<IFormFile> files);
		bool CopyFileToActualFolder(string FileName, string tempPath, string pathToMove);
		bool DeleteFileFromTempFolder(string FileName);
		string GetTempAttachmentPath();
		string GetActualAttachmentPath();
	}
}
