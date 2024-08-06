using System.Collections.Generic;

namespace Claims.ExtractTool.Models
{
    public class Mapping
    {
        public string Description { get; set; }
        public string Identifier { get; set; }
        public bool ApplyHeadingProfile { get; set; }
        public string ExportType { get; set; }
        public List<ExportDetails> ExportDetails { get; set; }
        public bool DisplayColumnHeads { get; set; }
        public string SearchCategory { get; set; }
        public string SearchName { get; set; }
        public bool DataManipulatiOnRuleEngine { get; set; }
        public bool PostExtractRuleEngine { get; set; }
        public bool PreExtractRuleEngine { get; set; }
        public bool UpdateSearchCriteriaRuleEngine { get; set; }
		public InHouseValidationDetails InHouseValidation { get; set; }
        public ExtractPatternDetails ExtractPattern { get; set; }
        public List<ExtractRecord> ExtractRecordsDetails { get; set; }

        /// <summary>
        /// Obsolete. Do Not Use. Instead use ExtractRecordsDetails property.
        /// </summary>        
        public List<SearchField> SearchFields { get; set; }
        public List<DisplayField> DisplayFields { get; set; }
        public List<HeaderRecords> HeaderRecords { get; set; }
        public List<TrailerRecords> TrailerRecords { get; set; }
        public List<HeaderTrailerFields> TrailerFields { get; set; }
        public List<HeaderTrailerFields> HeaderFields { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether gets or sets the Ignore DynamiSearch SsnMask.
        /// </summary>
        /// <value>
        /// The Ignore DynamiSearch SsnMask.
        /// </value>
        public bool IgnoreDynamiSearchSsnMask { get; set; }
       
        /// <summary>
        /// Gets or sets a value indicating whether gets or sets the Donot FormatDate.
        /// </summary>
        /// <value>
        /// The Donot FormatDate.
        /// </value>
        public bool DoNotFormatCurrencyAmount { get; set; }

        /// <summary>
        ///  Gets or sets a value indicating whether gets or sets the Include Deleted Entities.
        /// </summary>
        /// <value>    
        /// The Include deleted Entities.
        /// </value>
        public bool IncludeDeletedEntities { get; set; }
        /// <summary>
        /// Gets or sets a value for SortColumns.
        /// </summary>
        /// <value>
        /// The SortColumns.
        /// </value>
        public string SortColumns { get; set; }
        public string GroupBy { get; set; }
        public bool DisplayTrailerRecord { get; set; }

        public bool DisplayHeaderRecord { get; set; }
        public string JoinCharactor { get; set; }
        public string HeadingJoinCharactor { get; set; }
        public bool IsGroupHeader { get; set; }
        public string ApiLink { get; set; }
        public string ExportFileName { get; set; }
        public List<string> PrimaryFields { get; set; } = new List<string>();
        public ExportToolDiaryDetails ExportToolDiaryDetails { get; set; } = new ExportToolDiaryDetails();
    }
}
