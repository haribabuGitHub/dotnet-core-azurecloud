using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;
    using Utilities.Application.Models.Common;

    /// <summary>
    /// TPAProcessCodeMapping.
    /// </summary>
    public class TPAProcessCodeMapping
    {
        /// <summary>
        /// Gets or sets ProcessCodeMapping.
        /// </summary>
        public string ProcessTableName { get; set; }

        /// <summary>
        /// Gets or sets ProcessTableName.
        /// </summary>
        public string TPApageText { get; set; }

        /// <summary>
        /// Gets or sets RMTables.
        /// </summary>
        public List<ComboItems> RMTables { get; set; }

        /// <summary>
        /// Gets or sets ProcessTables.
        /// </summary>
        public List<ComboItems> ProcessTables { get; set; }


        /// <summary>
        /// Gets or sets MappedCode.
        /// </summary>
        [JsonProperty("_embedded")]
        public ProcessMappingsList ProcessMappings { get; set; }

        /// <summary>
        /// Gets or sets the links.
        /// </summary>
        /// <value>
        /// The links.
        /// </value>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

        /// <summary>
        /// Gets or sets ProcessTableName.
        /// </summary>
        public int ProcessTableValue { get; set; }

        /// <summary>
        /// Gets or sets ProcessTableName.
        /// </summary>
        public int RMATableNameValue { get; set; }
    }
}
