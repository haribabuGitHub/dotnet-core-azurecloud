using Claims.Models;

namespace Claims.Application
{
    public class UnitStat : ViewModel
    {

        /// <summary>
        /// Gets or sets the UnitStatRowId.
        /// </summary>
        /// <value>The UnitStatRowId.</value>
        public int UnitStatRowId { get; set; }

        /// <summary>
        /// Gets or sets the Claim identifier.
        /// </summary>
        /// <value>The Claim identifier.</value>
        public int ClaimId { get; set; }

        /// <summary>
        /// Gets or sets the FraudClaimInd.
        /// </summary>
        /// <value>The FraudClaimInd.</value>
        public Codes FraudClaimInd { get; set; }

        /// <summary>
        /// Gets or sets the SettlementMethod.
        /// </summary>
        /// <value>The SettlementMethod.</value>
        public Codes SettlementMethod { get; set; }

        /// <summary>
        /// Gets or sets the ReserveTypeCode.
        /// </summary>
        /// <value>The ReserveTypeCode.</value>
        public Codes ReserveTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the MgndCareOrgTypeCode.
        /// </summary>
        /// <value>The MgndCareOrgTypeCode.</value>
        public Codes MgndCareOrgTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the DciValLvlCode.
        /// </summary>
        /// <value>The DciValLvlCode.</value>
        public Codes DciValLvlCode { get; set; }

        /// <summary>
        /// Gets or sets the NcciLossTypeLossCode.
        /// </summary>
        /// <value>The NcciLossTypeLossCode.</value>
        public Codes NcciLossTypeLossCode { get; set; }

        /// <summary>
        /// Gets or sets the NcciLossTypeRecovCode.
        /// </summary>
        /// <value>The NcciLossTypeRecovCode.</value>
        public Codes NcciLossTypeRecovCode { get; set; }

        /// <summary>
        /// Gets or sets the ImpairmentPercentCode.
        /// </summary>
        /// <value>The ImpairmentPercentCode.</value>
        public Codes ImpairmentPercentCode { get; set; }

        /// <summary>
        /// Gets or sets the MedExtinguishInd.
        /// </summary>
        /// <value>The MedExtinguishInd.</value>
        public bool MedExtinguishInd { get; set; }

        /// <summary>
        /// Gets or sets the ReturnToWorkInd.
        /// </summary>
        /// <value>The ReturnToWorkInd.</value>
        public bool ReturnToWorkInd { get; set; }

        /// <summary>
        /// Gets or sets the LossEventClmInd.
        /// </summary>
        /// <value>The LossEventClmInd.</value>
        public bool LossEventClmInd { get; set; }

        /// <summary>
        /// Gets or sets the AnnuityPurchAmt.
        /// </summary>
        /// <value>The AnnuityPurchAmt.</value>
        public double AnnuityPurchAmt { get; set; }

        /// <summary>
        /// Gets or sets TotGrossIncurred.
        /// </summary>
        /// <value>The TotGrossIncurred.</value>
        public double TotGrossIncurred { get; set; }

        /// <summary>
        /// Gets or sets the CatastropheNBR.
        /// </summary>
        /// <value>The CatastropheNBR.</value>
        public string CatastropheNBR { get; set; }

        /// <summary>
        /// Gets or sets the DateAttyFormRecvd.
        /// </summary>
        /// <value>The DateAttyFormRecvd.</value>
        [DataType(DataType.Date)]
        public string DateAttyFormRecvd { get; set; }

        /// <summary>
        /// Gets or sets the AttyAuthRep.
        /// </summary>
        /// <value>The AttyAuthRep.</value>
        public bool AttyAuthRep { get; set; }

        /// <summary>
        /// Gets or sets the DisputedCaseFlag.
        /// </summary>
        /// <value>The DisputedCaseFlag.</value>
        public bool DisputedCaseFlag { get; set; }

        /// <summary>
        /// Gets or sets the LumpSumInd.
        /// </summary>
        /// <value>The LumpSumInd.</value>
        public bool LumpSumInd { get; set; }

        /// <summary>
        /// Gets or sets PrevWCFlag.
        /// </summary>
        /// <value>The PrevWCFlag.</value>
        public bool PrevWCFlag { get; set; }

        /// <summary>
        /// Gets or sets PrevWCDate.
        /// </summary>
        /// <value>The PrevWCDate.</value>
        [DataType(DataType.Date)]
        public string PrevWCDate { get; set; }

        /// <summary>
        /// Gets or sets PrevWCDesc.
        /// </summary>
        /// <value>The PrevWCDesc.</value>
        public string PrevWCDesc { get; set; }

    }
}