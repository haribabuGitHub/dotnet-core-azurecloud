// <copyright file="Settings.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Models.Formats
{
    using Resource.API.Models.Formats;

    /// <summary>
    /// Settings model class.
    /// </summary>
    public partial class Settings
    {
        /// <summary>
        /// Gets or sets the ToasterDisplayTime.
        /// </summary>
        /// <value>
        /// The ToasterDisplayTime.
        /// </value>
        public string ToasterDisplayTime { get; set; }

        /// <summary>
        /// Gets or sets the BuildVersion.
        /// </summary>
        /// <value>
        /// The BuildVersion.
        /// </value>
        public string BuildVersion { get; set; }

        /// <summary>
        /// Gets or sets the Userlocal.
        /// </summary>
        /// <value>
        /// The Userlocal.
        /// </value>
        public Userlocal Userlocal { get; set; }

        /// <summary>
        /// Gets or sets the ThemeColor.
        /// </summary>
        /// <value>
        /// The ThemeColor.
        /// </value>
        public ThemeColor ThemeColor { get; set; }

        /// <summary>
        /// Gets or sets the TypeaheadEntity.
        /// </summary>
        /// <value>
        /// The TypeaheadEntity.
        /// </value>
        public string TypeaheadEntity { get; set; }

        /// <summary>
        /// Gets or sets the TypeaheadOthers.
        /// </summary>
        /// <value>
        /// The TypeaheadOthers.
        /// </value>
        public string TypeaheadOthers { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets the dark mode.
        /// </summary>
        /// <value>
        /// The IsDarkMode.
        /// </value>
        public bool IsDarkMode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets the transparency.
        /// </summary>
        /// <value>
        /// The IsTransparent.
        /// </value>
        public bool IsTransparent { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets the Background Id.
        /// </summary>
        /// <value>
        /// The Background Id.
        /// </value>
        public string BackgroundId { get; set; }

        /// <summary>
        /// Gets or sets the TaskRefreshDuration.
        /// </summary>
        /// <value>
        /// The TaskRefreshDuration.
        /// </value>
        public int TaskRefreshDuration { get; set; }

        /// <summary>
        /// Gets or Sets the base currency detail.
        /// </summary>
        public CurrencyFormat BaseCurrency { get; set; }

        /// <summary>
        /// Gets or Sets the global Setting detail.
        /// </summary>
        public GlobalSetting GlobalSetting { get; set; }

        /// <summary>
        /// Gets or Sets the Global Search Minimum Character.
        /// </summary>
        public int GlobalSearchMinChar { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or Sets the ListView/CardView Setting detail.
        /// </summary>
        public bool IsListView { get; set; }
    }
}
