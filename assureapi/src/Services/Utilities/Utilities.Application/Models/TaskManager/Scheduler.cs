// <copyright file="Scheduler.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Newtonsoft.Json;
using Utilities.Application.Models.Taskmanager;

namespace Utilities.Application.Models.TaskManager
{
    public class Scheduler<T>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Scheduler{T}"/> class.
        /// </summary>
        /// <param name="obj"></param>
        public Scheduler(T obj)
        {
            this.Models = new Models<T>(obj);
        }

        /// <summary>
        /// Gets or sets the view.
        /// </summary>
        /// <value>
        /// The option set view.
        /// </value>
        public dynamic View { get; set; }

        /// <summary>
        /// Gets or sets the models.
        /// </summary>
        /// <value>
        /// The option set models.
        /// </value>
        public Models<T> Models { get; set; }
    }

    public class DataIntegratorScheduler<T>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataIntegratorScheduler{T}"/> class.
        /// </summary>
        /// <param name="obj"></param>
        public DataIntegratorScheduler(T obj)
        {
            this.Models = new DataIntegratorModels<T>(obj);
        }

        /// <summary>
        /// Gets or sets the view.
        /// </summary>
        /// <value>
        /// The option set view.
        /// </value>
        public dynamic View { get; set; }

        /// <summary>
        /// Gets or sets the models.
        /// </summary>
        /// <value>
        /// The option set models.
        /// </value>
        public DataIntegratorModels<T> Models { get; set; }
    }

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

    public class Models<T>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Models{T}"/> class.
        /// </summary>
        /// <param name="obj"></param>
        public Models(T obj)
        {
            //this.TaskManager = new TaskManagers();
            this.JobsParameter = obj;
        }

       // public TaskManagers TaskManager { get; set; }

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