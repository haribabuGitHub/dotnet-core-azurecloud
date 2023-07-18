using Claims.Models;

namespace Claims.FileStorage
{
    internal class FileSystemFileStorage : IFileStorage
    {
        public FileResponse AddFile(string FileName, TempFileUploadConfig tempFileConfig, string GlobalDocPath)
        {
            throw new NotImplementedException();
        }

        public FileDetail GetFile(string FileName, string GlobalDocPath, int ClientId)
        {
            throw new NotImplementedException();
        }

        public FileResponse RemoveFile(string FileName, string GlobalDocPath)
        {
            throw new NotImplementedException();
        }
    }
}
