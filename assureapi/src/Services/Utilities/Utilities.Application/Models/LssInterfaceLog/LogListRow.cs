// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.LssInterfaceLog
{
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "row")]
    public class LogListRow
    {
        [XmlAttribute(AttributeName = "ExceptionsMsg")]
        public string ExceptionsMsg { get; set; }

        [XmlAttribute(AttributeName = "IsException")]
        public string IsException { get; set; }

        [XmlAttribute(AttributeName = "Events")]
        public string Events { get; set; }

        [XmlAttribute(AttributeName = "ResponsePacket")]
        public string ResponsePacket { get; set; }

        [XmlAttribute(AttributeName = "RequestPacket")]
        public string RequestPacket { get; set; }

        [XmlAttribute(AttributeName = "Time")]
        public string Time { get; set; }

        [XmlAttribute(AttributeName = "Date")]
        public string Date { get; set; }

        [XmlAttribute(AttributeName = "Status")]
        public string Status { get; set; }

        [XmlAttribute(AttributeName = "RequestType")]
        public string RequestType { get; set; }

        [XmlAttribute(AttributeName = "PacketType")]
        public string PacketType { get; set; }

        [XmlAttribute(AttributeName = "EventId")]
        public string EventId { get; set; }

        [XmlAttribute(AttributeName = "ShortCode")]
        public string ShortCode { get; set; }

        [XmlAttribute(AttributeName = "RequestId")]
        public string RequestId { get; set; }

        public string StatusDesc { get; set; }

        public string RequestIds { get; set; }

        public string RequestPacketXml { get; set; }

        public string ResponsePacketXml { get; set; }

        public bool UnHideCheckStatus
        {
            get
            {
                return !string.IsNullOrEmpty(ResponsePacket) && Status.ToLower().Equals("failed") && RequestType.ToLower().Equals("pushfromrmx");
            }
        }
    }
}
