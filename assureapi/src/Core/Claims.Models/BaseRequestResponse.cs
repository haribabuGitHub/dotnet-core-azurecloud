using System;
using System.Runtime.Serialization;

namespace Claims.Models
{
    [Serializable]
    [DataContract]
    [KnownType(typeof(DAImportFile))]
    public class RMStreamedServiceType
    {
        public RMStreamedServiceType()
        {

        }

        [DataMember]
        public string Token
        {
            get;
            set;
        }
        [DataMember]
        public string Errors;
        [DataMember]
        public int ClientId
        {
            get;
            set;
        }
        [DataMember]
        public string BaseUrl
        {
            get;
            set;
        }

    }

    public class RMServiceType
    {

        public RMServiceType()
        {

        }

        [DataMember]
        public string Token
        {
            get;
            set;
        }
        [DataMember]
        public string Errors;
        [DataMember]
        public int ClientId
        {
            get;
            set;
        }
        [DataMember]
        public string BaseUrl
        {
            get;
            set;
        }

        [DataMember]
        public string Ticket
        {
            get;
            set;
        }

        [DataMember]
        public string ClientToken
        {
            get;
            set;
        }

    }
}
