namespace Claims.Application.PolicySystem
{
    using System;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;

    public class PolicySystemInterface
    {
        private string m_sConnectString = string.Empty;
        private string m_sUserName = string.Empty;
        private string m_sDSNName = string.Empty;
        private string m_sPassword = string.Empty;
        private UserLogin m_oUserLogin;
        private int m_iClientId = 0;

        /// <summary>
		/// IConfiguration Service.
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        public PolicySystemInterface(string conn, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_sConnectString = conn;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }

        public PolicySystemInterface(UserLogin objUserLogin, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_sConnectString = objUserLogin.objRiskmasterDatabase.ConnectionString;
            m_sUserName = objUserLogin.LoginName;
            m_sDSNName = objUserLogin.objRiskmasterDatabase.DataSourceName;
            m_sPassword = objUserLogin.Password;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            m_oUserLogin = objUserLogin;
        }

        public int GetPSMappedCodeIDFromRMXCodeId(int RMXCodeId, string TableName, string ExceptionParameter, string sPolicySystemID)
        {
            string sSQL = string.Empty;
            int PSMappedCodeID = 0;
            DbReader objDbReader = null;
            SysSettings objSettings = null;
            try
            {
                objSettings = new SysSettings(m_sConnectString, m_iClientId, configKeys, connectionStrings);
                if (objSettings.UseCodeMapping)
                {
                    sSQL = "SELECT POLICY_CODE_MAPPING.PS_CODE_ID FROM POLICY_CODE_MAPPING INNER JOIN GLOSSARY ON POLICY_CODE_MAPPING.RMX_TABLE_ID = GLOSSARY.TABLE_ID" +
                            " INNER JOIN CODES ON POLICY_CODE_MAPPING.PS_CODE_ID = CODES.CODE_ID WHERE GLOSSARY.SYSTEM_TABLE_NAME ='" + TableName +
                            "' AND POLICY_CODE_MAPPING.RMX_CODE_ID =" + RMXCodeId + " AND CODES.DELETED_FLAG <> -1"
                            + " AND POLICY_CODE_MAPPING.POLICY_SYSTEM_ID =" + sPolicySystemID;
                    using (objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
                    {
                        if (objDbReader.Read())
                        {
                            PSMappedCodeID = objDbReader.GetInt("PS_CODE_ID");
                        }
                    }
                }


                if (int.Equals(PSMappedCodeID, 0))
                {
                    if (TableName == "STATES")
                        return 0;
                    else
                        PSMappedCodeID = RMXCodeId;
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(String.Format(Globalization.GetString("PolicySystemInterface.GetPSMappedCodesFromRMXCode.FetchingMappedCodesError", m_iClientId), ExceptionParameter), p_objException);
            }
            return PSMappedCodeID;
        }

        public XmlDocument GetPolicySystemList(ref int p_iDefaultPolicyId, bool bincludeinternalpolicysystem = false)
        {
            XmlDocument objXmlDocument = null;
            XmlElement objOptionXmlElement = null;
            XmlElement objRootElement = null;
            string sSQL = string.Empty;
            DbReader objDbReader = null;
            bool isRecordsFound = false;
            string sValue = string.Empty;
            string sPolSysTypeCd = string.Empty;
            LocalCache objCache = null;
            SysSettings oSysSettings = null;
            try
            {
                objXmlDocument = new XmlDocument();
                using (objCache = new LocalCache(m_sConnectString, m_iClientId, configKeys, connectionStrings))
                {
                    sSQL = "SELECT POLICY_X_WEB.POLICY_SYSTEM_ID,POLICY_X_WEB.POLICY_SYSTEM_NAME,POLICY_X_WEB.DEFAULT_POL_FLAG,POLICY_X_WEB.POLICY_SYSTEM_CODE,POLICY_X_WEB.CLIENTFILE_FLAG, POLICY_X_WEB.LOC_COMPNY,MASTER_COMPANY, CODES.SHORT_CODE FROM POLICY_X_WEB LEFT JOIN CODES ON POLICY_X_WEB.POLICY_SYSTEM_CODE = CODES.CODE_ID ";
                    if (!bincludeinternalpolicysystem)
                    {
                        sSQL = sSQL + "  WHERE POLICY_SYSTEM_CODE != " + objCache.GetCodeId(CommonFunctions.GetPolicySystemTypeIndicatorText(Claims.Common.Constants.POLICY_SYSTEM_TYPE.RMA), "POLICY_SYSTEM_TYPE");
                    }

                    sSQL = sSQL + "    ORDER BY DEFAULT_POL_FLAG,POLICY_SYSTEM_NAME ";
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
                            sValue = objDbReader.GetString("POLICY_SYSTEM_ID") + " | " + objDbReader.GetString("CLIENTFILE_FLAG")
                                    + "|" + objDbReader.GetString("LOC_COMPNY") + " | " + objDbReader.GetString("MASTER_COMPANY")
                                     + "|" + (objDbReader.GetString("SHORT_CODE")).ToUpper()
                                     + "|" + sPolSysTypeCd + "|" + objDbReader.GetString("POLICY_SYSTEM_CODE");
                            objOptionXmlElement.SetAttribute("value", objDbReader.GetString("POLICY_SYSTEM_ID"));
                            objOptionXmlElement.SetAttribute("policy_system_type", objDbReader.GetString("POLICY_SYSTEM_CODE"));
                            objOptionXmlElement.SetAttribute("default_policy_flag", Convert.ToString(objDbReader.GetInt16("DEFAULT_POL_FLAG")));
                            objOptionXmlElement.SetAttribute("cf_lc_value", sValue);
                            objOptionXmlElement.InnerText = objDbReader.GetString("POLICY_SYSTEM_NAME");
                            objRootElement.AppendChild(objOptionXmlElement);
                            objOptionXmlElement = null;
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
            finally
            {
                objOptionXmlElement = null;
                objRootElement = null;
            }
            return objXmlDocument;
        }

    }
}
