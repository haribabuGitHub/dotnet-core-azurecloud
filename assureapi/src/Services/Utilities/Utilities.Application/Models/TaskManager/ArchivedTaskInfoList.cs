// <copyright company="DXC" file="Jobs.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Claims.Models;
    using Newtonsoft.Json;

    [XmlRoot(ElementName = "ArchivedTaskInfoList")]
    public class ArchivedTaskInfoList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ArchivedTaskInfoList"/> class.
        /// </summary>
        public ArchivedTaskInfoList()
        {
            this.ListHead = new ListheadJob();
            this.Option = new List<JobOption>();
            this.RowStart = string.Empty;
            this.RowEnd = string.Empty;
            this.TotalRecords = string.Empty;
            this.PageSize = string.Empty;
            this.PageNumber = string.Empty;
            this.TotalPages = string.Empty;
        }

        /// <summary>
        /// Gets or sets the list head.
        /// </summary>
        /// <value>
        /// The list head.
        /// </value>
        [XmlElement(ElementName = "listhead")]
        public ListheadJob ListHead { get; set; }

        /// <summary>
        /// Gets or sets the option.
        /// </summary>
        /// <value>
        /// The option.
        /// </value>
        [XmlElement(ElementName = "option")]
        public List<JobOption> Option { get; set; }

        /// <summary>
        /// Gets or sets the row start.
        /// </summary>
        /// <value>
        /// The row start.
        /// </value>
        [XmlAttribute(AttributeName = "rowstart")]
        public string RowStart { get; set; }

        /// <summary>
        /// Gets or sets the row end.
        /// </summary>
        /// <value>
        /// The row end.
        /// </value>
        [XmlAttribute(AttributeName = "rowend")]
        public string RowEnd { get; set; }

        /// <summary>
        /// Gets or sets the total records.
        /// </summary>
        /// <value>
        /// The total records.
        /// </value>
        [XmlAttribute(AttributeName = "totalrecords")]
        public string TotalRecords { get; set; }

        /// <summary>
        /// Gets or sets the pagesize.
        /// </summary>
        /// <value>
        /// The pagesize.
        /// </value>
        [XmlAttribute(AttributeName = "pagesize")]
        public string PageSize { get; set; }

        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        /// <value>
        /// The page number.
        /// </value>
        [XmlAttribute(AttributeName = "pagenumber")]
        public string PageNumber { get; set; }

        /// <summary>
        /// Gets or sets the total pages.
        /// </summary>
        /// <value>
        /// The total pages.
        /// </value>
        [XmlAttribute(AttributeName = "totalpages")]
        public string TotalPages { get; set; }
    }
}
