// <copyright file="LoggedInUserResponseList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    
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
    }
}
