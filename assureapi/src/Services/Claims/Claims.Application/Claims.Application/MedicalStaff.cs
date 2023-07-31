namespace Claims.Application
{
    using Claims.Models;

    public class MedicalStaff : ViewModel
    {
        /// <summary>
        /// Gets or sets the staff eid.
        /// </summary>
        /// <value>
        /// The staff eid.
        /// </value>
        public int StaffEid { get; set; }

        /// <summary>
        /// Gets or sets the medical staff number.
        /// </summary>
        /// <value>
        /// The medical staff number.
        /// </value>
        public string MedicalStaffNumber { get; set; }

        /// <summary>
        /// Gets or sets the primary policy identifier.
        /// </summary>
        /// <value>
        /// The primary policy identifier.
        /// </value>
        public Lookups PrimaryPolicyId { get; set; }

        /// <summary>
        /// Gets or sets the home addr1.
        /// </summary>
        /// <value>
        /// The home addr1.
        /// </value>
        public string HomeAddr1 { get; set; }

        /// <summary>
        /// Gets or sets the home addr2.
        /// </summary>
        /// <value>
        /// The home addr2.
        /// </value>
        public string HomeAddr2 { get; set; }

        /// <summary>
        /// Gets or sets the home addr3.
        /// </summary>
        /// <value>
        /// The home addr3.
        /// </value>
        public string HomeAddr3 { get; set; }

        /// <summary>
        /// Gets or sets the home addr4.
        /// </summary>
        /// <value>
        /// The home addr4.
        /// </value>
        public string HomeAddr4 { get; set; }

        /// <summary>
        /// Gets or sets the home city.
        /// </summary>
        /// <value>
        /// The home city.
        /// </value>
        public string HomeCity { get; set; }

        /// <summary>
        /// Gets or sets the home state identifier.
        /// </summary>
        /// <value>
        /// The home state identifier.
        /// </value>
        public Codes HomeStateId { get; set; }

        /// <summary>
        /// Gets or sets the home zip code.
        /// </summary>
        /// <value>
        /// The home zip code.
        /// </value>
        public string HomeZipCode { get; set; }

        /// <summary>
        /// Gets or sets the marital stat code.
        /// </summary>
        /// <value>
        /// The marital stat code.
        /// </value>
        public Codes MaritalStatCode { get; set; }

        /// <summary>
        /// Gets or sets the beeper number.
        /// </summary>
        /// <value>
        /// The beeper number.
        /// </value>
        public string BeeperNumber { get; set; }

        /// <summary>
        /// Gets or sets the cellular number.
        /// </summary>
        /// <value>
        /// The cellular number.
        /// </value>
        public string CellularNumber { get; set; }

        /// <summary>
        /// Gets or sets the emergency contact.
        /// </summary>
        /// <value>
        /// The emergency contact.
        /// </value>
        public string EmergencyContact { get; set; }

        /// <summary>
        /// Gets or sets the staff status code.
        /// </summary>
        /// <value>
        /// The staff status code.
        /// </value>
        public Codes StaffStatusCode { get; set; }

        /// <summary>
        /// Gets or sets the staff position code.
        /// </summary>
        /// <value>
        /// The staff position code.
        /// </value>
        public Codes StaffPosCode { get; set; }

        /// <summary>
        /// Gets or sets the staff cat code.
        /// </summary>
        /// <value>
        /// The staff cat code.
        /// </value>
        public Codes StaffCatCode { get; set; }

        /// <summary>
        /// Gets or sets the dept assigned eid.
        /// </summary>
        /// <value>
        /// The dept assigned eid.
        /// </value>
        public Codes DeptAssignedEid { get; set; }

        /// <summary>
        /// Gets or sets the hire date.
        /// </summary>
        /// <value>
        /// The hire date.
        /// </value>
        [DataType(DataType.Date)]
        public string HireDate { get; set; }

        /// <summary>
        /// Gets or sets the lic number.
        /// </summary>
        /// <value>
        /// The lic number.
        /// </value>
        public string LicNum { get; set; }

        /// <summary>
        /// Gets or sets the state of the lic.
        /// </summary>
        /// <value>
        /// The state of the lic.
        /// </value>
        public Codes LicState { get; set; }

        /// <summary>
        /// Gets or sets the lic issue date.
        /// </summary>
        /// <value>
        /// The lic issue date.
        /// </value>
        [DataType(DataType.Date)]
        public string LicIssueDate { get; set; }

        /// <summary>
        /// Gets or sets the lic expiry date.
        /// </summary>
        /// <value>
        /// The lic expiry date.
        /// </value>
        [DataType(DataType.Date)]
        public string LicExpiryDate { get; set; }

        /// <summary>
        /// Gets or sets the lic dea number.
        /// </summary>
        /// <value>
        /// The lic dea number.
        /// </value>
        public string LicDeaNum { get; set; }

        /// <summary>
        /// Gets or sets the lic dea exp date.
        /// </summary>
        /// <value>
        /// The lic dea exp date.
        /// </value>
        [DataType(DataType.Date)]
        public string LicDeaExpDate { get; set; }

        /// <summary>
        /// Gets or sets the staff entity.
        /// </summary>
        /// <value>
        /// The staff entity.
        /// </value>
        [LookUpTypeAttribute(LookUpType.EntityLookup)]
        public Entity StaffEntity { get; set; }
    }
}