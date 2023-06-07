namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Text;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Settings;

    /// <summary>
    /// TaskManager class.
    /// </summary>
    public partial class TaskManager
    {
        /// <summary>
        /// Gets the jobs.
        /// </summary>
        /// <param name="pageSize">Size of the i page.</param>
        /// <param name="pageNumber">The p i page number.</param>
        /// <param name="langCode">The p s language code.</param>
        /// <param name="filterTaskTypeId">The filter task type identifier.</param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        /// <exception cref="RMAppException"></exception>
        public XmlDocument GetJobs(int pageSize, int pageNumber, string langCode, int filterTaskTypeId = 0, string searchFilter = "", string sortExpression = "", string authenticationToken = "")
        {
            XmlDocument xmlDocument;
            try
            {
                int size = Conversion.ConvertObjToInt(UTILITY.GetConfigUtilitySettings(this.dataBaseConnstring, this.clientId, configKeys, Convert.ToInt32(langCode), authenticationToken)["TMPagingRecords"], this.clientId);
                pageSize = size.Equals(default) ? pageSize : size;
                xmlDocument = new XmlDocument();
                XmlElement objTmpElement = xmlDocument.CreateElement("TaskDocument");
                xmlDocument.AppendChild(objTmpElement);
                XmlElement objTmp = xmlDocument.CreateElement("TaskInfoList");
                objTmp.SetAttribute("rowstart", "");
                objTmp.SetAttribute("rowend", "");
                objTmp.SetAttribute("totalrecords", "");
                objTmp.SetAttribute("pagesize", "");
                objTmp.SetAttribute("pagenumber", "");
                objTmp.SetAttribute("totalpages", "");
                objTmpElement.AppendChild(objTmp);

                objTmpElement = xmlDocument.CreateElement("listhead");
                objTmp.AppendChild(objTmpElement);

                objTmp = xmlDocument.CreateElement("taskname");

                objTmp.InnerText = string.Empty;
                objTmpElement.AppendChild(objTmp);
                objTmp = xmlDocument.CreateElement("description");
                objTmp.InnerText = string.Empty;
                objTmpElement.AppendChild(objTmp);
                objTmp = xmlDocument.CreateElement("taskstate");

                objTmp.InnerText = string.Empty;
                objTmpElement.AppendChild(objTmp);
                objTmp = xmlDocument.CreateElement("startdttm");

                objTmp.InnerText = string.Empty;
                objTmpElement.AppendChild(objTmp);
                objTmp = xmlDocument.CreateElement("enddttm");

                objTmp.InnerText = string.Empty;
                objTmpElement.AppendChild(objTmp);
                objTmp = xmlDocument.CreateElement("jobstateid");
                objTmp.InnerText = "Job State Id";
                objTmpElement.AppendChild(objTmp);
                string sSQL;
                sSQL = this.RunningJobSql(searchFilter, sortExpression, authenticationToken);
                DataSet objDataset = DbFactory.GetDataSet(this.ConnectionString, sSQL, this.clientId);

                this.SetRunningData(langCode, xmlDocument, ref objTmpElement, ref objTmp, objDataset, pageNumber, pageSize);

                objTmpElement = (XmlElement)xmlDocument.SelectSingleNode("//TaskDocument");
                objTmp = xmlDocument.CreateElement("ArchivedTaskInfoList");
                objTmp.SetAttribute("rowstart", "");
                objTmp.SetAttribute("rowend", "");
                objTmp.SetAttribute("totalrecords", "");
                objTmp.SetAttribute("pagesize", "");
                objTmp.SetAttribute("pagenumber", "");
                objTmp.SetAttribute("totalpages", "");
                objTmpElement.AppendChild(objTmp);

                objTmpElement = xmlDocument.CreateElement("listhead");
                objTmp.AppendChild(objTmpElement);

                objTmp = xmlDocument.CreateElement("taskname");
                objTmp.InnerText = string.Empty;
                objTmpElement.AppendChild(objTmp);
                objTmp = xmlDocument.CreateElement("description");
                objTmp.InnerText = string.Empty;
                objTmpElement.AppendChild(objTmp);
                objTmp = xmlDocument.CreateElement("taskstate");
                objTmp.InnerText = string.Empty;
                objTmpElement.AppendChild(objTmp);
                objTmp = xmlDocument.CreateElement("startdttm");
                objTmp.InnerText = string.Empty;
                objTmpElement.AppendChild(objTmp);
                objTmp = xmlDocument.CreateElement("enddttm");
                objTmp.InnerText = string.Empty;
                objTmpElement.AppendChild(objTmp);
                objTmp = xmlDocument.CreateElement("dataintegratorjob");
                objTmp.InnerText = "Data Integrator Job";
                objTmpElement.AppendChild(objTmp);

                objTmp = xmlDocument.CreateElement("jobstateid");
                objTmp.InnerText = "Job State Id";
                objTmpElement.AppendChild(objTmp);
                sSQL = this.SetJobsQuery(filterTaskTypeId, searchFilter, sortExpression, authenticationToken);

                objDataset = DbFactory.GetDataSet(this.ConnectionString, sSQL, this.clientId);

                int totalRecords = objDataset.Tables[0].Rows.Count;

                if (pageNumber == 0)
                {
                    pageNumber = 1;
                }

                int iTotalPages = ((totalRecords - 1) / pageSize) + 1;

                int iRowStart = (pageNumber - 1) * pageSize;
                int iRowEnd = iRowStart + pageSize;
                if (iRowEnd > (totalRecords - 1))
                {
                    iRowEnd = totalRecords;
                }

                XmlNode objNode = xmlDocument.SelectSingleNode("//ArchivedTaskInfoList");

                if (objNode != null)
                {
                    objNode.Attributes["rowstart"].Value = iRowStart.ToString();
                    objNode.Attributes["rowend"].Value = iRowEnd.ToString();
                    objNode.Attributes["totalrecords"].Value = totalRecords.ToString();
                    objNode.Attributes["pagesize"].Value = pageSize.ToString();
                    objNode.Attributes["pagenumber"].Value = pageNumber.ToString();
                    objNode.Attributes["totalpages"].Value = iTotalPages.ToString();
                }

                for (int i = iRowStart; i < iRowEnd; i++)
                {
                    objTmp = (XmlElement)xmlDocument.SelectSingleNode("//ArchivedTaskInfoList");

                    objTmpElement = xmlDocument.CreateElement("option");
                    objTmp.AppendChild(objTmpElement);

                    objTmp = xmlDocument.CreateElement("taskname");
                    objTmp.InnerText = objDataset.Tables[0].Rows[i]["JOB_NAME"].ToString();
                    objTmpElement.AppendChild(objTmp);

                    objTmp = xmlDocument.CreateElement("description");
                    objTmp.InnerText = objDataset.Tables[0].Rows[i]["DESCRIPTION"].ToString();
                    objTmpElement.AppendChild(objTmp);

                    objTmp = xmlDocument.CreateElement("taskstate");
                    string jobState = objTmp.InnerText = objDataset.Tables[0].Rows[i]["JOB_STATE"].ToString();
                    objTmpElement.AppendChild(objTmp);

                    this.GetStatus(jobState, out string type);
                    objTmp = xmlDocument.CreateElement("status");
                    objTmp.SetAttribute("type", type);
                    objTmp.SetAttribute("state", jobState);
                    objTmpElement.AppendChild(objTmp);

                    objTmp = xmlDocument.CreateElement("entity");
                    objTmp.SetAttribute("state", jobState);
                    objTmpElement.AppendChild(objTmp);

                    objTmp = xmlDocument.CreateElement("startdttm");
                    if (objDataset.Tables[0].Rows[i]["START_DTTM"].ToString() != "")
                    {
                        string StartDate = objDataset.Tables[0].Rows[i]["START_DTTM"].ToString();
                        objTmp.InnerText = this.GetTMUIDate(StartDate, langCode, this.clientId);
                    }
                    else
                    {
                        objTmp.InnerText = "";
                    }

                    objTmpElement.AppendChild(objTmp);
                    objTmp = xmlDocument.CreateElement("enddttm");
                    if (objDataset.Tables[0].Rows[i]["END_DTTM"].ToString() != "")
                    {

                        string EndDate = objDataset.Tables[0].Rows[i]["END_DTTM"].ToString();
                        objTmp.InnerText = this.GetTMUIDate(EndDate, langCode, this.clientId);
                    }
                    else
                    {
                        objTmp.InnerText = "";
                    }

                    objTmpElement.AppendChild(objTmp);
                    objTmp = xmlDocument.CreateElement("jobid");
                    objTmp.InnerText = objDataset.Tables[0].Rows[i]["JOB_ID"].ToString();
                    objTmpElement.AppendChild(objTmp);

                    // This HIDDEN column will be used to determine whether it is a Data Integrator job or not.
                    objTmp = xmlDocument.CreateElement("dataintegratorjob");
                    int taskTypeId = Conversion.ConvertObjToInt(objDataset.Tables[0].Rows[i]["TASK_TYPE_ID"], this.clientId);
                    string systemModuleName = this.GetSystemModuleName(taskTypeId);
                    objTmp.InnerText = (string.Compare(systemModuleName, TASK_AUTO_MAIL_MERGE, true) == 0) || (string.Compare(systemModuleName, TASK_AUTOFUNDSBATCH, true) == 0) || (string.Compare(systemModuleName, TASK_CLAIM_BALANCING, true) == 0) ? "True" : Conversion.ConvertObjToStr(this.IsDetailedStatusDisabled(taskTypeId));
                    objTmpElement.AppendChild(objTmp);
                    objTmp = xmlDocument.CreateElement("jobstateid");
                    objTmp.InnerText = string.Empty;
                    objTmpElement.AppendChild(objTmp);
                }
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Claims.Application.RMUtilities.TaskManager.GetJobs.Error", this.clientId), objException);
            }

            return xmlDocument;
        }

        private void SetRunningData(string langCode, XmlDocument xmlDocument, ref XmlElement objTmpElement, ref XmlElement objTmp, DataSet objDataset, int pageNumber, int pageSize)
        {
            int totalRecords = objDataset.Tables[0].Rows.Count;

            if (pageNumber == 0)
            {
                pageNumber = 1;
            }

            int iTotalPages = ((totalRecords - 1) / pageSize) + 1;

            int iRowStart = (pageNumber - 1) * pageSize;
            int iRowEnd = iRowStart + pageSize;
            if (iRowEnd > (totalRecords - 1))
            {
                iRowEnd = totalRecords;
            }

            XmlNode objNode = xmlDocument.SelectSingleNode("//TaskInfoList");

            if (objNode != null)
            {
                objNode.Attributes["rowstart"].Value = iRowStart.ToString();
                objNode.Attributes["rowend"].Value = iRowEnd.ToString();
                objNode.Attributes["totalrecords"].Value = totalRecords.ToString();
                objNode.Attributes["pagesize"].Value = pageSize.ToString();
                objNode.Attributes["pagenumber"].Value = pageNumber.ToString();
                objNode.Attributes["totalpages"].Value = iTotalPages.ToString();
            }

            for (int i = iRowStart; i < iRowEnd; i++)
            {
                objTmp = (XmlElement)xmlDocument.SelectSingleNode("//TaskInfoList");

                objTmpElement = xmlDocument.CreateElement("option");
                objTmp.AppendChild(objTmpElement);

                objTmp = xmlDocument.CreateElement("taskname");
                objTmp.InnerText = objDataset.Tables[0].Rows[i]["JOB_NAME"].ToString();
                objTmpElement.AppendChild(objTmp);

                objTmp = xmlDocument.CreateElement("description");
                objTmp.InnerText = objDataset.Tables[0].Rows[i]["DESCRIPTION"].ToString();
                objTmpElement.AppendChild(objTmp);

                objTmp = xmlDocument.CreateElement("taskstate");
                string jobState = objTmp.InnerText = objDataset.Tables[0].Rows[i]["JOB_STATE"].ToString();
                objTmpElement.AppendChild(objTmp);

                this.GetStatus(jobState, out string type);
                objTmp = xmlDocument.CreateElement("status");
                objTmp.SetAttribute("type", type);
                objTmp.SetAttribute("state", jobState);
                objTmpElement.AppendChild(objTmp);

                objTmp = xmlDocument.CreateElement("entity");
                objTmp.SetAttribute("state", jobState);
                objTmpElement.AppendChild(objTmp);

                objTmp = xmlDocument.CreateElement("startdttm");
                if (objDataset.Tables[0].Rows[i]["START_DTTM"].ToString() != "")
                {
                    string StartDate = objDataset.Tables[0].Rows[i]["START_DTTM"].ToString();
                    objTmp.InnerText = this.GetTMUIDate(StartDate, langCode, this.clientId);
                }
                else
                {
                    objTmp.InnerText = "";
                }

                objTmpElement.AppendChild(objTmp);
                objTmp = xmlDocument.CreateElement("enddttm");
                if (objDataset.Tables[0].Rows[i]["END_DTTM"].ToString() != "")
                {
                    string EndDate = objDataset.Tables[0].Rows[i]["END_DTTM"].ToString();
                    objTmp.InnerText = this.GetTMUIDate(EndDate, langCode, this.clientId);
                }
                else
                {
                    objTmp.InnerText = "";
                }

                objTmpElement.AppendChild(objTmp);
                objTmp = xmlDocument.CreateElement("jobid");
                objTmp.InnerText = objDataset.Tables[0].Rows[i]["JOB_ID"].ToString();
                objTmpElement.AppendChild(objTmp);

                // This HIDDEN column will be used to determine whether it is a Data Integrator job or not.
                objTmp = xmlDocument.CreateElement("dataintegratorjob");
                int taskTypeId = Conversion.ConvertObjToInt(objDataset.Tables[0].Rows[i]["TASK_TYPE_ID"], this.clientId);
                string systemModuleName = this.GetSystemModuleName(taskTypeId);
                objTmp.InnerText = (string.Compare(systemModuleName, TASK_AUTO_MAIL_MERGE, true) == 0) || (string.Compare(systemModuleName, TASK_AUTOFUNDSBATCH, true) == 0) || (string.Compare(systemModuleName, TASK_CLAIM_BALANCING, true) == 0) ? "-1" : Conversion.ConvertObjToStr(this.IsDetailedStatusDisabled(taskTypeId));
                objTmpElement.AppendChild(objTmp);

                objTmp = xmlDocument.CreateElement("jobstateid");
                objTmp.InnerText = "";
                objTmpElement.AppendChild(objTmp);
            }
        }

        private string SetJobsQuery(int filterTaskTypeId, string searchFilter, string sortExpression, string token)
        {
            string sSQL;
            if (string.Equals(RMConfigurationManager.GetAppSetting(this.configKeys, "ShowNonMigratedTMJobs", this.clientId, authToken:token), "true", StringComparison.OrdinalIgnoreCase))
            {
                if (filterTaskTypeId.Equals(0))
                {
                    sSQL = string.Format("SELECT JOB_ID, DESCRIPTION, TM_TASK_TYPE.TASK_TYPE_ID, JOB_STATE, START_DTTM, END_DTTM, JOB_NAME FROM TM_JOBS_HIST INNER JOIN TM_TASK_TYPE ON TM_JOBS_HIST.TASK_TYPE_ID = TM_TASK_TYPE.TASK_TYPE_ID  INNER JOIN TM_JOB_STATE ON TM_JOBS_HIST.JOB_STATE_ID = TM_JOB_STATE.JOB_STATE_ID WHERE TM_JOBS_HIST.IS_UX_JOB =1 AND (TM_DSNID= {0} OR TM_DSNID = 0) ", this.dataSourceId);
                }
                else if (filterTaskTypeId.Equals(6))
                {
                    sSQL = string.Format("SELECT JOB_ID, DESCRIPTION, TM_TASK_TYPE.TASK_TYPE_ID, JOB_STATE, START_DTTM, END_DTTM, JOB_NAME FROM TM_JOBS INNER JOIN TM_TASK_TYPE ON TM_JOBS.TASK_TYPE_ID = TM_TASK_TYPE.TASK_TYPE_ID  INNER JOIN TM_JOB_STATE ON TM_JOBS.JOB_STATE_ID = TM_JOB_STATE.JOB_STATE_ID WHERE TM_JOBS.IS_UX_JOB =1 AND (TM_DSNID = {0} OR TM_DSNID = 0) AND TM_JOB_STATE.JOB_STATE_ID = {1}", this.dataSourceId, filterTaskTypeId);
                }
                else
                {
                    sSQL = string.Format("SELECT JOB_ID, DESCRIPTION, TM_TASK_TYPE.TASK_TYPE_ID, JOB_STATE, START_DTTM, END_DTTM, JOB_NAME FROM TM_JOBS_HIST INNER JOIN TM_TASK_TYPE ON TM_JOBS_HIST.TASK_TYPE_ID = TM_TASK_TYPE.TASK_TYPE_ID  INNER JOIN TM_JOB_STATE ON TM_JOBS_HIST.JOB_STATE_ID = TM_JOB_STATE.JOB_STATE_ID WHERE TM_JOBS_HIST.IS_UX_JOB =1 AND (TM_DSNID= {0} OR TM_DSNID = 0) AND TM_JOB_STATE.JOB_STATE_ID = {1} ", this.dataSourceId, filterTaskTypeId);
                }
            }
            else
            {
                if (filterTaskTypeId.Equals(0))
                {
                    sSQL = string.Format("SELECT JOB_ID, DESCRIPTION, TM_TASK_TYPE.TASK_TYPE_ID, JOB_STATE, START_DTTM, END_DTTM, JOB_NAME FROM TM_JOBS_HIST INNER JOIN TM_TASK_TYPE ON TM_JOBS_HIST.TASK_TYPE_ID = TM_TASK_TYPE.TASK_TYPE_ID  INNER JOIN TM_JOB_STATE ON TM_JOBS_HIST.JOB_STATE_ID = TM_JOB_STATE.JOB_STATE_ID WHERE TM_JOBS_HIST.IS_UX_JOB =1 AND TM_DSNID= {0}", this.dataSourceId);
                }
                else if (filterTaskTypeId.Equals(6))
                {
                    sSQL = string.Format("SELECT JOB_ID, DESCRIPTION, TM_TASK_TYPE.TASK_TYPE_ID, JOB_STATE, START_DTTM, END_DTTM, JOB_NAME FROM TM_JOBS INNER JOIN TM_TASK_TYPE ON TM_JOBS.TASK_TYPE_ID = TM_TASK_TYPE.TASK_TYPE_ID  INNER JOIN TM_JOB_STATE ON TM_JOBS.JOB_STATE_ID = TM_JOB_STATE.JOB_STATE_ID WHERE TM_JOBS.IS_UX_JOB =1 AND TM_DSNID = {0} AND TM_JOB_STATE.JOB_STATE_ID = {1} ", this.dataSourceId, filterTaskTypeId);
                }
                else
                {
                    sSQL = string.Format("SELECT JOB_ID, DESCRIPTION, TM_TASK_TYPE.TASK_TYPE_ID, JOB_STATE, START_DTTM, END_DTTM, JOB_NAME FROM TM_JOBS_HIST INNER JOIN TM_TASK_TYPE ON TM_JOBS_HIST.TASK_TYPE_ID = TM_TASK_TYPE.TASK_TYPE_ID  INNER JOIN TM_JOB_STATE ON TM_JOBS_HIST.JOB_STATE_ID = TM_JOB_STATE.JOB_STATE_ID WHERE TM_JOBS_HIST.IS_UX_JOB =1 AND TM_DSNID= {0} AND TM_JOB_STATE.JOB_STATE_ID = {1} ", this.dataSourceId, filterTaskTypeId);
                }
            }

            if (!string.IsNullOrEmpty(searchFilter))
            {
                sSQL = $"{sSQL} AND {searchFilter}";
            }
            sSQL = !string.IsNullOrEmpty(sortExpression) ? $"{sSQL} ORDER BY {sortExpression}" : $"{sSQL} ORDER BY START_DTTM DESC";
            return sSQL;
        }

        private string RunningJobSql(string searchFilter, string sortExpression, string token)
        {
            string sSQL;
            if (string.Equals(RMConfigurationManager.GetAppSetting(this.configKeys, "ShowNonMigratedTMJobs", this.clientId, authToken:token), "true", StringComparison.OrdinalIgnoreCase))
            {
                sSQL = string.Format("SELECT JOB_ID, DESCRIPTION, TM_TASK_TYPE.TASK_TYPE_ID, JOB_STATE, START_DTTM, END_DTTM, JOB_NAME FROM TM_JOBS INNER JOIN TM_TASK_TYPE ON TM_JOBS.TASK_TYPE_ID = TM_TASK_TYPE.TASK_TYPE_ID  INNER JOIN TM_JOB_STATE ON TM_JOBS.JOB_STATE_ID = TM_JOB_STATE.JOB_STATE_ID WHERE TM_JOBS.IS_UX_JOB =1 AND (TM_DSNID = {0} OR TM_DSNID = 0) ", this.dataSourceId);
            }
            else
            {
                sSQL = string.Format("SELECT JOB_ID, DESCRIPTION, TM_TASK_TYPE.TASK_TYPE_ID, JOB_STATE, START_DTTM, END_DTTM, JOB_NAME FROM TM_JOBS INNER JOIN TM_TASK_TYPE ON TM_JOBS.TASK_TYPE_ID = TM_TASK_TYPE.TASK_TYPE_ID  INNER JOIN TM_JOB_STATE ON TM_JOBS.JOB_STATE_ID = TM_JOB_STATE.JOB_STATE_ID WHERE TM_JOBS.IS_UX_JOB =1 AND TM_DSNID = {0} ", this.dataSourceId);
            }

            if (!string.IsNullOrEmpty(searchFilter))
            {
                sSQL = $"{sSQL} AND {searchFilter}";
            }
            sSQL = !string.IsNullOrEmpty(sortExpression) ? $"{sSQL} ORDER BY {sortExpression}" : $"{sSQL} ORDER BY START_DTTM DESC";
            return sSQL;
        }

        private void GetStatus(string jobState, out string jobType)
        {
            switch (jobState.ToLower())
            {
                case "completed with error":
                case "failure to launch":
                    {
                        jobType = "danger";
                    }
                    break;
                case "disabled":
                case "scheduled to abort":
                case "aborted":
                    {
                        jobType = "secondary";
                    }
                    break;
                case "running":
                    {
                        jobType = "warning progress-bar-animated";
                    }
                    break;
                case "completed":
                    {
                        jobType = "success";
                    }
                    break;
                case "scheduled to run":
                    {
                        jobType = "dark";
                    }
                    break;
                case "pending user verification":
                case "completed with validation errors":
                    {
                        jobType = "validation-error";
                    }
                    break;
                default:
                    {
                        jobType = "light";
                    }
                    break;
            }
        }

        public XmlDocument GetAccList(XmlDocument xmlDocument)
        {
            int iAccId = 0;
            int iEFTCodeId = 0;
            int iOrgHierarchyLevel = 0;
            try
            {
                XmlNode objTempNode = xmlDocument.SelectSingleNode("//AccountId");
                if (objTempNode != null)
                {
                    iAccId = Conversion.CastToType<int>(objTempNode.InnerText, out bool bInSuccess);
                }
                XmlNode objNode = xmlDocument.SelectSingleNode("//Account");
                string sSQL = "SELECT ACCOUNT_ID, ACCOUNT_NAME,IS_EFT_ACCOUNT FROM ACCOUNT ORDER BY ACCOUNT_NAME";
                using DbReader objReader = DbFactory.GetDbReader(this.dataBaseConnstring, sSQL.ToString());
                XmlElement objNewElm;
                XmlElement objTempElm;
                while (objReader.Read())
                {
                    objTempElm = xmlDocument.CreateElement("AccountList");
                    objNewElm = xmlDocument.CreateElement("ACCOUNT_ID");
                    objNewElm.InnerText = objReader.GetInt32("ACCOUNT_ID").ToString();
                    if (iAccId == 0) iAccId = objReader.GetInt32("ACCOUNT_ID");
                    objTempElm.AppendChild(objNewElm);
                    objNewElm = xmlDocument.CreateElement("ACCOUNT_NAME");
                    objNewElm.InnerText = objReader.GetString("ACCOUNT_NAME");
                    objTempElm.AppendChild(objNewElm);

                    objNewElm = xmlDocument.CreateElement("IS_EFT_ACCOUNT");
                    objNewElm.InnerText = objReader.GetBoolean("IS_EFT_ACCOUNT").ToString();
                    objTempElm.AppendChild(objNewElm);

                    objNode.AppendChild(objTempElm);
                }
                objReader.Close();
                objNode = xmlDocument.SelectSingleNode("//Stock");
                sSQL = "SELECT STOCK_ID, STOCK_NAME FROM CHECK_STOCK WHERE ACCOUNT_ID = " + iAccId + " ORDER BY STOCK_NAME";
                using DbReader objReader1 = DbFactory.GetDbReader(this.dataBaseConnstring, sSQL.ToString());
                while (objReader1.Read())
                {
                    objTempElm = xmlDocument.CreateElement("StockList");
                    objNewElm = xmlDocument.CreateElement("STOCK_ID");
                    objNewElm.InnerText = objReader1.GetInt32("STOCK_ID").ToString();
                    objTempElm.AppendChild(objNewElm);
                    objNewElm = xmlDocument.CreateElement("STOCK_NAME");
                    objNewElm.InnerText = objReader1.GetString("STOCK_NAME");
                    objTempElm.AppendChild(objNewElm);
                    objNode.AppendChild(objTempElm);
                }

                objNode = xmlDocument.SelectSingleNode("//DistributionTypes");
                sSQL = " Select C.CODE_ID, CT.CODE_DESC  from CHECK_PRINT_OPTIONS CPO inner join CODES C on CPO.DSTRBN_TYPE_CODE = C.CODE_ID iNNER JOIN CODES_TEXT CT on C.CODE_ID = CT.CODE_ID ORDER BY C.CODE_ID";
                using DbReader objReader2 = DbFactory.GetDbReader(this.dataBaseConnstring, sSQL);
                while (objReader.Read())
                {
                    objTempElm = xmlDocument.CreateElement("DistributionType");
                    objNewElm = xmlDocument.CreateElement("DistributionTypeId");
                    objNewElm.InnerText = objReader2.GetInt32("CODE_ID").ToString();
                    objTempElm.AppendChild(objNewElm);
                    objNewElm = xmlDocument.CreateElement("DistributionTypeDesc");
                    objNewElm.InnerText = objReader2.GetString("CODE_DESC");
                    objTempElm.AppendChild(objNewElm);
                    objNode.AppendChild(objTempElm);
                }
                using (LocalCache objCache = new LocalCache(this.dataBaseConnstring, this.clientId, this.configKeys, this.connectionStrings))
                {
                    iEFTCodeId = objCache.GetCodeId("EFT", "DISTRIBUTION_TYPE");
                    objTempElm = xmlDocument.CreateElement("DistributionType");
                    objNewElm = xmlDocument.CreateElement("DistributionTypeId");
                    objNewElm.InnerText = iEFTCodeId.ToString();
                    objTempElm.AppendChild(objNewElm);
                    objNewElm = xmlDocument.CreateElement("DistributionTypeDesc");
                    objNewElm.InnerText = objCache.GetCodeDesc(iEFTCodeId);
                    objTempElm.AppendChild(objNewElm);
                    objNode.AppendChild(objTempElm);
                }
                objNode = xmlDocument.SelectSingleNode("//EFTDistributionType");
                objNode.InnerText = iEFTCodeId.ToString();

                sSQL = "SELECT PRE_CHK_ORG_LEVEL FROM CHECK_OPTIONS";
                using DbReader objReader3 = DbFactory.GetDbReader(this.dataBaseConnstring, sSQL);

                if (objReader3.Read())
                {
                    iOrgHierarchyLevel = Conversion.ConvertObjToInt(objReader3.GetValue("PRE_CHK_ORG_LEVEL"), this.clientId);
                }
                objNode = xmlDocument.SelectSingleNode("//OrghierarchyLevelPre");
                objNode.InnerText = iOrgHierarchyLevel.ToString();

                return xmlDocument;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Claims.Application.RMUtilities.TaskManager.GetAccList.Error", this.clientId), objException);
            }
        }

        public XmlDocument GetPolicySystems()
        {
            XmlDocument objXmlDocument = null;
            DbReader objDbReader = null;
            bool isRecordsFound = false;
            try
            {
                objXmlDocument = new XmlDocument();
                string sSQL = "SELECT POLICY_SYSTEM_ID,POLICY_SYSTEM_NAME FROM POLICY_X_WEB WHERE FINANCIAL_UPD_FLAG = -1 ORDER BY POLICY_SYSTEM_NAME ";
                objDbReader = DbFactory.GetDbReader(this.dataBaseConnstring, sSQL);
                XmlElement objRootElement = objXmlDocument.CreateElement("Details");
                objXmlDocument.AppendChild(objRootElement);
                XmlElement objChild1 = objXmlDocument.CreateElement("PolicySystemList");
                objRootElement.AppendChild(objChild1);

                XmlElement objChild = objXmlDocument.CreateElement("PolicySystems");
                objChild1.AppendChild(objChild);


                while (objDbReader.Read())
                {
                    isRecordsFound = true;
                    XmlElement objOptionXmlElement = objXmlDocument.CreateElement("option");
                    objOptionXmlElement.SetAttribute("value", Conversion.ConvertObjToStr(objDbReader.GetValue(0)));
                    objOptionXmlElement.InnerText = Conversion.ConvertObjToStr(objDbReader.GetValue(1));
                    objChild.AppendChild(objOptionXmlElement);
                }

                if (!isRecordsFound)
                {
                    throw new RMAppException(Globalization.GetString("TaskManager.GetPolicySystem.NoPolicySystemsDefined", this.clientId));
                }
            }

            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("TaskManager.GetPolicySystem.PolicySysFetchingError", this.clientId), p_objException);
            }
            finally
            {
                if (objDbReader != null)
                    objDbReader.Dispose();
            }
            return objXmlDocument;
        }

        /// <summary>
        /// In Case of History Tracking,Maximum limit for interval is fetched from web.config.
        /// </summary>
        /// <param name="xmlDocument"></param>
        /// <returns></returns>
        public XmlDocument GetMaxIntervalLimit(XmlDocument xmlDocument)
        {
            try
            {
                XmlNode objNode = xmlDocument.CreateElement("MaxIntervalLimit");
                if (objNode != null)
                {
                    objNode.InnerText = UTILITY.GetConfigUtilitySettings(this.dataBaseConnstring, this.clientId, this.configKeys)["TMMaxIntervalHistoryTracking"].ToString();
                }
                xmlDocument.FirstChild.AppendChild(objNode);
                return xmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("Claims.Application.RMUtilities.TaskManager.GetMaxIntervalLimit.Error", this.clientId), p_objEx);
            }
        }

        /// <summary>
        /// To get the date of user in a particular format.
        /// </summary>
        /// <param name="xmlDocument"></param>
        public void ValidateUserDateFormat(XmlDocument xmlDocument)
        {
            ScheduleDetails scheduleDetails;
            try
            {
                scheduleDetails = new ScheduleDetails();
                switch (scheduleDetails.TaskTypeId)
                {
                    case TASK_FINHIST:
                        break;
                    default:
                        if (xmlDocument.SelectSingleNode("//SystemModuleName").InnerText == TASK_RESERVE_BALANCE)
                        {

                            string fromDate = string.Empty;
                            string toDate = string.Empty;
                            XmlNode objNode = xmlDocument.SelectSingleNode("//FromDate");
                            if (objNode != null)
                            {
                                fromDate = Conversion.GetDate(Conversion.GetDateInServerFormat(xmlDocument.SelectSingleNode("//FromDate").InnerText, this.languageCode, this.clientId, this.configKeys, this.connectionStrings));
                            }

                            objNode = xmlDocument.SelectSingleNode("//ToDate");
                            if (objNode != null)
                            {
                                toDate = Conversion.GetDate(Conversion.GetDateInServerFormat(xmlDocument.SelectSingleNode("//ToDate").InnerText, this.languageCode, this.clientId, this.configKeys, this.connectionStrings));
                            }

                            if (Conversion.ToDate(fromDate) > Conversion.ToDate(toDate))
                            {
                                throw new RMAppException(Globalization.GetString("ValidResbalCompareBothDate", this.clientId, this.languageCode));
                            }
                            else if (Conversion.ToDate(fromDate) > System.DateTime.Now.Date)
                            {
                                throw new RMAppException(Globalization.GetString("ValidResbalFromDateComp", this.clientId, this.languageCode));
                            }
                            else if (Conversion.ToDate(toDate) > System.DateTime.Now.Date)
                            {
                                throw new RMAppException(Globalization.GetString("ValidResbalToDateComp", this.clientId, this.languageCode));
                            }
                        }
                        break;
                }
            }
            catch (RMAppException p_objRMExp)
            {
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
            }
        }

        /// <summary>
        /// This method gets the available task types and schedule types from db.
        /// </summary>
        /// <returns>The xml containing task type and schedule type options.</returns>
        public XmlDocument GetDetails()
        {
            string disableStatusFlag = string.Empty;
            string systemModuleName = string.Empty;
            string sEmailIdTo = string.Empty;
            string sAssignedUser = string.Empty;
            string sDiaryEmailIdTo = string.Empty;
            string element = string.Empty;
            string elemValue = string.Empty;
            SysParms objsys = new SysParms(this.dataBaseConnstring, this.clientId, this.configKeys, this.connectionStrings);
            List<int> userIds = new List<int>();
            XmlDocument objXmlDoc;
            SystemParameter parameter = new SystemParameter(this.dataBaseConnstring, clientId, configKeys, connectionStrings);
            DbConnection objCon;
            try
            {
                objXmlDoc = new XmlDocument();
                XmlElement objTmpElement = objXmlDoc.CreateElement("Details");
                objXmlDoc.AppendChild(objTmpElement);

                XmlElement objTmp = objXmlDoc.CreateElement("TaskType");
                objTmp.InnerText = "None";
                objTmp.SetAttribute("value", "-1");
                objTmpElement.AppendChild(objTmp);

                ArrayList objRemoveJobsList = new ArrayList();
                SysSettings objsettings = new SysSettings(this.dataBaseConnstring, this.clientId, this.configKeys, this.connectionStrings);
                this.UpdateRemoveList(objRemoveJobsList, objsettings);

                this.SetSystemModuleName(ref disableStatusFlag, ref systemModuleName, objXmlDoc, objTmpElement, ref objTmp, objRemoveJobsList);

                objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Details");
                objTmp = objXmlDoc.CreateElement("SubTaskName");
                objTmp.InnerText = "";
                objTmp.SetAttribute("value", "");
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDoc.CreateElement("SubTaskName");
                objTmp.InnerText = "Setup and Populate Data";
                objTmp.SetAttribute("value", "1");
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDoc.CreateElement("SubTaskName");
                objTmp.InnerText = "Purge Data";
                objTmp.SetAttribute("value", "2");
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDoc.CreateElement("SubTaskName");
                objTmp.InnerText = "Setup;Populate and Purge";
                objTmp.SetAttribute("value", "3");
                objTmpElement.AppendChild(objTmp);

                objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Details");
                objTmp = objXmlDoc.CreateElement("ScheduleType");
                objTmp.InnerText = "";
                objTmp.SetAttribute("value", "");
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDoc.CreateElement("ScheduleType");
                objTmp.InnerText = string.Empty;
                objTmp.SetAttribute("value", string.Empty);
                objTmpElement.AppendChild(objTmp);

                sEmailIdTo = this.SetEmailNotificationData(sEmailIdTo, objsys, userIds);
                sDiaryEmailIdTo = this.SetDiaryNotificationData(sAssignedUser, objsys, userIds);

                objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Details");
                objTmp = objXmlDoc.CreateElement("DisableDetailedStatus");
                objTmp.InnerText = disableStatusFlag;
                objTmpElement.AppendChild(objTmp);

                objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Details");
                objTmp = objXmlDoc.CreateElement("SystemModuleName");
                objTmp.InnerText = systemModuleName;
                objTmpElement.AppendChild(objTmp);

                objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Details");
                objTmp = objXmlDoc.CreateElement("IsMultiCovOn");
                objTmp.InnerText = this.IsMultiCoverage;
                objTmpElement.AppendChild(objTmp);

                objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Details");
                objTmp = objXmlDoc.CreateElement("txtaEmailToAddr");
                objTmp.InnerText = sEmailIdTo;
                objTmpElement.AppendChild(objTmp);

                objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Details");
                objTmp = objXmlDoc.CreateElement("chkAdd_EmailNotification");
                objTmp.InnerText = Conversion.ConvertBoolToInt(objsys.SysSettings.TaskMgrEmail, this.clientId).ToString();
                objTmpElement.AppendChild(objTmp);

                objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Details");
                objTmp = objXmlDoc.CreateElement("rbStatus_TMEmailNotification");
                objTmp.InnerText = Conversion.ConvertBoolToInt(objsys.SysSettings.TaskMgrEmailNotification, this.clientId).ToString();
                objTmpElement.AppendChild(objTmp);

                objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Details");
                objTmp = objXmlDoc.CreateElement("chkRemove_JobFiles");
                objTmp.InnerText = Conversion.ConvertBoolToInt(objsys.SysSettings.TaskMgrJobFiles, this.clientId).ToString();
                objTmpElement.AppendChild(objTmp);

                element = "rbStatus_TMDiaryNotification";
                elemValue = (objsys.SysSettings.TaskMgrDiaryNotification).ToString();
                CreateElement(objXmlDoc, out objTmpElement, element, elemValue);

                element = "chkAdd_DiaryNotification";
                elemValue = Conversion.ConvertBoolToInt(objsys.SysSettings.TMDiaryNotification, this.clientId).ToString();
                CreateElement(objXmlDoc, out objTmpElement, element, elemValue);

                using (objCon = DbFactory.GetDbConnection(this.dataBaseConnstring))
                {
                    objCon.Open();
                    objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Details");
                    objTmp = objXmlDoc.CreateElement("oracleCaseIn");
                    objTmp.InnerText = parameter.OracleCaseIn(objTmp, objCon, this.dataBaseConnstring);
                    objTmpElement.AppendChild(objTmp);
                }

                element = "chkAdd_SendDiaryNotification";
                elemValue = Conversion.ConvertBoolToInt(objsys.SysSettings.TaskMgrDiary, this.clientId).ToString();
                CreateElement(objXmlDoc, out objTmpElement, element, elemValue);

                element = "txtDiaryEmailToAddr";
                elemValue = sDiaryEmailIdTo;
                CreateElement(objXmlDoc, out objTmpElement, element, elemValue);

                this.AddTimeZoneDetails(objXmlDoc);
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Claims.Application.RMUtilities.TaskManager.GetDetails.Error", this.clientId), objException);
            }

            return objXmlDoc;
        }

        private static void CreateElement(XmlDocument objXmlDoc, out XmlElement objTmpElement, string element, string value)
        {
            objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Details");
            XmlElement objTmp = objXmlDoc.CreateElement(element);
            objTmp.InnerText = value;
            objTmpElement.AppendChild(objTmp);
        }

        private string SetEmailNotificationData(string sEmailIdTo, SysParms objsys, List<int> userIds)
        {
            if (objsys.SysSettings.TaskMgrEmail)
            {
                string sSql = "SELECT USER_MEMBERSHIP.USER_ID FROM USER_MEMBERSHIP JOIN TM_EMAIL_NOTIFICATION_USERLIST ON USER_MEMBERSHIP.GROUP_ID = TM_EMAIL_NOTIFICATION_USERLIST.USER_ID WHERE TM_EMAIL_NOTIFICATION_USERLIST.IS_GROUP = -1";
                using (DbReader objReader = DbFactory.ExecuteReader(this.dataBaseConnstring, sSql))
                {
                    while (objReader.Read())
                    {
                        if (!objReader.IsDBNull("USER_ID"))
                        {
                            userIds.Add(objReader.GetInt("USER_ID"));
                        }
                    }
                }
  
                this.GetEmailId(ref sEmailIdTo, userIds);
            }

            return sEmailIdTo;
        }

        private string SetDiaryNotificationData(string sAssignedUserTo, SysParms objsys, List<int> userIds)
        {
            if (objsys.SysSettings.TMDiaryNotification)
            {
                string sSql = "SELECT USER_MEMBERSHIP.USER_ID FROM USER_MEMBERSHIP JOIN TM_DIARY_NOTIFICATION_USERLIST ON USER_MEMBERSHIP.GROUP_ID = TM_DIARY_NOTIFICATION_USERLIST.USER_ID WHERE TM_DIARY_NOTIFICATION_USERLIST.IS_GROUP = -1";
                using (DbReader objReader = DbFactory.ExecuteReader(this.dataBaseConnstring, sSql))
                {
                    while (objReader.Read())
                    {
                        if (!objReader.IsDBNull("USER_ID"))
                        {
                            userIds.Add(objReader.GetInt("USER_ID"));
                        }
                    }
                }
               
                GetAssignedUserId(ref sAssignedUserTo, userIds);
            }

            return sAssignedUserTo;
        }

        private void GetEmailId(ref string sEmailIdTo, List<int> userIds)
        {
            string sSql = "SELECT USER_ID FROM TM_EMAIL_NOTIFICATION_USERLIST WHERE IS_GROUP= 0";
            using (DbReader objReader = DbFactory.ExecuteReader(this.dataBaseConnstring, sSql))
            {
                while (objReader.Read())
                {
                    if (!objReader.GetInt("USER_ID").Equals(default))
                    {
                        userIds.Add(objReader.GetInt("USER_ID"));
                    }
                }
            }

            if (userIds.Count > 0)
            {
                this.SetEmailData(ref sEmailIdTo, userIds);

            }
        }

        private void SetEmailData(ref string sEmailIdTo, List<int> userIds)
        {
            string sSql;
            string sUserIdCommaSeparated = string.Join(", ", userIds.Distinct());
            
            sSql = $"SELECT EMAIL_ADDR FROM USER_TABLE INNER JOIN USER_DETAILS_TABLE ON USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID AND USER_DETAILS_TABLE.DSNID = {this.dataSourceId.ToString()}  WHERE  USER_TABLE.USER_ID IN ({sUserIdCommaSeparated})";
            List<string> emailIds = new List<string>();
            using (DbReader objReader = Claims.Db.DbFactory.ExecuteReader(this.connectionStrSecurity, sSql))
            {
                while (objReader.Read())
                {
                    if (!string.IsNullOrEmpty(objReader.GetString("EMAIL_ADDR")))
                    {
                        emailIds.Add(objReader.GetString("EMAIL_ADDR"));
                    }
                }
            }

            if (emailIds.Count > 0)
            {
                sEmailIdTo = string.Join(",", emailIds.Distinct());
            }
        }

        private void GetAssignedUserId(ref string sAssignedUserTo, List<int> userIds)
        {
            string sSql = "SELECT USER_ID FROM TM_DIARY_NOTIFICATION_USERLIST WHERE IS_GROUP= 0";
            using (DbReader objReader = DbFactory.ExecuteReader(this.dataBaseConnstring, sSql))
            {
                while (objReader.Read())
                {
                    if (!objReader.GetInt("USER_ID").Equals(default))
                    {
                        userIds.Add(objReader.GetInt("USER_ID"));
                    }
                }
            }

            if (userIds.Count > 0)
            {
                this.GetAssignedUserData(ref sAssignedUserTo, userIds);

            }
        }

        private void GetAssignedUserData(ref string sAssignedUserTo, List<int> userIds)
        {
            string sSql;
            string sUserIdCommaSeparated = string.Join(", ", userIds.Distinct());
            
            sSql = $"SELECT LOGIN_NAME FROM USER_TABLE INNER JOIN USER_DETAILS_TABLE ON USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID AND USER_DETAILS_TABLE.DSNID = {this.dataSourceId.ToString()}  WHERE  USER_TABLE.USER_ID IN ({sUserIdCommaSeparated})";
            List<string> emailIds = new List<string>();
            using (DbReader objReader = Claims.Db.DbFactory.ExecuteReader(this.connectionStrSecurity, sSql))
            {
                while (objReader.Read())
                {
                    if (!string.IsNullOrEmpty(objReader.GetString("LOGIN_NAME")))
                    {
                        emailIds.Add(objReader.GetString("LOGIN_NAME"));
                    }
                }
            }

            if (emailIds.Count > 0)
            {
                sAssignedUserTo = string.Join(",", emailIds.Distinct());
            }
        }

        private void SetSystemModuleName(ref string disableStatusFlag, ref string systemModuleName, XmlDocument objXmlDoc, XmlElement objTmpElement, ref XmlElement objTmp, ArrayList objRemoveJobsList)
        {
            string sSQL = "SELECT TASK_TYPE_ID, NAME, DISABLE_DETAILED_STATUS, SYSTEM_MODULE_NAME FROM TM_TASK_TYPE WHERE IS_UX_JOB =1";
            using DbReader objReader = DbFactory.GetDbReader(this.ConnectionString, sSQL);
            while (objReader.Read())
            {
                if (objRemoveJobsList.Contains(Conversion.ConvertObjToStr(objReader.GetValue("SYSTEM_MODULE_NAME"))))
                {
                    continue;
                }
                objTmp = objXmlDoc.CreateElement("TaskType");
                objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("NAME"));
                objTmp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("TASK_TYPE_ID")));
                objTmp.SetAttribute("systemmodulename", string.IsNullOrEmpty(Conversion.ConvertObjToStr(objReader.GetValue("SYSTEM_MODULE_NAME"))) ? "NoSystemModuleName" : Conversion.ConvertObjToStr(objReader.GetValue("SYSTEM_MODULE_NAME")));
                objTmpElement.AppendChild(objTmp);
                disableStatusFlag = string.IsNullOrEmpty(disableStatusFlag) ? Conversion.ConvertObjToStr(objReader.GetValue("DISABLE_DETAILED_STATUS")) : $"{disableStatusFlag}^*^*^{Conversion.ConvertObjToStr(objReader.GetValue(2))}";
                systemModuleName = this.SetName(systemModuleName, objReader);
            }
        }

        private string SetName(string systemModuleName, DbReader objReader)
        {
            if (string.IsNullOrEmpty(systemModuleName))
            {
                systemModuleName = string.IsNullOrEmpty(Conversion.ConvertObjToStr(objReader.GetValue("SYSTEM_MODULE_NAME"))) ? "NoSystemModuleName" : Conversion.ConvertObjToStr(objReader.GetValue("SYSTEM_MODULE_NAME"));
            }
            else
            {
                systemModuleName = string.IsNullOrEmpty(Conversion.ConvertObjToStr(objReader.GetValue("SYSTEM_MODULE_NAME"))) ? $"{systemModuleName}^*^*^NoSystemModuleName" : $"{systemModuleName}^*^*^{Conversion.ConvertObjToStr(objReader.GetValue(3))}";
            }

            return systemModuleName;
        }

        private void UpdateRemoveList(ArrayList objRemoveJobsList, SysSettings objsettings)
        {
            if (!objsettings.UsePolicyInterface)
            {
                objRemoveJobsList.Add("PolicySystemUpdate");
                objRemoveJobsList.Add("ClaimBalancing");
            }
            if (!objsettings.XybionMBREnable)
            {
                objRemoveJobsList.Add(TASK_XYBION_MBR);
            }

            if (!objsettings.UseDocumentSearch)
            {
                objRemoveJobsList.Add(TASK_ELASTIC_SEARCH);
            }

            objRemoveJobsList.Add("LossCodeMappingImport");
            if (!objsettings.ScheduleExecutiveSummaryInOfflineMode)
            {
                objRemoveJobsList.Add("ExecutiveSummaryScheduler");
            }

            objRemoveJobsList.Add("OSHAReports");
            if (objsettings.UseMultiCurrency == 0)
            {
                objRemoveJobsList.Add("CurrencyExchangeInterface");
            }

            if (!objsettings.RMXAMLEnable)
            {
                objRemoveJobsList.Add("SubproAmali");
            }

            if (!objsettings.RMXVPEnable)
            {
                objRemoveJobsList.Add("Viewpost");
            }
        }

        /// <summary>
        /// This method gets all the tasks that are scheduled.
        /// </summary>
        /// <returns>XML document containing the scheduled task info.</returns>
        public XmlDocument GetScheduledJobs(string languageCode, string searchFilter, string sortExpression, int pageSize, int pageNumber, string authenticationToken)
        {
            XmlDocument objXmlDoc;
            try
            {
                int size = Conversion.ConvertObjToInt(UTILITY.GetConfigUtilitySettings(this.dataBaseConnstring, this.clientId, configKeys, Convert.ToInt32(languageCode), authenticationToken)["TMPagingRecords"], this.clientId);
                pageSize = size.Equals(default) ? pageSize : size;
                objXmlDoc = new XmlDocument();
                XmlElement objTmp = objXmlDoc.CreateElement("TaskInfoList");
                objTmp.SetAttribute("rowstart", "");
                objTmp.SetAttribute("rowend", "");
                objTmp.SetAttribute("totalrecords", "");
                objTmp.SetAttribute("pagesize", "");
                objTmp.SetAttribute("pagenumber", "");
                objTmp.SetAttribute("totalpages", "");
                objXmlDoc.AppendChild(objTmp);
                XmlElement objTmpElement = objXmlDoc.CreateElement("listhead");
                objTmp.AppendChild(objTmpElement);
                objTmp = objXmlDoc.CreateElement("taskname");
                objTmp.InnerText = string.Empty;
                objTmpElement.AppendChild(objTmp);
                objTmp = objXmlDoc.CreateElement("scheduletype");
                objTmp.InnerText = string.Empty;
                objTmpElement.AppendChild(objTmp);
                objTmp = objXmlDoc.CreateElement("nextrundttm");
                objTmp.InnerText = string.Empty;
                objTmpElement.AppendChild(objTmp);
                string sSQL;
                if (string.Equals(RMConfigurationManager.GetAppSetting(this.configKeys, "ShowNonMigratedTMJobs", this.clientId, authToken: authenticationToken), "true", StringComparison.OrdinalIgnoreCase))
                {
                    sSQL = string.Format("SELECT SCHEDULE_ID, TASK_TYPE_ID, SCHEDULE_TYPE_ID, NEXT_RUN_DTTM, TASK_NAME, CRON_DESCRIPTION, START_DATE, END_DATE FROM TM_SCHEDULE WHERE IS_UX_JOB =1 AND (TM_DSNID = {0} OR TM_DSNID = 0) ", this.dataSourceId);
                }
                else
                {
                    sSQL = string.Format("SELECT SCHEDULE_ID, TASK_TYPE_ID, SCHEDULE_TYPE_ID, NEXT_RUN_DTTM, TASK_NAME, CRON_DESCRIPTION, START_DATE, END_DATE FROM TM_SCHEDULE WHERE IS_UX_JOB =1 AND TM_DSNID = {0} ", this.dataSourceId);
                }

                if (!string.IsNullOrEmpty(searchFilter))
                {
                    sSQL = $"{sSQL} AND {searchFilter}";
                }

                bool setDataSerOrder = SetOrderBy(sortExpression, ref sSQL);

                DataSet objDataset = DbFactory.GetDataSet(this.ConnectionString, sSQL, this.clientId);
                if (setDataSerOrder)
                {
                    objDataset.Tables[0].DefaultView.Sort = sortExpression;
                }

                int totalRecords = objDataset.Tables[0].Rows.Count;

                if (pageNumber == 0)
                {
                    pageNumber = 1;
                }

                int iTotalPages = ((totalRecords - 1) / pageSize) + 1;

                int iRowStart = (pageNumber - 1) * pageSize;
                int iRowEnd = iRowStart + pageSize;
                if (iRowEnd > (totalRecords - 1))
                {
                    iRowEnd = totalRecords;
                }

                XmlNode objNode = objXmlDoc.SelectSingleNode("//TaskInfoList");

                if (objNode != null)
                {
                    objNode.Attributes["rowstart"].Value = iRowStart.ToString();
                    objNode.Attributes["rowend"].Value = iRowEnd.ToString();
                    objNode.Attributes["totalrecords"].Value = totalRecords.ToString();
                    objNode.Attributes["pagesize"].Value = pageSize.ToString();
                    objNode.Attributes["pagenumber"].Value = pageNumber.ToString();
                    objNode.Attributes["totalpages"].Value = iTotalPages.ToString();
                }

                for (int i = iRowStart; i < iRowEnd; i++)
                {
                    string nextRunDateTime = !string.IsNullOrEmpty(Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["NEXT_RUN_DTTM"])) ? this.GetTMUIDate(objDataset.Tables[0].Rows[i]["NEXT_RUN_DTTM"].ToString(), languageCode, this.clientId) : string.Empty;
                    objTmp = (XmlElement)objXmlDoc.SelectSingleNode("//TaskInfoList");
                    objTmpElement = objXmlDoc.CreateElement("option");
                    objTmp.AppendChild(objTmpElement);
                    objTmp = objXmlDoc.CreateElement("taskname");
                    objTmp.InnerText = objDataset.Tables[0].Rows[i]["TASK_NAME"].ToString();
                    objTmpElement.AppendChild(objTmp);
                    objTmp = objXmlDoc.CreateElement("nextrundttm");
                    objTmp.InnerText = nextRunDateTime;
                    objTmpElement.AppendChild(objTmp);
                    objTmp = objXmlDoc.CreateElement("scheduleid");
                    objTmp.InnerText = objDataset.Tables[0].Rows[i]["SCHEDULE_ID"].ToString();
                    objTmpElement.AppendChild(objTmp);
                    objTmp = objXmlDoc.CreateElement("crondescription");
                    objTmp.InnerText = this.FormatCronDescription(objDataset.Tables[0].Rows[i]["CRON_DESCRIPTION"].ToString(), Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["START_DATE"]), Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["END_DATE"]), languageCode);
                    objTmpElement.AppendChild(objTmp);
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Claims.Application.RMUtilities.TaskManager.GetScheduledJobs.Error", this.clientId), objException);
            }

            return objXmlDoc;
        }

        private bool SetOrderBy(string sortExpression, ref string sSQL)
        {
            bool setDataSerOrder = false;
            if (string.IsNullOrEmpty(sortExpression))
            {
                sSQL = $"{sSQL} ORDER BY TASK_NAME";
            }
            else if (this.DontSortByDescription(this.ConnectionString, sortExpression))
            {
                sSQL = $"{sSQL} ORDER BY {sortExpression}";
            }
            else
            {
                setDataSerOrder = true;
            }

            return setDataSerOrder;
        }

        public XmlDocument GetUserList()
        {
            string sEmailIdTo = string.Empty;
            SysParms objsys = new SysParms(this.dataBaseConnstring, this.clientId, this.configKeys, this.connectionStrings);
            List<int> userIds = new List<int>();
            XmlDocument objXmlDoc;
            try
            {
                objXmlDoc = new XmlDocument();
                XmlElement objTmpElement = objXmlDoc.CreateElement("Document");
                objXmlDoc.AppendChild(objTmpElement);
                if (objsys.SysSettings.TaskMgrEmail)
                {
                    string sSql = "SELECT USER_MEMBERSHIP.USER_ID FROM USER_MEMBERSHIP JOIN TM_EMAIL_NOTIFICATION_USERLIST ON USER_MEMBERSHIP.GROUP_ID = TM_EMAIL_NOTIFICATION_USERLIST.USER_ID WHERE TM_EMAIL_NOTIFICATION_USERLIST.IS_GROUP = -1";
                    using (DbReader objReader = Claims.Db.DbFactory.ExecuteReader(this.dataBaseConnstring, sSql))
                    {
                        while (objReader.Read())
                        {
                            if (!objReader.IsDBNull("USER_ID"))
                            {
                                userIds.Add(objReader.GetInt("USER_ID"));
                            }
                        }
                    }

                    sSql = "SELECT USER_ID FROM TM_EMAIL_NOTIFICATION_USERLIST WHERE IS_GROUP= 0";
                    using (DbReader objReader = DbFactory.ExecuteReader(this.dataBaseConnstring, sSql))
                    {
                        while (objReader.Read())
                        {
                            if (!objReader.GetInt("USER_ID").Equals(default))
                            {
                                userIds.Add(objReader.GetInt("USER_ID"));
                            }
                        }
                    }

                    this.SetUser(ref sEmailIdTo, userIds, ref sSql);
                }

                XmlElement objTmp = objXmlDoc.CreateElement("txtaEmailToAddr");
                objTmp.InnerText = sEmailIdTo;
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDoc.CreateElement("chkAdd_EmailNotification");
                objTmp.InnerText = Conversion.ConvertBoolToInt(objsys.SysSettings.TaskMgrEmail, this.clientId).ToString();
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDoc.CreateElement("rbStatus_TMEmailNotification");
                objTmp.InnerText = Conversion.ConvertBoolToInt(objsys.SysSettings.TaskMgrEmailNotification, this.clientId).ToString();
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDoc.CreateElement("chkRemove_JobFiles");
                objTmp.InnerText = Conversion.ConvertBoolToInt(objsys.SysSettings.TaskMgrJobFiles, this.clientId).ToString();
                objTmpElement.AppendChild(objTmp);
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new RMAppException(Globalization.GetString("Claims.Application.RMUtilities.TaskManager.GetScheduledJobs.Error", this.clientId), ex);
            }

            return objXmlDoc;
        }

        private void SetUser(ref string sEmailIdTo, List<int> userIds, ref string sSql)
        {
            if (userIds.Count > 0)
            {
                string sUserIdCommaSeparated = string.Join(", ", userIds.Distinct());
                sSql = "SELECT EMAIL_ADDR FROM USER_TABLE INNER JOIN USER_DETAILS_TABLE ON USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID AND USER_DETAILS_TABLE.DSNID = " + this.dataSourceId.ToString() + " WHERE  USER_TABLE.USER_ID IN (" + sUserIdCommaSeparated + ")";
                List<string> emailIds = new List<string>();
                using (DbReader objReader = Claims.Db.DbFactory.ExecuteReader(this.connectionStrSecurity, sSql))
                {
                    while (objReader.Read())
                    {
                        if (!string.IsNullOrEmpty(objReader.GetString("EMAIL_ADDR")))
                        {
                            emailIds.Add(objReader.GetString("EMAIL_ADDR"));
                        }
                    }
                }

                if (emailIds.Count > 0)
                {
                    sEmailIdTo = string.Join(",", emailIds.Distinct());
                }
            }
        }

        /// <summary>
        /// This method gets the Status Details for a specific job id.
        /// </summary>
        /// <param name="xmlDocument">Contains the job id for which the status is to be retrieved.</param>
        /// <returns>An Xml Document containing the Status Details.</returns>
        public XmlDocument GetStatusDetails(XmlDocument xmlDocument)
        {
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            try
            {
                string jobId = xmlDocument.SelectSingleNode("//JobId").InnerText;
                dictParams.Add("JOB_ID", jobId);
                xmlDocument.SelectSingleNode("//StatusDetails").InnerText = string.Join(Environment.NewLine, GetJobStatus(dictParams));
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new RMAppException(Globalization.GetString("Claims.Application.RMUtilities.TaskManager.GetStatusDetails.Error", this.clientId), ex);
            }

            return xmlDocument;
        }

        private List<string> GetJobStatus(Dictionary<string, string> dictParams)
        {
            List<string> messages = new List<string>();
            StringBuilder sqlQuery = new StringBuilder();
            sqlQuery.Append(string.Format("SELECT \"Message\", \"TimeStamp\" FROM SCHEDULER_JOB_LOGS WHERE JOB_ID ={0} ", "~JOB_ID~"));
            using (DbReader objReader = DbFactory.ExecuteReader(this.ConnectionString, sqlQuery.ToString(), dictParams))
            {
                while (objReader.Read())
                {
                    messages.Add($"{objReader.GetValue("TimeStamp")} {objReader.GetString("Message")}");
                }
            }

            return messages;
        }

        private string FormatCronDescription(string cronDescription, string startDate, string endDate, string languageCode)
        {
            string formatedCronDescription = cronDescription;
            if (!string.IsNullOrEmpty(startDate))
            {
                formatedCronDescription += $" {CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("lblStarting", 0, "650", this.clientId), this.configKeys)} {Conversion.GetUIDate(Conversion.GetDate(Conversion.ToDate(startDate).ToShortDateString()), languageCode, clientId, configKeys, connectionStrings)}";
            }

            if (!string.IsNullOrEmpty(endDate))
            {
                formatedCronDescription += $" {CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("lblEnding", 0, "650", this.clientId), this.configKeys)} {Conversion.GetUIDate(Conversion.GetDate(Conversion.ToDate(endDate).ToShortDateString()), languageCode, clientId, configKeys, connectionStrings)}";
            }

            return formatedCronDescription;
        }

        Func<string,string, bool> DontSortByDescription = (connectionString, expression) => !DbFactory.IsOracleDatabase(connectionString) || !expression.Contains("CRON_DESCRIPTION");
    }
}