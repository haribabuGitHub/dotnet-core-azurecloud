// <copyright file="Userlocal.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Models.Formats
{
    /// <summary>
    /// Userlocal model class.
    /// </summary>
    public class Userlocal
    {
        /// <summary>
        /// Gets or sets the LanguageId.
        /// </summary>
        /// <value>
        /// The LanguageId.
        /// </value>
        public string LanguageId { get; set; }

        /// <summary>
        /// Gets or sets the DateFormat.
        /// </summary>
        /// <value>
        /// The DateFormat.
        /// </value>
        public string DateFormat { get; set; }

        /// <summary>
        /// Gets or sets the LanguageName.
        /// </summary>
        /// <value>
        /// The LanguageName.
        /// </value>
        public string LanguageName { get; set; }

        /// <summary>
        /// Gets or sets the Culture.
        /// </summary>
        /// <value>
        /// The Culture.
        /// </value>
        public string Culture { get; set; }

        /// <summary>
        /// Gets or sets the TimeFormat.
        /// </summary>
        /// <value>
        /// The TimeFormat.
        /// </value>
        public string TimeFormat { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets the IgnoreSSNChecking.
        /// </summary>
        /// <value>
        /// The IgnoreSSNChecking.
        /// </value>
        public bool IgnoreSSNChecking { get; set; }
    }
}
