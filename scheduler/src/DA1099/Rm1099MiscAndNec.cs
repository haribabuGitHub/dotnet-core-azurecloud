namespace Claims.Scheduler.DA1099
{
    using Claims.Common;
    using Claims.Models;
    using Claims.Schduler.DaLegacyCommon;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// RM1099 MISC And NEC.
    /// </summary>
    public class Rm1099MiscAndNec
    {
        //Time to track the job execution (the exe will abandon the job after 
        //TIMEOUT_LIMIT seconds.
        const int TIMEOUT_LIMIT = 360000;
        private readonly Dictionary<string, string> parms;
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;
        private readonly ILogger jobLogger;

        public Rm1099MiscAndNec(Dictionary<string, string> args, IConfiguration configuration, ConnectionStrings connectionStrings, ILogger jobLogger)
        {
            this.parms = args;
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;
            this.jobLogger = jobLogger;
        }

        /// <summary>
        /// Process 1099 Misc And NEC.
        /// </summary>
        /// <param name="args"></param>
        /// <param name="configuration"></param>
        /// <param name="connectionStrings"></param>
        public int Execute()
        {
            this.jobLogger.LogInformation("1099 job started.");
            int returnStatus;
            DIMaintenance DILog;
            Da1099Job DA1099_JOB;
            int iRunTime = 0;
            DA1099_JOB = new Da1099Job("RM1099", this.jobLogger);
            DILog = new DIMaintenance(DA1099_JOB, "RM1099", configuration, connectionStrings, this.jobLogger)
            {
                ClientId = Conversion.ConvertStrToInteger(this.parms["clientid"]),
                JobId = this.parms["jobid"],
                Optionset = this.parms["optionsetid"],
            };
            DILog.ReadConfig();
            DILog.CreateOutputDirectory();
            //if (DILog.Isexportimport.ToUpper() == "EXPORT")
            //{
            //    DILog.FTPCall("TEST");
            //}
            try
            {
                if (DILog.Optionset.Length == 0)
                {
                    jobLogger.LogInformation("Required parameter optionset is missing");
                }

                if (DILog.JobId.Length == 0)
                {
                    jobLogger.LogInformation("Required parameter job id is missing");
                }

                if (DILog.ErrorMessage.Length != 0)
                {
                    DILog.CreateZip();
                    DILog.LogToDatabase();
                    DILog.PurgeFolder();
                }
                else
                {
                    if (DILog.ErrorMessage.Length == 0)
                    {
                        DA1099_JOB.Jobname = DILog.Jobname;
                        DA1099_JOB.ClientId = DILog.ClientId;
                        DA1099_JOB.JobId = DILog.JobId;
                        DA1099_JOB.Optionset = DILog.Optionset;
                        DA1099_JOB.doc_path_type = DILog.doc_path_type;
                        DA1099_JOB.FileLocation = DILog.FileLocation;
                        DA1099_JOB.FilePath1 = DILog.FilePath1;
                        DA1099_JOB.ExecuteJob(configuration);
                        while (iRunTime++ < TIMEOUT_LIMIT && DA1099_JOB.QueryJobStatus() == JobStatus.RUNNING)
                        {
                            System.Threading.Thread.Sleep(1000);
                        }

                        if (DILog.ErrorMessage.Length == 0)
                        {
                            DILog.CheckValidation();
                            DILog.GenerateLogs();
                        }
                        else
                        {
                            DILog.WriteExeLog();
                        }
                        DILog.CreateZip();
                        DILog.LogToDatabase();
                        DILog.CleanStagingTables();
                        DILog.PurgeFolder();
                    }

                    else if (DILog.ErrorMessage.Length != 0 && (DILog.ExitCode == JobStatus.JOB_FAILED || DILog.ExitCode == JobStatus.VALIDATION_FAILED))
                    {
                        DILog.CreateZip();
                        DILog.LogToDatabase();
                    }
                    else
                    {
                        Console.WriteLine("Job execution interrupted due to errors");
                        DILog.ErrorMessage = "Job execution interrupted due to errors" + " Method name :" + System.Reflection.MethodInfo.GetCurrentMethod().Name;
                    }
                }
            }
            catch (Exception e)
            {
                Console.Write(e.Message + " \n\n\n" + Environment.ExitCode);
                jobLogger.LogError(e, "Job execution interrupted due to errors" + e.Message);
            }
            finally
            {
                returnStatus = Environment.ExitCode;
                DILog.WriteLocalLogs();
            }

            return returnStatus;
        }
    }
}