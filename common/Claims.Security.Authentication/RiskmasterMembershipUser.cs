using Claims.Common;
using Claims.Db;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using Claims.Security.Encryption;

namespace Claims.Security.Authentication
{
    public class RiskmasterMembershipUser
    {
        private const int SMS_USER_ENABLED = 1; //1 = Enabled, 0 = Disabled

        public static bool IsValidRiskmasterUser(string strSecConnectionString, string strUserName, out string strMessage, int p_iClientId)
        {
            bool blnIsValidUser = false;
            StringBuilder strSQL = new StringBuilder();
            string strCurrentDate = DateTime.Now.ToString("yyyyMMdd");
            strMessage = (int)Constants.ACCOUNT_STATUS.Default + "|";

            strSQL.Append("SELECT udt.LOGIN_NAME ");
            strSQL.Append("FROM USER_DETAILS_TABLE udt ");
            strSQL.AppendFormat(string.Format("WHERE udt.LOGIN_NAME = {0} ", "~LOGIN_NAME~"));
            strSQL.AppendFormat(string.Format("AND (udt.PRIVS_EXPIRE > {0} ", "~PRIVS_EXPIRE_DATE~"));
            strSQL.Append("OR udt.PRIVS_EXPIRE IS NULL) ");

            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            dictParams.Add("LOGIN_NAME", strUserName);
            dictParams.Add("PRIVS_EXPIRE_DATE", strCurrentDate);

            object objLoginName = DbFactory.ExecuteScalar(strSecConnectionString, strSQL.ToString(), dictParams);

            if (objLoginName != null)
            {
                blnIsValidUser = true;
            } // if

            //Raman Bhatia: 11/03/2009
            //Enhanced Security Changes
            // TODO: .Net Core Conversion Yet to Implement.
            //if (UtilityFunctions.IsPwdPolEnabled(strSecConnectionString, p_iClientId)) //Add parameter by mbegum6 for MT - Cloud regarding Password Policy
            //{
            //    AuthorizeUserAccount(strSecConnectionString, strUserName, ref blnIsValidUser, out strMessage, p_iClientId);
            //    if (blnIsValidUser)
            //    {
            //        CheckPasswordExpr(strSecConnectionString, strUserName, out strMessage, ref blnIsValidUser, p_iClientId);
            //    }
            //}


            return blnIsValidUser;
        } // method: IsValidRiskmasterUser

