// <copyright file="Template.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// Template Class.
    /// </summary>
    [XmlRoot(ElementName = "Template")]
    public class Template
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Template"/> class.
        /// </summary>
        public Template()
        {
            DisplayCategory = string.Empty;
            MailRecipient = string.Empty;
            SendMailFlag = string.Empty;
            TableQualify = string.Empty;
            AvlTemplateFilterList = new List<Option1>();
            SelTemplateFilterList = new List<Option1>();
        }

        /// <summary>
        /// Gets or sets the selectedid.
        /// </summary>
        /// <value>
        /// The selectedid.
        /// </value>
        public string Selectedid { get; set; }

        /// <summary>
        /// Gets or sets the selectedname.
        /// </summary>
        /// <value>
        /// The selectedname.
        /// </value>
        public string Selectedname { get; set; }

        /// <summary>
        /// Gets or sets the enable roles.
        /// </summary>
        /// <value>
        /// The enable roles.
        /// </value>
        public EnableRoles EnableRoles { get; set; }

        /// <summary>
        /// Gets or sets the display category.
        /// </summary>
        /// <value>
        /// The display category.
        /// </value>
        [XmlAttribute(AttributeName = "DisplayCategory")]
        public string DisplayCategory { get; set; }

        /// <summary>
        /// Gets or sets the mail recipient.
        /// </summary>
        /// <value>
        /// The mail recipient.
        /// </value>
        [XmlAttribute(AttributeName = "MailRecipient")]
        public string MailRecipient { get; set; }

        /// <summary>
        /// Gets or sets the send mail flag.
        /// </summary>
        /// <value>
        /// The send mail flag.
        /// </value>
        [XmlAttribute(AttributeName = "SendMailFlag")]
        public string SendMailFlag { get; set; }

        /// <summary>
        /// Gets or sets the table qualify.
        /// </summary>
        /// <value>
        /// The table qualify.
        /// </value>
        [XmlAttribute(AttributeName = "TableQualify")]
        public string TableQualify { get; set; }

        /// <summary>
        /// Gets or sets the template identifier.
        /// </summary>
        /// <value>
        /// The template identifier.
        /// </value>
        [XmlAttribute(AttributeName = "TemplateId")]
        public string TemplateId { get; set; }

        /// <summary>
        /// Gets the label.
        /// </summary>
        /// <value>
        /// The label.
        /// </value>
        public string Label { get  => TemplateDesc;}

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value { get => TemplateId; }

        /// <summary>
        /// Gets or sets the template desc.
        /// </summary>
        /// <value>
        /// The template desc.
        /// </value>
        [XmlAttribute(AttributeName = "TemplateDesc")]
        public string TemplateDesc { get; set; }

        /// <summary>
        /// Gets or sets the category.
        /// </summary>
        /// <value>
        /// The category.
        /// </value>
        [XmlAttribute(AttributeName = "Category")]
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets the data.
        /// </summary>
        /// <value>
        /// The data.
        /// </value>
        [XmlAttribute(AttributeName = "data")]
        public string Data { get; set; }

        /// <summary>
        /// Gets or sets the selected filter identifier.
        /// </summary>
        /// <value>
        /// The selected filter identifier.
        /// </value>
        [XmlAttribute(AttributeName = "SelectedFilterID")]
        public string SelectedFilterID { get; set; }

        /// <summary>
        /// Gets or sets the avl template filter list.
        /// </summary>
        /// <value>
        /// The avl template filter list.
        /// </value>
        public List<Option1> AvlTemplateFilterList { get; set; }

        /// <summary>
        /// Gets or sets the sel template filter list.
        /// </summary>
        /// <value>
        /// The sel template filter list.
        /// </value>
        public List<Option1> SelTemplateFilterList { get; set; }

    }
}
