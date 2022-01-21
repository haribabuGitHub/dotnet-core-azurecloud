// <copyright company="CSC" file="SupplementalInfo.cs">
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
    /// Contains the Supplemental Information.
    /// </summary>
    public class SupplementalInfo
    {
        /// <summary>
        /// Gets or sets the Supplemental Table.
        /// </summary>
        public string SuppTable { get; set; }

        /// <summary>
        /// Gets or sets the supplemental Map view.
        /// </summary>
        public List<SupplementalTables> SuppMapView { get; set; }

        /// <summary>
        /// Gets or sets the Supplemental View Fields.
        /// </summary>
        public List<SupplementalFields> SuppViewFields { get; set; }

        /// <summary>
        /// Gets or sets the supplemental Mapping.
        /// </summary>
        public List<SupplementalMapping> SuppMapping { get; set; }
    }
}