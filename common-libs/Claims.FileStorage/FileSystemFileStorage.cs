using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Models;

namespace Claims.FileStorage
{
    internal class FileSystemFileStorage : IFileStorage
    {
        public FileResponse AddFile(string fileName, string uploadId, TempFileUploadConfig tempFileConfig, string globalDocPath)
        {
            try
            {
                if (tempFileConfig.TempLocationType.Equals("Database"))
                {
                    return MergeFileFromDbChunks(ref fileName, uploadId, tempFileConfig, globalDocPath);
                }
                else
                {
                    return MergeFileFromFileChunks(ref fileName, uploadId, tempFileConfig, globalDocPath);
                }
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message, ex);
            }
        }

        public FileDetail GetFile(string fileName, string globalDocPath, int clientId)
        {
            throw new NotImplementedException();
        }

        public FileResponse RemoveFile(string fileName, string globalDocPath)
        {
            throw new NotImplementedException();
        }

        private static bool FileExists(string fileName, string globalDocPath)
        {
            return File.Exists(Path.Combine(globalDocPath, fileName));
        }

        private static void Merge(ref FileStream outPutFile, FileData chunk, TempFileUploadConfig tempFileConfig)
        {
            byte[] buffer = new byte[1024];
            FileStream inputTempFile = new(Path.Combine(tempFileConfig.UserLocalPath, chunk.FileName), FileMode.OpenOrCreate, FileAccess.Read);

            int bytesRead;
            while ((bytesRead = inputTempFile.Read(buffer, 0, 1024)) > 0)
            {
                outPutFile.Write(buffer, 0, bytesRead);
            }
            inputTempFile.Close();
        }

        private static void Merge(ref FileStream outPutFile, StreamedUploadDocumentType chunk)
        {
            outPutFile.Write(chunk.FileContents, 0, chunk.FileContents.Length);
        }

        private static FileResponse MergeFileFromDbChunks(ref string fileName, string uploadId, TempFileUploadConfig tempFileConfig, string globalDocPath)
        {
            List<StreamedUploadDocumentType> fileDetails = FileStorageCommon.GetChunksFromDb("TEMP_CHUNK_STORAGE", uploadId, tempFileConfig.ConnectionString, tempFileConfig.ClientId);
            bool isFileExists = FileExists(fileName, globalDocPath);

            if (isFileExists)
            {
                fileName = FileStorageCommon.RegenFileName(fileName);
            }

            FileStream outPutFile = new(Path.Combine(globalDocPath, fileName), FileMode.OpenOrCreate, FileAccess.Write);
            fileDetails.OrderBy(x => x.ChunkNumber).ToList().ForEach(chunk =>
            {
                Merge(ref outPutFile, chunk);
            });

            outPutFile?.Close();
            outPutFile?.Dispose();
            return new()
            {
                FileName = fileName,
                UploadId = uploadId,
                Success = true,
            };
        }

        private static FileResponse MergeFileFromFileChunks(ref string fileName, string uploadId, TempFileUploadConfig tempFileConfig, string globalDocPath)
        {
            string finalMergeFileName = File.Exists(Path.Combine(globalDocPath, fileName)) ? FileStorageCommon.RegenFileName(fileName) : fileName;
            FileStream outPutFile = new(Path.Combine(globalDocPath, finalMergeFileName), FileMode.OpenOrCreate, FileAccess.Write);

            FileResponse response = new()
            {
                FileName = finalMergeFileName
            };

            List<FileData> fileDetails = FileStorageCommon.GetChunkDetailsFromFileSystem(uploadId, tempFileConfig);

            fileDetails.OrderBy(x => x.ChunkNumber).ToList().ForEach(chunk =>
            {
                Merge(ref outPutFile, chunk, tempFileConfig);
            });

            outPutFile?.Close();
            outPutFile?.Dispose();
            return response;
        }
    }
}