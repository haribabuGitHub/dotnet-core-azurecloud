using System.Runtime.Serialization;

namespace Claims.Models
{
    [DataContract]
    public class WCPowerViewUpgrade : RMServiceType
    {
        [DataMember]
        public bool IsReadOnly
        {
            get;
            set;
        }
        [DataMember]
        public bool IsTopDown
        {
            get;
            set;
        }
        [DataMember]
        public string ViewXml
        {
            get;
            set;
        }
        [DataMember]
        public string DivName
        {
            get;
            set;
        }
        [DataMember]
        public string ConvertedAspx
        {
            get;
            set;
        }
        [DataMember]
        public int StateId
        {
            get;
            set;
        }
        [DataMember]
        public string JurisdictionalAspx
        {
            get;
            set;
        }

    }
}
