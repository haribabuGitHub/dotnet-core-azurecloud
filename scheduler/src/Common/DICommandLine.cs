
namespace Claims.Schduler.DaLegacyCommon
{
    using System;

    public class DICommandLine : DIBase
    {
        /// <summary>
        /// Ctor
        /// </summary>
        public DICommandLine() { }
    }

    /// <summary>
    /// Enumeration of task status codes from the task manager database.
    /// </summary>
    public enum JobStatus
    {
        NO_STATUS_SET = -1,
        RUNNING = 2,
        SUCCESS = 3,
        JOB_FAILED = 4,
        SETUP_FAILED = 7,
        VALIDATION_FAILED = 8,
        PENDING_USER_VERIFICATION = 9
    };
}
