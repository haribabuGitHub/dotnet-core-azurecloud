using System;
using System.IO;
using Claims.Common;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using System.Linq;
using System.Collections.Generic;
using Claims.ImportExtract.Models;

namespace Claims.ExtractTool.Services
{
    public class FileService : IFileService
    {
        private readonly ISftpService _sftpService;                
        private readonly IS3Service _s3Service;
        private readonly Globals _globals;
        private readonly LogService _logService;
        public FileService(ISftpService sftpService, IS3Service s3Service, Globals globals, LogService logservice)
        {
            _sftpService = sftpService;            
            _s3Service = s3Service;
            _globals = globals;
            _logService = logservice;
        }

        public void UploadLogFiles(ExportDetails ExportDetails)
        {           
            List<FileDetails> LogFiles = _globals.ExtractFileDetails.Where(x => x.FileTypeEnum == Enums.FileType.LOG).ToList();
            switch (_globals.FileLocationType.ToLower())
            {
                case "sftp":
                    UploadLogFilesToSFTP(LogFiles, ExportDetails);
                    break;
                case "sharedpath":
                    UploadLogFilesToNetworkPath(LogFiles, ExportDetails);
                    break;
                case "s3aws":
                    UploadLogFilesToS3(LogFiles, ExportDetails);
                    break;
            }
        }

        public void WriteFile(string content, ExportDetails ExportDetails)
        {
            string TmpOutPutDir = CreateTmpOutPutDirectory(ExportDetails);
            string TmpOutPutFileName = string.Empty;
            string completeFilePath = string.Empty;

            SetFileNameAndFilePath(ref TmpOutPutFileName, ref completeFilePath, TmpOutPutDir, ExportDetails);

            if (ExportDetails.ExportFormat != Enums.ExportType.EXCEL.ToString() && !File.Exists(completeFilePath))
            {
                File.WriteAllText(completeFilePath, content);

                AddFileToCollection(ExportDetails, completeFilePath, TmpOutPutFileName);
            }

            switch (_globals.FileLocationType.ToLower())
            {
                case "sftp":
                    _sftpService.UploadFile(completeFilePath, ExportDetails);
                    break;
                case "sharedpath":
                    WriteFileToSharedPath(ExportDetails, TmpOutPutFileName, completeFilePath);
                    break;
                case "s3aws":
                    _s3Service.InitiateS3(completeFilePath, ExportDetails);
                    break;

            }

        }
               
        public string GetTmpFileLocaltion(ExportDetails ExportDetails)
        {
            SetOutPutFileName(ExportDetails);            
            return Path.Join(CreateTmpOutPutDirectory(ExportDetails), ExportDetails.ExportFileName);                     
        }

        private void UploadLogFilesToSFTP(List<FileDetails> LogFiles, ExportDetails ExportDetails)
        {
            LogFiles.ForEach(logFile =>
            {
                ExportDetails logExportDetails = new ExportDetails();
                logExportDetails.ExportFileName = logFile.FileName;
                logExportDetails.ExportFolder = ExportDetails.ExportFolder;
                logExportDetails.CreateJobFolder = ExportDetails.CreateJobFolder;
                _sftpService.UploadFile(logFile.FullFilePath, logExportDetails);
            });
            
        }
        private void UploadLogFilesToNetworkPath(List<FileDetails> LogFiles, ExportDetails ExportDetails)
        {
            string DestFilePath = string.Empty;
            LogFiles.ForEach(logFile =>
            {
                try
                {
                if (ExportDetails.CreateJobFolder)
                {
                    if (!string.IsNullOrEmpty(ExportDetails.ExportFolder))
                    {
                        DestFilePath = Path.Combine(_globals.FileLocation, _globals.JobDirectory, ExportDetails.ExportFolder, logFile.FileName);
                    }
                    else
                    {
                        DestFilePath = Path.Combine(_globals.FileLocation, _globals.JobDirectory, logFile.FileName);
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(ExportDetails.ExportFolder))
                    {
                        DestFilePath = Path.Combine(_globals.FileLocation, ExportDetails.ExportFolder, logFile.FileName);
                    }
                    else
                    {
                        DestFilePath = Path.Combine(_globals.FileLocation, logFile.FileName);
                    }
                }
                File.Copy(logFile.FullFilePath, DestFilePath, true);
                _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.FileUpload", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode) + DestFilePath, (int)LogType.Information);
                }
                catch (Exception ex) {
                    _globals.ExtractToolCompletionCodes.Add(SchedulerJobStatusCodes.CompletedWithErrors);
                    _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.NetworkPathDetailsIncorrect", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode) + ex.Message, (int)LogType.Error);
                }
            });
        }

        private void UploadLogFilesToS3(List<FileDetails> LogFiles, ExportDetails ExportDetails)
        {
            LogFiles.ForEach(logFile =>
            {
                ExportDetails logExportDetails = new ExportDetails();
                logExportDetails.ExportFileName = logFile.FileName;
                logExportDetails.ExportFolder = ExportDetails.ExportFolder;
                logExportDetails.CreateJobFolder = ExportDetails.CreateJobFolder;
                _s3Service.InitiateS3(logFile.FullFilePath, ExportDetails);
            });
        }

