// <copyright file="Level.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Xml.Serialization;

    /// <summary>
    /// Level Class.
    /// </summary>
    [XmlRoot(ElementName = "level")]
    public class Level
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Level"/> class.
        /// </summary>
        public Level()
        {
            Name = string.Empty;
            Selected = string.Empty;
            Value = string.Empty;
            Database = string.Empty;
            DefValue = string.Empty;
            FilterType = string.Empty;
            SQLFill = string.Empty;
            Id = string.Empty;
            Templateid = string.Empty;
            Data = string.Empty;
            Number = string.Empty;
            Selectedname = string.Empty;
            Selectedid = string.Empty;
            Followupdays = string.Empty;
            RowId = 0;

        }

        /// <summary>
        /// Gets or sets the row identifier.
        /// </summary>
        /// <value>
        /// The row identifier.
        /// </value>
        public int RowId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the selected.
        /// </summary>
        /// <value>
        /// The selected.
        /// </value>
        [XmlAttribute(AttributeName = "selected")]
        public string Selected { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [XmlAttribute(AttributeName = "value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the database.
        /// </summary>
        /// <value>
        /// The database.
        /// </value>
        [XmlAttribute(AttributeName = "Database")]
        public string Database { get; set; }

        /// <summary>
        /// Gets or sets the definition value.
        /// </summary>
        /// <value>
        /// The definition value.
        /// </value>
        [XmlAttribute(AttributeName = "DefValue")]
        public string DefValue { get; set; }

        /// <summary>
        /// Gets or sets the type of the filter.
        /// </summary>
        /// <value>
        /// The type of the filter.
        /// </value>
        [XmlAttribute(AttributeName = "FilterType")]
        public string FilterType { get; set; }

        /// <summary>
        /// Gets or sets the SQL fill.
        /// </summary>
        /// <value>
        /// The SQL fill.
        /// </value>
        [XmlAttribute(AttributeName = "SQLFill")]
        public string SQLFill { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        [XmlAttribute(AttributeName = "id")]
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the templateid.
        /// </summary>
        /// <value>
        /// The templateid.
        /// </value>
        [XmlAttribute(AttributeName = "templateid")]
        public string Templateid { get; set; }

        /// <summary>
        /// Gets or sets the data.
        /// </summary>
        /// <value>
        /// The data.
        /// </value>
        [XmlAttribute(AttributeName = "data")]
        public string Data { get; set; }

        /// <summary>
        /// Gets or sets the number.
        /// </summary>
        /// <value>
        /// The number.
        /// </value>
        [XmlAttribute(AttributeName = "number")]
        public string Number { get; set; }

        /// <summary>
        /// Gets or sets the selectedname.
        /// </summary>
        /// <value>
        /// The selectedname.
        /// </value>
        [XmlAttribute(AttributeName = "selectedname")]
        public string Selectedname { get; set; }

        /// <summary>
        /// Gets or sets the selectedid.
        /// </summary>
        /// <value>
        /// The selectedid.
        /// </value>
        [XmlAttribute(AttributeName = "selectedid")]
        public string Selectedid { get; set; }

        /// <summary>
        /// Gets or sets the followupdays.
        /// </summary>
        /// <value>
        /// The followupdays.
        /// </value>
        [XmlAttribute(AttributeName = "followupdays")]
        public string Followupdays { get; set; }
    }
}
