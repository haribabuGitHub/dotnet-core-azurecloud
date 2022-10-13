// <copyright file="MMSEA.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    public class MMSEA : OptionSetCommonModel
    {
        public MMSEA()
        {
            this.TaskManager = new TaskManagers();
        }

        [XmlIgnore]
        public TaskManagers TaskManager { get; set; }

        /// <summary>
        /// Gets or Sets FileName.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets RREId.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string RREId { get; set; } 

        /// <summary>
        /// Gets or Sets FileFormat.
        /// </summary>
        [OptionsetPropertyAttribute]
        public Codes FileFormat { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets RREId List.
        /// </summary>
        public List<SubTaskType> RREIdList { get; set; } = new List<SubTaskType>();

        /// <summary>
        /// Gets or Sets FileName.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string ImportFile { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets TINImportFile.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string TINImportFile { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets DoNotSendDiaryNotification.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool DoNotSendDiaryNotification { get; set; } 

        /// <summary>
        /// Gets or Sets SendDiaryToAdjuster.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool SendDiaryToAdjuster { get; set; }

        /// <summary>
        /// Gets or Sets SendDiaryToOthUsers.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool SendDiaryToOthUsers { get; set; } 

        /// <summary>
        /// Gets or Sets SelectUsers.
        /// </summary>
        [OptionsetPropertyAttribute]
        public Codes SelectUsers { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets Import Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string ImportTypeA { get; set; }

        /// <summary>
        /// Gets or sets Import Task Type List.
        /// </summary>
        public List<SubTaskType> ImportTaskTypeList { get; set; } = new List<SubTaskType>();

        /// <summary>
        /// Gets or sets Import Type List.
        /// </summary>
        public List<SubTaskType> ImportTypeList { get; set; } = new List<SubTaskType>();

        /// <summary>
        /// Gets or sets Import Task Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string ImportTaskType { get; set; }

        /// <summary>
        /// Gets or sets Mode Type Code.
        /// </summary>
        [OptionsetPropertyAttribute]
        public Codes ModeTypeA { get; set; } = new Codes();
    }
}
