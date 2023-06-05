namespace Claims.Scheduler.Ivans
{
    internal class ClaimsPayment
    {
        public string ? CheckNumber { get; set; }
        public string ? ClaimsPartyReferenceIdentifier { get; set; }                
        public Payee ? Payee { get; set; }
        public string ? PaymentDesc { get; set; }
        public string ? PaymentDt { get; set; }
        public string ? PaymentTypeCd { get; set; }
        public double ? TotalPaymentAmount { get; set; }
        
    }
}
