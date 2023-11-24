// <copyright file="PUS.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    public class Pus : OptionSetCommonModel
    {
        public Pus()
        {
            this.TaskManager = new TaskManagers();
        }

        [XmlIgnore]
        public TaskManagers TaskManager { get; set; }

        /// <summary>
        /// Gets or Sets FileName.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]
        public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Import Task Type List.
        /// </summary>
        public List<SubTaskType> ImportTaskTypeList { get; set; } = new List<SubTaskType>();

        /// <summary>
        /// Gets or sets Import Task Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]
        public Codes FileFormat { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets Import Task Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]
        public string ImportTaskType { get; set; }
        /// <summary>
        /// Gets or sets Mode Type Code.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("ModeType")]

        public Codes ModeTypeA { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets Import Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("ImportType")]
        public string ImportType { get; set; }
        /// <summary>
        /// Gets or sets Import Type List.
        /// </summary>
        public List<SubTaskType> ImportTypeList { get; set; } = new List<SubTaskType>();

        /// <summary>
        /// Gets or set AllowParallelProcessing.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]
        public bool AllowParallelProcessing { get; set; }

        /// <summary>
        /// Gets or set UpdateIfBlankOrZero.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]
        public bool UpdateIfBlankOrZero { get; set; } = false;

        /// <summary>
        /// Gets or set ExcludedProcessorCount.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]
        public int ExcludedProcessorCount { get; set;}

        ///// <summary>
        ///// Gets or sets SupplementalMappingType.
        ///// </summary>
        //[OptionsetPropertyAttribute]
        //[ImportOptionsetPropertyAttribute]
        //public string SupplementalMappingType { get; set; }

        ///// <summary>
        ///// Gets or sets Supplementals.
        ///// </summary>
        //[OptionsetPropertyAttribute]
        //[ImportOptionsetPropertyAttribute]
        //public List<DASupplementConfig> Supplementals { get; set; }

        public List<DASupplementalInfo> SupplementalsInfo { get; set; }

    }
}
