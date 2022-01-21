// <copyright company="CSC" file="CodeLookUpModel.cs">
// Copyright © 2017, CSC
// [Copyright]
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;

    /// <summary>
    /// Model for holding the LOB List Values.
    /// </summary>
    public class CodeLookUpModel
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the parent desc.
        /// </summary>
        public string ParentDesc { get; set; }

        /// <summary>
        /// Gets or sets the short code.
        /// </summary>
        public string ShortCode { get; set; }

        /// <summary>
        /// Gets or sets the Desc.
        /// </summary>
        public string Desc { get; set; }
    }
}