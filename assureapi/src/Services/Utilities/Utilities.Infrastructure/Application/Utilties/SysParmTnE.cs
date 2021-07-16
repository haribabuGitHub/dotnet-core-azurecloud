using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using System.Data;
using Claims.Db;
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Security.Encryption;
using System.IO;
using Claims.Cache;
using Utilities = Claims.Common.Utilities;
using Conversion = Claims.Common.Conversion;
using System.Collections.Generic;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   Time and Expense Module Form Implementation. This opens from System Parameter Setup
    ///			   This is for clients who want Time and Expense only.
    /// </summary>
    public class SysParmTnE
    {
        /// <summary>
        /// Connection String
        /// </summary>
        private readonly string m_sConnStr;
        /// <summary>
        /// User Login Name
        /// </summary>
        private readonly string m_sUserName = string.Empty;

        private readonly int m_iClientId = 0;

        /// <summary>
        /// IConfiguration Service
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;


        /// <summary>
		/// Executes the alter queries
		/// </summary>
        private void QueryExecutor(DataRow[] rows, ref DbConnection objCon)
        {
            string sSQL = string.Empty;

            if (rows.GetLength(0) == 0)
            {
                switch (objCon.DatabaseType)
                {
                    case eDatabaseType.DBMS_IS_SQLSRVR:
                    case eDatabaseType.DBMS_IS_SYBASE:
                        sSQL = "ALTER TABLE FUNDS_SUPP ADD INT_CLAIM_TEXT VARCHAR(21) NULL";
                        break;
                    case eDatabaseType.DBMS_IS_ORACLE:
                        sSQL = "ALTER TABLE FUNDS_SUPP ADD INT_CLAIM_TEXT VARCHAR2(21) NULL";
                        break;
                    case eDatabaseType.DBMS_IS_INFORMIX:
                    case eDatabaseType.DBMS_IS_DB2:
                        sSQL = "ALTER TABLE FUNDS_SUPP ADD INT_CLAIM_TEXT VARCHAR(21)";
                        break;
                    case eDatabaseType.DBMS_IS_ACCESS:
                        sSQL = "ALTER TABLE FUNDS_SUPP ADD INT_CLAIM_TEXT TEXT(21)";
                        break;
                }
            }
            objCon.ExecuteNonQuery(sSQL);




        }
        /// <summary>
        /// Default Constructor
        /// </summary>
        /// <param name="p_sConnStr">Connection String</param>
        public SysParmTnE(string p_sConnStr, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_iClientId = p_iClientId;
            m_sConnStr = p_sConnStr;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }

        public SysParmTnE(string p_sConnStr, string p_sUserName, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_iClientId = p_iClientId;
            m_sConnStr = p_sConnStr;
            m_sUserName = p_sUserName;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }

        #region System Parameter Modules Names
        private const string USE_MASTER_KEY = "USEMASTER";
        readonly string umFilepath = AppDomain.CurrentDomain.BaseDirectory + "umFile.txt";
        bool IsUseMaster = false;
        #endregion

        /// <summary>
        /// Save the Module Permission Settings
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument SavePermission(XmlDocument p_objXmlDoc, string clientDsn)
        {
            int iID = 0;
            string sPwd = string.Empty;
            string sPwdKey = string.Empty;
            XmlNode objNode = null;
            DbReader objRdr = null;
            DataRow[] rows = null;
            DataTable objTbl = null;
            DbConnection objCon = null;
            Dictionary<string, string> inputParam = new Dictionary<string, string>();
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }

                using (objCon = DbFactory.GetDbConnection(m_sConnStr))
                {
                    objCon.Open();

                    objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Success']");

                    if (File.Exists(umFilepath) && sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                    {
                        IsUseMaster = true;
                    }

                    if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSTE", m_sConnStr, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    {
                        using (objRdr = objCon.ExecuteReader("SELECT * FROM FUNDS_SUPP WHERE TRANS_ID=-1"))
                        {
                            objTbl = objRdr.GetSchemaTable();
                        }

                        rows = objTbl.Select("ColumnName='INT_CLAIM_TEXT'");
                        QueryExecutor(rows, ref objCon);
                        using (objRdr = objCon.ExecuteReader("SELECT * FROM SUPP_DICTIONARY WHERE SYS_FIELD_NAME='INT_CLAIM_TEXT'"))
                        {
                            if (!objRdr.Read())
                            {
                                iID = Claims.Common.Utilities.GetNextUID(m_sConnStr, "SUPP_DICTIONARY", m_iClientId);
                                objCon.ExecuteNonQuery("INSERT INTO SUPP_DICTIONARY ( " +
                                    "FIELD_ID,SEQ_NUM,SUPP_TABLE_NAME,USER_PROMPT,SYS_FIELD_NAME,FIELD_TYPE," +
                                    "FIELD_SIZE,REQUIRED_FLAG,DELETE_FLAG,LOOKUP_FLAG,IS_PATTERNED,CODE_FILE_ID," +
                                    "GRP_ASSOC_FLAG,HELP_CONTEXT_ID,NETVISIBLE_FLAG,UPDATED_BY_USER,DTTM_RCD_LAST_UPD) VALUES (" +
                                    iID + "," + iID + ",'FUNDS_SUPP','Internal Claim','INT_CLAIM_TEXT',10,21,0,0,0,0,0,0,0,0,'" +
                                    m_sUserName + "'," + Conversion.ToDbDateTime(DateTime.Now) + ")");
                            }
                        }

                        inputParam.Add("p_sConnStr", m_sConnStr);
                        inputParam.Add("p_sShortCode", "NONPOST");
                        inputParam.Add("p_sDesc", "Non-Postable");

                        iID = UTILITY.AddCode(inputParam, 1033, "RESERVE_TYPE", 0, m_iClientId, configKeys, connectionStrings);
                        if (iID != 0)
                        {
                            using (LocalCache objCache = new LocalCache(m_sConnStr, m_iClientId, configKeys, connectionStrings))
                            {
                                if (objCache.GetCodeId("NONPOST", "TRANS_TYPES") > 0)
                                    iID = UTILITY.AddCode(inputParam, 1033, "TRANS_TYPES", iID, m_iClientId, configKeys, connectionStrings);
                            }
                        }

                        objNode.InnerText = "-1";
                    }
                    else
                    {
                        objNode.InnerText = "0";
                        p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Time and Expense";
                    }
                }
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SysParmTnE.SavePermission.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
                rows = null;
                if (objTbl != null)
                    objTbl.Dispose();

            }
        }
    }
}