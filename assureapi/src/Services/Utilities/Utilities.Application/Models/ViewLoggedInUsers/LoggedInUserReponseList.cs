// <copyright file="LoggedInUserResponseList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using Claims.Models;
    using Newtonsoft.Json;
      
    public class LoggedInUserResponseList: ViewModel
    {
        /// <summary>
        /// The LoggedInUserList List.
        /// </summary>
        [JsonProperty("_embedded")]
        public LoggedInUserList Embedded { get; set; }

        /// <summary>
        /// The links object.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

        /// <summary>
        /// TotalRecords.
        /// </summary>
        public string TotalRecords { get; set; }

        /// <summary>
        /// PageSize.
        /// </summary>
        public string PageSize { get; set; }
    }
}
