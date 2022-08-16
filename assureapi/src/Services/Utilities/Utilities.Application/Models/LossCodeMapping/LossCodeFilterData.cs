using Microsoft.AspNetCore.Mvc;

namespace Utilities.Application.Models
{
    /// <summary>
    /// Loss code filter search model. 
    /// </summary>
    public class LossCodeFilterData
    {
        [FromQuery(Name = "policyClaimLob")]
        public string PolicyClaimLob { get; set; }

        [FromRoute(Name = "policySystemId")]
        public string PolicySystemID { get; set; }

        [FromQuery(Name = "policySystemLossCode")]
        public string PolicySystemLossCode { get; set; }

        [FromQuery(Name = "coverageType")]
        public string CoverageType { get; set; }

        [FromQuery(Name = "sPolicyTypeID")]
        public string PolicySystemTypeID { get; set; }

        [FromQuery(Name = "isInternalLossType")]
        public bool IsInternalLossType { get; set; }

        [FromQuery(Name = "usePolicyInterface")]
        public bool UsePolicyInterface { get; set; }

    }
}
