namespace Claims.Scheduler.Models
{
    /// <summary>
    /// This class represents a Job.
    /// </summary>
    class Job
    {
        /// <summary>
        /// Job Id.
        /// </summary>
        public int JobId { get; set; }

        public int ClientId { get; set; }

        /// <summary>
        /// Task Type Id.
        /// </summary>
        public int TaskTypeId { get; set; }

        /// <summary>
        /// Config Xml containing the settings to run the Job.
        /// </summary>
        public string Config { get; set; }
    }
}