// <copyright file="CustomImport.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Claims.Models;

    public class CustomImport : OptionSetCommonModel
    {
        public CustomImport()
        {
            this.TaskManager = new TaskManagers();
            this.OptionSetName = string.Empty;
        }
        [XmlIgnore]
        public TaskManagers TaskManager { get; set; }

        /// <summary>
        /// Gets or sets Import Task Type Code.
        /// </summary>       
        public List<SubTaskType> ImportTaskTypeList { get; set; }

        /// <summary>
        /// Gets or sets Import Task Type Code.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string ImportTaskType { get; set; }

        /// <summary>
        /// Gets or sets FileFormatList.
        /// </summary>
        public List<SubTaskType> FileFormatList { get; set; }

        /// <summary>
        /// Gets or Sets FileFormatA.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string FileFormatA { get; set; }

        /// <summary>
        /// Gets or sets ImportTypeList.
        /// </summary>
        public List<SubTaskType> ImportTypeList { get; set; }

        /// <summary>
        /// Gets or sets ImportTypeA.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string ImportTypeA { get; set; }

        /// <summary>
        /// Gets or sets Modetype.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string ModeType { get; set; }

        /// <summary>
        /// Gets or sets ModetypeA
        /// </summary>
        [OptionsetPropertyAttribute]
        public Codes ModeTypeA { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets FileName.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets Medical Transaction Type Code.
        /// </summary>
        public List<SubTaskType> MedTransactionTypeList { get; set; } = new List<SubTaskType>();

    }
}
