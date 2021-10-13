using System;
using System.Collections.Generic;
using Claims.Models;
using System.IO;

namespace Claims.Common
{
    class TempCloudStorage : ITempFileInterface
    {
        public bool Remove(Dictionary<string, string> parms)
        {
            throw new NotImplementedException();
        }

        public FileStorageOutPut Add(Dictionary<string, string> parms, byte[] file)
        {
            throw new NotImplementedException();
        }
        public FileStorageOutPut Add(Dictionary<string, string> parms, FileStream file)
        {
            throw new NotImplementedException();
        }

        public byte[] Get(Dictionary<string, string> parms)
        {
            throw new NotImplementedException();
        }
        
        public List<StreamedUploadDocumentType> GetMultiple(Dictionary<string, string> parms)
        {
            throw new NotImplementedException();
        }
    }
}
