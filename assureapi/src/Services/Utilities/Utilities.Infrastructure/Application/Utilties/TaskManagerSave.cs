namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Security.Encryption;
    using CronExpressionDescriptor;
    using Quartz;

    /// <summary>
    /// TaskManager class.
    /// </summary>
    public partial class TaskManager
    {
        /// <summary>
        /// This method saves the user entered settings in case of OneTime Schedule Type.
        /// </summary>
        /// <param name="xmlDocument">XmlIn containing user entered values.</param>
        public void SaveSettings(XmlDocument xmlDocument)
        {
            int scheduleTypeId = 1;
            try
            {
                this.SaveAndEditTaskManager(xmlDocument, scheduleTypeId);
            }
            catch (RMAppException p_objRMExp)
            {
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
            }
        }

        /// <summary>
        /// Checks if a job is custom extracts job and sets some value.
        /// </summary>
        /// <param name="xmlDocument">The object XML document.</param>
        /// <param name="objXmlDoc">The object XML document.</param>
        /// <param name="isCustomExtractJob">Is Custom Extract Job.</param>
        /// <param name="updatedArguments">The updatedArgument.</param>
        private static void CheckCustomExtractJob(XmlDocument xmlDocument, XmlDocument objXmlDoc, bool isCustomExtractJob, ref XmlNode updatedArguments)
        {
            if (isCustomExtractJob)
            {
                updatedArguments = objXmlDoc.ImportNode(xmlDocument.SelectSingleNode("//customparameter/Args"), true);
            }
        }

        /// <summary>
        /// Save And Edit TaskManager.
        /// </summary>
        /// <param name="xmlDocument"></param>
        /// <param name="scheduleTypeId"></param>
        private void SaveAndEditTaskManager(XmlDocument xmlDocument, int scheduleTypeId)
        {
            try
            {
                XmlDocument xmlDoc = null;
                XmlElement tempXmlElement = null;
                XmlElement objArgElement = null;
                string config = string.Empty;
                string[] arguments = null;
                this.AssignTaskManagerData(xmlDocument, out ScheduleDetails scheduleDetails, out string languageCode, scheduleTypeId);

                if (string.IsNullOrEmpty(scheduleDetails.ScheduleId.ToString()) || scheduleDetails.ScheduleId <= 0)
                {
                    this.CreateTaskManagerData(xmlDocument, ref scheduleDetails, ref xmlDoc, ref tempXmlElement, ref objArgElement, ref config, ref arguments);
                }
                else
                {
                    this.SaveTaskManagerData(ref xmlDocument, ref scheduleDetails, ref config, ref arguments, languageCode);
                }
            }
            catch (RMAppException p_objRMExp)
            {
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
            }
        }

        /// <summary>
        /// Saves the task manager data.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        /// <param name="scheduleDetails">The schedule details.</param>
        /// <param name="config">The configuration.</param>
        /// <param name="arguments">The arguments.</param>
        /// <param name="languageCode">The language code.</param>
        private void SaveTaskManagerData(ref XmlDocument xmlDocument, ref ScheduleDetails scheduleDetails, ref string config, ref string[] arguments, string languageCode)
        {
            XmlElement objArgElement = null;
            XmlElement objTmpElement = null;
            Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
                { "scheduleId", scheduleDetails.ScheduleId.ToString() }
            };
            string querySQL = "SELECT CONFIG FROM TM_SCHEDULE WHERE SCHEDULE_ID = ~scheduleId~";
            using (DbReader objReader = DbFactory.ExecuteReader(this.ConnectionString, querySQL, dictParams))
            {
                if (objReader.Read())
                {
                    config = objReader.GetString("CONFIG");
                    XmlDocument objXmlDoc = new XmlDocument();
                    objXmlDoc.LoadXml(config);

                    switch (scheduleDetails.TaskTypeId)
                    {
                        case TASK_WPA:
                            objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                            scheduleDetails = this.AddEditWPA(scheduleDetails, objXmlDoc, out objTmpElement, out objArgElement);
                            scheduleDetails.Config = objXmlDoc.OuterXml;
                            break;

                        case TASK_FINHIST:
                        case TASK_BILL:
                            objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                            this.EditFinancialHistory(xmlDocument, scheduleDetails, objXmlDoc);
                            scheduleDetails.Config = objXmlDoc.OuterXml;
                            break;
                        default:
                            this.SetXMLData(ref xmlDocument, ref scheduleDetails, ref arguments, languageCode, ref objArgElement, ref objTmpElement, ref objXmlDoc);
                            objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//EmailNotificationArgs"));
                            objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//DiaryNotificationArgs"));
                            this.SetEmailNotificationParameter(scheduleDetails, objXmlDoc);
                            this.SetDiaryNotificationParameter(scheduleDetails, objXmlDoc);
                            scheduleDetails.Config = objXmlDoc.OuterXml;
                            break;
                    }
                }
            }

            this.UpdateSettings(scheduleDetails);
        }

        private void SetXMLData(ref XmlDocument xmlDocument, ref ScheduleDetails scheduleDetails, ref string[] arguments, string languageCode, ref XmlElement objArgElement, ref XmlElement objTmpElement, ref XmlDocument objXmlDoc)
        {
            bool isDataIntegratorJob = CheckDataIntegratorCondition(xmlDocument);
            bool isCustomExtractJob = false;
            XmlNode updatedArguments = null;
            if (xmlDocument.SelectSingleNode("//CustomTaskType") != null)
            {
                isCustomExtractJob = xmlDocument.SelectSingleNode("//CustomTaskType").InnerText.ToLower() == "extract";
                CheckCustomExtractJob(xmlDocument, objXmlDoc, isCustomExtractJob, ref updatedArguments);
            }
            if (isDataIntegratorJob)
            {
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
				
                SetArgsNodeXMLForDAJobs(xmlDocument, ref scheduleDetails, ref objXmlDoc, ref objTmpElement, ref objArgElement, isCustomExtractJob, updatedArguments);
            }
            if (xmlDocument.SelectSingleNode("//IsDataIntegratorTask").InnerText != "-1")
            {
                this.ModifyData(ref xmlDocument, ref scheduleDetails, ref arguments, languageCode, ref objArgElement, ref objTmpElement, ref objXmlDoc);
            }
            else if (xmlDocument.SelectSingleNode("//SystemModuleName").InnerText == TASK_PRINT_SCH_CHECK_BATCH)
            {
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                scheduleDetails = this.EditPrintCheckBatch(xmlDocument, scheduleDetails, objXmlDoc, out objTmpElement, out objArgElement);
                scheduleDetails.Config = objXmlDoc.OuterXml;
            }
            else if (xmlDocument.SelectSingleNode("//SystemModuleName").InnerText == TASK_CURRENCY_EXCHANGE_INTERFACE)
            {
                this.SettingsForSaveCurrencyExchangeInterface(xmlDocument, objXmlDoc, ref objTmpElement, ref objArgElement);
            }
            else if (xmlDocument.SelectSingleNode("//SystemModuleName").InnerText == TASK_POLICY_SYSTEM_UPDATE && objXmlDoc.SelectNodes("//arg")[2] is object)
            {
                objXmlDoc.SelectNodes("//arg")[2].InnerText = xmlDocument.SelectSingleNode("//PolicySystems").InnerText;
                objXmlDoc.SelectNodes("//arg")[6].InnerText = xmlDocument.SelectSingleNode("//dtActivity").InnerText;
            }
            else if (xmlDocument.SelectSingleNode("//SystemModuleName").InnerText == TASK_IMPORT_PACKAGE)
            {
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                scheduleDetails = this.EditImportPackage(xmlDocument, scheduleDetails, objXmlDoc, out objTmpElement, out objArgElement);
                scheduleDetails.Config = objXmlDoc.OuterXml;
            }
            else if (xmlDocument.SelectSingleNode("//SystemModuleName").InnerText == TASK_SUBPROAMALI || xmlDocument.SelectSingleNode("//SystemModuleName").InnerText == TASK_VIEWPOST)
            {
                this.CreatesAmaliViewpostOption(objXmlDoc, xmlDocument.SelectSingleNode("//SystemModuleName").InnerText == TASK_SUBPROAMALI ? "subpro" : "VIEWPOST");
            }
            else if (xmlDocument.SelectSingleNode("//SystemModuleName").InnerText == TASK_GMAILSYNC)
            {
                this.UpdateGmailSyncTask(xmlDocument, ref objXmlDoc, true);
            }
            else if (xmlDocument.SelectSingleNode("//SystemModuleName").InnerText == TASK_XYBION_MBR)
            {
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                this.CreateXybionMBRXML(objXmlDoc, xmlDocument);
            }           
        }

        private void ModifyData(ref XmlDocument xmlDocument, ref ScheduleDetails scheduleDetails, ref string[] arguments, string languageCode, ref XmlElement objArgElement, ref XmlElement objTmpElement, ref XmlDocument objXmlDoc)
        {
            string moduleName = xmlDocument.SelectSingleNode("//SystemModuleName").InnerText;
            switch (moduleName)
            {
                case TASK_BES:
                    objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                    this.EditBES(xmlDocument, objXmlDoc, out objTmpElement, out objArgElement);
                    break;
                case TASK_HIST_TRACK:
                    objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                    this.EditHistTrack(xmlDocument, objXmlDoc, out objTmpElement, out objArgElement);
                    break;
                case TASK_ELASTIC_SEARCH:
                    objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                    this.ScheduleElasticSearchTask(objXmlDoc, xmlDocument);
                    scheduleDetails.Config = objXmlDoc.OuterXml;
                    break;
                case TASK_FAS:
                    objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                    scheduleDetails = this.EditFAS(xmlDocument, scheduleDetails, objXmlDoc, out objTmpElement, out objArgElement);
                    scheduleDetails.Config = objXmlDoc.OuterXml;
                    break;
                case TASK_RESERVE_BALANCE:
                    this.UpdateResbalOption(objXmlDoc, xmlDocument);
                    break;
                case TASK_WCRECALC_UTILITY:
                    this.UpdateWcRecalcOption(objXmlDoc, xmlDocument);
                    break;
                case TASK_EXEC_SUMM:
                    this.UpdateExecSummOption(objXmlDoc);
                    break;
                case TASK_BATCH_PRINT:
                    objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                    this.EditPrintBatchEOB(xmlDocument, objXmlDoc, out objTmpElement, out objArgElement);
                    break;
                case TASK_PRINT_REGULAR_EOB_BATCH:
                    objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                    scheduleDetails = this.EditPrintBatchEOB(xmlDocument, scheduleDetails, objXmlDoc, out objTmpElement, out objArgElement);
                    scheduleDetails.Config = objXmlDoc.OuterXml;
                    break;
                case TASK_AUTOFUNDSBATCH:
                    objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                    scheduleDetails = this.EditAutoCheckBatch(xmlDocument, scheduleDetails, objXmlDoc, out objTmpElement, out objArgElement);
                    scheduleDetails.Config = objXmlDoc.OuterXml;
                    break;
                case TASK_CLAIM_BALANCING:
                    objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                    this.CreateClaimBalancing(xmlDocument, objXmlDoc, out objTmpElement, out objArgElement);
                    scheduleDetails.Config = objXmlDoc.OuterXml;
                    break;
                case TASK_GMAILSYNC:
                    this.UpdateGmailSyncTask(xmlDocument, ref objXmlDoc, true);
                    break;
                case "custom":
                    if (xmlDocument.SelectSingleNode("//customparameter") != null && xmlDocument.SelectSingleNode("//customparameter/Args") != null)
                    {
                        objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.DocumentElement.ChildNodes[0]);
                        XmlNode updatedArguments = objXmlDoc.ImportNode(xmlDocument.SelectSingleNode("//customparameter/Args"), true);
                        objXmlDoc.DocumentElement.AppendChild(updatedArguments);
                    }
                    break;
                default:
                    if (xmlDocument.SelectSingleNode("//SystemModuleName").InnerText == TASK_DOWNSIZEUTILITY)
                    {
                        objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                        scheduleDetails = this.EditDownSizeUtility(xmlDocument, scheduleDetails, objXmlDoc, out objTmpElement, out objArgElement);
                        scheduleDetails.Config = objXmlDoc.OuterXml;
                    }
                    else if (xmlDocument.SelectSingleNode("//SystemModuleName").InnerText == TASK_UPSIZEUtility)
                    {
                        objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                        scheduleDetails = this.EditUpsizeUtility(xmlDocument, scheduleDetails, objXmlDoc, out objTmpElement, out objArgElement);
                        scheduleDetails.Config = objXmlDoc.OuterXml;
                    }
                    else if (xmlDocument.SelectSingleNode("//SystemModuleName").InnerText == TASK_FDFToPDFConverter)
                    {
                        objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                        scheduleDetails = this.EditFDFToPDF(xmlDocument, scheduleDetails, objXmlDoc, out objTmpElement, out objArgElement);
                        scheduleDetails.Config = objXmlDoc.OuterXml;
                    }
                    else if (xmlDocument.SelectSingleNode("//SystemModuleName").InnerText == TASK_UPDATERECENTEVENTS)
                    {
                        objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                        scheduleDetails = this.EditUpdateRecentEvents(xmlDocument, scheduleDetails, objXmlDoc, out objTmpElement, out objArgElement);
                        scheduleDetails.Config = objXmlDoc.OuterXml;
                    }
                    else if (xmlDocument.SelectSingleNode("//SystemModuleName").InnerText == TASK_DOCTORTF)
                    {
                        objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                        scheduleDetails = this.EditDocToRTF(xmlDocument, scheduleDetails, objXmlDoc, out objTmpElement, out objArgElement);
                        scheduleDetails.Config = objXmlDoc.OuterXml;
                    }
                    else if (xmlDocument.SelectSingleNode("//SystemModuleName").InnerText == TASK_NOTIFY_DIARY)
                    {
                        this.UpdateOverdueDiaryOptions(xmlDocument, objXmlDoc, out objTmpElement, out objArgElement);
                        scheduleDetails.Config = objXmlDoc.OuterXml;
                    }
                    else
                    {
                        objTmpElement = SetXmlDataForMisc(xmlDocument, ref arguments, ref objArgElement, objXmlDoc);
                    }
                    break;
            }
        }

        private static XmlElement SetXmlDataForMisc(XmlDocument xmlDocument, ref string[] arguments, ref XmlElement objArgElement, XmlDocument objXmlDoc)
        {
            XmlElement objTmpElement;
            if (xmlDocument.SelectSingleNode("//Arguments").InnerText != string.Empty)
            {
                arguments = xmlDocument.SelectSingleNode("//Arguments").InnerText.Trim().Split(' ');
            }

            objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Args");
            if (arguments != null && arguments.Length != 0 && objTmpElement != null)
            {
                objArgElement = SetArguments(arguments, objArgElement, objTmpElement, objXmlDoc);
            }
            else if (objTmpElement != null && (arguments == null || arguments.Length == 0))
            {
                objXmlDoc.DocumentElement.RemoveChild(objTmpElement);
            }
            else if (arguments != null && arguments.Length != 0 && objTmpElement == null)
            {
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);
                for (int count = 0; count < arguments.Length; count++)
                {
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.InnerText = arguments[count];
                    objTmpElement.AppendChild(objArgElement);
                }
            }

            return objTmpElement;
        }

        private static XmlElement SetArguments(string[] arguments, XmlElement objArgElement, XmlElement objTmpElement, XmlDocument objXmlDoc)
        {
            int count = 0;
            ArrayList objArrToDelete = new ArrayList();
            foreach (XmlNode objTmpNode in objTmpElement.ChildNodes)
            {
                if (count < arguments.Length)
                {
                    objTmpNode.InnerText = arguments[count++];
                }
                else
                {
                    objArrToDelete.Add(objTmpNode);
                }
            }

            for (int i = 0; i < objArrToDelete.Count; i++)
            {
                objTmpElement.RemoveChild((XmlElement)objArrToDelete[i]);
            }

            if (count < arguments.Length)
            {
                for (int i = count; i < arguments.Length; i++)
                {
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.InnerText = arguments[i];
                    objTmpElement.AppendChild(objArgElement);
                }
            }

            return objArgElement;
        }

        private void AssignTaskManagerData(XmlDocument xmlDocument, out ScheduleDetails scheduleDetails, out string languageCode, int scheduleTypeId)
        {
            try
            {
                languageCode = xmlDocument.SelectSingleNode("//LangCode") != null ? xmlDocument.SelectSingleNode("//LangCode").InnerText : string.Empty;
                scheduleDetails = new ScheduleDetails();
                scheduleDetails = this.SetCommonTaskMangerData(xmlDocument, scheduleDetails, scheduleTypeId);

                if (scheduleTypeId.Equals(1) || scheduleTypeId.Equals(2) || scheduleTypeId.Equals(4))
                {
                    scheduleDetails = this.SetDefaultData(scheduleDetails);
                }

                if (scheduleTypeId.Equals(1))
                {
                    scheduleDetails.IntervalTypeId = 0;
                    scheduleDetails.Interval = 0;
                    scheduleDetails.DayOfMonth = 0;
                    scheduleDetails.FinalRunDTTM = string.Empty;
                }
            }
            catch (RMAppException p_objRMExp)
            {
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
            }
        }

        private ScheduleDetails SetCommonTaskMangerData(XmlDocument xmlDocument, ScheduleDetails scheduleDetails, int scheduleTypeId)
        {
            if (xmlDocument.SelectSingleNode("//ScheduleId") != null)
            {
                scheduleDetails.ScheduleId = Conversion.ConvertStrToInteger(xmlDocument.SelectSingleNode("//ScheduleId").InnerText);
            }
            string startdateTime, enddateTime;
            GetStartEndDate(xmlDocument, out startdateTime, out enddateTime);
            scheduleDetails = this.SetCron(xmlDocument, scheduleDetails, startdateTime, enddateTime);
            scheduleDetails.CronDescription = SetCronDescription(scheduleDetails.CronExpression);

            scheduleDetails.TrigDirectory = string.Empty;
            scheduleDetails.ScheduleState = 1;
            scheduleDetails.ScheduleTypeId = scheduleTypeId;
            scheduleDetails.TaskTypeId = Conversion.ConvertStrToInteger(xmlDocument.SelectSingleNode("//TaskType").InnerText);
            scheduleDetails.TaskName = this.GetTaskName(xmlDocument);
            scheduleDetails.SubTaskId = Conversion.ConvertStrToInteger(xmlDocument.SelectSingleNode("//SubTaskId").InnerText);
            scheduleDetails.CronExpression = GetCronExpression(xmlDocument);

            scheduleDetails.EmailSend = xmlDocument.SelectSingleNode("//chkAdd_EmailNotification") != null && (Conversion.ConvertStrToBool(xmlDocument.SelectSingleNode("//chkAdd_EmailNotification").InnerText) || xmlDocument.SelectSingleNode("//chkAdd_EmailNotification").InnerText == "True" || xmlDocument.SelectSingleNode("//chkAdd_EmailNotification").InnerText == "1") && xmlDocument.SelectSingleNode("//chkAdd_EmailNotification").InnerText.Trim() != string.Empty;
            scheduleDetails.EmailTaskStatus = xmlDocument.SelectSingleNode("//rbStatus_TMEmailNotification") != null && xmlDocument.SelectSingleNode("//rbStatus_TMEmailNotification").InnerText == "0" && xmlDocument.SelectSingleNode("//rbStatus_TMEmailNotification").InnerText.Trim() != string.Empty ? 0 : 1;
            scheduleDetails.EmailToUser = xmlDocument.SelectSingleNode("//LoginUserNameToEmail") != null ? xmlDocument.SelectSingleNode("//LoginUserNameToEmail").InnerText : string.Empty;
            scheduleDetails.JobFilesSend = xmlDocument.SelectSingleNode("//chkRemove_JobFiles") != null && Conversion.ConvertStrToBool(xmlDocument.SelectSingleNode("//chkRemove_JobFiles").InnerText) && xmlDocument.SelectSingleNode("//chkRemove_JobFiles").InnerText.Trim() != string.Empty;
            scheduleDetails.StartDate = xmlDocument.SelectSingleNode("//StartDate").InnerText != "" ? Conversion.ToDate(xmlDocument.SelectSingleNode("//StartDate").InnerText).ToString("yyyyMMddHHmmss") : "";
            scheduleDetails.EndDate = xmlDocument.SelectSingleNode("//EndDate").InnerText != "" ? Conversion.ToDate(xmlDocument.SelectSingleNode("//EndDate").InnerText).ToString("yyyyMMddHHmmss") : "";
            string finalRunDateTime = GetFinalRunDTTM(startdateTime, scheduleDetails.CronExpression, enddateTime);
            scheduleDetails.FinalRunDTTM = finalRunDateTime;
            scheduleDetails.DiaryNotification = xmlDocument.SelectSingleNode("//chkAdd_DiaryNotification") != null && Conversion.ConvertStrToBool(xmlDocument.SelectSingleNode("//chkAdd_DiaryNotification").InnerText) && xmlDocument.SelectSingleNode("//chkAdd_DiaryNotification").InnerText.Trim() != string.Empty;
            scheduleDetails.SendAutoDiary = xmlDocument.SelectSingleNode("//chkAdd_SendDiaryNotification") != null && Conversion.ConvertStrToBool(xmlDocument.SelectSingleNode("//chkAdd_SendDiaryNotification").InnerText) && xmlDocument.SelectSingleNode("//chkAdd_SendDiaryNotification").InnerText.Trim() != string.Empty;
            scheduleDetails.SendDiaryTo = xmlDocument.SelectSingleNode("//txtDiaryEmailToAddr") != null ? xmlDocument.SelectSingleNode("//txtDiaryEmailToAddr").InnerText : string.Empty;
            scheduleDetails.DiaryStatus = xmlDocument.SelectSingleNode("//rbStatus_TMDiaryNotification") != null && xmlDocument.SelectSingleNode("//rbStatus_TMDiaryNotification").InnerText == "0" && xmlDocument.SelectSingleNode("//rbStatus_TMDiaryNotification").InnerText.Trim() != string.Empty ? 0 : 1;
            return scheduleDetails;
        }

        private static string GetCronExpression(XmlDocument xmlDocument)
        {
            string cronExpression = string.Empty;
            if (xmlDocument.SelectSingleNode("//CronExpression") != null && xmlDocument.SelectSingleNode("//CronExpression").InnerText != "" && xmlDocument.SelectSingleNode("//CronExpression").InnerText.Trim() != string.Empty)
            {
                cronExpression = xmlDocument.SelectSingleNode("//CronExpression").InnerText;
            }

            return cronExpression;
        }

        private void GetStartEndDate(XmlDocument xmlDocument, out string startdateTime, out string enddateTime)
        {
            startdateTime = $"{Conversion.GetOverRideDate(clientId, configKeys, connectionStrings).ToShortDateString()} {Conversion.GetOverRideDate(clientId, configKeys, connectionStrings).ToShortTimeString()}";
            if (!string.IsNullOrEmpty(xmlDocument.SelectSingleNode("//StartDate").InnerText))
            {
                startdateTime = Conversion.ToDate(xmlDocument.SelectSingleNode("//StartDate").InnerText).ToString();
            }

            enddateTime = xmlDocument.SelectSingleNode("//EndDate").InnerText;
            if (!string.IsNullOrEmpty(xmlDocument.SelectSingleNode("//EndDate").InnerText))
            {
                enddateTime = Conversion.ToDate(xmlDocument.SelectSingleNode("//EndDate").InnerText).ToString();
            }
        }

        internal string GetFinalRunDTTM(string dateTime, string cronExpression, string enddateTime)
        {
            string finalDTTM = string.Empty;
            try
            {
                DateTime? nextUtc1 = new CronExpression(cronExpression).GetNextValidTimeAfter(Convert.ToDateTime(dateTime)).Value.LocalDateTime;
                if (nextUtc1.Value.Date <= Conversion.ToDate(enddateTime).Date)
                {
                    this.GetFinalRunDTTM(nextUtc1.ToString(), cronExpression, enddateTime);
                    finalDTTM = nextUtc1.ToString();
                    return finalDTTM;
                }
            }
            catch
            {
                finalDTTM = "";
            }

            return finalDTTM;
        }

        private string GetTaskName(XmlDocument xmlDocument)
        {
            string TaskName = xmlDocument.SelectSingleNode("//TaskName").InnerText;
            string SubTaskName = xmlDocument.SelectSingleNode("//SubTaskNameLabel") != null ? xmlDocument.SelectSingleNode("//SubTaskNameLabel").InnerText : string.Empty;
            SubTaskName = SubTaskName == "None" ? string.Empty : SubTaskName;
            if (!TaskName.Contains(SubTaskName))
            {
                TaskName = SubTaskName != string.Empty ? $"{TaskName}-{SubTaskName}" : TaskName;
            }
            if (!TaskName.Contains("-OP-") && xmlDocument.SelectSingleNode("//OptionsetId") != null)
            {
                string opId = xmlDocument.SelectSingleNode("//OptionsetId").InnerText;
                if (!string.IsNullOrEmpty(opId) && opId != "0")
                {
                    TaskName = TaskName + "-OP-" + opId;
                }
            }
            return TaskName;
        }

        Predicate<string> RunImmediately = cronType => !string.IsNullOrEmpty(cronType) && cronType.Equals("-1");

        private ScheduleDetails SetCron(XmlDocument xmlDocument, ScheduleDetails scheduleDetails, string dateTime, string endDate)
        {
            string cronExpressionString = xmlDocument.SelectSingleNode("//CronExpression").InnerText;
            string cronType = xmlDocument.SelectSingleNode("//CronType").InnerText;
            bool runImmediately = RunImmediately(cronType);
            if (!string.IsNullOrEmpty(cronExpressionString))
            {
                string immidateTime = $"{Conversion.GetOverRideDate(this.clientId, this.configKeys, this.connectionStrings).ToShortDateString()} {Conversion.GetOverRideDate(this.clientId, this.configKeys, this.connectionStrings).ToShortTimeString()}";
                if (runImmediately)
                {
                    DateTime date = Convert.ToDateTime(immidateTime);
                    cronExpressionString = $"0 {date.Minute} {date.Hour} {date.Day} {date.Month} ? {date.Year}";
                    xmlDocument.SelectSingleNode("//CronExpression").InnerText = cronExpressionString;
                    scheduleDetails.NextRunDTTM = date.ToString("yyyyMMddHHmmss");
                    scheduleDetails.CronExpression = cronExpressionString;
                    return scheduleDetails;
                }

                try
                {
                    DateTime endDateTime = DateTime.MaxValue;
                    if (!string.IsNullOrEmpty(endDate))
                    {
                        endDateTime = Convert.ToDateTime(endDate).AddDays(1).AddSeconds(-1);
                    }

                    string effectiveDateTime = MaxDateTime(immidateTime, dateTime);
                    CronExpression cronExpression = new CronExpression(cronExpressionString);
                    DateTime nextDateTimeOffset = cronExpression.GetNextValidTimeAfter(Convert.ToDateTime(effectiveDateTime)).Value.LocalDateTime;
                    if (nextDateTimeOffset > endDateTime)
                    {
                        throw new RMAppException(CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("msgnonextdate", 1, "650", this.clientId), this.configKeys));
                    }
                    scheduleDetails.CronExpression = cronExpressionString;
                    scheduleDetails.NextRunDTTM = nextDateTimeOffset.ToString("yyyyMMddHHmmss");
                }
                catch (RMAppException)
                {
                    throw;
                }
                catch
                {
                    throw new RMAppException(Globalization.GetString("invalidCronExpression", this.clientId));
                }
            }
            else
            {
                throw new RMAppException(Globalization.GetString("invalidCronExpression", this.clientId));
            }

            return scheduleDetails;
        }

        private string SetCronDescription(string cronExpressionString)
        {
            string cronDescription = string.Empty;
            try
            {
                cronDescription = ExpressionDescriptor.GetDescription(cronExpressionString);
            }
            catch
            {
                cronDescription = string.Empty;
            }

            return cronDescription;
        }

        /// <summary>
        /// Sets the default data.
        /// </summary>
        /// <param name="scheduleDetails">The object schedule.</param>
        /// <returns></returns>
        private ScheduleDetails SetDefaultData(ScheduleDetails scheduleDetails)
        {
            scheduleDetails.Mon = 0;
            scheduleDetails.Tue = 0;
            scheduleDetails.Wed = 0;
            scheduleDetails.Thu = 0;
            scheduleDetails.Fri = 0;
            scheduleDetails.Sat = 0;
            scheduleDetails.Sun = 0;
            scheduleDetails.Jan = 0;
            scheduleDetails.Feb = 0;
            scheduleDetails.Mar = 0;
            scheduleDetails.Apr = 0;
            scheduleDetails.May = 0;
            scheduleDetails.Jun = 0;
            scheduleDetails.Jul = 0;
            scheduleDetails.Aug = 0;
            scheduleDetails.Sep = 0;
            scheduleDetails.Oct = 0;
            scheduleDetails.Nov = 0;
            scheduleDetails.Dec = 0;
            return scheduleDetails;
        }

        private ScheduleDetails AddEditWPA(ScheduleDetails scheduleDetails, XmlDocument objXmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
            objTmpElement = objXmlDoc.CreateElement("Args");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");

            objArgElement.InnerText = RMCryptography.EncryptString(this.password);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "1";
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "1";
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);

            objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//EmailNotificationArgs"));
            objTmpElement = objXmlDoc.CreateElement("EmailNotificationArgs");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "EmailSend");
            objArgElement.InnerText = "-ES " + Conversion.ConvertBoolToInt(scheduleDetails.EmailSend, this.clientId).ToString();
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "EmailTaskStatus");
            objArgElement.InnerText = "-ETT " + scheduleDetails.EmailTaskStatus.ToString();
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "EmailToAddr");
            objArgElement.InnerText = "-EToAdd " + scheduleDetails.EmailToUser.ToString();
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "JobFilesSend");
            objArgElement.InnerText = "-JFS " + Conversion.ConvertBoolToInt(scheduleDetails.JobFilesSend, this.clientId).ToString();
            objTmpElement.AppendChild(objArgElement);

            if (objXmlDoc.SelectSingleNode("//DiaryNotificationArgs") != null)
            {
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//DiaryNotificationArgs"));
            }

            this.SetDiaryNotificationParameter(scheduleDetails, objXmlDoc);

            return scheduleDetails;
        }

        /// <summary>
        /// Updates the WcRecalc option.
        /// </summary>
        /// <param name="xmlDocument">The object XML document.</param>
        private void UpdateWcRecalcOption(XmlDocument xmlDocument, XmlDocument p_objXmlDoc)
        {
            if (xmlDocument.SelectSingleNode("//Args") is object)
            {
                xmlDocument.DocumentElement.RemoveChild(xmlDocument.SelectSingleNode("//Args"));
            }

            this.CreateWcRecalcOption(xmlDocument, p_objXmlDoc);
        }

        /// <summary>
        /// Creates the WcRecalc option.
        /// </summary>
        /// <param name="xmlDocument">The object XML document.</param>
        private void CreateWcRecalcOption(XmlDocument xmlDocument, XmlDocument p_objXmlDoc)
        {
            XmlElement objTmpElement = xmlDocument.CreateElement("Args");
            xmlDocument.DocumentElement.AppendChild(objTmpElement);
            XmlElement objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = string.Format("{0}", 3);              //We have logic written in WCRecal for mode = 2 (silent mode) so we are passing seperate mode (3) just to run from Task Manager.
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = string.Format("-ds {0}", this.dataSourceName);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = string.Format("-ru {0}", this.loginName);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = string.Format("-ci {0}", Convert.ToString(this.clientId));
            objTmpElement.AppendChild(objArgElement);
            XmlNode XmlNode = p_objXmlDoc.SelectSingleNode("//WorkWeekProcessWithNoReturnDate");
            if (XmlNode != null)
            {
                objArgElement = xmlDocument.CreateElement("arg");
                objArgElement.SetAttribute("type", "WorkWeekProcessWithNoReturnDate");
                objArgElement.InnerText = string.Format("-wn {0}", XmlNode.InnerText);
                objTmpElement.AppendChild(objArgElement);
            }

            XmlNode = p_objXmlDoc.SelectSingleNode("//RestrictionProcessWithNoReturnDate");
            if (XmlNode != null)
            {
                objArgElement = xmlDocument.CreateElement("arg");
                objArgElement.SetAttribute("type", "RestrictionProcessWithNoReturnDate");
                objArgElement.InnerText = string.Format("-rn {0}", XmlNode.InnerText);
                objTmpElement.AppendChild(objArgElement);
            }

            XmlNode = p_objXmlDoc.SelectSingleNode("//JurisdictionProcess");
            if (XmlNode != null)
            {
                objArgElement = xmlDocument.CreateElement("arg");
                objArgElement.SetAttribute("type", "JurisdictionProcess");
                objArgElement.InnerText = string.Format("-jp {0}", XmlNode.InnerText);
                objTmpElement.AppendChild(objArgElement);
            }

            XmlNode = p_objXmlDoc.SelectSingleNode("//JurisdictionProcessWithNoReturnDate");
            if (XmlNode != null)
            {
                objArgElement = xmlDocument.CreateElement("arg");
                objArgElement.SetAttribute("type", "JurisdictionProcessWithNoReturnDate");
                objArgElement.InnerText = string.Format("-jn {0}", XmlNode.InnerText);
                objTmpElement.AppendChild(objArgElement);
            }

            XmlNode = p_objXmlDoc.SelectSingleNode("//LimitByEventDt");
            if (XmlNode != null && string.Equals(XmlNode.InnerText.Trim(), "0"))
            {
                XmlNode = p_objXmlDoc.SelectSingleNode("//EventDateFilter");
                if (XmlNode != null)
                {
                    objArgElement = xmlDocument.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EventDateFilter");

                    objArgElement.InnerText = "-ef " + Conversion.GetDate(Conversion.GetDateInServerFormat(XmlNode.InnerText, this.languageCode, this.clientId, this.configKeys, this.connectionStrings));
                    objTmpElement.AppendChild(objArgElement);
                }
            }

            XmlNode = p_objXmlDoc.SelectSingleNode("//rdblLimitByToDt");
            if (XmlNode != null && string.Equals(XmlNode.InnerText.Trim(), "0"))
            {
                XmlNode = p_objXmlDoc.SelectSingleNode("//ToDateFilter");
                if (XmlNode != null)
                {
                    objArgElement = xmlDocument.CreateElement("arg");
                    objArgElement.SetAttribute("type", "ToDateFilter");

                    objArgElement.InnerText = "-tf " + Conversion.GetDate(Conversion.GetDateInServerFormat(XmlNode.InnerText, this.languageCode, this.clientId, this.configKeys, this.connectionStrings));//nagarwal42 RMA-48290 
                    objTmpElement.AppendChild(objArgElement);
                }
            }
        }

        private static bool CheckDataIntegratorCondition(XmlDocument xmlDocument)
        {
            return !object.ReferenceEquals(xmlDocument.SelectSingleNode("//IsDataIntegratorTask"), null) && xmlDocument.SelectSingleNode("//IsDataIntegratorTask").InnerText == "-1" && xmlDocument.SelectSingleNode("//SystemModuleName").InnerText != TASK_ELASTIC_SEARCH && xmlDocument.SelectSingleNode("//SystemModuleName").InnerText != TASK_XYBION_MBR && xmlDocument.SelectSingleNode("//SystemModuleName").InnerText != "ImportEOB" && xmlDocument.SelectSingleNode("//SystemModuleName").InnerText != "ImportPackage" && xmlDocument.SelectSingleNode("//SystemModuleName").InnerText != TASK_PRINT_SCH_CHECK_BATCH && xmlDocument.SelectSingleNode("//SystemModuleName").InnerText != TASK_POLICY_SYSTEM_UPDATE && xmlDocument.SelectSingleNode("//SystemModuleName").InnerText != TASK_CLAIM_BALANCING && xmlDocument.SelectSingleNode("//SystemModuleName").InnerText != TASK_CURRENCY_EXCHANGE_INTERFACE && xmlDocument.SelectSingleNode("//TaskNameLabel").InnerText != TASK_DateValidation && xmlDocument.SelectSingleNode("//TaskNameLabel").InnerText != TASK_ClaimDeletionTool && xmlDocument.SelectSingleNode("//TaskNameLabel").InnerText != TASK_WordMergeDocToDocx;
        }

        private void CreatePolicySystemUpdate(XmlDocument xmlDocument, XmlDocument xmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
            objTmpElement = xmlDoc.CreateElement("Args");
            xmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//PolicySystems").InnerText;
            objTmpElement.AppendChild(objArgElement);
            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = "0";
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = "false";
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "print");
            objArgElement.InnerText = "-j jobid";
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            if (!string.IsNullOrEmpty(xmlDocument.SelectSingleNode("//dtActivity").InnerText))
            {
                objArgElement.InnerText = Conversion.GetDate(Conversion.GetDateInServerFormat(xmlDocument.SelectSingleNode("//dtActivity").InnerText, this.languageCode, this.clientId, this.configKeys, this.connectionStrings));
            }

            objTmpElement.AppendChild(objArgElement);
        }

        private void CreateImportEOB(XmlDocument xmlDocument, XmlDocument xmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
            objTmpElement = xmlDoc.CreateElement("Args");
            xmlDoc.DocumentElement.AppendChild(objTmpElement);
            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = this.loginName;
            objTmpElement.AppendChild(objArgElement);
            byte[] bytes = Convert.FromBase64String(xmlDocument.SelectSingleNode("//ImportEOB/Base64Content").InnerText);
            RMConfigurator rmConfigurator = new RMConfigurator(this.configKeys);
            if (!Directory.Exists(rmConfigurator.TempPath + "\\ImportEOB"))
            {
                Directory.CreateDirectory(rmConfigurator.TempPath + "\\ImportEOB");
            }

            if (File.Exists(rmConfigurator.TempPath + "\\ImportEOB\\" + xmlDocument.SelectSingleNode("//ImportEOB/FileName").InnerText))
            {
                File.Delete(rmConfigurator.TempPath + "\\ImportEOB\\" + xmlDocument.SelectSingleNode("//ImportEOB/FileName").InnerText);
            }

            File.WriteAllBytes(rmConfigurator.TempPath + "\\ImportEOB\\" + xmlDocument.SelectSingleNode("//ImportEOB/FileName").InnerText, bytes);
            int iRowId = CommonFunctions.InsertFileIntoDB(xmlDocument.SelectSingleNode("//ImportEOB/FileName").InnerText.Trim(), rmConfigurator.TempPath + "\\ImportEOB\\" + xmlDocument.SelectSingleNode("//ImportEOB/FileName").InnerText.Trim(), this.dataBaseConnstring, this.clientId);
            if (File.Exists(rmConfigurator.TempPath + "\\ImportEOB\\" + xmlDocument.SelectSingleNode("//ImportEOB/FileName").InnerText))
            {
                File.Delete(rmConfigurator.TempPath + "\\ImportEOB\\" + xmlDocument.SelectSingleNode("//ImportEOB/FileName").InnerText);
            }

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = iRowId.ToString();
            objTmpElement.AppendChild(objArgElement);
            objArgElement = xmlDoc.CreateElement("arg");
            string sClientId = this.clientId > 0 ? RMCryptography.EncryptString(Convert.ToString(this.clientId)) : Convert.ToString(this.clientId);
            objArgElement.InnerText = sClientId;
            objTmpElement.AppendChild(objArgElement);
            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//ImportEOB/FileName").InnerText.Trim();
            objTmpElement.AppendChild(objArgElement);
            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = this.password;
            objTmpElement.AppendChild(objArgElement);
            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);
            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "print");
            objArgElement.InnerText = "-j jobid";
            objTmpElement.AppendChild(objArgElement);
        }

        private void CreateClaimBalancing(XmlDocument xmlDocument, XmlDocument xmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
         
            objTmpElement = xmlDoc.CreateElement("Args");
            xmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("key", "datasource");
            objArgElement.InnerText = this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("key", "loginname");
            objArgElement.InnerText = this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");
            objArgElement.SetAttribute("key", "password");
            this.password = RMX_TM_PWD;
            objArgElement.InnerText = RMCryptography.EncryptString(this.password);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "policySystem");
            objArgElement.SetAttribute("key", "policySystem");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//PolicySystemsClaimsBalancing").InnerText;
            objTmpElement.AppendChild(objArgElement);

            if (string.IsNullOrEmpty(xmlDocument.SelectSingleNode("//ClmBalanceDate").InnerText))
            {
                objArgElement = xmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "ClmBalanceDate");
                objArgElement.SetAttribute("key", "ClmBalanceDate");
                objArgElement.InnerText = "0";
                objTmpElement.AppendChild(objArgElement);
            }
            else
            {
                objArgElement = xmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "ClmBalanceDate");
                objArgElement.SetAttribute("key", "ClmBalanceDate");
                objArgElement.InnerText = Conversion.GetDate(Conversion.GetDateInServerFormat(xmlDocument.SelectSingleNode("//ClmBalanceDate").InnerText, this.languageCode, this.clientId, this.configKeys, this.connectionStrings));
                objTmpElement.AppendChild(objArgElement);
            }

            if (string.IsNullOrEmpty(xmlDocument.SelectSingleNode("//ClaimBalancingClaimType").InnerText))
            {
                objArgElement = xmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "ClaimType");
                objArgElement.SetAttribute("key", "ClaimType");
                objArgElement.InnerText = "0";
                objTmpElement.AppendChild(objArgElement);
            }
            else
            {
                objArgElement = xmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "ClaimType");
                objArgElement.SetAttribute("key", "ClaimType");
                objArgElement.InnerText = xmlDocument.SelectSingleNode("//ClaimBalancingClaimType").InnerText;
                objTmpElement.AppendChild(objArgElement);
            }

            if (xmlDocument.SelectSingleNode("//AdminPassword").InnerText != "")
            {
                objArgElement = xmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.SetAttribute("role", "admin");
                objArgElement.SetAttribute("key", "adminpassword");
                objArgElement.InnerText = RMCryptography.EncryptString(xmlDocument.SelectSingleNode("//AdminPassword").InnerText);
                this.adminPassword = xmlDocument.SelectSingleNode("//AdminPassword").InnerText;
                objTmpElement.AppendChild(objArgElement);
            }
            if (xmlDocument.SelectSingleNode("//AdminLogin").InnerText != "")
            {
                objArgElement = xmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "user");
                objArgElement.SetAttribute("role", "admin");
                objArgElement.SetAttribute("key", "adminlogin");
                objArgElement.InnerText = xmlDocument.SelectSingleNode("//AdminLogin").InnerText;
                this.adminUserName = xmlDocument.SelectSingleNode("//AdminLogin").InnerText;
                objTmpElement.AppendChild(objArgElement);
            }
            if (xmlDocument.SelectSingleNode("//RowsPerSheet").InnerText != "")
            {
                objArgElement = xmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "rowsPerSheet");
                objArgElement.SetAttribute("key", "rowsPerSheet");
                objArgElement.InnerText = xmlDocument.SelectSingleNode("//RowsPerSheet").InnerText;
                this.adminUserName = xmlDocument.SelectSingleNode("//RowsPerSheet").InnerText;
                objTmpElement.AppendChild(objArgElement);
            }

            if (xmlDocument.SelectSingleNode("//AdditionalEmailId").InnerText != "")
            {
                objArgElement = xmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "additionalEmailId");
                objArgElement.SetAttribute("key", "additionalEmailId");
                objArgElement.InnerText = xmlDocument.SelectSingleNode("//AdditionalEmailId").InnerText;
                objTmpElement.AppendChild(objArgElement);
            }

            if (xmlDocument.SelectSingleNode("//BatchSize").InnerText != "")
            {
                objArgElement = xmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "batchSize");
                objArgElement.SetAttribute("key", "batchSize");
                objArgElement.InnerText = xmlDocument.SelectSingleNode("//BatchSize").InnerText;
                objTmpElement.AppendChild(objArgElement);
            }
            if (xmlDocument.SelectSingleNode("//ShowClosedClaimsInGrey").InnerText != "")
            {
                objArgElement = xmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "showClosedClaimsInGrey");
                objArgElement.SetAttribute("key", "showClosedClaimsInGrey");
                objArgElement.InnerText = xmlDocument.SelectSingleNode("//ShowClosedClaimsInGrey").InnerText;
                objTmpElement.AppendChild(objArgElement);
            }
            if (xmlDocument.SelectSingleNode("//OnlyOOBSheetNoPull").InnerText != "")
            {
                objArgElement = xmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "onlyOOBSheetNoPull");
                objArgElement.SetAttribute("key", "onlyOOBSheetNoPull");
                objArgElement.InnerText = xmlDocument.SelectSingleNode("//OnlyOOBSheetNoPull").InnerText;
                objTmpElement.AppendChild(objArgElement);
            }
            if (xmlDocument.SelectSingleNode("//ExcludeMasterCo").InnerText != "")
            {
                objArgElement = xmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "excludeMasterCo");
                objArgElement.SetAttribute("key", "excludeMasterCo");
                objArgElement.InnerText = xmlDocument.SelectSingleNode("//ExcludeMasterCo").InnerText;
                objTmpElement.AppendChild(objArgElement);
            }
            objTmpElement.AppendChild(objArgElement);
            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.SetAttribute("key", "clientid");
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "claimbalancing");
            objArgElement.SetAttribute("key", "claimbalancing");
            objArgElement.InnerText = "-j jobid";
            objTmpElement.AppendChild(objArgElement);
        }

        private ScheduleDetails CreateWordMergeDocToDocx(XmlDocument xmlDocument, ScheduleDetails scheduleDetails, XmlDocument xmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
            int iOptionsetId = Conversion.ConvertStrToInteger(xmlDocument.SelectSingleNode("//OptionsetId").InnerText);
            scheduleDetails.OptionsetId = iOptionsetId;

            objTmpElement = xmlDoc.CreateElement("Args");
            xmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");
            objArgElement.InnerText = RMCryptography.EncryptString(this.password);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//OptionsetId").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "taskmanagertool");
            objArgElement.InnerText = "-j jobid";
            objTmpElement.AppendChild(objArgElement);
            return scheduleDetails;
        }

        private ScheduleDetails CreateClaimDeletionTool(XmlDocument xmlDocument, ScheduleDetails scheduleDetails, XmlDocument xmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
            int iOptionsetId = Conversion.ConvertStrToInteger(xmlDocument.SelectSingleNode("//OptionsetId").InnerText);
            scheduleDetails.OptionsetId = iOptionsetId;

            objTmpElement = xmlDoc.CreateElement("Args");
            xmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-ds" + this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-ru" + this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");
            objArgElement.InnerText = RMCryptography.EncryptString(this.password);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = "-ci" + Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-oi" + xmlDocument.SelectSingleNode("//OptionsetId").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "taskmanagertool");
            objArgElement.InnerText = "-jbjobid";
            objTmpElement.AppendChild(objArgElement);
            return scheduleDetails;
        }

        private ScheduleDetails CreateDateValidation(XmlDocument xmlDocument, ScheduleDetails scheduleDetails, XmlDocument xmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
            int iOptionsetId = Conversion.ConvertStrToInteger(xmlDocument.SelectSingleNode("//OptionsetId").InnerText);
            scheduleDetails.OptionsetId = iOptionsetId;

            objTmpElement = xmlDoc.CreateElement("Args");
            xmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-ds" + this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-ru" + this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");
            objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = "-ci" + Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-oi" + xmlDocument.SelectSingleNode("//OptionsetId").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "taskmanagertool");
            objArgElement.InnerText = "-j jobid";
            objTmpElement.AppendChild(objArgElement);
            return scheduleDetails;
        }

        private readonly Func<string, string, string> MaxDateTime = (currentDate, startDate) => Convert.ToDateTime(currentDate) > Convert.ToDateTime(startDate) ? currentDate : Convert.ToDateTime(startDate).AddSeconds(-1).ToString();
    }
}