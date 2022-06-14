using System;
using System.IO;
using Claims.Common;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;

namespace Claims.ExtractTool.Services
{
    public class FileService : IFileService
    {
        private readonly ISftpService _sftpService;        
        private readonly IHelperService _helperService;
        private readonly IS3Service _s3Service;
        private readonly Globals Globals;
        private readonly LogService _logService;
        public FileService(ISftpService sftpService, IHelperService helper,IS3Service s3Service, Globals globals, LogService logservice)
        {
            _sftpService = sftpService;           
            _helperService = helper;
            _s3Service = s3Service;
            Globals = globals;
            _logService = logservice;
        }
        public void WriteFile(string content)
        {   
            Globals.OutputFileName += _helperService.GetOutputFileExtension();
            //write at the tmp output directory so that file content can be attached to TM
            if (!Globals.IsSilentmode)
            {
                string OutputLogDirectory = Path.Combine(Globals.AppSettings.OutputLogDirectory, Globals.SubDirForLog);
                if (!Directory.Exists(OutputLogDirectory))
                {
                    Directory.CreateDirectory(OutputLogDirectory);
                }
                var tmpoutfile = Path.Join(OutputLogDirectory, Globals.OutputFileName);
                File.WriteAllText(tmpoutfile, content);
            }

            if (Globals.FileLocationType.Equals("sftp", System.StringComparison.InvariantCultureIgnoreCase))
            {
                _sftpService.UploadFile(content);
            }
            else if (!string.IsNullOrEmpty(Globals.FileLocation) && Globals.FileLocationType.Equals("sharedpath", System.StringComparison.InvariantCultureIgnoreCase))
            {
                File.WriteAllText(Path.Join(Globals.FileLocation, Globals.OutputFileName), content);
                //_logService.AddProcessLog("File Uploaded to " + Path.Join(Globals.FileLocation, Globals.OutputFileName) + ".", (int)LogType.Information);
                _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.FileUpload", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + Path.Join(Globals.FileLocation, Globals.OutputFileName) + ".", (int)LogType.Information);
            }
            else if (Globals.FileLocationType.Equals("S3AWS", System.StringComparison.InvariantCultureIgnoreCase))
            {
                string OutputLogDirectory = Path.Combine(Globals.AppSettings.OutputLogDirectory, Globals.SubDirForLog);
                var tmpoutfile = Path.Join(OutputLogDirectory, Globals.OutputFileName);
                bool deleterLater = false;
                if (!File.Exists(tmpoutfile))
                {
                    File.WriteAllText(tmpoutfile, content);
                    deleterLater = true;
                }
                _s3Service.InitiateS3(tmpoutfile);
                if (deleterLater)
                    File.Delete(tmpoutfile);

            }
        }
    }
}
