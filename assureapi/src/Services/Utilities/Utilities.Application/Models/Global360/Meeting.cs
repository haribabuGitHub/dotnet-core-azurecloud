// <copyright file="Meeting.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Global360
{
    using Newtonsoft.Json;

    /// <summary>
    /// create a meeting in global 360.
    /// </summary>
    public class Meeting
    {
        /// <summary>
        /// Gets or sets assure claims refernce id.
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// Gets or sets assure claims parent.
        /// </summary>
        public string Parentname { get; set; }

        /// <summary>
        /// Gets or sets Global 360 Meeting Link.
        /// </summary>
        public string Href { get; set; }
    }
}
