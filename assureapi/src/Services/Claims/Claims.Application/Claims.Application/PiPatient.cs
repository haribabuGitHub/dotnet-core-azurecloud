namespace Claims.Application
{
    using Claims.Models;
    using System.Collections.Generic;

    public class PiPatient : PersonInvolved
    {
        public List<Codes> DiagnosisListicd10 { get; set; }
        public Patient Patient { get; set; }
        public List<Codes> DiagnosisListVCodes { get; set; }
    }

}