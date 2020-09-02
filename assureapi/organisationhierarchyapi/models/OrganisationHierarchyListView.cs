// <copyright file="OrganisationHierarchyListView.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.OrganisationHierarchyAPI.Models
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Organisation Hierarchy ListView class.
    /// </summary>
    public class OrganisationHierarchyListView
    {
        /// <summary>
        /// Gets or sets the entity identifier.
        /// </summary>
        /// <value>
        /// The entity identifier.
        /// </value>
        public string Entityid { get; set; }

        /// <summary>
        /// Gets or sets the abbreviation.
        /// </summary>
        /// <value>
        /// The abbreviation.
        /// </value>
        public string Abbreviation { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Level.
        /// </summary>
        /// <value>
        /// The level.
        /// </value>
        public string Level { get; set; }

        /// <summary>
        /// Gets or sets the last name.
        /// </summary>
        /// <value>
        /// The last name.
        /// </value>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the Address1.
        /// </summary>
        /// <value>
        /// The Address1.
        /// </value>
        public string Address1 { get; set; }

        /// <summary>
        /// Gets or sets the Address2.
        /// </summary>
        /// <value>
        /// The Address2.
        /// </value>
        public string Address2 { get; set; }

        /// <summary>
        /// Gets or sets the City.
        /// </summary>
        /// <value>
        /// The City.
        /// </value>
        public string City { get; set; }

        /// <summary>
        /// Gets or sets the State.
        /// </summary>
        /// <value>
        /// The State.
        /// </value>
        public string State { get; set; }

        /// <summary>
        /// Gets or sets the Zip.
        /// </summary>
        /// <value>
        /// The Zip.
        /// </value>
        public string Zip { get; set; }

        /// <summary>
        /// Gets or sets the Country.
        /// </summary>
        /// <value>
        /// The Country.
        /// </value>
        public string Country { get; set; }

        /// <summary>
        /// Gets or sets the IsActive.
        /// </summary>
        /// <value>
        /// The IsActive.
        /// </value>
        public string IsActive { get; set; }

        /// <summary>
        /// Gets or sets the Efective Date.
        /// </summary>
        /// <value>
        /// The Efective Date.
        /// </value>
        public string EffectiveDate { get; set; }

        /// <summary>
        /// Gets or sets the Expiration Date.
        /// </summary>
        /// <value>
        /// The Expiration Date.
        /// </value>
        public string ExpirationDate { get; set; }

        /// <summary>
        /// Gets or sets the Added by User.
        /// </summary>
        /// <value>
        /// The Added by User.
        /// </value>
        public string AddedByUser { get; set; }

        /// <summary>
        /// Gets or sets the Updated by User.
        /// </summary>
        /// <value>
        /// The Updated by User.
        /// </value>
        public string UpdatedByUser { get; set; }

        /// <summary>
        /// Gets or sets the Add Date.
        /// </summary>
        /// <value>
        /// The Add Date.
        /// </value>
        public string AddDate { get; set; }

        /// <summary>
        /// Gets or sets the Update Date.
        /// </summary>
        /// <value>
        /// The Update Date.
        /// </value>
        public string UpdateDate { get; set; }
    }
}