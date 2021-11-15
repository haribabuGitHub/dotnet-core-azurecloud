namespace Utilities.Application.Models
{
    /// <summary>
    /// OSHA Reports jobs class.
    /// </summary>
    public class Job
    {   /// <summary>
        /// Job Id.
        /// </summary>
        public string JobId { get; set; }
        /// <summary>
        /// Job Name.
        /// </summary>
        public string JobName { get; set; }
        /// <summary>
        /// Job Description.
        /// </summary>
        public string JobDesc { get; set; }
        /// <summary>
        /// Download path URL.
        /// </summary>
        public string OutputPathURL { get; set; }
        /// <summary>
        /// Job Start Date.
        /// </summary>
        public string StartDTTM { get; set; }
        /// <summary>
        /// Job Assigned.
        /// </summary>
        public string Assigned { get; set; }
        /// <summary>
        /// Job Assigned Date.
        /// </summary>
        public string AssignedDTTM { get; set; }
        /// <summary>
        /// Job Completion status.
        /// </summary>
        public string Complete { get; set; }
        /// <summary>
        /// Completed date.
        /// </summary>
        public string CompleteDTTM { get; set; }
        /// <summary>
        /// Error flag.
        /// </summary>
        public string ErrorFlag { get; set; }
        /// <summary>
        /// Output Type.
        /// </summary>
        public string OutputType { get; set; }
        /// <summary>
        /// Output Path.
        /// </summary>
        public string OutputPath { get; set; }
        /// <summary>
        /// Completion message.
        /// </summary>
        public string CompleteMsg { get; set; }
        /// <summary>
        /// Error message.
        /// </summary>
        public string ErrorMsg { get; set; }
        /// <summary>
        /// User Detail.
        /// </summary>
        public string User { get; set; }
        /// <summary>
        /// Job progress message.
        /// </summary>
        public string ProgressMsg { get; set; }
        /// <summary>
        /// Job run date time.
        /// </summary>
        public string StartDate { get; set; }
        /// <summary>
        /// Job run status.
        /// </summary>
        public string JobStatus { get; set; }
        /// <summary>
        /// Job message status color.
        /// </summary>
        public string ForeColor { get; set; }
    }
}