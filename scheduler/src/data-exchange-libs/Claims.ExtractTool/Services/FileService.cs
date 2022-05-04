using System.IO;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;

namespace Claims.ExtractTool.Services
{
    public class FileService : IFileService
    {
        private readonly ISftpService _sftpService;        
        private readonly IHelperService _helperService;
        private readonly IS3Service _s3Service;
        public FileService(ISftpService sftpService, IHelperService helper,IS3Service s3Service)
        {
            _sftpService = sftpService;           
            _helperService = helper;
            _s3Service = s3Service;
        }
        public void WriteFile(string content)
        {
            string module = string.IsNullOrEmpty(Globals.SubModule) ? Globals.Module : Globals.SubModule;
            string filename = _helperService.GetValueFromAdditionalSettingsForSelf("FileName");
            filename = string.IsNullOrEmpty(filename) ? filename : filename.Split(".")[0];
            module = string.IsNullOrEmpty(filename) ? module + "_" + "Export_" : filename + "_";
            
            Globals.OutputFileName = module + System.DateTime.Now.ToString("yyyymmddhhmmss") + _helperService.GetOutputFileExtension();
            //write at the tmp output directory so that file content can be attached to TM
            if (!Globals.IsSilentmode)
            {
                var tmpoutfile = Path.Join(Globals.AppSettings.OutputLogDirectory, Globals.OutputFileName);
                File.WriteAllText(tmpoutfile, content);
            }

            if (Globals.FileLocationType.Equals("sftp", System.StringComparison.InvariantCultureIgnoreCase))
            {
                _sftpService.UploadFile(content);
            }
            else if (!string.IsNullOrEmpty(Globals.FileLocation) && Globals.FileLocationType.Equals("sharedpath", System.StringComparison.InvariantCultureIgnoreCase))
            {
                File.WriteAllText(Path.Join(Globals.FileLocation, Globals.OutputFileName), content);
            }
            else if (Globals.FileLocationType.Equals("S3AWS", System.StringComparison.InvariantCultureIgnoreCase))
            {
                var tmpoutfile = Path.Join(Globals.AppSettings.OutputLogDirectory, Globals.OutputFileName);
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
