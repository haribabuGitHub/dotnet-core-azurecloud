// <copyright file="PositivePay.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;    
    using System.Collections.Generic;
    using System.Runtime.InteropServices;
    using System.Xml.Serialization;

    public class PositivePay : OptionSetCommonModel
    {
        public PositivePay()
        {
            this.TaskManager = new TaskManagers();

            this.UploadId = string.Empty;
            this.ReadFileFromConfiguredPath = false;
            this.PlatformType = RuntimeInformation.IsOSPlatform(OSPlatform.Linux) ? "linux" : "windows";
        }

        [XmlIgnore]
        public TaskManagers TaskManager { get; set; }

        /// <summary>
        /// Gets or Sets Datefrom.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string Datefrom { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Date To.
        /// </summary>        
        [OptionsetPropertyAttribute]
        public string Dateto { get; set; } = string.Empty;

        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute] //sbose34 changes for RMA-100727
        public string FileName { get; set; }

        [OptionsetPropertyAttribute]
        public string Companyname { get; set; } = string.Empty;

        [OptionsetPropertyAttribute]
        public bool ManuallyChangeDateRange { get; set; }

        /// <summary>
        /// Gets or Sets Bankformat.
        /// </summary>
        [OptionsetPropertyAttribute]
        public Codes Bankformat { get; set; } = new Codes();

        /// <summary>
        /// Gets or Sets BankaccountB.
        /// </summary>
        [OptionsetPropertyAttribute]
        public List<Codes> Bankaccount { get; set; } = new List<Codes>();

        /// <summary>
        /// Gets or Sets Fileformat.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute] //sbose34 changes for RMA 100727
        public Codes Fileformat { get; set; } = new Codes();

        /// <summary>
        /// Gets or Sets Destinationreceving.
        /// </summary>
        [OptionsetPropertyAttribute]
        public Codes Destinationreceving { get; set; } = new Codes();

        /// <summary>
        /// Gets or Sets Batch Number.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string BatchNumber { get; set; }

        /// <summary>
        /// Gets or sets Import Task Type List.
        /// </summary>
        public List<SubTaskType> ImportTaskTypeList { get; set; } = new List<SubTaskType>();

        /// <summary>
        /// Gets or sets Import Task Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]
        public string ImportTaskType { get; set; } //sbose34 changes for RMA 100727
        /// <summary>
        /// Gets or sets Mode Type Code.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("ModeType")]
        
        public Codes ModeTypeA { get; set; } = new Codes(); //sbose34 changes for RMA 100727

        /// <summary>
        /// Gets or sets Import Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("ImportType")]
        public string ImportTypeA { get; set; } //sbose34 changes for RMA 100727
        /// <summary>
        /// Gets or sets Import Type List.
        /// </summary>
        public List<SubTaskType> ImportTypeList { get; set; } = new List<SubTaskType>();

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
        /// Gets or set AllowParallelProcessing.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]//sbose34 changes for RMA 100727
        public bool AllowParallelProcessing { get; set; }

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
