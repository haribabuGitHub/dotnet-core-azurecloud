using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Conversion = Claims.Common.Conversion;
using Claims.Db;
using System.Data;
using System.Text;
using Claims.Security;
using Claims.ExceptionTypes;
using Claims.Settings;
using Claims.Models;
using Claims.Cache;
using Claims.Common;
using Constants = Claims.Security.Constants;

namespace Claims.Application.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   Implements the User Privileges Setup Form
    /// </summary>
    public class UserPrivileges : IDisposable
    {
        /// <summary>
        /// Dsn ID
        /// </summary>
        int m_iDSNId = 0;

        /// <summary>
        /// Language Code for the user
        /// </summary>
        int m_iLangCode = 0;

        /// <summary>
        /// Line of Business Code
        /// </summary>
        int m_iRecordId = 0;

        /// <summary>
        /// Connection String
        /// </summary>
        string m_sConnStr = "";

        /// <summary>
        /// Security Dsn
        /// </summary>
        string m_sSecDsn = "";

        /// <summary>
        /// User Login Name
        /// </summary>
        string m_sUserName = "";

        /// <summary>
        /// Input/Output XmlDocument
        /// </summary>
        XmlDocument m_objXmlDoc = null;

        /// <summary>
        /// Dataset to Cache User Table
        /// </summary>
        DataSet m_objDsUserTbl = null;

        /// <summary>
        /// Dataset to Cache User Groups
        /// </summary>
        DataSet m_objDsUserGrps = null;

        private int m_iClientId = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        #region Properties

        public int LanguageCode
        {
            get
            {
                return m_iLangCode;
            }
            set
            {
                m_iLangCode = value;
            }
        }
        #endregion

       
        /// <summary>
        /// Default Constructor
        /// </summary>
        /// <param name="p_sUserName">User Name</param>
        /// <param name="p_sPassword">Password</param>
        /// <param name="p_sDatabaseName">Dsn Name</param>
        public UserPrivileges(string p_sUserName, string p_sPassword, string p_sDatabaseName, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_iClientId = p_iClientId;
            UserLogin objUserLogin = new UserLogin(p_sUserName, p_sDatabaseName, m_iClientId, configJson, ConnectionStringKeys);
            m_iDSNId = objUserLogin.objRiskmasterDatabase.DataSourceId;
            m_sConnStr = objUserLogin.objRiskmasterDatabase.ConnectionString;
            m_sSecDsn = ConnectionStringKeys.RMXSecurity;
            m_sUserName = p_sUserName;      
            objUserLogin = null;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }

        /// <summary>
        /// Get method returns the data for User Privileges
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml structure document</param>
        /// <returns>Xml Document with Data</returns>
        public XmlDocument Get(XmlDocument p_objXmlDocument)
        {
            LocalCache objCache = null;
            XmlElement objLOB = null;
            XmlElement objLOBControl = null;
			
            SysSettings objSettings = null;
            XmlElement objElement = null;
            int iSelectedUserId = 0;
            int iSelectedGroupId = 0;
			
            string sCarrierClaim = string.Empty;
            try
            {
                m_objXmlDoc = p_objXmlDocument;
               
                objSettings = new SysSettings(m_sConnStr, m_iClientId, configKeys, connectionStrings);
                

                //Get LOB
                objLOB = (XmlElement)p_objXmlDocument.SelectSingleNode("//LineOfBusiness");
                if (objLOB.InnerText != "")
                    m_iRecordId = Conversion.ConvertStrToInteger(objLOB.InnerText);

                //Get selected user/group id
                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//selecteduser");
                if (objElement.InnerText != "")
                    iSelectedUserId = Conversion.ConvertStrToInteger(objElement.InnerText);

                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//selectedgroup");
                if (objElement.InnerText != "")
                    iSelectedGroupId = Conversion.ConvertStrToInteger(objElement.InnerText);

                //Load LOB Combo
                objCache = new LocalCache(m_sConnStr, m_iClientId, configKeys, connectionStrings);
                UTILITY.LoadListWithCodes(m_sConnStr, p_objXmlDocument, "LOB", objCache.GetTableId("LINE_OF_BUSINESS"), m_iClientId, configKeys, connectionStrings);
                objCache.Dispose();

                
                objLOBControl = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='LOB']");
                if (objLOBControl != null)
                {
                    for (int i = (objLOBControl.ChildNodes.Count - 1); i >= 0; i--)
                    {
                        switch (objLOBControl.ChildNodes[i].Attributes["value"].Value)
                        {
                            case "241":
                                if (!objSettings.UseGCLOB)
                                    objLOBControl.RemoveChild(objLOBControl.ChildNodes[i]);
                                break;
                            case "242":
                                if (!objSettings.UseVALOB )
                                    objLOBControl.RemoveChild(objLOBControl.ChildNodes[i]);
                                break;
                            case "243":
                                if (!objSettings.UseWCLOB)
                                    objLOBControl.RemoveChild(objLOBControl.ChildNodes[i]);
                                break;
                            case "844":
                                if (!objSettings.UseDILOB )
                                    objLOBControl.RemoveChild(objLOBControl.ChildNodes[i]);
                                break;
                            case "845":
                                if (!objSettings.UsePCLOB )
                                    objLOBControl.RemoveChild(objLOBControl.ChildNodes[i]);
                                break;
                            case "846":
                                if (!objSettings.UseLCLOB)
                                    objLOBControl.RemoveChild(objLOBControl.ChildNodes[i]);
                                break;
                            
                            case "847":
                                if (!objSettings.UseHCLOB)
                                    objLOBControl.RemoveChild(objLOBControl.ChildNodes[i]);
                                break;
                            
                        }
                    }

                
                    if (m_iRecordId == 0)
                    {
                                     
                        m_iRecordId = Conversion.ConvertStrToInteger(((XmlElement)objLOBControl.ChildNodes[0]).GetAttribute("value"));
                    }
                }
                //Load Users and Groups
                LoadGroupUserList();

                //Load the Limit Flags
                LoadLimitFlags(m_iRecordId);

                LoadReserveCombo();

               
                //Load the List Tabs
                if (iSelectedUserId > 0 || iSelectedGroupId > 0)
                {

                    string sUserGroupId = string.Empty;
                    if (iSelectedGroupId > 0)
                        sUserGroupId = string.Format("GROUP_ID ={0}", iSelectedGroupId);

                    if (iSelectedUserId > 0)
                        sUserGroupId = string.Format("USER_ID ={0}", iSelectedUserId);

                    StringBuilder sbSQL = new StringBuilder();
                    sbSQL.Append(string.Format("SELECT * FROM RESERVE_LIMITS WHERE LINE_OF_BUS_CODE = {0} ", m_iRecordId));
                    sbSQL.Append(" AND " + sUserGroupId + " ORDER BY USER_ID,GROUP_ID");
                    LoadLists("ReserveLimitsList", sbSQL.ToString(), sCarrierClaim);

                    sbSQL.Length = 0;
                    sbSQL.Append(string.Format("SELECT * FROM PRT_CHECK_LIMITS WHERE LINE_OF_BUS_CODE = {0} ", m_iRecordId));
                    sbSQL.Append(" AND " + sUserGroupId + " ORDER BY USER_ID,GROUP_ID");
                    LoadLists("PrintCheckLimitsList", sbSQL.ToString(), sCarrierClaim);

                    sbSQL.Length = 0;
                    sbSQL.Append(string.Format("SELECT * FROM FUNDS_LIMITS WHERE LINE_OF_BUS_CODE = {0} ", m_iRecordId));
                    sbSQL.Append(" AND " + sUserGroupId + " ORDER BY USER_ID,GROUP_ID");
                    LoadLists("PaymentLimitsList", sbSQL.ToString(), sCarrierClaim);

                    sbSQL.Length = 0;
                    sbSQL.Append(string.Format("SELECT * FROM FUNDS_DET_LIMITS WHERE LINE_OF_BUS_CODE = {0} ", m_iRecordId));
                    sbSQL.Append(" AND " + sUserGroupId + " ORDER BY USER_ID,GROUP_ID");
                    LoadLists("PayDetailLimitsList", sbSQL.ToString(), sCarrierClaim);

                    sbSQL.Length = 0;
                    sbSQL.Append(string.Format("SELECT * FROM CLAIM_ACC_LIMITS WHERE LINE_OF_BUS_CODE = {0} ", m_iRecordId));
                    sbSQL.Append(" AND " + sUserGroupId + " ORDER BY USER_ID,GROUP_ID");
                    LoadLists("ClaimLimitsList", sbSQL.ToString(), sCarrierClaim);

                    sbSQL.Length = 0;
                    sbSQL.Append("SELECT * FROM EVENT_ACC_LIMITS WHERE ");
                    sbSQL.Append(sUserGroupId + " ORDER BY USER_ID,GROUP_ID");
                    LoadLists("EventTypeList", sbSQL.ToString(), sCarrierClaim);

                    sbSQL.Length = 0;
                    sbSQL.Append(string.Format("SELECT * FROM CL_RES_PAY_LMTS WHERE LINE_OF_BUS_CODE = {0} ", m_iRecordId));
                    sbSQL.Append(" AND " + sUserGroupId + " ORDER BY USER_ID,GROUP_ID");
                    LoadLists("PerClaimPayLimitsList", sbSQL.ToString(), sCarrierClaim);

                   
                    sbSQL.Length = 0;
                    sbSQL.Append(string.Format("SELECT * FROM CLAIM_INCURRED_LIMITS WHERE LINE_OF_BUS_CODE = {0} ", m_iRecordId));
                    sbSQL.Append(" AND " + sUserGroupId + " ORDER BY USER_ID,GROUP_ID");
                    LoadLists("ClaimsTotalIncurredLimitsList", sbSQL.ToString(), sCarrierClaim);
                  
                }
                
            

                return p_objXmlDocument;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("UserPrivileges.Get.GetErr", m_iClientId), p_objEx);
            }
            finally
            {
                if (objCache != null)
                {
                    objCache.Dispose();
                    objCache = null;
                }
                objLOB = null;
                objSettings = null;
            }
        }

       
        /// <summary>
        /// Public method for Saving User Privileges
        /// </summary>
        /// <param name="p_objXmlDoc">Input xml document with data</param>
        /// <returns>Saved xml document with data</returns>
        public XmlDocument Save(XmlDocument p_objXmlDoc)
        {
            XmlElement objAction = null;
            objAction = (XmlElement)p_objXmlDoc.SelectSingleNode("//actionSelectedOnScreen");

            switch (objAction.InnerText)
            {
                case "CheckBoxSelected":
                    EnableLimitsSave(p_objXmlDoc);
                    break;
                case "AddLimit":
                    AddLimit(p_objXmlDoc);
                    break;
                case "DeleteLimit":
                    DeleteLimit(p_objXmlDoc);
                    break;
            }
            return p_objXmlDoc;
        }

        private void EnableLimitsSave(XmlDocument p_objXmlDoc)
        {
            XmlElement objLOB = null;
            XmlElement objSelectedTab = null;
            int iRecordId = 0;
            string sSQL = string.Empty;
            XmlElement objEnableLimits = null;
            string sEnableLimits = string.Empty;
           
            XmlElement objEnableLimitsUser = null;
            string sEnableLimitsUser = string.Empty;
           
            DbConnection objCon = null;
            DbCommand objCmd = null;

            try
            {
                //Get LOB
                objLOB = (XmlElement)p_objXmlDoc.SelectSingleNode("//LineOfBusiness");
                if (objLOB.InnerText != "")
                    iRecordId = Conversion.ConvertStrToInteger(objLOB.InnerText);

                //get selected tab
                objSelectedTab = (XmlElement)p_objXmlDoc.SelectSingleNode("//SelectedTab");

                objEnableLimits = (XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/EnableLimits");
                if (objEnableLimits.InnerText == "true")
                    sEnableLimits = "1";
                else
                    sEnableLimits = "0";
                
                objEnableLimitsUser = (XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/EnableLimitsUsers");
                if (objEnableLimitsUser.InnerText == "true")
                    sEnableLimitsUser = "1";
                else
                    sEnableLimitsUser = "0";

                if (sEnableLimits.Equals("0") && sEnableLimitsUser.Equals("1"))
                    sEnableLimitsUser = "0";
                
                switch (objSelectedTab.InnerText)
                {
                   
                    case "ReserveLimits":
                        sSQL = "UPDATE SYS_PARMS_LOB SET RES_LMT_FLAG=" + sEnableLimits +
                            ",RES_LMT_USR_FLAG=" + sEnableLimitsUser +
                            ",UPDATED_BY_USER='" + m_sUserName +
                            "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) +
                            " WHERE LINE_OF_BUS_CODE=" + iRecordId;
                        break;
                    case "PrintCheckLimits":
                        sSQL = "UPDATE SYS_PARMS_LOB SET PRT_CHK_LMT_FLAG=" + sEnableLimits +
                            ",PRT_CHK_LMT_USR_FLAG=" + sEnableLimitsUser +
                            ",UPDATED_BY_USER='" + m_sUserName +
                            "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) +
                            " WHERE LINE_OF_BUS_CODE=" + iRecordId;
                        break;
                    case "PaymentLimits":
                        sSQL = "UPDATE SYS_PARMS_LOB SET PAY_LMT_FLAG=" + sEnableLimits +
                            ",PAY_LMT_USR_FLAG=" + sEnableLimitsUser +
                            ",UPDATED_BY_USER='" + m_sUserName +
                            "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) +
                            " WHERE LINE_OF_BUS_CODE=" + iRecordId;
                        break;
                    case "PayDetailLimits":
                        sSQL = "UPDATE SYS_PARMS_LOB SET PAY_DET_LMT_FLAG=" + sEnableLimits +
                            ",PAY_DET_LMT_USR_FLAG=" + sEnableLimitsUser +
                            ",UPDATED_BY_USER='" + m_sUserName +
                            "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) +
                            " WHERE LINE_OF_BUS_CODE=" + iRecordId;
                        break;
                    case "ClaimLimits":
                        sSQL = "UPDATE SYS_PARMS_LOB SET CLM_ACC_LMT_FLAG=" + sEnableLimits +
                              ",CLM_ACC_LMT_USR_FLAG=" + sEnableLimitsUser +
                            ",UPDATED_BY_USER='" + m_sUserName +
                            "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) +
                            " WHERE LINE_OF_BUS_CODE=" + iRecordId;
                        break;
                    case "EventTypeLimits":
                        sSQL = "UPDATE SYS_PARMS SET EV_TYPE_ACC_FLAG =" + sEnableLimits +
                            ",EV_TYPE_ACC_USR_FLAG=" + sEnableLimitsUser +
                        ",UPDATED_BY_USER='" + m_sUserName +
                        "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now);
                        break;
                    case "PerClaimPayLimits":
                        sSQL = "UPDATE SYS_PARMS_LOB SET PER_CL_LMT_FLAG=" + sEnableLimits +
                            ",PER_CL_LMT_USR_FLAG=" + sEnableLimitsUser +
                            ",UPDATED_BY_USER='" + m_sUserName +
                            "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) +
                            " WHERE LINE_OF_BUS_CODE=" + iRecordId;
                        break;
                    
                    case "ClaimsTotalIncurredLimits":
                        sSQL = "UPDATE SYS_PARMS_LOB SET CLM_INC_LMT_FLAG=" + sEnableLimits +
                            ",CLM_INC_LMT_USR_FLAG=" + sEnableLimitsUser +
                            ",UPDATED_BY_USER='" + m_sUserName +
                            "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) +
                            " WHERE LINE_OF_BUS_CODE=" + iRecordId;
                        break;
                    
                }

                objCon = DbFactory.GetDbConnection(m_sConnStr);
                objCon.Open();
                objCmd = objCon.CreateCommand();
                objCmd.CommandType = CommandType.Text;
                objCmd.CommandText = sSQL;
                objCmd.ExecuteNonQuery();
                objCon.Close();
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("UserPrivileges.Save.SaveErr", m_iClientId), p_objEx);
            }
            finally
            {
                if (objCon != null)
                {
                    objCon.Dispose();
                    objCon = null;
                }
                objLOB = null;
                objSelectedTab = null;
                objEnableLimits = null;
                objCmd = null;
            }
        }


        private void AddLimit(XmlDocument p_objXmlDoc)
        {
            XmlElement objSelectedTab = null;
            DbConnection objCon = null;
            DbCommand objCmd = null;
            string sUserGroup = string.Empty;
            string[] sarrUserGroups = null;
            DbReader objRdr = null;
            string sSQL = string.Empty;
            XmlElement objLOB = null;
            XmlElement objElement = null;

            string sLOB = string.Empty;
            string sGroupId = string.Empty;

            string sUserId = string.Empty;
            string sReserveType = string.Empty;
            double dblMaxAmount = 0;

            string sClaimStatus = string.Empty;
            string sClaimType = string.Empty;
            string sAllowCreate = string.Empty;
            string sAllowAccess = string.Empty;
            string sEventType = string.Empty;

            int iSelectedUserId = 0;
            int iSelectedGroupId = 0;
            string sHasOverRideAuthority = string.Empty;    
            string sPreventPayAboveLmt = string.Empty;      
           
            int iCounter = 0;
            string strCodeID = string.Empty;
            string sResTypeValue = string.Empty;
            LOCParms objLOCparms;
            XmlDocument objXMLDom = null;
            
            try
            {
                //Get LOB
                objLOB = (XmlElement)p_objXmlDoc.SelectSingleNode("//LineOfBusiness");
                if (objLOB.InnerText != "")
                    sLOB = objLOB.InnerText;

                //get selected tab
                objSelectedTab = (XmlElement)p_objXmlDoc.SelectSingleNode("//SelectedTab");

                
                objElement = (XmlElement)p_objXmlDoc.SelectSingleNode("//selecteduser");
                if (objElement.InnerText != "")
                    iSelectedUserId = Conversion.ConvertStrToInteger(objElement.InnerText);

                objElement = (XmlElement)p_objXmlDoc.SelectSingleNode("//selectedgroup");
                if (objElement.InnerText != "")
                    iSelectedGroupId = Conversion.ConvertStrToInteger(objElement.InnerText);
                
              
                sarrUserGroups = ((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/SelectedUserGroup")).InnerText.Split(' ');
              
                objCon = DbFactory.GetDbConnection(m_sConnStr);
                objCon.Open();
                objCmd = objCon.CreateCommand();
                objCmd.CommandType = CommandType.Text;

                for (int i = 0; i < sarrUserGroups.Length; i++)
                {
                    if (iSelectedUserId > 0)
                    {
                        sGroupId = "0";
                        sUserId = sarrUserGroups[i];
                    }
                    else
                    {
                        sUserId = "0";
                        sGroupId = sarrUserGroups[i];
                    }


                    switch (objSelectedTab.InnerText)
                    {
                        case "ReserveLimits":
                            sReserveType = ((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/ReserveType")).InnerText;
                            dblMaxAmount = Conversion.ConvertStrToDouble(((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/MaxAmount")).InnerText);
                        
                            sClaimType = ((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/ClaimType")).Attributes["codeid"].Value;
                            if (sClaimType == string.Empty)
                                sClaimType = "0";

                            sSQL = "SELECT * FROM RESERVE_LIMITS WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                            sSQL = sSQL + " AND LINE_OF_BUS_CODE = " + sLOB + " AND RESERVE_TYPE_CODE = " + sReserveType + " AND CLAIM_TYPE_CODE = " + sClaimType; 

                            objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                            if (objRdr.Read())
                            {
                                objRdr.Close();
                           
                                sSQL = "UPDATE RESERVE_LIMITS SET MAX_AMOUNT=" + dblMaxAmount.ToString() + ",UPDATED_BY_USER='" + m_sUserName;
                                sSQL = sSQL + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + " WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                                sSQL = sSQL + " AND LINE_OF_BUS_CODE = " + sLOB + " AND RESERVE_TYPE_CODE = " + sReserveType + " AND CLAIM_TYPE_CODE = " + sClaimType;
                            }
                            else
                            {
                               
                                sSQL = "INSERT INTO RESERVE_LIMITS(GROUP_ID,USER_ID,LINE_OF_BUS_CODE,RESERVE_TYPE_CODE,MAX_AMOUNT,UPDATED_BY_USER,DTTM_RCD_LAST_UPD,CLAIM_TYPE_CODE) VALUES(" +
                                    sGroupId + "," + sUserId + "," + sLOB + "," + sReserveType + "," + dblMaxAmount.ToString() + ",'" + m_sUserName + "'," + Conversion.ToDbDateTime(DateTime.Now) + "," + sClaimType + ")";
                            }
                            break;
                        case "PrintCheckLimits":
                            dblMaxAmount = Conversion.ConvertStrToDouble(((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/MaxAmount")).InnerText);
                            
                            sClaimType = ((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/ClaimType")).Attributes["codeid"].Value;
                            if (sClaimType == string.Empty)
                                sClaimType = "0";

                            sSQL = "SELECT * FROM PRT_CHECK_LIMITS WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                            sSQL = sSQL + " AND LINE_OF_BUS_CODE = " + sLOB + " AND CLAIM_TYPE_CODE = " + sClaimType; 

                            objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                            if (objRdr.Read())       
                            {
                                objRdr.Close();
                                sSQL = "UPDATE PRT_CHECK_LIMITS SET MAX_AMOUNT=" + dblMaxAmount.ToString() + " WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                                sSQL = sSQL + " AND LINE_OF_BUS_CODE = " + sLOB + " AND CLAIM_TYPE_CODE = " + sClaimType; 
                            }
                            else
                            {
                                sSQL = "INSERT INTO PRT_CHECK_LIMITS(GROUP_ID,USER_ID,LINE_OF_BUS_CODE,MAX_AMOUNT,CLAIM_TYPE_CODE) VALUES(" +
                                    sGroupId + "," + sUserId + "," + sLOB + "," + dblMaxAmount.ToString() + "," + sClaimType + ")"; 
                            }
                            break;
                        case "PaymentLimits":
                            dblMaxAmount = Conversion.ConvertStrToDouble(((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/MaxAmount")).InnerText);
                           
                            sClaimType = ((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/ClaimType")).Attributes["codeid"].Value;
                            if (sClaimType == string.Empty)
                                sClaimType = "0";

                            sSQL = "SELECT * FROM FUNDS_LIMITS WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                            sSQL = sSQL + " AND LINE_OF_BUS_CODE = " + sLOB + " AND CLAIM_TYPE_CODE = " + sClaimType;

                            objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                            if (objRdr.Read())
                            {
                                objRdr.Close();
                             
                                sSQL = "UPDATE FUNDS_LIMITS SET MAX_AMOUNT=" + dblMaxAmount.ToString() + ",UPDATED_BY_USER='" + m_sUserName;
                                sSQL = sSQL + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + " WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                                sSQL = sSQL + " AND LINE_OF_BUS_CODE = " + sLOB + " AND CLAIM_TYPE_CODE =" + sClaimType;
                            }
                            else
                            {
                                sSQL = "INSERT INTO FUNDS_LIMITS(GROUP_ID,USER_ID,LINE_OF_BUS_CODE,MAX_AMOUNT,UPDATED_BY_USER,DTTM_RCD_LAST_UPD,CLAIM_TYPE_CODE) VALUES(" +
                                    sGroupId + "," + sUserId + "," + sLOB + "," + dblMaxAmount.ToString() + ",'" + m_sUserName + "'," + Conversion.ToDbDateTime(DateTime.Now) + "," + sClaimType +")";
                            }
                            break;
                           
                        case "ClaimsTotalIncurredLimits":
                            dblMaxAmount = Conversion.ConvertStrToDouble(((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/MaxAmount")).InnerText);
                                                       
                            sClaimType = ((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/ClaimType")).Attributes["codeid"].Value;
                            if (sClaimType == string.Empty)
                                sClaimType = "0";

                            sSQL = "SELECT * FROM CLAIM_INCURRED_LIMITS WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;                            
                            sSQL = sSQL + " AND LINE_OF_BUS_CODE = " + sLOB + " AND CLAIM_TYPE_CODE = " + sClaimType;

                            objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                            if (objRdr.Read())
                            {
                                objRdr.Close();

                                sSQL = "UPDATE CLAIM_INCURRED_LIMITS SET MAX_AMOUNT=" + dblMaxAmount.ToString() + ",UPDATED_BY_USER='" + m_sUserName;                               
                                sSQL = sSQL + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + " WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                                sSQL = sSQL + " AND LINE_OF_BUS_CODE = " + sLOB + " AND CLAIM_TYPE_CODE =" + sClaimType;
                            }
                            else
                            {
                                sSQL = "INSERT INTO CLAIM_INCURRED_LIMITS(GROUP_ID,USER_ID,LINE_OF_BUS_CODE,MAX_AMOUNT,UPDATED_BY_USER,DTTM_RCD_LAST_UPD,CLAIM_TYPE_CODE) VALUES(" +
                                sGroupId + "," + sUserId + "," + sLOB + "," + dblMaxAmount.ToString() + ",'" + m_sUserName + "'," + Conversion.ToDbDateTime(DateTime.Now) + "," + sClaimType +" )";                                                               
                            }
                            break;
                        
                        case "PayDetailLimits":
                            sReserveType = ((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/ReserveType")).InnerText;
                            dblMaxAmount = Conversion.ConvertStrToDouble(((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/MaxAmount")).InnerText);
                       
                            sClaimType = ((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/ClaimType")).Attributes["codeid"].Value;
                            if (sClaimType == string.Empty)
                                sClaimType = "0";

                            sSQL = "SELECT * FROM FUNDS_DET_LIMITS WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                            sSQL = sSQL + " AND LINE_OF_BUS_CODE = " + sLOB + " AND RESERVE_TYPE_CODE = " + sReserveType + " AND CLAIM_TYPE_CODE = " + sClaimType; 

                            objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                            if (objRdr.Read())
                            {
                                objRdr.Close();
                              
                                sSQL = "UPDATE FUNDS_DET_LIMITS SET MAX_AMOUNT=" + dblMaxAmount.ToString() + ",UPDATED_BY_USER='" + m_sUserName;
                                sSQL = sSQL + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + " WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                                sSQL = sSQL + " AND LINE_OF_BUS_CODE = " + sLOB + " AND RESERVE_TYPE_CODE = " + sReserveType +" AND CLAIM_TYPE_CODE=" + sClaimType;
                            }
                            else
                            {
                                sSQL = "INSERT INTO FUNDS_DET_LIMITS(GROUP_ID,USER_ID,LINE_OF_BUS_CODE,RESERVE_TYPE_CODE,MAX_AMOUNT,UPDATED_BY_USER,DTTM_RCD_LAST_UPD,CLAIM_TYPE_CODE) VALUES(" +
                                    sGroupId + "," + sUserId + "," + sLOB + "," + sReserveType + "," + dblMaxAmount.ToString() + ",'" + m_sUserName + "'," + Conversion.ToDbDateTime(DateTime.Now) + "," + sClaimType +")";
                            }
                            break;
                        case "ClaimLimits":
                            sClaimType = ((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/ClaimType")).Attributes["codeid"].Value;
                            if (sClaimType == string.Empty)
                                sClaimType = "0";

                            sClaimStatus = ((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/ClaimStatus")).Attributes["codeid"].Value;
                            if (sClaimStatus == string.Empty)
                                sClaimStatus = "0";

                            if (((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/AllowCreate")).InnerText == "True")
                                sAllowCreate = "1";
                            else
                                sAllowCreate = "0";

                            if (((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/AllowAccess")).InnerText == "True")
                                sAllowAccess = "1";
                            else
                                sAllowAccess = "0";

                            sSQL = "SELECT * FROM CLAIM_ACC_LIMITS WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                            sSQL = sSQL + " AND CLAIM_TYPE_CODE = " + sClaimType + " AND CLAIM_STATUS_CODE = " + sClaimStatus + " AND LINE_OF_BUS_CODE =" + sLOB; // edit by Rahul - mits 9772

                            objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                            if (objRdr.Read())
                            {
                                objRdr.Close();
                                sSQL = "UPDATE CLAIM_ACC_LIMITS SET CREATE_FLAG=" + sAllowCreate + " ,ACCESS_FLAG=" + sAllowAccess + " WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                                sSQL = sSQL + " AND CLAIM_TYPE_CODE = " + sClaimType + " AND CLAIM_STATUS_CODE = " + sClaimStatus + " AND LINE_OF_BUS_CODE =" + sLOB; // edit by Rahul - mits 9772
                            }
                            else
                            {
                                sSQL = "INSERT INTO CLAIM_ACC_LIMITS(GROUP_ID,USER_ID,LINE_OF_BUS_CODE,CLAIM_TYPE_CODE,CREATE_FLAG,ACCESS_FLAG,CLAIM_STATUS_CODE) VALUES(" +
                                    sGroupId + "," + sUserId + "," + sLOB + "," + sClaimType + "," + sAllowCreate + "," + sAllowAccess + "," + sClaimStatus + ")";
                            }
                            break;
                        case "EventTypeLimits":
                            sEventType = ((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/EventType")).Attributes["codeid"].Value;
                            if (sEventType == string.Empty)
                                sEventType = "0";

                            if (((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/AllowCreate")).InnerText == "True")
                                sAllowCreate = "1";
                            else
                                sAllowCreate = "0";

                            if (((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/AllowAccess")).InnerText == "True")
                                sAllowAccess = "1";
                            else
                                sAllowAccess = "0";

                            sSQL = "SELECT * FROM EVENT_ACC_LIMITS WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                            sSQL = sSQL + " AND EVENT_TYPE_CODE = " + sEventType;

                            objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                            if (objRdr.Read())
                            {
                                objRdr.Close();
                            
                                sSQL = "UPDATE EVENT_ACC_LIMITS SET CREATE_FLAG=" + sAllowCreate + " ,ACCESS_FLAG=" + sAllowAccess + ",UPDATED_BY_USER='" + m_sUserName;
                                sSQL = sSQL + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + " WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                                sSQL = sSQL + " AND EVENT_TYPE_CODE = " + sEventType;
                            }
                            else
                            {
                                sSQL = "INSERT INTO EVENT_ACC_LIMITS(GROUP_ID,USER_ID,EVENT_TYPE_CODE,CREATE_FLAG,ACCESS_FLAG,UPDATED_BY_USER,DTTM_RCD_LAST_UPD) VALUES(" +
                                    sGroupId + "," + sUserId + "," + sEventType + "," + sAllowCreate + "," + sAllowAccess + ",'" + m_sUserName + "'," + Conversion.ToDbDateTime(DateTime.Now) + ")";
                            }
                            break;
                        case "PerClaimPayLimits":
                            sReserveType = ((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/ReserveType")).InnerText;
                            dblMaxAmount = Conversion.ConvertStrToDouble(((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/MaxAmount")).InnerText);
                        
                            if (((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/HasOverRideAuthority")).InnerText == "True")
                                sHasOverRideAuthority = "1";
                            else
                                sHasOverRideAuthority = "0";
                        
                            if (((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/PreventPayAboveLmt")).InnerText == "True")
                                sPreventPayAboveLmt = "1";
                            else
                                sPreventPayAboveLmt = "0";
                            

                            sClaimType = ((XmlElement)p_objXmlDoc.SelectSingleNode("//" + objSelectedTab.InnerText + "/ClaimType")).Attributes["codeid"].Value;
                            if (sClaimType == string.Empty)
                                sClaimType = "0";

                           
                            ColLobSettings cLobSettings = new ColLobSettings(m_sConnStr,m_iClientId);
                            LobSettings lsettings = cLobSettings[Convert.ToInt32(sLOB)];
                            if (lsettings.ResByClmType)
                            {
                                objLOCparms = new LOCParms(m_sConnStr, m_iClientId, configKeys, connectionStrings);
                                objXMLDom = objLOCparms.GetReserveType(sLOB, sClaimType, true, ref strCodeID);
                                if (objXMLDom != null)
                                {
                                    XmlNodeList xmlNodeLst = objXMLDom.GetElementsByTagName("Reserve");
                                    if (xmlNodeLst != null)
                                    {
                                        for (iCounter = 0; iCounter < xmlNodeLst.Count; iCounter++)
                                        {

                                            sResTypeValue = xmlNodeLst.Item(iCounter).Attributes["value"].Value.ToString();
                                            if (string.Compare(sResTypeValue, sReserveType) == 0)
                                            { break; }
                                        }

                                        if (iCounter == xmlNodeLst.Count)
                                        {
                                            throw new RMAppException("This reserve type cannot be linked to the selected claim type.");
                                        }
                                    }
                                }
                            }
                              sSQL = "SELECT * FROM CL_RES_PAY_LMTS WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                            sSQL = sSQL + " AND LINE_OF_BUS_CODE = " + sLOB + " AND RES_TYPE_CODE = " + sReserveType;
                            sSQL = sSQL + " AND CLAIM_TYPE_CODE=" + sClaimType;

                            objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                            if (objRdr.Read())
                            {
                                objRdr.Close();
                              
                                sSQL = "UPDATE CL_RES_PAY_LMTS SET MAX_AMOUNT=" + dblMaxAmount.ToString() + ", HAS_OVERRIDE_AUTHORITY=" + sHasOverRideAuthority + ", PREVENT_PAYMENTS_ABOVE_LIMITS=" + sPreventPayAboveLmt + " WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                                sSQL = sSQL + " AND LINE_OF_BUS_CODE = " + sLOB + " AND RES_TYPE_CODE = " + sReserveType;
                                sSQL = sSQL + " AND CLAIM_TYPE_CODE=" + sClaimType;

                            }
                            else
                            {
                              

                                sSQL = "INSERT INTO CL_RES_PAY_LMTS(GROUP_ID,USER_ID,LINE_OF_BUS_CODE,RES_TYPE_CODE,MAX_AMOUNT,CLAIM_TYPE_CODE,HAS_OVERRIDE_AUTHORITY,PREVENT_PAYMENTS_ABOVE_LIMITS) VALUES(" +
                                    sGroupId + "," + sUserId + "," + sLOB + "," + sReserveType + "," + dblMaxAmount.ToString() + "," + sClaimType + "," + sHasOverRideAuthority.ToString() + "," + sPreventPayAboveLmt.ToString() + ")";    
                            }
                            break;
                    }
                    objCmd.CommandText = sSQL;
                    objCmd.ExecuteNonQuery();
                }
                objCon.Close();
            }
          
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
          
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("UserPrivileges.Save.SaveErr", m_iClientId), p_objEx);
            }
            finally
            {
                if (objCon != null)
                {
                    objCon.Dispose();
                    objCon = null;
                }
                if (objRdr != null)
                {
                    objRdr.Dispose();
                    objRdr = null;
                }
                objCmd = null;
            }
        }


        private void DeleteLimit(XmlDocument p_objXmlDoc)
        {
            string sSelectedId = string.Empty;
            XmlElement objSelectedTab = null;
            XmlElement objLOB = null; 
            string sSQL = string.Empty;

            DbConnection objCon = null;
            DbCommand objCmd = null;

            string sUserId = string.Empty;
            string sGroupId = string.Empty;
            string sReserveType = string.Empty;
            string sClaimStatus = string.Empty;
            string sClaimType = string.Empty;
            string sEventType = string.Empty;
            string sLOB = string.Empty;
            string sCoverageType = string.Empty; 
            string[] sarrValue = null;
            try
            {
                sSelectedId = ((XmlElement)p_objXmlDoc.SelectSingleNode("//LimitToDelete")).InnerText;
                sarrValue = sSelectedId.Split('|');

                objSelectedTab = (XmlElement)p_objXmlDoc.SelectSingleNode("//SelectedTab");

                objCon = DbFactory.GetDbConnection(m_sConnStr);
                objCon.Open();
                objCmd = objCon.CreateCommand();
                objCmd.CommandType = CommandType.Text;
                switch (objSelectedTab.InnerText)
                {
                    case "ReserveLimits":
                        sGroupId = sarrValue[0];
                        sUserId = sarrValue[1];
                        sLOB = sarrValue[2];
                        sReserveType = sarrValue[3];
                        sSQL = "DELETE FROM RESERVE_LIMITS WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                        sSQL = sSQL + " AND LINE_OF_BUS_CODE = " + sLOB + " AND RESERVE_TYPE_CODE = " + sReserveType;
                 
                            sClaimType = sarrValue[4];
                            sSQL = sSQL + " AND CLAIM_TYPE_CODE = " + sClaimType;
                       
                        break;
                    case "PrintCheckLimits":
                        sGroupId = sarrValue[0];
                        sUserId = sarrValue[1];
                        sLOB = sarrValue[2];

                        if (sarrValue[3]!=null)
                        {
                            sCoverageType = sarrValue[3];
                            sSQL = "DELETE FROM PRT_CHECK_LIMITS WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId + " AND CLAIM_TYPE_CODE = " + sCoverageType;
                        }
                        else
                        {
                            sSQL = "DELETE FROM PRT_CHECK_LIMITS WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                        }
                     
                        sSQL = sSQL + " AND LINE_OF_BUS_CODE = " + sLOB;
                        break;
                    case "PaymentLimits":
                        sGroupId = sarrValue[0];
                        sUserId = sarrValue[1];
                        sLOB = sarrValue[2];
                        sSQL = "DELETE FROM FUNDS_LIMITS WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                        sSQL = sSQL + " AND LINE_OF_BUS_CODE = " + sLOB;
                        sClaimType = sarrValue[3];
                        sSQL = sSQL + " AND CLAIM_TYPE_CODE = " + sClaimType;
                        break;
                    case "PayDetailLimits":
                        sGroupId = sarrValue[0];
                        sUserId = sarrValue[1];
                        sLOB = sarrValue[2];
                        sReserveType = sarrValue[3];
                        sSQL = "DELETE FROM FUNDS_DET_LIMITS WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId + " AND LINE_OF_BUS_CODE = " + sLOB
                              + " AND RESERVE_TYPE_CODE = " + sReserveType;
                        sClaimType = sarrValue[4];
                        sSQL = sSQL + " AND CLAIM_TYPE_CODE = " + sClaimType;

                        break;
                    case "ClaimLimits":
                        sGroupId = sarrValue[0];
                        sUserId = sarrValue[1];
                        sClaimType = sarrValue[2];
                        sClaimStatus = sarrValue[3];
                     
                        objLOB = (XmlElement)p_objXmlDoc.SelectSingleNode("//LineOfBusiness");
                        if (objLOB.InnerText != "")
                            sLOB = objLOB.InnerText;

                        sSQL = "DELETE FROM CLAIM_ACC_LIMITS WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                        sSQL = sSQL + " AND CLAIM_TYPE_CODE = " + sClaimType + " AND CLAIM_STATUS_CODE = " + sClaimStatus + " AND LINE_OF_BUS_CODE = " + sLOB; 
                        break;
                    case "EventTypeLimits":
                        sGroupId = sarrValue[0];
                        sUserId = sarrValue[1];
                        sEventType = sarrValue[2];
                        sSQL = "DELETE FROM EVENT_ACC_LIMITS WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                        sSQL = sSQL + " AND EVENT_TYPE_CODE = " + sEventType;
                        break;
                    case "PerClaimPayLimits":
                        sGroupId = sarrValue[0];
                        sUserId = sarrValue[1];
                        sLOB = sarrValue[2];
                        sReserveType = sarrValue[3];
                        sClaimType = sarrValue[4];
                        sSQL = "DELETE FROM CL_RES_PAY_LMTS WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                        sSQL = sSQL + " AND LINE_OF_BUS_CODE = " + sLOB + " AND RES_TYPE_CODE = " + sReserveType;
                        sSQL = sSQL + " AND CLAIM_TYPE_CODE=" + sClaimType;
                        break;
               
                    case "ClaimsTotalIncurredLimits":
                        sGroupId = sarrValue[0];
                        sUserId = sarrValue[1];
                        sLOB = sarrValue[2];
                        sSQL = "DELETE FROM CLAIM_INCURRED_LIMITS WHERE GROUP_ID = " + sGroupId + " AND USER_ID = " + sUserId;
                        sSQL = sSQL + " AND LINE_OF_BUS_CODE = " + sLOB;
                        
                            sClaimType = sarrValue[3];
                            sSQL = sSQL + " AND CLAIM_TYPE_CODE = " + sClaimType;
                      
                        break;
                 
                }
                objCmd.CommandText = sSQL;
                objCmd.ExecuteNonQuery();
                objCon.Close();
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("UserPrivileges.Save.SaveErr", m_iClientId), p_objEx);
            }
            finally
            {
                if (objCon != null)
                {
                    objCon.Dispose();
                    objCon = null;
                }
                objCmd = null;
            }
        }

        /// <summary>
        /// Populate the Users and Groups List
        /// </summary>
        private void LoadGroupUserList()
        {
            string sSQL = "";
            DbReader objRdr = null;
            XmlElement objRowTxt = null;
            XmlElement objElm = null;
            DbConnection objConn = null;
            string m_sDBType = "";
            bool bCaseInSens = false;
            try
            {
                objConn = DbFactory.GetDbConnection(m_sConnStr);
                objConn.Open();
                m_sDBType = objConn.DatabaseType.ToString();
                objConn.Close();
                //check for Oracle case sensitiveness
                if (m_sDBType == Constants.DB_ORACLE)
                {
                    bCaseInSens = IsCaseInSensitveSearch();
                }
                //Load the Group List
                if (bCaseInSens == false)
                    sSQL = "SELECT GROUP_ID,GROUP_NAME FROM USER_GROUPS ORDER BY GROUP_NAME";//abansal23 : MITS 14784
                else
                    sSQL = "SELECT GROUP_ID,GROUP_NAME FROM USER_GROUPS ORDER BY UPPER(GROUP_NAME)";//abansal23 : MITS 14784
         

                objElm = (XmlElement)m_objXmlDoc.SelectSingleNode("//Groups");
                objElm.InnerText = string.Empty; 
                objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);

                while (objRdr.Read())
                {
                    objRowTxt = m_objXmlDoc.CreateElement("Group");
                    objRowTxt.SetAttribute("value", objRdr.GetInt32("GROUP_ID").ToString());
                    objRowTxt.InnerText = objRdr.GetString("GROUP_NAME");
                    objElm.AppendChild(objRowTxt);
                }
                objRdr.Close();

                if (bCaseInSens == false)
                    sSQL = "SELECT USER_DETAILS_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME " +
                        " FROM USER_DETAILS_TABLE,USER_TABLE" +
                        " WHERE USER_DETAILS_TABLE.DSNID = " + m_iDSNId +
                        " AND USER_DETAILS_TABLE.USER_ID = USER_TABLE.USER_ID ORDER BY USER_TABLE.LAST_NAME";
                else
                    sSQL = "SELECT USER_DETAILS_TABLE.USER_ID,USER_TABLE.LAST_NAME AS LAST_NAME,USER_TABLE.FIRST_NAME AS FIRST_NAME " +
                    " FROM USER_DETAILS_TABLE,USER_TABLE" +
                    " WHERE USER_DETAILS_TABLE.DSNID = " + m_iDSNId +
                    " AND USER_DETAILS_TABLE.USER_ID = USER_TABLE.USER_ID ORDER BY UPPER(LAST_NAME)";
                objElm = (XmlElement)m_objXmlDoc.SelectSingleNode("//Users");
                objElm.InnerText = string.Empty; 
                objRdr = DbFactory.GetDbReader(m_sSecDsn, sSQL);
                while (objRdr.Read())
                {
                    string sLastName = objRdr.GetString("LAST_NAME");
                    string sName = objRdr.GetString("FIRST_NAME");
                    if (sLastName != "")
                        sName = sLastName + ", " + sName;
                    objRowTxt = m_objXmlDoc.CreateElement("User");
                    objRowTxt.SetAttribute("value", objRdr.GetInt32("USER_ID").ToString());
                    objRowTxt.InnerText = sName;
                    objElm.AppendChild(objRowTxt);
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("UserPrivileges.LoadGroupUserList.Err", m_iClientId), p_objEx);
            }
            finally
            {
                if (objRdr != null)
                    objRdr.Dispose();
                objRowTxt = null;
                objElm = null;
            }
        }

        
        /// <summary>
        /// Load the limit flags list
        /// </summary>
        /// <param name="p_iLOB"></param>
        private void LoadLimitFlags(int p_iLOB)
        {
            string sSQL = "";
            DbReader objRdr = null;
            XmlElement objNode = null;

            try
            {
              
                sSQL = "SELECT RES_LMT_USR_FLAG,RES_LMT_FLAG,PAY_LMT_USR_FLAG,PAY_LMT_FLAG,PRT_CHK_LMT_USR_FLAG,PRT_CHK_LMT_FLAG,PAY_DET_LMT_USR_FLAG,PAY_DET_LMT_FLAG,CLM_ACC_LMT_USR_FLAG,CLM_ACC_LMT_FLAG,PER_CL_LMT_USR_FLAG,PER_CL_LMT_FLAG,CLM_INC_LMT_FLAG,CLM_INC_LMT_USR_FLAG FROM SYS_PARMS_LOB WHERE LINE_OF_BUS_CODE =" + p_iLOB;
         
                objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                if (objRdr.Read())
                {
                  
                    
                    objNode = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='EnblResLimitsUsers']");
                    if (objNode != null)
                        objNode.InnerText = objRdr.GetInt16("RES_LMT_USR_FLAG").ToString();

                    
                    objNode = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='EnblPaymentLimitsUsers']");
                    if (objNode != null)
                        objNode.InnerText = objRdr.GetInt16("PAY_LMT_USR_FLAG").ToString();

                    
                    objNode = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='EnblPaymentDetailLimitsUsers']");
                    if (objNode != null)
                        objNode.InnerText = objRdr.GetInt16("PAY_DET_LMT_USR_FLAG").ToString();

                    
                    objNode = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='EnblClaimLimitsUsers']");
                    if (objNode != null)
                        objNode.InnerText = objRdr.GetInt16("CLM_ACC_LMT_USR_FLAG").ToString();

                    
                    objNode = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='EnblPerClaimPaymentLimitsUsers']");
                    if (objNode != null)
                        objNode.InnerText = objRdr.GetInt16("PER_CL_LMT_USR_FLAG").ToString();

                    
                    objNode = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='EnblPrntChkLimitsUsers']");
                    if (objNode != null)
                        objNode.InnerText = objRdr.GetInt16("PRT_CHK_LMT_USR_FLAG").ToString();

                    
                    objNode = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='EnblResLimits']");
                    if (objNode != null)
                        objNode.InnerText = objRdr.GetInt16("RES_LMT_FLAG").ToString();

                    
                    objNode = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='EnblPaymentLimits']");
                    if (objNode != null)
                        objNode.InnerText = objRdr.GetInt16("PAY_LMT_FLAG").ToString();

                    
                    objNode = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='EnblPaymentDetailLimits']");
                    if (objNode != null)
                        objNode.InnerText = objRdr.GetInt16("PAY_DET_LMT_FLAG").ToString();

                    //Claim limits flag
                    objNode = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='EnblClaimLimits']");
                    if (objNode != null)
                        objNode.InnerText = objRdr.GetInt16("CLM_ACC_LMT_FLAG").ToString();

                    //Per Claim Limit Flag
                    objNode = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='EnblPerClaimPaymentLimits']");
                    if (objNode != null)
                        objNode.InnerText = objRdr.GetInt16("PER_CL_LMT_FLAG").ToString();

                    //Print Check Limit Flag
                    objNode = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='EnblPrntChkLimits']");
                    if (objNode != null)
                        objNode.InnerText = objRdr.GetInt16("PRT_CHK_LMT_FLAG").ToString();

                    
                    //Claim Incurred Limit Flag
                    objNode = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='EnblClaimsTotalIncurredLimits']");
                    if (objNode != null)
                        objNode.InnerText = objRdr.GetInt16("CLM_INC_LMT_FLAG").ToString();

                    //Claim Incurred Limit Flag
                    objNode = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='EnblClaimsTotalIncurredLimitsUsers']");
                    if (objNode != null)
                        objNode.InnerText = objRdr.GetInt16("CLM_INC_LMT_USR_FLAG").ToString();
                    
                }
                objRdr.Close();

                sSQL = "SELECT EV_TYPE_ACC_USR_FLAG,EV_TYPE_ACC_FLAG FROM SYS_PARMS";
                objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL);
                if (objRdr.Read())
                {
                    objNode = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='EnblEventTypeLimits']");
                    if (objNode != null)
                        objNode.InnerText = objRdr.GetInt16("EV_TYPE_ACC_FLAG").ToString();
                  
                    objNode = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='EnblEventTypeLimitsUsers']");
                    if (objNode != null)
                        objNode.InnerText = objRdr.GetInt16("EV_TYPE_ACC_USR_FLAG").ToString();
                   
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("UserPrivileges.LoadLimitFlags.Err", m_iClientId), p_objEx);
            }
            finally
            {
                if (objRdr != null)
                    objRdr.Dispose();
                objNode = null;
            }
        }

        /// <summary>
        /// Loads the reserve list to the combo
        /// </summary>
        /// <param name="p_sConStr">Connection String</param>
       
        /// <param name="p_iTableId">Table Id</param>
        private void LoadReserveCombo()
        {
            string sSQL = "";
            XmlElement objElm = null;
            XmlElement objChld = null;
            bool bResByClaimType = false;

            try
            {
                objElm = (XmlElement)m_objXmlDoc.SelectSingleNode("//control[@name='ReserveType']");
                if (objElm == null)
                    return;

               
                sSQL = "SELECT RES_BY_CLM_TYPE FROM SYS_PARMS_LOB WHERE LINE_OF_BUS_CODE=" + m_iRecordId;
                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL))
                {
                    if (objRdr.Read())
                    {
                        bResByClaimType = Conversion.ConvertObjToBool(objRdr.GetValue("RES_BY_CLM_TYPE"), m_iClientId);
                    }
                }
              
                if (bResByClaimType == true)
                {
                    sSQL = "SELECT DISTINCT SYS_CLM_TYPE_RES.RESERVE_TYPE_CODE,CODES_TEXT.SHORT_CODE, CODES_TEXT.CODE_DESC FROM SYS_CLM_TYPE_RES, CODES_TEXT, CODES " +
                    "WHERE SYS_CLM_TYPE_RES.RESERVE_TYPE_CODE = CODES_TEXT.CODE_ID AND CODES_TEXT.LANGUAGE_CODE = 1033 AND " +
                    "CODES_TEXT.CODE_ID = CODES.CODE_ID  AND CODES.DELETED_FLAG <> -1 AND SYS_CLM_TYPE_RES.LINE_OF_BUS_CODE = " + m_iRecordId +
                    "ORDER BY CODES_TEXT.CODE_DESC";
                }
                else
                {
                  
                    sSQL = "SELECT DISTINCT SYS_LOB_RESERVES.RESERVE_TYPE_CODE,CODES_TEXT.SHORT_CODE, CODES_TEXT.CODE_DESC FROM SYS_LOB_RESERVES, CODES_TEXT, CODES " +
                        "WHERE SYS_LOB_RESERVES.RESERVE_TYPE_CODE = CODES_TEXT.CODE_ID AND CODES_TEXT.LANGUAGE_CODE = 1033 AND " +
                        "CODES_TEXT.CODE_ID = CODES.CODE_ID  AND CODES.DELETED_FLAG <> -1 AND SYS_LOB_RESERVES.LINE_OF_BUS_CODE = " + m_iRecordId +
                        "ORDER BY CODES_TEXT.CODE_DESC";
                }
                StringBuilder sbSQL = new StringBuilder();
                sbSQL = CommonFunctions.PrepareMultilingualQuery(sSQL, "RESERVE_TYPE", this.LanguageCode, configKeys);            
              
                    objChld = m_objXmlDoc.CreateElement("option");
                    objChld.SetAttribute("value", "0");
                    objChld.InnerText = "---ALL---";
                    objElm.AppendChild(objChld);
                
           
                    using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sbSQL.ToString())) 
                {
                    while (objRdr.Read())
                    {
                        objChld = m_objXmlDoc.CreateElement("option");
                        objChld.SetAttribute("value", objRdr.GetInt32("RESERVE_TYPE_CODE").ToString());
                        objChld.InnerText = objRdr.GetString(1) + " " + objRdr.GetString(2); 
                        objElm.AppendChild(objChld);
                    }
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("UserPrivileges.LoadReserveCombo.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objElm = null;
                objChld = null;
            }
        }

        //
        /// <summary>
        /// Loads the various Tab Lists
        /// </summary>
        /// <param name="p_sList">List</param>
        /// <param name="p_sSQL">SQL</param>
        /// //added by skhare7 p_sCarrierClaim
        private void LoadLists(string p_sList, string p_sSQL,string p_sCarrierClaim)
        {
            int iGroupId = 0;
            int iUserId = 0;
            int iID = 0;
            string sName = "";
            string sFirstName = "";
            DbReader objRdr = null;
            XmlNode objNode = null;
            XmlElement objElm = null;
            XmlNodeList objNodeLst = null;
            XmlElement objLstRow = null;
            XmlElement objRowTxt = null;
            string sColName = string.Empty;

            LocalCache objLocalCache = null;
            string sShortCode = string.Empty;
            string sDesc = string.Empty;
           
            string sRowData = string.Empty;
            XmlElement objRowData = null;
            

            try
            {
                //Cache the User Table and User Groups dataset
                if (m_objDsUserTbl == null)
                    m_objDsUserTbl = DbFactory.GetDataSet(m_sSecDsn, "SELECT USER_ID,LAST_NAME,FIRST_NAME FROM USER_TABLE",m_iClientId);
                if (m_objDsUserGrps == null)
                    m_objDsUserGrps = DbFactory.GetDataSet(m_sConnStr, "SELECT GROUP_ID,GROUP_NAME FROM USER_GROUPS", m_iClientId);
           
                objRdr = DbFactory.GetDbReader(m_sConnStr, p_sSQL);
                objLocalCache = new LocalCache(m_sConnStr, m_iClientId, configKeys, connectionStrings);

                while (objRdr.Read())
                {
                    objLstRow = m_objXmlDoc.CreateElement("listrow");
                    iGroupId = objRdr.GetInt32("GROUP_ID");
                    iUserId = objRdr.GetInt32("USER_ID");
                    sFirstName = string.Empty;
                    sName = string.Empty;

                    if (iGroupId > 0)
                    {
                       
                        iID = iGroupId;
                        m_objDsUserGrps.Tables[0].DefaultView.RowFilter = "GROUP_ID = " + iGroupId;
                        if (m_objDsUserGrps.Tables[0].DefaultView.Count > 0)
                            sName = m_objDsUserGrps.Tables[0].DefaultView[0]["GROUP_NAME"].ToString();
                    }
                    else
                    {
                        
                        m_objDsUserTbl.Tables[0].DefaultView.RowFilter = "USER_ID = " + iUserId;
                        if (m_objDsUserTbl.Tables[0].DefaultView.Count > 0)
                        {
                            sFirstName = m_objDsUserTbl.Tables[0].DefaultView[0]["FIRST_NAME"].ToString();
                            sName = m_objDsUserTbl.Tables[0].DefaultView[0]["LAST_NAME"].ToString();
                        }
                        else
                        {
                            //If the user no longer eixsts, does not show this record
                            continue;
                        }
                        if (sFirstName != "")
                            sName = sName + ", " + sFirstName;
                        iID = iUserId;
                    }

                    objNode = m_objXmlDoc.SelectSingleNode("//" + p_sList);
                    objNodeLst = objNode.FirstChild.ChildNodes;



                    //Populate the list
                    for (int i = 0; i < objNodeLst.Count - 1; i++)
                    {
                        objElm = (XmlElement)objNodeLst[i];
                        objRowTxt = m_objXmlDoc.CreateElement(objNodeLst[i].Name);

                        sColName = objNodeLst[i].Name;
                        switch (sColName)
                        {
                            case "Group":
                                objRowTxt.InnerText = sName;
                                break;
                            case "Max":
                                objRowTxt.InnerText = objRdr.GetDouble("MAX_AMOUNT").ToString();
                                break;
                            case "ResType":
                             


                               
                                if (p_sList == "PerClaimPayLimitsList")
                                {
                                    if (objRdr.GetInt32("RES_TYPE_CODE").ToString() == "0")
                                    {

                                        objRowTxt.InnerText = "---ALL---";

                                    }
                                    else
                                    {
                                    
                                        objLocalCache.GetCodeInfo(Conversion.ConvertStrToInteger(objRdr.GetInt32("RES_TYPE_CODE").ToString()), ref sShortCode, ref sDesc, m_iLangCode);
                                        objRowTxt.InnerText = sShortCode + " " + sDesc;
                                    }
                                }
                                else
                                {
                                    if (objRdr.GetInt32("RESERVE_TYPE_CODE").ToString() == "0")
                                    {

                                        objRowTxt.InnerText = "---ALL---";

                                    }
                                    else
                                    {
                                        objLocalCache.GetCodeInfo(Conversion.ConvertStrToInteger(objRdr.GetInt32("RESERVE_TYPE_CODE").ToString()), ref sShortCode, ref sDesc, m_iLangCode);
                                        objRowTxt.InnerText = sShortCode + " " + sDesc;
                                    }
                                }
                                      
                                    
                                
                               
                              

                                break;
                            case "ClaimType":
                               
                                if (objRdr.GetInt32("CLAIM_TYPE_CODE").ToString() == "0")
                                {
                                    objRowTxt.InnerText = "--ALL--";
                                }
                                else
                                {
                                    objLocalCache.GetCodeInfo(Conversion.ConvertStrToInteger(objRdr.GetInt32("CLAIM_TYPE_CODE").ToString()), ref sShortCode, ref sDesc, m_iLangCode);
                                    objRowTxt.InnerText = sShortCode + " " + sDesc;
                                }
                                break;
                            case "ClaimStatus":
                                
                                if (objRdr.GetInt32("CLAIM_STATUS_CODE").ToString() == "0")
                                {
                                    objRowTxt.InnerText = "--ALL--";
                                }
                                else
                                {
                               
                                    objLocalCache.GetCodeInfo(Conversion.ConvertStrToInteger(objRdr.GetInt32("CLAIM_STATUS_CODE").ToString()), ref sShortCode, ref sDesc, m_iLangCode);
                                    objRowTxt.InnerText = sShortCode + " " + sDesc;
                                }
                                break;
                            case "Access":
                                if (objRdr.GetInt16("ACCESS_FLAG").ToString() == "1" || objRdr.GetInt16("ACCESS_FLAG").ToString() == "-1")
                                    objRowTxt.InnerText = "Yes";
                                else
                                    objRowTxt.InnerText = "No";
                                break;
                            case "Create":
                                if (objRdr.GetInt16("CREATE_FLAG").ToString() == "1" || objRdr.GetInt16("CREATE_FLAG").ToString() == "-1")
                                    objRowTxt.InnerText = "Yes";
                                else
                                    objRowTxt.InnerText = "No";
                                break;
                            case "EventType":
                                objLocalCache.GetCodeInfo(Conversion.ConvertStrToInteger(objRdr.GetInt32("EVENT_TYPE_CODE").ToString()), ref sShortCode, ref sDesc, m_iLangCode);
                              
                                objRowTxt.InnerText = sShortCode + " " + sDesc;
                                break;
                              
                            case "OverRideAuthority":
                                  if (objRdr.GetInt16("HAS_OVERRIDE_AUTHORITY").ToString() == "1" )
                                      objRowTxt.InnerText = "Yes";
                                  else
                                      objRowTxt.InnerText = "No";
                                break;
                            case "PreventPaymentAboveLimit":
                                if (objRdr.GetInt16("PREVENT_PAYMENTS_ABOVE_LIMITS").ToString() == "1")
                                      objRowTxt.InnerText = "Yes";
                                  else
                                      objRowTxt.InnerText = "No";
                                  break;
                        }
                        objLstRow.AppendChild(objRowTxt);
                    }

                    objRowTxt = m_objXmlDoc.CreateElement("RowId");
                  
                    if (string.Compare(p_sCarrierClaim, "0") == 0)
                    {
                        switch (p_sList)
                        {
                            case "ReserveLimitsList":
                                objRowTxt.InnerText = objRdr.GetInt32("GROUP_ID").ToString() + "|" +
                                                    objRdr.GetInt32("USER_ID").ToString() + "|" +
                                                    objRdr.GetInt32("LINE_OF_BUS_CODE").ToString() + "|" +
                                                    objRdr.GetInt32("RESERVE_TYPE_CODE").ToString();
                                                   

                                break;
                            case "PrintCheckLimitsList":
                                objRowTxt.InnerText = objRdr.GetInt32("GROUP_ID").ToString() + "|" +
                                                    objRdr.GetInt32("USER_ID").ToString() + "|" +
                                                    objRdr.GetInt32("LINE_OF_BUS_CODE").ToString();
                                                   
                                break;
                            case "PaymentLimitsList":
                                objRowTxt.InnerText = objRdr.GetInt32("GROUP_ID").ToString() + "|" +
                                                    objRdr.GetInt32("USER_ID").ToString() + "|" +
                                                    objRdr.GetInt32("LINE_OF_BUS_CODE").ToString();
                                break;
                            case "PayDetailLimitsList":
                                objRowTxt.InnerText = objRdr.GetInt32("GROUP_ID").ToString() + "|" +
                                                    objRdr.GetInt32("USER_ID").ToString() + "|" +
                                                    objRdr.GetInt32("LINE_OF_BUS_CODE").ToString() + "|" +
                                                    
                                                    objRdr.GetInt32("RESERVE_TYPE_CODE").ToString();
                                break;
                            case "ClaimLimitsList":
                                objRowTxt.InnerText = objRdr.GetInt32("GROUP_ID").ToString() + "|" +
                                                    objRdr.GetInt32("USER_ID").ToString() + "|" +
                                                    objRdr.GetInt32("CLAIM_TYPE_CODE").ToString() + "|" +
                                                    objRdr.GetInt32("CLAIM_STATUS_CODE").ToString();
                                break;
                            case "EventTypeList":
                                objRowTxt.InnerText = objRdr.GetInt32("GROUP_ID").ToString() + "|" +
                                                    objRdr.GetInt32("USER_ID").ToString() + "|" +
                                                    objRdr.GetInt32("EVENT_TYPE_CODE").ToString();
                                break;
                            case "PerClaimPayLimitsList":
                                objRowTxt.InnerText = objRdr.GetInt32("GROUP_ID").ToString() + "|" +
                                                    objRdr.GetInt32("USER_ID").ToString() + "|" +
                                                    objRdr.GetInt32("LINE_OF_BUS_CODE").ToString() + "|" +
                                                    objRdr.GetInt32("RES_TYPE_CODE").ToString() +"|" +
                                                   objRdr.GetInt32("CLAIM_TYPE_CODE").ToString() +"|"+
                                                     objRdr.GetInt16("HAS_OVERRIDE_AUTHORITY").ToString() + "|" + 
                                                    objRdr.GetInt16("PREVENT_PAYMENTS_ABOVE_LIMITS").ToString();
                                break;
                             
                            case "ClaimsTotalIncurredLimitsList":
                                objRowTxt.InnerText = objRdr.GetInt32("GROUP_ID").ToString() + "|" +
                                                    objRdr.GetInt32("USER_ID").ToString() + "|" +
                                                    objRdr.GetInt32("LINE_OF_BUS_CODE").ToString() + "|" +
                                                    objRdr.GetInt32("CLAIM_TYPE_CODE").ToString();                                                    
                                break;
                            
                        }
                    }
                    else

                    { 
                    
                     switch (p_sList)
                        {
                            case "ReserveLimitsList":
                                objRowTxt.InnerText = objRdr.GetInt32("GROUP_ID").ToString() + "|" +
                                                    objRdr.GetInt32("USER_ID").ToString() + "|" +
                                                    objRdr.GetInt32("LINE_OF_BUS_CODE").ToString() + "|" +
                                                    objRdr.GetInt32("RESERVE_TYPE_CODE").ToString() + "|" +
                                                    objRdr.GetInt32("CLAIM_TYPE_CODE").ToString();

                                break;
                            case "PrintCheckLimitsList":
                                objRowTxt.InnerText = objRdr.GetInt32("GROUP_ID").ToString() + "|" +
                                                    objRdr.GetInt32("USER_ID").ToString() + "|" +
                                                    objRdr.GetInt32("LINE_OF_BUS_CODE").ToString() + "|" +
                                                    objRdr.GetInt32("CLAIM_TYPE_CODE").ToString();
                                break;
                            case "PaymentLimitsList":
                                objRowTxt.InnerText = objRdr.GetInt32("GROUP_ID").ToString() + "|" +
                                                    objRdr.GetInt32("USER_ID").ToString() + "|" +
                                                    objRdr.GetInt32("LINE_OF_BUS_CODE").ToString() + "|" +
                                                    objRdr.GetInt32("CLAIM_TYPE_CODE").ToString();
                                break;
                            case "PayDetailLimitsList":
                                objRowTxt.InnerText = objRdr.GetInt32("GROUP_ID").ToString() + "|" +
                                                    objRdr.GetInt32("USER_ID").ToString() + "|" +
                                                    objRdr.GetInt32("LINE_OF_BUS_CODE").ToString() + "|" +
                                                    objRdr.GetInt32("RESERVE_TYPE_CODE").ToString() + "|" +
                                                    objRdr.GetInt32("CLAIM_TYPE_CODE").ToString(); 
                                break;
                            case "ClaimLimitsList":
                                objRowTxt.InnerText = objRdr.GetInt32("GROUP_ID").ToString() + "|" +
                                                    objRdr.GetInt32("USER_ID").ToString() + "|" +
                                                    objRdr.GetInt32("CLAIM_TYPE_CODE").ToString() + "|" +
                                                    objRdr.GetInt32("CLAIM_STATUS_CODE").ToString();
                                break;
                            case "EventTypeList":
                                objRowTxt.InnerText = objRdr.GetInt32("GROUP_ID").ToString() + "|" +
                                                    objRdr.GetInt32("USER_ID").ToString() + "|" +
                                                    objRdr.GetInt32("EVENT_TYPE_CODE").ToString();
                                break;
                            case "PerClaimPayLimitsList":
                                objRowTxt.InnerText = objRdr.GetInt32("GROUP_ID").ToString() + "|" +
                                                    objRdr.GetInt32("USER_ID").ToString() + "|" +
                                                    objRdr.GetInt32("LINE_OF_BUS_CODE").ToString() + "|" +
                                                    objRdr.GetInt32("RES_TYPE_CODE").ToString() + "|" +
                                                    objRdr.GetInt32("CLAIM_TYPE_CODE").ToString() + "|" +
                                                     objRdr.GetInt16("HAS_OVERRIDE_AUTHORITY").ToString() + "|" +
                                                     objRdr.GetInt16("PREVENT_PAYMENTS_ABOVE_LIMITS").ToString();
                                break;
                           
                            case "ClaimsTotalIncurredLimitsList":
                                objRowTxt.InnerText = objRdr.GetInt32("GROUP_ID").ToString() + "|" +
                                                    objRdr.GetInt32("USER_ID").ToString() + "|" +
                                                    objRdr.GetInt32("LINE_OF_BUS_CODE").ToString() + "|" +
                                                     objRdr.GetInt32("CLAIM_TYPE_CODE").ToString();                                                     
                                break;
                            
                        }
                    }
                    
                    
                    

                    objLstRow.AppendChild(objRowTxt);


                    objNode.AppendChild((XmlNode)objLstRow);
                    sRowData = sRowData + "," + objRowTxt.InnerText;

                }  
                if (m_objXmlDoc.SelectSingleNode("//" + p_sList + "RowData") == null)
                {
                    objRowData = m_objXmlDoc.CreateElement(p_sList + "RowData");
                    m_objXmlDoc.SelectSingleNode("//displaycolumn").AppendChild((XmlNode)objRowData);
                    objRowData.InnerText = sRowData;
                }
               


                
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("UserPrivileges.LoadLists.Err", m_iClientId), p_objEx);
            }
            finally
            {
                if (objRdr != null)
                {
                    objRdr.Dispose();
                    objRdr = null;
                }
                if (objLocalCache != null)
                {
                    objLocalCache.Dispose();
                    objLocalCache = null;
                }
                objNode = null;
                objElm = null;
                objNodeLst = null;
                objLstRow = null;
                objRowTxt = null;
            }
        }


        #region IDisposable Members

       
        /// <summary>
        /// Public Dispose
        /// </summary>
        public void Dispose()
        {
            if (m_objDsUserGrps != null)
                m_objDsUserGrps.Dispose();
            if (m_objDsUserTbl != null)
                m_objDsUserTbl.Dispose();
            m_objXmlDoc = null;
        }

        #endregion

        #region Case Sensitiveness
       
        /// <summary>
        /// Finds the case sensitiveness for Oracle database
        /// </summary>
        /// <returns>boolean value indicating case sensitiveness</returns>
        private bool IsCaseInSensitveSearch()
        {
            int iResult;
            string sSQL = "";
            DbReader objReader = null;

            try
            {
                sSQL = "SELECT * FROM SYS_PARMS";
                objReader = DbFactory.GetDbReader(m_sConnStr, sSQL);

                if (objReader != null)
                {
                    if (objReader.Read())
                    {
                        iResult = objReader.GetInt("ORACLE_CASE_INS");
                        objReader.Close();
                        if (iResult == 1 || iResult == -1)
                            return true;
                    }
                }
            }
           
            catch (RMAppException p_objExp)
            {
                throw p_objExp;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("UserPrilileges.IsCaseInSensitveSearch.DataError", m_iClientId), p_objException);
            }

            finally
            {
                if (objReader != null)
                {
                    if (!objReader.IsClosed)
                    {
                        objReader.Close();
                    }
                    objReader.Dispose();
                }
            }
            return false;
        }
        #endregion
    }
}
