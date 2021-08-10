using Claims.Models;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Utilities.Application.Models
{
    public abstract class ViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ViewModel"/> class.
        /// </summary>
        protected ViewModel()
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

        /// <summary>
        /// Gets or sets the errors.
        /// </summary>
        /// <value>
        /// The errors.
        /// </value>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();

        /// <summary>
        /// ShouldSerialize method for Options property.
        /// </summary>
        /// <returns>True if Serialize.</returns>
        public virtual bool ShouldSerializeOptions()
        {
            return true;
        }
    }
}
