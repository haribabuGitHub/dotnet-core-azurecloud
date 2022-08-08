// <copyright file="ImportLossCodeMappingInput.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Utilities.Application.Models
{
    [XmlRoot(ElementName = "ImportMapping")]
    public class ImportLossCodeMappingInput
    {
        [XmlElement(ElementName = "FileContent")]
        public string FileContent
        {
            get;
            set;
        }
        [XmlElement(ElementName = "PolicySystemIds")]
        public string PolicySystemIds
        {
            get;
            set;
        }
    }
}
