// <copyright file="HolidaySetup.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.HolidaySetup
{
    using Claims.Models;
    using System.Collections.Generic;

    public class HolidaySetup : ViewModel
    {
        public HolidaySetup()
        {
            OrgHierarchyList = new List<Codes>();
        }
        /// <summary>
        /// Gets or sets the RowUniqueIdentifier.
        /// </summary>
        /// <value>
        /// The RowUniqueIdentifier.
        /// </value>
        public int RowUniqueIdentifier { get; set; }


        /// <summary>
        /// Gets or sets the OrgId.
        /// </summary>
        /// <value>
        /// The OrgId.
        /// </value>
        public string OrgId { get; set; }

        /// <summary>
        /// Gets or sets the Date.
        /// </summary>
        /// <value>
        /// The Date.
        /// </value>
        public string Date { get; set; }

        /// <summary>
        /// Gets or sets the InitialDate.
        /// </summary>
        /// <value>
        /// The InitialDate.
        /// </value>

        public string InitialDate { get; set; }

        /// <summary>
        /// Gets or sets the InitialOrgId.
        /// </summary>
        /// <value>
        /// The InitialOrgId.
        /// </value>
        public string InitialOrgId { get; set; }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        /// <value>
        /// The Description.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the OrganisationName.
        /// </summary>
        /// <value>
        /// The OrganisationName.
        /// </value>
        public string OrganisationName { get; set; }


        /// <summary>
        /// Gets or sets the OrgHierarchyList.
        /// </summary>
        /// <value>
        /// The OrgHierarchyList.
        /// </value>
        public List<Codes> OrgHierarchyList { get; set; }

    }

}

