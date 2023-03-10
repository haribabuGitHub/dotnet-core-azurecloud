using Claims.Models;

namespace Claims.FileStorage
{
    /// <summary>
    /// Interface to be used to expose the functionality of Temp File Storage.
    /// </summary>
    public interface IFileStorage 
    {
        /// <summary>
        /// add chunk to temp location
        /// </summary>
        bool AddChunk(FileToUpload fileData);
    }
}
