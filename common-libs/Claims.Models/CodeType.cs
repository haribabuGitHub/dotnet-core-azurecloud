using System.Runtime.Serialization;

namespace Claims.Models
{
    public class CodeType
    {
        [DataMember]
        public int AutoID { get; set; }


        [DataMember]
        public string ShortCode
        {
            get;
            set;
        }
        [DataMember]
        public string Desc
        {
            get;
            set;
        }
        [DataMember]
        public int Id
        {
            get;
            set;
        }
        [DataMember]
        public int RelatedCodeId
        {
            get;
            set;
        }
        [DataMember]
        public string ParentShortCode
        {
            get;
            set;
        }
        [DataMember]
        public string ParentDesc
        {
            get;
            set;
        }

        [DataMember]
        public string Parent
        {
            get;
            set;
        }

        
    }

    public class PolicyCodeType : CodeType
    {
        public string CovgSeqNum { get; set; }
    }

    public class TransSeqNumCodeType : CodeType
    {
        public string TransSeqNum { get; set; }
    }

    public class CoverageKeyCodeType : CodeType
    {
        public string CoverageKey { get; set; }
    }

    public class QuickCodeType : CodeType
    {
        public string Addr { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }
}
