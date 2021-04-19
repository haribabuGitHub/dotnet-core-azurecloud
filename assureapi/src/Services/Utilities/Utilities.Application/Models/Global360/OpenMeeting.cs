using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Utilities.Application.Models.Global360
{
    public class OpenMeeting
    {
        /// <summary>
        /// Gets or Sets Id.
        /// </summary>
        public string Id { get; set; }
        
        /// <summary>
        /// Gets or Sets expiry date time.
        /// </summary>
        public string Expiry { get; set; }

        /// <summary>
        /// Gets or sets the Url.
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether url is expired or not.
        /// </summary>
        public bool Expired { get; set; }
    }
}
