// <copyright file="OrgHierarchyQueryParams.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace OrganisationHierarchy.API.Models
{
    /// <summary>
    /// OrgHierarchyQueryParams.
    /// </summary>
    public class OrgHierarchyQueryParams
    {
        public string Format { get; set; }

        public string DefaultLevel { get; set; }

        public string AllowedLevel { get; set; }

        public string SearchLevel { get; set; }

        public bool Isfromlookup { get; set; }

        public long MaximumNumberItem { get; set; }

        public long SelectedEntityId { get; set; }

        public long StateId { get; set; }

        public string Effdatefilter { get; set; }

        public string CityName { get; set; }

        public string SearchLookUp { get; set; }

        public string ZipCode { get; set; }

        public string TreeNode { get; set; }

        public long NodeId { get; set; }
    }
}
