// <copyright company="CSC" file="SupplementalTables.cs">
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
    /// Contains the Supplemental Tables.
    /// </summary>
    public class SupplementalTables
    {
        /// <summary>
        /// Gets or sets the Table Identifier.
        /// </summary>
        public int TableId { get; set; }

        /// <summary>
        /// Gets or sets the System Table Name.
        /// </summary>
        public string SystemTableName { get; set; }
    }
}