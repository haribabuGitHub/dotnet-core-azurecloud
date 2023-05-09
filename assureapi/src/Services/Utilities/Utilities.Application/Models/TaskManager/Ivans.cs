// <copyright file="Ivans.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    public class Ivans : OptionSetCommonModel
    {
        public Ivans()
        {
            this.TaskManager = new TaskManagers();
        }

        [XmlIgnore]
        public TaskManagers TaskManager { get; set; }

    

        /// <summary>
        /// Gets or Sets FromDate.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty]
        public string FromDate { get; set; }

        /// <summary>
        /// Gets or Sets FileFormat.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute] //sbose34 changes for RMA-100727
        public List<Codes> ActivityIds { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or Sets FromDate.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty]
        public string DiaryName { get; set; }

    

        /// <summary>
        /// Gets or Sets FileFormat.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute] //sbose34 changes for RMA-100727
        public List<Codes> NoteTypeIds { get; set; } = new List<Codes>();

       

       
    }
}
