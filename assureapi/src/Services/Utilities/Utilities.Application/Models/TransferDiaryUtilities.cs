// <copyright file="TransferDiaryUtilities.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// TransferDiaryUtilities Model Class.
    /// </summary>
    public class TransferDiaryDto : ViewModel
    {
        /// <summary>
        /// Gets or sets the From User.
        /// </summary>
        [Mapping(rmARef = "/Instance/Document/WPAUtil/Transfer/FromUser")]
        public string FromUser { get; set; }

        /// <summary>
        /// Gets or sets the To User.
        /// </summary>
        [Mapping(rmARef = "/Instance/Document/WPAUtil/Transfer/ToUser")]
        public string ToUser { get; set; }

        /// <summary>
        /// Gets or sets the Open Diary.
        /// </summary>
        [Mapping(rmARef = "/Instance/Document/WPAUtil/Transfer/DiaryStatus/Open")]

        public bool Open { get; set; }
        /// <summary>
        /// Gets or sets the Close Diary.
        /// </summary>
        [Mapping(rmARef = "/Instance/Document/WPAUtil/Transfer/DiaryStatus/Close")]
        public bool Close { get; set; }

        /// <summary>
        /// Gets or sets the From Date.
        /// </summary>
        [Mapping(rmARef = "/Instance/Document/WPAUtil/Transfer/Dates/From")]
        public string From { get; set; }

        /// <summary>
        /// Gets or sets the To Date.
        /// </summary>
        [Mapping(rmARef = "/Instance/Document/WPAUtil/Transfer/Dates/To")]
        public string To { get; set; }

        /// <summary>
        /// Gets or sets the Rows affected.
        /// </summary>
        [Mapping(rmARef = "/Instance/Document/WPAUtil/Transfer/RowsAffected")]
        public string RowsAffected { get; set; }

        /// <summary>
        /// Gets or sets the FromOwnerList.
        /// </summary>
        /// <value>
        /// The List of From Owners.
        /// </value>
        [Mapping(rmARef = "/WPAUtil/Owners", RowNodeName = "user")]
        public List<Dictionary<string, object>> Owners { get; set; }

        /// <summary>
        /// Gets or sets the Message.
        /// </summary>
        [Mapping(rmARef = "/Instance/Document/Message")]
        public string Message { get; set; }
    }
}
