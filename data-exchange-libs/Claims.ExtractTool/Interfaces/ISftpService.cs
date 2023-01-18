using Claims.ExtractTool.Models;

namespace Claims.ExtractTool.Interfaces
{
    public interface ISftpService
    {  
        void UploadFile(string FilePath, ExportDetails ExportDetails);
    }
}
