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
            int returnStatus;
            DIMaintenance DILog;
            Da1099Job DA1099_JOB;
            int iRunTime = 0;
            DA1099_JOB = new Da1099Job("RM1099", configuration, this.jobLogger, Conversion.ConvertStrToInteger(this.parms["clientid"]), this.parms["languageCode"]);
            this.jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.1099.JobStarted", Conversion.ConvertStrToInteger(this.parms["clientid"]), this.parms["languageCode"]));
            DILog = new DIMaintenance(DA1099_JOB, "RM1099", configuration, connectionStrings, this.jobLogger, Conversion.ConvertStrToInteger(this.parms["clientid"]), this.parms["languageCode"])
            {
                ClientId = Conversion.ConvertStrToInteger(this.parms["clientid"]),
                JobId = this.parms["jobid"],
                Optionset = this.parms["optionsetid"],
            };
            DILog.ReadConfig();
            DILog.CreateOutputDirectory();
            try
            {
                if (DILog.Optionset.Length == 0)
                {
                    this.jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.1099.ParameterJob", Conversion.ConvertStrToInteger(this.parms["clientid"]), this.parms["languageCode"]));
                }

                if (DILog.JobId.Length == 0)
                {
                    this.jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.1099.ParameterOptionSet", Conversion.ConvertStrToInteger(this.parms["clientid"]), this.parms["languageCode"]));
                }

                if (DILog.ErrorMessage.Length != 0)
                {
                    DILog.CreateZip();
                    DILog.LogToDatabase();
                    DILog.PurgeFolder();
                }
                else
                {
                    ExecuteJob(DILog, DA1099_JOB, iRunTime);
                }
            }
            catch (Exception e)
            {
                Console.Write(e.Message + " \n\n\n" + Environment.ExitCode);
                jobLogger.LogError(e, Globalization.GetString("Claims.Scheduler.1099.Execute", Conversion.ConvertStrToInteger(this.parms["clientid"]), this.parms["languageCode"]) + e.Message);
            }
            finally
            {
                returnStatus = DILog.ExitCode == JobStatus.NO_STATUS_SET ? (int)JobStatus.SUCCESS : (int)DILog.ExitCode;
                DILog.WriteLocalLogs();
            }

            return returnStatus;
        }

        private void ExecuteJob(DIMaintenance DILog, Da1099Job DA1099_JOB, int iRunTime)
        {
            try
            {

                if (DILog.ErrorMessage.Length == 0)
                {
                    DA1099_JOB.Jobname = DILog.Jobname;
                    DA1099_JOB.ClientId = DILog.ClientId;
                    DA1099_JOB.JobId = DILog.JobId;
                    DA1099_JOB.Optionset = DILog.Optionset;
                    DA1099_JOB.Doc_path_type = DILog.Doc_path_type;
                    DA1099_JOB.FileLocation = DILog.FileLocation;
                    DA1099_JOB.FilePath1 = DILog.FilePath1;
                    DA1099_JOB.AssignUNCPath(DILog.FilePathUNC);
                    DA1099_JOB.ExecuteJob(configuration);
                    while (iRunTime++ < TIMEOUT_LIMIT && DA1099_JOB.QueryJobStatus() == JobStatus.RUNNING)
                    {
                        System.Threading.Thread.Sleep(1000);
                    }
                    DILog.AssignExitCode(DA1099_JOB.ExitCode);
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
                    DILog.ErrorMessage = Globalization.GetString("Claims.Scheduler.1099.Execute", Conversion.ConvertStrToInteger(this.parms["clientid"]), this.parms["languageCode"]) + System.Reflection.MethodInfo.GetCurrentMethod().Name;
                }
            }
            catch (Exception)
            {
                DILog.ExitCode = JobStatus.JOB_FAILED;
                throw;
            }
        }
    }
}