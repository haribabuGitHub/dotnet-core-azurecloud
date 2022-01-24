// <copyright file="XybionMBR.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    /// <summary>
    /// Xybion MBR model class.
    /// </summary>
    public class XybionMbr
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="XybionMbr"/> class.
        /// </summary>
        public XybionMbr()
        {
            this.AdminLogin = string.Empty;
            this.AdminPassword = string.Empty;
            this.XybionMBRDupPayments = string.Empty;
        }

        /// <summary>
        /// Gets or sets the xybion MBR dup payments.
        /// </summary>
        /// <value>
        /// The xybion MBR dup payments.
        /// </value>
        public string XybionMBRDupPayments { get; set; }

        /// <summary>
        /// Gets or sets the admin login.
        /// </summary>
        /// <value>
        /// The admin login.
        /// </value>
        public string AdminLogin { get; set; }

        /// <summary>
        /// Gets or sets the admin password.
        /// </summary>
        /// <value>
        /// The admin password.
        /// </value>
        public string AdminPassword { get; set; }
    }
}
