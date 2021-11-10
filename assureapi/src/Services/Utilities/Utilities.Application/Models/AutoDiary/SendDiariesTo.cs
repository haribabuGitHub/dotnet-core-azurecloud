// <copyright file="SendDiariesTo.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Xml.Serialization;

    /// <summary>
    /// The SendDiariesTo Class.
    /// </summary>
    [XmlRoot(ElementName = "SendDiariesTo")]
    public class SendDiariesTo
    {
        /// <summary>
        /// Gets or sets User created.
        /// </summary>
        [XmlElement(ElementName = "UserCreated")]
        public string UserCreated { get; set; }

        /// <summary>
        /// Gets or sets User Modified.
        /// </summary>
        [XmlElement(ElementName = "UserModified")]
        public string UserModified { get; set; }

        /// <summary>
        /// Gets or sets Ajuster Assigned.
        /// </summary>
        [XmlElement(ElementName = "AdjAssig")]
        public string AdjAssig { get; set; }

        /// <summary>
        /// Gets or sets AdjAssigSupervisor.
        /// </summary>
        [XmlElement(ElementName = "AdjAssigSupervisor")]
        public string AdjAssigSupervisor { get; set; }

        /// <summary>
        /// Gets or sets EventSuppUser.
        /// </summary>
        [XmlElement(ElementName = "EventSuppUser")]
        public int EventSuppUser { get; set; }

        /// <summary>
        /// Gets or sets SuppField.
        /// </summary>
        [XmlElement(ElementName = "SuppField")]
        public SuppField SuppField { get; set; }

        /// <summary>
        /// Gets or sets Sendusers.
        /// </summary>
        [XmlElement(ElementName = "SendUsers")]
        public SendUsers SendUsers { get; set; }

        /// <summary>
        /// Gets or sets SendUserId List.
        /// </summary>
        [XmlElement(ElementName = "SendUsersIdList")]
        public string SendUsersIdList { get; set; }

        /// <summary>
        /// Gets or sets SendUser Name List.
        /// </summary>
        [XmlElement(ElementName = "SendUsersNameList")]
        public string SendUsersNameList { get; set; }

        /// <summary>
        /// Gets or sets SendGroupsIdList.
        /// </summary>
        [XmlElement(ElementName = "SendGroupsIdList")]
        public string SendGroupsIdList { get; set; }

        /// <summary>
        /// Gets or sets SendGroupsNameList.
        /// </summary>
        [XmlElement(ElementName = "SendGroupsNameList")]
        public string SendGroupsNameList { get; set; }

        /// <summary>
        /// Get or sets GroupsNotifiedIdList.
        /// </summary>
        [XmlElement(ElementName = "GroupsNotifiedIdList")]
        public string GroupsNotifiedIdList { get; set; }

        /// <summary>
        /// Get or sets GroupsNotified Name List.
        /// </summary>
        [XmlElement(ElementName = "GroupsNotifiedNameList")]
        public string GroupsNotifiedNameList { get; set; }

        /// <summary>
        /// Get or sets GroupsRoutedIdList.
        /// </summary>
        [XmlElement(ElementName = "GroupsRoutedIdList")]
        public string GroupsRoutedIdList { get; set; }

        /// <summary>
        /// get or sets GroupsNotified Name List.
        /// </summary>
        [XmlElement(ElementName = "GroupsRoutedNameList")]
        public string GroupsRoutedNameList { get; set; }

        /// <summary>
        /// Get or sets Flag.
        /// </summary>
        [XmlElement(ElementName = "Flag")]
        public string Flag { get; set; }
    }



}
