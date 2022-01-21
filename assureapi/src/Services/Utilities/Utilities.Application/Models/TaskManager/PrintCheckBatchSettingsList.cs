// <copyright company="DXC" file="PrintCheckBatchSettingsList.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "ResultMessage")]
    public class PrintCheckBatchSettingsList : ViewModel
    {
        /// <summary>
        /// Gets or sets the MSG status.
        /// </summary>
        /// <value>
        /// The MSG status.
        /// </value>
        [XmlElement(ElementName = "MsgStatus")]
        public PCBMsgStatus MsgStatus { get; set; }


        /// <summary>
        /// Gets or sets the document.
        /// </summary>
        /// <value>
        /// The document.
        /// </value>
        [XmlElement(ElementName = "Document")]
        public PCBDocument Document { get; set; }
    }

    [XmlRoot(ElementName = "MsgStatus")]
    public class PCBMsgStatus
    {
        [XmlElement(ElementName = "MsgStatusCd")]
        public string MsgStatusCd { get; set; }
    }

    [XmlRoot(ElementName = "AccountList")]
    public class AccountList
    {
        [XmlElement(ElementName = "ACCOUNT_ID")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the label.
        /// </summary>
        /// <value>
        /// The label.
        /// </value>
        [XmlElement(ElementName = "ACCOUNT_NAME")]
        public string Label { get; set; }
    }

    [XmlRoot(ElementName = "Account")]
    public class Account
    {
        /// <summary>
        /// Gets or sets the account list.
        /// </summary>
        /// <value>
        /// The account list.
        /// </value>
        [XmlElement(ElementName = "AccountList")]
        public List<AccountList> AccountList { get; set; }
    }

    [XmlRoot(ElementName = "StockList")]
    public class StockList
    {
        [XmlElement(ElementName = "STOCK_ID")]
        public string Value { get; set; }

        [XmlElement(ElementName = "STOCK_NAME")]
        public string Label { get; set; }
    }

    [XmlRoot(ElementName = "Stock")]
    public class Stock
    {
        [XmlElement(ElementName = "StockList")]
        public List<StockList> StockList { get; set; }
    }

    public class ListData
    {
        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the label.
        /// </summary>
        /// <value>
        /// The label.
        /// </value>
        public string Label { get; set; }
    }

    [XmlRoot(ElementName = "DistributionType")]
    public class DistributionType
    {
        [XmlElement(ElementName = "DistributionTypeId")]
        public string Value { get; set; }

        [XmlElement(ElementName = "DistributionTypeDesc")]
        public string Label { get; set; }
    }

    [XmlRoot(ElementName = "DistributionTypes")]
    public class DistributionTypes
    {
        [XmlElement(ElementName = "DistributionType")]
        public List<DistributionType> DistributionType { get; set; }
    }

    [XmlRoot(ElementName = "BankAccountList")]
    public class BankAccountList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BankAccountList"/> class.
        /// </summary>
        public BankAccountList()
        {
            this.AccountId = string.Empty;
            this.EFTDistributionType = string.Empty;
            this.OrghierarchyLevelPre = string.Empty;
            this.Account = new Account();
            this.Stock = new Stock();
            this.DistributionTypes = new DistributionTypes();
        }

        [XmlElement(ElementName = "AccountId")]
        public string AccountId { get; set; }

        [XmlElement(ElementName = "Account")]
        public Account Account { get; set; }

        [XmlElement(ElementName = "Stock")]
        public Stock Stock { get; set; }

        [XmlElement(ElementName = "DistributionTypes")]
        public DistributionTypes DistributionTypes { get; set; }

        [XmlElement(ElementName = "EFTDistributionType")]
        public string EFTDistributionType { get; set; }

        [XmlElement(ElementName = "OrghierarchyLevelPre")]
        public string OrghierarchyLevelPre { get; set; }
    }

    [XmlRoot(ElementName = "Document")]
    public class PCBDocument
    {
        [XmlElement(ElementName = "BankAccountList")]
        public BankAccountList BankAccountList { get; set; }
    }
}
