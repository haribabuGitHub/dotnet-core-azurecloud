// <copyright file="WpaAutoDiaryFilterSetup.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Xml.Serialization;

    /// <summary>
    /// The WpaAutoDiaryFilterSetup Class.
    /// </summary>
    [XmlRoot(ElementName = "WPAAutoDiaryFilterSetup")]
    public class WpaAutoDiaryFilterSetup
    {
        /// <summary>
        /// Gets or sets avaliablebodyparts.
        /// </summary>
        [XmlElement(ElementName = "AvlBodyParts")]
        public AvlBodyParts AvlBodyParts { get; set; }

        /// <summary>
        /// Gets or sets selected bodyparts.
        /// </summary>
        [XmlElement(ElementName = "SelBodyParts")]
        public AvlBodyParts SelBodyParts { get; set; }

        /// <summary>
        /// Gets or sets template id.
        /// </summary>
        [XmlElement(ElementName = "templateid")]
        public int Templateid { get; set; }

        /// <summary>
        /// Gets or sets id.
        /// </summary>
        [XmlElement(ElementName = "id")]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets filter name.
        /// </summary>
        [XmlElement(ElementName = "filtername")]
        public string Filtername { get; set; }

        /// <summary>
        /// Gets or sets sql filters.
        /// </summary>
        [XmlElement(ElementName = "SQLFill")]
        public string SQLFill { get; set; }

        /// <summary>
        /// Gets or sets filter type.
        /// </summary>
        [XmlElement(ElementName = "FilterType")]
        public int FilterType { get; set; }

        /// <summary>
        /// Gets or sets defination Value.
        /// </summary>
        [XmlElement(ElementName = "DefValue")]
        public string DefValue { get; set; }

        /// <summary>
        /// Gets or sets data.
        /// </summary>
        [XmlElement(ElementName = "data")]
        public string Data { get; set; }

        /// <summary>
        /// Gets or sets mode.
        /// </summary>
        [XmlElement(ElementName = "mode")]
        public string Mode { get; set; }

        /// <summary>
        /// Gets or sets database.
        /// </summary>
        [XmlElement(ElementName = "Database")]
        public string Database { get; set; }
    }


}