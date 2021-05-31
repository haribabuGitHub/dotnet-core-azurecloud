// <copyright file="LocalizationResource.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.LocalizationSetup
{
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using Utilities.Application.Models;

    /// <summary>
    /// Localization Resource Modal class.
    /// </summary>
    public class LocalizationResource : ViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LocalizationResource"/> class.
        /// </summary>		
        public LocalizationResource()
        {
            MessageList = new List<IDictionary<string, object>>();
            PageCategoryList = new List<IDictionary<string, object>>();
            SearchGroupList = new List<IDictionary<string, object>>();
            AdminTrackingTableList = new List<IDictionary<string, object>>();
            UxMdiMenuList = new List<IDictionary<string, object>>();
            UxMdiChildMenuList = new List<IDictionary<string, object>>();
			GroupOptionsList  = new List<IDictionary<string, object>>();
			SelectedAdminTrackType  = new List<IDictionary<string, object>>();
        }

        /// <summary>
        /// Gets or sets the Selected Language.
        /// </summary>
        /// <value>
        /// The Selected Language.
        /// </value>
        public int SelectedLanguage { get; set; }

        /// <summary>
        /// Gets or sets the LanguageList.
        /// </summary>
        /// <value>
        /// The LanguageList.
        /// </value>
        public List<IDictionary<string, object>> LanguageList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Use MultipleCurrency.
        /// </summary>
        /// <value>
        /// The UseMultipleCurrency Flag.
        /// </value>
        public bool UseMultipleCurrency { get; set; }

        /// <summary>
        /// Gets or sets the ResourceTypeList.
        /// </summary>
        /// <value>
        /// The ResourceTypeList.
        /// </value>
        public List<IDictionary<string, object>> ResourceTypeList { get; set; }

        /// <summary>
        /// Gets or sets the MenuResourceTypeList.
        /// </summary>
        /// <value>
        /// The MenuResourceTypeList.
        /// </value>
        public List<IDictionary<string, object>> MenuResourceTypeList { get; set; }

        /// <summary>
        /// Gets or sets the UXMdiMenuList.
        /// </summary>
        /// <value>
        /// The UXMdiMenuList.
        /// </value>
        public List<IDictionary<string, object>> UxMdiMenuList { get; set; }

        /// <summary>
        /// Gets or sets the UXMdiChildMenuList.
        /// </summary>
        /// <value>
        /// The UXMdiChildMenuList.
        /// </value>
        public List<IDictionary<string, object>> UxMdiChildMenuList { get; set; }

        /// <summary>
        /// Gets or sets the MenuResourceTypeList.
        /// </summary>
        /// <value>
        /// The MenuResourceTypeList.
        /// </value>
        public List<IDictionary<string, object>> SearchTypeList { get; set; }

        /// <summary>
        /// Gets or sets the SelectedMenuResourceType.
        /// </summary>
        /// <value>
        /// The SelectedMenuResourceType.
        /// </value>
        public int SelectedSearchType { get; set; }


        /// <summary>
        /// Gets or sets the SelectedMenuResourceType.
        /// </summary>
        /// <value>
        /// The SelectedMenuResourceType.
        /// </value>
        public int SelectedMenuResourceType { get; set; }

        /// <summary>
        /// Gets or sets the selectedResourceType.
        /// </summary>
        /// <value>
        /// The selectedResourceType.
        /// </value>
        public int SelectedResourceType { get; set; }

        /// <summary>
        /// Gets or sets the LocalResourceTypeList.
        /// </summary>
        /// <value>
        /// The LocalResourceTypeList.
        /// </value>
        public List<IDictionary<string, object>> LocalResourceTypeList { get; set; }

        /// <summary>
        /// Gets or sets the SelectedLocalResourceTypeList.
        /// </summary>
        /// <value>
        /// The SelectedLocalResourceTypeList.
        /// </value>
        public int SelectedLocalResourceTypeList { get; set; }

        /// <summary>
        /// Gets or sets the Base Currency.
        /// </summary>
        /// <value>
        /// The Base Currency.
        /// </value>
        public Claims.Models.Codes BaseCurrency { get; set; }

        /// <summary>
        /// Gets or sets the Message List.
        /// </summary>
        /// <value>
        /// The Message List.
        /// </value>
        public List<IDictionary<string, object>> MessageList { get; set; }

        /// <summary>
        /// Gets or sets the Page Category List.
        /// </summary>
        /// <value>
        /// The Page Category List.
        /// </value>
        public List<IDictionary<string, object>> PageCategoryList { get; set; }

        /// <summary>
        /// Gets or sets the Page Category List.
        /// </summary>
        /// <value>
        /// The Page Category List.
        /// </value>
        public List<IDictionary<string, object>> AdminTrackingTableList { get; set; }

        /// <summary>
        /// Gets or sets the SelectedPageCategoryList.
        /// </summary>
        /// <value>
        /// The SelectedPageCategoryList.
        /// </value>
        public int SelectedPageCategoryList { get; set; }

        /// <summary>
        /// Gets or sets the Search Group List.
        /// </summary>
        /// <value>
        /// The Search Group List.
        /// </value>
        public List<IDictionary<string, object>> SearchGroupList { get; set; }

        /// <summary>
        /// Gets or sets the Menu Resource.
        /// </summary>
        /// <value>
        /// The Menu Resource.
        /// </value>
        public string MenuResource { get; set; }
		
		/// <summary>
        /// Gets or sets the Menu Resource.
        /// </summary>
        /// <value>
        /// The Menu Resource.
        /// </value>
        public string SearchCatName { get; set; }
		
		/// <summary>
        /// Gets or sets the Menu Resource.
        /// </summary>
        /// <value>
        /// The Menu Resource.
        /// </value>
        public string searchAdmTrackField { get; set; }
		
		/// <summary>
        /// Gets or sets the Search Group List.
        /// </summary>
        /// <value>
        /// The Search Group List.
        /// </value>
        public List<IDictionary<string, object>> GroupOptionsList { get; set; }
		
		/// <summary>
        /// Gets or sets the Search Group List.
        /// </summary>
        /// <value>
        /// The Search Group List.
        /// </value>
        public List<IDictionary<string, object>> SelectedAdminTrackType { get; set; }

        /// <summary>
        /// Gets or sets link options.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
    }
}
