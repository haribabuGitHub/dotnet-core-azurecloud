// <copyright file="ProcessOverdueDiaries.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    public class ProcessOverdueDiaries
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProcessOverdueDiaries"/> class.
        /// </summary>
        public ProcessOverdueDiaries()
        {
            this.Arguments = string.Empty;
            this.Parameters = string.Empty;
            this.CreateSysDiary = false;
            this.SendEmailNotify = false;
            this.BothDiaryAndEmail = false;
        }

        /// <summary>
        /// Gets or sets the arguments.
        /// </summary>
        /// <value>
        /// The arguments.
        /// </value>
        public string Arguments { get; set; }

        /// <summary>
        /// Gets or sets the b parameters.
        /// </summary>
        /// <value>
        /// The b parameters.
        /// </value>
        public string Parameters { get; set; }

        /// <summary>
        /// Gets or sets the over due days.
        /// </summary>
        /// <value>
        /// The over due days.
        /// </value>
        public string OverDueDays { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [create system diary].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [create system diary]; otherwise, <c>false</c>.
        /// </value>
        public bool CreateSysDiary { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [send email notify].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [send email notify]; otherwise, <c>false</c>.
        /// </value>
        public bool SendEmailNotify { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [both diary and email].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [both diary and email]; otherwise, <c>false</c>.
        /// </value>
        public bool BothDiaryAndEmail { get; set; }
    }
}
