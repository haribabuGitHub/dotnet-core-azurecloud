using Claims.ExtractTool.Models;

namespace Claims.ExtractTool.Interfaces
{
    public interface IFileService
    {        
        void WriteFile(string content, ExportDetails ExportDetails);
        string GetTmpFileLocaltion(ExportDetails ExportDetails);
        void UploadLogFiles(ExportDetails ExportDetails);
    }
}
