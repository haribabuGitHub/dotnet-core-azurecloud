
namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.IO;
    using System.Xml;
    using Claims.Common;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Claims.Cache;

    /// <summary>
    /// TaskManager model class.
    /// </summary>
    public partial class TaskManager
    {
        private void EditFinancialHistory(XmlDocument xmlDocument, ScheduleDetails scheduleDetails, XmlDocument objXmlDoc)
        {
            XmlElement objTmpElement = objXmlDoc.CreateElement("Args");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

            XmlElement objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "datasource");
            objArgElement.SetAttribute("key", "datasource");
            objArgElement.InnerText = this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "loginname");
            objArgElement.SetAttribute("key", "loginname");
            objArgElement.InnerText = this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");
            objArgElement.SetAttribute("key", "password");
            objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.SetAttribute("key", "clientid");
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);

            if (xmlDocument.SelectSingleNode("//ZeroBasedFinHistOptionValue").InnerText != "")
            {
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "zerobasedoptionvalue");
                objArgElement.SetAttribute("key", "zerobasedoptionvalue");
                objArgElement.InnerText = xmlDocument.SelectSingleNode("//ZeroBasedFinHistOptionValue").InnerText;
                objTmpElement.AppendChild(objArgElement);
            }

            if (xmlDocument.SelectSingleNode("//UserArguments").InnerText != "")
            {
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "userparameter");
                objArgElement.SetAttribute("key", "userparameter");
                objArgElement.InnerText = xmlDocument.SelectSingleNode("//UserArguments").InnerText;
                objTmpElement.AppendChild(objArgElement);
            }

            if (objXmlDoc.SelectSingleNode("//EmailNotificationArgs") != null)
            {
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//EmailNotificationArgs"));
            }

            if (objXmlDoc.SelectSingleNode("//DiaryNotificationArgs") != null)
            {
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//DiaryNotificationArgs"));
            }

            this.SetDiaryNotificationParameter(scheduleDetails, objXmlDoc);

            this.SetEmailNotificationParameter(scheduleDetails, objXmlDoc);
        }

        private void SetEmailNotificationParameter(ScheduleDetails scheduleDetails, XmlDocument objXmlDoc)
        {
            XmlElement objTmpElement = objXmlDoc.CreateElement("EmailNotificationArgs");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);
            XmlElement objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "EmailSend");
            objArgElement.SetAttribute("key", "EmailSend");
            objArgElement.InnerText = Conversion.ConvertBoolToInt(scheduleDetails.EmailSend, this.clientId).ToString();
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "EmailTaskStatus");
            objArgElement.SetAttribute("key", "EmailTaskStatus");
            objArgElement.InnerText = scheduleDetails.EmailTaskStatus.ToString();
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "EmailToAddr");
            objArgElement.SetAttribute("key", "EmailToAddr");
            objArgElement.InnerText = scheduleDetails.EmailToUser.ToString();
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "JobFilesSend");
            objArgElement.SetAttribute("key", "JobFilesSend");
            objArgElement.InnerText = Conversion.ConvertBoolToInt(scheduleDetails.JobFilesSend, this.clientId).ToString();
            objTmpElement.AppendChild(objArgElement);
        }

        private void SetDiaryNotificationParameter(ScheduleDetails scheduleDetails, XmlDocument objXmlDoc)
        {
            XmlElement objTmpElement = objXmlDoc.CreateElement("DiaryNotificationArgs");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

            string elem = "DiaryNotification";
            string elemValue = Conversion.ConvertBoolToInt(scheduleDetails.DiaryNotification, this.clientId).ToString();
            CreateDocument(objXmlDoc, elem, elemValue, objTmpElement);

            elem = "DiaryTaskStatus";
            elemValue = scheduleDetails.DiaryStatus.ToString();
            CreateDocument(objXmlDoc, elem, elemValue, objTmpElement);

            elem = "DiaryToAddr";
            elemValue = scheduleDetails.SendDiaryTo.ToString();
            CreateDocument(objXmlDoc, elem, elemValue, objTmpElement);

            elem = "SendAutoDiary";
            elemValue = Conversion.ConvertBoolToInt(scheduleDetails.SendAutoDiary, this.clientId).ToString();
            CreateDocument(objXmlDoc, elem, elemValue, objTmpElement);

        }

        private void CreateDocument(XmlDocument objXmlDoc, string element, string elemValue, XmlElement objTmpElement)
        {
            XmlElement objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", element);
            objArgElement.SetAttribute("key", element);
            objArgElement.InnerText = elemValue;
            objTmpElement.AppendChild(objArgElement);
        }

        private void EditHistTrack(XmlDocument xmlDocument, XmlDocument objXmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
            objTmpElement = objXmlDoc.CreateElement("Args");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("key", "datasource");
            objArgElement.InnerText = this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("key", "loginname");
            objArgElement.InnerText = this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");
            objArgElement.SetAttribute("key", "password");
            this.password = RMX_TM_PWD;
            objArgElement.InnerText = RMCryptography.EncryptString(this.password);
            objTmpElement.AppendChild(objArgElement);

            if (xmlDocument.SelectSingleNode("//AdminLogin").InnerText != "")
            {
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "user");
                objArgElement.SetAttribute("role", "admin");
                objArgElement.SetAttribute("key", "adminlogin");
                objArgElement.InnerText = xmlDocument.SelectSingleNode("//AdminLogin").InnerText;
                this.adminUserName = xmlDocument.SelectSingleNode("//AdminLogin").InnerText;
                objTmpElement.AppendChild(objArgElement);
            }

            if (xmlDocument.SelectSingleNode("//AdminPassword").InnerText != "")
            {
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.SetAttribute("role", "admin");
                objArgElement.SetAttribute("key", "adminpassword");
                objArgElement.InnerText = RMCryptography.EncryptString(xmlDocument.SelectSingleNode("//AdminPassword").InnerText);
                this.adminPassword = xmlDocument.SelectSingleNode("//AdminPassword").InnerText;
            }

            objTmpElement.AppendChild(objArgElement);
            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.SetAttribute("key", "clientid");
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "subtasktype");
            objArgElement.SetAttribute("key", "subtasktype");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//SubTaskValue").InnerText;
            objTmpElement.AppendChild(objArgElement);
        }

        private void EditBES(XmlDocument xmlDocument, XmlDocument objXmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
            objTmpElement = objXmlDoc.CreateElement("Args");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("key", "datasource");
            objArgElement.InnerText = this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("key", "loginname");
            objArgElement.InnerText = this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");
            objArgElement.SetAttribute("key", "password");
            this.password = RMX_TM_PWD;
            objArgElement.InnerText = RMCryptography.EncryptString(this.password);
            objTmpElement.AppendChild(objArgElement);

            if (xmlDocument.SelectSingleNode("//AdminLogin").InnerText != "")
            {
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "user");
                objArgElement.SetAttribute("role", "admin");
                objArgElement.SetAttribute("key", "adminlogin");
                objArgElement.InnerText = xmlDocument.SelectSingleNode("//AdminLogin").InnerText;
                this.adminUserName = xmlDocument.SelectSingleNode("//AdminLogin").InnerText;
                objTmpElement.AppendChild(objArgElement);
            }

            if (xmlDocument.SelectSingleNode("//AdminPassword").InnerText != "")
            {
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.SetAttribute("role", "admin");
                objArgElement.SetAttribute("key", "adminpassword");
                objArgElement.InnerText = RMCryptography.EncryptString(xmlDocument.SelectSingleNode("//AdminPassword").InnerText);
                this.adminPassword = xmlDocument.SelectSingleNode("//AdminPassword").InnerText;
            }

            objTmpElement.AppendChild(objArgElement);
            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.SetAttribute("key", "clientid");
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);
            bool bFirstTimeExecuteAfterUpgrade = xmlDocument.SelectSingleNode("//chkFirstTimeExecuteAfterUpgrade") != null && Conversion.ConvertStrToBool(xmlDocument.SelectSingleNode("//chkFirstTimeExecuteAfterUpgrade").InnerText);
            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "AfterUpgrade");
            objArgElement.SetAttribute("key", "fullupgrade");
            objArgElement.InnerText = Conversion.ConvertBoolToInt(bFirstTimeExecuteAfterUpgrade, this.clientId).ToString();
            objTmpElement.AppendChild(objArgElement);
        }

        private ScheduleDetails EditFAS(XmlDocument xmlDocument, ScheduleDetails scheduleDetails, XmlDocument objXmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
            objTmpElement = objXmlDoc.CreateElement("Args");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-ds" + this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-ru" + this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-ci" + Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");
            this.password = "-rp" + RMX_TM_PWD;
            objArgElement.InnerText = RMCryptography.EncryptString(this.password);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "ClaimTypeCode");

            if (xmlDocument.SelectSingleNode("//control[@name='txtRelatedCTypeComponents']") != null)
            {
                objArgElement.InnerText = "-ny" + xmlDocument.SelectSingleNode("//control[@name='txtRelatedCTypeComponents']").InnerText;
            }

            objTmpElement.AppendChild(objArgElement);
            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "ClaimStatusCode");
            if (xmlDocument.SelectSingleNode("//control[@name='txtRelatedComponents']") != null)
            {
                objArgElement.InnerText = "-ns" + xmlDocument.SelectSingleNode("//control[@name='txtRelatedComponents']").InnerText;
            }

            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "FASFromDate");
            objArgElement.InnerText = "-nf" + Conversion.GetDate(Conversion.GetDateInServerFormat(xmlDocument.SelectSingleNode("//FASFromDate").InnerText, this.languageCode, this.clientId, this.configKeys, this.connectionStrings));
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "FASToDate");
            objArgElement.InnerText = "-nt" + Conversion.GetDate(Conversion.GetDateInServerFormat(xmlDocument.SelectSingleNode("//FASToDate").InnerText, this.languageCode, this.clientId, this.configKeys, this.connectionStrings));
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "UFromDate");
            objArgElement.InnerText = "-nm" + Conversion.GetDate(Conversion.GetDateInServerFormat(xmlDocument.SelectSingleNode("//UFromDate").InnerText, this.languageCode, this.clientId, this.configKeys, this.connectionStrings));
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "UToDate");
            objArgElement.InnerText = "-nn" + Conversion.GetDate(Conversion.GetDateInServerFormat(xmlDocument.SelectSingleNode("//UToDate").InnerText, this.languageCode, this.clientId, this.configKeys, this.connectionStrings));
            objTmpElement.AppendChild(objArgElement);
            return scheduleDetails;
        }

        private void EditPrintBatchEOB(XmlDocument xmlDocument, XmlDocument objXmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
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
            objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//IsFroiBatch").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//IsAcordBatch").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);
        }

        private ScheduleDetails EditPrintBatchEOB(XmlDocument xmlDocument, ScheduleDetails scheduleDetails, XmlDocument objXmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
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
            objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "ProcessManualcheckFlag");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//ProcessManualcheckFlag").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "ExcludeClaimStatuses");
            objArgElement.InnerText = "\"" + xmlDocument.SelectSingleNode("//ExcludeClaimStatuses").Attributes["codeid"].Value + "\"";
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "IgnoreCheckNoforNonZeroPymnts");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//IgnoreCheckNoforNonZeroPymnts").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "IncludeEFTPymnts");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//IncludeEFTPymnts").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "ExcludeClaimTypes");
            objArgElement.InnerText = "\"" + xmlDocument.SelectSingleNode("//ExcludeClaimTypes").Attributes["codeid"].Value + "\"";
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "ExcludeClaimPolicyLOBs");
            objArgElement.InnerText = "\"" + xmlDocument.SelectSingleNode("//ExcludeClaimPolicyLOBs").Attributes["codeid"].Value + "\"";
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);

            string sNoOfDays = "1";
            if (!xmlDocument.SelectSingleNode("//Arguments").InnerText.Equals(string.Empty))
            {
                sNoOfDays = xmlDocument.SelectSingleNode("//Arguments").InnerText.Trim();
            }

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = sNoOfDays;
            objTmpElement.AppendChild(objArgElement);
            return scheduleDetails;
        }

        private ScheduleDetails EditAutoCheckBatch(XmlDocument xmlDocument, ScheduleDetails scheduleDetails, XmlDocument objXmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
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
            objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "AutoCheckBatch");
            objArgElement.InnerText = "-j jobid";
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "IncludeCombinedPyasFlag");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//IncludeCombinedPyasFlag").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "UseAdjusterLimitFlag");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//UseAdjusterLimitFlag").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "IncludeAccounts");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//IncludeAccounts").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "IncludeDistributiontypes");
            objArgElement.InnerText = "\"" + xmlDocument.SelectSingleNode("//IncludeDistributiontypes").Attributes["codeid"].Value + "\"";
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);
            return scheduleDetails;
        }

        private ScheduleDetails EditDownSizeUtility(XmlDocument xmlDocument, ScheduleDetails scheduleDetails, XmlDocument objXmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
            objTmpElement = objXmlDoc.CreateElement("Args");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-ds" + this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-ru" + this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");
            objArgElement.InnerText = RMCryptography.EncryptString(this.password);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-ci" + Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-fp" + xmlDocument.SelectSingleNode("//control[@name='DownsizeFileLocation']").InnerText.Replace(@"\", @"\\");
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-sf" + xmlDocument.SelectSingleNode("//control[@name='SingleFileName']").InnerText;
            objTmpElement.AppendChild(objArgElement);
            return scheduleDetails;
        }

        private ScheduleDetails EditUpsizeUtility(XmlDocument xmlDocument, ScheduleDetails scheduleDetails, XmlDocument objXmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
            objTmpElement = objXmlDoc.CreateElement("Args");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-ds" + this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-ru" + this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");
            objArgElement.InnerText = RMCryptography.EncryptString(this.password);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-ci" + Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-dr" + '"' + xmlDocument.SelectSingleNode("//DriversOption").InnerText + '"';
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-tn" + xmlDocument.SelectSingleNode("//control[@name='TNSService']").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-sr" + xmlDocument.SelectSingleNode("//control[@name='Server']").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-db" + xmlDocument.SelectSingleNode("//control[@name='Database']").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-du" + xmlDocument.SelectSingleNode("//control[@name='UserName']").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-dp" + RMCryptography.EncryptString(xmlDocument.SelectSingleNode("//control[@name='Password']").InnerText);
            objTmpElement.AppendChild(objArgElement);
            return scheduleDetails;
        }

        private ScheduleDetails EditFDFToPDF(XmlDocument xmlDocument, ScheduleDetails scheduleDetails, XmlDocument objXmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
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
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//control[@name='NumberofRecords']").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//control[@name='Duration']").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//DurationorRecords").InnerText;
            objTmpElement.AppendChild(objArgElement);
            return scheduleDetails;
        }

        private ScheduleDetails EditUpdateRecentEvents(XmlDocument xmlDocument, ScheduleDetails scheduleDetails, XmlDocument objXmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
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
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//control[@name='UserId']").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//control[@name='RecordId']").InnerText;
            objTmpElement.AppendChild(objArgElement);
            return scheduleDetails;
        }

        /// mvinodkumars Added for RMA-69185 starts
        /// <summary>
        /// updates the overdue diary options.
        /// </summary>
        /// <param name="xmlDoc">The object XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="objArgElement">The object Arg XML document.</param>
        /// <param name="xmlDocument">The object temporary XML document.</param>
        private void UpdateOverdueDiaryOptions(XmlDocument xmlDocument, XmlDocument xmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
            if (xmlDoc.SelectSingleNode("//Args") != null)
            {
                xmlDoc.DocumentElement.RemoveChild(xmlDoc.SelectSingleNode("//Args"));
            }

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
            objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "OverDueDays");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//OverDueDays").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "CreateSysDiary");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//CreateSysDiary").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "SendEmailNotify");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//SendEmailNotify").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "BothDiaryAndEmail");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//BothDiaryAndEmail").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);
        }

        private ScheduleDetails EditDocToRTF(XmlDocument xmlDocument, ScheduleDetails scheduleDetails, XmlDocument objXmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
            objTmpElement = objXmlDoc.CreateElement("Args");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-ds" + this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-ru" + this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");
            objArgElement.InnerText = RMCryptography.EncryptString(this.password);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-ci" + Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-sl" + '"' + xmlDocument.SelectSingleNode("//Serverlist").InnerText + '"';
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-fs" + xmlDocument.SelectSingleNode("//control[@name='SourceFileLocation']").InnerText.Replace(@"\", @"\\");
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-fd" + xmlDocument.SelectSingleNode("//control[@name='DestFileLocation']").InnerText.Replace(@"\", @"\\");
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-db" + '"' + xmlDocument.SelectSingleNode("//control[@name='DbServer']").InnerText + '"';
            objTmpElement.AppendChild(objArgElement);
            return scheduleDetails;
        }

        private ScheduleDetails EditPrintCheckBatch(XmlDocument xmlDocument, ScheduleDetails scheduleDetails, XmlDocument objXmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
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
            objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "print");
            objArgElement.InnerText = "-j jobid";
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);

            if (xmlDocument.SelectSingleNode("//UserArguments").InnerText != "")
            {
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "user");
                objArgElement.InnerXml = xmlDocument.SelectSingleNode("//UserArguments").InnerXml;
                objTmpElement.AppendChild(objArgElement);
            }

            return scheduleDetails;
        }

        /// <summary>
        /// Creates the import package.
        /// </summary>
        /// <param name="xmlDocument">The p object XML document.</param>
        /// <param name="scheduleDetails">The object schedule.</param>
        /// <param name="objXmlDoc">The object XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="objArgElement">The object argument element.</param>
        /// <returns></returns>
        private ScheduleDetails EditImportPackage(XmlDocument xmlDocument, ScheduleDetails scheduleDetails, XmlDocument objXmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
            objTmpElement = objXmlDoc.CreateElement("Args");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            using (LocalCache objCache = new LocalCache(this.dataBaseConnstring, this.clientId, this.configKeys, this.connectionStrings))
            {
                objArgElement.InnerText = "-a" + objCache.GetShortCode(Conversion.ConvertStrToInteger(xmlDocument.SelectSingleNode("//ImportPackage/FuncType").Attributes["codeid"].Value));
            }

            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-b" + this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "FuncType");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//ImportPackage/FuncType").Attributes["codeid"].Value;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "FileName");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//ImportPackage/FileName").InnerText.Trim();
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-c" + this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-d" + xmlDocument.SelectSingleNode("//ImportPackage/FileName").InnerText.Trim();
            objTmpElement.AppendChild(objArgElement);

            byte[] bytes = Convert.FromBase64String(xmlDocument.SelectSingleNode("//ImportPackage/Base64Content").InnerText);
            RMConfigurator objRMConfigurator = new RMConfigurator(this.configKeys);
            if (File.Exists(objRMConfigurator.TempPath + "\\packageimport\\" + xmlDocument.SelectSingleNode("//ImportPackage/FileName").InnerText))
            {
                File.Delete(objRMConfigurator.TempPath + "\\packageimport\\" + xmlDocument.SelectSingleNode("//ImportPackage/FileName").InnerText);
            }

            File.WriteAllBytes(objRMConfigurator.TempPath + "\\packageimport\\" + xmlDocument.SelectSingleNode("//ImportPackage/FileName").InnerText, bytes);

            int iRowId = CommonFunctions.InsertFileIntoDB(xmlDocument.SelectSingleNode("//ImportPackage/FileName").InnerText.Trim(), objRMConfigurator.TempPath + "\\packageimport\\" + xmlDocument.SelectSingleNode("//ImportPackage/FileName").InnerText.Trim(), this.dataBaseConnstring, this.clientId);

            if (File.Exists(objRMConfigurator.TempPath + "\\packageimport\\" + xmlDocument.SelectSingleNode("//ImportPackage/FileName").InnerText))
            {
                File.Delete(objRMConfigurator.TempPath + "\\packageimport\\" + xmlDocument.SelectSingleNode("//ImportPackage/FileName").InnerText);
            }

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-e" + iRowId;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-f" + this.clientId;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "print");
            objArgElement.InnerText = "-j jobid";
            objTmpElement.AppendChild(objArgElement);
            return scheduleDetails;
        }

        /// <summary>
        /// Schedules the import tool task.
        /// </summary>
        /// <param name="xmlDocument">The object XML document.</param>
        /// <param name="ArgsElement">The ArgsElement.</param>        
        private void ScheduleImportToolTask(XmlDocument xmlDocument, XmlElement ArgsElement)
        {
            SysSettings objSettings = new SysSettings(this.dataBaseConnstring, this.clientId, this.configKeys, this.connectionStrings);

            XmlElement objNestedArgElement = xmlDocument.CreateElement("arg");
            objNestedArgElement.SetAttribute("key", "silentmode");
            objNestedArgElement.InnerText = "false";
            ArgsElement.AppendChild(objNestedArgElement);

            objNestedArgElement = xmlDocument.CreateElement("arg");
            objNestedArgElement.SetAttribute("key", "dsn");
            objNestedArgElement.InnerText = this.dataSourceName;
            ArgsElement.AppendChild(objNestedArgElement);

            objNestedArgElement = xmlDocument.CreateElement("arg");
            objNestedArgElement.SetAttribute("key", "username");
            objNestedArgElement.InnerText = this.loginName;
            ArgsElement.AppendChild(objNestedArgElement);

            objNestedArgElement = xmlDocument.CreateElement("arg");
            objNestedArgElement.SetAttribute("key", "password");
            objNestedArgElement.InnerText = this.password;
            ArgsElement.AppendChild(objNestedArgElement);

            objNestedArgElement = xmlDocument.CreateElement("arg");
            objNestedArgElement.SetAttribute("key", "fc");
            string sTemp;
            if (objSettings.ImportToolFileLocSelection.Equals("SFTP", StringComparison.InvariantCultureIgnoreCase))
            {
                sTemp = objSettings.ImportToolServer + "--" + objSettings.ImportToolUserId + "--" + objSettings.ImportToolPassword + "--" + objSettings.ImportToolFolder;
            }
            else if (objSettings.ImportToolFileLocSelection.Equals("S3AWS", StringComparison.InvariantCultureIgnoreCase))
            {
                sTemp = objSettings.ImportExtractToolAccesKey + "--" + objSettings.ImportExtractToolBucketName + "--" + objSettings.ImportExtractToolFilepath + "--" + objSettings.ImportExtractToolRegion + "--" + objSettings.ImportExtractToolSecretKey;
            }
            else
            {
                sTemp = objSettings.ImportToolSharedLocation;
            }

            objNestedArgElement.InnerText = sTemp;
            ArgsElement.AppendChild(objNestedArgElement);

            objNestedArgElement = xmlDocument.CreateElement("arg");
            objNestedArgElement.SetAttribute("key", "fl");
            objNestedArgElement.InnerText = objSettings.ImportToolFileLocSelection;
            ArgsElement.AppendChild(objNestedArgElement);

            //sbose34 added stagingdbtype for import tool
            objNestedArgElement = xmlDocument.CreateElement("arg");
            objNestedArgElement.SetAttribute("key", "databasetype");
            objNestedArgElement.InnerText = objSettings.ImportToolDbTypeSelection;
            ArgsElement.AppendChild(objNestedArgElement);

            objNestedArgElement = xmlDocument.CreateElement("arg");
            objNestedArgElement.SetAttribute("key", "stagingconstring");
            objNestedArgElement.InnerText = objSettings.ImportToolStagingConnectionStr;
            ArgsElement.AppendChild(objNestedArgElement);

            objNestedArgElement = xmlDocument.CreateElement("arg");
            objNestedArgElement.SetAttribute("key", "stagingdatabasename");
            objNestedArgElement.InnerText = objSettings.ImportToolStagingDatabase;
            ArgsElement.AppendChild(objNestedArgElement);
        }

        /// <summary>
        /// Updates the Process Executive Summary option.
        /// </summary>
        /// <param name="xmlDocument">The object XML document.</param>
        private void UpdateExecSummOption(XmlDocument xmlDocument)
        {
            if (!object.ReferenceEquals(xmlDocument.SelectSingleNode("//Args"), null))
            {
                xmlDocument.DocumentElement.RemoveChild(xmlDocument.SelectSingleNode("//Args"));
            }

            this.CreateExecSummOption(xmlDocument);
        }
        /// <summary>
        /// SetMosuleSubMoule.
        /// </summary>
        /// <param name="xmlConfig">xmlConfig.</param>
        /// <param name="inXML">inXML.</param>
        /// <param name="ArgsElement">ArgsElement.</param>
        private void SetMosuleSubMoule(XmlDocument xmlConfig, XmlDocument inXML, XmlElement ArgsElement)
        {
            string smodule = string.Empty;
            string sSubmodule = string.Empty;
            bool bCustomExtract = false;
            if (ArgsElement.SelectSingleNode("arg[@key='module']") != null && ArgsElement.SelectSingleNode("arg[@key='module']").Attributes["value"].Value.Contains("-"))
            {

                bCustomExtract = true;
                smodule = ArgsElement.SelectSingleNode("arg[@key='module']").Attributes["value"].Value.Split("-")[0];
                sSubmodule = ArgsElement.SelectSingleNode("arg[@key='module']").Attributes["value"].Value.Split("-")[1];

            }
            if (ArgsElement.SelectSingleNode("arg[@key='module']") is XmlElement moduleNode)
            {
                moduleNode.InnerText = bCustomExtract ? smodule : moduleNode.Attributes["value"].Value;
            }
            else
            {
                XmlElement objNestedArgElement = xmlConfig.CreateElement("arg");
                objNestedArgElement.SetAttribute("key", "module");
                objNestedArgElement.InnerText = inXML.SelectSingleNode("//SystemModuleName").InnerText;
                ArgsElement.AppendChild(objNestedArgElement);

            }
            this.SetSubModule(xmlConfig, inXML, ArgsElement, bCustomExtract, sSubmodule);
          
        }

        /// <summary>
        /// SetSubModule.
        /// </summary>
        /// <param name="xmlConfig">xmlConfig.</param>
        /// <param name="inXML">inXML.</param>
        /// <param name="ArgsElement">ArgsElement.</param>
        /// <param name="bCustomExtract">bCustomExtract.</param>
        /// <param name="sSubmodule">sSubmodule.</param>
        private void SetSubModule(XmlDocument xmlConfig, XmlDocument inXML, XmlElement ArgsElement, bool bCustomExtract, string sSubmodule)
        {
            if (ArgsElement.SelectSingleNode("arg[@key='submodule']") is XmlElement submoduleNode)
            {
                submoduleNode.InnerText = bCustomExtract ? sSubmodule : submoduleNode.Attributes["value"].Value;

            }
            else
            {
                XmlElement objNestedArgElement = xmlConfig.CreateElement("arg");
                objNestedArgElement.SetAttribute("key", "submodule");
                XmlNode subModuleNode = inXML.SelectSingleNode("//SubModule");
                if (subModuleNode == null)
                {
                    objNestedArgElement.InnerText = bCustomExtract ? sSubmodule : string.Empty;

                }
                else
                {
                    objNestedArgElement.InnerText = inXML.SelectSingleNode("//SubModule").InnerText;
                }
                ArgsElement.AppendChild(objNestedArgElement);
            }
        }
        /// <summary>
        /// ScheduleExtractToolTask.
        /// </summary>
        /// <param name="xmlConfig">objXmlDoc.</param>
        /// <param name="inXML">inXML.</param>
        public void ScheduleExtractToolTask(XmlDocument xmlConfig, XmlDocument inXML, XmlElement ArgsElement)
        {
            string sTemp;
    
            SysSettings objSettings = new SysSettings(this.dataBaseConnstring, this.clientId, this.configKeys, this.connectionStrings);
            if (xmlConfig.SelectSingleNode("//Path") != null)
            {
                xmlConfig.SelectSingleNode("//Path").InnerText = "ExtractTool.exe";
            }

            //silenmt mode
            XmlElement objNestedArgElement = xmlConfig.CreateElement("arg");
            objNestedArgElement.SetAttribute("key", "silentmode");
            objNestedArgElement.InnerText = "false";
            ArgsElement.AppendChild(objNestedArgElement);

            //login name
            objNestedArgElement = xmlConfig.CreateElement("arg");
            objNestedArgElement.SetAttribute("key", "username");
            objNestedArgElement.InnerText = this.loginName;
            ArgsElement.AppendChild(objNestedArgElement);

            //password
            if (ArgsElement.SelectSingleNode("arg[@key='password']") is XmlElement passwordNode)
            {
                passwordNode.InnerText = this.password;
            }
            else
            {
                objNestedArgElement = xmlConfig.CreateElement("arg");
                objNestedArgElement.SetAttribute("key", "password");
                objNestedArgElement.InnerText = this.password;
                ArgsElement.AppendChild(objNestedArgElement);
            }
            this.SetMosuleSubMoule(xmlConfig,  inXML, ArgsElement);
            if (ArgsElement.SelectSingleNode("arg[@key='optionsetid']") is XmlElement optionsetidNode)
            {
                optionsetidNode.InnerText = inXML.SelectSingleNode("//OptionsetId").InnerText;

            }
            else
            {
                objNestedArgElement = xmlConfig.CreateElement("arg");
                objNestedArgElement.SetAttribute("key", "optionsetid");
                objNestedArgElement.InnerText = inXML.SelectSingleNode("//OptionsetId").InnerText;
                ArgsElement.AppendChild(objNestedArgElement);
            }

            //dsn name
            objNestedArgElement = xmlConfig.CreateElement("arg");
            objNestedArgElement.SetAttribute("key", "dsn");
            objNestedArgElement.InnerText = this.dataSourceName;
            ArgsElement.AppendChild(objNestedArgElement);


            //import tool remote file config info
            objNestedArgElement = xmlConfig.CreateElement("arg");
            objNestedArgElement.SetAttribute("key", "fc");
            if (objSettings.ImportToolFileLocSelection.Equals("SFTP", StringComparison.InvariantCultureIgnoreCase))
            {
                sTemp = objSettings.ImportToolServer + "--" + objSettings.ImportToolUserId + "--" + objSettings.ImportToolPassword + "--" + objSettings.ImportToolFolder;
            }
            else if (objSettings.ImportToolFileLocSelection.Equals("S3AWS", StringComparison.InvariantCultureIgnoreCase))
            {
                sTemp = objSettings.ImportExtractToolAccesKey + "--" + objSettings.ImportExtractToolBucketName + "--" + objSettings.ImportExtractToolFilepath + "--" + objSettings.ImportExtractToolRegion + "--" + objSettings.ImportExtractToolSecretKey;
            }
            else
            {
                sTemp = objSettings.ImportToolSharedLocation;
            }
            objNestedArgElement.InnerText = sTemp.Replace(" ", "#^#replacespace#^#");
            ArgsElement.AppendChild(objNestedArgElement);

            //Extract tool file loc section
            objNestedArgElement = xmlConfig.CreateElement("arg");
            objNestedArgElement.SetAttribute("key", "fl");
            objNestedArgElement.InnerText = objSettings.ImportToolFileLocSelection;
            ArgsElement.AppendChild(objNestedArgElement);

            //task id
            objNestedArgElement = xmlConfig.CreateElement("arg");
            objNestedArgElement.SetAttribute("key", "taskid");
            objNestedArgElement.InnerText = inXML.SelectSingleNode("//TaskType").InnerText;
            ArgsElement.AppendChild(objNestedArgElement);

            //subtask id
            objNestedArgElement = xmlConfig.CreateElement("arg");
            objNestedArgElement.SetAttribute("key", "subtaskid");
            objNestedArgElement.InnerText = inXML.SelectSingleNode("//SubTaskId").InnerText;
            ArgsElement.AppendChild(objNestedArgElement);

            //userid
            objNestedArgElement = xmlConfig.CreateElement("arg");
            objNestedArgElement.SetAttribute("key", "userid");
            objNestedArgElement.InnerText = this.userId.ToString();
            ArgsElement.AppendChild(objNestedArgElement);

        }
        /// <summary>
        /// ScheduleIvansToolTask
        /// </summary>
        /// <param name="xmlConfig">objXmlDoc.</param>
        /// <param name="inXML">inXML.</param>
        public void ScheduleIvansToolTask(XmlDocument xmlConfig, XmlDocument inXML, XmlElement ArgsElement)
        {
                       
            if (xmlConfig.SelectSingleNode("//Path") != null)
            {
                xmlConfig.SelectSingleNode("//Path").InnerText = "Ivans.exe";
            }
            
            XmlElement objNestedArgElement;

            //login name
            objNestedArgElement = xmlConfig.CreateElement("arg");
            objNestedArgElement.SetAttribute("key", "username");
            objNestedArgElement.InnerText = this.loginName;
            ArgsElement.AppendChild(objNestedArgElement);

            //dsn name
            objNestedArgElement = xmlConfig.CreateElement("arg");
            objNestedArgElement.SetAttribute("key", "dsn");
            objNestedArgElement.InnerText = this.dataSourceName;
            ArgsElement.AppendChild(objNestedArgElement);
        }
    }
}