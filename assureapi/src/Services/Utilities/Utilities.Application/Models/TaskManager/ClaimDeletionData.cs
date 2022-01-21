
namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "ClaimDeletion")]
    public class ClaimDeletionData : OptionSetCommonModel
    {
        /// <summary>
        /// TaskManager.
        /// </summary>
        [XmlIgnore]
        public TaskManagers TaskManager { get; set; }

        [XmlElement(ElementName = "optionSetName")]
        public new string OptionSetName { get; set; }

        [XmlElement(ElementName = "selectedlob")]
        public int SelectedLob { get; set; }

        [XmlElement(ElementName = "claimstatus")]
        public List<Claimstatus> ClaimStatus { get; set; }

        [XmlElement(ElementName = "retainClaimAfter")]
        public int RetainClaimAfter { get; set; }

        [XmlElement(ElementName = "retainClaimAfterforMinor")]
        public object RetainClaimAfterForMinor { get; set; }

        [XmlElement(ElementName = "deleteonlynotes")]
        public bool DeleteOnlyNotes { get; set; }

        [XmlElement(ElementName = "resetdocumet")]
        public bool ResetDocumet { get; set; }

        [XmlElement(ElementName = "selecteddeletionoperator")]
        public string SelectedDeletionOperator { get; set; }

        [XmlElement(ElementName = "markclaimdeletiondate")]
        public string MarkClaimDeletionDate { get; set; }

        [XmlElement(ElementName = "pathforfilelisting")]
        public object PathforFileListing { get; set; }

        [XmlElement(ElementName = "markclaimdeletion")]
        public bool MarkClaimDeletion { get; set; }

        [XmlElement(ElementName = "resetmarkclaim")]
        public bool ResetMarkClaim { get; set; }

        [XmlElement(ElementName = "deletemarkclaim")]
        public bool DeleteMarkClaim { get; set; }

        [XmlElement(ElementName = "reset")]
        public bool Reset { get; set; }

        public List<ListDataBindModel> LobList { get; set; }

        public List<ListDataBindModel> MarkClaimForDeletionList { get; set; }
    }
}
