using Claims.Models;

namespace Claims.Application
{
    public class PersonInvolved : ViewModel
    {
        /// <summary>
        /// Gets or sets the dis option code.
        /// </summary>
        /// <value>
        /// The dis option code.
        /// </value>
        public Codes DisOptionCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [elig dis ben flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [elig dis ben flag]; otherwise, <c>false</c>.
        /// </value>
        public bool EligDisBenFlag { get; set; }

        /// <summary>
        /// Gets or sets the event identifier.
        /// </summary>
        /// <value>
        /// The event identifier.
        /// </value>
        public int EventId { get; set; }

        /// <summary>
        /// Gets or sets the HTML comments.
        /// </summary>
        /// <value>
        /// The HTML comments.
        /// </value>
        public string HTMLComments { get; set; }

        /// <summary>
        /// Gets or sets the monthly rate.
        /// </summary>
        /// <value>
        /// The monthly rate.
        /// </value>
        public double MonthlyRate { get; set; }

        /// <summary>
        /// Gets or sets the parent row identifier.
        /// </summary>
        /// <value>
        /// The parent row identifier.
        /// </value>
        public int ParentRowId { get; set; }

        /// <summary>
        /// Gets or sets the name of the parent table.
        /// </summary>
        /// <value>
        /// The name of the parent table.
        /// </value>
        public string ParentTableName { get; set; }

        /// <summary>
        /// Gets or sets the pi eid.
        /// </summary>
        /// <value>
        /// The pi eid.
        /// </value>
        public Lookups PiEid { get; set; }

        /// <summary>
        /// Gets or sets the pi entity.
        /// </summary>
        /// <value>
        /// The pi entity.
        /// </value>
        [LookUpTypeAttribute(LookUpType.EntityLookup)]
        public Entity PiEntity { get; set; }

        /// <summary>
        /// Gets or sets the pi row identifier.
        /// </summary>
        /// <value>
        /// The pi row identifier.
        /// </value>
        public int PiRowId { get; set; }
        /// <summary>
        /// Gets or sets the pi type code.
        /// </summary>
        /// <value>
        /// The pi type code.
        /// </value>
        public Codes PiTypeCode { get; set; }
        /// <summary>
        /// Gets or sets the policy unit row identifier.
        /// </summary>
        /// <value>
        /// The policy unit row identifier.
        /// </value>
        public int PolicyUnitRowId { get; set; }

        /// <summary>
        /// Gets or sets the role table identifier.
        /// </summary>
        /// <value>
        /// The role table identifier.
        /// </value>
        public int RoleTableId { get; set; }

        /// <summary>
        /// Gets or sets the staff position code.
        /// </summary>
        /// <value>
        /// The staff position code.
        /// </value>
        public int StaffPosCode { get; set; }
    }
}