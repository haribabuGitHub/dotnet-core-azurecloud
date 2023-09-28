namespace Utilities.Application.Models.FeeSchedule
{
   public class MdbFileModel : ViewModel
    {

        /// <summary>
        /// Gets or sets the FeeSchudleType identifier.
        /// </summary>
        /// <value>
        /// The FeeSchudleType identifier.
        /// </value>
        public int FeeSchudleType { get; set; }

        /// <summary>
        /// Gets or sets the FeeScheduleName identifier.
        /// </summary>
        /// <value>
        /// The FeeScheduleName identifier.
        /// </value>
        public string FeeScheduleName { get; set; }

        /// <summary>
        /// Gets or sets the Path identifier.
        /// </summary>
        /// <value>
        /// The Path identifier.
        /// </value>
        public string Path { get; set; }

        /// <summary>
        /// Gets or sets the FileName identifier.
        /// </summary>
        /// <value>
        /// The FileName identifier.
        /// </value>
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets the Token identifier.
        /// </summary>
        /// <value>
        /// The Token identifier.
        /// </value>
        public string Token { get; set; }

        /// <summary>
        /// Gets or sets the FeeScheduleMDBFile identifier.
        /// </summary>
        /// <value>
        /// The FeeScheduleMDBFile identifier.
        /// </value>
        public string FeeScheduleMDBFile { get; set; }
    }
}
