// <copyright file="SupplementalsFieldsResponse.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Newtonsoft.Json;

    /// <summary>
    /// Required.
    /// </summary>
    [XmlRoot(ElementName = "Required")]
    public class Required
    {
        /// <summary>
        /// Gets or sets Type.
        /// </summary>
        [XmlAttribute(AttributeName = "type")]
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }

    /// <summary>
    /// LookUp.
    /// </summary>
    [XmlRoot(ElementName = "LookUp")]
    public class LookUp
    {
        /// <summary>
        /// Gets or sets Type.
        /// </summary>
        [XmlAttribute(AttributeName = "type")]
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }

    /// <summary>
    /// Delete.
    /// </summary>
    [XmlRoot(ElementName = "Delete")]
    public class Delete
    {
        /// <summary>
        /// Gets or sets Type.
        /// </summary>
        [XmlAttribute(AttributeName = "type")]
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }

    /// <summary>
    /// FASReportable.
    /// </summary>
    [XmlRoot(ElementName = "FASReportable")]
    public class FASReportable
    {
        /// <summary>
        /// Gets or sets Type.
        /// </summary>
        [XmlAttribute(AttributeName = "type")]
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }

    /// <summary>
    /// ListheadSupp.
    /// </summary>
    [XmlRoot(ElementName = "listhead")]
    public class ListheadSupp
    {
        /// <summary>
        /// Gets or sets DisplaySeq.
        /// </summary>
        [XmlElement(ElementName = "DisplaySeq")]
        public string DisplaySeq { get; set; }

        /// <summary>
        /// Gets or sets SysFieldName.
        /// </summary>
        [XmlElement(ElementName = "SysFieldName")]
        public string SysFieldName { get; set; }

        /// <summary>
        /// Gets or sets UserPrompt.
        /// </summary>
        [XmlElement(ElementName = "UserPrompt")]
        public string UserPrompt { get; set; }

        /// <summary>
        /// Gets or sets FieldType.
        /// </summary>
        [XmlElement(ElementName = "FieldType")]
        public string FieldType { get; set; }

        /// <summary>
        /// Gets or sets CodeFileId.
        /// </summary>
        [XmlElement(ElementName = "CodeFileId")]
        public string CodeFileId { get; set; }

        /// <summary>
        /// Gets or sets Size.
        /// </summary>
        [XmlElement(ElementName = "Size")]
        public string Size { get; set; }

        /// <summary>
        /// Gets or sets Required.
        /// </summary>
        [XmlElement(ElementName = "Required")]
        public Required Required { get; set; }

        /// <summary>
        /// Gets or sets LookUp.
        /// </summary>
        [XmlElement(ElementName = "LookUp")]
        public LookUp LookUp { get; set; }

        /// <summary>
        /// Gets or sets Delete.
        /// </summary>
        [XmlElement(ElementName = "Delete")]
        public Delete Delete { get; set; }

        /// <summary>
        /// Gets or sets FASReportable.
        /// </summary>
        [XmlElement(ElementName = "FASReportable")]
        public FASReportable FASReportable { get; set; }

        /// <summary>
        /// Gets or sets Pattern.
        /// </summary>
        [XmlElement(ElementName = "Pattern")]
        public string Pattern { get; set; }

        /// <summary>
        /// Gets or sets GrpAssoFlag.
        /// </summary>
        [XmlElement(ElementName = "GrpAssoFlag")]
        public string GrpAssoFlag { get; set; }

        /// <summary>
        /// Gets or sets AssoField.
        /// </summary>
        [XmlElement(ElementName = "AssoField")]
        public string AssoField { get; set; }

        /// <summary>
        /// Gets or sets GroupAssocs.
        /// </summary>
        [XmlElement(ElementName = "GroupAssocs")]
        public string GroupAssocs { get; set; }

        /// <summary>
        /// Gets or sets IsPattern.
        /// </summary>
        [XmlElement(ElementName = "IsPattern")]
        public string IsPattern { get; set; }

        /// <summary>
        /// Gets or sets SeqNo.
        /// </summary>
        [XmlElement(ElementName = "SeqNo")]
        public string SeqNo { get; set; }

        /// <summary>
        /// Gets or sets RowId.
        /// </summary>
        [XmlElement(ElementName = "RowId")]
        public string RowId { get; set; }

        /// <summary>
        /// Gets or sets IndexName.
        /// </summary>
        [XmlElement(ElementName = "IndexName")]
        public string IndexName { get; set; }

        /// <summary>
        /// Gets or sets IndexField.
        /// </summary>
        [XmlElement(ElementName = "IndexField")]
        public string IndexField { get; set; }

        /// <summary>
        /// Gets or sets Unique.
        /// </summary>
        [XmlElement(ElementName = "Unique")]
        public string Unique { get; set; }
    }

    /// <summary>
    /// FieldType.
    /// </summary>
    [XmlRoot(ElementName = "FieldType")]
    public class FieldType
    {
        /// <summary>
        /// Gets or sets Value.
        /// </summary>
        [XmlAttribute(AttributeName = "value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets Value.
        /// </summary>
        [XmlAttribute(AttributeName = "label")]
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }

    /// <summary>
    /// ListRow.
    /// </summary>
    [XmlRoot(ElementName = "listrow")]
    public class ListRow
    {
        /// <summary>
        /// Gets or sets DisplaySeq.
        /// </summary>
        [XmlElement(ElementName = "DisplaySeq")]
        public string DisplaySeq { get; set; }

        /// <summary>
        /// Gets or sets SysFieldName.
        /// </summary>
        [XmlElement(ElementName = "SysFieldName")]
        public string SysFieldName { get; set; }

        /// <summary>
        /// Gets or sets UserPrompt.
        /// </summary>
        [XmlElement(ElementName = "UserPrompt")]
        public string UserPrompt { get; set; }

        /// <summary>
        /// Gets or sets FieldType.
        /// </summary>
        [XmlElement(ElementName = "FieldType")]
        public FieldType FieldType { get; set; }

        /// <summary>
        /// Gets or sets FieldType.
        /// </summary>
        [XmlElement(ElementName = "SelectedfieldType")]
        public string SelectedfieldType { get; set; }


        /// <summary>
        /// Gets or sets FieldTypeid.
        /// </summary>
        [XmlElement(ElementName = "SelectedfieldId")]
        public string SelectedfieldId { get; set; }

        /// <summary>
        /// Gets or sets CodeFileId.
        /// </summary>
        [XmlElement(ElementName = "CodeFileId")]
        public string CodeFileId { get; set; }

        /// <summary>
        /// Gets or sets Size.
        /// </summary>
        [XmlElement(ElementName = "Size")]
        public string Size { get; set; }

        /// <summary>
        /// Gets or sets Required.
        /// </summary>
        [XmlElement(ElementName = "Required")]
        public string Required { get; set; }

        /// <summary>
        /// Gets or sets LookUp.
        /// </summary>
        [XmlElement(ElementName = "LookUp")]
        public string LookUp { get; set; }

        /// <summary>
        /// Gets or sets Delete.
        /// </summary>
        [XmlElement(ElementName = "Delete")]
        public string Delete { get; set; }

        /// <summary>
        /// Gets or sets FASReportable.
        /// </summary>
        [XmlElement(ElementName = "FASReportable")]
        public string FASReportable { get; set; }

        /// <summary>
        /// Gets or sets Pattern.
        /// </summary>
        [XmlElement(ElementName = "Pattern")]
        public string Pattern { get; set; }

        /// <summary>
        /// Gets or sets GrpAssoFlag.
        /// </summary>
        [XmlElement(ElementName = "GrpAssoFlag")]
        public string GrpAssoFlag { get; set; }

        /// <summary>
        /// Gets or sets AssoField.
        /// </summary>
        [XmlElement(ElementName = "AssoField")]
        public string AssoField { get; set; }

        /// <summary>
        /// Gets or sets GroupAssocs.
        /// </summary>
        [XmlElement(ElementName = "GroupAssocs")]
        public string GroupAssocs { get; set; }

        /// <summary>
        /// Gets or sets IsPattern.
        /// </summary>
        [XmlElement(ElementName = "IsPattern")]
        public string IsPattern { get; set; }

        /// <summary>
        /// Gets or sets SeqNo.
        /// </summary>
        [XmlElement(ElementName = "SeqNo")]
        public string SeqNo { get; set; }

        /// <summary>
        /// Gets or sets RowId.
        /// </summary>
        [XmlElement(ElementName = "RowId")]
        public string RowId { get; set; }

        /// <summary>
        /// Gets or sets IndexName.
        /// </summary>
        [XmlElement(ElementName = "IndexName")]
        public string IndexName { get; set; }

        /// <summary>
        /// Gets or sets IndexField.
        /// </summary>
        [XmlElement(ElementName = "IndexField")]
        public string IndexField { get; set; }

        /// <summary>
        /// Gets or sets Unique.
        /// </summary>
        [XmlElement(ElementName = "Unique")]
        public string Unique { get; set; }
    }

    /// <summary>
    /// FieldList.
    /// </summary>
    [XmlRoot(ElementName = "FieldList")]
    public class FieldList
    {
        /// <summary>
        /// Gets or sets Listhead.
        /// </summary>
        [XmlElement(ElementName = "listhead")]
        public ListheadSupp Listhead { get; set; }

        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        [XmlElement(ElementName = "listrow")]
        public List<ListRow> Listrow { get; set; }
    }

    /// <summary>
    /// IndexList.
    /// </summary>
    [XmlRoot(ElementName = "IndexList")]
    public class IndexList
    {
        /// <summary>
        /// Gets or sets Listhead.
        /// </summary>
        [XmlElement(ElementName = "listhead")]
        public ListheadSupp Listhead { get; set; }

        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        [XmlElement(ElementName = "listrow")]
        public List<ListRow> Listrow { get; set; }
    }

    /// <summary>
    /// SupplementalsFields.
    /// </summary>
    [XmlRoot(ElementName = "PassToWebService")]
    public class SupplementalsFields
    {
        /// <summary>
        /// Gets or sets SysTableName.
        /// </summary>
        [XmlElement(ElementName = "SysTableName")]
        public string SysTableName { get; set; }

        /// <summary>
        /// Gets or sets UserTableName.
        /// </summary>
        [XmlElement(ElementName = "UserTableName")]
        public string UserTableName { get; set; }

        /// <summary>
        /// Gets or sets TableType.
        /// </summary>
        [XmlElement(ElementName = "TableType")]
        public string TableType { get; set; }

        /// <summary>
        /// Gets or sets FieldList.
        /// </summary>
        [XmlElement(ElementName = "FieldList")]
        public FieldList FieldList { get; set; }

        /// <summary>
        /// Gets or sets IndexList.
        /// </summary>
        [XmlElement(ElementName = "IndexList")]
        public IndexList IndexList { get; set; }
    }

    /// <summary>
    /// SupplementalsFieldsResponse.
    /// </summary>
    public class SupplementalsFieldsResponse
    {
        /// <summary>
        /// Gets or sets SysTableName.
        /// </summary>
        [XmlElement(ElementName = "SysTableName")]
        public string SysTableName { get; set; }

        /// <summary>
        /// Gets or sets UserTableName.
        /// </summary>
        [XmlElement(ElementName = "UserTableName")]
        public string UserTableName { get; set; }

        /// <summary>
        /// Gets or sets TableType.
        /// </summary>
        [XmlElement(ElementName = "TableType")]
        public string TableType { get; set; }

        /// <summary>
        /// Gets or sets FieldList.
        /// </summary>
        [XmlElement(ElementName = "FieldList")]
        public FieldListResponse FieldList { get; set; }

        /// <summary>
        /// Gets or sets FieldList.
        /// </summary>
        [XmlElement(ElementName = "IndexList")]
        public IndexListResponse IndexList { get; set; }
    }

    /// <summary>
    /// FieldListResponse.
    /// </summary>
    public class FieldListResponse
    {
        /// <summary>
        /// Gets or sets Listhead.
        /// </summary>
        public ListheadSupp Listhead { get; set; }

        /// <summary>
        /// Gets or sets ListRow.
        /// </summary>
        [JsonProperty("_embedded")]
        public ListRowField ListRow { get; set; }
    }

    public class IndexListResponse
    {
        /// <summary>
        /// Gets or sets Listhead.
        /// </summary>
        public ListheadSupp Listhead { get; set; }

        /// <summary>
        /// Gets or sets ListRow.
        /// </summary>
        [JsonProperty("_embedded")]
        public ListRowField ListRow { get; set; }
    }
}
