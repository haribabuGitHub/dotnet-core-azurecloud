// <copyright file="ReplicateLossCode.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Utilities.Application.Models
{
    [XmlRoot(ElementName = "ReplicateMapping")]
    public class ReplicateLossCodeModel
    {
        [XmlElement(ElementName = "SourcePolicySystemId")]
        public string SourcePolicySystemId
        {
            get;
            set;
        }

        [XmlElement(ElementName = "DestinationPolicySystemIds")]
        public string DestinationPolicySystemIds
        {
            get;
            set;
        }
    }
}
