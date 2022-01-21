using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.Taskmanager
{
    public class OptionsSet<T>
    {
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
        public T Models { get; set; }
    }
}
