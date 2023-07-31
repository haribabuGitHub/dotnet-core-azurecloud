namespace Claims.Application
{
    using Claims.Models;

    public class PiDriver : PersonInvolved
    {
        /// <summary>
        /// Gets or sets the ClueSubj Identifier.
        /// </summary>
        /// <value>
        /// The ClueSubjIdentifier.
        /// </value>
        public Codes ClueSubjIdentifier { get; set; }

        /// <summary>
        /// Gets or sets the ClueSubjRemoval Identifier.
        /// </summary>
        /// <value>
        /// The ClueSubjRemovalIdentifier.
        /// </value>
        public Codes ClueSubjRemovalIdentifier { get; set; }

        /// <summary>
        /// Gets or sets the Comments.
        /// </summary>
        /// <value>
        /// The Comments.
        /// </value>
        public string Comments { get; set; }

        /// <summary>
        /// Gets or sets the County Of Residnc.
        /// </summary>
        /// <value>
        /// The CountyOfResidnc.
        /// </value>
        public string CountyOfResidnc { get; set; }

        /// <summary>
        /// Gets or sets the Pi Entity.
        /// </summary>
        /// <value>
        /// The PiEntity.
        /// </value>
        public Driver Driver { get; set; }

        /// <summary>
        /// Gets or sets the Driver Number.
        /// </summary>
        /// <value>
        /// The DriverNumber.
        /// </value>
        public string DriverNumber { get; set; }

        /// <summary>
        /// Gets or sets the Driver RowId.
        /// </summary>
        /// <value>
        /// The DriverRowId.
        /// </value>
        public int DriverRowId { get; set; }

        /// <summary>
        /// Gets or sets the Drivers LicNo.
        /// </summary>
        /// <value>
        /// The DriversLicNo.
        /// </value>
        public string DriversLicNo { get; set; }

        /// <summary>
        /// Gets or sets the Drivlic State.
        /// </summary>
        /// <value>
        /// The DrivlicState.
        /// </value>
        public Codes DrivlicState { get; set; }

        /// <summary>
        /// Gets or sets the MaritalStat Code.
        /// </summary>
        /// <value>
        /// The MaritalStatCode.
        /// </value>
        public Codes MaritalStatCode { get; set; }

        /// <summary>
        /// Gets or sets the VehicleOper Rel.
        /// </summary>
        /// <value>
        /// The VehicleOperRel.
        /// </value>
        public Codes VehicleOperRel { get; set; }
    }
}