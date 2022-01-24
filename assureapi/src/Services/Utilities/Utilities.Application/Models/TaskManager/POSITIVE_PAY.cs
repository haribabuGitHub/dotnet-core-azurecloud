// <copyright company="CSC" file="POSITIVE_PAY.cs">
// Copyright © 2017, CSC
// [Copyright]
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// Gets or sets the user view.
    /// </summary>
    public class PositivePay
    {
        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        /// <value>
        /// The is tab view.
        /// </value>
        [XmlIgnore]
        public string OptionSetName { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        [XmlIgnore]
        public string OptionsetId { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        [XmlIgnore]
        public string FileData { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string Positive_Pay_Type { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string AccountLen { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string BankFormat { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string Account_ID { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public int ManuallyChangeDateRange { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string From_Date { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string To_Date { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string Target_File { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string Company_Name { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string File_Format { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        [XmlIgnore]
        public LobModel Destination_City_Obj { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        [XmlIgnore]
        public LobModel Single_Acc_Obj { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string Destination_City { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        [XmlIgnore]
        public string Dateformat { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        [XmlIgnore]
        public List<LobModel> Account_ID_Obj { get; set; }
    }
}