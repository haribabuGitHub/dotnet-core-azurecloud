namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Xml;
    using System.Xml.Linq;
    using Utilities.Infrastructure.PolicySystem;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using DocumentFormat.OpenXml;
    using DocumentFormat.OpenXml.Packaging;
    using DocumentFormat.OpenXml.Spreadsheet;
    using GrapeCity.Documents.Pdf;
    using GrapeCity.Documents.Text;
    using Microsoft.Extensions.Configuration;
    using Conversion = Claims.Common.Conversion;
    using RMConfigurationManager = Claims.Common.RMConfigurationManager;
    using RMConfigurator = Claims.Common.RMConfigurator;

    public class LossCodeMapping
    {
        readonly string m_sConnString;
        private readonly string m_sUserName = string.Empty;
        private readonly string m_sDsnName = string.Empty;
        private readonly int m_iClientId = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        public enum ImportMaping
        {
            SavedSuccessfully = 0,
            DuplicateMappingExists = 1,
            ErrorOccured = 2
        };

        private struct LosstypeStruct
        {
            public bool blnIsRMALossType;
            public string sPSCodeID;
            public string stablname;
            public string sTableId;
            public string sPolicyLOB;
            public string sCvgTypeCode;
        }

        private bool UsePolicyInterface
        {
            get
            {
                Claims.Settings.SysSettings objSettings = new Claims.Settings.SysSettings(m_sConnString,m_iClientId, localConfig, connectionStrings);
                return objSettings.UsePolicyInterface;
            }
        }
      

        public LossCodeMapping(string p_sConnectString, IConfiguration configJson, ConnectionStrings ConnectionStringKeys, int clientId)
        {
            m_sConnString = p_sConnectString;
            localConfig = configJson;
            connectionStrings = ConnectionStringKeys;
            m_iClientId = clientId;
        }
		
        public LossCodeMapping(string p_sConnectString, string sUserName, string sDsnName, IConfiguration configJson, ConnectionStrings ConnectionStringKeys, int clientId)
        {
            m_sConnString = p_sConnectString;
            m_sUserName = sUserName;
            m_sDsnName = sDsnName;
            localConfig = configJson;
            connectionStrings = ConnectionStringKeys;
            m_iClientId = clientId;
        }

        public XmlDocument GetCodeType(XmlDocument p_objXmlDocument, UserLogin objUser)
        {
            XmlDocument objDOM = null;
            XmlElement objElemParent = null;
            XmlElement objElemChild = null;
            XmlElement objElemTemp = null;
            StringBuilder sbSQL = null;
            string sSystemTableName = string.Empty;

            int iUserLangCode = 0;
            int iBaseLangCode = 0;
            bool isBaseLangCode = false;
            bool success;

            SysSettings oSysSettings = null;
            oSysSettings = new SysSettings(m_sConnString, m_iClientId, localConfig, connectionStrings);
            LocalCache objCache = null;
            try
            {
                iUserLangCode = objUser.objUser.NlsCode;
                iBaseLangCode = Conversion.CastToType<int>(localConfig.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0], out success);

                if (int.Equals(iUserLangCode, 0) || int.Equals(iBaseLangCode, iUserLangCode))
                    isBaseLangCode = true;
                sbSQL = new StringBuilder();
                sSystemTableName = p_objXmlDocument.SelectSingleNode("SystemTableName").InnerText;

                

                sbSQL.Append(" SELECT G.SYSTEM_TABLE_NAME, CT.CODE_ID, CT.CODE_DESC, C.SHORT_CODE,  ");
                if (!isBaseLangCode)
                    sbSQL.Append(" UCT.CODE_DESC USER_CODE_DESC  ");
                else
                    sbSQL.Append(" '' USER_CODE_DESC  ");
                sbSQL.Append(" FROM CODES C ");
                sbSQL.Append(" LEFT OUTER JOIN CODES_TEXT CT On C.CODE_ID = CT.CODE_ID And CT.LANGUAGE_CODE = " + iBaseLangCode + " ");
                if (!isBaseLangCode)
                    sbSQL.Append(" LEFT OUTER JOIN CODES_TEXT UCT On C.CODE_ID = UCT.CODE_ID And UCT.LANGUAGE_CODE = " + iUserLangCode + " ");
                sbSQL.Append(" LEFT OUTER JOIN GLOSSARY G ON G.TABLE_ID = C.TABLE_ID ");
                sbSQL.Append(" WHERE UPPER(G.SYSTEM_TABLE_NAME) In (" + sSystemTableName + ") ");
                sbSQL.Append(" And C.DELETED_FLAG <> -1 ");
                sbSQL.Append(" ORDER BY G.SYSTEM_TABLE_NAME, C.SHORT_CODE ");
                objDOM = new XmlDocument();
                objElemParent = objDOM.CreateElement("LossCodeMapping");
                objDOM.AppendChild(objElemParent);
                objElemChild = objDOM.CreateElement("CodeTypes");
                using (DbReader objReader = DbFactory.GetDbReader(m_sConnString, sbSQL.ToString()))
                {
                    while (objReader.Read())
                    {
                        objElemTemp = objDOM.CreateElement("option");
                        objElemTemp.SetAttribute("table_name", Conversion.ConvertObjToStr(objReader.GetValue("SYSTEM_TABLE_NAME")));
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("CODE_ID")));
                        string codedesc = string.IsNullOrEmpty(Convert.ToString((objReader.GetValue("USER_CODE_DESC")))) ? Conversion.ConvertObjToStr(objReader.GetValue("CODE_DESC")) : Conversion.ConvertObjToStr(objReader.GetValue("USER_CODE_DESC"));
                        string displaytext = !string.Equals(Conversion.ConvertObjToStr(objReader.GetValue("CODE_ID")), "-1", StringComparison.OrdinalIgnoreCase) ? Conversion.ConvertObjToStr(objReader.GetValue("SHORT_CODE")) + " - " + codedesc : codedesc;
                        objElemTemp.SetAttribute("option_text", displaytext);
                        objElemChild.AppendChild(objElemTemp);
                    }
                }
                objDOM.FirstChild.AppendChild(objElemChild);

                if ((oSysSettings.UsePolicyInterface) && (oSysSettings.FNOLReserve))
                {
                    XmlElement objElemParentFNOL = null;
                    objElemParentFNOL = objDOM.CreateElement("FNOLReserve");
                    objElemParentFNOL.InnerText = "Yes";
                    objElemParent.AppendChild(objElemParentFNOL);
                }

                XmlElement objElemParentUsePI = null;
                objElemParentUsePI = objDOM.CreateElement("UsePI");
                objElemParentUsePI.InnerText = UsePolicyInterface.ToString();
                objElemParent.AppendChild(objElemParentUsePI);
                XmlElement objEleRmaCarrierPolicySystemType = null;
                objCache = new LocalCache(m_sConnString, m_iClientId, localConfig, connectionStrings);

                objEleRmaCarrierPolicySystemType = objDOM.CreateElement("InternalCarrierPolicyType");
                objEleRmaCarrierPolicySystemType.InnerText = objCache.GetCodeId(CommonFunctions.GetPolicySystemTypeIndicatorText(Constants.POLICY_SYSTEM_TYPE.RMA), "POLICY_SYSTEM_TYPE").ToString();
                objElemParent.AppendChild(objEleRmaCarrierPolicySystemType);

                return objDOM;
            }
            catch (RMAppException p_objEx)
            {

                throw new RMAppException(Globalization.GetString("LossCodeMapping.GetCodeType.Error", m_iClientId), p_objEx);
            }
            finally
            {
                if (objCache != null)
                {
                    objCache.Dispose();
                }
            }
        }

        private StringBuilder GetLossTypeSQL(string sPolicySystemID, bool blnIsRMALossType, string sPSCodeID, string sTableId, int iPolicySystemType, LocalCache objCache, UserLogin objUser)
        {
            StringBuilder sbSQL;
            int iInternalPolicyType = objCache.GetCodeId(CommonFunctions.GetPolicySystemTypeIndicatorText(Constants.POLICY_SYSTEM_TYPE.RMA), "POLICY_SYSTEM_TYPE");

            if (sPolicySystemID.Contains(","))
            {
                if (blnIsRMALossType)
                {
                    sbSQL = GetLossTypeXMLMultiPolicy(sPSCodeID, UsePolicyInterface, sTableId);
                }
                else
                {
                    sbSQL = GetLossTypeXMLMultiPolicyNoLoss(sTableId);
                }
            }
            else
            {
                sbSQL = GetLossTypeXMLSinlePolicy(blnIsRMALossType, sPSCodeID, iInternalPolicyType, iPolicySystemType, sTableId);
            }

            string sTableName = string.Empty;

            foreach (var item in sTableId.Split(','))
            {
                sTableName = !string.IsNullOrEmpty(sTableName) ? sTableName + " , " + objCache.GetTableName(Convert.ToInt32(item))  :  objCache.GetTableName(Convert.ToInt32(item));
            }

            sbSQL = CommonFunctions.PrepareMultilingualQuery(sbSQL.ToString(), sTableName, objUser.objUser.NlsCode, localConfig);


            return sbSQL;
        }
        private StringBuilder GetLossTypeXMLMultiPolicy(string sPSCodeID, bool UsePolicyInterface, string sTableId)
        {
            StringBuilder sbSQL = new StringBuilder();
            sbSQL.Append("    SELECT DISTINCT RS1.CODE_DESC,RS1.SHORT_CODE,RS1.CODE_ID  FROM CODES,");
            sbSQL.Append(" (SELECT CODES_TEXT.CODE_DESC,CODES_TEXT.SHORT_CODE,CODES.CODE_ID,  CODES.TABLE_ID  ,  CODES_TEXT.LANGUAGE_CODE");
            if (UsePolicyInterface && !string.IsNullOrEmpty(sPSCodeID))
            {
                sbSQL.Append(" , PCM.ROW_ID");
            }
            sbSQL.Append(" FROM CODES  ");
            sbSQL.Append(" INNER JOIN CODES_TEXT ON CODES.CODE_ID = CODES_TEXT.CODE_ID  ");

                       
                            if (!string.IsNullOrEmpty(sPSCodeID))
                            {
                                sbSQL.Append(" INNER JOIN POLICY_CODE_MAPPING PCM ON PCM.RMX_CODE_ID = CODES.CODE_ID");
                                sbSQL.Append(" AND PCM.PS_CODE_ID IN ( " + sPSCodeID + " )");
                            }
                                                                                        
                        sbSQL.Append("  AND CODES.DELETED_FLAG = 0");
                        sbSQL.Append(" ) RS1");
                        sbSQL.Append(" ,");
                        sbSQL.Append(" (SELECT CODES_TEXT.CODE_DESC,CODES_TEXT.SHORT_CODE,CODES.CODE_ID, CODES.TABLE_ID, CODES_TEXT.LANGUAGE_CODE");
                      
                            if (!string.IsNullOrEmpty(sPSCodeID))
                            {
                                sbSQL.Append(" , PCM.ROW_ID");
                            }
                                                                                                

                        sbSQL.Append(" FROM CODES  ");
                        sbSQL.Append(" INNER JOIN CODES_TEXT ON CODES.CODE_ID = CODES_TEXT.CODE_ID  ");
                      
                            if (!string.IsNullOrEmpty(sPSCodeID))
                            {
                                sbSQL.Append(" INNER JOIN POLICY_CODE_MAPPING PCM ON PCM.RMX_CODE_ID = CODES.CODE_ID");
                                sbSQL.Append(" AND PCM.PS_CODE_ID IN ( " + sPSCodeID + " )");
                            }
                                                                                                    
                        sbSQL.Append("  AND CODES.DELETED_FLAG = 0");
                        sbSQL.Append(" ) RS2");

            sbSQL.Append(" WHERE RS1.CODE_DESC = RS2.CODE_DESC AND RS1.SHORT_CODE = RS2.SHORT_CODE ");

            if (!string.IsNullOrEmpty(sPSCodeID))
            {
                sbSQL.Append(" AND RS1.ROW_ID <> RS2.ROW_ID  ");
            }

            sbSQL.Append(" AND RS1.CODE_ID=CODES.CODE_ID AND RS1.TABLE_ID = RS2.TABLE_ID AND RS1.LANGUAGE_CODE = RS2.LANGUAGE_CODE AND RS1.TABLE_ID  IN (" + sTableId + " ) AND RS1.LANGUAGE_CODE = 1033  ");
            return sbSQL;
        }
        private StringBuilder GetLossTypeXMLMultiPolicyNoLoss(string sTableId)
        {
            StringBuilder sbSQL = new StringBuilder();
            sbSQL.Append("  SELECT * FROM ( SELECT DISTINCT RS1.* FROM (");
            int iCounter = 1;
            foreach (string sPSTableID in sTableId.Split(','))
            {

                if (iCounter > 1)
                {
                    sbSQL.Append(" INNER JOIN ");
                }

                sbSQL.Append(" (SELECT CODES_TEXT.CODE_DESC,CODES_TEXT.SHORT_CODE,CODES.CODE_ID,  CODES.TABLE_ID  ,  CODES_TEXT.LANGUAGE_CODE FROM CODES   ");
                sbSQL.Append("    INNER JOIN CODES_TEXT ON CODES.CODE_ID = CODES_TEXT.CODE_ID    AND CODES.DELETED_FLAG = 0 WHERE TABLE_ID =" + sPSTableID + ")");
                sbSQL.Append("RS" + iCounter);

                if (iCounter > 1)
                {
                    sbSQL.Append(" ON  RS1.CODE_DESC = RS" + iCounter + ".CODE_DESC AND RS1.SHORT_CODE = RS" + iCounter + ".SHORT_CODE  AND RS1.LANGUAGE_CODE = RS" + iCounter + ".LANGUAGE_CODE");
                }

                iCounter++;

            }
            sbSQL.Append("   ))A,CODES WHERE CODES.CODE_ID = A.CODE_ID");
            return sbSQL;
        }
        private StringBuilder GetLossTypeXMLSinlePolicy(bool blnIsRMALossType, string sPSCodeID, int iInternalPolicyType, int iPolicySystemType, string sTableId)
        {
            StringBuilder sbSQL = new StringBuilder();
            sbSQL.Append(" SELECT CODES_TEXT.CODE_DESC,CODES_TEXT.SHORT_CODE,CODES.CODE_ID  FROM CODES  INNER JOIN CODES_TEXT ON CODES.CODE_ID = CODES_TEXT.CODE_ID ");

            if (blnIsRMALossType && !string.IsNullOrEmpty(sPSCodeID) && (iInternalPolicyType != iPolicySystemType))
                sbSQL.Append(" INNER JOIN POLICY_CODE_MAPPING PCM ON PCM.RMX_CODE_ID = CODES.CODE_ID AND PCM.PS_CODE_ID = " + sPSCodeID);

            sbSQL.Append(" WHERE CODES.TABLE_ID = " + sTableId + " AND CODES_TEXT.LANGUAGE_CODE = 1033  AND CODES.DELETED_FLAG = 0 ");
            return sbSQL;
        }

        
        public XmlDocument GetLossType(XmlDocument p_objXmlDocument, UserLogin objUser)
        {
            LosstypeStruct losstypeStruct;
            int iPolicySystemType = 0;
            string sPolicySystemID = "0";
            bool success = false;
            LocalCache objCache = new LocalCache(m_sConnString, m_iClientId, localConfig, connectionStrings);
            try
            {
                losstypeStruct = new LosstypeStruct();
                XmlElement objLossSysXMLEle = (XmlElement)p_objXmlDocument.SelectSingleNode("//LossCodeMappingAdaptor");
                losstypeStruct.blnIsRMALossType = Convert.ToBoolean(objLossSysXMLEle.GetElementsByTagName("IsRMALossType").Item(0).InnerText);

                sPolicySystemID = objLossSysXMLEle.GetElementsByTagName("PolicySystemID").Item(0).InnerText;
                iPolicySystemType = Conversion.CastToType<int>(objLossSysXMLEle.GetElementsByTagName("PolicySystemType").Item(0).InnerText, out success);
                if (losstypeStruct.blnIsRMALossType)
                {
                    losstypeStruct.sPolicyLOB = Convert.ToString(objLossSysXMLEle.GetElementsByTagName("PolicyLOB").Item(0).InnerText);
                    losstypeStruct.sCvgTypeCode = Convert.ToString(objLossSysXMLEle.GetElementsByTagName("CvgTypeCode").Item(0).InnerText);
                    losstypeStruct.sPSCodeID = Convert.ToString(objLossSysXMLEle.GetElementsByTagName("PSCodeID").Item(0).InnerText);
                }


                losstypeStruct.stablname = ((objLossSysXMLEle.GetElementsByTagName("PolicyLOB") != null) && (objCache.GetShortCode(objCache.GetRelatedCodeId(Conversion.ConvertStrToInteger(objLossSysXMLEle.GetElementsByTagName("PolicyLOB").Item(0).InnerText))) == "WL")) ? "DISABILITY_TYPE" : "LOSS_CODES";
                losstypeStruct.sTableId = GetLossTypeTableIds(objCache, losstypeStruct.stablname, sPolicySystemID, losstypeStruct.blnIsRMALossType, iPolicySystemType);

                return GenerateLossTypeXML(losstypeStruct, UsePolicyInterface, sPolicySystemID, iPolicySystemType, objCache, objUser);

            }
            catch (RMAppException p_objEx)
            {

                throw new RMAppException(Globalization.GetString("LossCodeMapping.GetCodeType.Error", m_iClientId), p_objEx);
            }
            finally
            {
                objCache.Dispose();
            }
        }
        private string GetLossTypeTableIds(LocalCache objCache, string stablname, string sPolicySystemID, bool blnIsRMALossType, int iPolicySystemType)
        {

            string sTableId = Convert.ToString(objCache.GetTableId(stablname));
            if (!blnIsRMALossType)
            {
                if (sPolicySystemID.Contains(","))
                {
                    sTableId = "";
                    foreach (string item in sPolicySystemID.Split(','))
                    {
                        string TempTableid = Convert.ToString(GetTableID(stablname, Convert.ToInt32(item), iPolicySystemType, objCache));
                        sTableId = !string.IsNullOrEmpty(sTableId) ? sTableId + " , " + TempTableid : TempTableid;
                    }
                }
                else
                    sTableId = Convert.ToString(GetTableID(stablname, Convert.ToInt32(sPolicySystemID), iPolicySystemType, objCache));
            }

            return sTableId;
        }
        private XmlDocument GenerateLossTypeXML(LosstypeStruct losstypeStruct, bool UsePolicyInterface, string sPolicySystemID, int ipolicysystemtype, LocalCache cache, UserLogin userLogin)
        {
            XmlDocument objDOM = new XmlDocument();
            XmlElement objElemParent = objDOM.CreateElement("LossCodeMapping");
            objDOM.AppendChild(objElemParent);
            XmlElement objElemChild = objDOM.CreateElement("IsWorkersComp");
            objElemChild.InnerText = string.Equals(losstypeStruct.stablname, "LOSS_CODES") ? "false" : "true";
            objDOM.FirstChild.AppendChild(objElemChild);

            StringBuilder sbSQL = GetLossTypeSQL(sPolicySystemID, losstypeStruct.blnIsRMALossType, losstypeStruct.sPSCodeID, losstypeStruct.sTableId, ipolicysystemtype, cache, userLogin);
            if (losstypeStruct.blnIsRMALossType && UsePolicyInterface)
            {
                bool bFlag = false;
                foreach (var item in losstypeStruct.sPSCodeID.Split(','))
                {
                    bFlag = ShowRecords(losstypeStruct.sTableId, item, losstypeStruct.sPolicyLOB, losstypeStruct.sCvgTypeCode, sPolicySystemID);
                }
                if (!string.IsNullOrEmpty(losstypeStruct.sPSCodeID) && bFlag)
                    GetLossTypeXML(sbSQL, objDOM);
            }
            else
                GetLossTypeXML(sbSQL, objDOM);

            return objDOM;
        }

        private void GetLossTypeXML(StringBuilder sbsql, XmlDocument objDOM)
        {
            XmlElement objElemChild = null;
            XmlElement objElemTemp = null;
                using (DbReader objReader = DbFactory.ExecuteReader(m_sConnString, sbsql.ToString()))
                {
                    objElemChild = objDOM.CreateElement("LossTypes");
                    if (objReader != null)
                    {
                        Dictionary<string, string> dictLossCodes = new Dictionary<string, string>();
                        bool bFlag = false;

                        while (objReader.Read())
                        {
                            if (!string.IsNullOrEmpty(objReader.GetValue("SHORT_CODE").ToString()))
                            {
                                objElemTemp = objDOM.CreateElement("option");
                                objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("CODE_ID")));
                                objElemTemp.SetAttribute("option_text", Conversion.ConvertObjToStr(objReader.GetValue("SHORT_CODE")) + " - " + Conversion.ConvertObjToStr(objReader.GetValue("CODE_DESC")));

                                objElemChild.AppendChild(objElemTemp);
                                if (!dictLossCodes.ContainsKey(Conversion.ConvertObjToStr(objReader.GetValue("SHORT_CODE")) + " - " + Conversion.ConvertObjToStr(objReader.GetValue("CODE_DESC"))))
                                {
                                    dictLossCodes.Add(Conversion.ConvertObjToStr(objReader.GetValue("SHORT_CODE")) + " - " + Conversion.ConvertObjToStr(objReader.GetValue("CODE_DESC")), Conversion.ConvertObjToStr(objReader.GetValue("CODE_ID")));
                                }
                                else
                                {
                                    bFlag = true;
                                    dictLossCodes[(Conversion.ConvertObjToStr(objReader.GetValue("SHORT_CODE"))
                                        + " - "
                                        + Conversion.ConvertObjToStr(objReader.GetValue("CODE_DESC")))] = dictLossCodes[(Conversion.ConvertObjToStr(objReader.GetValue("SHORT_CODE"))
                                        + " - "
                                        + Conversion.ConvertObjToStr(objReader.GetValue("CODE_DESC")))] + "," + Conversion.ConvertObjToStr(objReader.GetValue("CODE_ID"));

                                }
                            }
                        }

                        if (dictLossCodes.Count > 0 && bFlag)
                        {
                            XElement result = new XElement("options",
                                         dictLossCodes.Where(j => j.Value.Contains(",")).Select(i => new XElement("option", new XAttribute("value", i.Value), new XAttribute("option_text", i.Key)))
                                         );

                            objElemChild.InnerXml = string.Join(" ", result.DescendantNodes());
                        }

                    }
                }
                objDOM.FirstChild.AppendChild(objElemChild);
        }
        /// <summary>
        ///  schedule task programmtically when number of import records exceeed threshold value
        /// </summary>
        /// <param name="iFileContentRowId"></param>
        /// <param name="sPolicySystemIds"></param>
        /// <param name="iReplicateFromPolicySystemId"></param>
        /// <param name="bIsReplication"></param>
        
	private bool ScheduleTask(string iFileContentRowId, string sPolicySystemIds, int iReplicateFromPolicySystemId, bool bIsReplication)
        {
            UserLogin objUserLogin = null;
            TaskManager objTaskManager = null;
            string sModule = string.Empty;
            string sReportType = string.Empty;
            string sTMConnectionString = string.Empty;
            int iTimer = 2;

            try
            {
                objUserLogin = new UserLogin(m_sUserName, m_sDsnName, m_iClientId, localConfig, connectionStrings);
                objTaskManager = new TaskManager(objUserLogin, m_iClientId, localConfig, connectionStrings);
                ScheduleDetails objSchedule;
                string sModulename = string.Empty;
                int iTypeId = 0;
                objSchedule = new ScheduleDetails();
                objSchedule.ScheduleState = 1;
                objSchedule.ScheduleTypeId = 1;
                sTMConnectionString = connectionStrings.TaskManagerDataSource;
                string sSql = "SELECT TASK_TYPE_ID  FROM TM_TASK_TYPE  WHERE NAME  = 'Loss Code Mapping' ";

                using (DbReader objRdr = DbFactory.ExecuteReader(sTMConnectionString, sSql))
                {
                    if (objRdr.Read())
                    {
                        iTypeId = Conversion.ConvertObjToInt(objRdr[0], m_iClientId);
                    }
                    else
                    {
                        throw new Exception("TaskNotFound");
                    }
                }
                objSchedule.TaskTypeId = iTypeId;
                objSchedule.IntervalTypeId = 0;
                objSchedule.Interval = 0;
                objSchedule.TrigDirectory = "";
                objSchedule.FinalRunDTTM = "";
                objSchedule.TaskName = "Loss Code Mapping";
                objSchedule.Mon = 0;
                objSchedule.Tue = 0;
                objSchedule.Wed = 0;
                objSchedule.Thu = 0;
                objSchedule.Fri = 0;
                objSchedule.Sat = 0;
                objSchedule.Sun = 0;
                objSchedule.Jan = 0;
                objSchedule.Feb = 0;
                objSchedule.Mar = 0;
                objSchedule.Apr = 0;
                objSchedule.May = 0;
                objSchedule.Jun = 0;
                objSchedule.Jul = 0;
                objSchedule.Aug = 0;
                objSchedule.Sep = 0;
                objSchedule.Oct = 0;
                objSchedule.Nov = 0;
                objSchedule.Dec = 0;
                objSchedule.Config = "<Task Name=\"Import Loss Code Mapping\" cmdline=\"yes\"><Path>LossCodeMappingImport.exe</Path><Args><arg>"
                          + objUserLogin.objRiskmasterDatabase.DataSourceName
                            + "</arg><arg>"
                            + objUserLogin.LoginName
                            + "</arg><arg>"
                            + bIsReplication.ToString()
                             + "</arg><arg>"
                            + iFileContentRowId
                           + "</arg><arg>"
                            + iReplicateFromPolicySystemId.ToString()
                            + "</arg><arg>"
                            + sPolicySystemIds
                            + "</arg><arg type=\"print\">-j jobid></arg>"
                            + "</Args></Task>";

                #region Duplicacy check

                int iAlreadyScheduledCount = 0;
                Regex regex = new Regex(@"^(?<start>.*){(?<driver>Oracle.*)}(?<end>.*)$", RegexOptions.IgnoreCase);
                if (regex.Match(sTMConnectionString).Success)
                {
                    //for Oracle db
                    sSql = "SELECT COUNT(*) FROM TM_SCHEDULE WHERE TO_CHAR(LOWER(CONFIG)) = TO_CHAR(LOWER('" + objSchedule.Config + "'))";
                }
                else
                {
                    //for sql serevr db
                    sSql = "SELECT COUNT(*) FROM TM_SCHEDULE WHERE LOWER(CONFIG) = LOWER('" + objSchedule.Config + "')";
                }
                using (DbReader objRdr = DbFactory.ExecuteReader(sTMConnectionString, sSql))
                {
                    if (objRdr.Read())
                    {
                        Int32.TryParse(objRdr[0].ToString(), out iAlreadyScheduledCount);
                    }
                }
                if (iAlreadyScheduledCount > 0)
                {
                    // the task is already scheduled. Exiting in which case.
                    return false;
                }

                #endregion
                objSchedule.TimeToRun = Conversion.GetTime(DateTime.Now.TimeOfDay.Add(new TimeSpan(0, iTimer, 0)).ToString());
                objSchedule.NextRunDTTM = Conversion.ToDbDateTime(DateTime.Now);
                objSchedule.DayOfMonth = 0;
                objTaskManager.SaveSettings(objSchedule);
                iTimer++;
            }
            catch (Exception e)
            {
                throw new Exception("TaskScheduleException", e.InnerException);
            }

            return true;
        }
        private bool ValidateData(int iPolicyLob, int iCvgTypeCode, int iLossCode, ref string sErrorMsg)
        {
            if (iPolicyLob == 0)
            {
                sErrorMsg = "Policy LOB not found";
                return true;
            }

            if (iCvgTypeCode == 0)
            {
                sErrorMsg = "Coverage Type  not found";
                return true;
            }


            if (iLossCode == 0)
            {
                sErrorMsg = "Loss Code not found";
                return true;
            }
            return false;

        }

        /// <summary>
        /// Save mapping for particular policy system in database
        /// </summary>
        /// <param name="iPolicySystemID"></param>
        /// <param name="sPolicyLob"></param>
        /// <param name="sCvgTypeCode"></param>
        /// <param name="sLossCode"></param>
        /// <param name="bSaveType"></param>
        /// <param name="sErrorMsg"></param>
        /// <returns></returns>
        public ImportMaping SaveMapping(int iPolicySystemID, string sPolicyLob, string sCvgTypeCode, string sLossCode, bool bSaveType, ref string sErrorMsg)
        {
            int iPolicyLob = 0;
            int iCvgTypeCode = 0;
            int iLossCode = 0;
            DbWriter dbWriter = null;
            int iTableId = 0;
            LocalCache objCache = null;
            try
            {
                objCache = new LocalCache(m_sConnString, m_iClientId, localConfig, connectionStrings);

                iPolicyLob = !bSaveType ? objCache.GetCodeId(sPolicyLob, "POLICY_CLAIM_LOB") : Conversion.ConvertStrToInteger(sPolicyLob);

                iCvgTypeCode = !bSaveType ? objCache.GetCodeId(sCvgTypeCode, "COVERAGE_TYPE") : Conversion.ConvertStrToInteger(sCvgTypeCode);
                iTableId = objCache.GetRelatedShortCode(iPolicyLob) == "WL" ? objCache.GetTableId("DISABILITY_TYPE") : objCache.GetTableId("LOSS_CODES");


                if (!bSaveType)
                {
                    iLossCode = objCache.GetRelatedShortCode(iPolicyLob) == "WL" ? objCache.GetCodeId(sLossCode, "DISABILITY_TYPE") : objCache.GetCodeId(sLossCode, "LOSS_CODES");
                    if (ValidateData(iPolicyLob, iCvgTypeCode, iLossCode, ref sErrorMsg))
                    {
                        return ImportMaping.ErrorOccured;
                    }
                }
                else
                {
                    iLossCode = Conversion.ConvertStrToInteger(sLossCode);
                }

                if (CheckDuplicate(iPolicyLob, iCvgTypeCode, iLossCode, iPolicySystemID, iTableId))
                {
                    return ImportMaping.DuplicateMappingExists;
                }

                dbWriter = DbFactory.GetDbWriter(m_sConnString);
                dbWriter.Tables.Add("CVG_LOSS_LOB_MAPPING");
                dbWriter.Fields.Add("ROW_ID", Claims.Common.Utilities.GetNextUID(m_sConnString, "CVG_LOSS_LOB_MAPPING", m_iClientId));
                dbWriter.Fields.Add("POLICY_LOB", iPolicyLob);
                dbWriter.Fields.Add("CVG_TYPE_CODE", iCvgTypeCode);
                dbWriter.Fields.Add("LOSS_CODE", iLossCode);
                dbWriter.Fields.Add("POLICY_SYSTEM_ID", iPolicySystemID);
                dbWriter.Execute();
                return ImportMaping.SavedSuccessfully;

            }
            catch (Exception p_objExp)
            {
                sErrorMsg = (p_objExp.InnerException != null) ? p_objExp.InnerException.Message : p_objExp.Message;
                return ImportMaping.ErrorOccured;
            }
            finally
            {
                if (objCache != null)
                {
                    objCache.Dispose();
                    objCache = null;
                }
            }
        }
        /// <summary>
        /// Checks if duplicate mapping exists for imported codes
        /// </summary>
        /// <param name="iPolicyLob"></param>
        /// <param name="iCvgTypeCode"></param>
        /// <param name="iLossCode"></param>
        /// <param name="iPolicySystemID"></param>
        /// <param name="iTableId"></param>
        /// <returns></returns>
        private bool CheckDuplicate(int iPolicyLob, int iCvgTypeCode, int iLossCode, int iPolicySystemID, int iTableId)
        {
            StringBuilder sbSQL = null;
            LocalCache objCache = null;
            bool success;
            Dictionary<string, string> dictParams = null;
            int iRecordCounts = 0;
            bool bReturnValue = false;
            PolicySystemInterface objPolSystemInterface = null;
            int iPolSysCodeId = 0;
            objPolSystemInterface = new PolicySystemInterface(m_sConnString, m_iClientId, localConfig, connectionStrings);
            objCache = new LocalCache(m_sConnString, m_iClientId, localConfig, connectionStrings);
            iPolSysCodeId = objPolSystemInterface.GetPSMappedCodeIDFromRMXCodeId(iLossCode, objCache.GetTableName(iTableId), "Policy Code mapping doesnot exists", iPolicySystemID.ToString());
            if ((iPolSysCodeId == 0) || (iPolSysCodeId == iLossCode))
            {
                throw new Exception("Policy Code mapping for  code:-  " + objCache.GetShortCode(iLossCode) + "  doesnot exists");//change exception message
            }
            sbSQL = new StringBuilder();
            dictParams = new Dictionary<string, string>();
            sbSQL.Append(" SELECT COUNT(ROW_ID) FROM CVG_LOSS_LOB_MAPPING WHERE LOSS_CODE IN ( ");
            sbSQL.Append(" SELECT RMX_CODE_ID FROM POLICY_CODE_MAPPING WHERE PS_CODE_ID IN(  ");
            sbSQL.Append(" SELECT PS_CODE_ID FROM POLICY_CODE_MAPPING  ");
            sbSQL.AppendFormat(" WHERE RMX_CODE_ID={0} ", "~RMXCODEID~");
            sbSQL.AppendFormat(" AND POLICY_SYSTEM_ID={0} ", "~POLSYSID1~");
            sbSQL.AppendFormat(" AND RMX_TABLE_ID={0} ", "~TABLEID~");
            sbSQL.Append(" )) ");
            sbSQL.AppendFormat(" AND POLICY_LOB={0} ", "~POLLOB~");
            sbSQL.AppendFormat(" AND CVG_TYPE_CODE={0} ", "~CVGCODE~");
            sbSQL.AppendFormat(" AND POLICY_SYSTEM_ID={0} ", "~POLSYSID2~");
            dictParams.Add("RMXCODEID", iLossCode.ToString());
            dictParams.Add("POLSYSID1", iPolicySystemID.ToString());
            dictParams.Add("TABLEID", iTableId.ToString());
            dictParams.Add("POLLOB", iPolicyLob.ToString());
            dictParams.Add("CVGCODE", iCvgTypeCode.ToString());
            dictParams.Add("POLSYSID2", iPolicySystemID.ToString());
            iRecordCounts = Conversion.CastToType<int>(DbFactory.ExecuteScalar(m_sConnString, sbSQL.ToString(), dictParams).ToString(), out success);
            if (iRecordCounts > 0)
                bReturnValue = true;
            else
                bReturnValue = false;
            return bReturnValue;
        }
        

        /// <summary>        
        /// to write pdf with logs
        /// </summary>
        /// <param name="sText"></param>
        /// <returns></returns>
        public string Print(string sText)
        {
            RMConfigurator rmConfigurator = new RMConfigurator(localConfig);
            string sPDFPath = rmConfigurator.TempPath + "\\LossCodeMappingImport\\LossCodeMappingImport" + DateTime.Now.ToString("yyyyMMddHHmmss") + AppDomain.GetCurrentThreadId() + ".pdf";

            PrintWrapper objPrintWrapper = null;
            int marginWidth = 30;
            int marginHeight = 35;
            using (FileStream objMemoryStream = new FileStream(sPDFPath, FileMode.Create))
            {
                objPrintWrapper = new PrintWrapper(m_iClientId, rmConfigurator.UserDataPath);
                objPrintWrapper.StartDoc(false);

                //Print Header
                string sHeaderText = "Loss Code Mapping Import Log - Page "
                    + objPrintWrapper.PageNumber + "                             "
                    + DateTime.Now.ToShortDateString();

                objPrintWrapper.SetFont("Arial", 10);
                objPrintWrapper.SetFontBold(true);
                objPrintWrapper.CurrentY = marginHeight;
                var cr = objPrintWrapper.PrintText(sHeaderText, true, TextAlignment.Center);
                objPrintWrapper.SetFontBold(false);

                //Print Body
                objPrintWrapper.SetDefaultFont(StandardFonts.Courier, 10);
                objPrintWrapper.SetY(cr.Bottom, 30);
                objPrintWrapper.CurrentX = marginWidth;
                objPrintWrapper.PrintText(sText, true);

                objPrintWrapper.EndDoc();
                objPrintWrapper.Save(objMemoryStream);
            }

            byte[] bytes = File.ReadAllBytes(sPDFPath);
            string sFileContent = Convert.ToBase64String(bytes);
            File.Delete(sPDFPath);
            return sFileContent;
        }

        /// <summary>

        /// process the mapping defined for save
        /// </summary>
        /// <param name="sPolicySystemIds"></param>
        /// <param name="oDatatable"></param>
        /// <param name="bIsReplication"></param>
        /// <returns></returns>
        private string SaveImportedMapping(string sPolicySystemIds, DataTable oDatatable, bool bIsReplication)
        {

            string[] sPolicySystemIdArray = sPolicySystemIds.Split(',');
            LocalCache objCache = null;
            ImportMaping iReturnValue = 0;
            StringBuilder objStr = null;
            string policysystemname = string.Empty;
            string sErrorMsg = string.Empty;
            string sFileContent = string.Empty;
            try
            {
                objStr = new StringBuilder();
                objCache = new LocalCache(m_sConnString, m_iClientId, localConfig, connectionStrings);

                foreach (string sPolicySystemId in sPolicySystemIdArray)
                {
                    policysystemname = GetPolicySystemName(Conversion.ConvertStrToInteger(sPolicySystemId));
                    foreach (DataRow dr in oDatatable.Rows)
                    {

                        if (string.IsNullOrEmpty(dr[0].ToString()) && string.IsNullOrEmpty(dr[1].ToString()) && string.IsNullOrEmpty(dr[2].ToString()))
                        {
                            continue;
                        }
                        iReturnValue = SaveMapping(Conversion.ConvertStrToInteger(sPolicySystemId), dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), bIsReplication, ref sErrorMsg);
                        if (!bIsReplication)
                        {
                            BindErrorText(objStr, iReturnValue, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), policysystemname);
                            objStr.AppendLine(sErrorMsg);
                        }
                        else
                        {
                            BindErrorText(objStr, iReturnValue, objCache.GetShortCode(Conversion.ConvertObjToInt(dr[0], m_iClientId)), objCache.GetShortCode(Conversion.ConvertObjToInt(dr[1], m_iClientId)), objCache.GetShortCode(Conversion.ConvertObjToInt(dr[2], m_iClientId)), policysystemname);
                            objStr.AppendLine(sErrorMsg);
                        }
                    }
                }
                if (!string.IsNullOrEmpty(objStr.ToString()))
                {
                    sFileContent = Print(objStr.ToString());
                }

            }
            finally
            {
                if (objCache != null)
                {
                    objCache.Dispose();
                }
            }
            return sFileContent;
        }

        private void BindErrorText(StringBuilder objStr, ImportMaping iReturnValue, string policylob, string coveragetype, string losscode, string policysystem)
        {
            switch (iReturnValue)
            {
                case ImportMaping.DuplicateMappingExists:
                    objStr.AppendLine(" Duplicate mapping exits for Policy LOB :" + policylob + ",  Coverage type :" + coveragetype + " Loss code:" + losscode + " for Policy System " + policysystem);
                    break;
                case UtilitiesAdaptor.LossCodeMapping.ImportMaping.ErrorOccured:
                    objStr.AppendLine(" Error occured while saving  mapping  for Policy LOB :" + policylob + ",  Coverage type :" + coveragetype + " Loss code:" + losscode + " for Policy System " + policysystem);
                    objStr.AppendLine(" Error message :-");
                    break;
            }
        }
        /// <summary>        
        /// get policy system name
        /// </summary>
        /// <param name="iPolicySystemId"></param>
        /// <returns></returns>
        private string GetPolicySystemName(int iPolicySystemId)
        {
            string spolicySystemName = string.Empty;
            try
            {
                spolicySystemName = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(m_sConnString, "SELECT  POLICY_SYSTEM_NAME FROM POLICY_X_WEB WHERE POLICY_SYSTEM_ID=" + iPolicySystemId));
            }
            catch (Exception)
            {
                spolicySystemName = string.Empty;
            }
            return spolicySystemName;
        }
        /// <summary>        
        /// to import mapping
        /// </summary>
        /// <param name="sImportFileContent"></param>
        /// <param name="sPolicySystemIds"></param>
        /// <returns></returns>
        public XmlDocument ImportMapping(string sImportFileContent, string sPolicySystemIds)
        {

            DataTable oDataTable = null;
            int iImportThreshold = 0;
            bool bTaskScheduled = false;
            int iCount = 0;
            byte[] byteArray = null;
            string xlsxFilePath = string.Empty;
            UserLogin objUserLogin = null;
            string sheetName = "rmALossCodeMapping";
            ITempFileInterface objFile = null;
            string sFileContent = string.Empty;


            RMConfigurator rmConfigurator = new RMConfigurator(localConfig);
            string sFilePath = rmConfigurator.TempPath + "\\LossCodeMappingImport";
            string sFileName = string.Empty;

            objUserLogin = new UserLogin(m_sUserName, m_sDsnName, 0, localConfig, connectionStrings);
            sFileName = "ImportFile_" + objUserLogin.UserId + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
            xlsxFilePath = sFilePath + "\\" + sFileName;
            byteArray = Convert.FromBase64String(sImportFileContent);
            iCount = sPolicySystemIds.Split(',').Count();
            objFile = TempFileStorageFactory.CreateInstance(StorageTypeEnumeration.TempStorageType.FileSystem);
            Dictionary<string, string> parms = new Dictionary<string, string>();
            parms.Add("filepath", sFilePath);
            parms.Add("filename", sFileName);
            objFile.Add(parms, byteArray);
            oDataTable = ExtractExcelSheetValuesToDataTable(xlsxFilePath, sheetName);

            XmlDocument objDOM = null;
            XmlElement objElemParent = null;
            XmlElement objElemChild = null;
            objDOM = new XmlDocument();
            objElemParent = objDOM.CreateElement("ImportMapping");

            iImportThreshold = Conversion.ConvertObjToInt(RMConfigurationManager.GetNameValueSectionSettings("PolicyInterface", m_sConnString, m_iClientId, localConfig)["LossCodeMappingTaskManagerImportCount"], m_iClientId);
            if ((oDataTable != null))
            {
                if (((oDataTable.Rows.Count) * iCount) > iImportThreshold)
                {
                    bTaskScheduled = ScheduleTask(sImportFileContent, sPolicySystemIds, 0, false);
                    objElemChild = objDOM.CreateElement("TaskScheduled");
                    objElemChild.InnerText = bTaskScheduled ? "true" : "false";
                    objElemParent.AppendChild(objElemChild);
                }
                else
                {
                    sFileContent = SaveImportedMapping(sPolicySystemIds, oDataTable, false);
                    objElemChild = objDOM.CreateElement("FileContent");
                    objElemChild.InnerText = sFileContent;
                    objElemParent.AppendChild(objElemChild);
                }
            }

            if (File.Exists(xlsxFilePath))
                File.Delete(xlsxFilePath);        

            objDOM.AppendChild(objElemParent);

            return objDOM;
        }


        /// <summary>
        /// replicate mapping of one policy system to another.task is scheduled for this purpose
        /// </summary>
        /// <param name="iParentPolicySystemId"></param>
        /// <param name="sReplicateToPolicySystemIds"></param>
        /// <param name="sFileContent"></param>
        /// <returns></returns>
        public XmlDocument ReplicateMapping(int iParentPolicySystemId, string sReplicateToPolicySystemIds)
        {
            bool bTaskScheduled = false;

            bTaskScheduled = ScheduleTask("0", sReplicateToPolicySystemIds, iParentPolicySystemId, true);

            XmlDocument objDOM = null;
            XmlElement objElemParent = null;
            XmlElement objElemChild = null;

            objDOM = new XmlDocument();
            objElemParent = objDOM.CreateElement("ImportMapping");
            objElemChild = objDOM.CreateElement("TaskScheduled");
            objElemChild.InnerText = bTaskScheduled ? "true" : "false";
            objElemParent.AppendChild(objElemChild);
            objDOM.AppendChild(objElemParent);

            return objDOM;
        }

        /// <summary>        
        /// save import file into database
        /// </summary>
        /// <param name="bFileContent"></param>
        /// <param name="iUserId"></param>
        /// <returns></returns>
        private int SaveFileContent(byte[] bFileContent, int iUserId)
        {
            int iRowId = 0;
            ITempFileInterface objFile = null;
            FileStorageOutPut objOutPut = null;
            Dictionary<string, string> parms = null;
            try
            {
                objFile = TempFileStorageFactory.CreateInstance(StorageTypeEnumeration.TempStorageType.Database);

                parms = new Dictionary<string, string>();
                parms.Add("filename", "LossCodeMappingImport\\TaskMansgerImportFile_" + iUserId + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
                parms.Add("ConnString", m_sConnString);
                objOutPut = objFile.Add(parms, bFileContent);
                if (objOutPut.Success)
                    iRowId = objOutPut.RowId;
            }
            catch (Exception e)
            {
                objFile = null;
                parms = null;
                throw e;
            }

            return iRowId;
        }
        /// <summary>        
        /// export mapping
        /// </summary>
        /// <param name="iPolicySystemId"></param>
        /// <param name="sSessionId"></param>
        /// <returns></returns>
        public XmlDocument ExportMapping(int iPolicySystemId, string sSessionId)
        {
            string sSQL = string.Empty;
            DataSet objDataSet = null;
            string sFileContent = string.Empty;
            BinaryReader objBReader = null;
            MemoryStream objMemoryStream = null;
            FileStream objFileStream = null;
            ArrayList alDataTypes = null;
            string sReportFilePath = string.Empty;
            byte[] excelbytes = null;
            XmlDocument objDOM = null;

            try
            {
                sSQL = " SELECT POL_LOB.SHORT_CODE POLICY_LOB,CVG_CODE.SHORT_CODE COVERAGE_TYPE_CODE,LOSS.SHORT_CODE LOSS_CODE FROM CVG_LOSS_LOB_MAPPING,CODES POL_LOB,CODES CVG_CODE,CODES LOSS WHERE ";
                sSQL = sSQL + " POLICY_LOB=POL_LOB.CODE_ID AND CVG_TYPE_CODE = CVG_CODE.CODE_ID AND LOSS_CODE = LOSS.CODE_ID AND POLICY_SYSTEM_ID=" + iPolicySystemId;

                objDataSet = DbFactory.GetDataSet(m_sConnString, sSQL, m_iClientId);

                if (objDataSet != null)
                {
                    if (objDataSet.Tables.Count > 0)
                    {
                        RMConfigurator rmConfigurator = new RMConfigurator(localConfig);
                        sReportFilePath = rmConfigurator.BasePath + "\\temp\\LossCodeMappingImport\\ExportLossCodeMapping" + "_" + sSessionId + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_temp" + ".xlsx";
                        if (File.Exists(sReportFilePath))
                        {
                            File.Delete(sReportFilePath);
                        }
                        File.Copy(rmConfigurator.BasePath + "\\temp\\LossCodeMappingImport\\" + "ExportLossCodeMappingTemplate.xlsx", sReportFilePath, true);
                        OpenExcelDocument(objDataSet.Tables[0], sReportFilePath, alDataTypes);
                        objFileStream = new FileStream(sReportFilePath, FileMode.Open);
                        objBReader = new BinaryReader(objFileStream);
                        excelbytes = objBReader.ReadBytes((int)objFileStream.Length);
                        objMemoryStream = new MemoryStream(excelbytes);
                        objFileStream.Close();
                        sFileContent = Convert.ToBase64String(objMemoryStream.ToArray());
                        File.Delete(sReportFilePath);
                    }
                }

                
                XmlElement objElemParent = null;
                objDOM = new XmlDocument();
                objElemParent = objDOM.CreateElement("ExportData");
                objElemParent.InnerText = sFileContent;
                objDOM.AppendChild(objElemParent);
            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
                excelbytes = null;

                if (objDataSet != null)
                {
                    objDataSet.Dispose();
                    objDataSet = null;
                }
                if (objBReader != null)
                {
                    objBReader.Close();
                    objBReader = null;
                }

                if (objMemoryStream != null)
                {
                    objMemoryStream.Close();
                    objMemoryStream = null;
                }
                if (objFileStream != null)
                {

                    objFileStream.Close();
                    objFileStream = null;
                }
            }

            return objDOM;


        }
		
        public bool AddNewMapping(XmlDocument p_objInputXMLDoc)
        {
            string sSQL = "";
            XmlElement objLossSysXMLEle = null;
            string sPolLob = string.Empty;
            string sCvgTypeCode = string.Empty;
            string sLossCode = string.Empty;
            bool ReturnFlag = true;

            try
            {
                objLossSysXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//LossCodeMappingAdaptor/AddCode");
                sPolLob = objLossSysXMLEle.GetElementsByTagName("PolLob").Item(0).InnerText;
                sCvgTypeCode = objLossSysXMLEle.GetElementsByTagName("CvgTypeCode").Item(0).InnerText;
                sLossCode = objLossSysXMLEle.GetElementsByTagName("LossCode").Item(0).InnerText;
                if (UsePolicyInterface)
                {
                    string sPolicySystemID = objLossSysXMLEle.GetElementsByTagName("PolicySystemID").Item(0).InnerText;
                    string[] arrsPolicySystemId = sPolicySystemID.Split(',');
                    using (DbConnection objCon = DbFactory.GetDbConnection(m_sConnString))
                    {
                        objCon.Open();

                        foreach (string item in arrsPolicySystemId)
                        {
                            if (!CheckDuplicate(sPolLob, sCvgTypeCode, sLossCode, item))
                            {
                                //Insertion Logic
                                sSQL = "INSERT INTO CVG_LOSS_LOB_MAPPING(ROW_ID,POLICY_LOB,CVG_TYPE_CODE,LOSS_CODE,POLICY_SYSTEM_ID)" +
                                            "VALUES(" + Claims.Common.Utilities.GetNextUID(m_sConnString, "CVG_LOSS_LOB_MAPPING", m_iClientId) + "," + sPolLob + "," + sCvgTypeCode + "," + sLossCode + "," + item + ")";

                                objCon.ExecuteNonQuery(sSQL);
                                ReturnFlag = true;
                            }
                            else
                                ReturnFlag = false;
                        }
                    }
                }
            }
            catch (RMAppException p_objRMExp)
            {
                throw new RMAppException(Globalization.GetString("LossCodeMapping.Save.Error", m_iClientId), p_objRMExp);

            }
            return ReturnFlag;
        }
        private StringBuilder GetMappingSQL(int iUserLangCode, string sPolicyClaimLOB, string sPolicySystemID, string sCodeID, int iCvgTypeCodeID)
        {
            StringBuilder sbSQL = new StringBuilder();
            bool success = false;
            int iBaseLangCode = Conversion.CastToType<int>(localConfig.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0], out success);

            bool isBaseLangCode = int.Equals(iUserLangCode, 0) || int.Equals(iBaseLangCode, iUserLangCode);


            sbSQL.Append("SELECT  ");

            sbSQL.Append("POLICY_SYSTEM_NAME, ");


            sbSQL.Append(" CLLM.ROW_ID, PL.SHORT_CODE AS POLICY_LOB_ST, PL.CODE_DESC AS POLICY_LOB, ");

            sbSQL.Append(!isBaseLangCode ? " UPL.CODE_DESC AS USER_POLICY_LOB,  " : " '' USER_POLICY_LOB,  ");
            sbSQL.Append(" CTC.SHORT_CODE AS CVG_TYPE_CODE_ST, CTC.CODE_DESC AS CVG_TYPE_CODE,");

            sbSQL.Append(!isBaseLangCode ? " UCTC.CODE_DESC AS USER_CVG_TYPE_CODE,   " : "  '' USER_CVG_TYPE_CODE,  ");

            sbSQL.Append(" LC.SHORT_CODE AS LOSS_CODE_ST, LC.CODE_DESC AS LOSS_CODE, ");

            sbSQL.Append(!isBaseLangCode ? "  ULC.CODE_DESC AS USER_LOSS_CODE,   " : "  '' USER_LOSS_CODE,  ");


            sbSQL.Append(" PCT.SHORT_CODE AS POINT_LOSS_CODE_ST, PCT.CODE_DESC AS POINT_LOSS_CODE, ");

            sbSQL.Append(!isBaseLangCode ? "  UPCT.CODE_DESC AS USER_POINT_LOSS_CODE,   " : "  '' USER_POINT_LOSS_CODE, ");


            sbSQL.Append(" CLLM.POLICY_LOB AS POLICY_LOB_ID, CLLM.CVG_TYPE_CODE AS CVG_TYPE_CODE_ID, CLLM.LOSS_CODE AS LOSS_CODE_ID ");

            sbSQL.Append(" FROM CVG_LOSS_LOB_MAPPING CLLM ");

            sbSQL.Append(" INNER JOIN POLICY_X_WEB PXW ON PXW.POLICY_SYSTEM_ID = CLLM.POLICY_SYSTEM_ID ");
            sbSQL.Append(" INNER JOIN CODES_TEXT PL ON PL.CODE_ID = CLLM.POLICY_LOB AND PL.LANGUAGE_CODE = " + iBaseLangCode);
            sbSQL.Append(" INNER JOIN CODES_TEXT CTC ON CTC.CODE_ID = CLLM.CVG_TYPE_CODE AND CTC.LANGUAGE_CODE = " + iBaseLangCode);
            sbSQL.Append(" INNER JOIN CODES_TEXT LC ON LC.CODE_ID = CLLM.LOSS_CODE AND LC.LANGUAGE_CODE = " + iBaseLangCode);

            sbSQL.Append(" LEFT OUTER JOIN POLICY_CODE_MAPPING PCM ON PCM.RMX_CODE_ID = LC.CODE_ID");

            sbSQL.Append(" AND CLLM.POLICY_SYSTEM_ID = PCM.POLICY_SYSTEM_ID");
            sbSQL.Append(" LEFT OUTER JOIN CODES_TEXT PCT ON PCT.CODE_ID = PCM.PS_CODE_ID AND PCT.LANGUAGE_CODE = " + iBaseLangCode);

            if (!isBaseLangCode)
            {
                sbSQL.Append(" LEFT OUTER JOIN CODES_TEXT UPL ON UPL.CODE_ID = CLLM.POLICY_LOB AND UPL.LANGUAGE_CODE = " + iUserLangCode);
                sbSQL.Append(" LEFT OUTER JOIN CODES_TEXT UCTC ON UCTC.CODE_ID = CLLM.CVG_TYPE_CODE AND UCTC.LANGUAGE_CODE = " + iUserLangCode);
                sbSQL.Append(" LEFT OUTER JOIN CODES_TEXT ULC ON ULC.CODE_ID = CLLM.LOSS_CODE AND ULC.LANGUAGE_CODE = " + iUserLangCode);

                sbSQL.Append(" LEFT OUTER JOIN CODES_TEXT UPCT ON UPCT.CODE_ID = PCM.PS_CODE_ID AND UPCT.LANGUAGE_CODE = " + iUserLangCode);

            }
            sbSQL.Append(" WHERE CLLM.POLICY_LOB = " + sPolicyClaimLOB + " ");
            sbSQL.Append(" AND CLLM.POLICY_SYSTEM_ID IN ( " + sPolicySystemID + " ) ");

            if (!int.Equals(iCvgTypeCodeID, -1))
                sbSQL.Append(" AND CLLM.CVG_TYPE_CODE = " + iCvgTypeCodeID);

            if (!string.Equals(sCodeID, "-1"))
                sbSQL.Append(" AND PCT.CODE_ID IN ( " + sCodeID + " )");

            sbSQL.Append(" ORDER BY PL.CODE_DESC, CTC.CODE_DESC, LC.CODE_DESC");

            return sbSQL;
        }
        public XmlDocument GetAllMapping(XmlDocument p_objInputXMLDoc, UserLogin objUser)
        {
            string sHiddenKey = "";
            string sPolicyClaimLOB = "";
            XmlElement objElemTemp = null;
            string sLossCodeString = string.Empty;
            string sPolicySystemID = null;
            int iCvgTypeCodeID = 0;
            string sCodeID = string.Empty;

            bool success;
            try
            {

                sPolicyClaimLOB = p_objInputXMLDoc.SelectSingleNode("//PolLob") != null ? p_objInputXMLDoc.SelectSingleNode("//PolLob").InnerText : string.Empty;

                sPolicySystemID = p_objInputXMLDoc.SelectSingleNode("//PolicySystemID") != null ? p_objInputXMLDoc.SelectSingleNode("//PolicySystemID").InnerText : string.Empty;

                iCvgTypeCodeID = p_objInputXMLDoc.SelectSingleNode("//CvgTypeCodeID") != null ? Conversion.CastToType<int>(p_objInputXMLDoc.SelectSingleNode("//CvgTypeCodeID").InnerText, out success) : 0;

                sCodeID = p_objInputXMLDoc.SelectSingleNode("//CodeID") != null ? p_objInputXMLDoc.SelectSingleNode("//CodeID").InnerText : string.Empty;

                using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnString, GetMappingSQL(objUser.objUser.NlsCode, sPolicyClaimLOB, sPolicySystemID, sCodeID, iCvgTypeCodeID).ToString()))
                {
                    while (objDbReader.Read())
                    {
                        objElemTemp = p_objInputXMLDoc.CreateElement("MappedCodes");

                        objElemTemp.SetAttribute("RowID", Convert.ToString(objDbReader.GetValue("ROW_ID")));

                        string policylob = string.IsNullOrEmpty(Convert.ToString(objDbReader.GetValue("USER_POLICY_LOB"))) ? string.Concat(Convert.ToString(objDbReader.GetValue("POLICY_LOB_ST")), " - ", Convert.ToString(objDbReader.GetValue("POLICY_LOB"))) : string.Concat(Convert.ToString(objDbReader.GetValue("POLICY_LOB_ST")), " - ", Convert.ToString(objDbReader.GetValue("USER_POLICY_LOB")));

                        objElemTemp.SetAttribute("PolicyLob", policylob);

                        string cvgtypecode = string.IsNullOrEmpty(Convert.ToString(objDbReader.GetValue("USER_CVG_TYPE_CODE"))) ? string.Concat(Convert.ToString(objDbReader.GetValue("CVG_TYPE_CODE_ST")), " - ", Convert.ToString(objDbReader.GetValue("CVG_TYPE_CODE"))) : string.Concat(Convert.ToString(objDbReader.GetValue("CVG_TYPE_CODE_ST")), " - ", Convert.ToString(objDbReader.GetValue("USER_CVG_TYPE_CODE")));

                        objElemTemp.SetAttribute("CvgTypeCode", cvgtypecode);
                        sLossCodeString = string.IsNullOrEmpty(Convert.ToString(objDbReader.GetValue("USER_LOSS_CODE"))) ? string.Concat(Convert.ToString(objDbReader.GetValue("LOSS_CODE_ST")), " - ", Convert.ToString(objDbReader.GetValue("LOSS_CODE"))) : string.Concat(Convert.ToString(objDbReader.GetValue("LOSS_CODE_ST")), " - ", Convert.ToString(objDbReader.GetValue("USER_LOSS_CODE")));

                        objElemTemp.SetAttribute("PolicyName", Conversion.ConvertObjToStr(objDbReader.GetValue("POLICY_SYSTEM_NAME")));

                        sLossCodeString = string.IsNullOrEmpty(Convert.ToString(objDbReader.GetValue("USER_POINT_LOSS_CODE"))) ? string.Concat(sLossCodeString, " (", Convert.ToString(objDbReader.GetValue("POINT_LOSS_CODE_ST")), " - ", Convert.ToString(objDbReader.GetValue("POINT_LOSS_CODE")), ")") : string.Concat(sLossCodeString, " (", Convert.ToString(objDbReader.GetValue("POINT_LOSS_CODE_ST")), " - ", Convert.ToString(objDbReader.GetValue("USER_POINT_LOSS_CODE")), ")");

                        objElemTemp.SetAttribute("LossCode", sLossCodeString);

                        sHiddenKey = Convert.ToString(objDbReader.GetValue("POLICY_LOB_ID")) + Convert.ToString(objDbReader.GetValue("CVG_TYPE_CODE_ID")) + Convert.ToString(objDbReader.GetValue("LOSS_CODE_ID"));
                        objElemTemp.SetAttribute("HiddenKey", sHiddenKey);
                        p_objInputXMLDoc.FirstChild.AppendChild(objElemTemp);
                    }
                }
                return p_objInputXMLDoc;
            }
            catch (RMAppException p_objRMExp)
            {
                throw new RMAppException(Globalization.GetString("LossCodeMapping.Save.Error", m_iClientId), p_objRMExp);

            }

        }

        public bool DeleteCodeMapping(XmlDocument p_objXmlDocument)
        {
            string sRowId = string.Empty;
            XmlElement objElm = null;
            DbConnection objConn = null;
            DbConnection objConn1 = null;
            DbReader objReader = null;
            string sSQL = string.Empty;
            string sbSQL = string.Empty;
            string sSQL1 = string.Empty;
            string sLossID = string.Empty;
            try
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//DeletedCode");
                if (objElm != null)
                    sRowId = objElm.InnerText;

                objConn = DbFactory.GetDbConnection(m_sConnString);
                objConn.Open();

                if (sRowId != "")
                {
                    sSQL = "DELETE FROM CVG_LOSS_LOB_MAPPING  WHERE ROW_ID IN(" + sRowId + ")";
                }
                objConn.ExecuteNonQuery(sSQL);
                if (sRowId != "")
                {
                    sbSQL = "SELECT LOSS_RSV_ROW_ID FROM LOSS_RESERVE_MAPPING WHERE CVG_LOS_LOB_ROWID IN (" + sRowId + ")";
                }

                objReader = DbFactory.GetDbReader(m_sConnString, sbSQL.ToString());
                while (objReader.Read())
                {

                    sLossID = Conversion.ConvertObjToStr(objReader.GetValue("LOSS_RSV_ROW_ID"));
                    if (sLossID != string.Empty)
                    {
                        sSQL1 = "DELETE FROM LOSS_RESERVE_MAPPING  WHERE LOSS_RSV_ROW_ID IN(" + sLossID + ")";
                        objConn1 = DbFactory.GetDbConnection(m_sConnString);
                        objConn1.Open();
                        objConn1.ExecuteNonQuery(sSQL1);
                    }
                }
                return true;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LossCodeMapping.Delete.Error",m_iClientId), p_objEx);
            }
            finally
            {
                objElm = null;
                if (objConn != null)
                {
                    objConn.Dispose();
                    objConn = null;
                }
				if (objConn1 != null)
                {
                    objConn1.Dispose();
                    objConn1 = null;
                }
            }
        }

        public bool AddReserveNewMapping(XmlDocument p_objInputXMLDoc, out string sError)
        {
            string sSQL = "";
            string sSQLReserve = "";
            DbConnection objCon = null;
            DbConnection objConn = null;
            XmlElement objLossSysXMLEle = null;
            string sPolLob = string.Empty;
            string sCvgTypeCode = string.Empty;
            string sLossCode = string.Empty;
            string sReserveType = string.Empty;
            string sReserveAmount = string.Empty;
            string sCoverageLossLOBID = string.Empty;
            int iReserveCount = 0;
          
            try
            {
                
                objLossSysXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//LossCodeMappingAdaptor/AddCode");
                
                sReserveType = objLossSysXMLEle.GetElementsByTagName("ReserveType").Item(0).InnerText;
                sReserveAmount = objLossSysXMLEle.GetElementsByTagName("ReserveAmount").Item(0).InnerText;
                sCoverageLossLOBID = objLossSysXMLEle.GetElementsByTagName("CoverageLossLOBID").Item(0).InnerText;

                if (string.IsNullOrEmpty(sReserveAmount))
                {
                        sReserveAmount = "0.00";
                }

                sSQLReserve = "SELECT COUNT(*) FROM LOSS_RESERVE_MAPPING WHERE CVG_LOS_LOB_ROWID = " + sCoverageLossLOBID + "AND RESERVE_TYPE = " + sReserveType;

                objConn = DbFactory.GetDbConnection(m_sConnString);
                objConn.Open();
                iReserveCount = Conversion.ConvertObjToInt(objConn.ExecuteScalar(sSQLReserve), m_iClientId);

                if (iReserveCount == 0)
                {
                    sSQL = "INSERT INTO LOSS_RESERVE_MAPPING(LOSS_RSV_ROW_ID,CVG_LOS_LOB_ROWID,RESERVE_TYPE,RESERVE_AMOUNT)" +
                            "VALUES(" + Claims.Common.Utilities.GetNextUID(m_sConnString, "LOSS_RESERVE_MAPPING", m_iClientId) + "," + sCoverageLossLOBID + "," + sReserveType + "," + sReserveAmount + ")";
                    objCon = DbFactory.GetDbConnection(m_sConnString);
                    objCon.Open();
                    objCon.ExecuteNonQuery(sSQL);
                    sError = string.Empty;
                }
                else
                {
                    sError = "Reserve Already Exist";
                }

                return true;
            }
            catch (RMAppException p_objRMExp)
            {
                throw new RMAppException(Globalization.GetString("LossCodeMapping.Save.Error",m_iClientId), p_objRMExp);

            }
            catch (Exception p_objExp)
            {
                throw p_objExp;
            }
            finally
            {
                if (objCon != null)
                {
                    objCon.Dispose();
                    objCon = null;
                }
                    if (objConn != null)
                    {
                        objConn.Dispose();
                        objCon = null;
                    }
                    if (objLossSysXMLEle != null)
                    {
                        objLossSysXMLEle = null;
                    }
            }
        }
        public XmlDocument GetReserveMapping(XmlDocument p_objXmlDocument)
        {
            string sSQL = "";
            XmlElement objElm = null;
            XmlElement objReserveNode = null;
            XmlElement objElemTemp = null;
            DbReader objDbReader = null;
            LocalCache objCache = null;
            string sCoverageLossLOBID = string.Empty;
            try
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//LossCodeMappingAdaptor/AddCode");
             
                sCoverageLossLOBID = objElm.GetElementsByTagName("CoverageLossID").Item(0).InnerText;
                objReserveNode = (XmlElement)p_objXmlDocument.CreateNode(XmlNodeType.Element, "ReserveList", "");
                sSQL = "SELECT LOSS_RSV_ROW_ID,CVG_LOS_LOB_ROWID,RESERVE_TYPE,RESERVE_AMOUNT FROM LOSS_RESERVE_MAPPING WHERE CVG_LOS_LOB_ROWID = " + sCoverageLossLOBID;
                objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL);
                while (objDbReader.Read())
                {
                    objCache = new LocalCache(m_sConnString, m_iClientId, localConfig, connectionStrings);
                    objElemTemp = p_objXmlDocument.CreateElement("Reserve");

                    objElemTemp.SetAttribute("LossReserveID", Conversion.ConvertObjToStr(objDbReader.GetValue("LOSS_RSV_ROW_ID")));
                    objElemTemp.SetAttribute("CovgLossLOBID", Conversion.ConvertObjToStr(objDbReader.GetValue("CVG_LOS_LOB_ROWID")));
                    objElemTemp.SetAttribute("ReserveType", objCache.GetCodeDesc(Conversion.ConvertObjToInt(objDbReader.GetValue("RESERVE_TYPE"), m_iClientId)));
                    objElemTemp.SetAttribute("ReserveAmount", Conversion.ConvertObjToStr(objDbReader.GetValue("RESERVE_AMOUNT")));
                  
                    objReserveNode.AppendChild(objElemTemp);
                    
                }

                p_objXmlDocument.FirstChild.AppendChild(objReserveNode);

                return p_objXmlDocument;
            }
            catch (RMAppException p_objRMExp)
            {
                throw new RMAppException(Globalization.GetString("LossCodeMapping.Save.Error",m_iClientId), p_objRMExp);

            }
            catch (Exception p_objExp)
            {
                throw p_objExp;
            }
            finally
            {

                if (objElm != null)
                    objElm = null;
            }
        }

      
        private bool CheckDuplicate(string sPolicyLob, string sCvgTypeCode, string sLossCode, string iPolicySystemID)
        {
            bool blnReturn = false;
            StringBuilder sbSQL = null;
            int iRecordCounts = 0;
            bool success;
            Dictionary<string, string> dictParams = null;

            try
            {
                sbSQL = new StringBuilder();
                dictParams = new Dictionary<string, string>();
                sbSQL.Append(" SELECT COUNT(*) AS RECORD_COUNTS FROM CVG_LOSS_LOB_MAPPING");
                sbSQL.AppendFormat(" WHERE POLICY_LOB={0} ", "~POLICYLOB~");
                sbSQL.AppendFormat(" AND CVG_TYPE_CODE={0} ", "~CVGTYPECODE~");
                sbSQL.AppendFormat(" AND LOSS_CODE={0} ", "~LOSSCODE~");
                sbSQL.AppendFormat(" AND POLICY_SYSTEM_ID={0} ", "~POLICYSYSTEMID~");

                dictParams.Add("POLICYLOB", sPolicyLob);
                dictParams.Add("CVGTYPECODE", sCvgTypeCode);
                dictParams.Add("LOSSCODE", sLossCode);
                dictParams.Add("POLICYSYSTEMID", iPolicySystemID.ToString());

                iRecordCounts = Conversion.CastToType<int>(DbFactory.ExecuteScalar(m_sConnString, sbSQL.ToString(), dictParams).ToString(), out success);
                if (iRecordCounts > 0)
                    blnReturn = true;

                return blnReturn;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LossCodeMapping.Save.Error",m_iClientId), p_objEx);
            }
            finally
            {
                dictParams = null;
            }
        }
        private int GetTableID(string strTableName, int intPolicySystemID, int intPolicySystemTypeID, LocalCache objCache)
        {
            int iTableId = 0;
            int iMultipleRelationship = 0;
            string sTablePrefix = string.Empty;
            bool success;

            Dictionary<string, string> dictParams = null;
            try
            {
                dictParams = new Dictionary<string, string>();
                iTableId = objCache.GetTableId(strTableName);

                if (UsePolicyInterface)         
                {
                    dictParams.Add("POLICYSYSTEMID", intPolicySystemID.ToString());
                    sTablePrefix = DbFactory.ExecuteScalar(m_sConnString, string.Format("SELECT TABLE_PREFIX FROM POLICY_X_WEB WHERE POLICY_SYSTEM_ID={0}", "~POLICYSYSTEMID~"), dictParams).ToString();

                   
                    dictParams.Clear();
                    dictParams.Add("TABLEID", iTableId.ToString());
                    dictParams.Add("POLICYSYSTEMTYPEID", intPolicySystemTypeID.ToString());
                    iMultipleRelationship = Conversion.CastToType<int>(DbFactory.ExecuteScalar(m_sConnString, string.Format("SELECT MULTIPLE_RELATIONSHIP FROM PS_MAP_TABLES WHERE RMX_TABLE_ID={0} AND POLICY_SYSTEM_TYPE_ID={1}", "~TABLEID~", "~POLICYSYSTEMTYPEID~"), dictParams).ToString(), out success);
                    if ( iMultipleRelationship == 0)
                         
                        iTableId = objCache.GetTableId(string.Concat(sTablePrefix, "_", strTableName));
                    else
                        
                        iTableId = objCache.GetTableId(string.Concat(sTablePrefix, "_", strTableName, "(M)"));
                }
                return iTableId;
            }
            catch (Exception p_objEx)
            {
                throw p_objEx;
            }
            finally
            {
                dictParams = null;
            }
        }
        private bool ShowRecords(string iTableId, string sPSCodeID, string sPolicyLOB, string sCVGTypeCode, string iPolicySystemID)
        {
            bool blnShowRecords = true;
            StringBuilder sbSQL = null;
            int iRecordCounts = 0;
            bool success;
          
            try
            {
                sbSQL = new StringBuilder();
                

                sbSQL.Append(" SELECT COUNT(*) AS RECORD_COUNTS FROM CODES");
                sbSQL.Append(" INNER JOIN CODES_TEXT ON CODES.CODE_ID = CODES_TEXT.CODE_ID ");
                sbSQL.Append(" INNER JOIN POLICY_CODE_MAPPING PCM ON PCM.RMX_CODE_ID = CODES.CODE_ID ");
                sbSQL.AppendFormat(" AND PCM.PS_CODE_ID={0} ", sPSCodeID);
                sbSQL.AppendFormat(" AND PCM.POLICY_SYSTEM_ID IN ( {0} ) ", iPolicySystemID.ToString());
                sbSQL.Append(" INNER JOIN CVG_LOSS_LOB_MAPPING CLLM ON CLLM.LOSS_CODE = CODES.CODE_ID AND ");
                sbSQL.AppendFormat(" CLLM.POLICY_LOB={0} ", sPolicyLOB);
                sbSQL.AppendFormat(" AND CLLM.CVG_TYPE_CODE={0} ", sCVGTypeCode);
                sbSQL.AppendFormat(" AND CLLM.POLICY_SYSTEM_ID IN ( {0} ) ", iPolicySystemID.ToString());
                sbSQL.AppendFormat(" WHERE CODES.TABLE_ID IN ( {0} )", iTableId.ToString());
                sbSQL.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033 ");

             

                iRecordCounts = Conversion.CastToType<int>(DbFactory.ExecuteScalar(m_sConnString, sbSQL.ToString()).ToString(), out success);
                if (iRecordCounts > 0)
                    blnShowRecords = false;

                return blnShowRecords;
            }
            catch (Exception p_objEx)
            {
                throw p_objEx;
            }
            finally
            {
                
            }
        }

        public XmlDocument GetPolicySystems(UserLogin userLogin, LocalCache objCache, bool includeinternalpolicysystem=false)
        {
            XmlDocument objXmlDocument = new XmlDocument();
            XmlElement objOptionXmlElement = null;
            XmlElement objRootElement = null;
            string sSQL = string.Empty;
            DbReader objDbReader = null;
            bool isRecordsFound = false;
            string sValue = string.Empty;
            string sPolSysTypeCd = string.Empty;
            int p_iDefaultPolicyId = 0;
            SysSettings oSysSettings = null;
            sSQL = "SELECT POLICY_X_WEB.POLICY_SYSTEM_ID,POLICY_X_WEB.POLICY_SYSTEM_NAME,POLICY_X_WEB.DEFAULT_POL_FLAG,POLICY_X_WEB.POLICY_SYSTEM_CODE,POLICY_X_WEB.CLIENTFILE_FLAG, POLICY_X_WEB.LOC_COMPNY,MASTER_COMPANY, CODES.SHORT_CODE FROM POLICY_X_WEB LEFT JOIN CODES ON POLICY_X_WEB.POLICY_SYSTEM_CODE = CODES.CODE_ID ";
            if (!includeinternalpolicysystem)
            {
                sSQL = sSQL + "  WHERE POLICY_SYSTEM_CODE != " + objCache.GetCodeId(CommonFunctions.GetPolicySystemTypeIndicatorText(Claims.Db.Constants.POLICY_SYSTEM_TYPE.RMA), "POLICY_SYSTEM_TYPE");
            }

            sSQL = sSQL + "    ORDER BY DEFAULT_POL_FLAG,POLICY_SYSTEM_NAME ";
            objDbReader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, sSQL);
            objRootElement = objXmlDocument.CreateElement("PolicySystemList");
            objXmlDocument.AppendChild(objRootElement);

            while (objDbReader.Read())
            {
                isRecordsFound = true;
                objOptionXmlElement = objXmlDocument.CreateElement("option");
                sPolSysTypeCd = objCache.GetShortCode(Conversion.ConvertObjToInt(objDbReader.GetValue(3), userLogin.ClientId));
                sValue = Conversion.ConvertObjToStr(objDbReader.GetValue(0)) + "|" + Conversion.ConvertObjToStr(objDbReader.GetValue(4))
                        + "|" + Conversion.ConvertObjToStr(objDbReader.GetValue(5)) + "|" + Conversion.ConvertObjToStr(objDbReader.GetValue(6))
                         + "|" + Conversion.ConvertObjToStr(objDbReader.GetValue(7)).ToUpper()
                         + "|" + sPolSysTypeCd + "|" + Conversion.ConvertObjToStr(objDbReader.GetValue(3));
                objOptionXmlElement.SetAttribute("value", Conversion.ConvertObjToStr(objDbReader.GetValue(0)));
                objOptionXmlElement.SetAttribute("policy_system_type", Conversion.ConvertObjToStr(objDbReader.GetValue(3)));
                objOptionXmlElement.SetAttribute("default_policy_flag", Convert.ToString(objDbReader.GetInt16("DEFAULT_POL_FLAG")));
                objOptionXmlElement.SetAttribute("cf_lc_value", sValue);
                objOptionXmlElement.InnerText = Conversion.ConvertObjToStr(objDbReader.GetValue(1));
                objRootElement.AppendChild(objOptionXmlElement);
                objOptionXmlElement = null;
                if (Conversion.ConvertObjToBool(objDbReader.GetValue("DEFAULT_POL_FLAG"), 0))
                {
                    p_iDefaultPolicyId = Conversion.ConvertObjToInt(objDbReader.GetValue(0), userLogin.ClientId);
                }

                oSysSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, this.localConfig, userLogin.ConnectionStrings);
                objRootElement.SetAttribute("NoRequiredField", oSysSettings.NoReqFieldsForPolicySearch.ToString());
                objRootElement.SetAttribute("ClaimEventSetting", oSysSettings.PolicyCvgType.ToString());
                objRootElement.SetAttribute("POINTCodeId", objCache.GetCodeId("POINT", "POLICY_SYSTEM_TYPE").ToString());
            }

            if (!isRecordsFound)
            {
                throw new RMAppException(Globalization.GetString("PolicySystemInterface.GetPolicySystemList.NoPolicySystemsDefined", userLogin.ClientId));
            }

            return objXmlDocument;
        }


        #region ExcelWrite
        /// <summary>

        /// </summary>
        /// <param name="dt"></param>
        /// <param name="xlsxFilePath"></param>
        /// <param name="xlsxReportTitle"></param>
        /// <param name="alDataTypes"></param>
        private void OpenExcelDocument(DataTable dt, string xlsxFilePath, ArrayList alDataTypes)
        {
            UInt32Value iCurrencyStyleId;
            using (SpreadsheetDocument myWorkbook = SpreadsheetDocument.Open(xlsxFilePath, true))
            {
                WorkbookPart workbookPart = myWorkbook.WorkbookPart;
                Stylesheet styleSheet = workbookPart.WorkbookStylesPart.Stylesheet;
                iCurrencyStyleId = createCellFormat(styleSheet, null, null, UInt32Value.FromUInt32(7));
                InsertValuesInSheets("rmALossCodeMapping", workbookPart, dt, iCurrencyStyleId, alDataTypes);
                workbookPart.Workbook.Save();
            }
        }
        private WorksheetPart GetWorksheet(string sheetName, WorkbookPart workbookPart)
        {
            WorksheetPart worksheetPart = null;
            if (!string.IsNullOrEmpty(sheetName))
            {
                Sheet ss = workbookPart.Workbook.Descendants<Sheet>().FirstOrDefault<Sheet>(s => s.Name == sheetName);
                worksheetPart = (WorksheetPart)workbookPart.GetPartById(ss.Id);
            }
            else
            {
                worksheetPart = workbookPart.WorksheetParts.FirstOrDefault();
            }
            return worksheetPart;
        }
        private void ParseCell(Row excelrow, DataRow dataRow, DataColumnCollection dataColumn)
        {
            Cell cell = null;
            var cells = excelrow.Descendants<Cell>().ToList();
            for (int colIndexInTable = 0; colIndexInTable < dataColumn.Count; colIndexInTable++)
            {
                cell = new Cell();
                if (colIndexInTable >= cells.Count)
                {
                    excelrow.AppendChild(AddValueToCell(cell, dataRow[colIndexInTable].ToString()));
                }
                else if (cells.Count == 1)
                {
                    excelrow.InsertAt(AddValueToCell(cell, dataRow[colIndexInTable].ToString()), 0);
                }
                else
                {
                    cell = cells[colIndexInTable];
                    AddValueToCell(cell, dataRow[colIndexInTable].ToString());
                }
            }
        }

        private void InsertValuesInSheets(string sheetName, WorkbookPart workbookPart, DataTable dt, UInt32Value iCurrencyStyleId, ArrayList alDataTypes)
        {
            WorksheetPart worksheetPart = GetWorksheet(sheetName, workbookPart);
            int excelRowIndex = 2;
            if (worksheetPart != null)
            {
                SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();
                var excelRows = sheetData.Descendants<Row>().ToList();
                for (int rowIndexInTable = 0; rowIndexInTable < dt.Rows.Count; rowIndexInTable++)
                {
                    if (excelRowIndex >= excelRows.Count)
                    {
                        Row contentRow = CreateContentRow(excelRowIndex, dt.Rows[rowIndexInTable], dt.Columns.Count, iCurrencyStyleId, alDataTypes);
                        sheetData.AppendChild(contentRow);
                    }
                    else
                        ParseCell(excelRows[excelRowIndex], dt.Rows[rowIndexInTable], dt.Columns);

                    excelRowIndex++;
                }
                worksheetPart.Worksheet.Save();
            }
        }
        private Row CreateContentRow(int index, DataRow dr, int headerColumnsCount, UInt32Value iCurrencyFormatId, ArrayList alDataTypes)
        {
            //Create new row
            Row r = new Row();
            r.RowIndex = (UInt32)index;

            for (int i = 0; i < headerColumnsCount; i++)
            {
                Cell c;

                if (alDataTypes == null)
                {

                    c = CreateTextCell("", dr[i].ToString(), index);

                }
                else
                {
                    switch (alDataTypes[i].ToString())
                    {
                        case "String":
                            c = CreateTextCell("", dr[i].ToString(), index);
                            break;
                        case "Number":
                            c = CreateNumberCell("", dr[i].ToString(), index);
                            break;
                        case "Currency":
                            c = createValueCell(dr[i], iCurrencyFormatId);
                            break;
                        default:
                            c = CreateTextCell("", dr[i].ToString(), index);
                            break;
                    }
                }
                r.AppendChild(c);
            }
            return r;
        }
        /// <summary>
        /// if needed in future.
        /// </summary>
        /// <param name="header"></param>
        /// <param name="text"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        private Cell CreateNumberCell(string header, string text, int index)
        {
            //Create new inline Number cell
            Cell c = new Cell();
            c.DataType = CellValues.Number;
            c.CellValue = new CellValue(text);
            return c;
        }

        private Cell createValueCell(object cellValue, Nullable<uint> styleIndex)
        {
            Cell cell = new Cell();
            CellValue value = new CellValue();
            value.Text = cellValue.ToString();
            //apply the cell style if supplied
            if (styleIndex.HasValue)
                cell.StyleIndex = styleIndex.Value;

            cell.AppendChild(value);

            return cell;
        }

        private UInt32Value createCellFormat(Stylesheet styleSheet, UInt32Value fontIndex, UInt32Value fillIndex, UInt32Value numberFormatId)
        {
            CellFormat cellFormat = new CellFormat();

            if (fontIndex != null)
                cellFormat.FontId = fontIndex;

            if (fillIndex != null)
                cellFormat.FillId = fillIndex;

            if (numberFormatId != null)
            {
                cellFormat.NumberFormatId = numberFormatId;
                cellFormat.ApplyNumberFormat = BooleanValue.FromBoolean(true);
            }

            styleSheet.CellFormats.Append(cellFormat);

            UInt32Value result = styleSheet.CellFormats.Count;
            styleSheet.CellFormats.Count++;
            return result;
        }
        private Cell CreateTextCell(string header, string text, int index)
        {
            //Create new inline string cell
            Cell c = new Cell();
            c.DataType = CellValues.InlineString;

            //Add text to text cell
            InlineString inlineString = new InlineString();
            Text t = new Text();


            t.Text = text;
            inlineString.AppendChild(t);
            c.AppendChild(inlineString);
            return c;
        }

        private Cell AddValueToCell(Cell cell, string text)
        {
            cell.DataType = CellValues.InlineString;
            cell.RemoveAllChildren();
            InlineString inlineString = new InlineString();
            Text t = new Text();
            t.Text = text;
            inlineString.AppendChild(t);

            cell.AppendChild(inlineString);

            return cell;
        }

        public DataTable ExtractExcelSheetValuesToDataTable(string xlsxFilePath, string sheetName)
        {
            DataTable dt = new DataTable();
            int iCount = 0;

            using (SpreadsheetDocument spreadSheetDocument = SpreadsheetDocument.Open(xlsxFilePath, false))
            {
                WorkbookPart workbookPart = spreadSheetDocument.WorkbookPart;
                IEnumerable<Sheet> sheets = spreadSheetDocument.WorkbookPart.Workbook.GetFirstChild<Sheets>().Elements<Sheet>();
                string relationshipId = sheets.First().Id.Value;
                WorksheetPart worksheetPart = (WorksheetPart)spreadSheetDocument.WorkbookPart.GetPartById(relationshipId);
                Worksheet workSheet = worksheetPart.Worksheet;
                SheetData sheetData = workSheet.GetFirstChild<SheetData>();
                IEnumerable<Row> rows = sheetData.Descendants<Row>();
                foreach (var cell in rows.ElementAt(0))
                {
                    dt.Columns.Add(GetCellValue(spreadSheetDocument, (cell as Cell)));
                }
                foreach (Row row in rows) //this will also include your header row...
                {
                    if (iCount > 0)
                    {
                        DataRow tempRow = dt.NewRow();
                        for (int i = 0; i < row.Descendants<Cell>().Count(); i++)
                        {
                            tempRow[i] = GetCellValue(spreadSheetDocument, row.Descendants<Cell>().ElementAt(i));
                        }
                        dt.Rows.Add(tempRow);
                    }
                    iCount++;
                }
            }
            return dt;
        }

        public string GetCellValue(SpreadsheetDocument document, Cell cell)
        {
            SharedStringTablePart stringTablePart = document.WorkbookPart.SharedStringTablePart;
            if (cell.CellValue == null)
            {
                if (string.IsNullOrEmpty(cell.InnerText))
                    return "";
                else
                    return cell.InnerText;
            }
            string value = cell.CellValue.InnerXml;
            if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
            {
                return stringTablePart.SharedStringTable.ChildElements[Int32.Parse(value)].InnerText;
            }
            else
            {
                return value;
            }
        }

        #endregion

     
    }
}
