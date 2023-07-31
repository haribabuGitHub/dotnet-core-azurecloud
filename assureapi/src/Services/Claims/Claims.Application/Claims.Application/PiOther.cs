namespace Claims.Application
{
    using Claims.Models;

    public class PiOther : PersonInvolved
    {
        /// <summary>
        /// Gets or sets the DescByWitness
        /// </summary>
        public string DescByWitness { get; set; }
        /// <summary>
        /// Gets or sets the MaritalStatCode
        /// </summary>
        public Codes MaritalStatCode { get; set; }
        /// <summary>
        /// Gets or sets the Comments
        /// </summary>
        public string Comments { get; set; }
        /// <summary>
        /// Gets or sets the HTMLComments
        /// </summary>
#pragma warning disable CS0108 // Member hides inherited member; missing new keyword
        public string HTMLComments { get; set; }
#pragma warning restore CS0108 // Member hides inherited member; missing new keyword
        /// <summary>
        /// Gets or sets the DriversLicNo
        /// </summary>
        public string DriversLicNo { get; set; }
        /// <summary>
        /// Gets or sets the DriversLicTypeCode
        /// </summary>
        public int DriversLicTypeCode { get; set; }
        /// <summary>
        /// Gets or sets the DateDriversLicExp
        /// </summary>
        [DataType(DataType.Date)]
        public string DateDriverslicexp { get; set; }

        /// <summary>
        /// Gets or sets the DrivLicRstrctCode
        /// </summary>
        public Codes DrivlicRstrctcode { get; set; }

        /// <summary>
        /// Gets or sets the MortgageeLoanNumber
        /// </summary>
        public int MortgageeLoanNumber { get; set; }
        /// <summary>
        /// Gets or sets the ClueSubjIdentifier
        /// </summary>
        public Codes ClueSubjIdentifier { get; set; }
        /// <summary>
        /// Gets or sets the ClueSubjRemovalIdentifier
        /// </summary>
        public Codes ClueSubjRemovalIdentifier { get; set; }
        /// <summary>
        /// Gets or sets the BeneficiaryCode
        /// </summary>
        public Codes BeneficiaryCode { get; set; }

    }

}