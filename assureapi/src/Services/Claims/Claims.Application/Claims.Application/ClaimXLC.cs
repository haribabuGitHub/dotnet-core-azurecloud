using Claims.Models;

namespace Claims.Application
{
#pragma warning disable S101 // Types should be named in PascalCase
    public class ClaimXLC : ViewModel
#pragma warning restore S101 // Types should be named in PascalCase
    {
        /// <summary>
        /// Gets or sets the row identifier.
        /// </summary>
        /// <value>
        /// The row identifier.
        /// </value>
        public int RowId { get; set; }

        /// <summary>
        /// Gets or sets the claim identifier.
        /// </summary>
        /// <value>
        /// The claim identifier.
        /// </value>
        public int ClaimId { get; set; }

        /// <summary>
        /// Gets or sets the spousedod.
        /// </summary>
        /// <value>
        /// The spousedod.
        /// </value>
        [DataType(DataType.Date)]
        public string SpouseDod { get; set; }

        /// <summary>
        /// Gets or sets the beneficiary name.
        /// </summary>
        /// <value>
        /// The beneficiary name.
        /// </value>
        public string BeneficiaryName { get; set; }

        /// <summary>
        /// Gets or sets the additional policies.
        /// </summary>
        /// <value>
        /// The additional policies.
        /// </value>
        public string AdditionalPolicies { get; set; }

        /// <summary>
        /// Gets or sets the spouse name.
        /// </summary>
        /// <value>
        /// The spouse name.
        /// </value>
        public string SpouseName { get; set; }

        /// <summary>
        /// Gets or sets the deceased children.
        /// </summary>
        /// <value>
        /// The deceased children.
        /// </value>
        public string DeceasedChildren { get; set; }

        /// <summary>
        /// Gets or sets the notification comments.
        /// </summary>
        /// <value>
        /// The notification comments.
        /// </value>
        public string NotificationComments { get; set; }

        /// <summary>
        /// Gets or sets the processing site code.
        /// </summary>
        /// <value>
        /// The processing site code.
        /// </value>
        public Codes ProcessingSiteCode { get; set; }

        /// <summary>
        /// Gets or sets the manner of death code.
        /// </summary>
        /// <value>
        /// The manner of death code.
        /// </value>
        public Codes MannerOfDeath { get; set; }

        /// <summary>
        /// Gets or sets the special event code.
        /// </summary>
        /// <value>
        /// The special event code.
        /// </value>
        public Codes SpecialEventCode { get; set; }

        /// <summary>
        /// Gets or sets the deceased marital status code.
        /// </summary>
        /// <value>
        /// The deceased marital status code.
        /// </value>
        public Codes DeceasedMaritalStatusCode { get; set; }

        /// <summary>
        /// Gets or sets the spouse living code.
        /// </summary>
        /// <value>
        /// The spouse living code.
        /// </value>
        public Codes SpouseLivingCode { get; set; }

        /// <summary>
        /// Gets or sets the estate probated code.
        /// </summary>
        /// <value>
        /// The estate probated code.
        /// </value>
        public Codes EstateProbatedCode { get; set; }

        /// <summary>
        /// Gets or sets the Claim Gross Amount.
        /// </summary>
        /// <value>
        /// The Claim Gross Amount.
        /// </value>
        public double ClaimGrossAmount { get; set; }

        /// <summary>
        /// Gets or sets the Claim Net Amount.
        /// </summary>
        /// <value>
        /// The Claim Net Amount.
        /// </value>
        public double ClaimNetAmount { get; set; }

        /// <summary>
        /// Gets or sets the Claim Remaining Balance.
        /// </summary>
        /// <value>
        /// The Claim Remaining Balance.
        /// </value>
        public double ClaimRemainingBalance { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [beneficiary known by caller flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [beneficiary known by caller flag]; otherwise, <c>false</c>.
        /// </value>
        public bool BenKnownByFlag { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [POE claim flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [POE claim flag]; otherwise, <c>false</c>.
        /// </value>
        public bool POEClaimFlag { get; set; }
    }

}