using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Claims.BusinessRule.DataModel
{
    public class SuperFundModel : RuleEngineBaseModel
    {
      
        public string BenefitStartDate { get; set; }

        public string BenefitEndDate { get; set; }

        public string PaymentPrintDate { get; set; }
    
        public double PaymentAmount { get; set; }

    public string ClaimState { get; set; }
        public string ClaimCountry { get; set; }
        public double SGCRate { get; set; }
        public string EmpDOB { get; set; }

        public string PaymentBenfitStartDate { get; set; }
        public string PaymentBenfitEndDate { get; set; }
        public bool TFNProvidedToProvider { get; set; }
        public bool EmployerSuperFundContribution { get; set; }

    }
}
