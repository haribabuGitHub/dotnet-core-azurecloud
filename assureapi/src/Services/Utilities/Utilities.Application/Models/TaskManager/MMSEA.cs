// <copyright file="MMSEA.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;
    using System.Collections.Generic;
    using System.Runtime.InteropServices;
    using System.Xml.Serialization;
    public class Mmsea : OptionSetCommonModel
    {
        public Mmsea()
        {
            this.TaskManager = new TaskManagers();
            this.UploadId = string.Empty;
            this.ReadFileFromConfiguredPath = false;
            this.PlatformType = RuntimeInformation.IsOSPlatform(OSPlatform.Linux) ? "linux" : "windows";
        }

        [XmlIgnore]
        public TaskManagers TaskManager { get; set; }

        /// <summary>
        /// Gets or Sets FileName.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute] //sbose34 changes for RMA-100727
        public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets RREId.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty]
        public string RREId { get; set; }

        /// <summary>
        /// Gets or Sets FileFormat.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute] //sbose34 changes for RMA-100727
        public Codes FileFormat { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets RREId List.
        /// </summary>
        public List<SubTaskType> RREIdList { get; set; } = new List<SubTaskType>();

         /// <summary>
        /// Gets or sets Import Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("ImportType")] // sboe34 changes for RMA 100727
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
        [ImportOptionsetPropertyAttribute] //sbose34 changes for RMA 100727
        public string ImportTaskType { get; set; }

        /// <summary>
        /// Gets or sets Mode Type Code.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("ModeType")] //sbose34 changes for RMA 100727
        public Codes ModeTypeA { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets MigrationImport.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]//sbose34 changes for RMA 100727
        public bool MigrationImport { get; set; } = false;

        /// <summary>
        /// Gets or set ByPassActivityLogs.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]//sbose34 changes for RMA 100727
        public bool ByPassActivityLogs { get; set; } = true;

        /// <summary>
        /// Gets or set ByPassScriptEditor.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]//sbose34 changes for RMA 100727

        public bool BypassScriptEditor { get; set; } = true;

        /// <summary>
        /// Gets or set PerformDataVerification.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]//sbose34 changes for RMA 100727
        public bool PerformDataVerification { get; set; } = false;

        /// <summary>
        /// Gets or set DiaryNotificationtoAdjuster.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]//sbose34 changes for RMA 100727
        public bool DiaryNotificationToAdj { get; set; } = false;

        /// <summary>
        /// Gets or set DiaryNotificationToUser.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]//psable changes for RMA 105193
        public bool DiaryNotificationToUser { get; set; } = false;


        /// <summary>
        /// Gets or set DiaryUser.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]//psable changes for RMA 105193
        public List<UserGroup> DiaryUser { get; set; }

        /// <summary>
        /// Gets or set AllowParallelProcessing.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]//sbose34 changes for RMA 100727
        public bool AllowParallelProcessing { get; set; }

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

        /// <summary>
        /// Gets or set ExcludedProcessorCount.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]
        public int ExcludedProcessorCount { get; set;}


        /// <summary>
        /// Gets or sets UploadId.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty]
        public string UploadId { get; set; }

        /// <summary>
        /// Gets or sets Platform Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string PlatformType { get; set; }

        /// <summary>
        /// Gets or sets check box.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool ReadFileFromConfiguredPath { get; set; }
    }
}
