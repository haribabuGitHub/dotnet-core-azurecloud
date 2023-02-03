// <copyright file="LssInterfaceLogInput.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.LssInterfaceLog
{
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "SearchResults")]
    public class SearchResults
    {

        [XmlElement(ElementName = "PacketType")]
        public PacketType PacketType { get; set; }

        [XmlElement(ElementName = "RequestType")]
        public RequestType RequestType { get; set; }

        [XmlElement(ElementName = "Status")]
        public Status Status { get; set; }
    }
}