        public static void CheckPasswordPolicy(string strSecConnectionString, string strUserName, ref bool p_blnIsAuthenticated, out string strMessage, int p_iClientId)
        {
            IConfiguration configuration = default(IConfiguration);
            strMessage = (int)Constants.ACCOUNT_STATUS.Default + "|";

            if (UtilityFunctions.IsPwdPolEnabled(strSecConnectionString, p_iClientId, configuration)) //Add parameter mbegum6 for RMA-36125 in  MT - Cloud regarding Password Policy
            {
                AuthorizeUserAccount(strSecConnectionString, strUserName, ref p_blnIsAuthenticated, out strMessage, p_iClientId);
                if (p_blnIsAuthenticated)
                {
                    CheckPasswordExpr(strSecConnectionString, strUserName, out strMessage, ref p_blnIsAuthenticated, p_iClientId);

                }
            }

        }
        private static bool AuthorizeUserAccount(string strSecConnectionString, string p_sLoginName, ref bool p_blnIsValidUser, out string p_sMessage, int p_iClientId)
        {
            int iUserID = 0;
            string sQuery = "";
            int iLockOutDur = 0;
            int iAllowedLogin = 0;
            DbConnection objConn = null;
            p_sMessage = (int)Constants.ACCOUNT_STATUS.Default + "|";
            bool bAccountLockStatus = false;
            //vkumar258 RMA-20876 starts:
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            sqlParameters.Add("p_sLoginName", p_sLoginName);
            //vkumar258 MA-20876 end.

            try
            {
                using (DbReader objReader = DbFactory.ExecuteReader(strSecConnectionString, "SELECT USER_ID FROM USER_DETAILS_TABLE WHERE LOGIN_NAME=~p_sLoginName~", sqlParameters))
                {
                    if (objReader.Read())
                    {
                        iUserID = objReader.GetInt("USER_ID");
                    }
                }

                if (iUserID <= 0)
                    return false;

                objConn = DbFactory.GetDbConnection(strSecConnectionString);
                objConn.Open();
                if (p_blnIsValidUser)
                {
                    objConn.ExecuteNonQuery("INSERT INTO LOGIN_HISTORY (USER_ID, DTTM_LOGIN, STATUS)" +
                        " VALUES(" + iUserID + ",'" + Conversion.ToDbDateTime(DateTime.Now) + "',1)");
                }
                else
                    objConn.ExecuteNonQuery("INSERT INTO LOGIN_HISTORY (USER_ID, DTTM_LOGIN, STATUS)" +
                        " VALUES(" + iUserID + ",'" + Conversion.ToDbDateTime(DateTime.Now) + "',0)");
                objConn.Close();

                bool bIsAdminUser = false;
                bIsAdminUser = IsSMSAdminUser(strSecConnectionString, p_sLoginName);
                if (iUserID <= 0 || bIsAdminUser)
                    return false;

                sQuery = "SELECT * FROM PASSWORD_POLICY_PARMS";
                using (DbReader objReader = DbFactory.GetDbReader(strSecConnectionString, sQuery))
                {
                    if (objReader.Read())
                    {
                        iLockOutDur = Conversion.ConvertStrToInteger(objReader["PWD_LOCKOUT_DUR"].ToString());
                        iAllowedLogin = Conversion.ConvertStrToInteger(objReader["ALLOWED_LOGIN_ATTEMPTS"].ToString());
                        objReader.Close();
                    }
                }

                sQuery = "SELECT * FROM USER_TABLE WHERE USER_ID = " + iUserID;
                using (DbReader objReader = DbFactory.GetDbReader(strSecConnectionString, sQuery))
                {
                    if (objReader.Read())
                    {
                        if (Conversion.ConvertStrToInteger(objReader["ACCOUNT_LOCK_STATUS"].ToString()) == 1)
                        {
                            //Raman Bhatia MITS 18594 : Lockout Duration does not work
                            DateTime dtDttmAccountLock = Conversion.ToDate(objReader["DTTM_ACCOUNT_LOCK"].ToString());
                            if (DateTime.Now > (dtDttmAccountLock.AddHours(iLockOutDur)))
                            {
                                bAccountLockStatus = false;
                                objConn.Open();
                                objConn.ExecuteNonQuery("UPDATE USER_TABLE SET ACCOUNT_LOCK_STATUS = 0 , DTTM_ACCOUNT_LOCK = '' WHERE USER_ID = " + iUserID);
                                objConn.Close();
                            }
                            else
                            {
                                bAccountLockStatus = true;
                                p_blnIsValidUser = false;
                                p_sMessage = (int)Constants.ACCOUNT_STATUS.Locked + "|" + Globalization.GetString("LoginAdaptor.AuthorizeUserAccount.UserAccountLocked", p_iClientId);
                                return false;
                            }
                        }
                        objReader.Close();
                    }
                }

                //Raman Bhatia MITS 18594 : Lockout Duration does not work
                //Lockout duration has been handled above.This implementation seems wrong.

                //DateTime dtDate = DateTime.Now.AddHours(-1 * iLockOutDur);
                int iLoopCount = 0;

                //Raman Bhatia MITS 18594 : Lockout Duration does not work
                //Lockout duration has been handled above.This implementation seems wrong.

                //string sDate = Conversion.ToDbDateTime(dtDate);
                //sQuery = "SELECT STATUS FROM LOGIN_HISTORY WHERE USER_ID = " + iUserID + " AND DTTM_LOGIN > '" + sDate + "' ORDER BY DTTM_LOGIN desc";
                sQuery = "SELECT STATUS FROM LOGIN_HISTORY WHERE USER_ID = " + iUserID + " ORDER BY DTTM_LOGIN desc";
                using (DbReader objReader = DbFactory.GetDbReader(strSecConnectionString, sQuery))
                {

                    iLoopCount = 0;

                    while (objReader.Read())
                    {
                        if (Conversion.ConvertStrToInteger(objReader["STATUS"].ToString()) == 1)
                        {
                            bAccountLockStatus = false;
                            break;
                        }

                        iLoopCount++;
                        if (iLoopCount >= iAllowedLogin)
                        {
                            bAccountLockStatus = true;
                            break;
                        }
                    }
                    if (objReader != null)
                        objReader.Close();
                }

                if (bAccountLockStatus)
                {
                    //Raman Bhatia MITS 18594 : Lockout Duration does not work
                    //Added DTTM_ACCOUNT_LOCK to maintain datetime user was locked

                    string sCurrentDateTime = Conversion.ToDbDateTime(DateTime.Now);

                    objConn.Open();
                    objConn.ExecuteNonQuery("UPDATE USER_TABLE SET ACCOUNT_LOCK_STATUS = 1 , DTTM_ACCOUNT_LOCK = " + sCurrentDateTime + " WHERE USER_ID = " + iUserID);
                    objConn.Close();
                    p_sMessage = (int)Constants.ACCOUNT_STATUS.Locked + "|" + Globalization.GetString("LoginAdaptor.AuthorizeUserAccount.UserAccountLocked", p_iClientId);
                    p_blnIsValidUser = false;
                    return false;
                }
            }
            finally
            {
                if (objConn != null)
                {
                    objConn.Close();
                    objConn.Dispose();
                    objConn = null;
                }
            }
            return true;
        }

