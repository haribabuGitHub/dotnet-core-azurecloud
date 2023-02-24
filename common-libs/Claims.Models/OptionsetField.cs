// <copyright file="OptionsetField.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.Models
{
    using System.Collections.Generic;
    
    /// <summary>
    /// Contains the Optionset Field
    /// </summary>
    public class OptionsetField
    {
        /// <summary>
        /// Gets or sets the Field Link
        /// </summary>
        public string FieldLink { get; set; }

        /// <summary>
        /// Gets or sets the FieldDescription
        /// </summary>
        public string FieldDescription { get; set; }

        /// <summary>
        /// Gets or sets the Key
        /// </summary>

        public string Key { get; set; }
        /// <summary>
        /// Gets or sets the Operation
        /// </summary>
        public string Operation { get; set; }
        /// <summary>
        /// Gets or sets the Start Date
        /// </summary>
        public string StartDate { get; set; }
        /// <summary>
        /// Gets or sets the End Date
        /// </summary>
        public string EndDate { get; set; }
        /// <summary>
        /// Gets or sets the Start Time
        /// </summary>
        public string StartTime { get; set; }
        /// <summary>
        /// Gets or sets the End Time
        /// </summary>
        public string EndTime { get; set; }
        /// <summary>
        ///Gets or sets the Short Code
        /// </summary>
        public string CodeList { get; set; }
        
        /// <summary>
        /// Gets or sets the Search Input Value
        /// </summary>
        public string SearchInputValue { get; set; }

        /// <summary>
        /// Gets or sets the code table.
        /// </summary>
        /// <value>
        /// The code table.
        /// </value>
        public string CodeTable { get; set; }
        /// <summary>
        /// Gets or sets the CodeId.
        /// </summary>
        /// <value>
        /// The code table.
        /// </value>
        public string CodeId { get; set; }

        /// <summary>
        /// Gets or sets the SearchInputValue.
        /// </summary>
        /// <value>
        /// The  SearchInputValue.
        /// </value>
        public List<CodeValue> CodeValues { get; set; }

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
        /// Gets or sets the SearchInputArray.
        /// </summary>
        /// <value>
        /// The  SearchInputArray.
        /// </value>
        public List<SearchInputValues> SearchInputArray { get; set; }

        public string Type { get; set; }

        public string Text { get; set; }
    }
}
