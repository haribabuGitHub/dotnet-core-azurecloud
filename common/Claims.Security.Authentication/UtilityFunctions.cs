using Claims.Common;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using Claims.Db;

namespace Claims.Security.Authentication
{
    internal class UtilityFunctions
    {
        public static bool IsPwdPolEnabled(string p_SecConnectionString, int p_iClientId, IConfiguration configuration)
        {
            bool bSuccess = false;
            // TODO: .Net Conversion yet to implement.
            //return Conversion.CastToType<bool>(RMConfigurationManager.GetAppSetting("PasswordPolicy", p_SecConnectionString, p_iClientId), out bSuccess);
            return false;
        }

        public static void AuditUserLogins(string strSecConnStr, string strUserName, string strPassword,
            int intUserID, bool blnIsAuthenticated)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            int STATUS_CODE = 1; //successful authentication
            string strLoginDate = Conversion.ToDbDateTime(DateTime.Now);

            //If the user was successfully authenticated
            if (!blnIsAuthenticated)
            {
                STATUS_CODE = 0;  //failed authentication

                //Add the parameters
                dictParams.Add("USER_LOGIN", strUserName);
                dictParams.Add("USER_PASSWORD", strPassword);
                dictParams.Add("LOGIN_DATE", strLoginDate);

                //Consecutively execute the queries to update the login audit trail
                DbFactory.ExecuteNonQuery(strSecConnStr, AuthenticationRepository.UpdateUserLoginFailure(), dictParams);
            }//if

            //Clear the existing set of parameters (if any)
            dictParams.Clear();

            //Add the parameters
            dictParams.Add("USER_ID", intUserID);
            dictParams.Add("LOGIN_DATE", strLoginDate);
            dictParams.Add("LOGIN_STATUS", STATUS_CODE);

            //Consecutively execute the queries to update the login audit trail
            DbFactory.ExecuteNonQuery(strSecConnStr, AuthenticationRepository.UpdateLoginHistory(), dictParams);

            //Clear the existing set of parameters
            dictParams.Clear();

            dictParams.Add("USER_ID", intUserID);
            dictParams.Add("USER_LOGIN", strUserName);
            dictParams.Add("LOGIN_DATE", strLoginDate);

            DbFactory.ExecuteNonQuery(strSecConnStr, AuthenticationRepository.UpdateUserLoginTrack(), dictParams);
        }

        public static List<string> MapWeekdayColumns()
        {
            //Get the 3 letter code abbreviation for the day of the week
            string strDayOfWeek = DateTime.Now.ToString("ddd").ToUpper();

            List<string> arrColumnNames = new List<string>();
            List<string> arrMappedColumns = new List<string>();

            arrColumnNames.AddRange(new string[] {"SUN_START", "SUN_END",
            "MON_START", "MON_END", "TUES_START", "TUES_END",
            "WEDS_START", "WEDS_END", "THURS_START", "THURS_END",
            "FRI_START", "FRI_END", "SAT_START", "SAT_END"});

            foreach (string strColumnName in arrColumnNames)
            {
                if (strColumnName.Contains(strDayOfWeek))
                {
                    arrMappedColumns.Add(strColumnName);
                } // if
            }//foreach

            return arrMappedColumns;
        }

        public static string GetCurrentTimeOfDay()
        {
            //Get the current time of day in 24-hour format hour minute seconds
            //Ex:173130 i.e. 5:31:30 P.M.
            return DateTime.Now.ToString("HHmmss");
        }

        public static int GetNextRecordId(string p_secConnectionString, string p_sTableName)
        {
            int iNextRecordId = 1; //Default the value to 1 to always allow inserting 1st record

            object objRecordId = DbFactory.ExecuteScalar(p_secConnectionString, string.Format("Select Max(Record_Id) + 1 RecordId from {0}", p_sTableName));

            if (objRecordId != DBNull.Value)
            {
                //Increment the value of the Record ID
                iNextRecordId = Conversion.CastToType<int>(objRecordId.ToString(), out bool blnSuccess) + 1;
            } // if

            return iNextRecordId;
        }
    }
}
