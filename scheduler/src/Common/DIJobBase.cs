using Claims.Common;
using DI_Services;
using Microsoft.Extensions.Configuration;
using System;
using static DI_Services.Batch_Job_AdminClient;

namespace Claims.Schduler.DaLegacyCommon
{
    /// <summary>
    /// Base class for job execution.  Requires user to implement the execute method and 
    /// create a collection of request variables (recommend ctor)
    /// </summary>
    public abstract class DIJobBase : DIBase, IDIJob
    {
        protected Batch_Job_AdminClient JobAdmin;
        protected Batch_JobsClient JobClient;
        protected BatchJobResponse JobResponse;
        protected bool m_bJobFailed = true;
        protected string m_lastStatus = "";


        /// <summary>
        /// Initialize the Client and Admin interfaces to the job server.
        /// </summary>
        protected void init(IConfiguration configuration)
        {
            string sEndPoint = configuration.GetValue<string>("DAServiceEndpoint");
            JobAdmin = new Batch_Job_AdminClient(EndpointConfiguration.Batch_Job_Admin, sEndPoint);
            JobClient = new Batch_JobsClient();
        }

        /// <summary>
        /// Call the init method.
        /// </summary>
        protected DIJobBase(string moduleName, IConfiguration configuration, Microsoft.Extensions.Logging.ILogger jobLogger, int clientId, string languageCode)
        {
            this.jobLogger = jobLogger;
            this.ModuleName = moduleName;
            this.ClientId = clientId;
            this.languageCode = languageCode;
            if (this.ModuleName.ToUpper() != "EDI" && this.ModuleName.ToUpper() != "MMSEAFRANCO")
            {
                init(configuration);
            }
        }

        /// <summary>
        /// Get the status of the job.
        /// </summary>
        /// <returns>Status of the job as a JobStatus (enum)</returns>
        public JobStatus QueryJobStatus()
        {
            if (JobResponse == null)
            {
                ErrorMessage = Globalization.GetString("Claims.Scheduler.1099.JobStatus", ClientId, languageCode);
                ExitCode = JobStatus.JOB_FAILED;
                return JobStatus.JOB_FAILED;
            }
            else if (!string.IsNullOrWhiteSpace(JobResponse.errorMessage))
            {
                ErrorMessage = JobResponse.errorMessage;
                ExitCode = JobStatus.JOB_FAILED;
                return JobStatus.JOB_FAILED;
            }

            batchJobStatusRequest JobStatusRequest = new batchJobStatusRequest();
            batchJobStatusResponse JobStatusResponse = null;
            JobStatusRequest.repoName = JobResponse.repoName;
            JobStatusRequest.runID = JobResponse.rid;
            //TO-DO
            Get_BatchJob_StatusResponse get_BatchJob_StatusResponse = JobAdmin.Get_BatchJob_StatusAsync(JobStatusRequest).Result;
            JobStatusResponse = get_BatchJob_StatusResponse.batchJobStatusResponse;
            if (JobStatusResponse.status != m_lastStatus)
            {
                InfoMessage = string.Format(Globalization.GetString("Claims.Scheduler.1099.JobStatusChanged", ClientId, languageCode), JobStatusResponse.status, DateTime.Now);
                m_lastStatus = JobStatusResponse.status;
            }

            switch (JobStatusResponse.status)
            {
                case "running":
                    return JobStatus.RUNNING;
                case "succeeded":
                    m_bJobFailed = false;
                    ExitCode = JobStatus.SUCCESS;
                    return JobStatus.SUCCESS;
                case "error":
                    ExitCode = JobStatus.JOB_FAILED;
                    return JobStatus.JOB_FAILED;
                case "warning":
                    ExitCode = JobStatus.SUCCESS;
                    return JobStatus.SUCCESS;
                default:
                    ErrorMessage = string.Format(Globalization.GetString("Claims.Scheduler.1099.JobStatusChanged", ClientId, languageCode),  JobStatusResponse.status, DateTime.Now);
                    ExitCode = JobStatus.JOB_FAILED;
                    return JobStatus.JOB_FAILED;
            }
        }

        /// <summary>
        /// Return the contents of the Job Monitor Log.
        /// </summary>
        /// <returns>String containing the job monitor log.</returns>
        public string QueryJobMonitor()
        {
            if (JobResponse == null)
            {
                return "Job execution failed: No monitor log to return";
            }

            //catch timeout exception
            MonitorLogRequest MonitorRequest = new MonitorLogRequest();
            MonitorLogResponse MonitorResponse = null;

            MonitorRequest.repoName = JobResponse.repoName;
            MonitorRequest.runID = JobResponse.rid;
            MonitorRequest.pageSpecified = false;
            //TO-DO
            Get_Monitor_LogResponse get_Monitor_LogResponse = JobAdmin.Get_Monitor_LogAsync(MonitorRequest).Result;
            MonitorResponse = get_Monitor_LogResponse.MonitorLogResponse;
            InfoMessage = "Querying Monitor Log.";

            return MonitorResponse.monitor;
        }

        /// <summary>
        /// Return the contents of the Job Trace Log.
        /// </summary>
        /// <returns>String containing the job trace log.</returns>
        public string QueryJobTrace()
        {
            if (JobResponse == null)
            {
                return "Job execution failed: No trace log to return";
            }

            //catch timeout exception
            TraceLogRequest TraceRequest = new TraceLogRequest();
            TraceLogResponse TraceResponse = null;

            TraceRequest.repoName = JobResponse.repoName;
            TraceRequest.runID = JobResponse.rid;
            TraceRequest.pageSpecified = false;

            InfoMessage = "Querying Trace Log.";
            //TO-DO
            Get_Trace_LogResponse get_Trace_LogResponse  = JobAdmin.Get_Trace_LogAsync(TraceRequest).Result;
            TraceResponse = get_Trace_LogResponse.TraceLogResponse;
            return TraceResponse.trace;
        }

        /// <summary>
        /// Return the contents of the Job Error Log.
        /// </summary>
        /// <returns>String containing the job error log.</returns>
        public string QueryJobError()
        {
            // Kapil added below condition for HR Interface for CMD201711 
            if (ModuleName != "HR_INTERFACE" && ModuleName != "EDI")
            {

                if (JobResponse == null)
                {
                    return Globalization.GetString("Claims.Scheduler.1099.JobQueueError", ClientId, languageCode);
                }

                //catch timeout exception
                ErrorLogRequest ErrorRequest = new ErrorLogRequest();
                ErrorLogResponse ErrorResponse = null;

                ErrorRequest.repoName = JobResponse.repoName;
                ErrorRequest.runID = JobResponse.rid;
                ErrorRequest.pageSpecified = false;

                InfoMessage = Globalization.GetString("Claims.Scheduler.1099.QueryingErrorLog", ClientId, languageCode);
                //TO-DO
                Get_Error_LogResponse get_Error_LogResponse  = JobAdmin.Get_Error_LogAsync(ErrorRequest).Result;
                ErrorResponse = get_Error_LogResponse.ErrorLogResponse;
                return ErrorResponse.error;
            }
            return null;
        }

        /// <summary>
        /// Abstract method for user child classes to implement.
        /// </summary>
        public abstract void ExecuteJob(IConfiguration configuration);
    }
}