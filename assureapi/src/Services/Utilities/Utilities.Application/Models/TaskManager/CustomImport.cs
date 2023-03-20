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
        [ImportOptionsetPropertyAttribute]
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


        [ImportOptionsetPropertyAttribute] //sbose34 changes for RMA 100727
        public Codes FileFormat { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets ImportTypeList.
        /// </summary>
        public List<SubTaskType> ImportTypeList { get; set; }

        /// <summary>
        /// Gets or sets ImportTypeA.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("ImportType")]
        public string ImportTypeA { get; set; } 

        /// <summary>
        /// Gets or sets ModetypeA
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("ModeType")]
        public Codes ModeTypeA { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets FileName.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]
        public string FileName { get; set; } //sbose34 added for RMA 100727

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
        /// Gets or set DiaryNotification.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]//sbose34 changes for RMA 100727
        public bool DiaryNotification { get; set; } = false;

        /// <summary>
        /// Gets or set AllowParallelProcessing.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]//sbose34 changes for RMA 100727
        public bool AllowParallelProcessing { get; set; } = false;

    }
}
