// <copyright file="EDIValidation.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;

    /// <summary>
    /// Class EDIValidation.
    /// </summary>
    public class EDIValidation
    {
        /// <summary>
        /// Gets or sets the claim identifier.
        /// </summary>
        /// <value>The claim identifier.</value>
        public string ClaimId { get; set; }

        /// <summary>
        /// Gets or sets the type of the extract.
        /// </summary>
        /// <value>The type of the extract.</value>
        public string ExtractType { get; set; }

        /// <summary>
        /// Gets or sets the jurisdiction.
        /// </summary>
        /// <value>The jurisdiction.</value>
        public int Jurisdiction { get; set; }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>The name of the user.</value>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the DSN.
        /// </summary>
        /// <value>The DSN.</value>
        public string Dsn { get; set; }

        /// <summary>
        /// Gets or sets the row identifier.
        /// </summary>
        /// <value>The row identifier.</value>
        public int RowId { get; set; }
    }
}
