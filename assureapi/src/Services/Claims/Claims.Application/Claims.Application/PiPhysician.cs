namespace Claims.Application
{
    using Claims.Models;

    public class PiPhysician : PersonInvolved
    {
        /// <summary>
        /// Gets or sets the StaffStatusCode.
        /// </summary>
        /// <value>
        /// The StaffStatusCode.
        /// </value>
        public Codes StaffStatusCode { get; set; }

        /// <summary>
        /// Gets or sets the StaffTypeCode.
        /// </summary>
        /// <value>
        /// The StaffTypeCode.
        /// </value>
        public Codes StaffTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the Physician.
        /// </summary>
        /// <value>
        /// The Physician.
        /// </value>
        public Physician Physician { get; set; }
    }

}