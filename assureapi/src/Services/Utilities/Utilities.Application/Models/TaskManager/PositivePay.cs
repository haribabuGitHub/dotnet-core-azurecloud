// <copyright file="PositivePay.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;    
    using System.Collections.Generic;
    using System.Xml.Serialization;

    public class PositivePay : OptionSetCommonModel
    {
        public PositivePay()
        {
            this.TaskManager = new TaskManagers();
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
        public string Filename { get; set; } = string.Empty;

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
        public string ImportTaskType { get; set; }
        /// <summary>
        /// Gets or sets Mode Type Code.
        /// </summary>
        [OptionsetPropertyAttribute]
        public Codes ModeTypeA { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets Import Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        public string ImportTypeA { get; set; }
        /// <summary>
        /// Gets or sets Import Type List.
        /// </summary>
        public List<SubTaskType> ImportTypeList { get; set; } = new List<SubTaskType>();


    }
}
