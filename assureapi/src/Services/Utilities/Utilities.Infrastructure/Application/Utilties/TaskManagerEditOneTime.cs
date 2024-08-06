namespace Utilities.Infrastructure.UtilitiesAdaptor{
    using System.Collections.Generic;
    using System.Data;
    using System.Text;
    using System.Xml;
    using Claims.Common;
    using Claims.Cache;
    using Claims.Db;
    using Claims.Settings;
    using Claims.ExceptionTypes;
    using System;    
    using Claims.Security.Encryption;
    
    /// <summary>
    /// TaskManager class.
    /// </summary>
    public partial class TaskManager
    {
        /// <summary>
        /// Gets the xml for editing a OneTime schedule.
        /// </summary>
        /// <param name="xmlDocument">Contains Schedule id.</param>
        /// <returns>Xml containing the details of the schedule.</returns>
        public XmlDocument EditOneTime(XmlDocument xmlDocument)
        {
            XmlElement objTmp = null;
            XmlElement objTemp = null;
            const string CLAIM_BASED_FIN_HIST = "-zerobasedfinhist zerobasedcrit=claim";
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            XmlDocument xmlDoc;
            string configXml = string.Empty;
            try
            {
                xmlDoc = new XmlDocument();
                XmlElement objTmpElement = xmlDoc.CreateElement("Details");
                xmlDoc.AppendChild(objTmpElement);
                string langCode = xmlDocument.SelectSingleNode("//LangCode") != null ? xmlDocument.SelectSingleNode("//LangCode").InnerText : string.Empty;
                dictParams.Add("scheduleId", xmlDocument.SelectSingleNode("//ScheduleId").InnerText);
                StringBuilder querySQL = new StringBuilder();
                querySQL.Append("SELECT TM_SCHEDULE.SCHEDULE_ID, TM_SCHEDULE.TASK_TYPE_ID, TM_SCHEDULE.SUB_TASK_ID, TM_SCHEDULE.SCHEDULE_TYPE_ID, TM_SCHEDULE.NEXT_RUN_DTTM, TM_SCHEDULE.CONFIG, TM_SCHEDULE.TASK_NAME, TM_SCHEDULE.OPTIONSET_ID,TM_SCHEDULE.CRON_EXPRESSION, TM_SCHEDULE.START_DATE, TM_SCHEDULE.END_DATE ");
                querySQL.Append(" ,TM_TASK_TYPE.NAME TASK_TYPE_NAME, TM_SUB_TASK_TYPE.SUB_TASK_NAME, TM_SUB_TASK_TYPE.SUB_TASK_NAME_ID ");
                querySQL.Append(" FROM TM_SCHEDULE LEFT OUTER JOIN TM_TASK_TYPE ON TM_SCHEDULE.TASK_TYPE_ID = TM_TASK_TYPE.TASK_TYPE_ID");
                querySQL.Append(" LEFT OUTER JOIN TM_SUB_TASK_TYPE ON TM_SCHEDULE.SUB_TASK_ID = TM_SUB_TASK_TYPE.SUB_TASK_ID");
                querySQL.Append(" WHERE TM_SCHEDULE.IS_UX_JOB = 1 AND SCHEDULE_ID = ~scheduleId~");

                using DbReader reader = DbFactory.ExecuteReader(this.ConnectionString, querySQL.ToString(), dictParams);
                if (reader.Read())
                {
                    configXml = reader.GetString("CONFIG");
                    this.ProcessTaskManagerData(xmlDoc, objTmpElement, out XmlElement tempXmlElement, out XmlDocument tempXmlDoc, out string taskType, reader);
                    bool bIsDataIntegratorTask = this.IsDetailedStatusDisabled(Conversion.ConvertObjToInt(reader.GetValue("TASK_TYPE_ID"), this.clientId));
                    this.ProcessTaskTypeData(xmlDoc, objTmpElement, taskType, ref objTmp);
                    switch (Conversion.ConvertObjToInt(reader.GetValue("TASK_TYPE_ID"), this.clientId))
                    {
                        case TASK_WPA:
                            break;

                        case TASK_BILL:
                            this.EditBill(xmlDoc, objTmpElement, ref objTmp, tempXmlDoc);
                            break;

                        case TASK_FINHIST:
                            this.UpdateFinancialHistory(xmlDoc, objTmpElement, out objTmp, out tempXmlElement, tempXmlDoc, CLAIM_BASED_FIN_HIST);
                            break;
                        default:
                            if (bIsDataIntegratorTask && xmlDoc.SelectSingleNode("//SystemModuleName").InnerText != TASK_PRINT_SCH_CHECK_BATCH)
                            {
                                this.SetDataIntegrator(xmlDoc, objTmpElement, tempXmlDoc);
                            }
                            else
                            {
                                this.SetTaskData(ref objTmp, ref objTemp, ref xmlDoc, objTmpElement, langCode, ref tempXmlElement, ref tempXmlDoc);
                            }

                            break;
                    }
                }

                if (!string.IsNullOrEmpty(configXml) && xmlDoc.SelectSingleNode("//SystemModuleName").InnerText.Equals("custom"))
                {
                    XmlDocument xmlTempDoc = new XmlDocument();
                    xmlTempDoc.LoadXml(configXml);

                    XmlElement objXmlElem = xmlDoc.CreateElement("CustomParameter");
                    objTmpElement.AppendChild(objXmlElem);

                    XmlNode updatedArguments = xmlDoc.ImportNode(xmlTempDoc.SelectSingleNode("//Task"), true);
                    xmlDoc.DocumentElement.SelectSingleNode("//Details/CustomParameter").AppendChild(updatedArguments);
                }

                this.AddTimeZoneDetails(xmlDoc);
            }
            catch (RMAppException p_objRMExp)
            {
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
            }

            return xmlDoc;
        }

        private void SetTaskData(ref XmlElement objTmp, ref XmlElement objTemp, ref XmlDocument xmlDoc, XmlElement objTmpElement, string langCode, ref XmlElement tempXmlElement, ref XmlDocument tempXmlDoc)
        {
            string moduleName = xmlDoc.SelectSingleNode("//SystemModuleName").InnerText;
            switch (moduleName)
            {
                case TASK_FAS:
                    this.UpdateFASData(xmlDoc, objTmpElement, ref objTmp, ref objTemp, tempXmlDoc);
                    break;
                case TASK_RESERVE_BALANCE:
                    this.ValidateUserDateFormat(xmlDoc);
                    this.LoadReserveBalanceOptions(xmlDoc, objTmpElement, tempXmlDoc);
                    break;
                case TASK_WCRECALC_UTILITY:
                    this.LoadWcRecalcOptions(xmlDoc, objTmpElement, tempXmlDoc);
                    break;
                case TASK_PRINT_SCH_CHECK_BATCH:
                    tempXmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//DocumentElement");
                    if (tempXmlElement != null && tempXmlElement.InnerXml != string.Empty)
                    {
                        objTmp = xmlDoc.CreateElement("DocumentElement");
                        objTmp.InnerXml = tempXmlElement.InnerXml;
                        objTmpElement.AppendChild(objTmp);
                    }
                    break;
                case TASK_NOTIFY_DIARY:
                    this.LoadOverdueDiaryOptions(xmlDoc, objTmpElement, tempXmlDoc);
                    break;
                case TASK_HIST_TRACK:
                    this.EditHistTrack(xmlDoc, objTmpElement, ref objTmp, tempXmlDoc);
                    break;
                case TASK_BES:
                    this.EditBES(xmlDoc, objTmpElement, ref objTmp, tempXmlDoc);
                    break;
                case TASK_CLAIM_BALANCING:
                    this.BindClaimBalDataForAdminDetails(xmlDoc, objTmpElement, ref objTmp, tempXmlDoc);
                    this.BindClaimBalDataForAdditionalParameter(xmlDoc, objTmpElement, ref objTmp, tempXmlDoc);
                    this.BindClaimBalDataForClaimTypePolicySystem(ref xmlDoc, ref tempXmlDoc, langCode);
                    break;
                case TASK_PRINT_REGULAR_EOB_BATCH:
                    this.EditPrintBatchEOB(xmlDoc, objTmpElement, ref objTmp, tempXmlDoc);
                    break;
                case TASK_AUTOFUNDSBATCH:
                    this.EditAutoCheckBatch(xmlDoc, objTmpElement, ref objTmp, tempXmlDoc);
                    break;
                case TASK_EXEC_SUMM:
                    break;
                case TASK_DOWNSIZEUTILITY:
                    objTmp = this.EditDownSizeUtility(xmlDoc, objTmpElement, tempXmlDoc);
                    break;
                case TASK_UPSIZEUtility:
                    objTmp = this.EditUpSizeUtility(xmlDoc, objTmpElement, tempXmlDoc);
                    break;
                case TASK_FDFToPDFConverter:
                    objTmp = this.EditFDFToPDFConverter(xmlDoc, objTmpElement, tempXmlDoc);
                    break;
                case TASK_UPDATERECENTEVENTS:
                    objTmp = this.EditRecentEvents(xmlDoc, objTmpElement, tempXmlDoc);
                    break;
                case TASK_DOCTORTF:
                    objTmp = this.EditDocToRTF(xmlDoc, objTmpElement, tempXmlDoc);
                    break;
                case TASK_BATCH_PRINT:
                    objTmp = this.EditPrintBatchFROI(xmlDoc, objTmpElement, tempXmlDoc);
                    break;
                case TASK_IMPORT_PACKAGE:
                    this.UpdateImportPackage(xmlDoc, objTmpElement, tempXmlDoc);
                    break;
                default:
                    if (!moduleName.Equals("custom"))
                    {
                        SetMiscData(out objTmp, ref xmlDoc, objTmpElement, langCode, out tempXmlElement, ref tempXmlDoc);
                    }

                    break;
            }
        }

        private void SetMiscData(out XmlElement objTmp, ref XmlDocument xmlDoc, XmlElement objTmpElement, string langCode, out XmlElement tempXmlElement, ref XmlDocument tempXmlDoc)
        {
            objTmp = xmlDoc.CreateElement("Arguments");
            objTmp.InnerText = string.Empty;

            tempXmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//Args");
            if (tempXmlElement != null)
            {
                string sSystemModuleName = xmlDoc.SelectSingleNode("//SystemModuleName") != null ? xmlDoc.SelectSingleNode("//SystemModuleName").InnerText : string.Empty;
                this.UpdateTaskArguments(sSystemModuleName, tempXmlElement, ref objTmp);
                objTmpElement.AppendChild(objTmp);
                objTmp = xmlDoc.CreateElement("bParams");
                objTmp.InnerText = "True";
                objTmpElement.AppendChild(objTmp);
            }
            else
            {
                objTmpElement.AppendChild(objTmp);
                objTmp = xmlDoc.CreateElement("bParams");
                objTmp.InnerText = "False";
                objTmpElement.AppendChild(objTmp);
            }

            if (!xmlDoc.SelectSingleNode("//SystemModuleName").InnerText.Equals(TASK_AUTOMAILMERGE))
            {
                this.GetPolicySystemsForEdit(ref xmlDoc);
                this.BindClaimBalDataForClaimTypePolicySystem(ref xmlDoc, ref tempXmlDoc, langCode);
            }
        }

        private void SetDataIntegrator(XmlDocument xmlDoc, XmlElement objTmpElement, XmlDocument tempXmlDoc)
        {
            if (xmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_POLICY_SYSTEM_UPDATE || xmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_CLAIM_BALANCING)
            {
                if (xmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_POLICY_SYSTEM_UPDATE && tempXmlDoc.SelectNodes("//arg")[2] is object)
                {
                    XmlElement objTmp = xmlDoc.CreateElement("PolicySystemId");
                    objTmp.InnerText = tempXmlDoc.SelectNodes("//arg")[2].InnerText;
                    objTmpElement.AppendChild(objTmp);

                    objTmp = xmlDoc.CreateElement("dtActivity");
                    objTmp.InnerText = tempXmlDoc.SelectNodes("//arg")[6].InnerText;
                    objTmpElement.AppendChild(objTmp);
                }

                XmlDocument objdoc = this.GetPolicySystems();
                XmlNode objOldPolicyListNode = xmlDoc.SelectSingleNode("//PolicySystemList");
                XmlNode objNewPolicyListNode = xmlDoc.CreateElement("PolicySystemList");

                objNewPolicyListNode.AppendChild(xmlDoc.ImportNode(objdoc.SelectSingleNode("//PolicySystems"), true));

                if (objOldPolicyListNode != null)
                {
                    xmlDoc.DocumentElement.ReplaceChild(objNewPolicyListNode, objOldPolicyListNode);
                }
                else
                {
                    xmlDoc.DocumentElement.AppendChild(objNewPolicyListNode);
                }
            }

            if (xmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_CURRENCY_EXCHANGE_INTERFACE)
            {
                this.SettingsForEditCurrencyExchangeInterface(xmlDoc, objTmpElement, tempXmlDoc);
            }

            if (xmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_IMPORT_PACKAGE)
            {
                this.UpdateImportPackage(xmlDoc, objTmpElement, tempXmlDoc);
            }
        }

        /// <summary>
        /// Edits the print batch eob.
        /// </summary>
        /// <param name="xmlDoc">The XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="objTmp">The object temporary.</param>
        /// <param name="tempXmlDoc">The temporary XML document.</param>
        /// <returns></returns>
        private void EditPrintBatchEOB(XmlDocument xmlDocument, XmlElement objTmpElement, ref XmlElement tmpXmlElement, XmlDocument tempXmlDoc)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            XmlElement tempXmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//arg[@type='ProcessManualcheckFlag']");
            tmpXmlElement = SetPrintBatchData(xmlDocument, objTmpElement, tmpXmlElement, tempXmlElement, "ProcessManualcheckFlag");

            tempXmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//arg[@type='ExcludeClaimStatuses']");
            if (tempXmlElement != null && tempXmlElement.InnerXml != string.Empty)
            {
                tmpXmlElement = xmlDocument.CreateElement("ExcludeClaimStatuses");
                StringBuilder querySql = new StringBuilder();
                string codesValue = string.Empty;
                string codeIds = tempXmlElement.InnerXml.Replace("\"", string.Empty);
                codeIds = codeIds.Trim().Replace(" ", ",");
                if (!string.IsNullOrWhiteSpace(codeIds))
                {
                    XmlElement objElemParent = xmlDocument.CreateElement("ExcludeClaimStatus");
                    tmpXmlElement.AppendChild(objElemParent);
                    querySql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
                    querySql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
                    querySql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033 ");
                    querySql.Append(" AND CODES.CODE_ID IN (" + this.SetQueryParams(dictParams, codeIds) + ")");
                    using DbReader dbReader = DbFactory.ExecuteReader(this.dataBaseConnstring, querySql.ToString(), dictParams);
                    while (dbReader.Read())
                    {
                        XmlElement objElemTemp = xmlDocument.CreateElement("ClaimType");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(dbReader.GetValue("CODE_ID")));
                        objElemTemp.InnerText = dbReader.GetString("SHORT_CODE") + " " + dbReader.GetString("CODE_DESC");
                        objElemParent.AppendChild(objElemTemp);
                        codesValue = $"{codesValue} {Conversion.ConvertObjToStr(dbReader.GetValue("CODE_ID"))}";
                    }
                }

                codesValue = codesValue.TrimStart(' ');
                tmpXmlElement.SetAttribute("codeid", codesValue);
                objTmpElement.AppendChild(tmpXmlElement);
            }

            tempXmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//arg[@type='IgnoreCheckNoforNonZeroPymnts']");
            tmpXmlElement = SetPrintBatchData(xmlDocument, objTmpElement, tmpXmlElement, tempXmlElement, "IgnoreCheckNoforNonZeroPymnts");

            tempXmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//arg[@type='IncludeEFTPymnts']");
            tmpXmlElement = SetPrintBatchData(xmlDocument, objTmpElement, tmpXmlElement, tempXmlElement, "IncludeEFTPymnts");

            tempXmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//arg[@type='ExcludeClaimPolicyLOBs']");
            tmpXmlElement = SetExcludeClaimPolicyLOBs(xmlDocument, objTmpElement, tmpXmlElement, dictParams, tempXmlElement);

            tempXmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//arg[@type='ExcludeClaimTypes']");
            if (tempXmlElement != null && tempXmlElement.InnerXml != string.Empty)
            {
                tmpXmlElement = xmlDocument.CreateElement("ExcludeClaimTypes");
                StringBuilder querySql = new StringBuilder();
                string codesValue = string.Empty;
                string codeIds = tempXmlElement.InnerXml.Replace("\"", string.Empty);
                codeIds = codeIds.Trim().Replace(" ", ",");
                if (!string.IsNullOrWhiteSpace(codeIds))
                {
                    dictParams.Clear();
                    XmlElement objElemParent = xmlDocument.CreateElement("ExcludeClaimTypes");
                    tmpXmlElement.AppendChild(objElemParent);
                    querySql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
                    querySql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
                    querySql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033 ");
                    querySql.Append(" AND CODES.CODE_ID IN (" + this.SetQueryParams(dictParams, codeIds) + ")");
                    using DbReader dbReader = DbFactory.ExecuteReader(this.dataBaseConnstring, querySql.ToString(), dictParams);
                    while (dbReader.Read())
                    {
                        XmlElement objElemTemp = xmlDocument.CreateElement("ClaimTypes");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(dbReader.GetValue("CODE_ID")));
                        objElemTemp.InnerText = dbReader.GetString("SHORT_CODE") + " " + dbReader.GetString("CODE_DESC");
                        objElemParent.AppendChild(objElemTemp);
                        codesValue = $"{codesValue}  {Conversion.ConvertObjToStr(dbReader.GetValue("CODE_ID"))}";
                    }
                }

                codesValue = codesValue.TrimStart(' ');
                tmpXmlElement.SetAttribute("codeid", codesValue);
                objTmpElement.AppendChild(tmpXmlElement);
            }
        }

        private XmlElement SetExcludeClaimPolicyLOBs(XmlDocument xmlDocument, XmlElement objTmpElement, XmlElement tmpXmlElement, Dictionary<string, object> dictParams, XmlElement tempXmlElement)
        {
            if (tempXmlElement != null && tempXmlElement.InnerXml != string.Empty)
            {
                tmpXmlElement = xmlDocument.CreateElement("ExcludeClaimPolicyLOBs");
                StringBuilder querySql = new StringBuilder();
                string codesValue = string.Empty;
                string codeIds = tempXmlElement.InnerXml.Replace("\"", string.Empty);
                codeIds = codeIds.Trim().Replace(" ", ",");
                if (!string.IsNullOrWhiteSpace(codeIds))
                {
                    dictParams.Clear();
                    XmlElement objElemParent = xmlDocument.CreateElement("ExcludeClaimPolicyLOBs");
                    tmpXmlElement.AppendChild(objElemParent);
                    querySql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
                    querySql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
                    querySql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033 ");
                    querySql.Append(" AND CODES.CODE_ID IN (" + this.SetQueryParams(dictParams, codeIds) + ")");
                    using DbReader dbReader = DbFactory.ExecuteReader(this.dataBaseConnstring, querySql.ToString(), dictParams);
                    while (dbReader.Read())
                    {
                        XmlElement objElemTemp = xmlDocument.CreateElement("ClaimPolicyLobs");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(dbReader.GetValue("CODE_ID")));
                        objElemTemp.InnerText = dbReader.GetString("SHORT_CODE") + " " + dbReader.GetString("CODE_DESC");
                        objElemParent.AppendChild(objElemTemp);
                        codesValue = $"{codesValue}  {Conversion.ConvertObjToStr(dbReader.GetValue("CODE_ID"))}";
                    }
                }

                codesValue = codesValue.TrimStart(' ');
                tmpXmlElement.SetAttribute("codeid", codesValue);
                objTmpElement.AppendChild(tmpXmlElement);
            }

            return tmpXmlElement;
        }

        private static XmlElement SetPrintBatchData(XmlDocument xmlDocument, XmlElement objTmpElement, XmlElement tmpXmlElement, XmlElement tempXmlElement, string nodeName)
        {
            if (tempXmlElement != null && tempXmlElement.InnerXml != string.Empty)
            {
                tmpXmlElement = xmlDocument.CreateElement(nodeName);
                tmpXmlElement.InnerXml = tempXmlElement.InnerXml;
                objTmpElement.AppendChild(tmpXmlElement);
            }

            return tmpXmlElement;
        }

        /// <summary>
        /// Updates the fas data.
        /// </summary>
        /// <param name="objXmlDoc">The object XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="objTmp">The object temporary.</param>
        /// <param name="objTmp1">The object TMP1.</param>
        /// <param name="objTmpXmlDoc">The object temporary XML document.</param>
        /// <returns></returns>
        private void UpdateFASData(XmlDocument xmlDocument, XmlElement objTmpElement, ref XmlElement objTmp, ref XmlElement objTmp1, XmlDocument objTmpXmlDoc)
        {
            XmlElement objTmpArgElement;
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ClaimTypeCode']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty && objTmpArgElement.InnerText.Contains("-ny"))
            {
                this.SetClaimTypeCode(xmlDocument, objTmpElement, ref objTmp, ref objTmp1, objTmpArgElement);
            }

            StringBuilder sbSql = new StringBuilder();
            sbSql.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
            sbSql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
            sbSql.Append(" AND CODES.TABLE_ID=1023");
            sbSql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033");
            DataSet objDS = DbFactory.GetDataSet(dataBaseConnstring, sbSql.ToString(), clientId);
            foreach (DataRow dr in objDS.Tables[0].Rows)
            {
                if (!this.claimTypeList.Contains("," + Conversion.ConvertObjToStr(dr["CODE_ID"]) + ","))
                {
                    objTmp1 = xmlDocument.CreateElement("lstAvailableCTypeComponents");
                    objTmp1.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                    objTmp1.InnerText = Conversion.ConvertObjToStr(dr["SHORT_CODE"]).Trim() + " - "
                        + Conversion.ConvertObjToStr(dr["CODE_DESC"]).Trim();
                    objTmpElement.AppendChild(objTmp1);
                }
            }

            objTmpElement.AppendChild(objTmp);

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ClaimStatusCode']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty && objTmpArgElement.InnerText.Contains("-ns"))
            {
                this.SetClaimStatusCode(xmlDocument, objTmpElement, ref objTmp, ref objTmp1, objTmpArgElement);
            }

            sbSql = new StringBuilder();
            sbSql.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
            sbSql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
            sbSql.Append(" AND CODES.TABLE_ID=1002");
            sbSql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033");

            objDS = DbFactory.GetDataSet(this.dataBaseConnstring, sbSql.ToString(), this.clientId);
            foreach (DataRow dr in objDS.Tables[0].Rows)
            {
                if (!this.claimStatusList.Contains("," + Conversion.ConvertObjToStr(dr["CODE_ID"]) + ","))
                {
                    objTmp1 = xmlDocument.CreateElement("lstAvailableLossComponents");
                    objTmp1.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                    objTmp1.InnerText = Conversion.ConvertObjToStr(dr["SHORT_CODE"]).Trim() + " - "
                        + Conversion.ConvertObjToStr(dr["CODE_DESC"]).Trim();
                    objTmpElement.AppendChild(objTmp1);
                }
            }

            SysSettings objSysSettings = new SysSettings(this.dataBaseConnstring, this.clientId, this.configKeys, this.connectionStrings);
            objTmp = xmlDocument.CreateElement("control");
            objTmp.SetAttribute("name", "FASFolder");
            objTmp.InnerXml = objSysSettings.FASFolder;
            objTmpElement.AppendChild(objTmp);
            objTmp = xmlDocument.CreateElement("control");
            objTmp.SetAttribute("name", "FASServer");
            objTmp.InnerXml = objSysSettings.FASServer;
            objTmpElement.AppendChild(objTmp);
            objTmp = xmlDocument.CreateElement("control");
            objTmp.SetAttribute("name", "FASPassword");
            objTmp.InnerXml = objSysSettings.FASPassword;
            objTmpElement.AppendChild(objTmp);
            objTmp = xmlDocument.CreateElement("control");
            objTmp.SetAttribute("name", "FASUserId");
            objTmp.InnerXml = objSysSettings.FASUserId;
            objTmpElement.AppendChild(objTmp);
            objTmp = xmlDocument.CreateElement("control");
            objTmp.SetAttribute("name", "FASFileLocation");
            objTmp.InnerXml = objSysSettings.FASFileLocation;
            objTmpElement.AppendChild(objTmp);

            this.SetFASDate(xmlDocument, objTmpElement, ref objTmp, objTmpXmlDoc, "//arg[@type='FASFromDate']", "FASFromDate", "-nf");
            this.SetFASDate(xmlDocument, objTmpElement, ref objTmp, objTmpXmlDoc, "//arg[@type='FASToDate']", "FASToDate", "-nt");
            SetDate(xmlDocument, objTmpElement, ref objTmp, objTmpXmlDoc, "//arg[@type='UFromDate']", "UFromDate");
            SetDate(xmlDocument, objTmpElement, ref objTmp, objTmpXmlDoc, "//arg[@type='UToDate']", "UToDate");
        }

        private void SetClaimStatusCode(XmlDocument xmlDocument, XmlElement objTmpElement, ref XmlElement objTmp, ref XmlElement objTmp1, XmlElement objTmpArgElement)
        {
            objTmpArgElement.InnerXml = objTmpArgElement.InnerXml.Remove(0, 3);
            if (!string.IsNullOrEmpty(objTmpArgElement.InnerXml))
            {
                string[] lstClmStatus = objTmpArgElement.InnerText.Split(',');
                objTmp = xmlDocument.CreateElement("control");
                objTmp.SetAttribute("name", "txtRelatedComponents");

                for (int count = 0; count < lstClmStatus.Length; count++)
                {
                    objTmp.InnerText = count.Equals(0) ? lstClmStatus[count] : $"{objTmp.InnerText},{lstClmStatus[count]}";
                }

                objTmpElement.AppendChild(objTmp);
                objTmp = null;

                for (int count = 0; count < lstClmStatus.Length; count++)
                {
                    this.claimStatusList = $"{this.claimStatusList},{lstClmStatus[count]},";
                    objTmp1 = xmlDocument.CreateElement("lstRelatedLossComponents");
                    objTmp1.SetAttribute("value", lstClmStatus[count]);
                    using (LocalCache objCache = new LocalCache(this.dataBaseConnstring, this.clientId, this.configKeys, this.connectionStrings))
                    {
                        objTmp1.InnerText = objCache.GetShortCode(Conversion.ConvertObjToInt(lstClmStatus[count], this.clientId)).Trim() + " - " + objCache.GetCodeDesc(Conversion.ConvertObjToInt(lstClmStatus[count], this.clientId)).Trim();
                    }

                    objTmpElement.AppendChild(objTmp1);
                }
            }
        }

        private void SetClaimTypeCode(XmlDocument xmlDocument, XmlElement objTmpElement, ref XmlElement objTmp, ref XmlElement objTmp1, XmlElement objTmpArgElement)
        {
            objTmpArgElement.InnerXml = objTmpArgElement.InnerXml.Remove(0, 3);
            if (!string.IsNullOrEmpty(objTmpArgElement.InnerXml))
            {
                string[] lstClmType = objTmpArgElement.InnerText.Split(',');

                objTmp = xmlDocument.CreateElement("control");
                objTmp.SetAttribute("name", "txtRelatedCTypeComponents");

                for (int count = 0; count < lstClmType.Length; count++)
                {
                    objTmp.InnerText = count.Equals(0) ? lstClmType[count] : $"{objTmp.InnerText},{lstClmType[count]}";
                }

                objTmpElement.AppendChild(objTmp);
                objTmp = xmlDocument.CreateElement("control");

                for (int count = 0; count < lstClmType.Length; count++)
                {
                    this.claimTypeList = $"{this.claimTypeList},{lstClmType[count]} ,";
                    objTmp1 = xmlDocument.CreateElement("lstRelatedCTypeComponents");
                    objTmp1.SetAttribute("value", lstClmType[count]);
                    using (LocalCache objCache = new LocalCache(this.dataBaseConnstring, this.clientId, this.configKeys, this.connectionStrings))
                    {
                        objTmp1.InnerText = objCache.GetShortCode(Conversion.ConvertObjToInt(lstClmType[count], this.clientId)).Trim() + " - " + objCache.GetCodeDesc(Conversion.ConvertObjToInt(lstClmType[count], this.clientId)).Trim();
                    }

                    objTmpElement.AppendChild(objTmp1);
                }
            }

            objTmpElement.AppendChild(objTmp);
        }

        private void SetFASDate(XmlDocument xmlDocument, XmlElement objTmpElement, ref XmlElement objTmp, XmlDocument objTmpXmlDoc, string nodeText, string elementName, string keyword)
        {
            XmlElement objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode(nodeText);
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {
                objTmp = xmlDocument.CreateElement(elementName);
                if (objTmpArgElement.InnerText.Contains(keyword))
                {
                    SetXmlInnertext(objTmp, objTmpArgElement);
                }

                objTmpElement.AppendChild(objTmp);
            }
        }

        private void SetXmlInnertext(XmlElement objTmp, XmlElement objTmpArgElement)
        {
            objTmp.InnerXml = objTmpArgElement.InnerXml.Contains("/") ? objTmpArgElement.InnerXml.Remove(0, 3) : Conversion.GetUIDate(objTmpArgElement.InnerXml.Remove(0, 3), this.languageCode, this.clientId, this.configKeys, this.connectionStrings);
        }

        private void SetDate(XmlDocument xmlDocument, XmlElement objTmpElement, ref XmlElement objTmp, XmlDocument objTmpXmlDoc, string xPath, string nodeName)
        {
            XmlElement objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode(xPath);
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {
                objTmp = xmlDocument.CreateElement(nodeName);
                if (objTmpArgElement.InnerText.Contains("-nm"))
                {
                    if (objTmpArgElement.InnerXml.Contains("/"))
                    {
                        objTmp.InnerXml = objTmpArgElement.InnerXml.Remove(0, 3);
                    }
                    else
                    {
                        objTmp.InnerXml = Conversion.GetUIDate(objTmpArgElement.InnerXml.Remove(0, 3), this.languageCode, this.clientId, this.configKeys, this.connectionStrings);
                    }
                }

                objTmpElement.AppendChild(objTmp);
            }
        }

        /// <summary>
        /// Adds the time zone details.
        /// </summary>
        /// <param name="objXmlDoc">The obj XML doc.</param>
        private void AddTimeZoneDetails(XmlDocument objXmlDoc)
        {
            if (!object.ReferenceEquals(objXmlDoc, null))
            {
                XmlElement objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Details");
                if (!object.ReferenceEquals(objTmpElement, null))
                {
                    XmlElement objTmp = objXmlDoc.CreateElement("SystemTimeZone");
                    objTmp.InnerText = TimeZoneInfo.Local.StandardName;
                    objTmpElement.AppendChild(objTmp);

                    objTmp = objXmlDoc.CreateElement("TimeZoneOffset");
                    objTmp.InnerText = TimeZoneInfo.Local.GetUtcOffset(DateTime.Now).TotalMinutes.ToString();
                    objTmpElement.AppendChild(objTmp);
                }
            }
        }

        /// <summary>
        /// Gets the next UID from the TM_IDs table.
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        private int GetNextUID(string tableName)
        {
            DbConnection objConn = null;
            int iCollisionRetryCount = 0;
            int iErrRetryCount = 0;
            int iRows = 0;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            const int COLLISION_RETRY_COUNT = 1000;
            const int ERROR_RETRY_COUNT = 5;
            try
            {
                do
                {
                    dictParams.Add("tablename", tableName);
                    string querySQL = "SELECT NEXT_ID FROM TM_IDS WHERE TABLE_NAME = ~tablename~";
                    objConn = DbFactory.GetDbConnection(this.ConnectionString);
                    objConn.Open();

                    using DbReader objReader = objConn.ExecuteReader(querySQL, dictParams);
                    if (!objReader.Read())
                    {
                        objReader.Close();
                        throw new RMAppException(Globalization.GetString("Claims.Application.RMUtilities.TaskManager.GetNextUID.NoSuchTable", this.clientId));
                    }

                    int iNextUID = objReader.GetInt("NEXT_ID");
                    objReader.Close();

                    // Compute next id
                    int iOrigUID = iNextUID;
                    if (iOrigUID != 0)
                    {
                        iNextUID++;
                    }
                    else
                    {
                        iNextUID = 2;
                    }

                    querySQL = "UPDATE TM_IDS SET NEXT_ID = " + iNextUID + " WHERE TABLE_NAME = '" + tableName + "'";
                    if (iOrigUID != 0)
                    {
                        querySQL += " AND NEXT_ID = " + iOrigUID;
                    }

                    SetData(objConn, ref iErrRetryCount, ref iRows, querySQL);

                    if (iRows == 1)
                    {
                        objConn.Close();
                        return iNextUID - 1;
                    }
                    else // collided with another user - try again (up to 1000 times)
                    {
                        iCollisionRetryCount++;
                    }

                } while ((iErrRetryCount < ERROR_RETRY_COUNT) && (iCollisionRetryCount < COLLISION_RETRY_COUNT));
                this.CheckCollisionTimeout(objConn, iCollisionRetryCount, COLLISION_RETRY_COUNT);

                objConn.Close();
                return 0;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("Claims.Application.RMUtilities.TaskManager.GetNextUID.Error", this.clientId), p_objEx);
            }
            finally
            {
                if (objConn != null && objConn.State == System.Data.ConnectionState.Open)
                {
                    objConn.Close();
                    objConn.Dispose();
                }
            }
        }

        private void CheckCollisionTimeout(DbConnection objConn, int iCollisionRetryCount, int COLLISION_RETRY_COUNT)
        {
            if (iCollisionRetryCount >= COLLISION_RETRY_COUNT)
            {
                objConn.Close();
                throw new RMAppException(Globalization.GetString("Claims.Application.RMUtilities.TaskManager.GetNextUID.CollisionTimeout", this.clientId));
            }
        }

        private void SetData(DbConnection objConn, ref int iErrRetryCount, ref int iRows, string querySQL)
        {
            try
            {
                iRows = objConn.ExecuteNonQuery(querySQL);
            }
            catch (Exception e)
            {
                iErrRetryCount++;
                if (iErrRetryCount >= 5)
                {
                    objConn.Close();
                    throw new RMAppException(Globalization.GetString("Claims.Application.RMUtilities.TaskManager.GetNextUID.ErrorModifyingDB", this.clientId), e);
                }
            }
        }

        /// <summary>
        /// Iqueries the SQL server role member.
        /// </summary>
        /// <param name="roleName">Name of the string role.</param>
        /// <returns></returns>
        internal bool IquerySQLServerRoleMember(string roleName)
        {
            string SQL_ROLE_NAME = "sp_helpsrvrolemember '" + roleName + "'";
            const string MEMBER_NAME_COLUMN = "MemberName";
            bool blnIsSysAdmin = false;
            try
            {
                using (DbReader objDbReader = DbFactory.GetDbReader(this.adminDbConnstring, SQL_ROLE_NAME))
                {
                    while (objDbReader.Read())
                    {
                        string strMemberName = objDbReader[MEMBER_NAME_COLUMN].ToString();
                        string strUserName = this.adminUserName;
                        if (strUserName.ToLower().Equals(strMemberName.ToLower()))
                        {
                            blnIsSysAdmin = true;
                            break;
                        }
                    }
                }

                return blnIsSysAdmin;
            }
            catch (RMAppException p_objRMExp)
            {
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
            }
        }

        /// <summary>
        /// Deletes the da staging database entries.
        /// </summary>
        /// <param name="sScheduleId">The s schedule identifier.</param>
        /// <param name="objCommand">The object command.</param>
        private void DeleteDAStagingDatabaseEntries(string sScheduleId, DbCommand objCommand)
        {
            try
            {
                string accessStagingDataSource = this.connectionStrings.AccessStagingDataSource;
                string querySQL = "SELECT OPTIONSET_ID FROM TM_SCHEDULE WHERE (TASK_TYPE_ID = (SELECT TASK_TYPE_ID FROM TM_TASK_TYPE WHERE NAME = 'DIS' ))"
           + " AND SCHEDULE_ID = " + sScheduleId;
                objCommand.CommandText = querySQL;

                int iOptionSetID = Conversion.ConvertStrToInteger(objCommand.ExecuteScalar().ToString());

                if (iOptionSetID > 0)
                {
                    querySQL = "SELECT NAME FROM SYS.TABLES";

                    using DbReader objDbreader = DbFactory.ExecuteReader(accessStagingDataSource, querySQL);
                    while (objDbreader.Read())
                    {
                        querySQL = string.Format(@"DELETE FROM [{0}] WHERE OPTIONSET_ID = {1}", objDbreader.GetString("NAME"), iOptionSetID);
                        DbFactory.ExecuteNonQuery(accessStagingDataSource, querySQL);
                    }
                }
            }
            catch (RMAppException p_objRMExp)
            {
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
            }
        }

        /// <summary>
        /// Determines whether [is detailed status disabled] [the specified p i task type identifier].
        /// </summary>
        /// <param name="taskTypeId">The p i task type identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is detailed status disabled] [the specified p i task type identifier]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsDetailedStatusDisabled(int taskTypeId)
        {
            using DbConnection objConn = DbFactory.GetDbConnection(this.ConnectionString);
            objConn.Open();
            return Conversion.ConvertObjToBool(objConn.ExecuteScalar("SELECT DISABLE_DETAILED_STATUS FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + taskTypeId), this.clientId);
        }

        /// <summary>
        /// This method updates the edited values to db.
        /// </summary>
        /// <param name="scheduleDetails">A structure which is filled according to the schedule type and passed to
        /// this method to save it to db.</param>
        private void UpdateSettings(ScheduleDetails scheduleDetails)
        {
            try
            {
                int isUxJob = 1;
                using DbConnection objConn = DbFactory.GetDbConnection(this.ConnectionString);
                objConn.Open();
                using DbCommand objCommand = objConn.CreateCommand();
                if ((scheduleDetails.TaskTypeId.Equals(9) && scheduleDetails.TaskName.Equals("Policy System Update")))
                {
                    isUxJob = 0;
                }
               
                string querySQL = "UPDATE TM_SCHEDULE " +
                      "SET SCHEDULE_STATE = " + scheduleDetails.ScheduleState.ToString() + ", " +
                      "SCHEDULE_TYPE_ID = " + scheduleDetails.ScheduleTypeId.ToString() + ", " +
                      "TASK_TYPE_ID = " + scheduleDetails.TaskTypeId.ToString() + ", " +
                      "TRIGGER_DIRECTORY = '" + scheduleDetails.TrigDirectory.ToString() + "', " +
                      "DAY_OF_MON_TO_RUN = " + scheduleDetails.DayOfMonth.ToString() + ", " +
                      "NEXT_RUN_DTTM = '" + scheduleDetails.NextRunDTTM.ToString() + "', " +
                      "FINAL_RUN_DTTM = '" + scheduleDetails.FinalRunDTTM.ToString() + "', " +
                      "CONFIG = '" + scheduleDetails.Config.ToString() + "', " +
                      "TASK_NAME = '" + scheduleDetails.TaskName.ToString() + "' ," +
                      "CRON_EXPRESSION = '" + scheduleDetails.CronExpression + "' ," +
                      "CRON_DESCRIPTION = '" + scheduleDetails.CronDescription + "' ," +
                      "IS_UX_JOB = " + isUxJob +
                      ", TM_DSNID = " + this.dataSourceId +
                      $", START_DATE= '{scheduleDetails.StartDate}'"+
                      $", END_DATE= '{scheduleDetails.EndDate}'" +
                      " WHERE SCHEDULE_ID = " + scheduleDetails.ScheduleId.ToString();

                objCommand.CommandText = querySQL;
                objCommand.ExecuteNonQuery();
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Claims.Application.RMUtilities.TaskManager.UpdateSettings.Error", this.clientId), objException);
            }
        }

        /// <summary>
        /// For getting the System Module Name of the task scheduled.
        /// </summary>
        /// <param name="p_iTaskTypeId">Task Id of the task.</param>
        /// <returns>System Module Name of the task.</returns>
        private string GetSystemModuleName(int taskTypeId)
        {
            using DbConnection objConn = DbFactory.GetDbConnection(this.ConnectionString);
            objConn.Open();
            return Convert.ToString(objConn.ExecuteScalar("SELECT SYSTEM_MODULE_NAME FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + taskTypeId));
        }

        /// <summary>
        /// Gets the tmui date.
        /// </summary>
        /// <param name="date">The database date.</param>
        /// <param name="languageCode">The language code.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <returns></returns>
        private string GetTMUIDate(string date, string languageCode, int clientId)
        {
            return string.Format("{0} {1}", Conversion.GetUIDate(Conversion.GetDate(Conversion.ToDate(date).ToShortDateString()), languageCode, clientId, this.configKeys, this.connectionStrings), Conversion.GetUITime(Conversion.GetTime(Conversion.ToDate(date).ToShortTimeString()), languageCode, clientId, this.configKeys, this.connectionStrings));
        }

        /// <summary>
        /// Get session token. 
        /// </summary>
        /// <returns></returns>
        private string GetToken()
        {
            string tokenValue = string.Empty;
            RMAUtility objrmaUtility = new RMAUtility(this.configKeys, this.connectionStrings)
            {
                ClientId = this.clientId,
                DSNId = this.dataSourceId.ToString(),
                DSN = this.dataSourceName,
                UserName = this.loginName,
                Password = this.password,
            };
            if (objrmaUtility.UserSession())
            {
                tokenValue = objrmaUtility.SessionId;
            }

            return tokenValue;
        }

        /// <summary>
        /// Creates the task manager data.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        /// <param name="scheduleDetails">The object schedule.</param>
        /// <param name="xmlDoc">The object XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="objArgElement">The object argument element.</param>
        /// <param name="sConfig">The s configuration.</param>
        /// <param name="argument">The s arguments.</param>
        /// <exception cref="RMAppException"></exception>
        private void CreateTaskManagerData(XmlDocument xmlDocument, ref ScheduleDetails scheduleDetails, ref XmlDocument xmlDoc, ref XmlElement objTmpElement, ref XmlElement objArgElement, ref string sConfig, ref string[] argument)
        {
            try
            {
                Dictionary<string, object> dictParams = new Dictionary<string, object>
                {
                    { "taskTypeid", scheduleDetails.TaskTypeId.ToString() }
                };
                string querySQL = "SELECT CONFIG FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = ~taskTypeid~";
                using (DbReader reader = DbFactory.ExecuteReader(this.ConnectionString, querySQL, dictParams))
                {
                    if (reader.Read())
                    {
                        sConfig = reader.GetString("CONFIG");
                        xmlDoc = new XmlDocument();
                        xmlDoc.LoadXml(sConfig);

                        switch (scheduleDetails.TaskTypeId)
                        {
                            case TASK_WPA:
                                this.AddEditWPA(scheduleDetails, xmlDoc, out objTmpElement, out objArgElement);
                                scheduleDetails.Config = xmlDoc.OuterXml;
                                break;
                            case TASK_FINHIST:
                            case TASK_BILL:
                                this.EditFinancialHistory(xmlDocument, scheduleDetails, xmlDoc);
                                scheduleDetails.Config = xmlDoc.OuterXml;
                                break;

                            default:
                                SetDefaultData(ref xmlDocument, ref scheduleDetails, xmlDoc, ref objTmpElement, ref objArgElement, ref argument);
                                string systemModuleName = xmlDocument.SelectSingleNode("//SystemModuleName").InnerText;
                                if (systemModuleName.Equals("custom") && xmlDocument.SelectSingleNode("//customparameter") != null && xmlDocument.SelectSingleNode("//customparameter/Args") != null)
                                {
                                    xmlDoc.DocumentElement.RemoveChild(xmlDoc.DocumentElement.ChildNodes[0]);
                                    XmlNode updatedArguments = xmlDoc.ImportNode(xmlDocument.SelectSingleNode("//customparameter/Args"), true);
                                    xmlDoc.DocumentElement.AppendChild(updatedArguments);

                                    XmlNode taskNode = xmlDoc.SelectSingleNode("Task");
                                    if (taskNode.Attributes.GetNamedItem("CustomTaskType") != null)
                                    {
                                        SetCustomTaskTypeConfig(ref xmlDoc, ref xmlDocument, ref objArgElement, taskNode);
                                    }
                                }
                                this.SetEmailNotificationParameter(scheduleDetails, xmlDoc);
                                this.SetDiaryNotificationParameter(scheduleDetails, xmlDoc);
                                scheduleDetails.Config = xmlDoc.OuterXml;
                                break;
                        }
                    }
                }

                this.SaveSettings(scheduleDetails);
            }
            catch (RMAppException p_objRMExp)
            {
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
            }
        }

        private void SetCustomTaskTypeConfig(ref XmlDocument xmlDoc, ref XmlDocument xmlDocument, ref XmlElement objArgElement, XmlNode taskNode)
        {
            string customTaskType = taskNode.Attributes["CustomTaskType"].Value;
            if (customTaskType.ToUpper() == "EXTRACT")
            {
                objArgElement = (XmlElement)xmlDoc.SelectSingleNode("//Args");
                xmlDoc.DocumentElement.AppendChild(objArgElement);
                ScheduleExtractToolTask(xmlDoc, xmlDocument, objArgElement);
            }
        }
        private void SetDefaultData(ref XmlDocument xmlDocument, ref ScheduleDetails scheduleDetails, XmlDocument xmlDoc, ref XmlElement objTmpElement, ref XmlElement objArgElement, ref string[] argument)
        {
            bool isDataIntegratorJob = CheckDataIntegratorCondition(xmlDocument);
            if (isDataIntegratorJob)
            {
                this.SetArgsNodeXMLForDAJobs(xmlDocument,ref scheduleDetails,ref xmlDoc,ref objTmpElement,ref objArgElement);
            }
            else if (xmlDocument.SelectSingleNode("//TaskNameLabel").InnerText == TASK_DateValidation)
            {
                scheduleDetails = this.CreateDateValidation(xmlDocument, scheduleDetails, xmlDoc, out objTmpElement, out objArgElement);
                scheduleDetails.Config = xmlDoc.OuterXml;
            }
            else if (xmlDocument.SelectSingleNode("//TaskNameLabel").InnerText == TASK_ClaimDeletionTool)
            {
                scheduleDetails = this.CreateClaimDeletionTool(xmlDocument, scheduleDetails, xmlDoc, out objTmpElement, out objArgElement);
                scheduleDetails.Config = xmlDoc.OuterXml;
            }
            else if (xmlDocument.SelectSingleNode("//TaskNameLabel").InnerText == TASK_WordMergeDocToDocx)
            {
                scheduleDetails = this.CreateWordMergeDocToDocx(xmlDocument, scheduleDetails, xmlDoc, out objTmpElement, out objArgElement);
                scheduleDetails.Config = xmlDoc.OuterXml;
            }
            else
            {
                this.SetXmlByModuleName(ref xmlDocument, ref scheduleDetails, xmlDoc, ref objTmpElement, ref objArgElement, ref argument);
            }
        }

        private void SetXmlByModuleName(ref XmlDocument xmlDocument, ref ScheduleDetails scheduleDetails, XmlDocument xmlDoc, ref XmlElement objTmpElement, ref XmlElement objArgElement, ref string[] argument)
        {
            string systemModuleName = xmlDocument.SelectSingleNode("//SystemModuleName").InnerText;
            switch (systemModuleName)
            {
                case TASK_PRINT_SCH_CHECK_BATCH:
                    this.EditPrintCheckBatch(xmlDocument, scheduleDetails, xmlDoc, out objTmpElement, out objArgElement);
                    scheduleDetails.Config = xmlDoc.OuterXml;
                    break;
                case TASK_BATCH_PRINT:
                    this.EditPrintBatchEOB(xmlDocument, xmlDoc, out objTmpElement, out objArgElement);
                    break;
                case TASK_HIST_TRACK:
                    this.EditHistTrack(xmlDocument, xmlDoc, out objTmpElement, out objArgElement);
                    break;
                case TASK_BES:
                    this.EditBES(xmlDocument, xmlDoc, out objTmpElement, out objArgElement);
                    break;
                case TASK_FAS:
                    this.EditFAS(xmlDocument, scheduleDetails, xmlDoc, out objTmpElement, out objArgElement);
                    scheduleDetails.Config = xmlDoc.OuterXml;
                    break;
                case TASK_ELASTIC_SEARCH:
                    this.ScheduleElasticSearchTask(xmlDoc, xmlDocument);
                    scheduleDetails.Config = xmlDoc.OuterXml;
                    break;                
                case TASK_CURRENCY_EXCHANGE_INTERFACE:
                    this.SettingsForSaveCurrencyExchangeInterface(xmlDoc, xmlDocument, ref objTmpElement, ref objArgElement);
                    break;
                case TASK_NOTIFY_DIARY:
                    this.CreateProcessOverviewDiary(xmlDocument, xmlDoc, out objTmpElement, out objArgElement);
                    scheduleDetails.Config = xmlDoc.OuterXml;
                    break;
                case TASK_CLAIM_BALANCING:
                    this.CreateClaimBalancing(xmlDocument, xmlDoc, out objTmpElement, out objArgElement);
                    scheduleDetails.Config = xmlDoc.OuterXml;
                    break;
                case "ImportPackage":
                    this.EditImportPackage(xmlDocument, scheduleDetails, xmlDoc, out objTmpElement, out objArgElement);
                    scheduleDetails.Config = xmlDoc.OuterXml;
                    break;
                case "ImportEOB":
                    this.CreateImportEOB(xmlDocument, xmlDoc, out objTmpElement, out objArgElement);
                    scheduleDetails.Config = xmlDoc.OuterXml;
                    break;
                case TASK_POLICY_SYSTEM_UPDATE:
                    this.CreatePolicySystemUpdate(xmlDocument, xmlDoc, out objTmpElement, out objArgElement);
                    scheduleDetails.Config = xmlDoc.OuterXml;
                    break;
                case TASK_AUTO_MAIL_MERGE:
                    this.CreateAutoMailMerge(xmlDoc, out objTmpElement, out objArgElement);
                    scheduleDetails.Config = xmlDoc.OuterXml;
                    break;
                case TASK_XYBION_MBR:
                    this.CreateXybionMBRXML(xmlDoc, xmlDocument);
                    scheduleDetails.Config = xmlDoc.OuterXml;
                    break;
                case TASK_RESERVE_BALANCE:
                    this.ValidateUserDateFormat(xmlDocument);
                    this.CreateReserveBalanceOption(xmlDoc, xmlDocument);
                    break;
                case TASK_WCRECALC_UTILITY:
                    this.CreateWcRecalcOption(xmlDoc, xmlDocument);
                    break;
                case TASK_EXEC_SUMM:
                    this.CreateExecSummOption(xmlDoc);
                    break;
                case TASK_OSHA:
                    this.CreateOSHA(xmlDoc, out objTmpElement, out objArgElement);
                    break;
                case TASK_PRINT_REGULAR_EOB_BATCH:
                    this.EditPrintBatchEOB(xmlDocument, scheduleDetails, xmlDoc, out objTmpElement, out objArgElement);
                    break;
                case TASK_AUTOFUNDSBATCH:
                    this.EditAutoCheckBatch(xmlDocument, scheduleDetails, xmlDoc, out objTmpElement, out objArgElement);
                    break;
                case TASK_SUBPROAMALI:
                case TASK_VIEWPOST:
                    this.CreatesAmaliViewpostOption(xmlDoc, xmlDocument.SelectSingleNode("//SystemModuleName").InnerText == TASK_SUBPROAMALI ? "subpro" : "VIEWPOST");
                    break;
                case TASK_GMAILSYNC:
                    this.UpdateGmailSyncTask(xmlDoc, ref xmlDocument);
                    break;
                case TASK_DOWNSIZEUTILITY:
                    this.EditDownSizeUtility(xmlDocument, scheduleDetails, xmlDoc, out objTmpElement, out objArgElement);
                    break;
                case TASK_UPSIZEUtility:
                    this.EditUpsizeUtility(xmlDocument, scheduleDetails, xmlDoc, out objTmpElement, out objArgElement);
                    break;
                case TASK_Comments2EnhcNotes:
                    this.SetParameters(xmlDoc, out objTmpElement, out objArgElement);
                    break;
                case TASK_FDFToPDFConverter:
                    this.EditFDFToPDF(xmlDocument, scheduleDetails, xmlDoc, out objTmpElement, out objArgElement);
                    break;
                case TASK_UPDATERECENTEVENTS:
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
                    objArgElement.InnerText = Convert.ToString(this.clientId);
                    objTmpElement.AppendChild(objArgElement);

                    objArgElement = xmlDoc.CreateElement("arg");

                    string sLoginName = xmlDocument.SelectSingleNode("//control[@name='UserId']").InnerText;
                    int iUserId = this.GetUserIdForLoginName(sLoginName);
                    if (iUserId > 0)
                    {
                        objArgElement.InnerText = iUserId.ToString();
                    }
                    else
                    {
                        throw new RMAppException(string.Format(Globalization.GetString("Claims.Application.RMUtilities.TaskManager.SaveOneTimeSettings.UserNameError", this.clientId), sLoginName));
                    }

                    objTmpElement.AppendChild(objArgElement);

                    objArgElement = xmlDoc.CreateElement("arg");
                    objArgElement.InnerText = xmlDocument.SelectSingleNode("//control[@name='RecordId']").InnerText;
                    objTmpElement.AppendChild(objArgElement);
                    break;
                case TASK_DOCTORTF:
                    this.EditDocToRTF(xmlDocument, scheduleDetails, xmlDoc, out objTmpElement, out objArgElement);
                    break;
                case TASK_MERGE_RTFTODOC:
                    this.SetParameters(xmlDoc, out objTmpElement, out objArgElement);
                    break;
                default:
                    int optionsetId = Conversion.ConvertStrToInteger(xmlDocument.SelectSingleNode("//OptionsetId").InnerText);
                    scheduleDetails.OptionsetId = optionsetId;
                    if (xmlDocument.SelectSingleNode("//bParams") != null && xmlDocument.SelectSingleNode("//bParams").InnerText != string.Empty)
                    {
                        objTmpElement = xmlDoc.CreateElement("Args");
                        xmlDoc.DocumentElement.AppendChild(objTmpElement);
                        argument = xmlDocument.SelectSingleNode("//Arguments").InnerText.Trim().Split(' ');
                        for (int count = 0; count < argument.Length; count++)
                        {
                            objArgElement = xmlDoc.CreateElement("arg");
                            objArgElement.InnerText = argument[count];
                            objTmpElement.AppendChild(objArgElement);
                        }
                    }
                    break;
            }
        }

        private void SetImportExtractTasks(XmlDocument inXML, XmlDocument xmlConfig, XmlElement ArgsElement, bool isCustomExtractJob)
        {
            string sTaskTypeName = inXML.SelectSingleNode("//SystemModuleName").InnerText;
            sTaskTypeName = sTaskTypeName.Replace(" ", string.Empty);
            
            string SubTaskValue = inXML.SelectSingleNode("//SubTaskValue").InnerText;
            XmlElement oNode = (XmlElement)xmlConfig.SelectSingleNode("//Task");            
            switch (sTaskTypeName.ToLower())
            {
                case "mbr":
                case "mmsea":
                case "ppy":
                case "pus":
                case "hr_interface":
                case "edi-us":
                    if (SubTaskValue.ToUpper() == "EXTRACT")
                    {
                        oNode.SetAttribute("Name", "ExtractTool");
                        ScheduleExtractToolTask(xmlConfig, inXML, ArgsElement);
                    }
                    else if (SubTaskValue.ToUpper() == "IMPORT")
                    {
                        oNode.SetAttribute("Name", "ImportTools");
                        ScheduleImportToolTask(xmlConfig, ArgsElement);
                    }
                    break;
                case "customimport":
                    oNode.SetAttribute("Name", "ImportTools");
                    ScheduleImportToolTask(xmlConfig, ArgsElement);
                    break;
                case "1099miscnec":
                    oNode.SetAttribute("Name", "ExtractTool");
                    ScheduleExtractToolTask(xmlConfig, inXML, ArgsElement);
                    break;
                case "ivans":
                    oNode.SetAttribute("Name", "Ivans");
                    ScheduleIvansToolTask(xmlConfig, inXML, ArgsElement);
                    break;
                case "custom":
                    if(isCustomExtractJob)
                        ScheduleExtractToolTask(xmlConfig, inXML, ArgsElement);
                    break;
            }
        }

        /// <summary>
        /// Sets the Args xml node for TM config.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        /// <param name="scheduleDetails">The object schedule.</param>
        /// <param name="xmlDoc">The object XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="objArgElement">The object argument element.</param>
        /// <param name="isCustomExtractJob">The isCustomExtractJob.</param>
        /// <param name="updatedArguments">The updatedArguments.</param>
        private void SetArgsNodeXMLForDAJobs(XmlDocument xmlDocument, ref ScheduleDetails scheduleDetails, ref XmlDocument xmlDoc, ref XmlElement objTmpElement, ref XmlElement objArgElement, bool isCustomExtractJob = false, XmlNode updatedArguments = null)
        {
            int optionsetId = Conversion.ConvertStrToInteger(xmlDocument.SelectSingleNode("//OptionsetId").InnerText);
            scheduleDetails.OptionsetId = optionsetId;
            objTmpElement = xmlDoc.CreateElement("Args");
            xmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "di");
            objArgElement.SetAttribute("key", "jobid");
            objArgElement.InnerText = "jobid";
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("key", "optionsetid");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//OptionsetId").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.SetAttribute("key", "clientid");
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);
            while (updatedArguments != null && updatedArguments.ChildNodes.Count > 0 && isCustomExtractJob)
            {
                xmlDoc.DocumentElement.SelectSingleNode("//Args").AppendChild(updatedArguments.SelectNodes("//arg")[0]);
            }
            SetImportExtractTasks(xmlDocument, xmlDoc, objTmpElement, isCustomExtractJob);
            scheduleDetails.Config = xmlDoc.OuterXml;
        }
    }
}