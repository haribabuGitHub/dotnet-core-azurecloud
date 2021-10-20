namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Text;
    using Claims.Common;
    using Claims.Cache;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;

    public class UpdateLeaveRecords : UtilitiesUIListBase
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="p_sConnectionString"></param>
        /// 
        private readonly int m_iClientId = 0; //rkaur27
        private readonly int clientId = 0;
        /// <summary>
        /// IConfiguration Service.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property.
        /// </summary>
        private readonly ConnectionStrings connectionStrings;
        /// <summary>
        /// userLogin
        /// </summary>
        private readonly UserLogin userLogin = null;
        
        /// <summary>
        /// Constructor.
        /// </summary>        
        public UpdateLeaveRecords(string p_sConnString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            clientId = p_iClientId;
            userLogin = p_UserLogin;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }
        /// <summary>
        /// Used to update leave records from utilities.
        /// </summary>
        /// <param name="p_iLeavePlanId"></param>
        /// <returns></returns>
        public bool Update(int p_iLeavePlanId)
        {
            bool bRetVal = false;
            try
            {
                if (p_iLeavePlanId <= 0)
                    p_iLeavePlanId = -1;

                if (UpdateLeaveRecordsResult(p_iLeavePlanId))
                    bRetVal = true;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("UpdateLeaveRecords.Update.Err", m_iClientId), p_objEx);
            }
            
            return bRetVal;
        }

        /// <summary>
        /// Updates leave records,called from Update function.
        /// </summary>
        /// <param name="p_iLeavePlanId"></param>
        /// <returns></returns>
        private bool UpdateLeaveRecordsResult(int p_iLeavePlanId)
        {
            bool bRetVal = false;
            LeaveElig objLeaveElig = new LeaveElig(ConnectString, clientId, userLogin, configKeys, connectionStrings);
            LocalCache objLocalCache = new LocalCache(ConnectString, clientId, configKeys, connectionStrings);
            DbConnection objConn = null;
            DbReader objRdrPlans = null;
            DbReader objRdrStatus = null;
            DbReader objReader = null;

            try
            {
                int iLVTableID = objLocalCache.GetTableId("CLAIM_LEAVE");

                int iClaimStatus = objLocalCache.GetTableId("CLAIM_STATUS");
                int iLeaveStatus = objLocalCache.GetTableId("LEAVE_STATUS");

                string sSQL_Plans = "SELECT LP_ROW_ID, PER_NUMBER, PER_PRD_TYPE ";
                sSQL_Plans += " FROM LEAVE_PLAN";
                if (p_iLeavePlanId > 0)
                    sSQL_Plans = sSQL_Plans + " WHERE LP_ROW_ID = " + p_iLeavePlanId;

                StringBuilder sSQL = new StringBuilder();
                StringBuilder sSQL_ClaimStatus = new StringBuilder();
                StringBuilder sSQL_LeaveStatus = new StringBuilder();

                objRdrPlans = DbFactory.GetDbReader(ConnectString, sSQL_Plans);
                while (objRdrPlans.Read())
                {
                    int iLeavePlan = objRdrPlans.GetInt("LP_ROW_ID");

                    sSQL.Append("SELECT LP_X_UPD_CODES.STATUS_CODE_TYPE, LP_X_UPD_CODES.STATUS_CODE, LEAVE_PLAN.LP_ROW_ID FROM LP_X_UPD_CODES RIGHT JOIN LEAVE_PLAN ON LP_X_UPD_CODES.LP_ROW_ID = LEAVE_PLAN.LP_ROW_ID ");
                    sSQL.Append("WHERE ((LP_X_UPD_CODES.UPD_TABLE_ID)= " + iLVTableID + ")");
                    sSQL.Append(" AND ((LEAVE_PLAN.LP_ROW_ID)= " + iLeavePlan + ")");

                    objRdrStatus = DbFactory.GetDbReader(ConnectString, sSQL.ToString());

                    while (objRdrStatus.Read())
                    {
                        GetStatus(objRdrStatus, iClaimStatus, iLeaveStatus, ref sSQL_ClaimStatus, ref sSQL_LeaveStatus);
                    }

                    sSQL.Clear();
                    sSQL.Append("SELECT LEAVE_ROW_ID, PI_EID,PI_ROW_ID FROM (CLAIM INNER JOIN CLAIM_LEAVE ON CLAIM.CLAIM_ID = CLAIM_LEAVE.CLAIM_ID) INNER JOIN PERSON_INVOLVED ON CLAIM.EVENT_ID = PERSON_INVOLVED.EVENT_ID ");
                    sSQL.Append(" WHERE(CLAIM_LEAVE.LP_ROW_ID = " + iLeavePlan + ")");
                    GetClaimSqlString(sSQL, ref sSQL_ClaimStatus, ref sSQL_LeaveStatus);

                    objReader = DbFactory.GetDbReader(ConnectString, sSQL.ToString());

                    while (objReader.Read())
                    {
                        int iEmpID = objReader.GetInt32("PI_EID");
                        int iPiRowId = objReader.GetInt32("PI_ROW_ID");

                        objLeaveElig.LeaveRowId = objReader.GetInt32("LEAVE_ROW_ID");

                        if (objLeaveElig.LoadData(iEmpID, iLeavePlan, iPiRowId))
                            objLeaveElig.SaveData();
                    }
                }
                bRetVal = true;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("UpdateLeaveRecords.Update.Err", m_iClientId), p_objEx);
            }
            finally
            {
                if (objLocalCache != null)
                {
                    objLocalCache.Dispose();
                }
                if (objRdrPlans != null)
                {
                    objRdrPlans.Close();
                    objRdrPlans.Dispose();
                }
                if (objRdrStatus != null)
                {
                    objRdrStatus.Close();
                    objRdrStatus.Dispose();
                }
                if (objReader != null)
                {
                    objReader.Close();
                    objReader.Dispose();
                }
                if (objConn != null)
                {
                    objConn.Close();
                    objConn.Dispose();
                }
            }
            return bRetVal;
        }


        /// <summary>
        /// GetClaimSqlString
        /// </summary>
        /// <param name="sSQL"></param>
        /// <param name="sSQL_ClaimStatus"></param>
        /// <param name="sSQL_LeaveStatus"></param>
        private static void GetClaimSqlString(StringBuilder sSQL,ref StringBuilder sSQL_ClaimStatus,ref StringBuilder sSQL_LeaveStatus)
        {
            if (sSQL_ClaimStatus.Length < 0)
                sSQL.Append(sSQL_ClaimStatus + ")");

            if (sSQL_LeaveStatus.Length < 0)
                sSQL.Append(sSQL_LeaveStatus + ")");
        }

        /// <summary>
        /// GetStatus
        /// </summary>
        /// <param name="objRdrStatus"></param>
        /// <param name="iClaimStatus"></param>
        /// <param name="iLeaveStatus"></param>
        /// <param name="sSQL_ClaimStatus"></param>
        /// <param name="sSQL_LeaveStatus"></param>
        private static void GetStatus(DbReader objRdrStatus, int iClaimStatus, int iLeaveStatus,ref  StringBuilder sSQL_ClaimStatus,ref  StringBuilder sSQL_LeaveStatus)
        {
            int iStatusCode;
            if (objRdrStatus.GetInt32("STATUS_CODE_TYPE") == iClaimStatus)
            {
                if (sSQL_ClaimStatus.Length < 0)
                {
                    iStatusCode = objRdrStatus.GetInt32("STATUS_CODE");
                    sSQL_ClaimStatus.Append(" AND(CLAIM.CLAIM_STATUS_CODE) IN(" + iStatusCode);
                }
                else
                {
                    iStatusCode = objRdrStatus.GetInt32("STATUS_CODE");
                    sSQL_ClaimStatus.Append(", " + iStatusCode);
                }
            }
            else if (objRdrStatus.GetInt32("STATUS_CODE_TYPE") == iLeaveStatus)
            {
                if (sSQL_LeaveStatus.Length < 0)
                {
                    iStatusCode = objRdrStatus.GetInt32("STATUS_CODE");
                    sSQL_LeaveStatus.Append(" AND (CLAIM_LEAVE.LEAVE_STATUS_CODE) IN(" + iStatusCode);
                }
                else
                {
                    iStatusCode = objRdrStatus.GetInt32("STATUS_CODE");
                    sSQL_LeaveStatus.Append(", " + iStatusCode);
                }
            }
        }
    }
}
