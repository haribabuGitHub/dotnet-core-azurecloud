using System;
using System.IO;
using Claims.Common;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Claims.ImportExtract.Models;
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

        public void UploadFile(string FilePath, ExportDetails ExportDetails)
        {
            LogService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.SFTPFileUpload", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode), (int)LogType.Information);
            try
            {
                using var client = new SftpClient(Globals.SftpServer, Globals.SftpUserId, Globals.SftpPass);
            client.Connect();


            using var stream = new MemoryStream();            
            var bFile = File.ReadAllBytes(FilePath);
            stream.Write(bFile, 0, bFile.Length);
            stream.Position = 0;
            client.ChangeDirectory(Globals.SftpFolder);
            string SftpPathSeparator = "/";
            string DirPath = Globals.SftpFolder;
            if (ExportDetails.CreateJobFolder && !string.IsNullOrEmpty(Globals.JobDirectory))
            {
                DirPath = DirPath + SftpPathSeparator + Globals.JobDirectory;
                if (!client.Exists(DirPath))
                {
                    client.CreateDirectory(DirPath);
                }
                client.ChangeDirectory(DirPath);

            }
            if (!string.IsNullOrEmpty(ExportDetails.ExportFolder))
            {
                DirPath = DirPath + SftpPathSeparator + ExportDetails.ExportFolder;
                if (!client.Exists(DirPath))
                {
                    client.CreateDirectory(DirPath);
                }
                client.ChangeDirectory(DirPath);
            }
            client.UploadFile(stream, ExportDetails.ExportFileName, true);
            DirPath = DirPath + SftpPathSeparator + ExportDetails.ExportFileName;
            LogService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.FileUpload", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode) + " " + DirPath, (int)LogType.Information);
        }
            catch (Exception ex)
            {
                Globals.ExtractToolCompletionCodes.Add(SchedulerJobStatusCodes.CompletedWithErrors);                
                LogService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.SFTPDetailsIncorrect", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode) + ex.Message, (int)LogType.Error);
            }
        }
    }
}
