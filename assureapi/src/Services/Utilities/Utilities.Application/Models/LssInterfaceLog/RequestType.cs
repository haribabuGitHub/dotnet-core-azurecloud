// <copyright file="LssInterfaceLogInput.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.LssInterfaceLog
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "RequestType")]
    public class RequestType
    {

        [XmlElement(ElementName = "option")]
        public List<Option> Option { get; set; }
    }
}