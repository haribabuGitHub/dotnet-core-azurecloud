// <copyright file="Scheduler.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>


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
}