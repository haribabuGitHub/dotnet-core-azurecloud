namespace Claims.Common
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using Claims.Models;

    class TempFileStorageFS : ITempFileInterface
    {
        public bool Remove(Dictionary<string, string> parms)
        {
            bool bSuccess;
            parms.TryGetValue("filename", out string sFilename);
            parms.TryGetValue("filepath", out string sFilePath);
            File.Delete(Path.Combine(sFilePath, sFilename));
            bSuccess = true;
            return bSuccess;
        }

        public FileStorageOutPut Add(Dictionary<string, string> parms, byte[] file)
        {
            parms.TryGetValue("filename", out string sFilename);
            parms.TryGetValue("filepath", out string sFilePath);
            File.WriteAllBytes(Path.Combine(sFilePath, sFilename), file);
            FileStorageOutPut objOutput = new FileStorageOutPut
            {
                RowId = 0,
                Success = true,
            };
            return objOutput;
        }

        public FileStorageOutPut Add(Dictionary<string, string> parms, FileStream file)
        {
            FileStorageOutPut oFileStorageOutPut = null;
            return oFileStorageOutPut;
        }

        public byte[] Get(Dictionary<string, string> parms)
        {
            parms.TryGetValue("filename", out string sFilename);
            parms.TryGetValue("filepath", out string sFilePath);
            byte[] file = File.ReadAllBytes(Path.Combine(sFilePath, sFilename));
            return file;
        }

        ///<summary>ISO Compatible with Cloud Though right now we save the temp files in DB and do not save it in disk for cloud, But change in Interface requires change in class as well</summary>
        public List<StreamedUploadDocumentType> GetMultiple(Dictionary<string, string> parms)
        {
            throw new NotImplementedException();
        }
    }
}