        private string SetOutPutFileName(ExportDetails ExportDetails)
        {
            if (!string.IsNullOrEmpty(ExportDetails.ExportFileName))
            {
                if (ExportDetails.AppendDateTime)
                {
                    _globals.OutputFileName = ExportDetails.ExportFileName + "_" + _globals.TimeStamp;
                }
                else
                {
                _globals.OutputFileName = ExportDetails.ExportFileName;
                }
            }
            else
            {
                ExportDetails.ExportFileName = _globals.OutputFileName;
            }
            string fileExtention;
            if (string.IsNullOrEmpty(ExportDetails.ExportFileExtention))
            {
                fileExtention = GetOutputFileExtension(ExportDetails.ExportFormat);
            }
            else
            {
                fileExtention = "." + ExportDetails.ExportFileExtention;
            }
            if (!_globals.OutputFileName.Contains(fileExtention))
            {
                _globals.OutputFileName += fileExtention;
            }
            if (ExportDetails.AppendDateTime)
            {
                _globals.TimeStampAppendedToFile = true;
            }
            ExportDetails.ExportFileName = _globals.OutputFileName;
            return _globals.OutputFileName;
        }

        private static void CreateDirectory(string path)
        {            
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        private static string GetOutputFileExtension(string ExportType)
        {
            switch (ExportType.ToUpper())
            {
                case "CSV":
                    {
                        return ".csv";
                    }
                case "JSON":
                    {
                        return ".json";
                    }
                case "EXCEL":
                    {
                        return ".xlsx";
                    }
                case "FIXEDLENGTH":
                    {
                        return ".txt";
                    }
                default:
                    {
                        return ".txt";
                    }
            }
        }

        private string CreateTmpOutPutDirectory(ExportDetails ExportDetails)
        {
            string FileLocationPath = _globals.AppSettings.OutputLogDirectory;
            if (!string.IsNullOrEmpty(ExportDetails.ExportFolder))
            {
                FileLocationPath = Path.Join(_globals.AppSettings.OutputLogDirectory, ExportDetails.ExportFolder);                
            }
            CreateDirectory(FileLocationPath);
            return FileLocationPath;
        }

        private void CopyDirectory(string sourceDir, string destinationDir, bool recursive)
        {
            // Get information about the source directory
            var dir = new DirectoryInfo(sourceDir);

            // Check if the source directory exists
            if (!dir.Exists)
                throw new DirectoryNotFoundException(string.Format(Globalization.GetString("Claims.Scheduler.ExtractTool.SourceDirNotFound", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode), dir.FullName));

            // Cache directories before we start copying
            DirectoryInfo[] dirs = dir.GetDirectories();

            // Create the destination directory
            if (!Directory.Exists(destinationDir))
            {
                Directory.CreateDirectory(destinationDir);
            }

            // Get the files in the source directory and copy to the destination directory
            foreach (FileInfo file in dir.GetFiles())
            {
                string targetFilePath = Path.Combine(destinationDir, file.Name);
                if (!File.Exists(targetFilePath))
                {
                    file.CopyTo(targetFilePath);
                }
            }

            // If recursive and copying subdirectories, recursively call this method
            if (recursive)
            {
                foreach (DirectoryInfo subDir in dirs)
                {
                    string newDestinationDir = Path.Combine(destinationDir, subDir.Name);
                    CopyDirectory(subDir.FullName, newDestinationDir, true);
                }
            }
        }

        private void SetFileNameAndFilePath(ref string TmpOutPutFileName, ref string completeFilePath, string TmpOutPutDir, ExportDetails exportDetails)
        {
            if (exportDetails.ExportFormat == Enums.ExportType.EXCEL.ToString())
            {
                TmpOutPutFileName = exportDetails.ExportFileName;
                completeFilePath = Path.Join(TmpOutPutDir, TmpOutPutFileName);
            }
            else
            {
                TmpOutPutFileName = SetOutPutFileName(exportDetails);
                completeFilePath = Path.Join(TmpOutPutDir, TmpOutPutFileName);
            }
        }
        private void AddFileToCollection(ExportDetails exportDetails, string completeFilePath, string TmpOutPutFileName)
        {
            if (!_globals.ExtractFileDetails.Any(x => x.FileName.Contains(TmpOutPutFileName)))
            {
                _globals.ExtractFileDetails.Add(new FileDetails() { FolderName = exportDetails.ExportFolder, FileName = TmpOutPutFileName, FileTypeEnum = Enums.FileType.EXTRACT, FullFilePath = completeFilePath });
            }
        }

        public void WriteFileToSharedPath(ExportDetails ExportDetails, string TmpOutPutFileName, string completeFilePath)
        {
            string SourceDir = _globals.AppSettings.OutputLogDirectory;
            string DestDir;
            if (ExportDetails.CreateJobFolder)
            {
                DestDir = Path.Combine(_globals.FileLocation, _globals.JobDirectory);
                // copy all files from temp directory to user specified shared location
                CopyDirectory(SourceDir, DestDir, true);
            }
            else
            {
                DestDir = _globals.FileLocation;
                if (!string.IsNullOrEmpty(ExportDetails.ExportFolder))
                {
                    DestDir = Path.Join(DestDir, ExportDetails.ExportFolder);
                    if (!Directory.Exists(DestDir))
                    {
                        Directory.CreateDirectory(DestDir);
                    }
                }
                string targetFilePath = Path.Combine(DestDir, TmpOutPutFileName);
                if (!File.Exists(targetFilePath))
                {
                    File.Copy(completeFilePath, targetFilePath);
                }
            }
            DestDir = Path.Join(DestDir, _globals.OutputFileName);
            _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.FileUpload", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode) + " " + DestDir, (int)LogType.Information);
        }
    }
}
