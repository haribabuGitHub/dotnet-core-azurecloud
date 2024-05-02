using Claims.ExtractTool.Models;
namespace Claims.ExtractTool.Interfaces
{
    public interface ILogService
    {
        public void WriteProcessLog(ExportDetails exportDetails);
        public void WriteValidationLog(ExportDetails exportDetails);
        public void AddProcessLog(string content, int MessageCode = 0);
        public void AddValidationLog(string content, string UniqueKeyValue);
        public void AddInformationLog(string content, string UniqueKeyValue);
    }
}
