// <copyright file="FollowUpCriteriaWizard.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Xml.Serialization;

    /// <summary>
    /// FollowUpCriteriaWizard Class.
    /// </summary>
    [XmlRoot(ElementName = "FollowUpCriteria")]
    public class FollowUpCriteriaWizard
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FollowUpCriteriaWizard"/> class.
        /// </summary>
        public FollowUpCriteriaWizard()
        {
            SendFollowupLetters = string.Empty;
            AutoMailMergeSelFollowupTemplate = new AutoMailMergeSelFollowupTemplate();
            DefaultUser = new DefaultUser();
            SendDefaultFollowupString = string.Empty;
            DefaultXdaysString = string.Empty;
            DefaultTemplateForFollowup = new DefaultTemplateForFollowup();
            FollowUpXDays = string.Empty;
        }

        /// <summary>
        /// Gets or sets the send followup letters.
        /// </summary>
        /// <value>
        /// The send followup letters.
        /// </value>
        [XmlElement(ElementName = "SendFollowupLetters")]
        public string SendFollowupLetters { get; set; }

        /// <summary>
        /// Gets or sets the automatic mail merge sel followup template.
        /// </summary>
        /// <value>
        /// The automatic mail merge sel followup template.
        /// </value>
        [XmlElement(ElementName = "AutoMailMergeSelFollowupTemplate")]
        public AutoMailMergeSelFollowupTemplate AutoMailMergeSelFollowupTemplate { get; set; }

        /// <summary>
        /// Gets or sets the default user.
        /// </summary>
        /// <value>
        /// The default user.
        /// </value>
        [XmlElement(ElementName = "DefaultUser")]
        public DefaultUser DefaultUser { get; set; }

        /// <summary>
        /// Gets or sets the send default followup string.
        /// </summary>
        /// <value>
        /// The send default followup string.
        /// </value>
        [XmlElement(ElementName = "SendDefaultFollowup")]
        public string SendDefaultFollowupString { get; set; }

        /// <summary>
        /// Gets or sets the default xdays string.
        /// </summary>
        /// <value>
        /// The default xdays string.
        /// </value>
        [XmlElement(ElementName = "DefaultXdays")]
        public string DefaultXdaysString { get; set; }

        /// <summary>
        /// Gets or sets the send default followup.
        /// </summary>
        /// <value>
        /// The send default followup.
        /// </value>
        [XmlElement(ElementName = "SendDefaultFollowupInt")]
        public int SendDefaultFollowup { get; set; }

        /// <summary>
        /// Gets or sets the default xdays.
        /// </summary>
        /// <value>
        /// The default xdays.
        /// </value>
        [XmlElement(ElementName = "DefaultXdaysInt")]
        public int DefaultXdays { get; set; }

        /// <summary>
        /// Gets or sets the default template for followup.
        /// </summary>
        /// <value>
        /// The default template for followup.
        /// </value>
        [XmlElement(ElementName = "DefaultTemplateForFollowup")]
        public DefaultTemplateForFollowup DefaultTemplateForFollowup { get; set; }

        /// <summary>
        /// Gets or sets the follow up x days.
        /// </summary>
        /// <value>
        /// The follow up x days.
        /// </value>
        [XmlElement(ElementName = "FollowUpXDays")]
        public string FollowUpXDays { get; set; }
    }
}
