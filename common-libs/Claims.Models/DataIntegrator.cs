using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Claims.Models
{
    [DataContract]
    public class DAImportFile : RMStreamedServiceType, IDisposable
    {
        [DataMember]
        public string FileName
        {
            get;
            set;
        }

        [DataMember]
        public string FilePath
        {
            get;
            set;
        }

        [DataMember]
        [XmlIgnore]
        public byte[] FileContents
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
        public int OptionsetId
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