// <copyright file="DownSizeUtlity.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    public class DownSizeUtlity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DownSizeUtlity"/> class.
        /// </summary>
        public DownSizeUtlity()
        {
            this.DownsizeFileLocation = string.Empty;
            this.SingleFileName = string.Empty;
        }

        /// <summary>
        /// Gets or sets the downsize file location.
        /// </summary>
        /// <value>
        /// The downsize file location.
        /// </value>
        public string DownsizeFileLocation { get; set; }

        /// <summary>
        /// Gets or sets the name of the single file.
        /// </summary>
        /// <value>
        /// The name of the single file.
        /// </value>
        public string SingleFileName { get; set; }
    }
}
