// <copyright file="AutoDiaryListResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using Newtonsoft.Json;

    /// <summary>
    /// AutoDiaryListResponse.
    /// </summary>
    public class AutoDiaryListResponse : ViewModel
    {

        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        [JsonProperty("_embedded")]
        public DiaryListRow Listrow { get; set; }


        /// <summary>
        /// Gets or sets link options.
        /// </summary>
        [JsonProperty("_options")]
        public new Options Options { get; set; } = new Options();

        /// <summary>
        /// Gets or sets record count.
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// Gets or sets the links.
        /// </summary>
        /// <value>
        /// The links.
        /// </value>
        [JsonProperty("_links")]
        public Claims.Models.NavigationLinks Links { get; set; }
    }
}
