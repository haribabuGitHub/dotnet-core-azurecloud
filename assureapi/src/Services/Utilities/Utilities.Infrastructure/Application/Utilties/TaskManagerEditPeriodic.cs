namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System.Collections.Generic;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;

    /// <summary>
    /// TaskManager class.
    /// </summary>
    public partial class TaskManager
    {
        /// <summary>
        /// Processes the task manager data.
        /// </summary>
        /// <param name="xmlDoc">The object XML document.</param>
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
        private void ProcessTaskManagerData(XmlDocument xmlDoc, XmlElement objTmpElement, out XmlElement objTmpArgElement, out XmlDocument objTmpXmlDoc,  out string sTaskType, DbReader objReader)
        {
            string config;
            string elem = string.Empty;
            string elemValue = string.Empty;
            XmlElement objXmlElement = xmlDoc.CreateElement("CronExpression");
            objXmlElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("CRON_EXPRESSION"));
            objTmpElement.AppendChild(objXmlElement);

            objXmlElement = xmlDoc.CreateElement("ScheduleId");
            objXmlElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("SCHEDULE_ID"));
            objTmpElement.AppendChild(objXmlElement);
            //CRON_EXPRESSION
            objXmlElement = xmlDoc.CreateElement("TaskType");
            objXmlElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TASK_TYPE_ID"));
            sTaskType = Conversion.ConvertObjToStr(objReader.GetValue("TASK_TYPE_ID"));
            objTmpElement.AppendChild(objXmlElement);

            objXmlElement = xmlDoc.CreateElement("SubTaskId");
            objXmlElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("SUB_TASK_ID"));
            objTmpElement.AppendChild(objXmlElement);

            objXmlElement = xmlDoc.CreateElement("TaskName");
            objXmlElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TASK_NAME"));
            objTmpElement.AppendChild(objXmlElement);

            objXmlElement = xmlDoc.CreateElement("TaskNameLabel");
            objXmlElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TASK_TYPE_NAME"));
            objTmpElement.AppendChild(objXmlElement);

            objXmlElement = xmlDoc.CreateElement("SubTaskNameLabel");
            objXmlElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("SUB_TASK_NAME"));
            objTmpElement.AppendChild(objXmlElement);

            objXmlElement = xmlDoc.CreateElement("SubTaskValue");
            objXmlElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("SUB_TASK_NAME_ID"));
            objTmpElement.AppendChild(objXmlElement);

            objXmlElement = xmlDoc.CreateElement("ScheduleTypeId");
            objXmlElement.InnerText = string.Empty;
            objTmpElement.AppendChild(objXmlElement);

            config = objReader.GetString("CONFIG");
            objTmpXmlDoc = new XmlDocument();
            objTmpXmlDoc.LoadXml(config);

            objXmlElement = xmlDoc.CreateElement("OptionsetId");
            objXmlElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("OPTIONSET_ID"));
            objTmpElement.AppendChild(objXmlElement);

            objXmlElement = xmlDoc.CreateElement("StartDate");
            objXmlElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("START_DATE"));
            objTmpElement.AppendChild(objXmlElement);

            objXmlElement = xmlDoc.CreateElement("EndDate");
            objXmlElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("END_DATE"));
            objTmpElement.AppendChild(objXmlElement);

            this.SetEmailNotification(xmlDoc, objTmpElement, ref objXmlElement, objTmpXmlDoc);

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='EmailTaskStatus']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = xmlDoc.CreateElement("rbStatus_TMEmailNotification");
                objXmlElement.InnerText = objTmpArgElement.InnerText.Contains("-ETT") ? objTmpArgElement.InnerText.Remove(0, 4).Trim() : objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objXmlElement);
            }

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='EmailToAddr']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = xmlDoc.CreateElement("LoginUserNameToEmail");
                objXmlElement.InnerText = objTmpArgElement.InnerText.Contains("-EToAdd") ? objTmpArgElement.InnerText.Remove(0, 7).Trim() : objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objXmlElement);
            }

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='JobFilesSend']");
            elem = "chkRemove_JobFiles";
            elemValue = objTmpArgElement.InnerText.Contains("-JFS") ? objTmpArgElement.InnerText.Remove(0, 4).Trim() : objTmpArgElement.InnerText;
            CreateDocument(ref xmlDoc, objTmpElement, objTmpArgElement, elem, elemValue);
            GetDiaryNotification(ref xmlDoc, objTmpElement, ref objTmpArgElement, objTmpXmlDoc, ref elem, ref elemValue);
        }

        private void GetDiaryNotification(ref XmlDocument xmlDoc, XmlElement objTmpElement, ref XmlElement objTmpArgElement, XmlDocument objTmpXmlDoc, ref string elem, ref string elemValue)
        {
            if (objTmpXmlDoc.SelectSingleNode("//DiaryNotificationArgs") != null)
            {
                objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='DiaryNotification']");
                elem = "chkAdd_DiaryNotification";
                elemValue = objTmpArgElement.InnerText.Contains("-ES") ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
                CreateDocument(ref xmlDoc, objTmpElement, objTmpArgElement, elem, elemValue);

                objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='DiaryTaskStatus']");
                elem = "rbStatus_TMDiaryNotification";
                elemValue = objTmpArgElement.InnerText.Contains("-ETT") ? objTmpArgElement.InnerText.Remove(0, 4).Trim() : objTmpArgElement.InnerText;
                CreateDocument(ref xmlDoc, objTmpElement, objTmpArgElement, elem, elemValue);

                objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='DiaryToAddr']");
                elem = "txtDiaryEmailToAddr";
                elemValue = objTmpArgElement.InnerText.Contains("-EToAdd") ? objTmpArgElement.InnerText.Remove(0, 7).Trim() : objTmpArgElement.InnerText;
                CreateDocument(ref xmlDoc, objTmpElement, objTmpArgElement, elem, elemValue);

                objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='SendAutoDiary']");
                elem = "chkAdd_SendDiaryNotification";
                elemValue = objTmpArgElement.InnerText.Contains("-JFS") ? objTmpArgElement.InnerText.Remove(0, 4).Trim() : objTmpArgElement.InnerText;
                CreateDocument(ref xmlDoc, objTmpElement, objTmpArgElement, elem, elemValue);
            }
        }

        private void CreateDocument(ref XmlDocument xmlDoc, XmlElement objTmpElement, XmlElement objTmpArgElement, string element, string elemValue)
        {
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                XmlElement objXmlElement = xmlDoc.CreateElement(element);
                objXmlElement.InnerText = elemValue;
                objTmpElement.AppendChild(objXmlElement);
            }
        }

        private void SetEmailNotification(XmlDocument objXmlDoc, XmlElement objTmpElement, ref XmlElement objXmlElement, XmlDocument objTmpXmlDoc)
        {
            XmlElement objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='EmailSend']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = objXmlDoc.CreateElement("chkAdd_EmailNotification");
                objXmlElement.InnerText = objTmpArgElement.InnerText.Contains("-ES") ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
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
            Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
                { "tasktype", taskType }
            };
            string querySQL = "SELECT NAME,DISABLE_DETAILED_STATUS, SYSTEM_MODULE_NAME FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = ~tasktype~";
            using DbReader reader = DbFactory.ExecuteReader(this.ConnectionString, querySQL, dictParams);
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