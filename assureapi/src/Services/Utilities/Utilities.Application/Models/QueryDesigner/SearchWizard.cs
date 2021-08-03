// <copyright file="SearchWizard.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using ListItem = Application.Models.Supplements.ListItem;

    /// <summary>
    /// The SearchWizard Class.
    /// </summary>
    [XmlRoot(ElementName = "SearchWizard")]
    public class SearchWizard : ViewModel
    {

        /// <summary>
        /// Gets or sets View.
        /// </summary>
        [XmlElement(ElementName = "ViewID")]
        public int ViewID { get; set; }

        /// <summary>
        /// Gets or sets Search name.
        /// </summary>
        [XmlElement(ElementName = "SearchName")]
        public string SearchName { get; set; }

        /// <summary>
        /// Gets or sets Search Description.
        /// </summary>
        [XmlElement(ElementName = "SearchDesc")]
        public string SearchDesc { get; set; }

        /// <summary>
        /// Gets or sets default checkbox value.
        /// </summary>
        [XmlElement(ElementName = "DefaultChkboxValue")]
        public string DefaultChkboxValue { get; set; }

        /// <summary>
        /// Gets or sets default checkbox value.
        /// </summary>
        [XmlElement(ElementName = "ChkDynamicSearch")]
        public string ChkDynamicSearch { get; set; }

        /// <summary>
        /// Gets or sets AdmTable list.
        /// </summary>
        [XmlElement(ElementName = "AdmTable")]
        public AdmTable AdmTable { get; set; }

        /// <summary>
        /// Gets or sets AdmTableSelectedId.
        /// </summary>
        [XmlElement(ElementName = "AdmTableSelectedId")]
        public string AdmTableSelectedId { get; set; }

        /// <summary>
        /// Gets or sets label Value.
        /// </summary>
        [XmlElement(ElementName = "Label3")]
        public string Label3 { get; set; }

        /// <summary>
        /// Gets or sets Search type list.
        /// </summary>
        [XmlElement(ElementName = "SearchType")]
        public SearchType SearchType { get; set; }

        /// <summary>
        /// Gets or sets  SelectedSearchTypeId.
        /// </summary>
        [XmlElement(ElementName = "SelectedSearchTypeId")]
        public string SelectedSearchTypeId { get; set; }

        /// <summary>
        /// Gets or sets original type.
        /// </summary>
        [XmlElement(ElementName = "OriginalType")]
        public string OriginalType { get; set; }

        /// <summary>
        /// Gets or sets label text.
        /// </summary>
        [XmlElement(ElementName = "Label2")]
        public string Label2 { get; set; }

        /// <summary>
        /// Gets or sets  display.
        /// </summary>
        [XmlElement(ElementName = "ChkDisplay")]
        public string ChkDisplay { get; set; }

        /// <summary>
        /// Gets or sets fields available for search.
        /// </summary>
        [XmlElement(ElementName = "FldsAvlSrch")]
        public FldsAvlSrch FldsAvlSrch { get; set; }

        /// <summary>
        /// Gets or sets fields available to display.
        /// </summary>
        [XmlElement(ElementName = "FldsAvlDisp")]
        public FldsAvlDisp FldsAvlDisp { get; set; }

        /// <summary>
        /// Gets or sets fields to search.
        /// </summary>
        [XmlElement(ElementName = "FldsToSrch")]
        public FldsToSrch FldsToSrch { get; set; }

        /// <summary>
        /// Gets or sets fields search list.
        /// </summary>
        [XmlElement(ElementName = "SrchList")]
        public string SrchList { get; set; }

        /// <summary>
        /// Gets or sets fields to display.
        /// </summary>
        [XmlElement(ElementName = "FldsToDisp")]
        public FldsToDisp FldsToDisp { get; set; }

        /// <summary>
        /// Gets or sets display list.
        /// </summary>
        [XmlElement(ElementName = "DispList")]
        public string DispList { get; set; }

        /// <summary>
        /// Gets or sets all user selected.
        /// </summary>
        [XmlElement(ElementName = "AllUsersSelected")]
        public string AllUsersSelected { get; set; }

        /// <summary>
        /// Gets or sets all users.
        /// </summary>
        [XmlElement(ElementName = "AllUsers")]
        public string AllUsers { get; set; }

        /// <summary>
        /// Gets or sets selected users.
        /// </summary>
        [XmlElement(ElementName = "SelectUsersSelected")]
        public string SelectUsersSelected { get; set; }

        /// <summary>
        /// Gets or sets fields users.
        /// </summary>
        [XmlElement(ElementName = "Users")]
        public Users Users { get; set; }

        /// <summary>
        /// Gets or sets fields groups.
        /// </summary>
        [XmlElement(ElementName = "Groups")]
        public Groups Groups { get; set; }

        /// <summary>
        /// Gets or sets UsersPermitted.
        /// </summary>
        [XmlElement(ElementName = "UsersPermitted")]
        public UsersPermitted UsersPermitted { get; set; }

        /// <summary>
        /// Gets or sets GroupsPermitted. 
        /// </summary>
        [XmlElement(ElementName = "GroupsPermitted")]
        public GroupsPermitted GroupsPermitted { get; set; }

        /// <summary>
        /// Gets or sets user/group list.
        /// </summary>
        [XmlElement(ElementName = "UserGroupList")]
        public string UserGroupList { get; set; }

        /// <summary>
        /// Gets or sets Step2FirstAccess.
        /// </summary>
        [XmlElement(ElementName = "Step2FirstAccess")]
        public string Step2FirstAccess { get; set; }

        /// <summary>
        /// Gets or sets Step3FirstAccess.
        /// </summary>
        [XmlElement(ElementName = "Step3FirstAccess")]
        public string Step3FirstAccess { get; set; }

        /// <summary>
        /// Gets or sets Step4FirstAccess.
        /// </summary>
        [XmlElement(ElementName = "Step4FirstAccess")]
        public string Step4FirstAccess { get; set; }

        /// <summary>
        /// Gets or sets Step5FirstAccess.
        /// </summary>
        [XmlElement(ElementName = "Step5FirstAccess")]
        public string Step5FirstAccess { get; set; }

        /// <summary>
        /// Gets or sets languageId.
        /// </summary>
        [XmlElement(ElementName = "LangId")]
        public int LangId { get; set; }

        /// <summary>
        /// Gets or sets Page id.
        /// </summary>
        [XmlElement(ElementName = "PageId")]
        public int PageId { get; set; }

        /// <summary>
        /// Gets or sets usergroup list.
        /// </summary>
        public List<ListItem> UserGroupsList { get; set; }

        /// <summary>
        /// Gets or sets Field type list.
        /// </summary>
        public List<ListItem> FieldType { get; set; }

        /// <summary>
        /// Gets or sets the UserLevel List.
        /// </summary>
        /// <value>
        /// The UserLevel List.
        /// </value>
        [XmlIgnore]
        public List<IDictionary<string, object>> UserLevelList { get; set; }

        /// <summary>
        /// Gets or sets the ControlType List.
        /// </summary>
        /// <value>
        /// The ControlType List.
        /// </value>
        [XmlIgnore]
        public List<IDictionary<string, object>> ControlTypeList { get; set; }
    }
}
