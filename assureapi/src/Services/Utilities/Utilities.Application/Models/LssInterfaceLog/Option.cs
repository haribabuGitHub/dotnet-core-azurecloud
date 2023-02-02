// <copyright file="LssInterfaceLogInput.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Xml.Serialization;

namespace Utilities.Application.Models.LssInterfaceLog
{
    [XmlRoot(ElementName = "option")]
    public class Option
    {

        [XmlAttribute(AttributeName = "value")]
        public string Value { get; set; }

        [XmlText]
        public string Label { get; set; }
    }
}