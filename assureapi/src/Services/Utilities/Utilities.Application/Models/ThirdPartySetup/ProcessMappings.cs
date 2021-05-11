using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{
    /// <summary>
    /// ProcessMappings.
    /// </summary>
    public class ProcessMappings
    {
        /// <summary>
        /// Gets or sets MapRowId.
        /// </summary>
        public int MapRowId { get; set; }

        /// <summary>
        /// Gets or sets RMXTable.
        /// </summary>
        public string RMXTable { get; set; }

        /// <summary>
        /// Gets or sets ThirdPartyTable.
        /// </summary>
        public string ThirdPartyTable { get; set; }
    }
}
