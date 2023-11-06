namespace Utilities.Application.Models
{
    using System.Collections.Generic;
    using Utilities.Application.Models.BRSSettings;

    public class BrsSettingsModel : ViewModel
    {
        public List<Option> AvailableBillPaymentFields { get; set; }
        public List<Option> AddedBillPaymentFields { get; set; }
        [Mapping(rmARef = "/Instance/Document/Settings/GenEOBCodeFlag")]
        public bool ChkGenEOBCodeFlag { get; set; }
        [Mapping(rmARef = "/Instance/Document/Settings/DiscOnSchdFlag")]
        public bool ChkDiscOnSchdFlag { get; set; }
        [Mapping(rmARef = "/Instance/Document/Settings/DiscOnBillFlag")]
        public bool ChkDiscOnBillFlag { get; set; }
        [Mapping(rmARef = "/Instance/Document/Settings/Disc2ndSchdFlag")]
        public bool ChkDisc2ndSchdFlag { get; set; }
        [Mapping(rmARef = "/Instance/Document/Settings/DupSplitsFlag")]
        public bool ChkDupSplitsFlag { get; set; }
        [Mapping(rmARef = "/Instance/Document/Settings/DupSplitsCriteria", RowNodeName = "option")]
        public List<Dictionary<string, object>> DupSplitsCriteriaList { get; set; }
        [Mapping(rmARef = "/Instance/Document/Settings/DupSplitsCriteriaType")]
        public string DupSplitsCriteriaType { get; set; }
        [Mapping(rmARef = "/Instance/Document/Settings/KeepOnNext")]
        public string KeepOnNext { get; set; }
    }
}