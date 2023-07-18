using Claims.Models;

namespace Claims.FileStorage
{
    public interface IFileStorage
    {
        /// <summary>
        /// Add File  in Permanent location
        /// </summary>
        FileResponse AddFile(string FileName, TempFileUploadConfig tempFileConfig, string GlobalDocPath);

        /// <summary>
        /// Remove File
        /// </summary>
        FileResponse RemoveFile(string FileName, string GlobalDocPath);

        /// <summary>
        /// Generate file byte array which will be used to file download
        /// </summary>
        FileDetail GetFile(string FileName, string GlobalDocPath, int ClientId);
    }
}
