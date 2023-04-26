// <copyright file="AutoMailMergeWizard.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Xml.Serialization;

    /// <summary>
    /// AutoMailMergeWizard Class.
    /// </summary>
    [XmlRoot(ElementName = "AutoMailMergeWizard")]
    public class AutoMailMergeWizard
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AutoMailMergeWizard"/> class.
        /// </summary>
        public AutoMailMergeWizard()
        {
            AutoMailMergeTemplate = new AutoMailMergeTemplate();
            Filters = new Filters();
            FollowUpCriteria = new FollowUpCriteriaWizard();
            AvailableTemplateList = new AvailableTemplateList();
            SelectedTemplateList = new SelectedTemplateList();
            AutoMailMergeSelFormTemplate = new AutoMailMergeSelFormTemplate();
            AvailableCategory = new AvailableCategory();
            TempSpec = new TempSpec();
            SelectedPersonInvoluedList = new SelectedPersonInvoluedList();
            ClaimantList = new ClaimantList();
            DefendantList = new DefendantList();
            ExpertWitnessList = new ExpertWitnessList();
            DefId = string.Empty;
            FollowUpId = string.Empty;
            AutoMailMergeName = string.Empty;
            SendCalendarInvite = string.Empty;
            ClaimantValues = string.Empty;
            DefendantValues = string.Empty;
            ExpertWitnessValues = string.Empty;
            PersonInvolvedValues = string.Empty;
        }

        /// <summary>
        /// Gets or sets the definition identifier.
        /// </summary>
        /// <value>
        /// The definition identifier.
        /// </value>
        [XmlElement(ElementName = "DefId")]
        public string DefId { get; set; }

        /// <summary>
        /// Gets or sets the follow up identifier.
        /// </summary>
        /// <value>
        /// The follow up identifier.
        /// </value>
        [XmlElement(ElementName = "FollowUpId")]
        public string FollowUpId { get; set; }

        /// <summary>
        /// Gets or sets the automatic mail merge template.
        /// </summary>
        /// <value>
        /// The automatic mail merge template.
        /// </value>
        [XmlElement(ElementName = "AutoMailMergeTemplate")]
        public AutoMailMergeTemplate AutoMailMergeTemplate { get; set; }

        /// <summary>
        /// Gets or sets the name of the automatic mail merge.
        /// </summary>
        /// <value>
        /// The name of the automatic mail merge.
        /// </value>
        [XmlElement(ElementName = "AutoMailMergeName")]
        public string AutoMailMergeName { get; set; }

        /// <summary>
        /// Gets or sets the send calendar invite.
        /// </summary>
        /// <value>
        /// The send calendar invite.
        /// </value>
        [XmlElement(ElementName = "SendCalendarInvite")]
        public string SendCalendarInvite { get; set; }

        /// <summary>
        /// Gets or sets the automatic mail merge date.
        /// </summary>
        /// <value>
        /// The automatic mail merge date.
        /// </value>
        [XmlElement(ElementName = "AutoMailMergeDate")]
        public string AutoMailMergeDate { get; set; }

        /// <summary>
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        [XmlElement(ElementName = "Filters")]
        public Filters Filters { get; set; }

        /// <summary>
        /// Gets or sets the follow up criteria.
        /// </summary>
        /// <value>
        /// The follow up criteria.
        /// </value>
        [XmlElement(ElementName = "FollowUpCriteria")]
        public FollowUpCriteriaWizard FollowUpCriteria { get; set; }

        /// <summary>
        /// Gets or sets the template type identifier.
        /// </summary>
        /// <value>
        /// The template type identifier.
        /// </value>
        [XmlElement(ElementName = "TemplateTypeID")]
        public string TemplateTypeID { get; set; }

        /// <summary>
        /// Gets or sets the template form identifier.
        /// </summary>
        /// <value>
        /// The template form identifier.
        /// </value>
        [XmlElement(ElementName = "TemplateFormID")]
        public string TemplateFormID { get; set; }

        /// <summary>
        /// Gets or sets the sel temporary merge list.
        /// </summary>
        /// <value>
        /// The sel temporary merge list.
        /// </value>
        [XmlElement(ElementName = "SelTempMergeList")]
        public string SelTempMergeList { get; set; }

        /// <summary>
        /// Gets or sets the available template list.
        /// </summary>
        /// <value>
        /// The available template list.
        /// </value>
        [XmlElement(ElementName = "AvailableTemplateList")]
        public AvailableTemplateList AvailableTemplateList { get; set; }

        /// <summary>
        /// Gets or sets the selected template list.
        /// </summary>
        /// <value>
        /// The selected template list.
        /// </value>
        [XmlElement(ElementName = "SelectedTemplateList")]
        public SelectedTemplateList SelectedTemplateList { get; set; }

        /// <summary>
        /// Gets or sets the automatic mail merge sel form template.
        /// </summary>
        /// <value>
        /// The automatic mail merge sel form template.
        /// </value>
        [XmlElement(ElementName = "AutoMailMergeSelFormTemplate")]
        public AutoMailMergeSelFormTemplate AutoMailMergeSelFormTemplate { get; set; }

        /// <summary>
        /// Gets or sets the available category.
        /// </summary>
        /// <value>
        /// The available category.
        /// </value>
        [XmlElement(ElementName = "AvailableCategory")]
        public AvailableCategory AvailableCategory { get; set; }

        /// <summary>
        /// Gets or sets the temporary spec.
        /// </summary>
        /// <value>
        /// The temporary spec.
        /// </value>
        [XmlElement(ElementName = "TempSpec")]
        public TempSpec TempSpec { get; set; }

        /// <summary>
        /// Gets or sets the selected person involued list.
        /// </summary>
        /// <value>
        /// The selected person involued list.
        /// </value>
        [XmlElement(ElementName = "SelectedPersonInvoluedList")]
        public SelectedPersonInvoluedList SelectedPersonInvoluedList { get; set; }

        /// <summary>
        /// Gets or sets the defendant values.
        /// </summary>
        /// <value>
        /// The defendant values.
        /// </value>
        [XmlElement(ElementName = "DefendantValues")]
        public string DefendantValues { get; set; }

        /// <summary>
        /// Gets or sets the claimant values.
        /// </summary>
        /// <value>
        /// The claimant values.
        /// </value>
        [XmlElement(ElementName = "ClaimantValues")]
        public string ClaimantValues { get; set; }

        /// <summary>
        /// Gets or sets the expert witness values.
        /// </summary>
        /// <value>
        /// The expert witness values.
        /// </value>
        [XmlElement(ElementName = "ExpertWitnessValues")]
        public string ExpertWitnessValues { get; set; }

        /// <summary>
        /// Gets or sets the person involved values.
        /// </summary>
        /// <value>
        /// The person involved values.
        /// </value>
        [XmlElement(ElementName = "PersonInvolvedValues")]
        public string PersonInvolvedValues { get; set; }

        /// <summary>
        /// Gets or sets the adjuster value.
        /// </summary>
        /// <value>
        /// The adjuster value.
        /// </value>
        [XmlElement(ElementName = "AdjusterValue")]
        public string AdjusterValue { get; set; }

        /// <summary>
        /// Gets or sets the case manager value.
        /// </summary>
        /// <value>
        /// The case manager value.
        /// </value>
        [XmlElement(ElementName = "CaseManagerValue")]
        public string CaseManagerValue { get; set; }

        /// <summary>
        /// Gets or sets the createpdf.
        /// </summary>
        /// <value>
        /// The createpdf.
        /// </value>
        [XmlElement(ElementName = "createpdf")]
        public string Createpdf { get; set; }

        /// <summary>
        /// Gets or sets the name of the printer.
        /// </summary>
        /// <value>
        /// The name of the printer.
        /// </value>
        [XmlElement(ElementName = "PrinterName")]
        public string PrinterName { get; set; }

        /// <summary>
        /// Gets or sets the paper bin.
        /// </summary>
        /// <value>
        /// The paper bin.
        /// </value>
        [XmlElement(ElementName = "PaperBinInt")]
        public int PaperBin { get; set; }

        /// <summary>
        /// Gets or sets the paper bin string.
        /// </summary>
        /// <value>
        /// The paper bin string.
        /// </value>
        [XmlElement(ElementName = "PaperBin")]
        public string PaperBinString { get; set; }

        /// <summary>
        /// Gets or sets the mail merge template.
        /// </summary>
        /// <value>
        /// The mail merge template.
        /// </value>
        [XmlElement(ElementName = "MailMergeTemplate")]
        public string MailMergeTemplate { get; set; }

        /// <summary>
        /// Gets or sets the claimant list.
        /// </summary>
        /// <value>
        /// The claimant list.
        /// </value>
        [XmlElement(ElementName = "ClaimantList")]
        public ClaimantList ClaimantList { get; set; }

        /// <summary>
        /// Gets or sets the expert witness list.
        /// </summary>
        /// <value>
        /// The expert witness list.
        /// </value>
        [XmlElement(ElementName = "ExpertWitnessList")]
        public ExpertWitnessList ExpertWitnessList { get; set; }

        /// <summary>
        /// Gets or sets the defendant list.
        /// </summary>
        /// <value>
        /// The defendant list.
        /// </value>
        [XmlElement(ElementName = "DefendantList")]
        public DefendantList DefendantList { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        [XmlText]
        public string Text { get; set; }
    }
}
