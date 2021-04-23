using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Utilities.Application.Models.LocalizationSetup
{
    /// <summary>
    /// ResourceOption
    /// </summary>
    public class ResourceOption
    {
        /// <summary>
        /// Gets or sets the Language Code.
        /// </summary>
        /// <value>
        /// The Language Code.
        /// </value>
        public int LanguageId { get; set; }

        /// <summary>
        /// Gets or sets the Page Id.
        /// </summary>
        /// <value>
        /// The Page Id.
        /// </value>
        public string PageId { get; set; }

        /// <summary>
        /// Gets or sets the Resource Id.
        /// </summary>
        /// <value>
        /// The Resource Id.
        /// </value>
        public int ResourceId { get; set; }

        /// <summary>
        /// Gets or sets the Resource Type.
        /// </summary>
        /// <value>
        /// The Resource Type.
        /// </value>
        public int ResourceType { get; set; }

        /// <summary>
        /// Gets or sets the Resource Key.
        /// </summary>
        /// <value>
        /// The Resource Key.
        /// </value>
        public string ResourceKey { get; set; }

        /// <summary>
        /// Gets or sets the Resource Value.
        /// </summary>
        /// <value>
        /// The Resource Value.
        /// </value>
        public string ResourceValue { get; set; }
    }
}
