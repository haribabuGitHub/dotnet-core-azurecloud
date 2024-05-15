// <copyright file="FinancialKeySetUp.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Data;
    using System.Linq;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Common.Financials;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Conversion = Claims.Common.Conversion;
    using RMConfigurationManager = Claims.Common.RMConfigurationManager;

    public class FinancialKeySetUp
    {

        private readonly string m_sConnStr;
        private readonly int m_iClientID = 0;
        private readonly string m_sUserName;
        private readonly int LanguageCode = 0;
        private const string ROOT_TAG = "<Document></Document>";

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Auth Token.
        /// </summary>
        private readonly string authToken;

        public int LangCode { get; set; }
        public FinancialKeySetUp(UserLogin userLogin)
        {
            m_iClientID = userLogin.ClientId;
            m_sConnStr = userLogin.objRiskmasterDatabase.ConnectionString;
            m_sUserName = userLogin.LoginName;
            connectionStrings = userLogin.ConnectionStrings;
            localConfig = userLogin.Configuration;
            authToken = userLogin.AuthToken;
            LanguageCode = userLogin.objUser.NlsCode;
        }

        private bool HasClaimCreated(int iPolicyLOB, int iClaimType, bool bUsePolicyLOBFilter, int iLOB)
        {
            string sSQL;
            int iRecordCount;
            if (bUsePolicyLOBFilter)
            {
                if (iPolicyLOB < 0)
                {
                    sSQL = "SELECT COUNT(CLAIM_ID) FROM CLAIM WHERE LINE_OF_BUS_CODE=" + iLOB;
                }
                else
                {
                    sSQL = "SELECT COUNT(CLAIM_ID) FROM CLAIM CL WHERE CL.LINE_OF_BUS_CODE=" + iLOB + " AND  CL.POLICY_LOB_CODE= " + iPolicyLOB;
                }
            }
            else
            {
                if (iClaimType < 0)
                {
                    sSQL = "SELECT COUNT(CLAIM_ID) FROM CLAIM WHERE LINE_OF_BUS_CODE=" + iLOB;
                }
                else
                {
                    sSQL = "SELECT COUNT(CLAIM_ID) FROM CLAIM CL WHERE CL.LINE_OF_BUS_CODE=" + iLOB + " AND CL.CLAIM_TYPE_CODE= " + iClaimType;
                }
            }

            iRecordCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, sSQL), m_iClientID);
            return iRecordCount > 0;
        }
        private bool HasUpLoadedTransaction(int iPolicySystemId)
        {
            int iRecordCount;
            iRecordCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, "SELECT ACTIVITY_ROW_ID FROM ACTIVITY_TRACK WHERE POLICY_SYSTEM_ID=" + iPolicySystemId), m_iClientID);
            return iRecordCount > 0;
        }

        public void GetFinancialKey(XmlDocument p_XmlIn)
        {
            int iRowId;
            string sSQL;
            string sSQLTemp;
            string sSQLPolicyType;
            SysSettings objSettings;
            int iPolicySystemId;
            string spolicyTypeCode;
            bool breadOnlyCheck = false;
            FinancialData objFinancialData;
            int selectedLobCodeId = 0;
            objSettings = new SysSettings(m_sConnStr, m_iClientID, localConfig, connectionStrings);
            iRowId = Conversion.ConvertStrToInteger(p_XmlIn.SelectSingleNode("//RowId").InnerText);
            iPolicySystemId = Conversion.ConvertStrToInteger(p_XmlIn.SelectSingleNode("//PolicySystemId").InnerText);
            p_XmlIn.SelectSingleNode("//UsePolicyLOBFilter").InnerText = GetFinancialKeyFilter().ToString();
            p_XmlIn.SelectSingleNode("//UsePSI").InnerText = objSettings.UsePolicyInterface.ToString();
            if (iPolicySystemId > 0)
            {
                sSQLPolicyType = "SELECT C.SHORT_CODE FROM POLICY_X_WEB PSC INNER JOIN CODES C ON PSC.POLICY_SYSTEM_CODE = C.CODE_ID WHERE PSC.POLICY_SYSTEM_ID =" + iPolicySystemId;
                spolicyTypeCode = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(m_sConnStr, sSQLPolicyType));
                objFinancialData = new FinancialData(m_iClientID, m_sConnStr);
                switch (spolicyTypeCode)
                {
                    case "POINT":
                    case "CLCSA":
                    case "INTEGRAL":
                        objFinancialData.GetFinancialKeyForPolicySystem(iPolicySystemId);
                        breadOnlyCheck = true;
                        GetBoolValueForFinancialKeys(objFinancialData.PolicySystemFinancialKey.ClaimantEid, objFinancialData.PolicySystemFinancialKey.ReserveTypeCode, objFinancialData.PolicySystemFinancialKey.ReserveSubTypeCode, objFinancialData.PolicySystemFinancialKey.PolicyCvgRowId, objFinancialData.PolicySystemFinancialKey.LossCode, p_XmlIn);
                        break;
                    case "STAGING":
                        GetStagingRowId(ref iRowId, iPolicySystemId);

                        break;
                    default:
                        breadOnlyCheck = HasUpLoadedTransaction(iPolicySystemId);
                        sSQLTemp = "SELECT ROW_ID,POLICY_SYSTEM_ID FROM FINANCIAL_KEY WHERE POLICY_SYSTEM_ID IN (" + iPolicySystemId + ",-1) ORDER BY POLICY_SYSTEM_ID DESC";
                        using (DbReader objRdr1 = DbFactory.GetDbReader(m_sConnStr, sSQLTemp))
                        {
                            while (objRdr1.Read())
                            {
                                iRowId = Conversion.ConvertObjToInt(objRdr1.GetValue(0), m_iClientID);
                                if (Conversion.ConvertObjToInt(objRdr1.GetValue(1), m_iClientID) > 0)
                                {
                                    break;
                                }
                            }
                        }
                        break;
                }
            }

            if (iRowId > 0)
            {
                sSQL = "SELECT * FROM FINANCIAL_KEY WHERE ROW_ID=" + iRowId;
                using DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                selectedLobCodeId = this.GetSelectedLOB(ref p_XmlIn, iPolicySystemId, selectedLobCodeId, objRdr);
            }

            if (p_XmlIn.SelectSingleNode("//MakeKeysReadonly") != null)
            {
                p_XmlIn.SelectSingleNode("//MakeKeysReadonly").InnerText = breadOnlyCheck.ToString();
            }

            p_XmlIn.SelectSingleNode("//DefaultKeyDefined").InnerText = this.IsDefaultKeyDefined(selectedLobCodeId).ToString();
        }

        private void GetStagingRowId(ref int iRowId, int iPolicySystemId)
        {
            string sSQLTemp = "SELECT ROW_ID,POLICY_SYSTEM_ID FROM FINANCIAL_KEY WHERE POLICY_SYSTEM_ID = " + iPolicySystemId + " ORDER BY POLICY_SYSTEM_ID DESC";
            using DbReader objRdr1 = DbFactory.GetDbReader(m_sConnStr, sSQLTemp);
            while (objRdr1.Read())
            {
                iRowId = Conversion.ConvertObjToInt(objRdr1.GetValue(0), m_iClientID);
                if (Conversion.ConvertObjToInt(objRdr1.GetValue(1), m_iClientID) > 0)
                {
                    break;
                }
            }
        }

        private int GetSelectedLOB(ref XmlDocument p_XmlIn, int iPolicySystemId, int selectedLobCodeId, DbReader objRdr)
        {
            if (objRdr.Read())
            {
                if (iPolicySystemId == 0)
                {
                    if (GetFinancialKeyFilter())
                    {
                        GetPolicyLOB(p_XmlIn, Conversion.ConvertObjToInt(objRdr.GetValue("POLICY_LOB"), m_iClientID), 0);
                    }
                    else
                    {
                        GetClaimType(p_XmlIn, Conversion.ConvertObjToInt(objRdr.GetValue("CLAIM_TYPE"), m_iClientID), 0);
                    }

                    selectedLobCodeId = Conversion.ConvertObjToInt(objRdr.GetValue("LOB_CODE"), m_iClientID);
                    GetLOB(p_XmlIn, selectedLobCodeId);
                }
                p_XmlIn.SelectSingleNode("//UsePolicyLOBFilter").InnerText = GetFinancialKeyFilter().ToString();
                GetBoolValueForFinancialKeys(Conversion.ConvertObjToBool(objRdr.GetValue("INC_CLAIMANT"), m_iClientID), Conversion.ConvertObjToBool(objRdr.GetValue("INC_RSVTYPE"), m_iClientID), Conversion.ConvertObjToBool(objRdr.GetValue("INC_RSVSUBTYPE"), m_iClientID), Conversion.ConvertObjToBool(objRdr.GetValue("INC_POL_COVERAGE"), m_iClientID), Conversion.ConvertObjToBool(objRdr.GetValue("INC_LOSS_TYPE"), m_iClientID), p_XmlIn);
            }

            return selectedLobCodeId;
        }

        public void GetBoolValueForFinancialKeys(bool bclaimant, bool breserve, bool bsubReserve, bool bcoverage, bool bloss, XmlDocument p_XmlIn)
        {
            if (p_XmlIn.SelectSingleNode("//UseClaimant") != null)
            {
                p_XmlIn.SelectSingleNode("//UseClaimant").InnerText = bclaimant.ToString();
            }

            if (p_XmlIn.SelectSingleNode("//UseRsvType") != null)
            {
                p_XmlIn.SelectSingleNode("//UseRsvType").InnerText = breserve.ToString();
            }

            if (p_XmlIn.SelectSingleNode("//UseRsvSubType") != null)
            {
                p_XmlIn.SelectSingleNode("//UseRsvSubType").InnerText = bsubReserve.ToString();
            }

            if (p_XmlIn.SelectSingleNode("//UseCoverage") != null)
            {
                p_XmlIn.SelectSingleNode("//UseCoverage").InnerText = bcoverage.ToString();
            }

            if (p_XmlIn.SelectSingleNode("//UseLossType") != null)
            {
                p_XmlIn.SelectSingleNode("//UseLossType").InnerText = bloss.ToString();
            }
        }

        public void SaveSetting(string sValue)
        {
            DbWriter objWriter = DbFactory.GetDbWriter(m_sConnStr);
            objWriter.Tables.Add("PARMS_NAME_VALUE");
            objWriter.Fields.Add("STR_PARM_VALUE", sValue);
            objWriter.Where.Add(" PARM_NAME='FINANCIAL_KEY_FILTER'");
            objWriter.Execute();
        }

        public void SaveFinancialKey(XmlDocument p_XmlIn)
        {
            int iPolicyLOB = 0;
            int iUseClaimant = 0;
            int iUseRsvType;
            int iUseRsvSubType = 0;
            int iUseCoverage = 0;
            int iUseLossType = 0;
            DbWriter dbWriter;
            int iClaimType = 0;
            int iPolicySystemId;
            int iRowId = 0;
            int iLOB;
            SysSettings objSettings;
            int iLOBID = 0;
            objSettings = new SysSettings(m_sConnStr, m_iClientID, localConfig, connectionStrings);
            iPolicySystemId = Conversion.ConvertStrToInteger(p_XmlIn.SelectSingleNode("//PolicySystemId").InnerText);
            this.GetLOBPolicyLOBClaimType(p_XmlIn, ref iPolicyLOB, ref iClaimType, iPolicySystemId, ref iRowId, ref iLOBID);
            if (p_XmlIn.SelectSingleNode("//UseClaimant") is object)
            {
                iUseClaimant = Conversion.ConvertBoolToInt(Conversion.ConvertStrToBool(p_XmlIn.SelectSingleNode("//UseClaimant").InnerText), m_iClientID);
            }

            iUseRsvType = 1;
            if (p_XmlIn.SelectSingleNode("//UseCoverage") != null)
            {
                iUseCoverage = Conversion.ConvertBoolToInt(Conversion.ConvertStrToBool(p_XmlIn.SelectSingleNode("//UseCoverage").InnerText), m_iClientID);
            }

            if (p_XmlIn.SelectSingleNode("//UseLossType") != null)
            {
                iUseLossType = Conversion.ConvertBoolToInt(Conversion.ConvertStrToBool(p_XmlIn.SelectSingleNode("//UseLossType").InnerText), m_iClientID);
            }

            if (p_XmlIn.SelectSingleNode("//UseRsvSubType") != null)
            {
                iUseRsvSubType = Conversion.ConvertBoolToInt(Conversion.ConvertStrToBool(p_XmlIn.SelectSingleNode("//UseRsvSubType").InnerText), m_iClientID);
            }

            iLOB = Conversion.ConvertStrToInteger(p_XmlIn.SelectSingleNode("//SelectedLOB").InnerText);
            dbWriter = DbFactory.GetDbWriter(m_sConnStr);
            dbWriter.Tables.Add("FINANCIAL_KEY");

            if (!objSettings.UsePolicyInterface || iLOBID == 845 || iLOBID == 242)
            {
                iUseCoverage = 0;
                iUseLossType = 0;
            }
            else if (iLOBID == 844 || iLOBID == 243)
            {
                iUseClaimant = 1;
            }
            else if (iLOBID == 846)
            {
                iUseCoverage = 1;
            }

            if (iRowId > 0)
            {
                dbWriter.Where.Add("ROW_ID= " + iRowId);
            }
            else
            {
                dbWriter.Fields.Add("ROW_ID", Claims.Common.Utilities.GetNextUID(m_sConnStr, "FINANCIAL_KEY", m_iClientID));
            }

            dbWriter.Fields.Add("ADDED_BY_USER", m_sUserName);
            dbWriter.Fields.Add("DTTM_RCD_ADDED", Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()));
            dbWriter.Fields.Add("INC_CLAIMANT", iUseClaimant);
            dbWriter.Fields.Add("INC_RSVTYPE", iUseRsvType);
            dbWriter.Fields.Add("INC_RSVSUBTYPE", iUseRsvSubType);
            dbWriter.Fields.Add("INC_POL_COVERAGE", iUseCoverage);
            dbWriter.Fields.Add("INC_LOSS_TYPE", iUseLossType);
            if (iRowId <= 0)
            {
                dbWriter.Fields.Add("POLICY_LOB", iPolicyLOB);
                dbWriter.Fields.Add("CLAIM_TYPE", iClaimType);
                dbWriter.Fields.Add("LOB_CODE", iLOB);
            }

            dbWriter.Fields.Add("POLICY_SYSTEM_ID", iPolicySystemId);
            dbWriter.Execute();
        }

        private void GetLOBPolicyLOBClaimType(XmlDocument p_XmlIn, ref int iPolicyLOB, ref int iClaimType, int iPolicySystemId, ref int iRowId, ref int iLOBID)
        {
            int iPolicyLOBID = 0;
            int iClaimTypeID = 0;
            if (iPolicySystemId > 0)
            {
                iRowId = GetRowIdAndPolicySystemID(iPolicySystemId, iRowId);
            }
            else
            {
                iRowId = Conversion.ConvertStrToInteger(p_XmlIn.SelectSingleNode("//RowId").InnerText);
                if (string.Equals(p_XmlIn.SelectSingleNode("//UsePolicyLOBFilter").InnerText, "false", StringComparison.InvariantCultureIgnoreCase))
                {
                    iClaimType = Conversion.ConvertStrToInteger(p_XmlIn.SelectSingleNode("//ClaimType").InnerText);
                }
                else
                {
                    iPolicyLOB = Conversion.ConvertStrToInteger(p_XmlIn.SelectSingleNode("//PolicyLOB").InnerText);
                }
            }

            if (iRowId > 0)
            {
                string sFinancialKeySQL = "SELECT LOB_CODE,POLICY_LOB,CLAIM_TYPE  FROM FINANCIAL_KEY WHERE ROW_ID= " + iRowId;
                using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnStr, sFinancialKeySQL))
                {
                    if (objDbReader != null)
                    {
                        while (objDbReader.Read())
                        {
                            iLOBID = Conversion.ConvertObjToInt(objDbReader.GetValue("LOB_CODE"), m_iClientID);
                            iPolicyLOBID = Conversion.ConvertObjToInt(objDbReader.GetValue("POLICY_LOB"), m_iClientID);
                            iClaimTypeID = Conversion.ConvertObjToInt(objDbReader.GetValue("CLAIM_TYPE"), m_iClientID);
                        }
                    }
                }

                bool isClaimCreated = HasClaimCreated(iPolicyLOBID, iClaimTypeID, GetFinancialKeyFilter(), iLOBID);
                if (isClaimCreated)
                {
                    throw new RMAppException(CommonFunctions.FilterBusinessMessage(Globalization.GetString("FINANCIALKEYEDIT", m_iClientID), localConfig));
                }
            }
        }

        private int GetRowIdAndPolicySystemID(int iPolicySystemId, int iRowId)
        {
            string sSQLPolicyType = "SELECT C.SHORT_CODE FROM POLICY_X_WEB PSC INNER JOIN CODES C ON PSC.POLICY_SYSTEM_CODE = C.CODE_ID WHERE PSC.POLICY_SYSTEM_ID =" + iPolicySystemId;
            string spolicyTypeCode = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(m_sConnStr, sSQLPolicyType));

            switch (spolicyTypeCode)
            {
                case "STAGING":
                    string sSQL = "SELECT ROW_ID,POLICY_SYSTEM_ID FROM FINANCIAL_KEY WHERE POLICY_SYSTEM_ID = " + iPolicySystemId + " ORDER BY POLICY_SYSTEM_ID DESC";
                    using (DbReader objRdr1 = DbFactory.GetDbReader(m_sConnStr, sSQL))
                    {
                        while (objRdr1.Read())
                        {
                            iRowId = Conversion.ConvertObjToInt(objRdr1.GetValue(0), m_iClientID);
                            if (Conversion.ConvertObjToInt(objRdr1.GetValue(1), m_iClientID) > 0)
                            {
                                break;
                            }
                        }
                    }

                    break;

                default:
            string sSQLTemp = "SELECT ROW_ID,POLICY_SYSTEM_ID FROM FINANCIAL_KEY WHERE POLICY_SYSTEM_ID IN (" + iPolicySystemId + ",-1) ORDER BY POLICY_SYSTEM_ID DESC";

            using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQLTemp))
            {
                while (objRdr.Read())
                {
                    iRowId = Conversion.ConvertObjToInt(objRdr.GetValue(0), m_iClientID);
                    if (Conversion.ConvertObjToInt(objRdr.GetValue(1), m_iClientID) > 0)
                    {
                        break;
                    }

                }
                    }
                    break;
            }

            return iRowId;
        }

        public void GetClaimType(XmlDocument objXmlDoc, int iCodeID, int iLOB)
        {
            XmlElement objXmlElement;

            string sSQL;
            LocalCache objCache = new LocalCache(m_sConnStr, m_iClientID, localConfig, connectionStrings);
            string sShortCode;
            string sCodeDesc;
            if (iCodeID >= 0)
            {

                sSQL = "SELECT DISTINCT CODES.CODE_ID FROM GLOSSARY, CODES " +
                       "WHERE   GLOSSARY.SYSTEM_TABLE_NAME='CLAIM_TYPE' AND CODES.TABLE_ID= GLOSSARY.TABLE_ID AND  CODES.DELETED_FLAG <> -1 ";
                if (iCodeID > 0)
                {
                    sSQL = sSQL + " AND CODES.CODE_ID=" + iCodeID;
                }
                else
                {
                    sSQL = sSQL + " AND CODES.CODE_ID NOT IN ( SELECT DISTINCT CLAIM_TYPE_CODE FROM CLAIM WHERE LINE_OF_BUS_CODE=" + iLOB + " ) ";
                    sSQL = sSQL + " AND CODES.CODE_ID NOT IN ( SELECT CLAIM_TYPE FROM FINANCIAL_KEY WHERE CLAIM_TYPE <> -1 AND LOB_CODE=" + iLOB + ") ";

                }

                using DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                while (objRdr.Read())
                {
                    sShortCode = string.Empty;
                    sCodeDesc = string.Empty;
                    objCache.GetCodeInfo(Conversion.ConvertObjToInt(objRdr.GetValue(0), this.m_iClientID), ref sShortCode, ref sCodeDesc, LanguageCode);
                    objXmlElement = objXmlDoc.CreateElement("ClaimTypeData");
                    objXmlElement.SetAttribute("value", Conversion.ConvertObjToStr(objRdr.GetValue(0)));
                    objXmlElement.SetAttribute("label", sShortCode + "- " + sCodeDesc);

                    objXmlDoc.SelectSingleNode("//GetClaimTypes").AppendChild(objXmlElement);
                }
            }
            else
            {
                objXmlElement = objXmlDoc.CreateElement("ClaimTypeData");
                objXmlElement.SetAttribute("value", iCodeID.ToString());
                var labelText = GetMLHeaderText("default", Globalization.GetPageId("FinancialKeySetup.aspx", m_iClientID));
                CheckDefaultMLData(ref objXmlElement, labelText);
                objXmlDoc.SelectSingleNode("//GetClaimTypes").AppendChild(objXmlElement);
            }

        }


        public void GetLOB(XmlDocument objXmlDoc, int iCodeID)
        {
            XmlElement objXmlElement;
            SysSettings objSettings;
            DataSet objDs;
            LocalCache objCache;
            bool bAddLOB;
            objSettings = new SysSettings(m_sConnStr, m_iClientID, localConfig, connectionStrings);
            objCache = new LocalCache(m_sConnStr, m_iClientID, localConfig, connectionStrings);
            objDs = UTILITY.GetCodeList(objCache.GetTableId("LINE_OF_BUSINESS").ToString(), m_sConnStr, m_iClientID);

            if (objDs.Tables[0] != null)
            {
                foreach (DataRow dr in objDs.Tables[0].Rows)
                {
                    bAddLOB = false;
                    if ((iCodeID > 0) && (Conversion.ConvertObjToInt(dr["CODE_ID"], m_iClientID) == iCodeID))
                    {
                        bAddLOB = true;
                    }
                    else if (iCodeID == 0)
                    {
                        bAddLOB = GetLOBType(objSettings, bAddLOB, dr);
                    }

                    if (bAddLOB)
                    {
                        objXmlElement = objXmlDoc.CreateElement("LOBData");
                        objXmlElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                        objXmlElement.SetAttribute("label", Conversion.ConvertObjToStr(dr["SHORT_CODE"]) + "- " + Conversion.ConvertObjToStr(dr["CODE_DESC"]));

                        objXmlDoc.SelectSingleNode("//GetLOBs").AppendChild(objXmlElement);
                    }

                }

            }
        }

        private bool GetLOBType(SysSettings objSettings, bool bAddLOB, DataRow dr)
        {
            switch (Conversion.ConvertObjToStr(dr["SHORT_CODE"]))
            {
                case "GC":
                    if (objSettings.UseGCLOB)
                        bAddLOB = true;
                    break;
                case "DI":
                    if (objSettings.UseDILOB)
                        bAddLOB = true;
                    break;
                case "PC":
                    if (objSettings.UsePCLOB)
                        bAddLOB = true;
                    break;
                case "VA":
                    if (objSettings.UseVALOB)
                        bAddLOB = true;
                    break;
                case "WC":
                    if (objSettings.UseWCLOB)
                        bAddLOB = true;
                    break;
                case "HC":
                    if (objSettings.UseHCLOB)
                        bAddLOB = true;
                    break;
                case "LC":
                    if (objSettings.UseLCLOB)
                        bAddLOB = true;
                    break;
            }

            return bAddLOB;
        }

        public bool IsDefaultKeyDefined(int LOB)
        {
            int irowid;
            irowid = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, "SELECT ROW_ID FROM FINANCIAL_KEY WHERE LOB_CODE=" + LOB + " AND ( (CLAIM_TYPE =-1) OR (POLICY_LOB=-1) )"), m_iClientID);
            return irowid > 0;
        }

        public void GetPolicyLOB(XmlDocument objXmlDoc, int iCodeId, int iLOB)
        {
            XmlElement objXmlElement;
            DbConnection objconn;
            string sSQL;
            LocalCache objCache = new LocalCache(m_sConnStr, m_iClientID, localConfig, connectionStrings);
            string sShortCode = string.Empty;
            string sCodeDesc = string.Empty;

            if (iCodeId >= 0)
            {
                objconn = DbFactory.GetDbConnection(m_sConnStr);

                sSQL = "SELECT DISTINCT CODES.CODE_ID FROM GLOSSARY, CODES " +
                       "WHERE   GLOSSARY.SYSTEM_TABLE_NAME='POLICY_CLAIM_LOB' AND CODES.TABLE_ID= GLOSSARY.TABLE_ID AND  CODES.DELETED_FLAG <> -1 ";
                if (iCodeId > 0)
                {
                    sSQL = sSQL + " AND CODES.CODE_ID=" + iCodeId;
                }
                else
                {
                    if ((objconn.DatabaseType == eDatabaseType.DBMS_IS_ORACLE))
                    {
                        sSQL = sSQL + " AND CODES.CODE_ID NOT IN ( SELECT DISTINCT NVL( POLICY_LOB_CODE,0) FROM CLAIM WHERE LINE_OF_BUS_CODE=" + iLOB + ") ";
                        sSQL = sSQL + " AND CODES.CODE_ID NOT IN ( SELECT POLICY_LOB FROM FINANCIAL_KEY WHERE POLICY_LOB <> -1 AND LOB_CODE=" + iLOB + ") ";
                    }
                    else
                    {
                        sSQL = sSQL + " AND CODES.CODE_ID NOT IN ( SELECT DISTINCT ISNULL( POLICY_LOB_CODE,0) FROM CLAIM WHERE LINE_OF_BUS_CODE=" + iLOB + " ) ";
                        sSQL = sSQL + " AND CODES.CODE_ID NOT IN ( SELECT POLICY_LOB FROM FINANCIAL_KEY WHERE POLICY_LOB <> -1 AND LOB_CODE=" + iLOB + ") ";
                    }
                }

                using DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                while (objRdr.Read())
                {
                    objXmlElement = objXmlDoc.CreateElement("PolicyLOBData");
                    sShortCode = string.Empty;
                    sCodeDesc = string.Empty;
                    objCache.GetCodeInfo(Conversion.ConvertObjToInt(objRdr.GetValue(0), this.m_iClientID), ref sShortCode, ref sCodeDesc, LanguageCode);

                    objXmlElement.SetAttribute("value", Conversion.ConvertObjToStr(objRdr.GetValue(0)));
                    objXmlElement.SetAttribute("label", sShortCode + "- " + sCodeDesc);

                    objXmlDoc.SelectSingleNode("//GetPolicyLOBs").AppendChild(objXmlElement);
                }
            }
            else
            {
                objXmlElement = objXmlDoc.CreateElement("PolicyLOBData");
                objXmlElement.SetAttribute("value", iCodeId.ToString());
                var labelText = GetMLHeaderText("default", Globalization.GetPageId("FinancialKeySetup.aspx", m_iClientID));
                CheckDefaultMLData(ref objXmlElement, labelText);
                objXmlDoc.SelectSingleNode("//GetPolicyLOBs").AppendChild(objXmlElement);
            }
        }

        private static void CheckDefaultMLData(ref XmlElement objXmlElement, string labelText)
        {
            if (labelText.Contains("|^|"))
            {
                var labelTextArray = labelText.Split("|^|").ToList();
                objXmlElement.SetAttribute("label", labelTextArray.LastOrDefault());
            }
            else
            {
                objXmlElement.SetAttribute("label", labelText);
            }
        }

        private XmlElement GetNewElement(string p_sNodeName)
        {
            XmlDocument objXDoc;
            XmlElement objXMLElement;
            objXDoc = new XmlDocument();
            objXMLElement = objXDoc.CreateElement(p_sNodeName);
            return objXMLElement;
        }

        private XmlElement GetNewEleWithValue(string p_sNewNodeName, string p_sNodeValue)
        {
            XmlDocument objXDoc;
            XmlElement objXMLElement;
            objXDoc = new XmlDocument();
            objXMLElement = objXDoc.CreateElement(p_sNewNodeName);
            objXMLElement.InnerText = p_sNodeValue;
            return objXMLElement;
        }

        private string GetMLHeaderText(string key, string sPageID)
        {
            string sUserLangCode;
            sUserLangCode = LangCode.ToString();
            if (sUserLangCode == "0")
            {
                sUserLangCode = RMConfigurationManager.GetAppSetting(localConfig, "RMABaseLangCodeWithCulture", m_iClientID, LanguageCode, authToken).Split('|')[0].ToString();
            }
            return CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString(key, 0, sPageID, m_iClientID), sUserLangCode, localConfig);
        }

        public bool GetFinancialKeyFilter()
        {
            return Conversion.ConvertObjToBool(DbFactory.ExecuteScalar(m_sConnStr, "SELECT STR_PARM_VALUE FROM  PARMS_NAME_VALUE WHERE PARM_NAME='FINANCIAL_KEY_FILTER'"), m_iClientID);
        }

        public void Delete(int iFinancialRowId)
        {
            string sSQL;
            string sFinancialKeySQL;
            SysSettings objSettings;
            int iLOBID = 0;
            int iPolicyLOBID = 0;
            int iClaimTypeID = 0;

            try
            {
                objSettings = new SysSettings(m_sConnStr, m_iClientID, localConfig, connectionStrings);
                sFinancialKeySQL = "SELECT LOB_CODE,POLICY_LOB,CLAIM_TYPE  FROM FINANCIAL_KEY WHERE ROW_ID= " + iFinancialRowId;
                using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnStr, sFinancialKeySQL))
                {
                    if (objDbReader != null)
                    {
                        while (objDbReader.Read())
                        {
                            iLOBID = Conversion.ConvertObjToInt(objDbReader.GetValue("LOB_CODE"), m_iClientID);
                            iPolicyLOBID = Conversion.ConvertObjToInt(objDbReader.GetValue("POLICY_LOB"), m_iClientID);
                            iClaimTypeID = Conversion.ConvertObjToInt(objDbReader.GetValue("CLAIM_TYPE"), m_iClientID);
                        }
                    }
                }
                bool isClaimCreated = HasClaimCreated(iPolicyLOBID, iClaimTypeID, GetFinancialKeyFilter(), iLOBID);
                if (!isClaimCreated)
                {
                    using (DbConnection objConn = DbFactory.GetDbConnection(m_sConnStr))
                    {
                        objConn.Open();
                        sSQL = "DELETE FROM FINANCIAL_KEY WHERE ROW_ID=" + iFinancialRowId;
                        objConn.ExecuteNonQuery(sSQL);
                    }
                }
                else
                {
                    throw new RMAppException(CommonFunctions.FilterBusinessMessage(Globalization.GetString("FINANCIALKEYDELETE", m_iClientID), localConfig));
                }
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }
        public XmlDocument LoadData()
        {
            string sSQL;
            DbReader objDbReader = null;
            XmlDocument objXMLDocument;
            XmlElement objXMLChildElement;
            XmlElement objXMLElement;
            LocalCache objLocalCache = null;
            string sShortCode = string.Empty;
            string sDesc = string.Empty;
            int iCounter;
            int iCodeId;
            SysSettings objSettings;
            string sPageID;
            string sDisplayText = string.Empty;
            bool bHasFinancialSetUp = false;
            try
            {
                sPageID = Globalization.GetPageId("FinancialKeySetup.aspx", m_iClientID);
                objLocalCache = new LocalCache(m_sConnStr, m_iClientID, localConfig, connectionStrings);
                objXMLDocument = new XmlDocument();
                objXMLDocument.LoadXml(ROOT_TAG);
                objSettings = new SysSettings(m_sConnStr, m_iClientID, localConfig, connectionStrings);
                iCounter = 0;
                sSQL = "SELECT * FROM FINANCIAL_KEY ORDER BY ROW_ID DESC";
                objDbReader = DbFactory.GetDbReader(m_sConnStr, sSQL);
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(GetNewElement("FinancialKeyList"), false);
                objXMLElement.AppendChild(objXMLChildElement);
                objXMLElement = (XmlElement)objXMLElement.SelectSingleNode("FinancialKeyList");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(GetNewElement("listhead"), false);
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("LOB", GetMLHeaderText("lblgridLOB", sPageID)), true));
                if (GetFinancialKeyFilter())
                {
                    objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("financialcriteria", GetMLHeaderText("lblgridpolicylob", sPageID)), true));
                }
                else
                {
                    objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("financialcriteria", GetMLHeaderText("lblgridclaimtype", sPageID)), true));
                }

                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("IncClaimant", GetMLHeaderText("IncClaimant", sPageID)), true));
                if (objSettings.UsePolicyInterface)
                {
                    objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("IncPolCov", GetMLHeaderText("IncPolCov", sPageID)), true));

                    objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("IncLossType", GetMLHeaderText("IncLossType", sPageID)), true));
                }

                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("IncReserveType", GetMLHeaderText("IncReserveType", sPageID)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("IncReserveSubType", GetMLHeaderText("IncReserveSubType", sPageID)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("rowid", "rowid"), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("hasreserve", "hasreserve"), true));
                objXMLElement.AppendChild(objXMLChildElement);
                if (objDbReader != null)
                {
                    while (objDbReader.Read())
                    {
                        iCodeId = 0;
                        sShortCode = string.Empty;
                        sDesc = string.Empty;
                        sDisplayText = string.Empty;
                        objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(GetNewElement("option"), false);
                        objXMLChildElement.SetAttribute("ref", "/Document/Document/FinancialKeyList/option[" + (++iCounter).ToString() + "]");
                        bHasFinancialSetUp = true;
                        iCodeId = Conversion.ConvertObjToInt(objDbReader.GetValue("LOB_CODE"), m_iClientID);
                        objLocalCache.GetCodeInfo(iCodeId, ref sShortCode, ref sDesc);
                        sDisplayText = sShortCode + " - " + sDesc;
                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("LOB", sDisplayText), true));
                        this.GetCodeIdAndDisplayText(objDbReader, objLocalCache, sShortCode, sDesc, sPageID, ref sDisplayText);
                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("financialcriteria", sDisplayText), true));
                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("IncClaimant", Conversion.ConvertObjToBool(objDbReader.GetValue("INC_CLAIMANT"), m_iClientID).ToString()), true));
                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("IncReserveType", Conversion.ConvertObjToBool(objDbReader.GetValue("INC_RSVTYPE"), m_iClientID).ToString()), true));
                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("IncReserveSubType", Conversion.ConvertObjToBool(objDbReader.GetValue("INC_RSVSUBTYPE"), m_iClientID).ToString()), true));
                        if (objSettings.UsePolicyInterface)
                        {
                            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("IncPolCov", Conversion.ConvertObjToBool(objDbReader.GetValue("INC_POL_COVERAGE"), m_iClientID).ToString()), true));
                            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("IncLossType", Conversion.ConvertObjToBool(objDbReader.GetValue("INC_LOSS_TYPE"), m_iClientID).ToString()), true));
                        }
                        
                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("rowid", Conversion.ConvertObjToInt(objDbReader.GetValue("ROW_ID"), m_iClientID).ToString()), true));
                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("hasreserve", HasClaimCreated(Conversion.ConvertObjToInt(objDbReader.GetValue("POLICY_LOB"), m_iClientID), Conversion.ConvertObjToInt(objDbReader.GetValue("CLAIM_TYPE"), m_iClientID), GetFinancialKeyFilter(), Conversion.ConvertObjToInt(objDbReader.GetValue("LOB_CODE"), m_iClientID)).ToString()), true));
                        objXMLElement.AppendChild(objXMLChildElement);
                    }
                }

                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(GetNewElement("option"), false);
                objXMLChildElement.SetAttribute("ref", "/Document/Document/PolicySystemList/option[" + (++iCounter).ToString() + "]");
                objXMLChildElement.SetAttribute("type", "new");
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewElement("LOB"), false));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewElement("financialcriteria"), false));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewElement("IncClaimant"), false));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewElement("IncPolCov"), false));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewElement("IncLossType"), false));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewElement("IncReserveType"), false));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewElement("IncReserveSubType"), false));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewElement("hasreserve"), false));
                objXMLElement.AppendChild(objXMLChildElement);
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(GetNewElement("HasFinancialSetUp"), false);
                objXMLElement.AppendChild(objXMLChildElement);
                objXMLElement = (XmlElement)objXMLElement.SelectSingleNode("HasFinancialSetUp");
                objXMLElement.InnerText = bHasFinancialSetUp.ToString();
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(GetNewElement("FilterfinancialkeywithPolicyLOB"), false);
                objXMLElement.AppendChild(objXMLChildElement);
                objXMLElement = (XmlElement)objXMLElement.SelectSingleNode("FilterfinancialkeywithPolicyLOB");
                objXMLElement.InnerText = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(m_sConnStr, "SELECT STR_PARM_VALUE FROM  PARMS_NAME_VALUE WHERE PARM_NAME='FINANCIAL_KEY_FILTER'"));
                return objXMLDocument;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SetUpPolicySystem.LoadData.Err", m_iClientID), p_objEx);
            }
            finally
            {
                if (objDbReader != null)
                    objDbReader.Dispose();
                if (objLocalCache != null)
                    objLocalCache.Dispose();
            }
        }

        private void GetCodeIdAndDisplayText(DbReader objDbReader, LocalCache objLocalCache, string sShortCode, string sDesc, string sPageID, ref string sDisplayText)
        {
            int iCodeId;

            if (GetFinancialKeyFilter())
            {

                iCodeId = Conversion.ConvertObjToInt(objDbReader.GetValue("POLICY_LOB"), m_iClientID);
            }
            else
            {
                iCodeId = Conversion.ConvertObjToInt(objDbReader.GetValue("CLAIM_TYPE"), m_iClientID);
            }


            if (iCodeId == -1)
            {
                sDisplayText = GetMLHeaderText("default", sPageID);
            }
            else
            {
                objLocalCache.GetCodeInfo(iCodeId, ref sShortCode, ref sDesc);
                sDisplayText = sShortCode + " - " + sDesc;
            }
        }
    }

}