        private static bool IsSMSAdminUser(string strsecConnectionString, string p_sLoginName)
        {
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            StringBuilder strSQLBldr = new StringBuilder();

            strSQLBldr.Append("SELECT IS_SMS_USER ");
            strSQLBldr.Append("FROM USER_TABLE ut ");
            strSQLBldr.Append("INNER JOIN USER_DETAILS_TABLE udt ");
            strSQLBldr.Append("ON ut.USER_ID = udt.USER_ID ");
            strSQLBldr.AppendFormat(string.Format("WHERE udt.LOGIN_NAME = {0}", "~LOGIN_NAME~"));
            dictParams.Add("LOGIN_NAME", p_sLoginName);

            object objResult = DbFactory.ExecuteScalar(strsecConnectionString, strSQLBldr.ToString(), dictParams);
            bool m_bIsAdminUser = objResult != null && (objResult.ToString() == SMS_USER_ENABLED.ToString() || objResult.ToString().ToLower() == "true");
            return m_bIsAdminUser;
        }

        private static bool CheckPasswordExpr(string strSecConnectionString, string p_sLoginName, out string p_sMessage, ref bool blnIsValidUser, int p_iClientId)
        {
            string sPassword = "";
            int iUserID = 0;
            int iForceChangePwd = 0;
            string sQuery = "";
            int iPwdExpDays = 0;
            int iPwdExprWarnDays = 0;
            DateTime dtPwdSMSExpr = DateTime.Now;
            p_sMessage = (int)Constants.ACCOUNT_STATUS.Default + "|";
            bool blnSuccess = false;
            //vkumar258 RMA-20876 starts:
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            sqlParameters.Add("p_sLoginName", p_sLoginName);
            //vkumar258 RMA-20876 end.
            try
            {
                //vkumar258 RMA-20876 starts:
                //using (DbReader objReader = DbFactory.GetDbReader(strSecConnectionString, String.Format("SELECT * FROM USER_DETAILS_TABLE WHERE LOGIN_NAME='{0}'", p_sLoginName)))
                using (DbReader objReader = DbFactory.ExecuteReader(strSecConnectionString, "SELECT * FROM USER_DETAILS_TABLE WHERE LOGIN_NAME=~p_sLoginName~", sqlParameters))
                //vkumar258 RMA-20876 end.
                {
                    if (objReader.Read())
                    {
                        iUserID = objReader.GetInt("USER_ID");
                        sPassword = RMCryptography.DecryptString(objReader.GetString("PASSWORD"));
                        iForceChangePwd = objReader.GetInt("FORCE_CHANGE_PWD");
                        dtPwdSMSExpr = Conversion.ToDate(objReader["PASSWD_EXPIRE"].ToString());
                        objReader.Close();

                        if (dtPwdSMSExpr != DateTime.MinValue && dtPwdSMSExpr < System.DateTime.Now)
                        {
                            p_sMessage = (int)Constants.ACCOUNT_STATUS.ForcedPasswordExpired + "|" + Globalization.GetString("Login.AuthUser.ForcedPwdExpired", p_iClientId);
                            blnIsValidUser = false;
                            return true;
                        }
                        if (dtPwdSMSExpr == DateTime.MinValue)
                            dtPwdSMSExpr = DateTime.MaxValue;
                    }
                }


                bool bIsAdminUser = false;
                bIsAdminUser = IsSMSAdminUser(strSecConnectionString, p_sLoginName);
                if (iUserID <= 0 || bIsAdminUser)
                    return false;

                if (iForceChangePwd != 0)
                {
                    p_sMessage = (int)Constants.ACCOUNT_STATUS.UserPasswordExpired + "|" + Globalization.GetString("LoginAdaptor.CheckPasswordExpr.UserPwdExpired", p_iClientId);
                    return true;
                }

                sQuery = "SELECT * FROM PASSWORD_POLICY_PARMS";
                using (DbReader objReader = DbFactory.GetDbReader(strSecConnectionString, sQuery))
                {
                    if (objReader.Read())
                    {
                        blnSuccess = false;
                        iPwdExpDays = Conversion.CastToType<int>(objReader["PWD_EXPR_DAYS"].ToString(), out blnSuccess);
                        iPwdExprWarnDays = Conversion.CastToType<int>(objReader["PWD_EXPR_WARNING_DAYS"].ToString(), out blnSuccess);
                        objReader.Close();
                    }
                }

                sQuery = String.Format("SELECT DTTM_CREATED FROM PASSWORD_HISTORY WHERE USER_ID = {0} ORDER BY DTTM_CREATED desc", iUserID);
                using (DbReader objReader = DbFactory.GetDbReader(strSecConnectionString, sQuery))
                {
                    if (objReader.Read())
                    {
                        DateTime dtDatabaseDate = Conversion.ToDate(objReader["DTTM_CREATED"].ToString());
                        DateTime DTPwdExprDate = dtDatabaseDate.AddDays(iPwdExpDays);
                        DateTime DTPwdExprWarnDate = dtDatabaseDate.AddDays(iPwdExpDays - iPwdExprWarnDays);


                        if (DTPwdExprDate <= DateTime.Now || dtPwdSMSExpr <= DateTime.Now)
                        {
                            //Setting status & Error message for password expiration.
                            p_sMessage = (int)Constants.ACCOUNT_STATUS.UserPasswordExpired + "|" + Globalization.GetString("LoginAdaptor.CheckPasswordExpr.UserPwdExpired", p_iClientId);
                            return true;
                        }
                        else if (DTPwdExprWarnDate <= DateTime.Now)
                        {
                            int iDiff = ((TimeSpan)DTPwdExprDate.Subtract(dtPwdSMSExpr)).Days;

                            if (iDiff >= 0)
                                iDiff = ((TimeSpan)dtPwdSMSExpr.Subtract(DateTime.Now)).Days;
                            else if (iDiff < 0)
                                iDiff = ((TimeSpan)DTPwdExprDate.Subtract(DateTime.Now)).Days;

                            if (iDiff == 0)
                                iDiff = 1;
                            //Setting status & Error message for warning of password expiration.
                            p_sMessage = (int)Constants.ACCOUNT_STATUS.PasswordExpiringSoon + "|" + iDiff.ToString();
                            return true;
                        }

                    }
                    else
                    {
                        UpdatePasswordHistory(iUserID, strSecConnectionString, sPassword, "", false);
                    }

                    if (objReader != null)
                        objReader.Close();
                }
            }
            finally
            {

            }
            return false;
        }

        private static void UpdatePasswordHistory(int p_iUserId, string p_sConnectionString, string p_sNewPassword, string p_sCreatedBy, bool p_bExistingPwdUpdate)
        {
            StringBuilder sbSql = null;
            sbSql = new StringBuilder();
            sbSql.Append("INSERT INTO PASSWORD_HISTORY VALUES (");
            sbSql.Append(UtilityFunctions.GetNextRecordId(p_sConnectionString, "PASSWORD_HISTORY").ToString() + "," + p_iUserId.ToString() + ",'" + RMCryptography.EncryptString(p_sNewPassword) + "','" + Conversion.ToDbDateTime(DateTime.Now) + "')");
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            DbFactory.ExecuteNonQuery(p_sConnectionString, sbSql.ToString(), dictParams);
        }
    }
}