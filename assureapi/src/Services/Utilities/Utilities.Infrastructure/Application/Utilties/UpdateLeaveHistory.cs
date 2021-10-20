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
    using Conversion = Claims.Common.Conversion;    

    public class UpdateLeaveHistory : UtilitiesUIListBase
    {/// <summary>
	 /// Constant for days.
	 /// </summary>
		private const string LV_DAYS = "d";
		/// <summary>
		/// Constant for months.
		/// </summary>
		private const string LV_MONTHS = "m";
		/// <summary>
		/// Constant for weeks.
		/// </summary>
		private const string LV_WEEKS = "ww";
		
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
		/// <param name="p_sConnectionString"></param>
		public UpdateLeaveHistory(string p_sConnString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
		{
			ConnectString = p_sConnString;
			clientId = p_iClientId;
			userLogin = p_UserLogin;
			configKeys = configJson;
			connectionStrings = ConnectionStringKeys;
			this.Initialize();
		}

		/// <summary>
		/// Updates the leave history on the click of update button for an emp.
		/// of from utilities.
		/// </summary>
		/// <param name="p_sEligDate"></param>
		/// <param name="p_iLeavePlanId"></param>
		/// <param name="p_iEmpEid"></param>
		/// <param name="p_dHoursWorked"></param>
		/// <returns></returns>
		public bool UpdateLeaveHist(string p_sEligDate, int p_iLeavePlanId, int p_iEmpEid, double p_dHoursWorked)
		{
			bool bRetVal = false;
            DbConnection objConn = null;
            try
            {
				if (p_iEmpEid <= 0)
					p_dHoursWorked = -1;

				if (p_dHoursWorked <= 0)
					p_dHoursWorked = -1;

				if (p_iEmpEid <= 0)
					p_iEmpEid = -1;

                string sSQL = "SELECT LP_ROW_ID, USE_LEAVES_FLAG FROM LEAVE_PLAN";
                if (p_iLeavePlanId != 0)
					sSQL = sSQL + " WHERE LP_ROW_ID = " + p_iLeavePlanId;

				objConn = DbFactory.GetDbConnection(ConnectString);
				objConn.Open();

                DbReader objReader;
                using (objReader = objConn.ExecuteReader(sSQL))
                {
                    while (objReader.Read())
                    {
                        int iLPRowId = objReader.GetInt("LP_ROW_ID");
                        int iUseLeaves = objReader.GetInt16("USE_LEAVES_FLAG");
                        if (iUseLeaves == -1)
                        {
                            UpdateLeaveHistoryResult(p_sEligDate, p_iEmpEid, iLPRowId, p_dHoursWorked);
                        }
                    }
                }
                bRetVal = true;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("UpdateLeaveHistory.UpdateLeaveHist.Err", clientId), p_objEx);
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
		/// Used to update the leave history, called from UpdateLeaveHist().
		/// </summary>
		/// <param name="p_sEligDate"></param>
		/// <param name="p_iEmpEid"></param>
		/// <param name="p_iLPRowId"></param>
		/// <param name="p_dHoursWorked"></param>
		/// <returns></returns>
		private void UpdateLeaveHistoryResult(string p_sEligDate, int p_iEmpEid, int p_iLPRowId, double p_dHoursWorked)
		{
            string sPerPeriod = string.Empty;
			string sPerPeriodDesc = string.Empty;
            LeaveHistory objLeaveHist = new LeaveHistory(ConnectString, clientId, userLogin, configKeys, connectionStrings);
			LocalCache objLocalCache = new LocalCache(ConnectString, clientId, configKeys, connectionStrings);
            try
            {
                int iLVHistTableID = objLocalCache.GetTableId("CLAIM_LV_X_HIST");

                int iClaimStatus = objLocalCache.GetTableId("CLAIM_STATUS");
                int iLeaveStatus = objLocalCache.GetTableId("LEAVE_STATUS");

                string sSQL_Plans = "SELECT LP_ROW_ID, PER_NUMBER, PER_PRD_TYPE ";
                sSQL_Plans += " FROM LEAVE_PLAN";
                if (p_iLPRowId > 0)
                    sSQL_Plans = sSQL_Plans + " WHERE LP_ROW_ID = " + p_iLPRowId;

                using DbReader objRdrPlans = DbFactory.GetDbReader(ConnectString, sSQL_Plans.ToString());
                while (objRdrPlans.Read())
                {
                    int iLeavePlan = objRdrPlans.GetInt("LP_ROW_ID");
                    string sEndDate = Conversion.GetDBDateFormat(p_sEligDate, "d");
                    objLocalCache.GetCodeInfo(objRdrPlans.GetInt("PER_PRD_TYPE"), ref sPerPeriod, ref sPerPeriodDesc);
                    int iPerNum = objRdrPlans.GetInt32("PER_NUMBER");

                    if (sPerPeriod.ToLower() == "w")
                        sPerPeriod = "ww";
                    string sStartDate = (sPerPeriod.ToLower()) switch
                    {
                        LV_DAYS => Convert.ToDateTime(sEndDate).AddDays((0 - iPerNum)).ToString(),
                        LV_WEEKS => Convert.ToDateTime(sEndDate).AddDays((0 - iPerNum) * 7).ToString(),
                        LV_MONTHS => Convert.ToDateTime(sEndDate).AddMonths((0 - iPerNum)).ToString(),
                        _ => Convert.ToDateTime(sEndDate).AddDays((0 - iPerNum)).ToString(),
                    };
                    sEndDate = Conversion.GetDate(sEndDate);
                    sStartDate = Conversion.GetDate(sStartDate);
                    StringBuilder sSQL = new StringBuilder();
                    StringBuilder sSQL_ClaimStatus = new StringBuilder();
                    StringBuilder sSQL_LeaveStatus = new StringBuilder();

                    sSQL.Append("SELECT LP_X_UPD_CODES.STATUS_CODE_TYPE, LP_X_UPD_CODES.STATUS_CODE, LEAVE_PLAN.LP_ROW_ID ");
                    sSQL.Append("FROM LP_X_UPD_CODES RIGHT JOIN LEAVE_PLAN ON LP_X_UPD_CODES.LP_ROW_ID = LEAVE_PLAN.LP_ROW_ID ");
                    sSQL.Append(" WHERE ((LP_X_UPD_CODES.UPD_TABLE_ID)= " + iLVHistTableID + ")");
                    sSQL.Append(" AND ((LEAVE_PLAN.LP_ROW_ID)= " + iLeavePlan + ")");

                    using (DbReader objRdrStatus = DbFactory.GetDbReader(ConnectString, sSQL.ToString()))
                    {
                        while (objRdrStatus.Read())
                        {
                            GetStatus(objRdrStatus, iClaimStatus, iLeaveStatus, ref sSQL_ClaimStatus, ref sSQL_LeaveStatus);
                        }
                    }

                    sSQL.Clear();

                    AppendSqlString(p_iEmpEid, iLeavePlan, sEndDate, sStartDate, sSQL, sSQL_ClaimStatus, sSQL_LeaveStatus);

                    bool bRecords = false;

                    using (DbReader objReader = DbFactory.GetDbReader(ConnectString, sSQL.ToString()))
                    {
                        while (objReader.Read())
                        {
                            bRecords = true;
                            SaveLeaveHistory(p_sEligDate, p_dHoursWorked, objLeaveHist, objReader, iLeavePlan, sEndDate, sStartDate);
                        }
                    }

                    if (!bRecords && p_iEmpEid > 0)
                    {
                        SaveLeaveHist(p_sEligDate, p_iEmpEid, p_dHoursWorked, objLeaveHist, iLeavePlan, sEndDate, sStartDate);
                    }
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("UpdateLeaveHistory.UpdateLeaveHist.Err", clientId), p_objEx);
            }
            finally
            {
                if (objLocalCache != null)
                    objLocalCache.Dispose();
                
            }
        }

        /// <summary>
        /// SaveLeaveHist
        /// </summary>
        /// <param name="p_sEligDate"></param>
        /// <param name="p_iEmpEid"></param>
        /// <param name="p_dHoursWorked"></param>
        /// <param name="objLeaveHist"></param>
        /// <param name="iLeavePlan"></param>
        /// <param name="sEndDate"></param>
        /// <param name="sStartDate"></param>
        private static void SaveLeaveHist(string p_sEligDate, int p_iEmpEid, double p_dHoursWorked, LeaveHistory objLeaveHist, int iLeavePlan, string sEndDate, string sStartDate)
        {
            objLeaveHist.DateElig = p_sEligDate;
            objLeaveHist.DateTFEnd = sEndDate;
            objLeaveHist.DateTFStart = sStartDate;
            objLeaveHist.EmployeeEid = p_iEmpEid;
            objLeaveHist.HoursUsed = 0;
            if (p_dHoursWorked > 0)
                objLeaveHist.HoursWorked = p_dHoursWorked;
            objLeaveHist.LPRowId = iLeavePlan;

            objLeaveHist.SaveData();
        }

        /// <summary>
        /// SaveLeaveHistory
        /// </summary>
        /// <param name="p_sEligDate"></param>
        /// <param name="p_dHoursWorked"></param>
        /// <param name="objLeaveHist"></param>
        /// <param name="objReader"></param>
        /// <param name="iLeavePlan"></param>
        /// <param name="sEndDate"></param>
        /// <param name="sStartDate"></param>
        private static void SaveLeaveHistory(string p_sEligDate, double p_dHoursWorked, LeaveHistory objLeaveHist, DbReader objReader, int iLeavePlan, string sEndDate, string sStartDate)
        {
            int iEmpID = objReader.GetInt32("CLAIMANT_EID");
            double dUsedHours = objReader.GetDouble("SumOfHOURS_LEAVE");

            objLeaveHist.DateElig = p_sEligDate;
            objLeaveHist.DateTFEnd = sEndDate;
            objLeaveHist.DateTFStart = sStartDate;
            objLeaveHist.EmployeeEid = iEmpID;
            objLeaveHist.HoursUsed = dUsedHours;
            if (p_dHoursWorked > 0)
                objLeaveHist.HoursWorked = p_dHoursWorked;

            objLeaveHist.LPRowId = iLeavePlan;

            objLeaveHist.SaveData();
        }

        /// <summary>
        /// AppendSqlString
        /// </summary>
        /// <param name="p_iEmpEid"></param>
        /// <param name="iLeavePlan"></param>
        /// <param name="sEndDate"></param>
        /// <param name="sStartDate"></param>
        /// <param name="sSQL"></param>
        /// <param name="sSQL_ClaimStatus"></param>
        /// <param name="sSQL_LeaveStatus"></param>
        private static void AppendSqlString(int p_iEmpEid, int iLeavePlan, string sEndDate, string sStartDate, StringBuilder sSQL, StringBuilder sSQL_ClaimStatus, StringBuilder sSQL_LeaveStatus)
        {
            sSQL.Append("SELECT Sum(CLAIM_LV_X_DETAIL.HOURS_LEAVE) AS SumOfHOURS_LEAVE, CLAIMANT.CLAIMANT_EID FROM ((CLAIM INNER JOIN CLAIM_LEAVE ON CLAIM.CLAIM_ID = CLAIM_LEAVE.CLAIM_ID) ");
            sSQL.Append("LEFT JOIN CLAIM_LV_X_DETAIL ON CLAIM_LEAVE.LEAVE_ROW_ID = CLAIM_LV_X_DETAIL.LEAVE_ROW_ID) INNER JOIN CLAIMANT ON CLAIM.CLAIM_ID = CLAIMANT.CLAIM_ID ");
            sSQL.Append("WHERE ((CLAIM_LV_X_DETAIL.DATE_LEAVE_START)>= " + sStartDate + ") AND ((CLAIM_LV_X_DETAIL.DATE_LEAVE_END)<= " + sEndDate + ") ");
            sSQL.Append("AND (CLAIM_LEAVE.LP_ROW_ID = " + iLeavePlan + ")");

            if (sSQL_ClaimStatus.Length < 0)
                sSQL.Append(sSQL_ClaimStatus + ")");

            if (sSQL_LeaveStatus.Length < 0)
                sSQL.Append(sSQL_LeaveStatus + ")");

            if (p_iEmpEid > 0)
                sSQL.Append(" AND (CLAIMANT.CLAIMANT_EID = " + p_iEmpEid + ") ");

            sSQL.Append(" GROUP BY CLAIMANT.CLAIMANT_EID ");
        }

        /// <summary>
        /// GetStatus
        /// </summary>
        /// <param name="objRdrStatus"></param>
        /// <param name="iClaimStatus"></param>
        /// <param name="iLeaveStatus"></param>
        /// <param name="sSQL_ClaimStatus"></param>
        /// <param name="sSQL_LeaveStatus"></param>
        private static void GetStatus(DbReader objRdrStatus, int iClaimStatus, int iLeaveStatus,ref StringBuilder sSQL_ClaimStatus,ref StringBuilder sSQL_LeaveStatus)
        {
            int iStatusCode;
            if (objRdrStatus.GetInt32("STATUS_CODE_TYPE") == iClaimStatus)
            {
                if (sSQL_ClaimStatus.Length < 0)
                {
                    iStatusCode = objRdrStatus.GetInt32("STATUS_CODE");
                    sSQL_ClaimStatus.Append(" AND (CLAIM.CLAIM_STATUS_CODE) IN(" + iStatusCode);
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
                    sSQL_LeaveStatus.Append("AND (CLAIM_LEAVE.LEAVE_STATUS_CODE) IN(" + iStatusCode);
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
