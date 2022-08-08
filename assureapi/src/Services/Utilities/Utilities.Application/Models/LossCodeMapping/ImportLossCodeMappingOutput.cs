// <copyright file="ImportLossCodeMappingOutput.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Utilities.Application.Models
{
    [XmlRoot(ElementName = "ImportMapping")]
    public class ImportLossCodeMappingOutput
    {
        [XmlElement(ElementName = "FileContent")]
        public string FileContent
        {
            get;
            set;
        }

        [XmlElement(ElementName = "HasError")]
        public bool HasError
        {
            get;
            set;
        }

        [XmlElement(ElementName = "TaskScheduled")]
        public bool TaskScheduled
        {
            get;
            set;
        }
    }
}
