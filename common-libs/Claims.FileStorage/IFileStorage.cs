namespace Claims.FileStorage
{
    using Claims.Models;

    public interface IFileStorage
    {
        /// <summary>
        /// Adds the file.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="tempFileConfig">The temporary file configuration.</param>
        /// <param name="globalDocPath">The global document path.</param>
        /// <returns></returns>
        FileResponse AddFile(string fileName, string uploadId ,TempFileUploadConfig tempFileConfig, string globalDocPath);

        /// <summary>
        /// Removes the file.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="globalDocPath">The global document path.</param>
        /// <returns></returns>
        FileResponse RemoveFile(string fileName, string globalDocPath);

        /// <summary>
        /// Gets the file.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="globalDocPath">The global document path.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <returns></returns>
        FileDetail GetFile(string fileName, string globalDocPath, int clientId);
    }
}