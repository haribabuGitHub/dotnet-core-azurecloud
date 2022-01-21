namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;

    /// <summary>
    /// TaskManager class.
    /// </summary>
    public partial class TaskManager
    {
        /// <summary>
        /// Processes the task manager data.
        /// </summary>
        /// <param name="objXmlDoc">The object XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="objTmp">The object temporary.</param>
        /// <param name="objTmpArgElement">The object temporary argument element.</param>
        /// <param name="objTmpXmlDoc">The object temporary XML document.</param>
        /// <param name="config">The s configuration.</param>
        /// <param name="sTaskType">Type of the s task.</param>
        /// <param name="sScheduleType">Type of the s schedule.</param>
        /// <param name="sTaskName">Name of the s task.</param>
        /// <param name="sSubTaskName">Name of the s sub task.</param>
        /// <param name="iSubTaskValue">The i sub task value.</param>
        /// <param name="sLangCode">The s language code.</param>
        /// <param name="objReader">The object reader.</param>
        /// <param name="scheduleType">Type of the schedule.</param>
        private void ProcessTaskManagerData(XmlDocument objXmlDoc, XmlElement objTmpElement, out XmlElement objXmlElement, out XmlElement objTmpArgElement, out XmlDocument objTmpXmlDoc,  out string sTaskType, out string sScheduleType, string sSubTaskName, out int iSubTaskValue, string sLangCode, DbReader objReader, string scheduleType)
        {
            string sTaskName;
            string config;
            objXmlElement = objXmlDoc.CreateElement("CronExpression");
            objXmlElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("CRON_EXPRESSION"));
            objTmpElement.AppendChild(objXmlElement);

            objXmlElement = objXmlDoc.CreateElement("ScheduleId");
            objXmlElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("SCHEDULE_ID"));
            objTmpElement.AppendChild(objXmlElement);
            //CRON_EXPRESSION
            objXmlElement = objXmlDoc.CreateElement("TaskType");
            objXmlElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TASK_TYPE_ID"));
            sTaskType = Conversion.ConvertObjToStr(objReader.GetValue("TASK_TYPE_ID"));
            objTmpElement.AppendChild(objXmlElement);

            sTaskName = Conversion.ConvertObjToStr(objReader.GetValue("TASK_NAME"));
            iSubTaskValue = this.GetSubTaskId(ref sTaskName, ref sSubTaskName);
            objXmlElement = objXmlDoc.CreateElement("TaskName");
            objXmlElement.InnerText = sTaskName;
            objTmpElement.AppendChild(objXmlElement);

            objXmlElement = objXmlDoc.CreateElement("TaskNameLabel");
            objXmlElement.InnerText = sTaskName;
            objTmpElement.AppendChild(objXmlElement);

            objXmlElement = objXmlDoc.CreateElement("SubTaskNameLabel");
            objXmlElement.InnerText = sSubTaskName;
            objTmpElement.AppendChild(objXmlElement);

            objXmlElement = objXmlDoc.CreateElement("SubTaskValue");
            objXmlElement.InnerText = iSubTaskValue.ToString();
            objTmpElement.AppendChild(objXmlElement);

            objXmlElement = objXmlDoc.CreateElement("ScheduleTypeId");
            objXmlElement.InnerText = scheduleType;
            sScheduleType = scheduleType;
            objTmpElement.AppendChild(objXmlElement);

            config = objReader.GetString("CONFIG");
            objTmpXmlDoc = new XmlDocument();
            objTmpXmlDoc.LoadXml(config);

            objXmlElement = objXmlDoc.CreateElement("OptionsetId");
            objXmlElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("OPTIONSET_ID"));
            objTmpElement.AppendChild(objXmlElement);

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='EmailSend']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = objXmlDoc.CreateElement("chkAdd_EmailNotification");
                objXmlElement.InnerText = objTmpArgElement.InnerText.Contains("-ES") ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objXmlElement);
            }

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='EmailTaskStatus']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = objXmlDoc.CreateElement("rbStatus_TMEmailNotification");
                objXmlElement.InnerText = objTmpArgElement.InnerText.Contains("-ETT") ? objTmpArgElement.InnerText.Remove(0, 4).Trim() : objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objXmlElement);
            }

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='EmailToAddr']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = objXmlDoc.CreateElement("LoginUserNameToEmail");
                objXmlElement.InnerText = objTmpArgElement.InnerText.Contains("-EToAdd") ? objTmpArgElement.InnerText.Remove(0, 7).Trim() : objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objXmlElement);
            }

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='JobFilesSend']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = objXmlDoc.CreateElement("chkRemove_JobFiles");
                objXmlElement.InnerText = objTmpArgElement.InnerText.Contains("-JFS") ? objTmpArgElement.InnerText.Remove(0, 4).Trim() : objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objXmlElement);
            }
        }

        /// <summary>
        /// Processes the task type data.
        /// </summary>
        /// <param name="objXmlDoc">The object XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="taskType">Type of the task.</param>
        /// <param name="tempElement">The object temporary.</param>
        private void ProcessTaskTypeData(XmlDocument objXmlDoc, XmlElement objTmpElement, string taskType, ref XmlElement tempElement)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            dictParams.Add("tasktype", taskType);
            string querySQL = "SELECT NAME,DISABLE_DETAILED_STATUS, SYSTEM_MODULE_NAME FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = ~tasktype~";
            using (DbReader reader = DbFactory.ExecuteReader(this.ConnectionString, querySQL, dictParams))
            {
                if (reader.Read())
                {
                    tempElement = objXmlDoc.CreateElement("TaskTypeText");
                    tempElement.InnerText = Conversion.ConvertObjToStr(reader.GetValue("NAME"));
                    objTmpElement.AppendChild(tempElement);

                    tempElement = objXmlDoc.CreateElement("IsDataIntegratorTask");
                    tempElement.InnerText = Conversion.ConvertObjToStr(reader.GetValue("DISABLE_DETAILED_STATUS")).Equals("-1") ? "1" : "0";
                    objTmpElement.AppendChild(tempElement);

                    tempElement = objXmlDoc.CreateElement("SystemModuleName");
                    tempElement.InnerText = Conversion.ConvertObjToStr(reader.GetValue("SYSTEM_MODULE_NAME"));
                    objTmpElement.AppendChild(tempElement);
                }
            }
        }
    }
}