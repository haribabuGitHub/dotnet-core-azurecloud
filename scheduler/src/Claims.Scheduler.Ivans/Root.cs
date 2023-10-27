using Newtonsoft.Json;

namespace Claims.Scheduler.Ivans
{
    internal class Root
    {
        [JsonProperty("claimNumber")]
        public string? ClaimNumber { get; set; }
        
        [JsonProperty("producer")]
        public Producer? Producer { get; set; }

        [JsonProperty("carrierId")]
        public string? CarrierId { get; set; }
        [JsonProperty("claimsActivityCd")]
        public string? ClaimsActivityCd { get; set; }

        [JsonProperty("claimStatusCd")]
        public string? ClaimStatusCd { get; set; }

        [JsonProperty("claimStatusDt")]
        public string? ClaimsStatusDt { get; set; }
        [JsonProperty("claimReportedDt")]
        public string? ClaimReportedDt { get; set; }
        [JsonProperty("claimAddress")]
        public ClaimAddress? ClaimAddress { get; set; }
        [JsonProperty("lossDt")]
        public string? LossDt { get; set; }
        [JsonProperty("incidentDescription")]
        public string? IncidentDescription { get; set; }
        [JsonProperty("policy")]
        public Policy? Policy { get; set; }

        [JsonProperty("insured")]
        public Insured? Insured { get; set; }


        [JsonProperty("adjusterParties")]
        public List<AdjusterParty>? AdjusterParties { get; set; }

        [JsonProperty("claimantParties")]
        public List<ClaimantParty>? ClaimantParties { get; set; }

        [JsonProperty("transactionDt")]
        public string? TransactionDt { get; set; }


        public Root()
        {
            Producer objPro = new(); 
            this.CarrierId = "bFIwb3BQVnhSR0RkaHJhcVlIWXNwUT09";
            this.ClaimsActivityCd = "ADJ";
            this.Producer= objPro;
            this.TransactionDt = (DateTime.Now).ToString("yyyy-MM-dd");
        }

    }
}
