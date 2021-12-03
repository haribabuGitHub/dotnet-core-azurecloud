using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Utilities.Application.Models;
using Utilities.Infrastructure.FileStorage;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    /// Summary description for OSHAreport.
    /// </summary>
    public class OshaReport
	{
		public OshaReport(UserLogin objuserLogin, ConnectionStrings connectionstring, int p_iClientId , IConfiguration configuration)
		{
            m_sUserID = objuserLogin.UserId.ToString();
            m_sConnectionStrTM = connectionstring.TaskManagerDataSource;
            m_sConnectionStrSecurity = connectionstring.RMXSecurity;
            clientId = p_iClientId;
            userLogin = objuserLogin;
            connectionstringkeys = connectionstring;
            configKeys = configuration;
        }

		private readonly string m_sUserID;
		private readonly string m_sConnectionStrTM;
        private readonly string m_sConnectionStrSecurity;
        private readonly int clientId;
        private readonly UserLogin userLogin;
        private readonly ConnectionStrings connectionstringkeys;
        private StorageType m_DocPathType;
        private readonly IConfiguration configKeys;

        ///<Summary>
        /// Gets the details of OSHA Jobs
        ///</Summary>
        public bool GetJobDetails(XmlDocument p_objXmlDocIn, ref List<Job> p_objXmlDocOut)
        {
            string sSQL;
            string sMenuRequestType = string.Empty;
            XmlElement objSMXMLEle;  
            try
            {
                if (p_objXmlDocIn.SelectSingleNode("//MenuRequestType") != null)
                {
                    objSMXMLEle = (XmlElement)p_objXmlDocIn.SelectSingleNode("//MenuRequestType");
                    sMenuRequestType = objSMXMLEle.InnerText.Trim();
                }
                if (sMenuRequestType.Equals("adminreportqueue"))
                {
                    sSQL = @"SELECT TM_REP_JOBS.JOB_ID,JOB_NAME,JOB_DESC,OUTPUT_PATH_URL,START_DTTM,ASSIGNED,ASSIGNED_DTTM,COMPLETE,COMPLETE_DTTM,ERROR_FLAG,OUTPUT_TYPE,OUTPUT_PATH,USER_ID,TM_REP_JOB_LOG.MSG FROM TM_REP_JOBS " +
                        "LEFT OUTER JOIN TM_REP_JOB_LOG ON TM_REP_JOB_LOG.JOB_ID=TM_REP_JOBS.JOB_ID WHERE (ARCHIVED = 0 OR ARCHIVED IS NULL) ORDER BY TM_REP_JOBS.JOB_ID DESC";
                }
                else
                {
                    sSQL = @"SELECT TM_REP_JOBS.JOB_ID,JOB_NAME,JOB_DESC,OUTPUT_PATH_URL,START_DTTM,ASSIGNED,ASSIGNED_DTTM,COMPLETE,COMPLETE_DTTM,ERROR_FLAG,OUTPUT_TYPE,OUTPUT_PATH,USER_ID,TM_REP_JOB_LOG.MSG FROM TM_REP_JOBS " +
                            "LEFT OUTER JOIN TM_REP_JOB_LOG ON TM_REP_JOB_LOG.JOB_ID=TM_REP_JOBS.JOB_ID WHERE TM_REP_JOBS.USER_ID = " + m_sUserID +
                            " AND (ARCHIVED = 0 OR ARCHIVED IS NULL) ORDER BY TM_REP_JOBS.JOB_ID DESC";
                }

                p_objXmlDocOut = GetReports(sSQL, sMenuRequestType);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("AssignLayouts.Save.Error", clientId), p_objEx);
            }
            return true;
        }

        private List<Job> GetReports(string sSQL, string sMenuRequestType)
        {
            List<Job> JobDetails;
            string user;
            string userId;
            DbReader objReader;
            JobDetails = new List<Job>();
            Dictionary<string, string> userDetails = new Dictionary<string, string>();
            objReader = DbFactory.GetDbReader(m_sConnectionStrTM, sSQL);
            while (objReader.Read())
            {
                Job job = new Job()
                {
                    JobId = Conversion.ConvertObjToInt(objReader.GetValue("JOB_ID"),clientId),
                    JobName = Conversion.ConvertObjToStr(objReader.GetValue("JOB_NAME")),
                    JobDesc = Conversion.ConvertObjToStr(objReader.GetValue("JOB_DESC")),
                    OutputPathURL = Conversion.ConvertObjToStr(objReader.GetValue("OUTPUT_PATH_URL"))
                };
                string StartDTTM = Conversion.ConvertObjToStr(objReader.GetValue("START_DTTM"));

                job.StartDTTM = string.IsNullOrEmpty(StartDTTM) ? string.Empty : Conversion.ToDate(StartDTTM).ToString();
                job.Assigned = Conversion.ConvertObjToStr(objReader.GetValue("ASSIGNED"));
                job.AssignedDTTM = Conversion.ToDate(Conversion.ConvertObjToStr(objReader.GetValue("ASSIGNED_DTTM"))).ToString();
                job.Complete = Conversion.ConvertObjToStr(objReader.GetValue("COMPLETE"));
                job.CompleteDTTM = Conversion.ToDate(Conversion.ConvertObjToStr(objReader.GetValue("COMPLETE_DTTM"))).ToString();
                job.ErrorFlag = Conversion.ConvertObjToStr(objReader.GetValue("ERROR_FLAG"));
                job.OutputType = Conversion.ConvertObjToStr(objReader.GetValue("OUTPUT_TYPE"));
                job.OutputPath = Conversion.ConvertObjToStr(objReader.GetValue("OUTPUT_PATH"));

                string ProgressMsg = Conversion.ConvertObjToStr(objReader.GetValue("COMPLETE"));
                job.ProgressMsg = ProgressMsg.Equals("0") ? ProgressMsg : string.Empty;

                string ErrorMsg = Conversion.ConvertObjToStr(objReader.GetValue("ERROR_FLAG"));
                job.ErrorMsg = ErrorMsg.Equals("-1") ? ErrorMsg : string.Empty;

                userId = Conversion.ConvertObjToStr(objReader.GetValue("USER_ID"));
                if (sMenuRequestType.Equals("adminreportqueue") && !string.IsNullOrEmpty(userId))
                {
                    user = GetUser(userId,ref userDetails);

                    job.User = user;
                }
                JobDetails.Add(job);
            }

            return JobDetails;
        }

        private string GetUser(string userId, ref Dictionary<string, string> userDetails)
        {
            string user = string.Empty;
            string sSQL;
            if (userDetails.ContainsKey(userId))
            {
                user = userDetails[userId];
            }
            else
            {
                sSQL = @"SELECT DISTINCT USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME,USER_DETAILS_TABLE.LOGIN_NAME " +
                        "FROM USER_TABLE,USER_DETAILS_TABLE WHERE USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID and USER_TABLE.USER_ID = '" + Conversion.ConvertObjToStr(userId) + "'ORDER BY USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME ";
                using DbReader objRdr = DbFactory.GetDbReader(m_sConnectionStrSecurity, sSQL);
                if (objRdr.Read())
                {
                    user = Conversion.ConvertObjToStr(objRdr.GetValue("LOGIN_NAME")) + " (" + Conversion.ConvertObjToStr(objRdr.GetValue("FIRST_NAME")) + " " + Conversion.ConvertObjToStr(objRdr.GetValue("LAST_NAME")) + ")";
                    userDetails.Add(userId, user);
                }
            }

            return user;
        }


        ///<Summary>
        /// Deletes  OSHA Jobs
        ///</Summary>
        public bool DeleteJobs(XmlDocument p_objXmlIn)
        {
            string sSQL;
            string JobIds = string.Empty;
            StringBuilder sTMJobIDs = new StringBuilder();
            try
            {
                if (p_objXmlIn.SelectSingleNode("//Job/JobIds") != null)
                {
                    JobIds = p_objXmlIn.SelectSingleNode("//Job/JobIds").InnerText;
                }

                if (JobIds != string.Empty)
                {
                    sSQL = "SELECT OUTPUT_PATH FROM TM_REP_JOBS WHERE COMPLETE <> 0 AND JOB_ID IN (" + JobIds + ") AND USER_ID = " + m_sUserID;
                    using (DbReader objReader = DbFactory.GetDbReader(m_sConnectionStrTM, sSQL))
                    {
                        while (objReader.Read())
                        {
                            string FileName = Conversion.ConvertObjToStr(objReader.GetValue("OUTPUT_PATH"));
                            if (File.Exists(FileName))
                                System.IO.File.Delete(FileName);
                        }
                    }

                    sSQL = @"select TM_JOBS_ID FROM TM_REP_JOBS WHERE JOB_ID IN (" + JobIds + ")";
                    using (DbReader objReader = DbFactory.GetDbReader(m_sConnectionStrTM, sSQL))
                    {
                        while (objReader.Read())
                        {
                            if (string.IsNullOrEmpty(sTMJobIDs.ToString()))
                            {
                                sTMJobIDs.Append(Conversion.ConvertObjToStr(objReader.GetValue("TM_JOBS_ID")));
                            }
                            else
                            {
                                sTMJobIDs.Append(",");
                                sTMJobIDs.Append(Conversion.ConvertObjToStr(objReader.GetValue("TM_JOBS_ID")));
                            }
                        }
                    }
                    DeleteJob(JobIds, sTMJobIDs.ToString());
                }


            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("AssignLayouts.Save.Error", clientId), p_objEx);
            }
            return true;

        }

        private void DeleteJob(string JobIds, string sTMJobIDs)
        {
            string sSQL;
            StringBuilder sTMScheduleIDs= new StringBuilder();
            DbCommand objCommand;
            DbConnection objConn;
            objConn = DbFactory.GetDbConnection(m_sConnectionStrTM);
            objConn.Open();
            objCommand = objConn.CreateCommand();
            if (sTMJobIDs != string.Empty)
            {

                sSQL = "DELETE FROM TM_JOBS WHERE JOB_ID IN (" + sTMJobIDs + ")";
                objCommand.CommandText = sSQL;
                objCommand.ExecuteNonQuery();
            }
            sSQL = @"select TM_SCHEDULE_ID FROM TM_REP_JOBS WHERE JOB_ID IN (" + JobIds + ")";
            using (DbReader objReader = DbFactory.GetDbReader(m_sConnectionStrTM, sSQL))
            {
                while (objReader.Read())
                {
                    string TMScheduleIDs = Conversion.ConvertObjToStr(objReader.GetValue("TM_SCHEDULE_ID"));
                    if (TMScheduleIDs != string.Empty)
                    {
                        if (string.IsNullOrEmpty(sTMScheduleIDs.ToString()))
                        {
                            sTMScheduleIDs.Append(TMScheduleIDs);
                        }
                        else
                        {
                            sTMScheduleIDs.Append(",");
                            sTMScheduleIDs.Append(TMScheduleIDs);
                        }
                    }
                }
            }
            if (!string.IsNullOrEmpty(sTMScheduleIDs.ToString()))
            {
                sSQL = "DELETE FROM TM_SCHEDULE WHERE SCHEDULE_ID IN (" + sTMScheduleIDs.ToString() + ")";
                objCommand.CommandText = sSQL;
                objCommand.ExecuteNonQuery();
            }
            sSQL = "DELETE FROM TM_REP_JOBS WHERE JOB_ID IN (" + JobIds + ") AND USER_ID = " + m_sUserID;

            objCommand.CommandText = sSQL;
            objCommand.ExecuteNonQuery();
            objConn.Close();
        }

        /// <summary>
        /// Download OSHA Report queue
        /// </summary>
        /// <param name="p_objXmlDocIn">input XML.</param>
        /// <param name="p_objDocOut">Output json object</param>
        /// <returns></returns>
        public bool GetReportsDatabyJobID(XmlDocument p_objXmlDocIn, ref Utilities.Application.Models.OshaReport p_objDocOut)
        {
            string sFileName;
            bool bCloudDeployed;
            string outPutPath;
            string JobID;
            FileStream objFileStream;
            Task<MemoryStream> obj_mstream;
            MemoryStream memoryStream;
            BinaryReader objBinaryReader;
            byte[] arrByte;
            int iDocPathType = userLogin.objRiskmasterDatabase.DocPathType;
            string sGlobalDocpath = userLogin.objRiskmasterDatabase.GlobalDocPath;
            if (iDocPathType == 1)
            {
                m_DocPathType = StorageType.DatabaseStorage;
            }
            else if (iDocPathType == 2)
            {
                m_DocPathType = StorageType.S3BucketStorage;
            }
            else
            {
                m_DocPathType = StorageType.FileSystemStorage;
            }

            bCloudDeployed = Conversion.CastToType<bool>(ConfigurationManager.AppSettings["CloudDeployed"], out _);
            outPutPath = p_objXmlDocIn.SelectSingleNode("//Outputpath").InnerText;
            JobID = p_objXmlDocIn.SelectSingleNode("//JobIds").InnerText;
            sFileName = p_objXmlDocIn.SelectSingleNode("//FileName").InnerText;
            if (bCloudDeployed)
            {
                FileStorageManager objFileStorage = new FileStorageManager(m_DocPathType, sGlobalDocpath, clientId, configKeys, connectionstringkeys);
                obj_mstream = objFileStorage.RetrieveFile(sFileName);
                memoryStream = obj_mstream.Result;
                p_objDocOut.ReportName = sFileName;
                p_objDocOut.Reportbase64 = Convert.ToBase64String(memoryStream.ToArray());
            }
            else
            {
                if (!File.Exists(outPutPath))
                {
                    throw new FileNotFoundException("Can not get DocPath. Check record for JOB_ID=" + JobID + " in TM_REP_JOBS table.<br/>");
                }
                objFileStream = new FileStream(outPutPath, FileMode.Open, FileAccess.Read);
                memoryStream = new MemoryStream((int)objFileStream.Length);
                objBinaryReader = new BinaryReader(objFileStream);
                arrByte = objBinaryReader.ReadBytes((int)objFileStream.Length);
                memoryStream.Write(arrByte, 0, (int)objFileStream.Length);
                p_objDocOut.ReportName = sFileName;
                p_objDocOut.Reportbase64 = Convert.ToBase64String(memoryStream.ToArray());
            }

            return true;
        }

        ///<Summary>
        /// Gets the output path by JobID
        ///</Summary>
        ///<param name="p_objXmlIn">input XML.</param>
        public string GetOutputPathByJobID(int jobId)
        {
            string sSQL;
            string p_objXmlOutPath = string.Empty;
            sSQL = "SELECT OUTPUT_PATH FROM TM_REP_JOBS WHERE JOB_ID =" + jobId;
            using (DbReader objReader = DbFactory.GetDbReader(m_sConnectionStrTM, sSQL))
            {
                if (objReader.Read())
                {
                    p_objXmlOutPath = Conversion.ConvertObjToStr(objReader.GetValue("OUTPUT_PATH"));
                }
            }
            return p_objXmlOutPath;
        }

    }
}
