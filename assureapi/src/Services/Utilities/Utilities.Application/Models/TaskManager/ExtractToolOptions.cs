using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.TaskManager
{
    // <summary>
    ///  ExtractToolOptions Class
    /// </summary>
    public class ImportExtractOptions : TMModel
    {   

        /// <summary>
        /// Gets or sets the SubModule
        /// </summary>
        public string SubModule { get; set; }

        /// <summary>
        /// Gets or sets the ExtractToolsOptionset
        /// </summary>
        public ExtractToolsOptionset ExtractToolOptionSet { get; set; }


        ///// <summary>
        ///// Gets or sets the ExtractToolsOptionset
        ///// </summary>
        //public ImportToolOptionSet ExtractToolOptionSet { get; set; }
    }
}
