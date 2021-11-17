// <copyright file="PagingOptions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.NcciStates
{
    public class PagingOptions
    {
        /// <summary>
        /// Gets or sets the PageSize.
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Gets or sets the PageNumber.
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// Gets or sets the SortExpression.
        /// </summary>
        public string SortExpression { get; set; }

        /// <summary>
        /// Gets or sets the LookupSearchFilter.
        /// </summary>
        public string LookupSearchFilter { get; set; }
    }
}
