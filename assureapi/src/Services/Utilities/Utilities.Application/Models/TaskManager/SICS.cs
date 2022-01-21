// <copyright company="CSC" file="SICS.cs">
// Copyright © 2017, CSC
// [Copyright]
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// Gets or sets the user view.
    /// </summary>
    /// <value>
    /// The user view.
    /// </value>
    public class SICS
    {
        /// <summary>
        /// Read Export Last Run Date.
        /// </summary>
        private string expLastRunDate = string.Empty;

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        /// <value>
        /// The is tab view.
        /// </value>
        [XmlIgnore]
        public string OptionSetName { get; set; }

        /// <summary>
        /// Gets or sets the Option Set ID.
        /// </summary>
        public string OptionsetId { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string Target_File_Name { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string Export_Last_Run_Date
        {
            get
            {
                return this.expLastRunDate;
            }

            set
            {
                this.expLastRunDate = value;
            }
        }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public int Specify_Date_Range { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string Date_From { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string Date_To { get; set; }

        /// <summary>
        /// Gets or sets the Date format.
        /// </summary>
        [XmlIgnore]
        public string Sdateformat { get; set; }

        [XmlIgnore]
        public string Message { get; set; }
    }
}