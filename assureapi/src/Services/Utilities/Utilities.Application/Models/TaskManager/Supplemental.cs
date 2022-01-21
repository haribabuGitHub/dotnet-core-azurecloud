// <copyright company="CSC" file="Supplemental.cs">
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
    /// Gets the Supplemental Model and View.
    /// </summary>
    public class Supplemental
    {
        /// <summary>
        /// Gets or sets Supplemental View.
        /// </summary>
        public List<SupplementalView> View { get; set; }

        /// <summary>
        /// Gets or sets Supplemental View.
        /// </summary>
        public List<SupplementalView> ViewFmb { get; set; }

        /// <summary>
        /// Gets or sets the Data on Supplemental View.
        /// </summary>
        public List<SupplementalModel> ViewModel { get; set; }

        /// <summary>
        /// Gets or sets the Data on Supplemental View.
        /// </summary>
        public List<SupplementalModel> ViewModelFmb { get; set; }

        /// <summary>
        /// Gets or sets the stored Supplemental Mappings.
        /// </summary>
        public object Mappings { get; set; }


        /// <summary>
        /// Gets or sets the stored Supplemental Mappings.
        /// </summary>
        public object MappingsFmb { get; set; }
    }
}