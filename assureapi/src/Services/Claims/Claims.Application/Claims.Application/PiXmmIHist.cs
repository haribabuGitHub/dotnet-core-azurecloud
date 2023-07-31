using Claims.Models;

namespace Claims.Application
{

    public class PiXmmiHist : ViewModel
    {
        /// <summary>
        /// Gets or sets the approved by user.
        /// </summary>
        /// <value>The approved by user.</value>
        public string ApprovedByUser { get; set; }

        /// <summary>
        /// Gets or sets the deleted flag.
        /// </summary>
        /// <value>The deleted flag.</value>
        public int DeletedFlag { get; set; }

        /// <summary>
        /// Gets or sets the exam date.
        /// </summary>
        /// <value>The exam date.</value>
        public string ExamDate { get; set; }

        /// <summary>
        /// Gets or sets the mmi date.
        /// </summary>
        /// <value>The mmi date.</value>
        [DataType(DataType.Date)]
        public string MmiDate { get; set; }

        /// <summary>
        /// Gets or sets the mmi row identifier.
        /// </summary>
        /// <value>The mmi row identifier.</value>
        public int MMIRowId { get; set; }

        /// <summary>
        /// Gets or sets the percent disability.
        /// </summary>
        /// <value>The percent disability.</value>
        public double PercentDisability { get; set; }

        /// <summary>
        /// Gets or sets the physician eid.
        /// </summary>
        /// <value>The physician eid.</value>
        public Lookups PhysicianEid { get; set; }

        /// <summary>
        /// Gets or sets the pi row identifier.
        /// </summary>
        /// <value>The pi row identifier.</value>
        public int PiRowId { get; set; }

        /// <summary>
        /// Gets or sets the pi xmmi hist list.
        /// </summary>
        /// <value>The pi xmmi hist list.</value>
        public Physician PiXMMIHistList { get; set; }

        /// <summary>
        /// Gets or sets the pi x mmirow identifier.
        /// </summary>
        /// <value>The pi x mmirow identifier.</value>
        public int PiXMmirowId { get; set; }

        /// <summary>
        /// Gets or sets the reason.
        /// </summary>
        /// <value>The reason.</value>
        public string Reason { get; set; }
    }
}