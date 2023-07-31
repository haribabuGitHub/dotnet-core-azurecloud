namespace Claims.Application
{
    using Claims.Models;
    using System.Collections.Generic;

    public class EventQM : ViewModel
    {
        /// <summary>
        /// Gets or sets the cd comments.
        /// </summary>
        /// <value>
        /// The cd comments.
        /// </value>
        public string CdComments { get; set; }

        /// <summary>
        /// Gets or sets the cd committee code.
        /// </summary>
        /// <value>
        /// The cd committee code.
        /// </value>
        public Codes CdCommitteeCode { get; set; }

        /// <summary>
        /// Gets or sets the cd dept eid.
        /// </summary>
        /// <value>
        /// The cd dept eid.
        /// </value>
        public Codes CdDeptEid { get; set; }

        /// <summary>
        /// Gets or sets the cd determ code.
        /// </summary>
        /// <value>
        /// The cd determ code.
        /// </value>
        public Codes CdDetermCode { get; set; }

        /// <summary>
        /// Gets or sets the cd follow up date.
        /// </summary>
        /// <value>
        /// The cd follow up date.
        /// </value>
        [DataType(DataType.Date)]
        public string CdFollowUpDate { get; set; }

        /// <summary>
        /// Gets or sets the cd record actions.
        /// </summary>
        /// <value>
        /// The cd record actions.
        /// </value>
        public string CdRecActions { get; set; }

        /// <summary>
        /// Gets or sets the cd review date.
        /// </summary>
        /// <value>
        /// The cd review date.
        /// </value>
        [DataType(DataType.Date)]
        public string CdReviewDate { get; set; }

        /// <summary>
        /// Gets or sets the cd status code.
        /// </summary>
        /// <value>
        /// The cd status code.
        /// </value>
        public Codes CdStatusCode { get; set; }

        /// <summary>
        /// Gets or sets the event identifier.
        /// </summary>
        /// <value>
        /// The event identifier.
        /// </value>
        public int EventId { get; set; }

        /// <summary>
        /// Gets or sets the ir comments.
        /// </summary>
        /// <value>
        /// The ir comments.
        /// </value>
        public string IrComments { get; set; }

        /// <summary>
        /// Gets or sets the ir determ code.
        /// </summary>
        /// <value>
        /// The ir determ code.
        /// </value>
        public Codes IrDetermCode { get; set; }

        /// <summary>
        /// Gets or sets the ir follow up date.
        /// </summary>
        /// <value>
        /// The ir follow up date.
        /// </value>
        [DataType(DataType.Date)]
        public string IrFollowUpDate { get; set; }

        /// <summary>
        /// Gets or sets the ir record actions.
        /// </summary>
        /// <value>
        /// The ir record actions.
        /// </value>
        public string IrRecActions { get; set; }

        /// <summary>
        /// Gets or sets the ir review date.
        /// </summary>
        /// <value>
        /// The ir review date.
        /// </value>
        [DataType(DataType.Date)]
        public string IrReviewDate { get; set; }

        /// <summary>
        /// Gets or sets the name of the ir reviewer.
        /// </summary>
        /// <value>
        /// The name of the ir reviewer.
        /// </value>
        public string IrReviewerName { get; set; }

        /// <summary>
        /// Gets or sets the ir reviewer uid.
        /// </summary>
        /// <value>
        /// The ir reviewer uid.
        /// </value>
        public List<UserLookup> IrReviewerUid { get; set; }

        /// <summary>
        /// Gets or sets the ir status code.
        /// </summary>
        /// <value>
        /// The ir status code.
        /// </value>
        public Codes IrStatusCode { get; set; }

        /// <summary>
        /// Gets or sets the med case number.
        /// </summary>
        /// <value>
        /// The med case number.
        /// </value>
        public string MedCaseNumber { get; set; }

        /// <summary>
        /// Gets or sets the med file code.
        /// </summary>
        /// <value>
        /// The med file code.
        /// </value>
        public Codes MedFileCode { get; set; }

        /// <summary>
        /// Gets or sets the med ind code.
        /// </summary>
        /// <value>
        /// The med ind code.
        /// </value>
        public Codes MedIndCode { get; set; }

        /// <summary>
        /// Gets or sets the pa comments.
        /// </summary>
        /// <value>
        /// The pa comments.
        /// </value>
        public string PaComments { get; set; }

        /// <summary>
        /// Gets or sets the pa determ code.
        /// </summary>
        /// <value>
        /// The pa determ code.
        /// </value>
        public Codes PaDetermCode { get; set; }

        /// <summary>
        /// Gets or sets the pa follow up date.
        /// </summary>
        /// <value>
        /// The pa follow up date.
        /// </value>
        [DataType(DataType.Date)]
        public string PaFollowUpDate { get; set; }

        /// <summary>
        /// Gets or sets the pa record actions.
        /// </summary>
        /// <value>
        /// The pa record actions.
        /// </value>
        public string PaRecActions { get; set; }

        /// <summary>
        /// Gets or sets the pa review date.
        /// </summary>
        /// <value>
        /// The pa review date.
        /// </value>
        [DataType(DataType.Date)]
        public string PaReviewDate { get; set; }

        /// <summary>
        /// Gets or sets the pa reviewer eid.
        /// </summary>
        /// <value>
        /// The pa reviewer eid.
        /// </value>
        public Lookups PaReviewerEid { get; set; }

        /// <summary>
        /// Gets or sets the pa status code.
        /// </summary>
        /// <value>
        /// The pa status code.
        /// </value>
        public Codes PaStatusCode { get; set; }

        /// <summary>
        /// Gets or sets the qm close date.
        /// </summary>
        /// <value>
        /// The qm close date.
        /// </value>
        [DataType(DataType.Date)]
        public string QmCloseDate { get; set; }

        /// <summary>
        /// Gets or sets the qm comments.
        /// </summary>
        /// <value>
        /// The qm comments.
        /// </value>
        public string QmComments { get; set; }

        /// <summary>
        /// Gets or sets the qm determ code.
        /// </summary>
        /// <value>
        /// The qm determ code.
        /// </value>
        public Codes QmDetermCode { get; set; }

        /// <summary>
        /// Gets or sets the qm record actions.
        /// </summary>
        /// <value>
        /// The qm record actions.
        /// </value>
        public string QmRecActions { get; set; }

        /// <summary>
        /// Gets or sets the qm review date.
        /// </summary>
        /// <value>
        /// The qm review date.
        /// </value>
        [DataType(DataType.Date)]
        public string QmReviewDate { get; set; }

        /// <summary>
        /// Gets or sets the name of the qm reviewer.
        /// </summary>
        /// <value>
        /// The name of the qm reviewer.
        /// </value>
        public string QmReviewerName { get; set; }

        /// <summary>
        /// Gets or sets the qm reviewer uid.
        /// </summary>
        /// <value>
        /// The qm reviewer uid.
        /// </value>
        public List<UserLookup> QmReviewerUid { get; set; }

        /// <summary>
        /// Gets or sets the qm status code.
        /// </summary>
        /// <value>
        /// The qm status code.
        /// </value>
        public Codes QmStatusCode { get; set; }
    }
}