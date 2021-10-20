namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Claims.Cache;
    using Conversion = Claims.Common.Conversion;    

    public class LeaveHistory : UtilitiesUIListBase
    {
        private const string m_sTableName = "CLAIM_LV_X_HIST";

        #region Variables Declaration


        /// <summary>
        /// Root tag
        /// </summary>
        private const string ROOT_TAG = "<LeaveHistory></LeaveHistory>";
                
        private readonly int clientId;
        /// <summary>
        /// IConfiguration Service.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property.
        /// </summary>
        private readonly ConnectionStrings connectionStrings;
        #endregion

        #region Properties Declaration
        /// <summary>
        /// Leave History Row Id.
        /// </summary>
        public int LHRowId { get; set; } = 0;
        /// <summary>
        /// Leave Plan Row Id.
        /// </summary>
        public int LPRowId { get; set; } = 0;
        /// <summary>
        /// EmployeeEid.
        /// </summary>
        public int EmployeeEid { get; set; } = 0;
        /// <summary>
        /// Eligibility Date
        /// </summary>
        public string DateElig { get; set; } = string.Empty;
        /// <summary>
        /// Time frame start Date.
        /// </summary>
        public string DateTFStart { get; set; } = string.Empty;
        /// <summary>
        /// Time frame end Date.
        /// </summary>
        public string DateTFEnd { get; set; } = string.Empty;
        /// <summary>
        /// Added By User.
        /// </summary>
        public string AddedByUser { get; set; } = string.Empty;
        /// <summary>
        /// Date time added.
        /// </summary>
        public string DttmRcdAdded { get; set; } = string.Empty;
        /// <summary>
        /// Updated By User.
        /// </summary>
        public string UpdatedByUser { get; set; } = string.Empty;
        /// <summary>
        /// Date time last updated.
        /// </summary>
        public string DttmRcdLastUpd { get; set; } = string.Empty;
        /// <summary>
        /// Hours Worked.
        /// </summary>
        public double HoursWorked { get; set; } = 0.0;
        /// <summary>
        /// Hours Used.
        /// </summary>
        public double HoursUsed { get; set; } = 0.0;
        #endregion

        public LeaveHistory(string p_sConnString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            clientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }

        /// <summary>
        /// GetLeaveHistory
        /// </summary>
        /// <param name="p_iEmpRowId"></param>
        /// <returns>objXMLDocument.</returns>
        public XmlDocument GetLeaveHistory(int p_iEmpRowId)
        {
            XmlDocument objXMLDocument = new XmlDocument();
            int iEmpId;
            string sFirstName = string.Empty;
            string sLastName = string.Empty;
            LocalCache objLocalCache = new LocalCache(ConnectString, clientId, configKeys, connectionStrings);
           
            //Get the Employee Id            
            iEmpId = GetPiEmpID(p_iEmpRowId);

            string sSQL = "SELECT CLAIM_LEAVE.CLAIM_ID,DATE_LEAVE_START, DATE_LEAVE_END, LEAVE_REASON_CODE, ";
            sSQL += "LEAVE_TYPE_CODE, HOURS_LEAVE, LEAVE_AUTH_CODE, LD_ROW_ID, ";
            sSQL += "LEAVE_STATUS_CODE, LEAVE_PLAN_CODE, CLAIM_NUMBER, ";
            sSQL += "ENTITY.FIRST_NAME, ENTITY.LAST_NAME ";
            sSQL += "FROM ((((CLAIM_LEAVE INNER JOIN CLAIM_LV_X_DETAIL ";
            sSQL += "ON CLAIM_LEAVE.LEAVE_ROW_ID = CLAIM_LV_X_DETAIL.LEAVE_ROW_ID) ";
            sSQL += "INNER JOIN LEAVE_PLAN ON CLAIM_LEAVE.LP_ROW_ID = LEAVE_PLAN.LP_ROW_ID) ";
            sSQL += "INNER JOIN CLAIM ON CLAIM_LEAVE.CLAIM_ID = CLAIM.CLAIM_ID) ";
            sSQL += "INNER JOIN CLAIMANT ON CLAIM.CLAIM_ID = CLAIMANT.CLAIM_ID) ";
            sSQL += "INNER JOIN ENTITY ON CLAIMANT.CLAIMANT_EID = ENTITY.ENTITY_ID ";
            sSQL += "WHERE (((CLAIMANT.CLAIMANT_EID)=" + iEmpId + ") AND ";
            sSQL += "((CLAIMANT.PRIMARY_CLMNT_FLAG)=-1))";

            try
            {
                objXMLDocument.LoadXml(ROOT_TAG);
                XmlElement objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("LeaveHistory");

                DbReader objDbReader;
                XmlElement objXMLChildElement;
                string sLeaveTypeCode;
                using (objDbReader = DbFactory.GetDbReader(ConnectString, sSQL))
                {
                    while (objDbReader.Read())
                    {
                        objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(GetNewElement("option"), false);

                        //Geeta 10/01/07 : MITS 10455
                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("ClaimId", objDbReader["CLAIM_ID"].ToString()), true));
                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("ClaimNumber", objDbReader["CLAIM_NUMBER"].ToString()), true));
                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("PlanCode", objDbReader["LEAVE_PLAN_CODE"].ToString()), true));
                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("DateLeaveStart", objDbReader["DATE_LEAVE_START"].ToString()), true));
                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("DateLeaveEnd", objDbReader["DATE_LEAVE_END"].ToString()), true));
                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("HoursLeave", objDbReader["HOURS_LEAVE"].ToString()), true));

                        //Get the description for code fields
                        sLeaveTypeCode = objLocalCache.GetCodeDesc(Convert.ToInt32(objDbReader["LEAVE_TYPE_CODE"].ToString()));
                        string sLeaveReasonCode = objLocalCache.GetCodeDesc(Convert.ToInt32(objDbReader["LEAVE_REASON_CODE"].ToString()));
                        string sLeaveAuthCode = objLocalCache.GetCodeDesc(Convert.ToInt32(objDbReader["LEAVE_AUTH_CODE"].ToString()));
                        string sLeaveStatusCode = objLocalCache.GetCodeDesc(Convert.ToInt32(objDbReader["LEAVE_STATUS_CODE"].ToString()));

                        sFirstName = objDbReader["FIRST_NAME"].ToString();
                        sLastName = objDbReader["LAST_NAME"].ToString();

                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("LeaveTypeCode", sLeaveTypeCode), true));
                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("LeaveReasonCode", sLeaveReasonCode), true));
                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("LeaveAuthCode", sLeaveAuthCode), true));
                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("LeaveStatusCode", sLeaveStatusCode), true));

                        objXMLElement.AppendChild(objXMLChildElement);
                    }
                }
                //Get the Leave Plan Summary 				 
                string sEndDate = Conversion.ToDbDate(Conversion.GetOverRideDate(clientId, configKeys, connectionStrings)).ToString();
                string sStartDate = Conversion.ToDbDate(Conversion.GetOverRideDate(clientId, configKeys, connectionStrings).AddMonths(-12)).ToString();

                sSQL = "SELECT LEAVE_PLAN_CODE, LEAVE_TYPE_CODE, ";
                sSQL += "Sum(CLAIM_LV_X_DETAIL.HOURS_LEAVE) AS SumOfHOURS_LEAVE ";
                sSQL += "FROM CLAIMANT INNER JOIN ";
                sSQL += "((LEAVE_PLAN INNER JOIN (CLAIM_LV_X_DETAIL INNER JOIN ";
                sSQL += "CLAIM_LEAVE ON CLAIM_LV_X_DETAIL.LEAVE_ROW_ID = CLAIM_LEAVE.LEAVE_ROW_ID) ";
                sSQL += "ON LEAVE_PLAN.LP_ROW_ID = CLAIM_LEAVE.LP_ROW_ID) ";
                sSQL += "INNER JOIN CLAIM ON CLAIM_LEAVE.CLAIM_ID = CLAIM.CLAIM_ID) ";
                sSQL += "ON CLAIMANT.CLAIM_ID = CLAIM.CLAIM_ID ";
                sSQL += "WHERE (((CLAIMANT.CLAIMANT_EID)=" + iEmpId + ") AND ";
                sSQL += "((CLAIMANT.PRIMARY_CLMNT_FLAG)=-1) AND ";
                sSQL += "((CLAIM_LV_X_DETAIL.DATE_LEAVE_START)>=" + sStartDate + ") ";
                sSQL += "AND ((CLAIM_LV_X_DETAIL.DATE_LEAVE_END)<=" + sEndDate + ")) ";
                sSQL += "GROUP BY LEAVE_PLAN.LEAVE_PLAN_CODE, CLAIM_LV_X_DETAIL.LEAVE_TYPE_CODE";

                using (objDbReader = DbFactory.GetDbReader(ConnectString, sSQL))
                {
                    while (objDbReader.Read())
                    {
                        objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(GetNewElement("LeaveSummary"), false);
                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("Hours", objDbReader["SumOfHOURS_LEAVE"].ToString()), true));
                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("PlanCode", objDbReader["LEAVE_PLAN_CODE"].ToString()), true));

                        sLeaveTypeCode = objLocalCache.GetCodeDesc(Convert.ToInt32(objDbReader["LEAVE_TYPE_CODE"].ToString()));

                        objXMLChildElement.AppendChild(objXMLDocument.ImportNode(GetNewEleWithValue("LeaveType", sLeaveTypeCode), true));

                        objXMLElement.AppendChild(objXMLChildElement);
                    }
                }

                string sCaption;
                if (sFirstName != "")
                {
                    sCaption = "Leave History for [" + sFirstName + " " + sLastName + "]";
                }
                else
                {
                    sCaption = "Leave History for [" + sLastName + "]";
                }
                objXMLDocument.DocumentElement.SetAttribute("LeaveHistoryTitle", sCaption);
                sCaption = "Leave Plan Summary for Past 12 Months (" + Conversion.GetDBDateFormat(sStartDate, "MM/dd/yyyy") + " - " + Conversion.GetDBDateFormat(sEndDate, "MM/dd/yyyy") + ")";
                objXMLDocument.DocumentElement.SetAttribute("LeaveSummaryTitle", sCaption);

            }
            catch (RMAppException )
            {
                throw ;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LeaveHistory.GetLeaveHistory.Error", clientId), p_objEx);
            }
            finally
            {
                if (objLocalCache != null)
                    objLocalCache.Dispose();                
            }

            return objXMLDocument;
        }

        /// Name		    :   GetPiEmpID
        /// Author		    :   Geeta Sharma
        /// Date Created	:   2 Jan 2007
        /// ************************************************************
        /// Amendment History
        /// ************************************************************
        /// Date Amended   *   Amendment   *    Author              
        /// ************************************************************
        /// <summary>
        /// Creats a new XmlElement with the Node Name passed as parameter.         
        /// </summary>
        /// <param name="p_iEmpRowId">Employee Row Id</param>  
        /// <returns>Employee ID</returns>
		public int GetPiEmpID(int p_iEmpRowId)
        {
            int iEmpId = 0;
            DbReader objDbReader = null;
            string sSQL = "SELECT PI_EID FROM PERSON_INVOLVED WHERE PI_ROW_ID =" + p_iEmpRowId;
            try
            {
                objDbReader = DbFactory.GetDbReader(ConnectString, sSQL);
                while (objDbReader.Read())
                {
                    iEmpId = Conversion.ConvertObjToInt(objDbReader["PI_EID"], clientId);
                }

                objDbReader.Close();
            }

            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("Generic.GetPiEmpID.Err", clientId), p_objEx);
            }

            finally
            {
                if (objDbReader != null)
                    objDbReader.Dispose();
            }
            return iEmpId;
        }

        /// Name		    :   GetNewEleWithValue
        /// Author		    :   Geeta Sharma
        /// Date Created	:   2 Jan 2007
        /// ************************************************************
        /// Amendment History
        /// ************************************************************
        /// Date Amended   *   Amendment   *    Author              
        /// ************************************************************
        /// <summary>
        /// Creats a new XMLElement with the nodename passed as parameter. 
        /// Also sets the Innertext to the new XMLElement
        /// </summary>
        /// <param name="p_sNewNodeName">New Node to be Created</param>
        /// <param name="p_sNodeValue">Value for the node</param>
        /// <returns>New XML Element with Innertext set</returns>
        internal static XmlElement GetNewEleWithValue(string p_sNewNodeName, string p_sNodeValue)
        {
            XmlDocument objXDoc;
            XmlElement objXMLElement;
            objXDoc = new XmlDocument();
            objXMLElement = objXDoc.CreateElement(p_sNewNodeName);
            objXMLElement.InnerText = p_sNodeValue;            
            return objXMLElement;
        }

        /// <summary>
        /// Creates a SQL Query.
        /// </summary>
        /// <returns></returns>
		private string GetSQLFieldList()
        {
            string sSQL = "";
            sSQL += "SELECT";
            sSQL += " LP_ROW_ID, LH_ROW_ID";
            sSQL += ", DTTM_RCD_ADDED,ADDED_BY_USER";
            sSQL += ", DTTM_RCD_LAST_UPD,UPDATED_BY_USER";
            sSQL += ", EMPLOYEE_EID,DATE_ELIGIBILITY";
            sSQL += ", DATE_TF_START";
            sSQL += ", DATE_TF_END";
            sSQL += ", HOURS_WORKED";
            sSQL += ", HOURS_USED";
            return sSQL;
        }

        /// <summary>
        /// Loads leave history data.
        /// </summary>
        /// <param name="p_iEmpID"></param>
        /// <param name="p_iPlanID"></param>
        /// <returns></returns>
		public bool LoadData(int p_iEmpID, int p_iPlanID)
        {
            bool bRetVal = false;
            DbConnection objConn = null;
            DbReader objReader = null;

            try
            {
                string sSQL = "";
                sSQL = "SELECT * FROM " + m_sTableName;
                sSQL = sSQL + " WHERE EMPLOYEE_EID=" + p_iEmpID + " AND LP_ROW_ID=" + p_iPlanID;

                objConn = DbFactory.GetDbConnection(ConnectString);
                objConn.Open();
                using (objReader = objConn.ExecuteReader(sSQL))
                {
                    while (objReader.Read())
                    {
                        bRetVal = true;
                        LPRowId = objReader.GetInt32("LP_ROW_ID");
                        EmployeeEid = objReader.GetInt32("EMPLOYEE_EID");
                        DateElig = objReader.GetString("DATE_ELIGIBILITY");
                        DateTFStart = objReader.GetString("DATE_TF_START");
                        DateTFEnd = objReader.GetString("DATE_TF_END");
                        HoursWorked = objReader.GetDouble("HOURS_WORKED");
                        HoursUsed = objReader.GetDouble("HOURS_USED");
                        AddedByUser = objReader.GetString("ADDED_BY_USER");
                        DttmRcdAdded = objReader.GetString("DTTM_RCD_ADDED");
                        UpdatedByUser = objReader.GetString("UPDATED_BY_USER");
                        DttmRcdLastUpd = objReader.GetString("DTTM_RCD_LAST_UPD");
                    }
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LeaveHistory.LoadData.Err", clientId), p_objEx);
            }
            finally
            {
                if (objConn != null)
                {
                    objConn.Close();
                    objConn.Dispose();
                }
            }
            return bRetVal;
        }

        /// <summary>
        /// Saves leave history data.
        /// </summary>
        /// <returns></returns>
        public bool SaveData()
        {
            //Const sFunctionName As String = "LoadData"
            bool bRetVal = false;
            bool bUpdate = false;
            DbConnection objConn = null;
            DbWriter objDbWriter;
            try
            {
                //Pull Leave History records
                string sSQL = GetSQLFieldList();
                sSQL += " FROM CLAIM_LV_X_HIST";
                sSQL += " WHERE LP_ROW_ID = " + LPRowId;
                sSQL += " AND EMPLOYEE_EID = " + EmployeeEid;

                objConn = DbFactory.GetDbConnection(ConnectString);
                objConn.Open();
                DbReader objReader;
                using (objReader = objConn.ExecuteReader(sSQL))
                {
                    if (objReader.Read())
                    {
                        bUpdate = true;
                    }
                }
                if (objConn != null)
                    objConn.Dispose();

                objConn = DbFactory.GetDbConnection(ConnectString);
                objConn.Open();

                objDbWriter = DbFactory.GetDbWriter(objConn);

                objDbWriter.Tables.Add("CLAIM_LV_X_HIST");
                objDbWriter.Fields.Add("DTTM_RCD_LAST_UPD", this.DttmRcdLastUpd);
                objDbWriter.Fields.Add("UPDATED_BY_USER", this.UpdatedByUser);
                objDbWriter.Fields.Add("LP_ROW_ID", this.LPRowId);
                objDbWriter.Fields.Add("EMPLOYEE_EID", this.EmployeeEid);
                objDbWriter.Fields.Add("DATE_ELIGIBILITY", this.DateElig);
                objDbWriter.Fields.Add("DATE_TF_START", this.DateTFStart);
                objDbWriter.Fields.Add("DATE_TF_END", this.DateTFEnd);
                objDbWriter.Fields.Add("HOURS_USED", this.HoursUsed);
                objDbWriter.Fields.Add("HOURS_WORKED", this.HoursWorked);

                if (bUpdate)
                {
                    // Update existing record				
                    objDbWriter.Where.Add(" LP_ROW_ID=" + LPRowId);
                    objDbWriter.Where.Add(" AND EMPLOYEE_EID=" + EmployeeEid);
                }
                else
                {
                    // Insert new record
                    LHRowId = Utilities.GetNextUID(ConnectString, "CLAIM_LV_X_HIST", clientId);
                    objDbWriter.Fields.Add("LH_ROW_ID", LHRowId);
                    objDbWriter.Fields.Add("ADDED_BY_USER", AddedByUser);
                    objDbWriter.Fields.Add("DTTM_RCD_ADDED", DttmRcdAdded);
                }
                objDbWriter.Execute();
                bRetVal = true;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LeaveHistory.SaveData.Err", clientId), p_objEx);
            }
            finally
            {
                if (objConn != null)
                {
                    objConn.Close();
                    objConn.Dispose();
                }
            }
            return bRetVal;
        }

        #region Get new element
        /// <summary>
        /// GetNewElement
        /// </summary>
        /// <param name="p_sNodeName"></param>
        /// <returns>XMLElement to be added in the Xml Document</returns>
        private XmlElement GetNewElement(string p_sNodeName)
        {
            XmlDocument objXDoc;
            XmlElement objXMLElement;

            try
            {
                objXDoc = new XmlDocument();
                objXMLElement = objXDoc.CreateElement(p_sNodeName);
                return objXMLElement;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("LeaveHistory.GetNewElement.XMLError", clientId), p_objException);
            }           
        }
        #endregion        
    }
}
