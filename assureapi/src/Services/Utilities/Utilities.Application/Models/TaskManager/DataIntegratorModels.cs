// <copyright file="DataIntegratorModels.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>


namespace Utilities.Application.Models.TaskManager
{
    using Newtonsoft.Json;

    public class DataIntegratorModels<T>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Models{T}"/> class.
        /// </summary>
        /// <param name="obj"></param>
        public DataIntegratorModels(T obj)
        {
            this.OptionSet = obj;
        }

        /// <summary>
        /// Gets or sets the JobsParameters.
        /// </summary>
        /// <value>
        /// The option set JobsParameters.
        /// </value>
        public T OptionSet { get; set; }

        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
    }
}