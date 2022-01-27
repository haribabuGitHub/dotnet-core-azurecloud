// <copyright file="DataIntegratorScheduler.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>


namespace Utilities.Application.Models.TaskManager
{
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
}