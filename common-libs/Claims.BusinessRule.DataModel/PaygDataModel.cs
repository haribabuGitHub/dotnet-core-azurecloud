using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Claims.BusinessRule.DataModel
{
    public class PaygDataModel : RuleEngineBaseModel
    {
        public enum PaymentScheduleType : int
        {
            Daily = 0,
            Weekly = 1,
            BiWeekly = 2,
            Monthly = 3,
            Yearly = 4
        }

        public string PaymentDate { get; set; }
        public int PaymentSchedule { get; set; }
        public int ClaimId { get; set; }
        
        public double PaymentAmount { get; set; }
        public double WeeklyPaymentAmount { get; set; }
        public bool ThresholdClaimed { get; set; }
        public bool ResidentFlag { get; set; }
        public string MedicalLevyShortCode { get; set; }

        public bool TFNProvided { get; set; }
        public bool SFSSComponentApplicable { get; set; }
        public bool HelpSSLTSLComponentApplicable { get; set; }

        public string FiscalYear { get; set; }
        public bool MedicareExemptionFull { get; set; }

        public bool MedicareExemptionHalf { get; set; }
    }
}
