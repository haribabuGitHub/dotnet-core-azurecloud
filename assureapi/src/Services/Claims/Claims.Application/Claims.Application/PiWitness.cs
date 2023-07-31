namespace Claims.Application
{
    using Claims.Models;

    public class PiWitness : PersonInvolved
    {
        /// <summary>
        /// Gets or Sets the County Of Residence
        /// </summary>
        /// <value> The Country of Residence </value>
        public string CountyOfResidnc { get; set; }

        /// <summary>
        /// Gets or Sets the Desc By Witness
        /// </summary>
        /// <value> The DescByWitness </value>
        public string DescByWitness { get; set; }

        /// <summary>
        /// Gets or Sets the Marital Status Code
        /// </summary>
        /// <value> The MaritalStatCode </value>
        public Codes MaritalStatCode { get; set; }

        /// <summary>
        /// Gets or Sets the Comments
        /// </summary>
        /// <value> The Comments </value>  
        public string Comments { get; set; }

        /// <summary>
        /// Gets or Sets the HTML Comments
        /// </summary>
        /// <value> The HTMLComments </value>
#pragma warning disable CS0108 // Member hides inherited member; missing new keyword
        public string HTMLComments { get; set; }
#pragma warning restore CS0108 // Member hides inherited member; missing new keyword

        /// <summary>
        /// Gets or Sets the Clue Subject Identifier
        /// </summary>
        /// <value> The ClueSubjIdentifier </value>
        public Codes ClueSubjIdentifier { get; set; }

        /// <summary>
        /// Gets or Sets the Clue Subject Removal Identifier
        /// </summary>
        /// <value> The ClueSubjRemovalIdentifier </value>
        public Codes ClueSubjRemovalIdentifier { get; set; }
    }
}