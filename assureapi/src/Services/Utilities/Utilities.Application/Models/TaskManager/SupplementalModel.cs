// <copyright company="CSC" file="SupplementalModel.cs">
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
    /// Gets the Supplemental Data.
    /// </summary>
    public class SupplementalModel
    {
        /// <summary>
        /// Gets or sets the System Field Name.
        /// </summary>
        public string SysField { get; set; }

        /// <summary>
        /// Gets or sets the Field ID.
        /// </summary>
        public int CodeFileId { get; set; }

        /// <summary>
        /// Gets or sets the System Table Name.
        /// </summary>
        public string SysTableName { get; set; }

        /// <summary>
        /// Gets or sets the Field Type.
        /// </summary>
        public int FieldType { get; set; }
    }
}