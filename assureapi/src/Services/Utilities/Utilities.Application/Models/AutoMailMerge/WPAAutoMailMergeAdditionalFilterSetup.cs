// <copyright file="WpaAutoMailMergeAdditionalFilterSetup.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
	using System.Xml.Serialization;

	/// <summary>
	/// WPAAutoMailMergeAdditionalFilterSetup Class.
	/// </summary>
	[XmlRoot(ElementName = "WPAAutoMailMergeFilterSetup")]
	public class WpaAutoMailMergeAdditionalFilterSetup
	{
        /// <summary>
        /// Initializes a new instance of the <see cref="WpaAutoMailMergeAdditionalFilterSetup"/> class.
        /// </summary>
        public WpaAutoMailMergeAdditionalFilterSetup()
		{
			AvlBodyParts = new AdditionalAvlBodyParts();
			AvailableTemplateList = new AvailableTemplateList();
			SelBodyParts = new AdditionalSelBodyParts();
		}

        /// <summary>
        /// Gets or sets the avl body parts.
        /// </summary>
        /// <value>
        /// The avl body parts.
        /// </value>
        [XmlElement(ElementName = "AvlBodyParts")]
		public AdditionalAvlBodyParts AvlBodyParts { get; set; }

        /// <summary>
        /// Gets or sets the sel body parts.
        /// </summary>
        /// <value>
        /// The sel body parts.
        /// </value>
        [XmlElement(ElementName = "SelBodyParts")]
		public AdditionalSelBodyParts SelBodyParts { get; set; }

        /// <summary>
        /// Gets or sets the templateid.
        /// </summary>
        /// <value>
        /// The templateid.
        /// </value>
        [XmlElement(ElementName = "templateid")]
		public string Templateid { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        [XmlElement(ElementName = "id")]
		public string Id { get; set; }

        /// <summary>
        /// Gets or sets the selectedformtemplateid.
        /// </summary>
        /// <value>
        /// The selectedformtemplateid.
        /// </value>
        [XmlElement(ElementName = "selectedformtemplateid")]
		public string Selectedformtemplateid { get; set; }

        /// <summary>
        /// Gets or sets the reviewtype.
        /// </summary>
        /// <value>
        /// The reviewtype.
        /// </value>
        [XmlElement(ElementName = "reviewtype")]
		public string Reviewtype { get; set; }

        /// <summary>
        /// Gets or sets the filter identifier.
        /// </summary>
        /// <value>
        /// The filter identifier.
        /// </value>
        [XmlElement(ElementName = "filterID")]
		public string FilterID { get; set; }

        /// <summary>
        /// Gets or sets the filtername.
        /// </summary>
        /// <value>
        /// The filtername.
        /// </value>
        [XmlElement(ElementName = "filtername")]
		public string Filtername { get; set; }

        /// <summary>
        /// Gets or sets the SQL fill.
        /// </summary>
        /// <value>
        /// The SQL fill.
        /// </value>
        [XmlElement(ElementName = "SQLFill")]
		public string SQLFill { get; set; }

        /// <summary>
        /// Gets or sets the type of the filter.
        /// </summary>
        /// <value>
        /// The type of the filter.
        /// </value>
        [XmlElement(ElementName = "FilterType")]
		public string FilterType { get; set; }

        /// <summary>
        /// Gets or sets the definition value.
        /// </summary>
        /// <value>
        /// The definition value.
        /// </value>
        [XmlElement(ElementName = "DefValue")]
		public string DefValue { get; set; }

        /// <summary>
        /// Gets or sets the data.
        /// </summary>
        /// <value>
        /// The data.
        /// </value>
        [XmlElement(ElementName = "data")]
		public string Data { get; set; }

        /// <summary>
        /// Gets or sets the mode.
        /// </summary>
        /// <value>
        /// The mode.
        /// </value>
        [XmlElement(ElementName = "mode")]
		public string Mode { get; set; }

        /// <summary>
        /// Gets or sets the database.
        /// </summary>
        /// <value>
        /// The database.
        /// </value>
        [XmlElement(ElementName = "Database")]
		public string Database { get; set; }

        /// <summary>
        /// Gets or sets the available template list.
        /// </summary>
        /// <value>
        /// The available template list.
        /// </value>
        [XmlElement(ElementName = "AvailableTemplateList")]
		public AvailableTemplateList AvailableTemplateList { get; set; }
	}
}
