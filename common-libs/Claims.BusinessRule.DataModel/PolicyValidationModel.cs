namespace Claims.BusinessRule.DataModel
{
    /// <summary>
    /// Policy Validation Data Model.
    /// </summary>
    public class PolicyValidationModel : RuleEngineBaseModel
    {
        /// <summary>
        /// Gets or sets the Policy Model.
        /// </summary>
        public PolicyModel PolicyModel { get; set; }
        /// <summary>
        /// Gets or sets the Claim Model.
        /// </summary>
        public ClaimModel ClaimModel { get; set; }
    }

    public class PolicyModel
    {
        /// <summary>
        /// Gets or sets the Policy Cancel Date.
        /// </summary>
        public string CancelDate { get; set; }
        /// <summary>
        /// Gets or sets the Policy Status Code.
        /// </summary>
        public string PolicyStatusCode { get; set; }
        /// <summary>
        /// Gets or sets the Primary Policy Flag.
        /// </summary>
        public bool PrimaryPolicyFlg { get; set; }
        /// <summary>
        /// Gets or sets the Trigger Claim Flag.
        /// </summary>
        public bool TriggerClaimFlag { get; set; }
        /// <summary>
        /// Gets or Sets Policy LOB.
        /// </summary>
        public string PolicyLOB { get; set; }
    }
    public class ClaimModel
    {
        /// <summary>
        /// Gets or sets ths Claim Date.
        /// </summary>
        public string ClaimDate { get; set; }
        /// <summary>
        /// Gets or sets the Event date.
        /// </summary>
        public string EventDate { get; set; }
        /// <summary>
        /// Gets or Sets Claim LOB.
        /// </summary>
        public string ClaimPolicyLOB { get; set; }
    }
}

