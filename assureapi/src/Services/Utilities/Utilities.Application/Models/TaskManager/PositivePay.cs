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
        /// 
        /// </summary>
        public string Datefrom { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Date To.
        /// </summary>        
        public string Dateto { get; set; } = string.Empty;
        public string Filename { get; set; } = string.Empty;
        public string Companyname { get; set; } = string.Empty;
        public bool ManuallyChangeDateRange { get; set; }

        /// <summary>
        /// Bankformat
        /// </summary>
        public Codes Bankformat { get; set; } = new Codes();

        /// <summary>
        /// BankaccountA
        /// </summary>
        public Codes BankaccountA { get; set; } = new Codes();

        /// <summary>
        /// BankaccountB
        /// </summary>
        public List<Codes> BankaccountB { get; set; } = new List<Codes>();

        /// <summary>
        /// Fileformat
        /// </summary>
        public Codes Fileformat { get; set; } = new Codes();

        /// <summary>
        /// Destinationreceving
        /// </summary>
        public Codes Destinationreceving { get; set; } = new Codes();

    }
}
