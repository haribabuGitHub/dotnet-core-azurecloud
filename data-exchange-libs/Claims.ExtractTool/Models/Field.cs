namespace Claims.ExtractTool.Models
{
    using System.Collections.Generic;
    using Claims.Models;

    /// <summary>
    /// This is a Class.
    /// </summary>
    public class Field
    {
        /// <summary>
        /// Gets or sets the CodeValues.
        /// </summary>
        public List<CodeValue> CodeValues { get; set; }

        /// <summary>
        /// Gets or sets the FieldLink.
        /// </summary>
        /// <value>
        /// The table.
        /// </value>
        public string FieldLink { get; set; }

        /// <summary>
        /// Gets or sets the FieldDescription.
        /// </summary>
        /// <value>
        /// The table.
        /// </value>
        public string FieldDescription { get; set; }

        /// <summary>
        /// Gets or sets the operation.
        /// </summary>
        /// <value>
        /// The operation.
        /// </value>
        public string Operation { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets the code table.
        /// </summary>
        /// <value>
        /// The code table.
        /// </value>
        public string CodeTable { get; set; }

        /// <summary>
        /// Gets or sets the table identifier.
        /// </summary>
        /// <value>
        /// The table identifier.
        /// </value>
        public string TableID { get; set; }

        /// <summary>
        /// Gets or sets the first name.
        /// </summary>
        /// <value>
        /// The first name.
        /// </value>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the mask.
        /// </summary>
        /// <value>
        /// The mask.
        /// </value>
        public string Mask { get; set; }

        /// <summary>
        /// Gets or sets the start currency.
        /// </summary>
        /// <value>
        /// The start currency.
        /// </value>
        public string StartCurrency { get; set; }

        /// <summary>
        /// Gets or sets the end currency.
        /// </summary>
        /// <value>
        /// The end currency.
        /// </value>
        public string EndCurrency { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public string StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public string EndDate { get; set; }

        /// <summary>
        /// Gets or sets the start time.
        /// </summary>
        /// <value>
        /// The start time.
        /// </value>
        public string StartTime { get; set; }

        /// <summary>
        /// Gets or sets the end time.
        /// </summary>
        /// <value>
        /// The end time.
        /// </value>
        public string EndTime { get; set; }

        /// <summary>
        /// Gets or sets the table value.
        /// </summary>
        /// <value>
        /// The table value.
        /// </value>
        public List<TableValue> TableValues { get; set; }
               
        /// <summary>
        /// Gets or sets the MultiSelect.
        /// </summary>
        /// <value>
        /// The  MultiSelect.
        /// </value>
        public string MultiSelect { get; set; }

        /// <summary>
        /// Gets or sets the SubTable.
        /// </summary>
        /// <value>
        /// The  SubTable.
        /// </value>
        public string SubTable { get; set; }

        /// <summary>
        /// Gets or sets the UserGroups.
        /// </summary>
        /// <value>
        /// The  UserGroups.
        /// </value>
        public string UserGroups { get; set; }
               
        /// <summary>
        /// Gets or sets the SearchInputValue.
        /// </summary>
        /// <value>
        /// The  SearchInputValue.
        /// </value>
        public string SearchInputValue { get; set; }

        /// <summary>
        /// Gets or sets the SearchInputArray.
        /// </summary>
        /// <value>
        /// The  SearchInputArray.
        /// </value>
        public List<SearchInputValues> SearchInputArray { get; set; }

        /// <summary>
        /// Gets or sets the IsCommaListRequired.
        /// </summary>
        /// <value>
        /// The  IsCommaListRequired.
        /// </value>
        public bool IsCommaListRequired { get; set; }

    }

}
