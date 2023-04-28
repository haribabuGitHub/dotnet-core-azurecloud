// <copyright file="EnableRoles.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    /// <summary>
    /// EnableRoles Class.
    /// </summary>
    public class EnableRoles
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EnableRoles"/> class.
        /// </summary>
        public EnableRoles()
        {
            Claimaint = false;
            ExpertWitness = false;
            Defendant = false;
            Adjuster = false;
            CaseManager = false;
            PersonInvolved = false;
        }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="EnableRoles"/> is claimaint.
        /// </summary>
        /// <value>
        ///   <c>true</c> if claimaint; otherwise, <c>false</c>.
        /// </value>
        public bool Claimaint { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [expert witness].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [expert witness]; otherwise, <c>false</c>.
        /// </value>
        public bool ExpertWitness { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="EnableRoles"/> is defendant.
        /// </summary>
        /// <value>
        ///   <c>true</c> if defendant; otherwise, <c>false</c>.
        /// </value>
        public bool Defendant { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="EnableRoles"/> is adjuster.
        /// </summary>
        /// <value>
        ///   <c>true</c> if adjuster; otherwise, <c>false</c>.
        /// </value>
        public bool Adjuster { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether /[case manager].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [case manager]; otherwise, <c>false</c>.
        /// </value>
        public bool CaseManager { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [person involved].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [person involved]; otherwise, <c>false</c>.
        /// </value>
        public bool PersonInvolved { get; set; }
    }
}
