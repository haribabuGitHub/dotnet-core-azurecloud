namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using Claims.Common;
    using Claims.Cache;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Conversion = Claims.Common.Conversion;

    public class LeaveElig : UtilitiesUIListBase
    {
		/// <summary>
		/// Constant for Days.
		/// </summary>
		private const string LV_DAYS = "d";
		/// <summary>
		/// Constant for Months.
		/// </summary>
		private const string LV_MONTHS = "m";
		/// <summary>
		/// Constant for Weeks.
		/// </summary>
		private const string LV_WEEKS = "ww";

        #region Variables Declaration		
        private readonly int clientId;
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
        #endregion

        #region Properties Declaration
        /// <summary>
        /// Leave Row Id
        /// </summary>
        public int LeaveRowId { get; set; } = 0;
        /// <summary>
        /// Eligibility Date
        /// </summary>
        public string DateElig { get; set; } = "";
        /// <summary>
        /// Time frame start date
        /// </summary>
        public string DateTFStart { get; set; } = "";
        /// <summary>
        /// Time frame end date
        /// </summary>
        public string DateTFEnd { get; set; } = "";
        /// <summary>
        /// Date the employee is eligible to take leave
        /// </summary>
        public string DateEligForLeave { get; set; } = "";
        /// <summary>
        /// Eligibility status code.
        /// </summary>
        public int EligStatusCode { get; set; } = 0;
        /// <summary>
        /// MaxDurHours
        /// </summary>
        public double MaxDurHours { get; set; } = 0.0;
        /// <summary>
        /// Number of hours employee has worked
        /// </summary>
        public double HoursWorked { get; set; } = 0.0;
        /// <summary>
        /// Number of hours used by the employee
        /// </summary>
        public double HoursUsed { get; set; } = 0.0;
        /// <summary>
        /// Number of hours available
        /// </summary>
        public double HoursAvail { get; set; } = 0.0;
        /// <summary>
        /// Hours Worked Flag
        /// </summary>
        public int HoursWorkedFlag { get; set; } = 0;
        /// <summary>
        /// Elig Date Flag
        /// </summary>
        public int EligDateFlag { get; set; } = 0;

        #endregion

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="p_sConnectionString"></param>
        public LeaveElig(string p_sConnString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
		{
			ConnectString = p_sConnString;
			clientId = p_iClientId;
			userLogin = p_UserLogin;
			configKeys = configJson;
			connectionStrings = ConnectionStringKeys;
			this.Initialize();
		}

		/// <summary>
		/// Determines the eligibility status of the employee.
		/// </summary>
		/// <param name="sDateHired"></param>
		/// <param name="dHoursWorked"></param>
		/// <param name="iEligNumber"></param>
		/// <param name="sEligPrdType"></param>
		/// <param name="iFirstMonthFlag"></param>
		/// <param name="sEligDate"></param>
		/// <param name="dEligHours"></param>
		/// <returns>Eligibility Status i.e. I or E.</returns>
		private string GetEligStatus(string sDateHired, double dHoursWorked, int iEligNumber, string sEligPrdType, int iFirstMonthFlag, string sEligDate, double dEligHours)
		{
            try
            {
				sDateHired = Conversion.GetDBDateFormat(sDateHired, "MM/dd/yyyy");                
                string sEligForLeaveDate;
                if (sEligPrdType == "w")
					sEligPrdType = "ww";
				if (iFirstMonthFlag == 0)
                {
                    sEligForLeaveDate = GetEligDateWhenZeroFlag(iEligNumber, sEligPrdType, sDateHired);
                }
                else
                {
                    sEligForLeaveDate = GetDateCalculated(sDateHired);
                    sDateHired = sEligForLeaveDate;
                    sEligForLeaveDate = GetEligDateWhenZeroFlag(iEligNumber, sEligPrdType, sDateHired);
                }


				DateEligForLeave = Conversion.GetDate(sEligForLeaveDate);

				if (Conversion.ToDate(DateEligForLeave) > Conversion.ToDate(sEligDate))
					EligDateFlag = 0;
				else
					EligDateFlag = -1;

				if (dEligHours > dHoursWorked)
					HoursWorkedFlag = 0;
				else
					HoursWorkedFlag = -1;
			}

			catch { return ""; }

			if ((EligDateFlag == 0) || (HoursWorkedFlag == 0))
				return "I";
			else
				return "E";

		}

		/// <summary>
		/// GetDateCalculated
		/// </summary>
		/// <param name="sDateHired"></param>
		/// <param name="sEligForLeaveDate"></param>
		/// <returns></returns>
		private static string GetDateCalculated(string sDateHired)
        {
            string sEligForLeaveDate = sDateHired;
            if (Convert.ToDateTime(sDateHired).Day != 1)
            {
                int iMonth = Convert.ToDateTime(sDateHired).Month;
                int iYear = Convert.ToDateTime(sDateHired).Year;
                if (iMonth == 12)
                {
                    iMonth = 1;
                    iYear += 1;
                }
                else
                {
                    iMonth += 1;
                }
                sEligForLeaveDate = iMonth + "/01/" + iYear;
            }

            return sEligForLeaveDate;
        }

        ///// <summary>
        ///// GetEligLeaveDate
        ///// </summary>
        ///// <param name="iEligNumber"></param>
        ///// <param name="sEligPrdType"></param>
        ///// <param name="sEligForLeaveDate"></param>
        ///// <returns></returns>
        //private static string GetEligLeaveDate(int iEligNumber, string sEligPrdType, string sEligForLeaveDate)
        //{
        //    switch (sEligPrdType.ToLower())
        //    {
        //        case LV_DAYS:
        //            sEligForLeaveDate = Convert.ToDateTime(sEligForLeaveDate).AddDays(iEligNumber).ToString();
        //            break;
        //        case LV_WEEKS:
        //            sEligForLeaveDate = Convert.ToDateTime(sEligForLeaveDate).AddDays(iEligNumber * 7).ToString();
        //            break;
        //        case LV_MONTHS:
        //            sEligForLeaveDate = Convert.ToDateTime(sEligForLeaveDate).AddMonths(iEligNumber).ToString();
        //            break;
        //        default:
        //            break;
        //    }

        //    return sEligForLeaveDate;
        //}

		/// <summary>
		/// GetEligDateWhenZeroFlag
		/// </summary>
		/// <param name="sDateHired"></param>
		/// <param name="iEligNumber"></param>
		/// <param name="sEligPrdType"></param>
		/// <param name="sEligForLeaveDate"></param>
		/// <returns></returns>
		//private static string GetEligDateWhenZeroFlag(string sDateHired, int iEligNumber, string sEligPrdType, string sEligForLeaveDate)
        private static string GetEligDateWhenZeroFlag(int iEligNumber, string sEligPrdType, string sDateHired)
        {
            string sEligForLeaveDate = string.Empty;
            switch (sEligPrdType.ToLower())
            {
                case LV_DAYS:
                    sEligForLeaveDate = Convert.ToDateTime(sDateHired).AddDays(iEligNumber).ToString();
                    break;
                case LV_WEEKS:
                    sEligForLeaveDate = Convert.ToDateTime(sDateHired).AddDays(iEligNumber * 7).ToString();
                    break;
                case LV_MONTHS:
                    sEligForLeaveDate = Convert.ToDateTime(sDateHired).AddMonths(iEligNumber).ToString();
                    break;
                default:
                    break;
            }

            return sEligForLeaveDate;
        }

        /// <summary>
        /// Calculate the maximum number of leave hours for the employee in the 
        /// timeframe.
        /// </summary>
        /// <param name="iWeeklyHours"></param>
        /// <param name="iAllowedNumber"></param>
        /// <param name="sAllowedPrdType"></param>
        /// <returns></returns>
        private double GetMaxDurHours(double p_dWeeklyHours, int iAllowedNumber, string sAllowedPrdType)
		{
            double dAllowedNumber;
            if (sAllowedPrdType == LV_DAYS)
				dAllowedNumber = iAllowedNumber / 7.0;
			else if (sAllowedPrdType == LV_MONTHS)
				dAllowedNumber = iAllowedNumber * 4.34812141; 
			else 
				dAllowedNumber = iAllowedNumber;

			return (dAllowedNumber * p_dWeeklyHours);
		}

		/// <summary>
		/// Creates a SQL Statement.
		/// </summary>
		/// <returns></returns>
		private string GetSQLFieldList()
		{
            string sSQL = "";
            sSQL += "SELECT";
			sSQL += " LEAVE_ROW_ID, DATE_ELIGIBILITY";
			sSQL += ", DTTM_RCD_LAST_UPD, UPDATED_BY_USER";
			sSQL += ", ELIG_STATUS_CODE, MAX_DUR_HOURS";
			sSQL += ", HOURS_WORKED, HOURS_AVAIL";
			sSQL += ", HOURS_USED";
			sSQL += ", DATE_TF_START, DATE_TF_END";
			return sSQL;
		}

		/// <summary>
		/// Loads the eligibility data.
		/// </summary>
		/// <param name="p_iEmpID"></param>
		/// <param name="p_iLeavePlanID"></param>
		/// <param name="p_iPiRowId"></param>
		/// <returns>a boolean value, whether the leave eligibility object created 
		/// successfully or not.
		/// </returns>
		public bool LoadData(int p_iEmpID, int p_iLeavePlanID, int p_iPiRowId)
		{
			bool bRetVal = false;
            string sDateHired = string.Empty;

			string sBenePrdType = string.Empty, sBenePrdTypeDesc = string.Empty;
			string sAllowedPrdType = string.Empty, sAllowedPrdTypeDesc = string.Empty;
            double dWeeklyHours = 0;

			DbConnection objConn = null;
            LeaveHistory objLeaveHist = new LeaveHistory(ConnectString, clientId, userLogin, configKeys, connectionStrings);
            LeavePlan objLeavePlan = new LeavePlan(ConnectString, clientId, userLogin, configKeys, connectionStrings);
			LocalCache objLocalCache = new LocalCache(ConnectString, clientId, configKeys, connectionStrings);

			try
			{
                bool bResult = objLeavePlan.LoadData(p_iLeavePlanID);

                if (bResult)
                {
                    objConn = GetDateAndHour(p_iPiRowId, ref sDateHired, ref dWeeklyHours);

                    objLocalCache.GetCodeInfo(objLeavePlan.BenePeriodType, ref sBenePrdType, ref sBenePrdTypeDesc);
					objLocalCache.GetCodeInfo(objLeavePlan.AllowedPeriodType, ref sAllowedPrdType, ref sAllowedPrdTypeDesc);
                    int iIneligibleStatus = objLocalCache.GetCodeId("I", "LEAVE_ELIG_STATUS");
                    int iEligibleStatus = objLocalCache.GetCodeId("E", "LEAVE_ELIG_STATUS");

                    if (dWeeklyHours == 0)
						dWeeklyHours = Convert.ToDouble(objLeavePlan.HoursPerWeek);

					bResult = objLeaveHist.LoadData(p_iEmpID, objLeavePlan.LPRowId);

					if (bResult)
					{
						DateElig = objLeaveHist.DateElig;
						DateTFStart = objLeaveHist.DateTFStart;
						DateTFEnd = objLeaveHist.DateTFEnd;
						HoursWorked = objLeaveHist.HoursWorked;
						HoursUsed = objLeaveHist.HoursUsed;

                        string sEligStatusCode = GetEligStatus(sDateHired, HoursWorked, objLeavePlan.EligBeneNumber, sBenePrdType, objLeavePlan.BeneFirstFlag, DateElig, objLeavePlan.EligHours);
                        CalculateHours(sAllowedPrdType, dWeeklyHours, objLeavePlan, iIneligibleStatus, iEligibleStatus, sEligStatusCode);

						bRetVal = true;
					}
					else
						bRetVal = false;
				}
				else
					bRetVal = false;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("LeaveElig.LoadData.Err", clientId), p_objEx);
			}
			finally
			{
				if (objConn != null)
				{
					objConn.Close();
					objConn.Dispose();
				}
				if (objLocalCache != null)
					objLocalCache.Dispose();
			}
			return bRetVal;

		}

        /// <summary>
        /// CalculateHours
        /// </summary>
        /// <param name="sAllowedPrdType"></param>
        /// <param name="dWeeklyHours"></param>
        /// <param name="objLeavePlan"></param>
        /// <param name="iIneligibleStatus"></param>
        /// <param name="iEligibleStatus"></param>
        /// <param name="sEligStatusCode"></param>
        private void CalculateHours(string sAllowedPrdType, double dWeeklyHours, LeavePlan objLeavePlan, int iIneligibleStatus, int iEligibleStatus, string sEligStatusCode)
        {
            EligStatusCode = sEligStatusCode == "E" ? iEligibleStatus : iIneligibleStatus;

            MaxDurHours = GetMaxDurHours(dWeeklyHours, objLeavePlan.AllowedNumber, sAllowedPrdType.ToLower());

            if (MaxDurHours > 0)
            {
                HoursAvail = MaxDurHours - HoursUsed;
                if (HoursAvail < 0)
                    HoursAvail = 0;
            }
            else
                HoursAvail = 0;
        }

        /// <summary>
        /// GetDateAndHour
        /// </summary>
        /// <param name="p_iPiRowId"></param>
        /// <param name="sDateHired"></param>
        /// <param name="dWeeklyHours"></param>
        /// <returns></returns>
        private DbConnection GetDateAndHour(int p_iPiRowId, ref string sDateHired, ref double dWeeklyHours)
        {
            DbConnection objConn;
            string sSQL = "SELECT DATE_HIRED,WEEKLY_HOURS FROM PERSON_INVOLVED";
            sSQL = sSQL + " WHERE PI_ROW_ID=" + p_iPiRowId;

            objConn = DbFactory.GetDbConnection(ConnectString);
            objConn.Open();

            DbReader objReader;
            using (objReader = objConn.ExecuteReader(sSQL))
            {
                if (objReader.Read())
                {
                    sDateHired = objReader.GetString("DATE_HIRED");
                    dWeeklyHours = objReader.GetDouble("WEEKLY_HOURS");
                }
            }

            return objConn;
        }

        /// <summary>
        /// Saves the data to CLAIM_LEAVE table.Called from UpdateLeaveRecords.cs
        /// </summary>
        /// <returns></returns>
        public bool SaveData()
		{
			bool bRetVal = false;
			bool bUpdate = false;
            DbConnection objConn = null;
            DbWriter objDbWriter;
            try
            {
                string sSQL = GetSQLFieldList();
                sSQL += " FROM CLAIM_LEAVE";
				sSQL = sSQL + " WHERE LEAVE_ROW_ID = " + LeaveRowId;

				objConn = DbFactory.GetDbConnection(ConnectString);
				objConn.Open();
                DbReader objReader;
                using (objReader = objConn.ExecuteReader(sSQL))
                {
                    if (objReader.Read())
                        bUpdate = true;
                }
                if (objConn != null)
					objConn.Dispose();

				objConn = DbFactory.GetDbConnection(ConnectString);
				objConn.Open();

				objDbWriter = DbFactory.GetDbWriter(objConn);

				objDbWriter.Tables.Add("CLAIM_LEAVE");
				objDbWriter.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.GetDate(DateTime.Now.ToString()));
				objDbWriter.Fields.Add("LEAVE_ROW_ID", this.LeaveRowId);
				objDbWriter.Fields.Add("DATE_ELIGIBILITY", this.DateElig);
				objDbWriter.Fields.Add("DATE_TF_START", this.DateTFStart);
				objDbWriter.Fields.Add("DATE_TF_END", this.DateTFEnd);
				objDbWriter.Fields.Add("HOURS_USED", this.HoursUsed);
				objDbWriter.Fields.Add("HOURS_WORKED", this.HoursWorked);
				objDbWriter.Fields.Add("HOURS_AVAIL", this.HoursAvail);
				objDbWriter.Fields.Add("ELIG_STATUS_CODE", this.EligStatusCode);
				objDbWriter.Fields.Add("MAX_DUR_HOURS", this.MaxDurHours);

				if (bUpdate)
				{
					objDbWriter.Where.Add(" LEAVE_ROW_ID = " + LeaveRowId);
				}
				else
				{
					LeaveRowId = Utilities.GetNextUID(ConnectString, "CLAIM_LEAVE", clientId);
					objDbWriter.Fields.Add("LEAVE_ROW_ID", LeaveRowId);
				}
				objDbWriter.Execute();
				bRetVal = true;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("LeaveElig.SaveData.Err", clientId), p_objEx);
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
	}
}
