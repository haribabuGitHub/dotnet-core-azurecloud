// <copyright file="DiaryUtilities.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// PurgeDiaryUtilities Model Class.
    /// </summary>

    public class PurgeDiaryUtilitiesDto : ViewModel
    {
        /// <summary>
        /// Gets or sets the OwnerList.
        /// </summary>
        /// <value>
        /// The List of Owners.
        /// </value>
        [Mapping(rmARef = "/WPAUtil/Owners", RowNodeName = "user")]
        public List<Dictionary<string, object>> Owners { get; set; }

        /// <summary>
        /// Gets or sets the Diary Owner.
        /// </summary>
        [Mapping(rmARef = "/Instance/Document/WPAUtil/Purge/User")]
        public string purgediary { get; set; }

        /// <summary>
        /// Gets or sets the Open Diary.
        /// </summary>
        [Mapping(rmARef = "/Instance/Document/WPAUtil/Purge/DiaryStatus/Open")]

        public bool purgeOpenDiary { get; set; }
        /// <summary>
        /// Gets or sets the Close Diary.
        /// </summary>
        [Mapping(rmARef = "/Instance/Document/WPAUtil/Purge/DiaryStatus/Close")]
        public bool purgeCloseDiary { get; set; }

        /// <summary>
        /// Gets or sets the From Date.
        /// </summary>
        [Mapping(rmARef = "/Instance/Document/WPAUtil/Purge/Dates/From")]
        public string purgeFromDate { get; set; }

        /// <summary>
        /// Gets or sets the To Date.
        /// </summary>
        [Mapping(rmARef = "/Instance/Document/WPAUtil/Purge/Dates/To")]
        public string purgeToDate { get; set; }
    }
}
