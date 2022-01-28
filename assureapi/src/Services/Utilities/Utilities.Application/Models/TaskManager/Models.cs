// <copyright file="Models.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>


namespace Utilities.Application.Models.TaskManager
{
    using Newtonsoft.Json;

    public class Models<T>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Models{T}"/> class.
        /// </summary>
        /// <param name="obj"></param>
        public Models(T obj)
        {
            this.JobsParameter = obj;
        }

        /// <summary>
        /// Gets or sets the JobsParameters.
        /// </summary>
        /// <value>
        /// The option set JobsParameters.
        /// </value>
        public T JobsParameter { get; set; }


        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
    }
}