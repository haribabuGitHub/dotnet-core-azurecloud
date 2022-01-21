// <copyright file="UserArguments.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    public class UserArguments
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserArguments"/> class.
        /// </summary>
        public UserArguments()
        {
            this.DocumentElement = new DocumentElement();
        }

        /// <summary>
        /// Gets or sets the document element.
        /// </summary>
        /// <value>
        /// The document element.
        /// </value>
        public DocumentElement DocumentElement { get; set; }
    }
}
