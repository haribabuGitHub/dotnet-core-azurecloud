//-----------------------------------------------------------------------
// <copyright file="CustomizeUsers.cs" company="CSC">
//     Copyright (c) Computer Science Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace ClaimsCodesAPI.Models
{
    using Claims.Model;
    using LookUpAPI.Models;
    using System.Collections.Generic;

    /// <summary>
    /// LookupCodeList class.
    /// </summary>
    public class LookupCodeList
    {
        /// <summary>
        /// Gets or sets the Count.
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// Gets or sets the Total.
        /// </summary>
        public int Total { get; set; }


        /// <summary>
        /// The _links
        /// </summary>
        public List<PageNavigationLinks> _links { get; set; }

        /// <summary>
        /// The _embedded
        /// </summary>
        public CodesList _embedded { get; set; }

        /// <summary>
        /// Gets or sets the start.
        /// </summary>
        /// <value>
        /// The start.
        /// </value>
        public int start { get; set; }

        /// <summary>
        /// Gets or sets the Current Page Number.
        /// </summary>
        public int CurrentPageNumber { get; set; }

    }

    public class CodesList
    {
        public List<CodeType> Codes { get; set; }
    }

}