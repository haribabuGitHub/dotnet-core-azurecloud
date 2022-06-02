namespace Claims.ExtractTool.Interfaces
{
    public interface ILogService
    {
        public void WriteProcessLog();
        public void WriteValidationLog();
        public void AddProcessLog(string content, int MessageCode = 0);
        public void AddValidationLog(string content);

    }
}
