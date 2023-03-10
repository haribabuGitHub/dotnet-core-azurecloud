using Claims.Models;

namespace Claims.FileStorage
{
    public class RedisStorage : IFileStorage
    {
        /// <summary>
        /// inserts the file to the Temp RedisStorage
        /// </summary>
        /// <param name="fileData">The filedata which needs to be added to Temp RedisStorage</param>
        /// <returns>If the Insert is successful or not</returns>
        public bool AddChunk(FileToUpload fileData)
        {
            try
            {
                //To Be Implemented
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}