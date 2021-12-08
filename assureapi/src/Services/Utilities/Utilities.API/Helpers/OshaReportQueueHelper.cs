// <copyright file="OshaReportQueueHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// OshaReportQueueHelper.
    /// </summary>
    public class OshaReportQueueHelper
    {
        private readonly UserLogin userLogin;
        private readonly ConnectionStrings connectionStr;
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Initializes a new instance of the <see cref="OshaReportQueueHelper"/> class.
        /// </summary>
        /// <param name="userLogin">The Userlogin object.</param>
        /// <param name="connectionString">Connection string.</param>
        /// <param name="configuration">Configuration.</param>
        public OshaReportQueueHelper(UserLogin userLogin, ConnectionStrings connectionString, IConfiguration configuration)
        {
            this.userLogin = userLogin;
            this.connectionStr = connectionString;
            this.configKeys = configuration;
        }

        /// <summary>
        /// Get OSHA Reports in queue.
        /// </summary>
        /// <param name="type">The Osha Report type.</param>
        /// <param name="oshaReportAdaptor">The Osha Report Adaptor.</param>
        /// <returns>report json object.</returns>
        internal List<Job> GetOshaReportQueue(string type, IOshaReportAdaptor oshaReportAdaptor)
        {
            List<Job> objreport;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.userLogin.ClientId);
            XElement xmlTemplate = this.InputXmlForOshaReportQueue(type);
            objreport = oshaReportAdaptor.GetJobDetails(xmlTemplate, ref businessAdaptorErrors, this.userLogin, this.connectionStr, this.configKeys);
            if (objreport != null && objreport.Count > 0)
            {
                this.BindData(ref objreport);
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return objreport;
        }

        /// <summary>
        /// Delete OSHA reports in queue.
        /// </summary>
        /// <param name="jobId">The job Id.</param>
        /// <param name="oshaReportAdaptor">Interface instance.</param>
        /// <returns>Deleted Message.</returns>
        internal bool DeleteOshaReportQueue(int jobId, IOshaReportAdaptor oshaReportAdaptor)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.userLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XElement xmlTemplate = this.DeleteXmlForOshaReportQueue(jobId);
            bool isDeleted = oshaReportAdaptor.DeleteJobs(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, this.userLogin, this.connectionStr, this.configKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return isDeleted;
        }

        /// <summary>
        /// Bind status/startdate time.
        /// </summary>
        /// <param name="objdata">list object.</param>
        internal void BindData(ref List<Job> objdata)
        {
            int count = 0;
            foreach (Job objJob in objdata)
            {
                objdata[count].StartDate = !string.IsNullOrEmpty(objJob.StartDTTM) ? "Run @ " + objJob.StartDTTM : "Run Immediately";

                if (objJob.Assigned.Equals("0"))
                {
                    objdata[count].JobStatus = "Waiting";
                    objdata[count].ForeColor = "Gray";
                }
                else if (objJob.Complete.Equals("0"))
                {
                    objdata[count].JobStatus = string.Format("<b style='color:Blue'>Running (Started @ {0} {1})</b>", objJob.AssignedDTTM, objJob.ProgressMsg);
                    objdata[count].ForeColor = "Blue";
                }
                else if (objJob.ErrorFlag.Equals("-1"))
                {
                    objdata[count].JobStatus = string.Format("<b style='color:Red'>Error occured {0})</b>", objJob.ErrorMsg);
                    objdata[count].ForeColor = "Red";
                }
                else
                {
                    objdata[count].JobStatus = string.Format("<b style='color:green'>Complete (Started @ {0} and Completed @ {1})</b>", objJob.AssignedDTTM, objJob.CompleteDTTM);
                    objdata[count].ForeColor = "Green";
                }

                if (objJob.OutputPath.ToLower().Contains("driver"))
                {
                    ReplaceUserPassword(ref objdata, count, objJob);
                }

                count += 1;
            }
        }

        private static void ReplaceUserPassword(ref List<Job> objdata, int count, Job objJob)
        {
            var splitspwd = objJob.OutputPath.Split(new string[] { "PWD=", @";\" }, StringSplitOptions.None);
            if (splitspwd.Length >= 2)
            {
                string password = splitspwd[1];
                objdata[count].OutputPath = objJob.OutputPath.Replace(password, "****");
            }

            var splitsuser = objJob.OutputPath.Split(new string[] { "UID=", @";PWD" }, StringSplitOptions.None);
            if (splitsuser.Length >= 2)
            {
                string user = splitsuser[1];
                objdata[count].OutputPath = objJob.OutputPath.Replace(user, "****");
            }
        }

        /// <summary>
        /// InputXmlForOshaReportQueue.
        /// </summary>
        /// <param name="type">report type.</param>
        /// <returns>InputDoc For OSHA Report.</returns>
        internal XElement InputXmlForOshaReportQueue(string type)
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml.Append("<Document><ParmaList><JobId></JobId><JobName></JobName><JobDesc></JobDesc>");
            sXml.Append("<OutputPathURL></OutputPathURL><StartDTTM></StartDTTM><Assigned></Assigned>");
            sXml.Append("<AssignedDTTM></AssignedDTTM><Complete></Complete><CompleteDTTM></CompleteDTTM>");
            sXml.Append("<ErrorFlag></ErrorFlag>");
            sXml.Append("<MenuRequestType>" + type.Trim() + " </MenuRequestType>");
            sXml.Append("</ParmaList></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// DeleteXmlForOshaReportQueue.
        /// </summary>
        /// <param name="jobIds">The job Id.</param>
        /// <returns>InputDoc For delete OSHA Report.</returns>
        internal XElement DeleteXmlForOshaReportQueue(int jobIds)
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml.Append("<Document><Job>");
            sXml.Append("<JobIds>" + jobIds + "</JobIds>");
            sXml.Append("</Job></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Download OSHA reports in queue.
        /// </summary>
        /// <param name="jobId">The job Id.</param>
        /// <param name="filename">The file name.</param>
        /// <param name="oshaReportAdaptor">Interface instance.</param>
        /// <returns>Deleted Message.</returns>
        internal OshaReport DownloadOshaReportQueue(int jobId, string filename, IOshaReportAdaptor oshaReportAdaptor)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.userLogin.ClientId);
            OshaReport documentOut = new OshaReport();
            string outputpath = oshaReportAdaptor.GetOutputPathByJobID(jobId, this.userLogin, this.connectionStr, this.configKeys);
            XElement xmlTemplate = this.DownloadXmlForOshaReportQueue(jobId, filename, outputpath);
            oshaReportAdaptor.DownloadOshaReportQueue(xmlTemplate, ref documentOut, ref businessAdaptorErrors, this.userLogin, this.connectionStr, this.configKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return documentOut;
        }

        /// <summary>
        /// DownloadXmlForOshaReportQueue.
        /// </summary>
        /// <param name="jobId">The job Id.</param>
        /// <param name="filename">The file name.</param>
        /// <param name="outputPath">The outputPath.</param>
        /// <returns>InputDoc For download OSHA Report.</returns>
        internal XElement DownloadXmlForOshaReportQueue(int jobId, string filename, string outputPath)
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml.Append("<Document><Job>");
            sXml.Append("<JobIds>" + jobId + "</JobIds>");
            sXml.Append("<FileName>" + filename + "</FileName>");
            sXml.Append("<Outputpath>" + outputPath + "</Outputpath>");
            sXml.Append("</Job></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }
    }
}
