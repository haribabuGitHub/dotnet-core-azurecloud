// <copyright company="CSC" file="POSITIVE_PAY.cs">
// Copyright © 2017, CSC
// [Copyright]
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using System.Data;
    using System.Xml.Serialization;

    /// <summary>
    /// Gets or sets the user view.
    /// </summary>
    public class POSITIVE_PAY
    {
        /// <summary>
        /// Read Destination_City.
        /// </summary>
        private string destcity = string.Empty;

        /// <summary>
        /// Read File_Format.
        /// </summary>
        private string fileformat = string.Empty;

        /// <summary>
        /// Read Company_Name.
        /// </summary>
        private string companyname = string.Empty;

        /// <summary>
        /// Read From_Date.
        /// </summary>
        private string fromdate = string.Empty;

        /// <summary>
        /// Read To_Date.
        /// </summary>
        private string todate = string.Empty;

        /// <summary>
        /// Read Account_ID.
        /// </summary>
        private string accountId = string.Empty;

        /// <summary>
        /// Read AccountLen.
        /// </summary>
        private string accountLen = string.Empty;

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
        public string AccountLen
        {
            get
            {
                return this.accountLen;
            }

            set
            {
                this.accountLen = value;
            }
        }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string BankFormat { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string Account_ID
        {
            get
            {
                return this.accountId;
            }

            set
            {
                this.accountId = value;
            }
        }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public int ManuallyChangeDateRange { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string From_Date
        {
            get
            {
                return this.fromdate;
            }

            set
            {
                this.fromdate = value;
            }
        }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string To_Date
        {
            get
            {
                return this.todate;
            }

            set
            {
                this.todate = value;
            }
        }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string Target_File { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string Company_Name
        {
            get
            {
                return this.companyname;
            }

            set
            {
                this.companyname = value;
            }
        }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string File_Format
        {
            get
            {
                return this.fileformat;
            }

            set
            {
                this.fileformat = value;
            }
        }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        [XmlIgnore]
        public LOBModel Destination_City_Obj { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        [XmlIgnore]
        public LOBModel Single_Acc_Obj { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        public string Destination_City
        {
            get
            {
                return this.destcity;
            }

            set
            {
                this.destcity = value;
            }
        }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        [XmlIgnore]
        public string Dateformat { get; set; }

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        [XmlIgnore]
        public List<LOBModel> Account_ID_Obj { get; set; }
    }
}