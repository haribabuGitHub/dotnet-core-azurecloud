namespace Claims.BusinessRule.DataModel
{
    public class CalculateGstModel : RuleEngineBaseModel
    {
        public double FundsAmt { get; set; }
        public bool GSTIncluded { get; set; }
        public double GSTRate { get; set; }


        public double ITCPayee { get; set; }
        public double ExcessInsurance { get; set; }

        public double GSTAmt { get; set; }

        public double ITCPayor { get; set; }
   
        public double ITCPayeeAmt { get; set; }
        public double ITCPayorAmt { get; set; }
    }
    
}
