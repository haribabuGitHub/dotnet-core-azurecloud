// <copyright file="MMSEA.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    public class Mmsea : OptionSetCommonModel
    {
        public Mmsea()
        {
            this.TaskManager = new TaskManagers();
            this.DiaryNotification = false;
            this.DiaryNotificationToAdj = false;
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

        /// <summary>
        /// Gets or sets DiaryNotificationToAdj.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool DiaryNotificationToAdj { get; set; }

        /// <summary>
        /// Gets or sets DiaryNotification.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool DiaryNotification { get; set; }

        /// <summary>
        /// Gets or Sets Test Export.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool TestExport { get; set; }

        /// <summary>
        /// Gets or Sets Do Not Include TPOC Under Threshold.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool DoNotIncludeTPOCUnderThreshold { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool ExportOnlyPrimaryClaimant { get; set; }

        /// <summary>
        /// Gets or sets Claim Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> ClaimType { get; set; } = new List<Codes>();
    }
}
