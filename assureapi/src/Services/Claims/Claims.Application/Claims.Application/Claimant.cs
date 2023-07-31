namespace Claims.Application
{

    using Claims.Models;
    using System.Collections.Generic;

    public class Claimant : ViewModel
    {
#pragma warning disable CS0108 // Member hides inherited member; missing new keyword
        public string Action { get; set; }
#pragma warning restore CS0108 // Member hides inherited member; missing new keyword

        /// <summary>
        /// Gets or sets the adjuster e identifier.]
        /// </summary>
        /// <value>
        /// The adjuster e identifier.
        /// </value>
        public Lookups AdjusterEId { get; set; }

        /// <summary>
        /// Gets or sets the attorney eid.
        /// </summary>
        /// <value>
        /// The attorney eid.
        /// </value>
        public Lookups AttorneyEid { get; set; }

        /// <summary>
        /// Gets or sets the attorney entity.
        /// </summary>
        /// <value>
        /// The attorney entity.
        /// </value>
        [LookUpType(LookUpType.EntityLookup)]
        public Entity AttorneyEntity { get; set; }

        /// <summary>
        /// Gets or sets the claim amount.
        /// </summary>
        /// <value>
        /// The claim amount.
        /// </value>
        public double ClaimAmount { get; set; }

        /// <summary>
        /// Gets or sets the claimant eid.
        /// </summary>
        /// <value>
        /// The claimant eid.
        /// </value>
        public Lookups ClaimantEid { get; set; }

        /// <summary>
        /// Gets or sets the claimant entity.
        /// </summary>
        /// <value>
        /// The claimant entity.
        /// </value>
        [LookUpType(LookUpType.EntityLookup)]
        public Entity ClaimantEntity { get; set; }

        /// <summary>
        /// Gets or sets the claimant number.
        /// </summary>
        /// <value>
        /// The claimant number.
        /// </value>
        public int ClaimantNumber { get; set; }

        /// <summary>
        /// Gets or sets the claimant row identifier.
        /// </summary>
        /// <value>
        /// The claimant row identifier.
        /// </value>
        public int ClaimantRowId { get; set; }

        /// <summary>
        /// Gets or sets the claimant status code.
        /// </summary>
        /// <value>
        /// The claimant status code.
        /// </value>
        public Codes ClaimantStatusCode { get; set; }

        /// <summary>
        /// Gets or sets the claimant type code.
        /// </summary>
        /// <value>
        /// The claimant type code.
        /// </value>
        public Codes ClaimantTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the claim identifier.
        /// </summary>
        /// <value>
        /// The claim identifier.
        /// </value>
        public int ClaimId { get; set; }

        /// <summary>
        /// Gets or sets the comments.
        /// </summary>
        /// <value>
        /// The comments.
        /// </value>
        public string Comments { get; set; }

        /// <summary>
        /// Gets or sets the damage description.
        /// </summary>
        /// <value>
        /// The damage description.
        /// </value>
        public string DamageDescription { get; set; }

        /// <summary>
        /// Gets or sets the date of death.
        /// </summary>
        /// <value>
        /// The date of death.
        /// </value>
        [DataType(DataType.Date)]
        public string DateOfDeath { get; set; }

        /// <summary>
        /// Gets or sets the disability code.
        /// </summary>
        /// <value>
        /// The disability code.
        /// </value>
        public Codes DisabilityCode { get; set; }

        /// <summary>
        /// Gets or sets the hospitals.
        /// </summary>
        /// <value>
        /// The hospitals.
        /// </value>
        public List<Lookups> Hospitals { get; set; }

        /// <summary>
        /// Gets or sets the HTML comments.
        /// </summary>
        /// <value>
        /// The HTML comments.
        /// </value>
        public string HTMLComments { get; set; }

        /// <summary>
        /// Gets or sets the injury description.
        /// </summary>
        /// <value>
        /// The injury description.
        /// </value>
        public string InjuryDescription { get; set; }

        /// <summary>
        /// Gets or sets the insurer eid.
        /// </summary>
        /// <value>
        /// The insurer eid.
        /// </value>
        public Lookups InsurerEid { get; set; }

        /// <summary>
        /// Gets or sets the physicians.
        /// </summary>
        /// <value>
        /// The physicians.
        /// </value>
        public List<Lookups> Physicians { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [primary CLMNT flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [primary CLMNT flag]; otherwise, <c>false</c>.
        /// </value>
        public bool PrimaryClmntFlag { get; set; }

        /// <summary>
        /// Gets or sets the sol date.
        /// </summary>
        /// <value>
        /// The sol date.
        /// </value>
        [DataType(DataType.Date)]
        public string SolDate { get; set; }
    }
}