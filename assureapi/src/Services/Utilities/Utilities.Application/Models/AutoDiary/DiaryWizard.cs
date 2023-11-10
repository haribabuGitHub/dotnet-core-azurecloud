// <copyright file="DiaryWizard.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// The DiaryWizard Class.
    /// </summary>
    [Serializable]
    [XmlRoot(ElementName = "DiaryWizard")]
    public class DiaryWizard : ViewModel
    {
        /// <summary>
        /// Gets or sets DefId. 
        /// </summary>
        [XmlElement(ElementName = "DefId")]
        public int DefId { get; set; }

        /// <summary>
        /// Gets ors sets Diary template.
        /// </summary>
        [XmlElement(ElementName = "DiaryTemplate")]
        public DiaryTemplate DiaryTemplate { get; set; }

        /// <summary>
        /// Gets or sets Diary Name.
        /// </summary>
        [XmlElement(ElementName = "DiaryName")]
        public string DiaryName { get; set; }

        /// <summary>
        /// Gets or sets Diary Date.
        /// </summary>
        [XmlElement(ElementName = "DiaryDate")]
        public string DiaryDate { get; set; }

        /// <summary>
        /// Get or sets number of days.
        /// </summary>
        [XmlElement(ElementName = "NoOfDays")]
        public int NoOfDays { get; set; }

        /// <summary>
        /// Gets or sets Priority Level.
        /// </summary>
        [XmlElement(ElementName = "PriorityLevel")]
        public PriorityLevel PriorityLevel { get; set; }

        /// <summary>
        /// Gets or sets DefIndex.
        /// </summary>
        [XmlElement(ElementName = "DefIndex")]
        public int DefIndex { get; set; }

        /// <summary>
        /// Gets or sets Filters.
        /// </summary>
        [XmlElement(ElementName = "Filters")]
        public Filters Filters { get; set; }

        /// <summary>
        /// Gets or sets SendDiaries.
        /// </summary>
        [XmlElement(ElementName = "SendDiariesTo")]
        public SendDiariesTo SendDiariesTo { get; set; }

        /// <summary>
        /// Gets or sets EscalateHighestlevel.
        /// </summary>
        [XmlElement(ElementName = "Escalate_Highestlevel")]
        public int EscalateHighestlevel { get; set; }

        /// <summary>
        /// Gets or sets SecurityMgmtRelationship.
        /// </summary>
        [XmlElement(ElementName = "Security_Mgmt_Relationship")]
        public int SecurityMgmtRelationship { get; set; }

        /// <summary>
        /// Gets or sets UsersNotified.
        /// </summary>
        [XmlElement(ElementName = "UsersNotified")]
        public UsersNotified UsersNotified { get; set; }

        /// <summary>
        /// Gets or sets NotificationDays.
        /// </summary>
        [XmlElement(ElementName = "NotificationDays")]
        public string NotificationDays { get; set; }

        /// <summary>
        /// Gets or sets UsersRouted.
        /// </summary>
        [XmlElement(ElementName = "UsersRouted")]
        public UsersRouted UsersRouted { get; set; }

        /// <summary>
        /// Gets or sets Estimated Time.
        /// </summary>
        [XmlElement(ElementName = "EstTime")]
        public string EstTime { get; set; }

        /// <summary>
        /// Gets or sets Minimum Hours.
        /// </summary>
        [XmlElement(ElementName = "MinsHrs")]
        public string MinsHrs { get; set; }

        /// <summary>
        /// Gets or sets Time of association.
        /// </summary>
        [XmlElement(ElementName = "TimeAssoFlag")]
        public string TimeAssoFlag { get; set; }

        /// <summary>
        /// Get or sets ExportEmail.
        /// </summary>
        [XmlElement(ElementName = "ExportToEmailFlag")]
        public string ExportToEmailFlag { get; set; }

        /// <summary>
        /// Gets or sets Workactivity.
        /// </summary>
        [XmlElement(ElementName = "WorkActivity")]
        public WorkActivity WorkActivity { get; set; }

        /// <summary>
        /// Gets or sets Instruction.
        /// </summary>
        [XmlElement(ElementName = "Instruction")]
        public string Instruction { get; set; }

        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets PriorityLevelList.
        /// </summary>
        [XmlIgnore]
        public List<IDictionary<string, object>> PriorityLevelList { get; set; }

        /// <summary>
        /// Gets or sets EscalateHighestlevelList.
        /// </summary>
        [XmlIgnore]
        public List<IDictionary<string, object>> EscalateHighestlevelList { get; set; }

        /// <summary>
        /// Gets or sets NotifySecurityMgmtUserList.
        /// </summary>
        [XmlIgnore]
        public List<IDictionary<string, object>> NotifySecurityMgmtUserList { get; set; }

        /// <summary>
        /// Gets or sets MinsHrslList.
        /// </summary>
        [XmlIgnore]
        public List<IDictionary<string, object>> MinsHrslList { get; set; }

        /// <summary>
        /// Gets or sets IntervalList.
        /// </summary>
        [XmlIgnore]
        public List<IDictionary<string, object>> IntervalList { get; set; }

        /// <summary>
        /// Gets or sets AutoDiaryWorkActivityList.
        /// </summary>
        [XmlIgnore]
        public WorkActivities AutoDiaryWorkActivityList { get; set; }
        /// <summary>
        /// Gets or sets Recurringflag.
        /// </summary>
        [XmlElement(ElementName = "Recurringflag")]
        public bool RecurringDiary { get; set; }
    }



}
