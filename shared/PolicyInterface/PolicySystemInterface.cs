namespace Claims.Shared.Business.PolicyInterface
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.XPath;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;

    public class PolicySystemInterface
    {
        private readonly string m_sConnectString;
        private readonly int m_iClientId = 0;

        /// <summary>
		/// IConfiguration Service.
		/// </summary>
		private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        public PolicySystemInterface(string conn, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_sConnectString = conn;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }

        public PolicySystemInterface(UserLogin objUserLogin)
        {
            m_sConnectString = objUserLogin.objRiskmasterDatabase.ConnectionString;
            m_iClientId = objUserLogin.ClientId;
            configKeys = objUserLogin.Configuration;
            connectionStrings = objUserLogin.ConnectionStrings;
        }

        public int GetPSMappedCodeIDFromRMXCodeId(int RMXCodeId, string TableName, string ExceptionParameter, string sPolicySystemID)
        {
            string sSQL;
            int PSMappedCodeID = 0;
            SysSettings objSettings;

            try
            {
                objSettings = new SysSettings(m_sConnectString, m_iClientId, configKeys, connectionStrings);
                if (objSettings.UseCodeMapping)
                {
                    sSQL = $"SELECT POLICY_CODE_MAPPING.PS_CODE_ID FROM POLICY_CODE_MAPPING INNER JOIN GLOSSARY ON POLICY_CODE_MAPPING.RMX_TABLE_ID = GLOSSARY.TABLE_ID INNER JOIN CODES ON POLICY_CODE_MAPPING.PS_CODE_ID = CODES.CODE_ID WHERE GLOSSARY.SYSTEM_TABLE_NAME ='{TableName}' AND POLICY_CODE_MAPPING.RMX_CODE_ID ={RMXCodeId} AND CODES.DELETED_FLAG <> -1 AND POLICY_CODE_MAPPING.POLICY_SYSTEM_ID ={sPolicySystemID}";
                    using DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL);

                        if (objDbReader.Read())
                        {
                            PSMappedCodeID = objDbReader.GetInt("PS_CODE_ID");
                        }
                }

                if (Equals(PSMappedCodeID, 0))
                {
                    PSMappedCodeID = TableName == "STATES" ? 0 : RMXCodeId;
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(string.Format(Globalization.GetString("PolicySystemInterface.GetPSMappedCodesFromRMXCode.FetchingMappedCodesError", m_iClientId), ExceptionParameter), p_objException);
            }
            return PSMappedCodeID;
        }

        public void GetPolicyDSNDetails(ref string[] sDSNDetails, int p_iPolicySystemId)
        {
            sDSNDetails = new string[25];
            bool flag;
            string empty ;
            string p_sDatabase = string.Empty;
            string p_sUid = string.Empty;
            string p_sPwd = string.Empty;
            string p_sLibraryList = string.Empty;
            string p_sServer = string.Empty;
            string p_sDriver = string.Empty;
            try
            {
                using DbReader dbReader = DbFactory.GetDbReader(m_sConnectString, "SELECT * FROM POLICY_X_WEB WHERE POLICY_SYSTEM_ID=" + p_iPolicySystemId);
                if (dbReader.Read())
                {
                    empty = RMCryptography.DecryptString(Conversion.ConvertObjToStr(dbReader.GetValue(24)));
                   flag= GetConnectionFields(empty, ref p_sServer, ref p_sDatabase, ref p_sLibraryList, ref p_sDriver, ref p_sUid, ref p_sPwd);
                    if (flag)
                    {
                        sDSNDetails[0] = p_sServer;
                        sDSNDetails[1] = p_sDatabase;
                        sDSNDetails[2] = p_sLibraryList;
                        sDSNDetails[3] = p_sDriver;
                        sDSNDetails[4] = p_sUid;
                        sDSNDetails[5] = p_sPwd;
                        sDSNDetails[6] = Conversion.ConvertObjToStr(dbReader.GetValue("POLICY_SYSTEM_NAME"));
                        sDSNDetails[7] = empty;
                        sDSNDetails[8] = Conversion.ConvertObjToStr(dbReader.GetValue("CLIENTFILE_FLAG"));
                        sDSNDetails[9] = Conversion.ConvertObjToStr(dbReader.GetValue("RELEASE_VERSION"));
                        sDSNDetails[10] = Conversion.ConvertObjToStr(dbReader.GetValue("ADDDEFAULT_CLMOFFICE"));
                        sDSNDetails[11] = Conversion.ConvertObjToStr(dbReader.GetValue("ADDDEFAULT_EXAMINER"));
                        sDSNDetails[12] = Conversion.ConvertObjToStr(dbReader.GetValue("ADDDEFAULT_ADJUSTOR"));
                        sDSNDetails[13] = Conversion.ConvertObjToStr(dbReader.GetValue("ADDDEFAULT_EXAMINERCD"));
                        sDSNDetails[14] = Conversion.ConvertObjToStr(dbReader.GetValue("DEFAULT_CLMOFFICE"));
                        sDSNDetails[15] = Conversion.ConvertObjToStr(dbReader.GetValue("DEFAULT_ADJUSTOR"));
                        sDSNDetails[16] = Conversion.ConvertObjToStr(dbReader.GetValue("DEFAULT_EXAMINER"));
                        sDSNDetails[17] = Conversion.ConvertObjToStr(dbReader.GetValue("ENTRYINPMSP0000FORAL"));
                        sDSNDetails[18] = Conversion.ConvertObjToStr(dbReader.GetValue("DEFAULT_EXAMINERCD"));
                        sDSNDetails[19] = Conversion.ConvertObjToStr(dbReader.GetValue("EXEMPTCLAIMID"));
                        sDSNDetails[20] = Conversion.ConvertObjToStr(dbReader.GetValue("UPLOAD_POLICY_ENTITY_FLAG"));
                        sDSNDetails[21] = Conversion.ConvertObjToStr(dbReader.GetValue("UPLOAD_VOUCHER_DRFTPMSPAP00"));
                        sDSNDetails[22] = Conversion.ConvertObjToStr(dbReader.GetValue("UPLOAD_PAYEE2_PMSPAP00"));
                        sDSNDetails[23] = Conversion.ConvertObjToBool(dbReader.GetValue("USE_CLIENT_API"), m_iClientId).ToString();
                        sDSNDetails[24] = dbReader.GetString("POINT_API_URL");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new RMAppException(Globalization.GetString("PolicySystemInterface.GetPolicySystemList.PolicySysFetchingError", m_iClientId), ex);
            }
        }
        public bool GetConnectionFields(string sConnectionStr, ref string p_sServer, ref string p_sDatabase, ref string p_sLibraryList, ref string p_sDriver, ref string p_sUid, ref string p_sPwd)
        {
            bool result = false;
            int num;
            int num2;
            int num3;
            string text2 = "";
            string text3;
            string text4;
            try
            {
                if (sConnectionStr == string.Empty)
                {
                    return result;
                }

                num3 = 0;
                do
                {
                    num = sConnectionStr.IndexOf(";", num3);
                    GetTextNumFromsConnectionStr(ref num, num3, sConnectionStr, ref text2);

                    if (text2 != "")
                    {
                        num2 = text2.IndexOf("=");
                        if (num2 > 0)
                        {
                            text3 = text2.Substring(0, num2);
                            text4 = text2.Substring(num2 + 1);
                            switch (text3.ToLower())
                            {
                                case "driver":
                                    p_sDriver = text4.Substring(1, text4.Length - 2);
                                    break;
                                case "database":
                                    p_sDatabase = text4;
                                    break;
                                case "defaultlibraries":
                                    p_sDatabase = text4.Substring(0, text4.IndexOf(","));
                                    p_sLibraryList = text4.Substring(text4.IndexOf(",") + 1);
                                    break;
                                case "db":
                                    p_sDatabase = text4;
                                    break;
                                case "server":
                                    p_sServer = text4;
                                    break;
                                case "system":
                                    p_sServer = text4;
                                    break;
                                case "srvr":
                                    p_sServer = text4;
                                    break;
                                case "dbalias":
                                    p_sServer = text4;
                                    break;
                                case "uid":
                                    p_sUid = text4;
                                    break;
                                case "userid":
                                    p_sUid = text4;
                                    break;
                                case "pwd":
                                    p_sPwd = text4;
                                    break;
                                case "password":
                                    p_sPwd = text4;
                                    break;
                            }
                        }
                    }

                    num3 = num;
                }
                while (num3 > 0);
                result = true;
            }
            catch (Exception ex)
            {
                throw new RMAppException(Globalization.GetString("PolicySystemInterface.GetPolicySystemList.PolicySysFetchingError", m_iClientId), ex);
            }

            return result;
        }

        public static void GetTextNumFromsConnectionStr(ref int num, int num3, string sConnectionStr, ref string text2)
        {
            if (num == -1)
            {
                text2 = sConnectionStr.Substring(num3, sConnectionStr.Length);
            }
            else
            {
                text2 = sConnectionStr[num3..num];
                num++;
                if (num >= sConnectionStr.Length)
                {
                    num = 0;
                }
            }

        }
        public XmlDocument GetPolicySystemList(ref int p_iDefaultPolicyId, bool bincludeinternalpolicysystem = false)
        {
            XmlDocument objXmlDocument;
            XmlElement objOptionXmlElement;
            XmlElement objRootElement = null;
            string sSQL;
            DbReader objDbReader = null;
            bool isRecordsFound = false;
            string sValue;
            string sPolSysTypeCd;
            LocalCache objCache;
            SysSettings oSysSettings = null;
            try
            {
                objXmlDocument = new XmlDocument();
                using (objCache = new LocalCache(m_sConnectString, m_iClientId, configKeys, connectionStrings))
                {
                    sSQL = "SELECT POLICY_X_WEB.POLICY_SYSTEM_ID,POLICY_X_WEB.POLICY_SYSTEM_NAME,POLICY_X_WEB.DEFAULT_POL_FLAG,POLICY_X_WEB.POLICY_SYSTEM_CODE,POLICY_X_WEB.CLIENTFILE_FLAG, POLICY_X_WEB.LOC_COMPNY,MASTER_COMPANY, CODES.SHORT_CODE FROM POLICY_X_WEB LEFT JOIN CODES ON POLICY_X_WEB.POLICY_SYSTEM_CODE = CODES.CODE_ID ";
                    if (!bincludeinternalpolicysystem)
                    {
                        sSQL = $"{sSQL}  WHERE POLICY_SYSTEM_CODE != {objCache.GetCodeId(CommonFunctions.GetPolicySystemTypeIndicatorText(Constants.POLICY_SYSTEM_TYPE.RMA), "POLICY_SYSTEM_TYPE")}";
                    }

                    sSQL += "    ORDER BY DEFAULT_POL_FLAG,POLICY_SYSTEM_NAME ";
                    using (objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
                    {
                        objRootElement = objXmlDocument.CreateElement("PolicySystemList");
                        objXmlDocument.AppendChild(objRootElement);
                        oSysSettings = new SysSettings(m_sConnectString, m_iClientId, configKeys, connectionStrings);

                        while (objDbReader.Read())
                        {
                            isRecordsFound = true;
                            objOptionXmlElement = objXmlDocument.CreateElement("option");
                            sPolSysTypeCd = objCache.GetShortCode(objDbReader.GetInt("POLICY_SYSTEM_CODE"));
                            sValue = $"{Conversion.ConvertObjToStr(objDbReader.GetValue("POLICY_SYSTEM_ID"))} | {Conversion.ConvertObjToStr(objDbReader.GetValue("CLIENTFILE_FLAG"))}|{objDbReader.GetString("LOC_COMPNY")} | {objDbReader.GetString("MASTER_COMPANY")}|{objDbReader.GetString("SHORT_CODE").ToUpper()}|{sPolSysTypeCd}|{Conversion.ConvertObjToStr(objDbReader.GetValue("POLICY_SYSTEM_CODE"))}";
                            objOptionXmlElement.SetAttribute("value", Conversion.ConvertObjToStr(objDbReader.GetValue("POLICY_SYSTEM_ID")));
                            objOptionXmlElement.SetAttribute("policy_system_type", Conversion.ConvertObjToStr(objDbReader.GetValue("POLICY_SYSTEM_CODE")));
                            objOptionXmlElement.SetAttribute("default_policy_flag", Convert.ToString(objDbReader.GetInt16("DEFAULT_POL_FLAG")));
                            objOptionXmlElement.SetAttribute("cf_lc_value", sValue);
                            objOptionXmlElement.InnerText = objDbReader.GetString("POLICY_SYSTEM_NAME");
                            objRootElement.AppendChild(objOptionXmlElement);
                            if (objDbReader.GetBoolean("DEFAULT_POL_FLAG"))
                            {
                                p_iDefaultPolicyId = objDbReader.GetInt("POLICY_SYSTEM_ID");
                            }

                            objRootElement.SetAttribute("NoRequiredField", oSysSettings.NoReqFieldsForPolicySearch.ToString());
                            objRootElement.SetAttribute("ClaimEventSetting", oSysSettings.PolicyCvgType.ToString());
                            objRootElement.SetAttribute("POINTCodeId", objCache.GetCodeId("POINT", "POLICY_SYSTEM_TYPE").ToString());
                        }
                    }
                }

                if (!isRecordsFound)
                {
                    throw new RMAppException(Globalization.GetString("PolicySystemInterface.GetPolicySystemList.NoPolicySystemsDefined", m_iClientId));
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("PolicySystemInterface.GetPolicySystemList.PolicySysFetchingError", m_iClientId), p_objException);
            }
            return objXmlDocument;
        }

        public string GetDownLoadXMLData(string p_sTableName, int p_iTableRowId)
        {
            DataSet dataSet = null;
            string result = string.Empty;
            LocalCache localCache = null;
            Dictionary<string, int> dictionary = new();
            try
            {
                localCache = new LocalCache(m_sConnectString, m_iClientId, this.configKeys, connectionStrings);
                int num = localCache.GetTableId(p_sTableName);
                StringBuilder stringBuilder = new();
                if (p_sTableName != string.Empty && p_iTableRowId != 0)
                {
                    stringBuilder.Append("SELECT ACORD_XML FROM PS_DOWNLOAD_DATA_XML ");
                    if (!dictionary.ContainsKey("TableId"))
                    {
                        dictionary.Add("TableId", num);
                    }

                    switch (p_sTableName)
                    {
                        case "POLICY":
                            stringBuilder.Append(" WHERE TABLE_ID = ~TableId~ AND TABLE_ROW_ID =" + p_iTableRowId);
                            break;
                        case "POLICY_X_CVG_TYPE":
                            stringBuilder.Append(" WHERE TABLE_ID = ~TableId~ AND TABLE_ROW_ID =" + p_iTableRowId);
                            break;
                        case "POLICY_X_UNIT":
                            stringBuilder.Append(" WHERE TABLE_ID = ~TableId~ AND TABLE_ROW_ID=" + p_iTableRowId);
                            break;
                        case "POLICY_X_ENTITY":
                            stringBuilder.Append(" , POLICY_X_ENTITY WHERE POLICY_X_ENTITY.POLICYENTITY_ROWID=PS_DOWNLOAD_DATA_XML.TABLE_ROW_ID AND TABLE_ID = ~TableId~ AND POLICY_X_ENTITY.ENTITY_ID=" + p_iTableRowId + " ");
                            break;
                    }

                    dataSet = DbFactory.ExecuteDataSet(m_sConnectString, stringBuilder.ToString(), dictionary, m_iClientId);
                }

                if (dataSet != null && dataSet.Tables[0] != null && dataSet.Tables[0].Rows.Count > 0)
                {
                    result = dataSet.Tables[0].Rows[0]["ACORD_XML"].ToString();
                    stringBuilder.Remove(0, stringBuilder.Length);
                }
            }
            catch (Exception inner)
            {
                throw new RMAppException(Globalization.GetString("PolicySystemInterface.GetDownLoadXMLData.NoRecordsFound", m_iClientId), inner);
            }
            finally
            {
                dataSet?.Dispose();
                localCache?.Dispose();
            }

            return result;
        }

        /// <summary>
        /// Gets the policy system paramteres.
        /// </summary>
        /// <param name="sParamter">The s paramter.</param>
        /// <param name="iPolicySystemId">The i policy system identifier.</param>
        /// <returns></returns>
        public string GetPolicySystemParamteres(string sParamter, int iPolicySystemId)
        {
            string result = string.Empty;
            using DbReader dbReader = DbFactory.GetDbReader(m_sConnectString, $"SELECT {sParamter} FROM POLICY_X_WEB WHERE POLICY_SYSTEM_ID={iPolicySystemId}");
            if (dbReader.Read())
            {
                result = Conversion.ConvertObjToStr(dbReader.GetValue(0));
            }
            return result;
        }

        /// <summary>
        /// Gets down load XML node specifi0c data.
        /// </summary>
        /// <param name="p_sTableName">Name of the p s table.</param>
        /// <param name="p_iTableRowId">The p i table row identifier.</param>
        /// <param name="p_iPolicyId">The p i policy identifier.</param>
        /// <param name="sNode">The s node.</param>
        /// <param name="bItemFlag">if set to <c>true</c> [b item flag].</param>
        /// <param name="p_sXML">The p s XML.</param>
        /// <returns></returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException"></exception>
        public string GetDownLoadXMLNodeSpecificData(string p_sTableName, int p_iTableRowId, int p_iPolicyId, string sNode, bool bItemFlag, string p_sXML)
        {
            string result = string.Empty;
            string empty = string.Empty;
            XElement xElement = null;
            XElement xElement2 = null;
            try
            {
                if (p_sTableName != string.Empty && p_iTableRowId != 0)
                {
                    empty = ((!(p_sXML == string.Empty)) ? p_sXML : GetDownLoadXMLData(p_sTableName, p_iTableRowId));
                    if (empty != string.Empty)
                    {
                        xElement = XElement.Parse(empty);
                        if (sNode != string.Empty)
                        {
                            xElement2 = GetOtherIdentifierId(sNode, bItemFlag, xElement);

                            result = xElement2.Value;
                        }
                    }
                }
            }
            catch (Exception inner)
            {
                throw new RMAppException(Globalization.GetString("PolicySystemInterface.GetDownLoadXMLData.NoDataFound", m_iClientId), inner);
            }

            return result;
        }

        private static XElement GetOtherIdentifierId(string sNode, bool bItemFlag, XElement xElement)
        {
            XElement xElement2;
            if (!bItemFlag)
            {
                xElement2 = xElement.XPathSelectElement("//" + sNode);
            }
            else
            {
                xElement2 = xElement.XPathSelectElement("//com.csc_ItemIdInfo/OtherIdentifier[OtherIdTypeCd='" + sNode + "']/OtherId");
                if (xElement2 == null)
                {
                    xElement2 = xElement.XPathSelectElement("//ItemIdInfo/OtherIdentifier[OtherIdTypeCd='" + sNode + "']/OtherId");
                }
            }

            return xElement2;
        }
    }
}
