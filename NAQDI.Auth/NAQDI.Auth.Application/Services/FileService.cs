//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Net.Http.Headers;
//using Microsoft.AspNetCore.Http;
//using CREDIT.Auth.Core;
//using CREDIT.Auth.Core.Enum;
//using CREDIT.Auth.Core.Global;
//using CREDIT.Auth.Application.Services.UseCases;

//namespace CREDIT.Auth.Application.Services
//{
//    public class FileService : IFileService
//    {
//        private readonly GlobalInfo _globalInfo;
//        private readonly AppSettingsConfiguration _settings;

//        public FileService(AppSettingsConfiguration settings
//            , GlobalInfo globalInfo)
//        {
//            this._settings = settings;
//            this._globalInfo = globalInfo;
//        }
//        public string UploadFile(IFormFile file)
//        {
//            return UploadFiles(new List<IFormFile> { file }).First();
//        }

//        public List<string> UploadFiles(List<IFormFile> files)
//        {
//            string pathToSave = GetTempAttachmentPath();
//            if (!Directory.Exists(pathToSave))
//                Directory.CreateDirectory(pathToSave);

//            var fileNames = new List<string>();
//            foreach (var formFile in files)
//            {
//                var fname = ContentDispositionHeaderValue.Parse(formFile.ContentDisposition).FileName.Trim('"');
//                var fnameSplit = fname.Split(".");
//                var fNewName = Guid.NewGuid().ToString() + "." + fnameSplit[fnameSplit.Length - 1];
//                var fullPath = Path.Combine(pathToSave, fNewName);
//                fileNames.Add(fNewName);
//                if (formFile.Length > 0)
//                {
//                    using (var stream = new FileStream(fullPath, FileMode.Create))
//                    {
//                        formFile.CopyToAsync(stream);
//                    }
//                }
//                else
//                    throw new AppException(ExceptionEnum.InCorrectFileLength);

//            }
//            return fileNames;
//        }
//        public bool CopyFileToActualFolder(string fileName, string tempPath, string pathToMove)
//        {
//            if (!Directory.Exists(pathToMove))
//                Directory.CreateDirectory(pathToMove);
//            var tempFilePath = Path.Combine(tempPath, fileName);
//            var destinationFilePath = Path.Combine(pathToMove, fileName);
//            if (File.Exists(tempFilePath))
//            {
//                if (!File.Exists(destinationFilePath))
//                    File.Copy(tempFilePath, destinationFilePath);
//                return true;
//            }
//            return false;
//        }

//        public bool DeleteFileFromTempFolder(string fileName)
//        {
//            try
//            {
//                string pathToRemove = GetTempAttachmentPath();
//                if (Directory.Exists(pathToRemove))
//                {
//                    var tempFilePath = Path.Combine(pathToRemove, fileName);
//                    if (File.Exists(tempFilePath))
//                    {
//                        File.Delete(tempFilePath);
//                    }
//                }
//            }
//            catch (Exception ex) { 
//                Serilog.Log.Error(ex, ex.ToString());

//            }
//            return true;
//        }
//        public string GetTempAttachmentPath()
//        {
//            var pathTemp = _settings.AttachmentSettings.TempAttachment;

//            return pathTemp;
//        }
//        public string GetActualAttachmentPath()
//        {
//            var pathActual = _settings.AttachmentSettings.ActualAttachment; ;

//            return pathActual;
//        }

//    }
//}
