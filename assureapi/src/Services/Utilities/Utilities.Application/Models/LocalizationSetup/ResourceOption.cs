using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Utilities.Application.Models.LocalizationSetup
{
    /// <summary>
    /// ResourceOption
    /// </summary>
    public class ResourceOption : ResourceItem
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
    }
}
