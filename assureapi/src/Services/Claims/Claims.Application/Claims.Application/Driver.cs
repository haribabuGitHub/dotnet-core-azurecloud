namespace Claims.Application
{
    using Claims.Models;

    public class Driver : ViewModel
    {
        /// <summary>
        /// Gets or sets the driver entity.
        /// </summary>
        /// <value>The driver entity.</value>
        [LookUpTypeAttribute(LookUpType.EntityLookup)]
        public Entity DriverEntity { get; set; }

        /// <summary>
        /// Gets or sets the driver e identifier.
        /// </summary>
        /// <value>The driver e identifier.</value>
        public int DriverEId { get; set; }

        /// <summary>
        /// Gets or sets the driver type code.
        /// </summary>
        /// <value>The driver type code.</value>
        public int DriverTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the license date.
        /// </summary>
        /// <value>The license date.</value>
        [DataType(DataType.Date)]
        public string LicenceDate { get; set; }

        /// <summary>
        /// Gets or sets the drivers license number.
        /// </summary>
        /// <value>The drivers license number.</value>
        public string DriversLicNo { get; set; }

        /// <summary>
        /// Gets or sets the driver row identifier.
        /// </summary>
        /// <value>The driver row identifier.</value>
        public int DriverRowId { get; set; }

        /// <summary>
        /// Gets or sets the marital status code.
        /// </summary>
        /// <value>The marital status code.</value>
        public Codes MaritalStatCode { get; set; }

        /// <summary>
        /// Gets or sets the insurance line.
        /// </summary>
        /// <value>The insurance line.</value>
        public string InsuranceLine { get; set; }

        /// <summary>
        /// Gets or sets the risk location.
        /// </summary>
        /// <value>The risk location.</value>
        public string RiskLocation { get; set; }

        /// <summary>
        /// Gets or sets the risk sub location.
        /// </summary>
        /// <value>The risk sub location.</value>
        public string RiskSubLocation { get; set; }

        /// <summary>
        /// Gets or sets the product.
        /// </summary>
        /// <value>The product.</value>
        public string Product { get; set; }

        /// <summary>
        /// Gets or sets the driver identifier.
        /// </summary>
        /// <value>The driver identifier.</value>
        public int DriverID { get; set; }

        /// <summary>
        /// Gets or sets the record status.
        /// </summary>
        /// <value>The record status.</value>
        public string RecordStatus { get; set; }

        /// <summary>
        /// Gets or sets the Drivlic State.
        /// </summary>
        /// <value>
        /// The DrivlicState.
        /// </value>
        public Codes DrivlicState { get; set; } //pmadan2 RMA-74952
    }
}