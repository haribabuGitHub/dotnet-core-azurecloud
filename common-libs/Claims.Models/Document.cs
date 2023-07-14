using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Claims.Models
{
    [DataContract]
    public class StreamedUploadDocumentType : RMStreamedServiceType, IDisposable
    {
        [DataMember]
        [XmlIgnore]

        public byte[] FileContents
        {
            get;
            set;
        }

        [DataMember]
        public string FileName
        {
            get;
            set;
        }

        // ISO Compatible with Cloud
        // We need filePath, ModuleName, RelatedId (optionsetid) and DocumentType while uploading the Import Files or attachments to DB
        [DataMember]
        public string FilePath
        {
            get;
            set;
        }

        [DataMember]
        public bool IsChunk
        {
            get;
            set;
        }
        [DataMember]
        public int ChunkNumber
        {
            get;
            set;
        }

        [DataMember]
        public string UploadId
        {
            get;
            set;
        }

        [DataMember]
        public string ModuleName
        {
            get;
            set;
        }

        [DataMember]
        public string DocumentType
        {
            get;
            set;
        }


        [DataMember]
        public int RelatedId
        {
            get;
            set;
        }


        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Dispose(bool disposing)
        {
            if (disposing && FileContents != null)
            {
                FileContents = null;
            }
        }
    }
}