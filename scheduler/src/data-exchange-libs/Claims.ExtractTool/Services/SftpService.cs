using System;
using System.IO;
using System.Text;
using Claims.Common;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Renci.SshNet;

namespace Claims.ExtractTool.Services
{
    public class SftpService : ISftpService
    {        
        private readonly Globals Globals;
        private readonly LogService LogService;
        public SftpService(Globals globals, LogService logservice)
        {            
            Globals = globals;
            LogService = logservice;
        }
        public void UploadFile(string fileContent)
        {
            //LogService.AddProcessLog("Uploading file to SFTP.", (int)LogType.Information);
            LogService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.SFTPFileUpload", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LogType.Information);
            using var client = new SftpClient(Globals.SftpServer, Globals.SftpUserId, Globals.SftpPass);
            client.Connect();
            using var stream = new MemoryStream();
            var bFile = Encoding.UTF8.GetBytes(fileContent);
            stream.Write(bFile, 0, bFile.Length);
            stream.Position = 0;
            client.ChangeDirectory(Globals.SftpFolder);
            client.UploadFile(stream, Globals.OutputFileName);
            //LogService.AddProcessLog("File Uploaded to " + Globals.SftpServer + "/" + Globals.SftpFolder + "/" + Globals.OutputFileName + ".", (int)LogType.Information);
            LogService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.FileUploadedTo", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + Globals.SftpServer + "/" + Globals.SftpFolder + "/" + Globals.OutputFileName + ".", (int)LogType.Information);
        }
    }
}
