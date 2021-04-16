// <copyright file="SupplementalsDataFieldsResponse.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// Displaycolumn.
    /// </summary>
    [XmlRoot(ElementName = "displaycolumn")]
    public class Displaycolumn
    {
        /// <summary>
        /// Gets or sets Control.
        /// </summary>
        [XmlElement(ElementName = "control")]
        public List<Control> Control { get; set; }
    }

    /// <summary>
    /// Group.
    /// </summary>
    [XmlRoot(ElementName = "group")]
    public class Group
    {
        /// <summary>
        /// Gets or sets Displaycolumn.
        /// </summary>
        [XmlElement(ElementName = "displaycolumn")]
        public List<Displaycolumn> Displaycolumn { get; set; }

        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets Selected.
        /// </summary>
        [XmlAttribute(AttributeName = "selected")]
        public string Selected { get; set; }

        /// <summary>
        /// Gets or sets Title.
        /// </summary>
        [XmlAttribute(AttributeName = "title")]
        public string Title { get; set; }
    }

    /// <summary>
    /// Internal.
    /// </summary>
    [XmlRoot(ElementName = "internal")]
    public class Internal
    {
        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets Title.
        /// </summary>
        [XmlAttribute(AttributeName = "value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets Title.
        /// </summary>
        [XmlAttribute(AttributeName = "title")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }

    /// <summary>
    /// SupplementalsDataFieldsResponse.
    /// </summary>
    [XmlRoot(ElementName = "form")]
    public class SupplementalsDataFieldsResponse : PageProperties
    {
        /// <summary>
        /// Gets or sets Group.
        /// </summary>
        [XmlElement(ElementName = "group")]
        public Group Group { get; set; }

        /// <summary>
        /// Gets or sets Control.
        /// </summary>
        [XmlElement(ElementName = "control")]
        public List<Control> Control { get; set; }

        /// <summary>
        /// Gets or sets Internal.
        /// </summary>
        [XmlElement(ElementName = "internal")]
        public List<Internal> Internal { get; set; }

        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets Supp.
        /// </summary>
        [XmlAttribute(AttributeName = "supp")]
        public string Supp { get; set; }

        /// <summary>
        /// Gets or sets Title.
        /// </summary>
        [XmlAttribute(AttributeName = "title")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets AdminTables.
        /// </summary>
        public List<ListItem> AdminTables { get; set; }

        /// <summary>
        /// Gets or sets CodeFileId.
        /// </summary>
        public List<ListItem> CodeFileId { get; set; }

        /// <summary>
        /// Gets or sets LineOfBusinessSuppGrid.
        /// </summary>
        public List<ListItem> LineOfBusinessSuppGrid { get; set; }

        /// <summary>
        /// Gets or sets DisplayLOB.
        /// </summary>
        public string DisplayLOB { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets UseMultiCurrency.
        /// </summary>
        public bool UseMultiCurrency { get; set; }

        /// <summary>
        /// Gets or sets UseIncidentCollection.
        /// </summary>
        public int UseIncidentCollection { get; set; }

        /// <summary>
        /// Gets or sets sourceField.
        /// </summary>
        public List<ListItem> SourceField { get; set; }

        /// <summary>
        /// Gets or sets fieldType.
        /// </summary>
        public List<ListItem> FieldType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets Fas.
        /// </summary>
        public bool EnableFas { get; set; }
    }
}
