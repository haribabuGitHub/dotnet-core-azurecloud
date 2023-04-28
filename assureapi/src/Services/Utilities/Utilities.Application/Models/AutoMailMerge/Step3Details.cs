// <copyright file="Step3Details.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Step3Details Class.
    /// </summary>
    public class Step3Details
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Step3Details"/> class.
        /// </summary>
        public Step3Details()
        {
            Embedded = new FollowUpGridList();
            DefaultUser = new Users();
        }

        /// <summary>
        /// Gets or sets the send follow up letters.
        /// </summary>
        /// <value>
        /// The send follow up letters.
        /// </value>
        public string SendFollowUpLetters { get; set; }

        /// <summary>
        /// Gets or sets the default user.
        /// </summary>
        /// <value>
        /// The default user.
        /// </value>
        public Users DefaultUser { get; set; }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public FollowUpGridList Embedded { get; set; }

    }
}
