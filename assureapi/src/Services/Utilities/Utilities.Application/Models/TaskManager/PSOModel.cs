// <copyright company="CSC" file="PSOModel.cs">
// Copyright © 2017, CSC
// [Copyright]
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    using System.Xml.Serialization;

    /// <summary>
    /// PSO Model Class for Incoming Request.
    /// </summary>
    public class PSOModel
    {
        /// <summary>
        /// Gets or sets the Option Set ID.
        /// </summary>
        public string OptionsetId { get; set; }

        /// <summary>
        /// Gets or sets the Option Name.
        /// </summary>
        public string OptionsetName { get; set; }

        /// <summary>
        /// Gets or sets the Provider ID.
        /// </summary>
        public string Provider_id { get; set; }

        /// <summary>
        /// Gets or sets the PSO ID.
        /// </summary>
        public string Pso_id { get; set; }

        /// <summary>
        /// Gets or sets the Company.
        /// </summary>
        public LOBModel Company_id { get; set; }

        /// <summary>
        /// Gets or sets the Event From Date.
        /// </summary>
        public string Eventdate_from { get; set; }

        /// <summary>
        /// Gets or sets the Event To date.
        /// </summary>
        public string Eventdate_to { get; set; }

        /// <summary>
        /// Gets or sets the Event added From date.
        /// </summary>
        public string Eventdateadded_from { get; set; }

        /// <summary>
        /// Gets or sets the Event Added to Date.
        /// </summary>
        public string Eventdateadded_to { get; set; }

        /// <summary>
        /// Gets or sets the Updated by User.
        /// </summary>
        public string Updated_by_user { get; set; }

        /// <summary>
        ///  Gets or sets the Event Number.
        /// </summary>
        public string Event_number { get; set; }

        /// <summary>
        /// Gets or sets the Test Export flag.
        /// </summary>
        public int Test_export { get; set; }
    }
}