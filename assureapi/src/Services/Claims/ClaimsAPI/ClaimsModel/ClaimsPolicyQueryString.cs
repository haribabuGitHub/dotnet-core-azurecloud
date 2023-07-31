namespace Claims.API.ClaimsModel
{
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Claims policy query string data.
    /// </summary>
    public class ClaimsPolicyQueryString
    {
        /// <summary>
        /// Gets or sets the date of loss.
        /// </summary>
        /// <value>
        /// The date of loss.
        /// </value>
        [FromQuery(Name = "dateofloss")]
        public string DateOfLoss { get; set; }

        /// <summary>
        /// Gets or sets the downloaded policy identifier.
        /// </summary>
        /// <value>
        /// The downloaded policy identifier.
        /// </value>
        [FromQuery(Name = "downloadedpolicyid")]
        public int DownloadedPolicyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is add policy insured as claimant.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is add policy insured as claimant; otherwise, <c>false</c>.
        /// </value>
        [FromQuery(Name = "isAddPolicyInsuredAsClaimant")]
        public bool isAddPolicyInsuredAsClaimant { get; set; }

        /// <summary>
        /// Gets or sets the policy currency.
        /// </summary>
        /// <value>
        /// The policy currency.
        /// </value>
        [FromQuery(Name = "PolicyCurrency")]
        public string PolicyCurrency { get; set; }

        /// <summary>
        /// Gets or sets the policy download source.
        /// </summary>
        /// <value>
        /// The policy download source.
        /// </value>
        [FromQuery(Name = "PolicyDownloadSource")]
        public string PolicyDownloadSource { get; set; }

        /// <summary>
        /// Gets or sets the policy lob code.
        /// </summary>
        /// <value>
        /// The policy lob code.
        /// </value>
        [FromQuery(Name = "PolicyLobCode")]
        public string PolicyLobCode { get; set; }

        /// <summary>
        /// Gets or sets the name of the policy.
        /// </summary>
        /// <value>
        /// The name of the policy.
        /// </value>
        [FromQuery(Name = "PolicyName")]
        public string PolicyName { get; set; }

        /// <summary>
        /// Gets or sets the policy number.
        /// </summary>
        /// <value>
        /// The policy number.
        /// </value>
        [FromQuery(Name = "PolicyNumber")]
        public string PolicyNumber { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        [FromQuery(Name = "source")]
        public string Source { get; set; }
    }
}
