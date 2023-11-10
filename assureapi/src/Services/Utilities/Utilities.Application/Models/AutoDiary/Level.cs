// <copyright file="Level.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Xml.Serialization;

    /// <summary>
    /// The Level Class.
    /// </summary>
    [XmlRoot(ElementName = "level")]
    public class Level
    {
        /// <summary>
        /// Get or sets Name.
        /// </summary>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// Get or sets Selected Value.
        /// </summary>
        [XmlAttribute(AttributeName = "selected")]
        public int Selected { get; set; }

        /// <summary>
        /// Gets or sets value.
        /// </summary>
        [XmlAttribute(AttributeName = "value")]
        public int Value { get; set; }

        /// <summary>
        /// Gets or sets Databasename.
        /// </summary>
        [XmlAttribute(AttributeName = "Database")]
        public string Database { get; set; }

        /// <summary>
        /// Gets or sets Definition Value.
        /// </summary>
        [XmlAttribute(AttributeName = "DefValue")]
        public string DefValue { get; set; }

        /// <summary>
        /// Gets or sets Filter Type.
        /// </summary>
        [XmlAttribute(AttributeName = "FilterType")]
        public int FilterType { get; set; }

        /// <summary>
        /// Gets or sets Sql Filters.
        /// </summary>
        [XmlAttribute(AttributeName = "SQLFill")]
        public string SQLFill { get; set; }

        /// <summary>
        /// Gets or sets id.
        /// </summary>
        [XmlAttribute(AttributeName = "id")]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets Templateid.
        /// </summary>
        [XmlAttribute(AttributeName = "templateid")]
        public int Templateid { get; set; }

        /// <summary>
        /// Gets or sets usertype.
        /// </summary>
        [XmlAttribute(AttributeName = "usertype")]
        public string UserType { get; set; }

        /// <summary>
        /// Gets or sets UserName.
        /// </summary>
        [XmlAttribute(AttributeName = "username")]
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets Data.
        /// </summary>
        [XmlAttribute(AttributeName = "data")]
        public string Data { get; set; }

        /// <summary>
        /// Gets or sets Mode.
        /// </summary>
        public string Mode { get; set; }

        /// <summary>
        /// Gets or sets recurrflag.
        /// </summary>
        [XmlAttribute(AttributeName = "recurrflag")]
        public string recurrflag { get; set; }

    }



}
