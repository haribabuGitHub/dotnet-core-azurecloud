// <copyright file="SupplementalsResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Models.Supplements
{
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Text.Json.Serialization;
    using System.Xml.Serialization;

    /// <summary>
    /// MsgStatus.
    /// </summary>
    [XmlRoot(ElementName = "MsgStatus")]
    public class MsgStatus
    {
        /// <summary>
        /// Gets or sets MsgStatusCd.
        /// </summary>
        [XmlElement(ElementName = "MsgStatusCd")]
        public string MsgStatusCd { get; set; }
    }

    /// <summary>
    /// Document.
    /// </summary>
    [XmlRoot(ElementName = "Document")]
    public class Document
    {
        /// <summary>
        /// Gets or sets SupplementalList.
        /// </summary>
        [XmlElement(ElementName = "SupplementalList")]
        public SupplementalList SupplementalList { get; set; }
    }

    /// <summary>
    /// SupplementalsResponse.
    /// </summary>
    [XmlRoot(ElementName = "ResultMessage")]
    public class SupplementalsResponse
    {
        [XmlElement(ElementName = "MsgStatus")]
        public MsgStatus MsgStatus { get; set; }
        [XmlElement(ElementName = "Document")]
        public Document Document { get; set; }
    }

    /// <summary>
    /// Listhead.
    /// </summary>
    [XmlRoot(ElementName = "listhead")]
    public class Listhead
    {
        /// <summary>
        /// Gets or sets UserTableName.
        /// </summary>
        [XmlElement(ElementName = "UserTableName")]
        public string UserTableName { get; set; }

        /// <summary>
        /// Gets or sets SysTableName.
        /// </summary>
        [XmlElement(ElementName = "SysTableName")]
        public string SysTableName { get; set; }

        /// <summary>
        /// Gets or sets RowId.
        /// </summary>
        [XmlElement(ElementName = "RowId")]
        public string RowId { get; set; }
    }

    /// <summary>
    /// Listrow.
    /// </summary>
    [XmlRoot(ElementName = "listrow")]
    public class Listrow
    {
        /// <summary>
        /// Gets or sets UserTableName.
        /// </summary>
        [XmlElement(ElementName = "UserTableName")]
        public string UserTableName { get; set; }

        /// <summary>
        /// Gets or sets SysTableName.
        /// </summary>
        [XmlElement(ElementName = "SysTableName")]
        public string SysTableName { get; set; }

        /// <summary>
        /// Gets or sets RowId.
        /// </summary>
        [XmlElement(ElementName = "RowId")]
        public string RowId { get; set; }
    }

    /// <summary>
    /// SupplementalList.
    /// </summary>
    [XmlRoot(ElementName = "SupplementalList")]
    public class SupplementalList
    {
        /// <summary>
        /// Gets or sets Listhead.
        /// </summary>
        [XmlElement(ElementName = "listhead")]
        public Listhead Listhead { get; set; }

        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        [XmlElement(ElementName = "listrow")]
        public List<Listrow> Listrow { get; set; }

        /// <summary>
        /// Gets or sets IsSystemTable.
        /// </summary>
        [XmlElement(ElementName = "IsSystemTable")]
        public string IsSystemTable { get; set; }
    }

    /// <summary>
    /// AdminTrackingList.
    /// </summary>
    [XmlRoot(ElementName = "AdminTrackingList")]
    public class AdminTrackingList
    {
        /// <summary>
        /// Gets or sets Listhead.
        /// </summary>
        [XmlElement(ElementName = "listhead")]
        public Listhead Listhead { get; set; }

        /// <summary>
        /// Gets or sets IsSystemTable.
        /// </summary>
        [XmlElement(ElementName = "IsSystemTable")]
        public string IsSystemTable { get; set; }

        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        [XmlElement(ElementName = "listrow")]
        public List<Listrow> Listrow { get; set; }
    }

    /// <summary>
    /// JurisdictionalList.
    /// </summary>
    [XmlRoot(ElementName = "JurisdictionalList")]
    public class JurisdictionalList
    {
        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        [XmlElement(ElementName = "listhead")]
        public Listhead Listhead { get; set; }

        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        [XmlElement(ElementName = "IsSystemTable")]
        public string IsSystemTable { get; set; }

        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        [XmlElement(ElementName = "listrow")]
        public List<Listrow> Listrow { get; set; }
    }

    /// <summary>
    /// SupplementalListResponse.
    /// </summary>
    public class SupplementalListResponse
    {
        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        public Listhead Listhead { get; set; }

        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        [JsonProperty("_embedded")]
        public ListSuppRow Listrow { get; set; }

        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        [XmlElement(ElementName = "IsSystemTable")]
        public string IsSystemTable { get; set; }
    }

    /// <summary>
    /// ListSuppRow.
    /// </summary>
    public class ListSuppRow
    {
        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        public List<Listrow> Listrow { get; set; }
    }
}
