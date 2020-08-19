using Claims.Models;
using System.Collections.Generic;

namespace Claims.UtilitiesAPI.Models
{
    public abstract class ViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ViewModel"/> class.
        /// </summary>
        public ViewModel()
        {
            this.Errors = new List<APIMessage>();
        }

        /// <summary>
        /// Gets or sets the errors.
        /// </summary>
        /// <value>
        /// The errors.
        /// </value>
        public List<APIMessage> Errors { get; set; }
    }
}
