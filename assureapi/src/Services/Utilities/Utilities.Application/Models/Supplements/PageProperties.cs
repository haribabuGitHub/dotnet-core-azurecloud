// <copyright file="SupplementalsDataFieldsResponse.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using Claims.Models;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    public class PageProperties
    {
        /// <summary>
        ///  Gets or Sets RowId.
        /// </summary>
        public string RowId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or Sets DeleteFlag.
        /// </summary>
        public bool DeleteFlag { get; set; }

        /// <summary>
        /// Gets or Sets UserPrompt.
        /// </summary>
        public string UserPrompt { get; set; }

        /// <summary>
        /// Gets or Sets SysFieldName.
        /// </summary>
        public string SysFieldName { get; set; }

        /// <summary>
        /// Gets or sets RequiredFlag.
        /// </summary>
        public bool RequiredFlag { get; set; }

        /// <summary>
        /// Gets or sets FASReportableflag.
        /// </summary>
        public string FASReportableflag { get; set; }

        /// <summary>
        /// Gets or Sets HdnHistTrack.
        /// </summary>
        public string HdnHistTrack { get; set; }

        /// <summary>
        /// Gets or Sets HdnDttmLastUpdtd.
        /// </summary>
        public string HdnDttmLastUpdtd { get; set; }

        /// <summary>
        /// Gets or Sets ChkBoxSearchable.
        /// </summary>
        public bool ChkBoxSearchable { get; set; }

        /// <summary>
        /// Gets or Sets LookupFlag.
        /// </summary>
        public bool LookupFlag { get; set; }

        /// <summary>
        /// Gets or Sets RBFreeform.
        /// </summary>
        public string RBFreeform { get; set; }

        /// <summary>
        /// Gets or Sets IsPattern.
        /// </summary>
        public string IsPattern { get; set; }

        /// <summary>
        /// Gets or Sets IsFreeform.
        /// </summary>
        public bool IsFreeform { get; set; }

        /// <summary>
        /// Gets or Sets Patterned.
        /// </summary>
        public string Patterned { get; set; }

        /// <summary>
        /// Gets or Sets FieldSize.
        /// </summary>
        public string FieldSize { get; set; }

        /// <summary>
        /// Gets or Sets FieldTypeText.
        /// </summary>
        public string FieldTypeText { get; set; }


        public string SelectedCodeFileId { get; set; }
        /// <summary>
        /// Gets or Sets GrpAssoFlag.
        /// </summary>
        public string GrpAssoFlag { get; set; }

        /// <summary>
        /// Gets or Sets GAListHidden.
        /// </summary>
        public string GAListHidden { get; set; }

        /// <summary>
        /// Gets or Sets ListType.
        /// </summary>
        public string ListType { get; set; }

        /// <summary>
        /// Gets or Sets AssoField.
        /// </summary>
        public string AssoField { get; set; }

        /// <summary>
        /// Gets or Sets Columns.
        /// </summary>
        public string Columns { get; set; }

        /// <summary>
        /// Gets or Sets ColCount.
        /// </summary>
        public string ColCount { get; set; }

        /// <summary>
        /// Gets or Sets SuppTblName.
        /// </summary>
        public string SuppTblName { get; set; }

        /// <summary>
        /// Gets or Sets HelpContext.
        /// </summary>
        public string HelpContext { get; set; }

        /// <summary>
        /// Gets or Sets HdnGridXml.
        /// </summary>
        public string HdnGridXml { get; set; }

        /// <summary>
        /// Gets or Sets HdnColName.
        /// </summary>
        public string HdnColName { get; set; }

        /// <summary>
        /// Gets or Sets HdnColCnt.
        /// </summary>
        public string HdnColCnt { get; set; }

        /// <summary>
        /// Gets or Sets MultiSelectValue.
        /// </summary>
        public string MultiSelectValue { get; set; }

        /// <summary>
        /// Gets or Sets MultiSelect.
        /// </summary>
        public bool MultiSelect { get; set; }

        /// <summary>
        /// Gets or Sets DdUsersGroupsSelectedValue.
        /// </summary>
        public string DdUsersGroupsSelectedValue { get; set; }

        /// <summary>
        /// Gets or Sets  ChkHtmlTextConfig.
        /// </summary>
        public bool ChkHtmlTextConfig { get; set; }

        /// <summary>
        /// Gets or Sets ChkhtmltextconfigValue.
        /// </summary>
        public string ChkhtmltextconfigValue { get; set; }

        /// <summary>
        /// Gets or sets DisplayLOBValue.
        /// </summary>
        public string DisplayLOBValue { get; set; }

        /// <summary>
        /// Gets or Sets GAListbtn.
        /// </summary>
        public bool GAListbtn { get; set; }

        /// <summary>
        /// Gets or Sets OrgControls.
        /// </summary>
        public bool OrgControls { get; set; }

        /// <summary>
        /// Gets or Sets EntLookup.
        /// </summary>
        public bool EntLookup { get; set; }

        /// <summary>
        /// Gets or Sets MultiCodeLookup1.
        /// </summary>
        public string MultiCodeLookup1 { get; set; }

        /// <summary>
        /// Gets or Sets GAEntLookup.
        /// </summary>
        public string GAEntLookup { get; set; }

        /// <summary>
        /// Gets or Sets STable.
        /// </summary>
        public string STable { get; set; }

        /// <summary>
        /// Gets or Sets GAList.
        /// </summary>
        public List<ListItem> GAList { get; set; }

        /// <summary>
        /// Gets or Sets MultiCodeLookup.
        /// </summary>
        public List<ListItem> MultiCodeLookup { get; set; }

        public List<Codes> MultiCodeLookupValues { get; set; }

    }
}
