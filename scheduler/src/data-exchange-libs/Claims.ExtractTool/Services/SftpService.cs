using System.IO;
using System.Text;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Renci.SshNet;

namespace Claims.ExtractTool.Services
{
    public class SftpService : ISftpService
    {   
        public void UploadFile(string fileContent)
        {
            LogService.AddProcessLog("Uploading file to SFTP.", (int)LogService.LogType.Information);            
            using var client = new SftpClient(Globals.SftpServer, Globals.SftpUserId, Globals.SftpPass);
            client.Connect();
            using var stream = new MemoryStream();
            var bFile = Encoding.UTF8.GetBytes(fileContent);
            stream.Write(bFile, 0, bFile.Length);
            stream.Position = 0;
            client.ChangeDirectory(Globals.SftpFolder);
            client.UploadFile(stream, Globals.OutputFileName);
        }
    }
}
