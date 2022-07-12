// <copyright file="ThemeColor.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Models.Formats
{
    /// <summary>
    /// Theme Color model class.
    /// </summary>
    public class ThemeColor
    {
        /// <summary>
        /// Gets or sets the Primary.
        /// </summary>
        /// <value>
        /// The ThemeColor.
        /// </value>
        public string Primary { get; set; }

        /// <summary>
        /// Gets or sets the Effect.
        /// </summary>
        /// <value>
        /// The ThemeColor.
        /// </value>
        public string Effect { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the Custom.
        /// </summary>
        /// <value>
        /// The ThemeColor.
        /// </value>
        public bool Custom { get; set; }
    }
}