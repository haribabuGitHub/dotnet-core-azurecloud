namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;

    /// <summary>
    /// TaskManager class.
    /// </summary>
    public partial class TaskManager
    {
        /// <summary>
        /// adminPassword.
        /// </summary>
        internal string adminPassword = string.Empty;

        /// <summary>
        /// Schedules the elastic search task.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        /// <param name="inXML">The in XML.</param>
        private void ScheduleElasticSearchTask(XmlDocument xmlDocument, XmlDocument inXML)
        {
            string username = string.Empty;
            SysSettings objSettings = new SysSettings(this.dataBaseConnstring, this.clientId, this.configKeys, this.connectionStrings);

            XmlElement objTmpElement = xmlDocument.CreateElement("Args");
            xmlDocument.DocumentElement.AppendChild(objTmpElement);
            XmlElement objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = "-ds" + this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = "-ru" + this.loginName;
            objTmpElement.AppendChild(objArgElement);

            //Add by kuladeep for Cloud-Start
            objArgElement = xmlDocument.CreateElement("arg");
            string sClientId = this.clientId > 0 ? RMCryptography.EncryptString(Convert.ToString(this.clientId)) : Convert.ToString(this.clientId);
            objArgElement.InnerText = "-ci" + sClientId;
            objTmpElement.AppendChild(objArgElement);
            //Add by kuladeep for Cloud-End

            // Re-index limit
            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = "-rl" + objSettings.ElasticSearchFileReIndexLimit;
            objTmpElement.AppendChild(objArgElement);

            //https username
            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = "-eu" + objSettings.ElasticSearchUser;
            objTmpElement.AppendChild(objArgElement);

            //https password
            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = "-ep" + objSettings.ElasticSearchPWD;
            objTmpElement.AppendChild(objArgElement);

            //elastic search url
            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = "-el" + objSettings.ElasticSearchURL;
            objTmpElement.AppendChild(objArgElement);

            //elastic search API url
            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = "-ep" + objSettings.ElasticSearchAPI;
            objTmpElement.AppendChild(objArgElement);

            //elastic search index name
            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = "-ei" + objSettings.ElasticIndexName;
            objTmpElement.AppendChild(objArgElement);

            if (inXML.SelectSingleNode("//AdminPassword") != null)
            {
                string updatedPassword = inXML.SelectSingleNode("//AdminPassword").InnerText;
                this.adminPassword = updatedPassword;
            }

            if (inXML.SelectSingleNode("//AdminLogin") != null)
            {
                username = inXML.SelectSingleNode("//AdminLogin").InnerText;
                this.adminUserName = username;
            }

            if (string.IsNullOrEmpty(username))
            {
                username = this.loginName;
            }

            UserLogin userlogin = new UserLogin(username, this.dataSourceName, this.clientId, this.configKeys, this.connectionStrings);

            if (userlogin.UserId == 0)
            {
                throw new RMAppException(string.Format(Globalization.GetString("Riskmaster.Application.RMUtilities.TaskManager.Authentication.Error", this.clientId), "Elastic Search"));
            }

            if (userlogin.BESGroupId > 0)
            {
                int igroupid = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(userlogin.objRiskmasterDatabase.ConnectionString, "SELECT GROUP_ID FROM  ORG_SECURITY  WHERE GROUP_ENTITIES='<ALL>'"), this.clientId);

                if (igroupid != userlogin.BESGroupId)
                {
                    throw new RMAppException(string.Format(Globalization.GetString("Riskmaster.Application.RMUtilities.TaskManager.IsloginAdmin.Error", this.clientId), "Elastic Search"));
                }
            }

            // Filesize
            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = "-ef" + objSettings.ElasticSearchFileSize;
            objTmpElement.AppendChild(objArgElement);

            // Allow OCR
            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = "-eo" + objSettings.ElasticSearchAllowOCR;
            objTmpElement.AppendChild(objArgElement);

            // Tika Non-OCR
            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = "-en" + objSettings.ElasticSearchTikaNonOCRUrl;
            objTmpElement.AppendChild(objArgElement);

            // Tika OCR
            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = "-ec" + objSettings.ElasticSearchTikaOCRUrl;
            objTmpElement.AppendChild(objArgElement);

            //jobid
            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", "AutoMerge");
            objArgElement.InnerText = "-j jobid";
            objTmpElement.AppendChild(objArgElement);

            //temp path
            objArgElement = xmlDocument.CreateElement("arg");
            RMConfigurator objRMConfigurator = new RMConfigurator(this.configKeys);
            string sTempPath = objRMConfigurator.TempPath.Replace(" ", "#^#replacespace#^#");
            objArgElement.InnerText = sTempPath + "\\DocumentSearch";
            objTmpElement.AppendChild(objArgElement);

            //login password
            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = "-rp" + this.password;
            objTmpElement.AppendChild(objArgElement);

            //audience
            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = "-aurmAUXTools";
            objTmpElement.AppendChild(objArgElement);

            // File Update Limit
            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = "-fl" + objSettings.ElasticSearchFileUpdateLimit;
            objTmpElement.AppendChild(objArgElement);

            // Sync From Date
            objArgElement = xmlDocument.CreateElement("arg");
            string sDate = inXML.SelectSingleNode("//ElasticSearchFromDate") is null ? string.Empty : inXML.SelectSingleNode("//ElasticSearchFromDate").InnerText;
            if (!string.IsNullOrEmpty(sDate))
            {
                //// TO-DO
                ////sDate = Conversion.GetDBDateFromUIDate(sDate, this.languageCode, this.clientId, this.configKeys, this.connectionStrings);
            }

            objArgElement.InnerText = "-fd" + sDate;
            objTmpElement.AppendChild(objArgElement);
        }

        /// <summary>
        /// Loads the WcRecalc options.
        /// </summary>
        /// <param name="xmlDocument">The object XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="objTmpXmlDoc">The object temporary XML document.</param>
        private void LoadWcRecalcOptions(XmlDocument xmlDocument, XmlElement objTmpElement, XmlDocument objTmpXmlDoc)
        {
            XmlElement objTmp;
            XmlElement objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='WorkWeekProcessWithNoReturnDate']");
            this.SetWCRecalXmlNode(xmlDocument, objTmpElement, objTmpArgElement, "WorkWeekProcessWithNoReturnDate", "-wn");
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='RestrictionProcessWithNoReturnDate']");
            this.SetWCRecalXmlNode(xmlDocument, objTmpElement, objTmpArgElement, "RestrictionProcessWithNoReturnDate", "-rn");
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='JurisdictionProcess']");
            this.SetWCRecalXmlNode(xmlDocument, objTmpElement, objTmpArgElement, "JurisdictionProcess", "-jp");
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='JurisdictionProcessWithNoReturnDate']");
            this.SetWCRecalXmlNode(xmlDocument, objTmpElement, objTmpArgElement, "JurisdictionProcessWithNoReturnDate", "-jn");
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='EventDateFilter']");
            if (objTmpArgElement != null && !string.IsNullOrEmpty(objTmpArgElement.InnerXml))
            {
                objTmp = xmlDocument.CreateElement("EventDateFilter");
                SetXmlData(objTmpArgElement, objTmp, "-ef");
                objTmpElement.AppendChild(objTmp);
            }

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ToDateFilter']");
            if (objTmpArgElement != null && !string.IsNullOrEmpty(objTmpArgElement.InnerXml))
            {
                objTmp = xmlDocument.CreateElement("ToDateFilter");
                SetXmlData(objTmpArgElement, objTmp, "-tf");
                objTmpElement.AppendChild(objTmp);
            }
        }

        private void SetWCRecalXmlNode(XmlDocument xmlDocument, XmlElement objTmpElement, XmlElement objTmpArgElement, string elementName, string nodeText)
        {
            if (objTmpArgElement != null && !string.IsNullOrEmpty(objTmpArgElement.InnerXml))
            {
                XmlElement objTmp = xmlDocument.CreateElement(elementName);
                objTmp.InnerXml = objTmpArgElement.InnerText.Contains(nodeText) ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objTmp);
            }
        }

        private void SetXmlData(XmlElement objTmpArgElement, XmlElement objTmp, string nodeName)
        {
            if (objTmp.InnerXml.Contains("/"))
            {
                objTmp.InnerXml = objTmpArgElement.InnerText.Contains(nodeName) ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
            }
            else
            {
                objTmp.InnerXml = objTmpArgElement.InnerText.Contains(nodeName) ? Conversion.GetUIDate(objTmpArgElement.InnerText.Remove(0, 3).Trim(), this.languageCode, this.clientId, this.configKeys, this.connectionStrings) : Conversion.GetUIDate(objTmpArgElement.InnerText, this.languageCode, this.clientId, this.configKeys, this.connectionStrings);
            }
        }

        /// <summary>
        /// This function takes argument from in XML and generate XML for Save.
        /// </summary>
        /// <param name="xmlDoc"></param>
        /// <param name="xmlDocument"></param>
        /// <param name="objTmpElement"></param>
        /// <param name="objArgElement"></param>
        private void SettingsForSaveCurrencyExchangeInterface(XmlDocument xmlDoc, XmlDocument xmlDocument, ref XmlElement objTmpElement, ref XmlElement objArgElement)
        {
            string sDefaultPort = "21";

            if (xmlDocument.SelectSingleNode("//Args") != null)
            {
                xmlDocument.DocumentElement.RemoveChild(xmlDocument.SelectSingleNode("//Args"));
            }

            objTmpElement = xmlDocument.CreateElement("Args");
            xmlDocument.DocumentElement.AppendChild(objTmpElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = "-ds" + this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = "-ru" + this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");
            this.password = "-rp" + RMX_TM_PWD;
            objArgElement.InnerText = RMCryptography.EncryptString(this.password);
            objTmpElement.AppendChild(objArgElement);

            //For Cloud-Start
            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = "-ci" + Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);
            //For Cloud-End

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", "currencyexchange");
            objArgElement.InnerText = "-j jobid";
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", "filesource");
            string sFileSource = "";
            if (xmlDoc.SelectSingleNode("//FileSource") != null)
            {
                sFileSource = xmlDoc.SelectSingleNode("//FileSource").InnerText;
                objArgElement.InnerText = sFileSource;
            }

            objTmpElement.AppendChild(objArgElement);

            //New argument for file path and File name
            if (sFileSource == "1")
            {
                objArgElement = xmlDocument.CreateElement("arg");
                objArgElement.SetAttribute("type", "filepath");
                if (xmlDoc.SelectSingleNode("//FilePath") != null)
                {
                    objArgElement.InnerText = "\"" + xmlDoc.SelectSingleNode("//FilePath").InnerText + "\"";
                }

                objTmpElement.AppendChild(objArgElement);

                objArgElement = xmlDocument.CreateElement("arg");
                objArgElement.SetAttribute("type", "filename");
                if (xmlDoc.SelectSingleNode("//FileName") != null)
                {
                    objArgElement.InnerText = "\"" + xmlDoc.SelectSingleNode("//FileName").InnerText + "\"";
                }

                objTmpElement.AppendChild(objArgElement);
            }

            //New argument for FTP Server Name, Port, uname and pass
            if (sFileSource == "2")
            {
                objArgElement = SetFTPData(xmlDoc, xmlDocument, objTmpElement, sDefaultPort);
            }

        }

        private static XmlElement SetFTPData(XmlDocument xmlDoc, XmlDocument xmlDocument, XmlElement objTmpElement, string sDefaultPort)
        {
            XmlElement objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", "ftpservername");
            if (xmlDoc.SelectSingleNode("//FTPServerName") != null)
            {
                objArgElement.InnerText = xmlDoc.SelectSingleNode("//FTPServerName").InnerText;
            }

            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", "ftpserverport");

            if (xmlDoc.SelectSingleNode("//FTPPort") != null)
            {
                objArgElement.InnerText = string.IsNullOrEmpty(xmlDoc.SelectSingleNode("//FTPPort").InnerText) ? sDefaultPort : xmlDoc.SelectSingleNode("//FTPPort").InnerText;
            }
            else
            {
                objArgElement.InnerText = sDefaultPort;
            }

            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", "ftpserverusername");
            if (xmlDoc.SelectSingleNode("//FTPUserName") != null)
            {
                objArgElement.InnerText = xmlDoc.SelectSingleNode("//FTPUserName").InnerText;
            }

            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", "ftpserverpassword");
            if (xmlDoc.SelectSingleNode("//FTPPassword") != null)
            {
                objArgElement.InnerText = RMCryptography.EncryptString(xmlDoc.SelectSingleNode("//FTPPassword").InnerText);
            }

            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", "ftpfilepath");
            if (xmlDoc.SelectSingleNode("//FTPFilePath") != null)
            {
                objArgElement.InnerText = "\"" + xmlDoc.SelectSingleNode("//FTPFilePath").InnerText + "\"";
            }

            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", "ftpfilename");
            if (xmlDoc.SelectSingleNode("//FTPFileName") != null)
            {
                objArgElement.InnerText = "\"" + xmlDoc.SelectSingleNode("//FTPFileName").InnerText + "\"";
            }

            objTmpElement.AppendChild(objArgElement);
            return objArgElement;
        }

        /// <summary>
        /// This function takes argument from in XML and generate XML for to show on UI.
        /// </summary>
        /// <param name="xmlDocument"></param>
        /// <param name="objTmpElement"></param>
        /// <param name="objTmp"></param>
        /// <param name="objTmpXmlDoc"></param>
        /// <returns></returns>
        private void SettingsForEditCurrencyExchangeInterface(XmlDocument xmlDocument, XmlElement objTmpElement, XmlDocument objTmpXmlDoc)
        {
            XmlNodeList objXmlNodeList = objTmpXmlDoc.SelectNodes("//arg");
            XmlElement objTmp;
            if (objXmlNodeList != null)
            {
                foreach (XmlNode objXmlNode in objXmlNodeList)
                {
                    if (objXmlNode.Attributes["type"] != null)
                    {
                        switch (objXmlNode.Attributes["type"].Value.ToString())
                        {
                            case "filesource":
                                objTmp = xmlDocument.CreateElement("FileSource");
                                objTmp.InnerText = objXmlNode.InnerText;
                                objTmpElement.AppendChild(objTmp);
                                break;
                            case "filepath":
                                objTmp = xmlDocument.CreateElement("FilePath");
                                objTmp.InnerText = objXmlNode.InnerText;
                                objTmpElement.AppendChild(objTmp);
                                break;
                            case "filename":
                                objTmp = xmlDocument.CreateElement("FileName");
                                objTmp.InnerText = objXmlNode.InnerText;
                                objTmpElement.AppendChild(objTmp);
                                break;
                            //For FTP
                            case "ftpservername":
                                objTmp = xmlDocument.CreateElement("FTPServerName");
                                objTmp.InnerText = objXmlNode.InnerText;
                                objTmpElement.AppendChild(objTmp);
                                break;
                            case "ftpserverport":
                                objTmp = xmlDocument.CreateElement("FTPPort");
                                objTmp.InnerText = objXmlNode.InnerText;
                                objTmpElement.AppendChild(objTmp);
                                break;
                            case "ftpserverusername":
                                objTmp = xmlDocument.CreateElement("FTPUserName");
                                objTmp.InnerText = objXmlNode.InnerText;
                                objTmpElement.AppendChild(objTmp);
                                break;
                            case "ftpserverpassword":
                                objTmp = xmlDocument.CreateElement("FTPPassword");
                                if (!string.IsNullOrEmpty(objXmlNode.InnerText))
                                {
                                    objTmp.InnerText = RMCryptography.DecryptString(objXmlNode.InnerText);
                                }
                                objTmpElement.AppendChild(objTmp);
                                break;
                            case "ftpfilepath":
                                objTmp = xmlDocument.CreateElement("FTPFilePath");
                                objTmp.InnerText = objXmlNode.InnerText;
                                objTmpElement.AppendChild(objTmp);
                                break;
                            case "ftpfilename":
                                objTmp = xmlDocument.CreateElement("FTPFileName");
                                objTmp.InnerText = objXmlNode.InnerText;
                                objTmpElement.AppendChild(objTmp);
                                break;
                            default:
                                break;
                        }

                    }
                }
            }

        }

        /// <summary>
        /// Updates the resbal option.
        /// </summary>
        /// <param name="xmlDocument">The object XML document.</param>
        private void UpdateResbalOption(XmlDocument xmlDocument, XmlDocument xmlDoc)
        {
            if (xmlDocument.SelectSingleNode("//Args") is object)
            {
                xmlDocument.DocumentElement.RemoveChild(xmlDocument.SelectSingleNode("//Args"));
            }

            this.CreateReserveBalanceOption(xmlDocument, xmlDoc);
        }

        /// <summary>
        /// Loads the overdue diary options on edit.
        /// </summary>
        /// <param name="xmlDocument">The object XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="objTmpXmlDoc">The object temporary XML document.</param>
        private void LoadOverdueDiaryOptions(XmlDocument xmlDocument, XmlElement objTmpElement, XmlDocument objTmpXmlDoc)
        {
            XmlElement objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='OverDueDays']");
            XmlElement objTmp;
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {
                objTmp = xmlDocument.CreateElement("OverDueDays");
                objTmp.InnerXml = objTmpArgElement.InnerXml;
                objTmpElement.AppendChild(objTmp);
            }

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='CreateSysDiary']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {
                objTmp = xmlDocument.CreateElement("CreateSysDiary");
                objTmp.InnerXml = objTmpArgElement.InnerXml;
                objTmpElement.AppendChild(objTmp);
            }

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='SendEmailNotify']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {
                objTmp = xmlDocument.CreateElement("SendEmailNotify");
                objTmp.InnerXml = objTmpArgElement.InnerXml;
                objTmpElement.AppendChild(objTmp);
            }

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='BothDiaryAndEmail']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {
                objTmp = xmlDocument.CreateElement("BothDiaryAndEmail");
                objTmp.InnerXml = objTmpArgElement.InnerXml;
                objTmpElement.AppendChild(objTmp);
            }
        }

        /// <summary>
        /// Creates the resbal option.
        /// </summary>
        /// <param name="xmlDocument">The object XML document.</param>
        private void CreateReserveBalanceOption(XmlDocument xmlDocument, XmlDocument xmlDoc)
        {
            XmlElement objTmpElement = xmlDocument.CreateElement("Args");
            xmlDocument.DocumentElement.AppendChild(objTmpElement);

            XmlElement objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("key", "datasource");
            objArgElement.InnerText = this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("key", "loginname");
            objArgElement.InnerText = this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");
            objArgElement.SetAttribute("key", "password");
            this.password = RMX_TM_PWD;
            objArgElement.InnerText = RMCryptography.EncryptString(this.password);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", "resbal");
            objArgElement.SetAttribute("key", "resbal");
            objArgElement.InnerText = "-j jobid";
            objTmpElement.AppendChild(objArgElement);

            XmlNode objNode = xmlDoc.SelectSingleNode("//ResbalOption");
            if (objNode != null)
            {
                string resBalOption = objNode.InnerText;
                if (!string.IsNullOrEmpty(resBalOption))
                {
                    objArgElement = xmlDocument.CreateElement("arg");
                    objArgElement.SetAttribute("type", "resbaloption");
                    objArgElement.SetAttribute("key", "resbaloption");
                    objArgElement.InnerText = resBalOption;
                    objTmpElement.AppendChild(objArgElement);

                    switch (resBalOption)
                    {
                        case "1":
                            break;
                        case "2":
                            objNode = xmlDoc.SelectSingleNode("//ResbalClaimNumber");
                            if (objNode != null)
                            {
                                objArgElement = xmlDocument.CreateElement("arg");
                                objArgElement.SetAttribute("type", "claimnumber");
                                objArgElement.SetAttribute("key", "claimnumber");
                                objArgElement.InnerText = objNode.InnerText;
                                objTmpElement.AppendChild(objArgElement);
                            }
                            break;

                        case "3":
                            SetReserveBalanceDate(xmlDocument, xmlDoc, objTmpElement, ref objArgElement);
                            break;
                        default:
                            break;
                    }
                }
            }

            objNode = xmlDoc.SelectSingleNode("//CorrectReserveHistory");
            if (objNode is object)
            {
                objArgElement = xmlDocument.CreateElement("arg");
                objArgElement.SetAttribute("type", "correctreservehistory");
                objArgElement.SetAttribute("key", "correctreservehistory");
                objArgElement.InnerText = objNode.InnerText;
                objTmpElement.AppendChild(objArgElement);
            }

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.SetAttribute("key", "clientid");
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);
        }

        private void SetReserveBalanceDate(XmlDocument xmlDocument, XmlDocument xmlDoc, XmlElement objTmpElement, ref XmlElement objArgElement)
        {
            XmlNode objNode = xmlDoc.SelectSingleNode("//FromDate");
            if (objNode != null)
            {
                objArgElement = xmlDocument.CreateElement("arg");
                objArgElement.SetAttribute("type", "fromdate");
                objArgElement.SetAttribute("key", "fromdate");
                objArgElement.InnerText = Conversion.GetDate(Conversion.GetDateInServerFormat(xmlDoc.SelectSingleNode("//FromDate").InnerText, this.languageCode, this.clientId, this.configKeys, this.connectionStrings));
                objTmpElement.AppendChild(objArgElement);
            }

            objNode = xmlDoc.SelectSingleNode("//ToDate");
            if (objNode != null)
            {
                objArgElement = xmlDocument.CreateElement("arg");
                objArgElement.SetAttribute("type", "todate");
                objArgElement.SetAttribute("key", "todate");
                objArgElement.InnerText = Conversion.GetDate(Conversion.GetDateInServerFormat(xmlDoc.SelectSingleNode("//ToDate").InnerText, this.languageCode, this.clientId, this.configKeys, this.connectionStrings));
                objTmpElement.AppendChild(objArgElement);
            }
        }

        /// <summary>
        /// Loads the resbal options.
        /// </summary>
        /// <param name="xmlDocument">The object XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="objTmpXmlDoc">The object temporary XML document.</param>
        private void LoadReserveBalanceOptions(XmlDocument xmlDocument, XmlElement objTmpElement, XmlDocument objTmpXmlDoc)
        {
            XmlElement objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ResbalOption']");
            XmlElement objTmp = null;
            if (objTmpArgElement != null && !string.IsNullOrEmpty(objTmpArgElement.InnerXml))
            {
                string resbalOption = objTmpArgElement.InnerText.Contains("-op") ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
                objTmp = xmlDocument.CreateElement("ResbalOption");
                objTmp.InnerXml = resbalOption;
                objTmpElement.AppendChild(objTmp);

                switch (resbalOption)
                {
                    case "1":
                        break;
                    case "2":
                        objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ClaimNumber']");
                        if (objTmpArgElement != null && !string.IsNullOrEmpty(objTmpArgElement.InnerXml))
                        {
                            objTmp = xmlDocument.CreateElement("ResbalClaimNumber");
                            objTmp.InnerXml = objTmpArgElement.InnerText.Contains("-cn") ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
                            objTmpElement.AppendChild(objTmp);
                        }

                        break;
                    case "3":
                        SetReserveBalanceData(xmlDocument, objTmpElement, objTmpXmlDoc, ref objTmp);
                        break;
                }
            }

            SetCorrectReserveHistory(xmlDocument, objTmpElement, objTmpXmlDoc, ref objTmp);

            objTmp = xmlDocument.CreateElement("IsMultiCovOn");
            objTmp.InnerXml = this.IsMultiCoverage;
            objTmpElement.AppendChild(objTmp);
        }

        private void SetCorrectReserveHistory(XmlDocument xmlDocument, XmlElement objTmpElement, XmlDocument objTmpXmlDoc, ref XmlElement objTmp)
        {
            XmlElement objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='CorrectReserveHistory']");
            if (objTmpArgElement != null && !string.IsNullOrEmpty(objTmpArgElement.InnerXml))
            {
                string resHistOption = objTmpArgElement.InnerText.Contains("-rh") ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
                objTmp = xmlDocument.CreateElement("CorrectReserveHistory");
                objTmp.InnerXml = resHistOption;
                objTmpElement.AppendChild(objTmp);
            }
        }

        private void SetReserveBalanceData(XmlDocument xmlDocument, XmlElement objTmpElement, XmlDocument objTmpXmlDoc, ref XmlElement objTmp)
        {
            XmlElement objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='FromDate']");
            if (objTmpArgElement != null && !string.IsNullOrEmpty(objTmpArgElement.InnerXml))
            {
                objTmp = xmlDocument.CreateElement("FromDate");

                if (objTmpArgElement.InnerXml.Contains("/"))
                {
                    objTmp.InnerXml = objTmpArgElement.InnerText.Contains("-fd") ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
                }
                else
                {
                    objTmp.InnerXml = objTmpArgElement.InnerText.Contains("-fd") ? Conversion.GetUIDate(objTmpArgElement.InnerText.Remove(0, 3).Trim(), this.languageCode, this.clientId, this.configKeys, this.connectionStrings) : Conversion.GetUIDate(objTmpArgElement.InnerText, this.languageCode, this.clientId, this.configKeys, this.connectionStrings);
                }

                objTmpElement.AppendChild(objTmp);
            }

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ToDate']");
            if (objTmpArgElement != null && !string.IsNullOrEmpty(objTmpArgElement.InnerXml))
            {
                objTmp = xmlDocument.CreateElement("ToDate");
                SetXmlInnerNode(objTmp, objTmpArgElement);
                objTmpElement.AppendChild(objTmp);
            }
        }

        private void SetXmlInnerNode(XmlElement objTmp, XmlElement objTmpArgElement)
        {
            if (objTmpArgElement.InnerXml.Contains("/"))
            {
                objTmp.InnerXml = objTmpArgElement.InnerText.Contains("-td") ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
            }
            else
            {
                objTmp.InnerXml = objTmpArgElement.InnerText.Contains("-td") ? Conversion.GetUIDate(objTmpArgElement.InnerText.Remove(0, 3).Trim(), this.languageCode, this.clientId, this.configKeys, this.connectionStrings) : Conversion.GetUIDate(objTmpArgElement.InnerText, this.languageCode, this.clientId, this.configKeys, this.connectionStrings);
            }
        }

        /// <summary>
        /// Creates the resbal option.
        /// </summary>
        /// <param name="xmlDocument">The object XML document.</param>
        /// <param name="module">The module.</param>
        private void CreatesAmaliViewpostOption(XmlDocument xmlDocument, string module)
        {
            XmlElement objTmpElement = xmlDocument.CreateElement("Args");
            xmlDocument.DocumentElement.AppendChild(objTmpElement);
            XmlElement objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", module);
            objArgElement.InnerText = "-j jobid";
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = this.password;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);
        }

        /// <summary>
        /// Updates the gmail synchronize task.
        /// </summary>
        /// <param name="xmlDoc">The p object XML document.</param>
        /// <param name="xmlDocument">The object XML document.</param>
        /// <param name="shouldUpdate">if set to <c>true</c> [should update].</param>
        /// <exception cref="Exception"></exception>
        private void UpdateGmailSyncTask(XmlDocument xmlDoc, ref XmlDocument xmlDocument, bool shouldUpdate = false)
        {
            XmlElement objTmpElement;
            XmlElement objArgElement;
            if (xmlDoc.SelectSingleNode("//bParams").InnerText != "")
            {
                if (shouldUpdate)
                {
                    xmlDocument.DocumentElement.RemoveChild(xmlDocument.SelectSingleNode("//Args"));
                }

                objTmpElement = xmlDocument.CreateElement("Args");
                xmlDocument.DocumentElement.AppendChild(objTmpElement);
                if (xmlDoc.SelectSingleNode("//Arguments") != null)
                {
                    string[] sArgs = string.IsNullOrEmpty(xmlDoc.SelectSingleNode("//Arguments").InnerText.Trim()) ? new string[0] : xmlDoc.SelectSingleNode("//Arguments").InnerText.Trim().Split(' ');
                    objArgElement = xmlDocument.CreateElement("arg");
                    objArgElement.SetAttribute("type", "token");
                    string tokenData = this.GetToken();
                    if (string.IsNullOrEmpty(tokenData))
                    {
                        throw new RMAppException();
                    }

                    objArgElement.InnerText = tokenData;
                    objTmpElement.AppendChild(objArgElement);
                    for (int count = 0; count < sArgs.Length; count++)
                    {
                        objArgElement = xmlDocument.CreateElement("arg");
                        objArgElement.InnerText = sArgs[count];
                        objTmpElement.AppendChild(objArgElement);
                    }

                    objArgElement = xmlDocument.CreateElement("arg");
                    objArgElement.SetAttribute("type", "clientid");
                    objArgElement.InnerText = Convert.ToString(this.clientId);
                    objTmpElement.AppendChild(objArgElement);
                }
            }
        }

        private void CreateXybionMBRXML(XmlDocument xmlDocument, XmlDocument inxml)
        {
            string username = string.Empty;
            string updatedPassword = string.Empty;
            if (inxml.SelectSingleNode("//AdminPassword") != null)
            {
                updatedPassword = inxml.SelectSingleNode("//AdminPassword").InnerText;
                this.adminPassword = updatedPassword;
            }

            if (inxml.SelectSingleNode("//AdminLogin") != null)
            {
                username = inxml.SelectSingleNode("//AdminLogin").InnerText;
                this.adminUserName = username;
            }

            if (string.IsNullOrEmpty(username))
            {
                username = this.loginName;
            }

            if (string.IsNullOrEmpty(updatedPassword))
            {
                updatedPassword = this.password;
            }

            UserLogin userlogin = new UserLogin(username, dataSourceName, clientId, configKeys, connectionStrings);
            if (userlogin.UserId == 0)
            {
                throw new RMAppException(string.Format(Globalization.GetString("Riskmaster.Application.RMUtilities.TaskManager.Authentication.Error", this.clientId), "Elastic Search"));
            }

            if (userlogin.BESGroupId > 0)
            {
                int igroupid = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(userlogin.objRiskmasterDatabase.ConnectionString, "SELECT GROUP_ID FROM  ORG_SECURITY  WHERE GROUP_ENTITIES='<ALL>'"), this.clientId);

                if (igroupid != userlogin.BESGroupId)
                {
                    throw new RMAppException(string.Format(Globalization.GetString("Riskmaster.Application.RMUtilities.TaskManager.IsloginAdmin.Error", this.clientId), "Xybion MBR"));
                }
            }

            XmlElement objTmpElement = xmlDocument.CreateElement("Args");
            xmlDocument.DocumentElement.AppendChild(objTmpElement);
            XmlElement objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = username;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");
            objArgElement.InnerText = RMCryptography.EncryptString(updatedPassword); //RMX_TM_PWD
            objTmpElement.AppendChild(objArgElement);

            //Add by rkaur27 for Cloud-Start
            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);
            //Add by rkaur27 for Cloud-End
            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.SetAttribute("type", "AutoMerge");
            objArgElement.InnerText = "-j jobid";
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = inxml.SelectSingleNode("//XybionMBRDupPayments").InnerText;
            objTmpElement.AppendChild(objArgElement);
        }

        /// <summary>
        /// Creates the WcRecalc option.
        /// </summary>
        /// <param name="xmlDocument">The object XML document.</param>
        private void CreateExecSummOption(XmlDocument xmlDocument)
        {
            XmlElement objTmpElement = xmlDocument.CreateElement("Args");
            xmlDocument.DocumentElement.AppendChild(objTmpElement);
            XmlElement objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = string.Format("-ds{0}", this.dataSourceName);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = string.Format("-ru{0}", this.loginName);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = string.Format("-cs{0}", RMCryptography.EncryptString(this.dataBaseConnstring));
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDocument.CreateElement("arg");
            objArgElement.InnerText = string.Format("-ci{0}", this.clientId);
            objTmpElement.AppendChild(objArgElement);
        }
    }
}