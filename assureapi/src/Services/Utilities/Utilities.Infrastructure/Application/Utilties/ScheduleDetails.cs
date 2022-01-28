
namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    /// ScheduleDetails struct.
    /// </summary>
    public struct ScheduleDetails
    {
        /// <summary>
        /// The interval.
        /// </summary>
        private int interval;

        /// <summary>
        /// The time to run.
        /// </summary>
        private string timeToRun;

        /// <summary>
        /// The m s configuration.
        /// </summary>
        private string configuration;

        /// <summary>
        /// The is decemeber.
        /// </summary>
        private int isDecemeber;

        /// <summary>
        /// The is job files send.
        /// </summary>
        private bool isJobFilesSend;

        /// <summary>
        /// Gets or sets the schedule identifier.
        /// </summary>
        /// <value>
        /// The schedule identifier.
        /// </value>
        public int ScheduleId { get; set; }

        /// <summary>
        /// Gets or sets the state of the schedule.
        /// </summary>
        /// <value>
        /// The state of the schedule.
        /// </value>
        public int ScheduleState { get; set; }

        /// <summary>
        /// Gets or sets the task type identifier.
        /// </summary>
        /// <value>
        /// The task type identifier.
        /// </value>
        public int TaskTypeId { get; set; }

        /// <summary>
        /// Gets or sets the schedule type identifier.
        /// </summary>
        /// <value>
        /// The schedule type identifier.
        /// </value>
        public int ScheduleTypeId { get; set; }

        /// <summary>
        /// Gets or sets the interval type identifier.
        /// </summary>
        /// <value>
        /// The interval type identifier.
        /// </value>
        public int IntervalTypeId { get; set; }

        /// <summary>
        /// Gets or sets the interval.
        /// </summary>
        /// <value>
        /// The interval.
        /// </value>
        public int Interval { get { return this.interval; } set { this.interval = value; } }

        /// <summary>
        /// Gets or sets the trig directory.
        /// </summary>
        /// <value>
        /// The trig directory.
        /// </value>
        public string TrigDirectory { get; set; }

        /// <summary>
        /// Gets or sets the time to run.
        /// </summary>
        /// <value>
        /// The time to run.
        /// </value>
        public string TimeToRun { get { return this.timeToRun; } set { this.timeToRun = value; } }

        /// <summary>
        /// Gets or sets the day of month.
        /// </summary>
        /// <value>
        /// The day of month.
        /// </value>
        public int DayOfMonth { get; set; }

        /// <summary>
        /// Gets or sets the next run DTTM.
        /// </summary>
        /// <value>
        /// The next run DTTM.
        /// </value>
        public string NextRunDTTM { get; set; }

        /// <summary>
        /// Gets or sets the final run DTTM.
        /// </summary>
        /// <value>
        /// The final run DTTM.
        /// </value>
        public string FinalRunDTTM { get; set; }

        /// <summary>
        /// Gets or sets the configuration.
        /// </summary>
        /// <value>
        /// The configuration.
        /// </value>
        public string Config { get { return this.configuration; } set { this.configuration = value; } }

        /// <summary>
        /// Gets or sets the mon.
        /// </summary>
        /// <value>
        /// The mon.
        /// </value>
        public int Mon { get; set; }

        /// <summary>
        /// Gets or sets the tue.
        /// </summary>
        /// <value>
        /// The tue.
        /// </value>
        public int Tue { get; set; }

        /// <summary>
        /// Gets or sets the wed.
        /// </summary>
        /// <value>
        /// The wed.
        /// </value>
        public int Wed { get; set; }

        /// <summary>
        /// Gets or sets the thu.
        /// </summary>
        /// <value>
        /// The thu.
        /// </value>
        public int Thu { get; set; }

        /// <summary>
        /// Gets or sets the fri.
        /// </summary>
        /// <value>
        /// The fri.
        /// </value>
        public int Fri { get; set; }

        /// <summary>
        /// Gets or sets the sat.
        /// </summary>
        /// <value>
        /// The sat.
        /// </value>
        public int Sat { get; set; }

        /// <summary>
        /// Gets or sets the sun.
        /// </summary>
        /// <value>
        /// The sun.
        /// </value>
        public int Sun { get; set; }

        /// <summary>
        /// Gets or sets the jan.
        /// </summary>
        /// <value>
        /// The jan.
        /// </value>
        public int Jan { get; set; }

        /// <summary>
        /// Gets or sets the feb.
        /// </summary>
        /// <value>
        /// The feb.
        /// </value>
        public int Feb { get; set; }

        /// <summary>
        /// Gets or sets the mar.
        /// </summary>
        /// <value>
        /// The mar.
        /// </value>
        public int Mar { get; set; }

        /// <summary>
        /// Gets or sets the apr.
        /// </summary>
        /// <value>
        /// The apr.
        /// </value>
        public int Apr { get; set; }

        /// <summary>
        /// Gets or sets the may.
        /// </summary>
        /// <value>
        /// The may.
        /// </value>
        public int May { get; set; }

        /// <summary>
        /// Gets or sets the jun.
        /// </summary>
        /// <value>
        /// The jun.
        /// </value>
        public int Jun { get; set; }

        /// <summary>
        /// Gets or sets the jul.
        /// </summary>
        /// <value>
        /// The jul.
        /// </value>
        public int Jul { get; set; }

        /// <summary>
        /// Gets or sets the aug.
        /// </summary>
        /// <value>
        /// The aug.
        /// </value>
        public int Aug { get; set; }

        /// <summary>
        /// Gets or sets the sep.
        /// </summary>
        /// <value>
        /// The sep.
        /// </value>
        public int Sep { get; set; }

        /// <summary>
        /// Gets or sets the oct.
        /// </summary>
        /// <value>
        /// The oct.
        /// </value>
        public int Oct { get; set; }

        /// <summary>
        /// Gets or sets the nov.
        /// </summary>
        /// <value>
        /// The nov.
        /// </value>
        public int Nov { get; set; }

        /// <summary>
        /// Gets or sets the decimal.
        /// </summary>
        /// <value>
        /// The decimal.
        /// </value>
        public int Dec { get { return this.isDecemeber; } set { this.isDecemeber = value; } }

        /// <summary>
        /// Gets or sets the name of the task.
        /// </summary>
        /// <value>
        /// The name of the task.
        /// </value>
        public string TaskName { get; set; }

        /// <summary>
        /// Gets or sets the optionset identifier.
        /// </summary>
        /// <value>
        /// The optionset identifier.
        /// </value>
        public int OptionsetId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [email send].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [email send]; otherwise, <c>false</c>.
        /// </value>
        public bool EmailSend { get; set; }

        /// <summary>
        /// Gets or sets the email to user.
        /// </summary>
        /// <value>
        /// The email to user.
        /// </value>
        public string EmailToUser { get; set; }

        /// <summary>
        /// Gets or sets the email task status.
        /// </summary>
        /// <value>
        /// The email task status.
        /// </value>
        public int EmailTaskStatus { get; set; }

        /// <summary>
        /// Gets or sets the name of the system module.
        /// </summary>
        /// <value>
        /// The name of the system module.
        /// </value>
        public string SystemModuleName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [job files send].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [job files send]; otherwise, <c>false</c>.
        /// </value>
        public bool JobFilesSend { get { return this.isJobFilesSend; } set { this.isJobFilesSend = value; } }

        /// <summary>
        /// Gets or sets the name of the Cron Expression.
        /// </summary>
        /// <value>
        /// The name of the Cron Expression.
        /// </value>
        public string CronExpression { get; set; }

        /// <summary>
        /// Gets or sets the name of the Cron description.
        /// </summary>
        /// <value>
        /// The name of the Cron description.
        /// </value>
        public string CronDescription { get; set; }
    }
}
