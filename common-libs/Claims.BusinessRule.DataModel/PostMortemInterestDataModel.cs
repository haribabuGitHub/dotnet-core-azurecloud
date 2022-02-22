namespace Claims.BusinessRule.DataModel
{
    /// <summary>
    /// Post Mortem Interest Data Model
    /// </summary>
    /// <seealso cref="Riskmaster.BusinessRule.DataModel.RuleEngineBaseModel" />
    public class PostMortemInterestDataModel : RuleEngineBaseModel
    {
        public string ReturnMessages { get; set; }
        public string RuleId { get; set; }
        public string InsuredName { get; set; }
        public string BeneficiaryName { get; set; }
        public string Site { get; set; }
        public string Region { get; set; }
        public string CompanyId { get; set; }
        public string PolicyEdition { get; set; }
        public int PolicyRate { get; set; }
        public string PolicyIssueDate { get; set; }
        public string DateOfDeath { get; set; }
        public string EffDate { get; set; }
        public string NotifyDate { get; set; }
        public string ProofOfDeathDate { get; set; }
        public string ProofOfLossDate { get; set; }
        public double BenefitAmount { get; set; }
        public double TotalDeathBenefitAmount { get; set; }
        public string IssueState { get; set; }
        public string InsuredResidentState { get; set; }
        public string BeneficiaryResidentState { get; set; }
        public int SwitchInterestOverrides { get; set; }
        public double PMIOverrideRate { get; set; }
        public string PMIOverrideStartDate { get; set; }
        public string PMIOverrideEndDate { get; set; }
        public double PMIOverrideAmt { get; set; }
        public string ProductType { get; set; }
        public int Vannuity { get; set; }
    }
}
