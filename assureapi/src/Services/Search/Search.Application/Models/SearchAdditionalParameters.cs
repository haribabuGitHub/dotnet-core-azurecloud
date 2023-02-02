// <copyright file="SearchAdditionalParameters.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Search.Application.Models
{
    /// <summary>
    /// Class to support the addition parameters.
    /// </summary>
    public class SearchAdditionalParameters
    {
        /// <summary>
        /// Gets or sets the total count.
        /// </summary>
        /// <value>
        /// The total count.
        /// </value>
        public string TotalCount { get; set; }

        /// <summary>
        /// Gets or sets the search cat.
        /// </summary>
        /// <value>
        /// The search cat.
        /// </value>
        public string SearchCat { get; set; }

        /// <summary>
        /// Gets or sets the total pages.
        /// </summary>
        /// <value>
        /// The total pages.
        /// </value>
        public string TotalPages { get; set; }

        /// <summary>
        /// Gets or sets the row start.
        /// </summary>
        /// <value>
        /// The row start.
        /// </value>
        public string RowStart { get; set; }

        /// <summary>
        /// Gets or sets the size of the page.
        /// </summary>
        /// <value>
        /// The size of the page.
        /// </value>
        public string PageSize { get; set; }

        /// <summary>
        /// Gets or sets the reference.
        /// </summary>
        /// <value>
        /// The reference.
        /// </value>
        public string Sysex { get; set; }

        /// <summary>
        /// Gets or sets the use entity role.
        /// </summary>
        /// <value>
        /// The use entity role.
        /// </value>
        public string UseEntityRole { get; set; }

        /// <summary>
        /// Gets or sets the row end.
        /// </summary>
        /// <value>
        /// The row end.
        /// </value>
        public string RowEnd { get; set; }

        /// <summary>
        /// Gets or sets the admin table.
        /// </summary>
        /// <value>
        /// The admin table.
        /// </value>
        public string AdmTable { get; set; }

        /// <summary>
        /// Gets or sets the entity table identifier.
        /// </summary>
        /// <value>
        /// The entity table identifier.
        /// </value>
        public string EntityTableId { get; set; }

        /// <summary>
        /// Gets or sets the page no.
        /// </summary>
        /// <value>
        /// The page no.
        /// </value>
        public string PageNo { get; set; }

        /// <summary>
        /// Gets or sets the grid identifier.
        /// </summary>
        /// <value>
        /// The grid identifier.
        /// </value>
        public string GridID { get; set; }

        /// <summary>
        /// Gets or sets the export to excel.
        /// </summary>
        /// <value>
        /// The export to excel.
        /// </value>
        public string ExportToExcel { get; set; }

        /// <summary>
        /// Gets or sets search dispalay column.
        /// </summary>
        public string DisplayColumn { get; set; }
    }
}
