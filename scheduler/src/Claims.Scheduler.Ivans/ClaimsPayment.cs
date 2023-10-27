using Newtonsoft.Json;

namespace Claims.Scheduler.Ivans
{
    internal class ClaimsPayment
    {
        [JsonProperty("checkNumber")]
        public string? CheckNumber { get; set; }

        [JsonProperty("claimsPartyReferenceIdentifier")]
        public string? ClaimsPartyReferenceIdentifier { get; set; }

        [JsonProperty("payee")]
        public Payee? Payee { get; set; }

        [JsonProperty("paymentDesc")]
        public string? PaymentDesc { get; set; }

        [JsonProperty("paymentDt")]
        public string? PaymentDt { get; set; }

        [JsonProperty("paymentTypeCd")]
        public string? PaymentTypeCd { get; set; }

        [JsonProperty("totalPaymentAmount")]
        public double? TotalPaymentAmount { get; set; }

    }
}
