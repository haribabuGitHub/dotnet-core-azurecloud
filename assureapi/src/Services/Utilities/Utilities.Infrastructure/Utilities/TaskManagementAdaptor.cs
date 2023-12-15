namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;

    /// <summary>
    /// This class is used to call the application layer component for TaskManagement.
    /// </summary>
    public class TaskManagementAdaptor : BusinessAdaptorBase
    {
        #region Constructor
        public TaskManagementAdaptor()
        {
        }
        #endregion

        #region Public Functions

        #region Save Functions

        /// <summary>
        /// This method saves the user entered settings in case of OneTime Schedule Type.
        /// </summary>
        /// <param name="p_objXmlIn">
        /// The structure of input XML document would be:
        ///     <Details> 
        ///         <TaskType /> 
        ///         <TaskTypeText /> 
        ///         <ScheduleType /> 
        ///         <ScheduleTypeText></ScheduleTypeText>
        ///         <Date></Date> 
        ///         <Time></Time>
        ///     </Details>
        /// </param>
        /// <param name="p_objXmlOut">
        /// The structure of output XML document would be same as input
        /// </param>
        /// <param name="p_objErrOut">Collection of Error Messages</param>
        /// <returns>True/False for success or failure of the function</returns>
        public bool SaveOneTimeSettings(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            try
            {
                if (p_objXmlIn.SelectSingleNode("//IsDataIntegratorTask").InnerText == "-1" && p_objXmlIn.SelectSingleNode("//SystemModuleName").InnerText != "PrintCheckBatch" && p_objXmlIn.SelectSingleNode("//SystemModuleName").InnerText != "ImportPackage" && p_objXmlIn.SelectSingleNode("//SystemModuleName").InnerText != "PolicySystemUpdate" && p_objXmlIn.SelectSingleNode("//SystemModuleName").InnerText != "XybionMBR" && p_objXmlIn.SelectSingleNode("//SystemModuleName").InnerText != "ClaimBalancing" && p_objXmlIn.SelectSingleNode("//SystemModuleName").InnerText != "CurrencyExchangeInterface" && !this.IsCustomExtractTask(p_objXmlIn))
                {
                    p_objXmlOut = p_objXmlIn;
                    return true;
                }


                TaskManager objTaskManagement = new TaskManager(userLogin, base.ClientId, configKeys, connectionStringKeys);
                objTaskManagement.SaveSettings(p_objXmlIn);
                p_objXmlOut = p_objXmlIn;
                XmlElement objTmpElement = (XmlElement)p_objXmlOut.SelectSingleNode("//saved");
                if (objTmpElement != null)
                {
                    objTmpElement.InnerText = "true";
                }
            }
            catch (RMAppException objException)
            {
                p_objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                p_objErrOut.Add(objException, Globalization.GetString("Riskmaster.BusinessAdaptor.RMUtilities.TaskManagementAdaptor.SaveOneTimeSettings.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

            return true;
        }

        #endregion

        #region Get Functions

        /// <summary>
        /// 
        /// This method gets the available task types and schedule types from db.
        /// </summary>
        /// <param name="p_objXmlOut">
        /// The structure of output XML document would be:
        /// <Data>
        ///     <TaskType>
        ///         <option id="" /> 
        ///         <option id="0">Process WPA Diaries</option> 
        ///     </TaskType>
        ///     <ScheduleType>
        ///         <option id="" /> 
        ///         <option id="1">OneTime</option> 
        ///         <option id="2">Periodically</option> 
        ///         <option id="3">Weekly</option> 
        ///         <option id="4">Monthly</option> 
        ///         <option id="5">Yearly</option> 
        ///         <option id="6">Directory Triggered</option> 
        ///     </ScheduleType>
        /// </Data>
        /// </param>
        /// <param name="p_objErrOut">Collection of Error Messages</param>
        /// <returns>True/False for success or failure of the function</returns>
#pragma warning disable IDE0060 // Remove unused parameter
        public bool GetDetails(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
#pragma warning restore IDE0060 // Remove unused parameter
        {
            try
            {
                TaskManager objTaskManagement = new TaskManager(userLogin, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objTaskManagement.GetDetails();
            }
            catch (RMAppException objException)
            {
                p_objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                p_objErrOut.Add(objException, Globalization.GetString("Riskmaster.BusinessAdaptor.RMUtilities.TaskManagementAdaptor.GetDetails.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

            return true;
        }

        /// <summary>
        /// This method gets the interval types
        /// in case of schedule type Periodical.
        /// </summary>
        /// <param name="p_objXmlIn">
        /// The structure of input XML document would be:
        ///     <Details> 
        ///         <IntervalType /> 
        ///         <IntervalTypeId /> 
        ///         <Interval /> 
        ///         <TaskTypeText></TaskTypeText>
        ///         <ScheduleTypeText></ScheduleTypeText> 
        ///         <TaskType></TaskType>
        ///         <ScheduleType>2</ScheduleType>
        ///         <Time /> 
        ///         <Date />
        ///     </Details>
        /// </param>
        /// <param name="p_objXmlOut">
        /// The structure of output XML document would be:
        ///     <Details> 
        ///         <IntervalType> 
        ///             <option id="" /> 
        ///             <option id="1">Minutes</option> 
        ///             <option id="2">Days</option>
        ///             <option id="3">Weeks</option>
        ///             <option id="4">Months</option>
        ///         </IntervalType>
        ///         <IntervalTypeId /> 
        ///         <Interval /> 
        ///         <TaskTypeText></TaskTypeText>
        ///         <ScheduleTypeText></ScheduleTypeText> 
        ///         <TaskType></TaskType>
        ///         <ScheduleType>2</ScheduleType>
        ///         <Time /> 
        ///         <Date />
        ///     </Details>
        /// </param>
        /// <param name="p_objErrOut">Collection of Error Messages</param>
        /// <returns>True/False for success or failure of the function</returns>
        public bool GetIntervalType(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            try
            {
                TaskManager objTaskManagement = new TaskManager(userLogin, base.ClientId, configKeys, connectionStringKeys);
                XmlNode objNode = p_objXmlIn.CreateElement("IntervalType");
                objNode.InnerXml = objTaskManagement.GetIntervalType().InnerXml;
                XmlNode objTmpNode = p_objXmlIn.SelectSingleNode("//IntervalType");
                p_objXmlIn.DocumentElement.ReplaceChild(objNode, objTmpNode);
                p_objXmlOut = p_objXmlIn;

            }
            catch (RMAppException objException)
            {
                p_objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                p_objErrOut.Add(objException, Globalization.GetString("Riskmaster.BusinessAdaptor.RMUtilities.TaskManagementAdaptor.GetIntervalType.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

            return true;
        }

        //JIRA RMA-4606 nshah28 start
        /// <summary>
        /// This method gets the Document path of specific dsn
        /// </summary>
        /// <param name="p_objXmlIn">
        /// <Details><dsnid>ID</dsnid> 
        /// <docpath>Path</docpath></Details>
        /// </param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        /// <returns></returns>
        public bool GetDocPath(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            XmlNode objTmpNode = p_objXmlIn.SelectSingleNode("//docpath");

            try
            {

                XmlNode objXmlNode = p_objXmlIn.CreateElement("docpath");
                if (Convert.ToString(userLogin.objRiskmasterDatabase.DocPathType) == "0")
                {
                    objXmlNode.InnerText = Convert.ToString(userLogin.objRiskmasterDatabase.GlobalDocPath);
                }

                p_objXmlIn.DocumentElement.ReplaceChild(objXmlNode, objTmpNode);
                p_objXmlOut = p_objXmlIn;
            }
            catch (Exception objException)
            {
                p_objErrOut.Add(objException, Globalization.GetString("Riskmaster.BusinessAdaptor.RMUtilities.TaskManagementAdaptor.GetDocPath.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

            return true;
        }
        //JIRA RMA-4606 nshah28 end
        /// <summary>
        /// MGaba2:R7:History Tracking:This function reads the maximum limit of interval 
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        /// <returns></returns>
        public bool GetMaxInterval(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            try
            {
                TaskManager objTaskManagement = new TaskManager(userLogin, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objTaskManagement.GetMaxIntervalLimit(p_objXmlIn);
            }
            catch (RMAppException objException)
            {
                p_objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                p_objErrOut.Add(objException, Globalization.GetString("Riskmaster.BusinessAdaptor.RMUtilities.TaskManagementAdaptor.GetMaxInterval.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

            return true;
        }

        /// <summary>
        /// This method gets all the tasks that are running or completed.
        /// </summary>
        /// <param name="p_objXmlIn">
        /// The structure of input XML document is insignificant here.
        /// </param>
        /// <param name="p_objXmlOut">
        /// The structure of output XML document would be:
        ///     <Document> 
        ///         <TaskInfoList /> 
        ///             <listhead /> 
        ///                 <jobid>Job Id</jobid>
        ///                 <taskname>Task Name</taskname>
        ///                 <description>Description</description>
        ///                 <taskstate>Task State</taskstate>
        ///                 <startdttm>Start Date/Time</startdttm>
        ///                 <enddttm>End Date/Time</enddttm>
        ///             </listhead>
        ///             <option>
        ///                 <jobid>2</jobid>
        ///                 <taskname>Process WPA Diaries</taskname>
        ///                 <description>Processes WPA Diaries</description>
        ///                 <taskstate>Running</taskstate>
        ///                 <startdttm>11/12/2007 5:45 PM</startdttm>
        ///                 <enddttm></enddttm>
        ///             </option>
        ///     </Document>
        /// </param>
        /// <param name="p_objErrOut">Collection of Error Messages</param>
        /// <returns>True/False for success or failure of the function</returns>
        public bool GetJobs(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            int iPageNumber = 0;
            int iPageSize = 50;
            string authenticationToken = string.Empty;
            string searchFilter = string.Empty;
            XmlNode objNode = (XmlElement)p_objXmlIn.SelectSingleNode("//LangCodeID");
            string sLangCode = objNode.InnerXml;
            string sortExpression = string.Empty;
            int FilterTaskTypeId = 0;
            try
            {
                objNode = p_objXmlIn.SelectSingleNode("//AuthenticationToken");

                if (objNode != null)
                {
                    authenticationToken = objNode.InnerText;
                }

                objNode = p_objXmlIn.SelectSingleNode("//PageNumber");

                if (objNode != null)
                {
                    iPageNumber = Conversion.ConvertObjToInt(objNode.InnerText, base.ClientId);
                }

                objNode = p_objXmlIn.SelectSingleNode("//PageSize");

                if (objNode != null)
                {
                    iPageSize = Conversion.ConvertObjToInt(objNode.InnerText, base.ClientId);
                }

                objNode = p_objXmlIn.SelectSingleNode("//SortExpression");

                if (objNode != null)
                {
                    sortExpression = objNode.InnerText;
                }

                objNode = p_objXmlIn.SelectSingleNode("//SearchFilter");

                if (objNode != null)
                {
                    searchFilter = objNode.InnerText;
                }

                objNode = p_objXmlIn.SelectSingleNode("//JobStateId");

                if (objNode != null)
                {
                    FilterTaskTypeId = Conversion.ConvertObjToInt(objNode.InnerText, base.ClientId);
                }

                TaskManager objTaskManagement = new TaskManager(userLogin, base.ClientId, configKeys, connectionStringKeys);

                p_objXmlOut = objTaskManagement.GetJobs(iPageSize, iPageNumber, sLangCode, FilterTaskTypeId, searchFilter, sortExpression, authenticationToken);
            }
            catch (RMAppException objException)
            {
                p_objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                p_objErrOut.Add(objException, Globalization.GetString("Riskmaster.BusinessAdaptor.RMUtilities.TaskManagementAdaptor.GetJobs.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

            return true;
        }

        /// <summary>
        /// This method gets all the tasks that are scheduled.
        /// </summary>
        /// <param name="p_objXmlIn">
        /// The structure of input XML document is insignificant here.
        /// </param>
        /// <param name="p_objXmlOut">
        /// The structure of output XML document would be:
        ///     <Document> 
        ///         <TaskInfoList /> 
        ///             <listhead /> 
        ///                 <scheduleid>Schedule Id</scheduleid>
        ///                 <taskname>Task Name</taskname>
        ///                 <scheduletype>Schedule Type</scheduletype>
        ///                 <scheduletypeid>Schedule Type Id</scheduletypeid>
        ///                 <nextrundttm>Next Run Date/Time</nextrundttm>
        ///             </listhead>
        ///             <option>
        ///                 <scheduleid>2</scheduleid>
        ///                 <taskname>Process WPA Diaries</taskname>
        ///                 <scheduletype>OneTime</scheduletype>
        ///                 <scheduletypeid>1</scheduletypeid>
        ///                 <nextrundttm>11/12/2007 5:45 PM</nextrundttm>
        ///             </option>
        ///     </Document>
        /// </param>
        /// <param name="p_objErrOut">Collection of Error Messages</param>
        /// <returns>True/False for success or failure of the function</returns>
        public bool GetScheduledJobs(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            int iPageNumber = 0;
            int iPageSize = 50;
            string authenticationToken = string.Empty;
            XmlNode objNode = (XmlElement)p_objXmlIn.SelectSingleNode("//LangCodeID");
            string sLangCode = objNode.InnerXml;
            objNode = p_objXmlIn.SelectSingleNode("//PageNumber");

            if (objNode != null)
            {
                iPageNumber = Conversion.ConvertObjToInt(objNode.InnerText, base.ClientId);
            }

            objNode = p_objXmlIn.SelectSingleNode("//PageSize");

            if (objNode != null)
            {
                iPageSize = Conversion.ConvertObjToInt(objNode.InnerText, base.ClientId);
            }

            objNode = p_objXmlIn.SelectSingleNode("//AuthenticationToken");

            if (objNode != null)
            {
                authenticationToken = objNode.InnerText;
            }

            objNode = (XmlElement)p_objXmlIn.SelectSingleNode("//SearchFilter");
            string searchFilter = objNode.InnerXml;
            objNode = (XmlElement)p_objXmlIn.SelectSingleNode("//SortExpression");
            string sortExpression = objNode.InnerXml;

            try
            {
                TaskManager objTaskManagement = new TaskManager(userLogin, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objTaskManagement.GetScheduledJobs(sLangCode, searchFilter, sortExpression, iPageSize, iPageNumber, authenticationToken);
            }
            catch (RMAppException objException)
            {
                p_objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                p_objErrOut.Add(objException, Globalization.GetString("Riskmaster.BusinessAdaptor.RMUtilities.TaskManagementAdaptor.GetScheduledJobs.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

            return true;
        }


        # endregion

        # region Edit
        /// <summary>
        /// This method gets the xml for editing a schedule.
        /// </summary>
        /// <param name="p_objXmlIn">
        /// The structure of input XML document would be:
        ///     <Document> 
        ///         <ScheduleId>34</ScheduleId>
        ///     </Document>
        /// </param>
        /// <param name="p_objXmlOut">
        /// The structure of output XML document would be:
        ///     <Data> 
        ///         <ScheduleId>34</ScheduleId>
        ///         <TaskType>0</TaskType>
        ///         <ScheduleTypeId>1</ScheduleTypeId>
        ///         <Date>11/20/2007</Date>
        ///         <Time>4:00 AM</Time>
        ///         <TaskTypeText>Process WPA Diaries</TaskTypeText>
        ///         <ScheduleTypeText>OneTime</ScheduleTypeText>
        ///         <ScheduleType>
        ///             <option id="1">OneTime</option>
        ///             <option id="2">Periodically</option>
        ///             <option id="3">Weekly</option>
        ///             <option id="4">Monthly</option>
        ///             <option id="5">Yearly</option>
        ///             <option id="6">Directory Triggered</option>
        ///         </ScheduleType>
        ///     </Data>
        /// </param>
        /// <param name="p_objErrOut">Collection of Error Messages</param>
        /// <returns>True/False for success or failure of the function</returns>
        public bool EditOneTime(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            try
            {
                TaskManager objTaskManagement = new TaskManager(userLogin, base.ClientId, configKeys, connectionStringKeys);
                if (p_objXmlIn.SelectSingleNode("//saved") != null && p_objXmlIn.SelectSingleNode("//saved").InnerText == "true")
                {
                    p_objXmlOut = objTaskManagement.EditOneTime(p_objXmlIn);
                    XmlElement objTmpElement = p_objXmlOut.CreateElement("saved");
                    objTmpElement.InnerText = "true";
                    p_objXmlOut.SelectSingleNode("//Data").AppendChild(objTmpElement);
                }
                else
                {
                    p_objXmlOut = objTaskManagement.EditOneTime(p_objXmlIn);
                }
            }
            catch (RMAppException objException)
            {
                p_objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                p_objErrOut.Add(objException, Globalization.GetString("Riskmaster.BusinessAdaptor.RMUtilities.TaskManagementAdaptor.Edit.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

            return true;
        }

        # endregion

        # region Schedule to Kill

        /// <summary>
        /// This method changes the status of the task to schedule to run.
        /// </summary>
        /// <param name="p_objXmlIn">
        /// The input XML document.
        /// </param>
        /// <param name="p_objXmlOut">
        /// The output XML document.
        /// </param>
        /// <param name="p_objErrOut">Collection of Error Messages</param>
        /// <returns>True/False for success or failure of the function</returns>
        public bool KillTask(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            try
            {
                TaskManager objTaskManagement = new TaskManager(userLogin, base.ClientId, configKeys, connectionStringKeys);
                objTaskManagement.KillTask(p_objXmlIn);
                p_objXmlOut = p_objXmlIn;
            }
            catch (RMAppException objException)
            {
                p_objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                p_objErrOut.Add(objException, Globalization.GetString("Riskmaster.BusinessAdaptor.RMUtilities.TaskManagementAdaptor.KillTask.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

            return true;
        }

        /// <summary>
        /// This method gets the Status Details for a specific job id.
        /// </summary>
        /// <param name="p_objXmlIn">Contains the job id for which the status is to be retrieved.</param>
        /// <param name="p_objXmlOut">Contains the Status Details for the job id</param>
        /// <param name="p_objErrOut">Collection of Error Messages</param>
        /// <returns>True/False for success or failure of the function</returns>
        public bool GetStatusDetails(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            try
            {
                TaskManager objTaskManagement = new TaskManager(userLogin, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objTaskManagement.GetStatusDetails(p_objXmlIn);
            }
            catch (RMAppException objException)
            {
                p_objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                p_objErrOut.Add(objException, Globalization.GetString("Riskmaster.Application.RMUtilities.TaskManager.GetStatusDetails.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

            return true;
        }

        # endregion

        # region Delete Schedule

        /// <summary>
        /// Deletes the selected schedule.
        /// </summary>
        /// <param name="p_objXmlIn">Input xml</param>
        /// <param name="p_objXmlOut">output xml</param>
        /// <param name="p_objErrOut">Collection of Error Messages</param>
        /// <returns>True/False for success or failure of the function</returns>
        public bool DeleteSchedule(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            try
            {
                TaskManager objTaskManagement = new TaskManager(userLogin, base.ClientId, configKeys, connectionStringKeys);
                objTaskManagement.DeleteSchedule(p_objXmlIn);
                p_objXmlOut = p_objXmlIn;
            }
            catch (RMAppException objException)
            {
                p_objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                p_objErrOut.Add(objException, Globalization.GetString("Riskmaster.BusinessAdaptor.RMUtilities.TaskManagementAdaptor.DeleteSchedule.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

            return true;
        }

        #endregion

        #endregion

        /// <summary>
        /// This method gets all the tasks from TM_SCHEDULE having TM_USER and TM_DSN column NULL.
        /// </summary>
        /// <param name="p_objXmlIn">
        /// The structure of input XML document is insignificant here.
        /// </param>
        /// <param name="p_objXmlOut">
        /// The structure of output XML document would be:
        /// <Document> 
        /// <ScheduledTasks>
        ///  <Tasks>
        ///    <option value="65">Process WPA Diaries</option>
        ///    <option value="66">Billing Scheduler</option>
        ///    <option value="67">BES Scheduler</option>
        ///  </Tasks>
        ///  <control name="DataSources" type="combobox">
        ///    <option value="609">ARP_1659</option>
        ///    <option value="554">BES_MainDB_PJS</option>
        ///    <option value="612">Boeing</option>    
        ///  </control>
        ///  <control name="Users" type="combobox">
        ///    <option value="612">csc (c sc)</option>
        ///  </control>
        ///</ScheduledTasks>

        /// </Document>
        /// </param>
        /// <param name="p_objErrOut">Collection of Error Messages</param>
        /// <returns>True/False for success or failure of the function</returns>
        public bool GetTasksForTaskMgrDiary(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            try
            {
                TaskManager objTaskManagement = new TaskManager(userLogin, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objTaskManagement.GetTasksForTaskMgrDiary(p_objXmlIn, out bool blnIsTaskExist);
            }
            catch (RMAppException objException)
            {
                p_objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                p_objErrOut.Add(objException, Globalization.GetString("Riskmaster.Application.RMUtilities.TaskManager.GetTasksForTaskMgrDiary.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

            return true;
        }

        public bool GetPolicySystems(ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            try
            {
                TaskManager objTaskManagement = new TaskManager(userLogin, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objTaskManagement.GetPolicySystems();
            }
            catch (RMAppException objException)
            {
                p_objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                p_objErrOut.Add(objException, Globalization.GetString("TaskmanagementAdaptor.GetPolicySystems.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

            return true;
        }

        /// <summary>
        /// This method updates the TM_USER and TM_DSN columns of the TM_SCHEDULE table.
        /// </summary>
        /// <param name="p_objXmlIn">
        /// The structure of input XML document would be:
        ///     <ScheduledTasks>
        /// <Tasks>65</Tasks>
        ///<DataSourceID></DataSourceID>
        /// <DataSourceName>ARP_1659</DataSourceName>
        /// <User>csc</User>
        /// </ScheduledTasks>
        /// </param>
        /// <param name="p_objXmlOut">        
        /// </param>
        /// <param name="p_objErrOut">Collection of Error Messages</param>
        /// <returns>True/False for success or failure of the function</returns>    
        public bool UpdateTasksForTaskMgrDiary(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            try
            {
                TaskManager objTaskManagement = new TaskManager(userLogin, base.ClientId, configKeys, connectionStringKeys);
                objTaskManagement.UpdateTasksForTaskMgrDiary(p_objXmlIn);
                p_objXmlOut = p_objXmlIn;
            }
            catch (RMAppException objException)
            {
                p_objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                p_objErrOut.Add(objException, Globalization.GetString("Riskmaster.Application.RMUtilities.TaskManager.UpdateTasksForTaskMgrDiary.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

            return true;
        }

        public bool GetBankAccList(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            try
            {
                TaskManager objTaskManagement = new TaskManager(userLogin, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objTaskManagement.GetAccList(p_objXmlIn);
            }
            catch (RMAppException objException)
            {
                p_objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                p_objErrOut.Add(objException, Globalization.GetString("Riskmaster.Application.RMUtilities.TaskManager.GetBankAccList.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

            return true;
        }

        //Jira 34767 Start 
#pragma warning disable IDE0060 // Remove unused parameter
        public bool GetUserList(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
#pragma warning restore IDE0060 // Remove unused parameter
        {
            try
            {
                TaskManager objTaskManagement = new TaskManager(userLogin, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objTaskManagement.GetUserList();
            }
            catch (RMAppException objException)
            {
                p_objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                p_objErrOut.Add(objException, Globalization.GetString("Riskmaster.BusinessAdaptor.RMUtilities.TaskManagementAdaptor.GetDetails.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

            return true;
        }


        public bool GetUserDateFormat(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            try
            {
                TaskManager objTaskManagement = new TaskManager(userLogin, base.ClientId, configKeys, connectionStringKeys);
                objTaskManagement.ValidateUserDateFormat(p_objXmlIn);
                p_objXmlOut = p_objXmlIn;
            }
            catch (RMAppException objException)
            {
                p_objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                p_objErrOut.Add(objException, Globalization.GetString("Riskmaster.BusinessAdaptor.RMUtilities.TaskManagementAdaptor.GetUserDateFormat.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

            return true;
        }

        /// <summary>
        /// This method updates the TM_USER and TM_DSN columns of the TM_SCHEDULE table.
        /// </summary>
        /// <param name="p_objXmlIn">
        /// </param>
        /// <returns>True/False for CustomExtractTask Type</returns>    
        private bool IsCustomExtractTask(XmlDocument p_objXmlIn)
        {
            if (p_objXmlIn.SelectSingleNode("//SystemModuleName").InnerText.ToLower() == "custom" && p_objXmlIn.SelectSingleNode("//CustomTaskType").InnerText.ToLower() == "extract")
            { 
                return true;
            }
            return false;
        }

    }
}
