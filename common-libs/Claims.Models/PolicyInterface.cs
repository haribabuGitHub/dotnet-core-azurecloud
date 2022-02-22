using System.Runtime.Serialization;

namespace Claims.Models
{
    [DataContract]
    public class LossCodeMappingFileContent : RMServiceType
    {

        [DataMember]
        public string FileContent
        {
            get;
            set;
        }
        [DataMember]
        public string PolicySystemIds
        {
            get;
            set;
        }

    }
    [DataContract]
    public class ReplicateLossCodeMapping : RMServiceType
    {
        [DataMember]
        public string ReplicateFromPolicySystemId
        {
            get;
            set;
        }
        [DataMember]
        public string ReplicateToPolicySystemIds
        {
            get;
            set;
        }

    }

    [DataContract]
    public class LossCodeMappingOutput : RMServiceType
    {
        [DataMember]
        public string FileContent
        {
            get;
            set;
        }

        [DataMember]
        public bool HasError
        {
            get;
            set;
        }

        [DataMember]
        public bool TaskScheduled
        {
            get;
            set;
        }
    }
}
