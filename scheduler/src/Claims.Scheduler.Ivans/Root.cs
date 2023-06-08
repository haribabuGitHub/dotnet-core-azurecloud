namespace Claims.Scheduler.Ivans
{
    internal class Root
    {
        public List<AdjusterParty> ? AdjusterParties { get; set; }
        public string? AgencyId { get; set; }
        public string? CarrierId { get; set; }
        public string? ClaimsActivityCd { get; set; }
        public ClaimAddress ? ClaimAddress { get; set; }
        public string ? ClaimNumber { get; set; }
        public List<ClaimsPayment>? ClaimsPayment { get; set; }
        public string ? ClaimReportedDt { get; set; }
        public string ? ClaimStatusCd { get; set; }
        public string? ClaimStatusDt { get; set; }
        public List<ClaimantParty>? ClaimantParties { get; set; }
        public string? IncidentDescription { get; set; }
        public Insured? Insured { get; set; }
        public string? LitigationStatusCd { get; set; }
        public string? LossDt { get; set; }
        public string? Notes { get; set; }
        public Policy? Policy { get; set; }
        public List<ReserveAdjustment> ? ReserveAdjustments  { get; set; }      
        public string?  TransactionDt { get; set; }

    }
}
