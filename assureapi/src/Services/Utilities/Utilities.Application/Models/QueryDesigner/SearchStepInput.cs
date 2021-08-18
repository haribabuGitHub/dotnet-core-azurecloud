// <copyright file="SearchStepInput.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{

    /// <summary>
    /// SearchStepInput.
    /// </summary>
    public class SearchStepInput
    {
        /// <summary>
        /// Gets or sets search type.
        /// </summary>
        public int SelectedSearchType { get; set; }

        /// <summary>
        /// Gets or sets view.
        /// </summary>
        public string SelectedView { get; set; }

        /// <summary>
        /// Gets or sets view.
        /// </summary>
        public string SelectedAdminTable { get; set; }

        /// <summary>
        /// Gets or sets search name.
        /// </summary>
        public string SearchName { get; set; }

        /// <summary>
        /// Gets or sets search description.
        /// </summary>
        public string SearchDescription { get; set; }

        /// <summary>
        /// Gets or sets View.
        /// </summary>
        public string View { get; set; }

        /// <summary>
        /// Gets or sets search category.
        /// </summary>
        public string SelectedSearchCategory { get; set; }

        /// <summary>
        /// Gets or sets fields to display.
        /// </summary>
        public string SelectedFieldstoDisplay { get; set; }

        /// <summary>
        /// Gets or sets fields to search.
        /// </summary>
        public string SelectedFieldstoSearch { get; set; }

        /// <summary>
        /// Gets or sets display field.
        /// </summary>
        public string SelectedDisplayCategory { get; set; }

        /// <summary>
        /// Gets or sets allow all users.
        /// </summary>
        public bool AllowAllUsers { get; set; }

        /// <summary>
        /// Gets or sets user or groups.
        /// </summary>
        public string SelectedUserGroups { get; set; }

        /// <summary>
        /// Gets or sets VoidFlag Enabled.
        /// </summary>
        public bool IsVoidFlagEnabled { get; set; }


        /// <summary>
        /// Gets or sets DynamicSearch Enabled.
        /// </summary>
        public bool IsDynamicSearch { get; set; }
    }
}