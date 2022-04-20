// <copyright file="Displaycolumn.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;
    using System.Collections.Generic;

    [XmlRoot(ElementName = "displaycolumn")]
    public class Displaycolumn
    {
        public Displaycolumn()
        {
            this.Control = new List<Control>();
        }

        [XmlElement(ElementName = "control")]
        public List<Control> Control { get; set; }
    }
}
