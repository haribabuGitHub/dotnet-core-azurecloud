// <copyright file="SuppmentalsFieldsInput.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using System.Collections.Generic;

    /// <summary>
    /// SuppmentalsFieldsInput.
    /// </summary>
    public class SuppmentalsFieldsInput
    {
        /// <summary>
        /// Gets or sets TableId.
        /// </summary>
        public string TableId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets DeleteFlag.
        /// </summary>
        public bool DeleteFlag { get; set; }

        /// <summary>
        /// Gets or sets UserPrompt.
        /// </summary>
        public string UserPrompt { get; set; }

        /// <summary>
        /// Gets or sets SysFieldName.
        /// </summary>
        public string SysFieldName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets Searchable.
        /// </summary>
        public bool Searchable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets MultiSelect.
        /// </summary>
        public bool MultiSelect { get; set; }

        /// <summary>
        /// Gets or sets MultiSelectValue.
        /// </summary>
        public string MultiSelectValue { get; set; }

        /// <summary>
        /// Gets or sets UsersGroups.
        /// </summary>
        public int UsersGroups { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets HtmlTextConfig.
        /// </summary>
        public bool HtmlTextConfig { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets Required.
        /// </summary>
        public bool Required { get; set; }

        /// <summary>
        /// Gets or sets RowId.
        /// </summary>
        public int RowId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets FASReporTable.
        /// </summary>
        public bool FASReporTable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets LookupFlag.
        /// </summary>
        public bool LookupFlag { set; get; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets FreeForm.
        /// </summary>
        public int FreeForm { get; set; }

        /// <summary>
        /// Gets or sets Pattern.
        /// </summary>
        public string Pattern { get; set; }

        /// <summary>
        /// Gets or sets FieldSize.
        /// </summary>
        public int FieldSize { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets Patterned.
        /// </summary>
        public string Patterned { get; set; }

        /// <summary>
        /// Gets or sets PatternedValue.
        /// </summary>
        public string PatternedValue { get; set; }

        /// <summary>
        /// Gets or sets BPatterned.
        /// </summary>
        public string PatternedText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets GrpAssoFlag.
        /// </summary>
        public bool GrpAssoFlag { set; get; }

        /// <summary>
        /// Gets or sets HelpContext.
        /// </summary>
        public string HelpContext { get; set; }

        /// <summary>
        /// Gets or sets ControlChanged.
        /// </summary>
        public string ControlChanged { get; set; }

        /// <summary>
        /// Gets or sets Columns.
        /// </summary>
        public string Columns { get; set; }

        /// <summary>
        /// Gets or sets ColCount.
        /// </summary>
        public string ColCount { get; set; }

        /// <summary>
        /// Gets or sets PatternValue.
        /// </summary>
        public string PatternValue { get; set; }

        /// <summary>
        /// Gets or sets DttmLastUpdtd.
        /// </summary>
        public string DttmLastUpdtd { get; set; }

        /// <summary>
        /// Gets or sets TableName.
        /// </summary>
        public string TableName { get; set; }

        /// <summary>
        /// Gets or sets TableName.
        /// </summary>
        public string FormName { get; set; }

        /// <summary>
        /// Gets or sets GridXml.
        /// </summary>
        public string GridXml { get; set; }

        /// <summary>
        /// Gets or sets HistTrack.
        /// </summary>
        public string HistTrack { get; set; }

        /// <summary>
        /// Gets or sets TableType.
        /// </summary>
        public string TableType { get; set; }

        /// <summary>
        /// Gets or sets CodeFile.
        /// </summary>
        public string CodeFile { get; set; }

        /// <summary>
        /// Gets or sets FieldTypeValue.
        /// </summary>
        public string FieldTypeValue { get; set; }

        /// <summary>
        /// Gets or sets GAListHidden.
        /// </summary>
        public string GAListHidden { get; set; }

        /// <summary>
        /// Gets or sets SourceFieldValue.
        /// </summary>
        public string SourceFieldValue { get; set; }

        /// <summary>
        /// Gets or sets AdminTablesValue.
        /// </summary>
        public string AdminTablesValue { get; set; }
        /// <summary>
        /// Gets or sets AdminTablesValue.
        /// </summary>
        public string AdminTablesDisplayValue { get; set; }

        /// <summary>
        /// Gets or sets LineOfBusinessSuppGridValue.
        /// </summary>
        public string LineOfBusinessSuppGridValue { get; set; }

        /// <summary>
        /// Gets or sets SourceField.
        /// </summary>
        public List<ListItem> SourceField { get; set; }

        /// <summary>
        /// Gets or sets FieldType.
        /// </summary>
        public List<ListItem> FieldType { get; set; }

        /// <summary>
        /// Gets or sets CodeFileId.
        /// </summary>
        public List<ListItem> CodeFileId { get; set; }

        /// <summary>
        /// Gets or sets CodeFileIdValue.
        /// </summary>
        public int CodeFileIdValue { get; set; }

        /// <summary>
        /// Gets or sets FASReportableflag.
        /// </summary>
        public bool FASReportableflag { get; set; }

        /// <summary>
        /// Gets or sets LineOfBusinessSuppGrid.
        /// </summary>
        public List<ListItem> LineOfBusinessSuppGrid { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether ChkBoxSearchable.
        /// </summary>
        public bool ChkBoxSearchable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether chkHtmlTextConfig.
        /// </summary>
        public bool ChkHtmlTextConfig { get; set; }
    }
}