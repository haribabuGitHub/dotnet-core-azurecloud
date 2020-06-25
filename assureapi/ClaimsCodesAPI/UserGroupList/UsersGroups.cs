using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Claims.Application.CodeList.Helpers;
using Claims.Common;
using Claims.Db;
using Claims.Model;
using Claims.Security;
using Claims.Settings;
using ClaimsCodesAPI.Models;
using Microsoft.Extensions.Configuration;

namespace ClaimsCodesAPI.UserGroupList
{
    public class UsersGroups : IUsersGroups
    {
        private IConfiguration configuration;
        private ConnectionStrings connectionStrings;
        Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
        protected UserLogin m_userLogin;
        private string m_sConnectionString = string.Empty;
        private int m_iClientId = 0;
        public int DedTransType = 0;
        public bool DedTransTrue = false;
        private bool m_bIsOracle = false;

        public UsersGroups()
        {

        }
        public UsersGroups(int p_iClientId, UserLogin oLogin, IConfiguration _configuration, ConnectionStrings connStrings)
        {
            connectionStrings = connStrings;
            m_sConnectionString = oLogin.objRiskmasterDatabase.ConnectionString;
            m_iClientId = p_iClientId;
            m_userLogin = oLogin;
            m_bIsOracle = DbFactory.IsOracleDatabase(m_sConnectionString);
            configuration = _configuration;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_objRequest"></param>
        /// <param name="requestParams"></param>
        /// <param name="objUserLogin"></param>
        /// <returns></returns>
        public async Task<SystemUserList> GetUserList(SystemUserRequest p_objRequest, Dictionary<string, string> requestParams, UserLogin objUserLogin)
        {
            string objTempNode = null;
            StringBuilder sbSql = null;
            LocalCache objCache = null;
            string sDSNno = string.Empty;
            List<UserList> objTempList = null;
            List<int> objUserId = null;
            string sDatabaseName = string.Empty;
            string sSecDSN = RMConfigurationManager.GetAppSetting(configuration, "ConnectionStrings:RMXSecurity").ToString();
            string sSQL = "";
            string sName = "";
            string sFirstName = "";
            string sLastName = "";
            string sParentForm = "";
            string LookupString = " ";
            string filterKey = string.Empty;
            string filtervalue = string.Empty;
            string sTmpUserId = "";
            bool bAllowGlobalPeek = false;
            string users = string.Empty;
            string sRecordsPerPage = string.Empty;
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            Dictionary<string, object> sqlParameters2 = new Dictionary<string, object>();
            bool bRestrictDiariesFlag = false;
            string sRestrictDiaries = string.Empty;
            string sSql = string.Empty;
            int iRecordId = 0;
            string strcustomizedUserId = string.Empty;
            string strcustomizedUserIdCommaSep = string.Empty;
            string label = string.Empty;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            string subordinatesLoginNameForLoggedInUser = string.Empty;
            SystemUserList objSystemUserList = new SystemUserList();
            dynamic objDynamicUserList;
            if (string.IsNullOrEmpty(p_objRequest.View))
                p_objRequest.View = "user";
            try
            {
                objTempList = new List<UserList>();
                sParentForm = p_objRequest.ParentForm;
                foreach (var filterPair in requestParams.Where(x => x.Key.Contains("filter")))
                {
                    filterKey = filterPair.Key.Split(new string[] { "|^|" }, StringSplitOptions.RemoveEmptyEntries).First();
                    if (!string.IsNullOrEmpty(filterKey) && !string.IsNullOrEmpty(filterPair.Value))
                    {
                        LookupString = filterPair.Value;
                    }
                }

                sSQL = "SELECT OS.GROUP_ID, OS.GROUP_NAME, OS.RESTRICTDIARIES_FLAG FROM ORG_SECURITY OS  WHERE OS.GROUP_ID IN (SELECT GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID = (SELECT SUPER_GROUP_ID FROM GROUP_MAP WHERE DELETED_FLAG != -1 AND GROUP_ID = " + objUserLogin.BESGroupId + "))";
                using (DbReader objReader = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {
                    while (objReader.Read())
                    {
                        sRestrictDiaries = Conversion.ConvertObjToStr(objReader.GetValue("RESTRICTDIARIES_FLAG"));
                        if (!string.IsNullOrEmpty(sRestrictDiaries) && sRestrictDiaries.Equals("1"))
                        {
                            bRestrictDiariesFlag = true;
                        }
                    }
                }

                p_objRequest.OptionFlag = (sParentForm == "creatediary" || sParentForm == "autodiarysetup" || sParentForm == "enhancednotes" || sParentForm == "emaildocs" || sParentForm == "email-doc" || sParentForm == "weblinksetup") ?
                    "1" : "0";
                objTempNode = p_objRequest.ParentForm;
                sbSql = new StringBuilder();
                sqlParameters.Add("p_lDSNId", objUserLogin.objRiskmasterDatabase.DataSourceId.ToString());
                if (sParentForm == "peekdiary")
                {
                    sTmpUserId = " " + objUserLogin.UserId + " ";
                    UserGroupsHelper userGroupsHelper = new UserGroupsHelper();
                    bAllowGlobalPeek = Conversion.ConvertLongToBool(userGroupsHelper.GetSingleLong("ALLOW_GLOBAL_PEEK", "SYS_PARMS", "", objUserLogin.objRiskmasterDatabase.ConnectionString), m_iClientId);
                    sbSql = new StringBuilder();
                    sbSql.Append("SELECT DISTINCT USER_DETAILS_TABLE.USER_ID,LOGIN_NAME,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME,EMAIL_ADDR ");
                    sbSql.Append("FROM USER_DETAILS_TABLE,USER_TABLE");
                    sbSql.Append(" WHERE USER_DETAILS_TABLE.USER_ID = USER_TABLE.USER_ID");
                    sbSql.Append(" AND USER_DETAILS_TABLE.DSNID = ( ~p_lDSNId~ )");
                    sqlParameters.Add("p_lLoginUser", objUserLogin.UserId);
                    sbSql.Append(" AND USER_DETAILS_TABLE.USER_ID <>( ~p_lLoginUser~ )");

                    if (!bAllowGlobalPeek)
                    {
                        subordinatesLoginNameForLoggedInUser = CommonFunctions.GetSubForLoggedInUser(sSecDSN, objUserLogin.UserId.ToString(), m_iClientId, objUserLogin.objRiskmasterDatabase.DataSourceId);
                        sbSql.AppendFormat(" AND USER_DETAILS_TABLE.LOGIN_NAME IN ('{0}')", subordinatesLoginNameForLoggedInUser.Replace(",", "','"));
                    }
                }
                else
                {
                    sbSql = new StringBuilder();
                    sbSql.Append(" SELECT USER_DETAILS_TABLE.USER_ID,USER_DETAILS_TABLE.LOGIN_NAME,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME,EMAIL_ADDR FROM USER_DETAILS_TABLE, USER_TABLE");
                    sbSql.Append(" WHERE DSNID= ~p_lDSNId~");
                    sbSql.Append(" AND USER_TABLE.USER_ID <> 0 AND USER_DETAILS_TABLE.USER_ID = USER_TABLE.USER_ID");
                }
                if (sParentForm == "email-doc" || sParentForm == "emaildocs")
                {
                    if (DbFactory.IsOracleDatabase(objUserLogin.objRiskmasterDatabase.ConnectionString))
                    {
                        sbSql.Append(" AND USER_TABLE.EMAIL_ADDR is not null");
                    }
                    else
                    {
                        sbSql.Append(" AND USER_TABLE.EMAIL_ADDR <> ''");
                    }
                }
                if (LookupString != "")
                {
                    if (DbFactory.IsOracleDatabase(objUserLogin.objRiskmasterDatabase.ConnectionString))
                    {
                        switch (filterKey)
                        {
                            case "loginName":
                                sbSql.Append("  AND (UPPER(USER_DETAILS_TABLE.LOGIN_NAME) LIKE '%' || UPPER(~p_sLookupString~) || '%' )");
                                break;
                            case "name":
                                sbSql.Append("  AND (UPPER(USER_TABLE.LAST_NAME||','||USER_TABLE.FIRST_NAME) LIKE '%' || UPPER(~p_sLookupString~) || '%' )");
                                break;
                            case "lastName":
                                sbSql.Append("  AND (UPPER(USER_TABLE.LAST_NAME) LIKE '%' || UPPER(~p_sLookupString~) || '%' )");
                                break;
                            case "firstName":
                                sbSql.Append("  AND (UPPER(USER_TABLE.FIRST_NAME) LIKE '%' || UPPER(~p_sLookupString~) || '%' )");
                                break;
                            case "userType":
                                UserGroupsHelper userGroupsHelper = new UserGroupsHelper();
                                userGroupsHelper.GetUserTypeId(objUserLogin, LookupString, ref objUserId);
                                sbSql.Append("  AND (");
                                if (objUserId.Count > 0)
                                {
                                    foreach (int uId in objUserId)
                                    {
                                        sbSql.Append("  USER_DETAILS_TABLE.USER_ID = " + uId + " OR");
                                    }
                                    sbSql.Remove(sbSql.Length - 2, 2);
                                }
                                else
                                    sbSql.Append("  USER_DETAILS_TABLE.USER_ID = NULL");

                                sbSql.Append(")");
                                break;
                            case "text":
                                break;
                            default:
                                break;
                        }
                    }
                    else
                    {
                        switch (filterKey)
                        {
                            case "loginName":
                                sbSql.Append("  AND (USER_DETAILS_TABLE.LOGIN_NAME LIKE '%' + ~p_sLookupString~ + '%' )");
                                break;
                            case "name":
                                sbSql.Append("  AND (USER_TABLE.LAST_NAME+','+USER_TABLE.FIRST_NAME LIKE '%' + ~p_sLookupString~ + '%' )");
                                break;
                            case "lastName":
                                sbSql.Append("  AND (USER_TABLE.LAST_NAME LIKE '%' + ~p_sLookupString~ + '%' )");
                                break;
                            case "firstName":
                                sbSql.Append("  AND (USER_TABLE.FIRST_NAME LIKE '%' + ~p_sLookupString~ + '%' )");
                                break;
                            case "userType":
                                UserGroupsHelper userGroupsHelper = new UserGroupsHelper();
                                userGroupsHelper.GetUserTypeId(objUserLogin, LookupString, ref objUserId);
                                sbSql.Append("  AND (");
                                if (objUserId.Count > 0)
                                {
                                    foreach (int uId in objUserId)
                                    {
                                        sbSql.Append("  USER_DETAILS_TABLE.USER_ID = " + uId + " OR");
                                    }
                                    sbSql.Remove(sbSql.Length - 2, 2);
                                }
                                else
                                    sbSql.Append("  USER_DETAILS_TABLE.USER_ID = NULL");

                                sbSql.Append(")");
                                break;
                            case "text":
                                break;
                            default:
                                break;
                        }
                    }
                    sqlParameters.Add("p_sLookupString", LookupString);
                }

                else if (p_objRequest.LookupString != "")
                {
                    if (DbFactory.IsOracleDatabase(objUserLogin.objRiskmasterDatabase.ConnectionString))
                    {
                        sbSql.Append("  AND (UPPER(USER_TABLE.LAST_NAME) LIKE '%' || UPPER(~p_sLookupString~) || '%' ");
                        sbSql.Append(" OR UPPER(USER_TABLE.FIRST_NAME) LIKE '%' || UPPER(~p_sLookupString~) || '%' ");
                        sbSql.Append(")");
                    }
                    else
                    {
                        sbSql.Append("  AND (USER_TABLE.LAST_NAME LIKE '%' + ~p_sLookupString~ + '%' ");
                        sbSql.Append(" OR USER_TABLE.FIRST_NAME LIKE '%' + ~p_sLookupString~ + '%' ");
                        sbSql.Append(")");
                    }
                    sqlParameters.Add("p_sLookupString", p_objRequest.LookupString);
                }

                sbSql.Append(" ORDER BY USER_DETAILS_TABLE.USER_ID");

                objSystemUserList.List = new List<UserList>();
                objSystemUserList.Group = new List<Group>();
                StringBuilder sbUserIDs = new StringBuilder();
                List<string> oListUserIDs = new List<string>();

                if (string.Compare(p_objRequest.IsFavorite, "False") == 0)
                {
                    dictParams.Clear();
                    sSql = string.Empty;
                    iRecordId = Utilities.GetNextUID(objUserLogin.objRiskmasterDatabase.ConnectionString, "CUSTOM_USER_LIST", m_iClientId);
                    sSql = string.Format("INSERT INTO CUSTOM_USER_LIST(CUST_USR_ROWID,USER_ID,CUSTOM_USER_ID) VALUES({0},{1},{2})", "~CUST_USR_ROWID~", "~USER_ID~", "~CUSTOM_USER_ID~");
                    dictParams.Add("CUST_USR_ROWID", iRecordId.ToString());
                    dictParams.Add("USER_ID", objUserLogin.UserId);
                    dictParams.Add("CUSTOM_USER_ID", Convert.ToInt32(p_objRequest.UserId));
                    DbFactory.ExecuteNonQuery(objUserLogin.objRiskmasterDatabase.ConnectionString, sSql, dictParams);
                }

                else if (string.Compare(p_objRequest.IsFavorite, "True") == 0)
                {
                    dictParams.Clear();
                    sSql = string.Empty;
                    sSql = string.Format("DELETE FROM CUSTOM_USER_LIST WHERE USER_ID ={0} AND CUSTOM_USER_ID = {1} ", "~USER_ID~", "~CUSTOM_USER_ID~");
                    dictParams.Add("USER_ID", objUserLogin.UserId);
                    dictParams.Add("CUSTOM_USER_ID", Convert.ToInt32(p_objRequest.UserId));
                    DbFactory.ExecuteNonQuery(objUserLogin.objRiskmasterDatabase.ConnectionString, sSql, dictParams);
                }

                if ((string.Compare(p_objRequest.View, "user") == 0) || (string.Compare(p_objRequest.View, "myuser") == 0))
                {
                    dictParams.Clear();
                    sSql = string.Empty;
                    sSql = string.Format("SELECT CUSTOM_USER_ID from CUSTOM_USER_LIST where USER_ID ={0}", "~USER_ID~");
                    dictParams.Add("USER_ID", objUserLogin.UserId);

                    using (DbReader objRead = DbFactory.ExecuteReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSql.ToString(), dictParams))
                    {
                        while (objRead.Read())
                        {
                            strcustomizedUserId = Convert.ToString(objRead.GetValue("CUSTOM_USER_ID")).Trim();
                            strcustomizedUserIdCommaSep += strcustomizedUserId + ",";
                        }
                        if (!string.IsNullOrEmpty(strcustomizedUserIdCommaSep))
                            strcustomizedUserIdCommaSep = strcustomizedUserIdCommaSep.Remove(strcustomizedUserIdCommaSep.LastIndexOf(','), 1);
                    }
                }

                if (string.Compare(p_objRequest.View, "user") == 0)
                {
                    using (DbReader objReader = DbFactory.ExecuteReader(sSecDSN, sbSql.ToString(), sqlParameters))
                    {
                        while (objReader.Read())
                        {
                            string[] words = null;
                            string sGroupNameAndId = "";
                            UserList objSystemUser = new UserList();
                            sFirstName = objReader.GetValue("FIRST_NAME").ToString();
                            sLastName = objReader.GetValue("LAST_NAME").ToString();

                            sName = sLastName + "," + sFirstName;
                            if (sFirstName == "")
                            {
                                sName = sLastName;
                            }
                            else if (sLastName == "")
                            {
                                sName = sFirstName;
                            }
                            int sUserID = Conversion.ConvertObjToInt(objReader.GetValue("USER_ID"), m_iClientId);
                            objSystemUser.UserID = sUserID;
                            objSystemUser.IsFavorite = strcustomizedUserIdCommaSep.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                                       .Select(x => int.Parse(x.Trim()))
                                                       .Contains(Convert.ToInt32(sUserID)) ? true : false;
                            objSystemUser.LoginName = objReader.GetValue("LOGIN_NAME").ToString();
                            objSystemUser.Name = sName;
                            objSystemUser.FirstName = sFirstName;
                            objSystemUser.LastName = sLastName;
                            UserGroupsHelper userGroupsHelper = new UserGroupsHelper();
                            sGroupNameAndId = userGroupsHelper.GetGroupDetail(sUserID, objUserLogin);
                            if (sGroupNameAndId != "")
                            {
                                words = sGroupNameAndId.Split('|');
                                objSystemUser.GroupName = words[1];
                                objSystemUser.GroupID = Conversion.ConvertStrToInteger(words[0]);
                            }
                            else
                            {
                                objSystemUser.GroupName = "";
                                objSystemUser.GroupID = 0;
                            }
                            objSystemUser.Email = objReader.GetValue("EMAIL_ADDR").ToString();
                            objSystemUserList.List.Add(objSystemUser);
                        }
                    }
                }

                else if (string.Compare(p_objRequest.View, "myuser") == 0)
                {
                    using (DbReader objReader = DbFactory.ExecuteReader(sSecDSN, sbSql.ToString(), sqlParameters))
                    {
                        while (objReader.Read())
                        {
                            string[] words = null;
                            string sGroupNameAndId = "";
                            UserList objSystemUser = new UserList();

                            sFirstName = Convert.ToString(objReader.GetValue("FIRST_NAME"));
                            sLastName = Convert.ToString(objReader.GetValue("LAST_NAME"));

                            sName = sLastName + "," + sFirstName;
                            if (string.IsNullOrEmpty(sFirstName))
                            {
                                sName = sLastName;
                            }
                            else if (string.IsNullOrEmpty(sLastName))
                            {
                                sName = sFirstName;
                            }
                            int sUserID = Conversion.ConvertObjToInt(objReader.GetValue("USER_ID"), m_iClientId);
                            objSystemUser.UserID = sUserID;
                            objSystemUser.IsFavorite = strcustomizedUserIdCommaSep.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                                       .Select(x => int.Parse(x.Trim()))
                                                       .Contains(Convert.ToInt32(sUserID)) ? true : false;
                            objSystemUser.LoginName = Convert.ToString(objReader.GetValue("LOGIN_NAME"));
                            objSystemUser.Name = sName;
                            objSystemUser.FirstName = sFirstName;
                            objSystemUser.LastName = sLastName;
                            UserGroupsHelper userGroupsHelper = new UserGroupsHelper();
                            sGroupNameAndId = userGroupsHelper.GetGroupDetail(sUserID, objUserLogin);
                            if (sGroupNameAndId != "")
                            {
                                words = sGroupNameAndId.Split('|');
                                objSystemUser.GroupName = words[1];
                                objSystemUser.GroupID = Conversion.ConvertStrToInteger(words[0]);
                            }
                            else
                            {
                                objSystemUser.GroupName = "";
                                objSystemUser.GroupID = 0;
                            }
                            objSystemUser.Email = Convert.ToString(objReader.GetValue("EMAIL_ADDR"));
                            if (objSystemUser.IsFavorite.ToString() == "True")
                            {
                                objSystemUserList.List.Add(objSystemUser);
                            }
                        }
                    }
                }

                string groupName = string.Empty;
                if (objUserLogin.objRiskmasterDatabase.OrgSecFlag && bRestrictDiariesFlag)
                {
                    ArrayList alBESUsers = new ArrayList();
                    ArrayList alAdd = new ArrayList();
                    string sBESUserId = string.Empty;
                    string sSMSUserId = string.Empty;
                    sSQL = "SELECT GROUP_ID, USER_ID FROM ORG_SECURITY_USER WHERE GROUP_ID IN (SELECT GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID = (SELECT SUPER_GROUP_ID FROM GROUP_MAP WHERE DELETED_FLAG != -1 AND GROUP_ID = " + objUserLogin.BESGroupId + "))";

                    using (DbReader objReader = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                    {
                        while (objReader.Read())
                        {
                            sBESUserId = Conversion.ConvertObjToStr(objReader.GetValue("USER_ID")).Trim();
                            alBESUsers.Add(sBESUserId);
                            sSMSUserId += sBESUserId + ",";
                        }
                    }

                    foreach (UserList dUserList in objSystemUserList.List)
                    {
                        foreach (string sBESUser in alBESUsers)
                        {
                            if (dUserList.UserID.Equals(sBESUser.Trim()))
                            {
                                alAdd.Add(dUserList);
                                break;
                            }
                        }
                    }

                    (objSystemUserList.List as List<UserList>).Clear();

                    foreach (UserList sUser in alAdd)
                    {
                        (objSystemUserList.List as List<UserList>).Add(sUser);
                    }
                }

                objSystemUserList.Total = (objSystemUserList.List as List<UserList>).Count;
                objDynamicUserList = objSystemUserList;
                objSystemUserList = objDynamicUserList;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                objDynamicUserList = null;
                objTempList = null;
                sbSql = null;
                sSql = null;
                if (objCache != null)
                {
                    objCache.Dispose();
                    objCache = null;
                }
            }
            return objSystemUserList;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_objRequest"></param>
        /// <param name="requestParams"></param>
        /// <param name="objUserLogin"></param>
        /// <returns></returns>
        public async Task<SystemUserList> GetGroupList(SystemUserRequest p_objRequest, Dictionary<string, string> requestParams, UserLogin objUserLogin)
        {
            LocalCache objCache = null;
            string sDSNno = string.Empty;
            string sDatabaseName = string.Empty;
            string sSecDSN = RMConfigurationManager.GetAppSetting(configuration, "ConnectionStrings:RMXSecurity").ToString();
            string sSQL = "";
            string sParentForm = "";
            string LookupString = " ";
            string filterKey = string.Empty;
            string filtervalue = string.Empty;
            string users = string.Empty;
            string sRecordsPerPage = string.Empty;
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            Dictionary<string, object> sqlParameters2 = new Dictionary<string, object>();
            bool bRestrictDiariesFlag = false;
            string sRestrictDiaries = string.Empty;
            string sSql = string.Empty;
            string strcustomizedUserId = string.Empty;
            string strcustomizedUserIdCommaSep = string.Empty;
            string label = string.Empty;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            string subordinatesLoginNameForLoggedInUser = string.Empty;
            SystemUserList objSystemUserList = new SystemUserList();
            dynamic objDynamicUserList;
            try
            {
                sParentForm = p_objRequest.ParentForm;
                foreach (var filterPair in requestParams.Where(x => x.Key.Contains("filter")))
                {
                    filterKey = filterPair.Key.Split(new string[] { "|^|" }, StringSplitOptions.RemoveEmptyEntries).First();
                    if (!string.IsNullOrEmpty(filterKey) && !string.IsNullOrEmpty(filterPair.Value))
                    {

                        LookupString = filterPair.Value;
                    }
                }

                sSQL = "SELECT OS.GROUP_ID, OS.GROUP_NAME, OS.RESTRICTDIARIES_FLAG FROM ORG_SECURITY OS  WHERE OS.GROUP_ID IN (SELECT GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID = (SELECT SUPER_GROUP_ID FROM GROUP_MAP WHERE DELETED_FLAG != -1 AND GROUP_ID = " + objUserLogin.BESGroupId + "))";
                using (DbReader objReader = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {
                    while (objReader.Read())
                    {
                        sRestrictDiaries = Conversion.ConvertObjToStr(objReader.GetValue("RESTRICTDIARIES_FLAG"));
                        if (!string.IsNullOrEmpty(sRestrictDiaries) && sRestrictDiaries.Equals("1"))
                        {
                            bRestrictDiariesFlag = true;
                        }
                    }
                }
                if (LookupString != "")
                {
                    if (DbFactory.IsOracleDatabase(objUserLogin.objRiskmasterDatabase.ConnectionString))
                    {
                        switch (filterKey)
                        {
                            case "userType":
                            case "text":
                                p_objRequest.Lookupmode = "grouponly";
                                break;
                            default:
                                break;
                        }
                    }
                    else
                    {
                        switch (filterKey)
                        {
                            case "userType":
                            case "text":
                                p_objRequest.Lookupmode = "grouponly";
                                break;
                            default:
                                break;
                        }
                    }
                }
                objSystemUserList.List = new List<UserList>();
                objSystemUserList.Group = new List<Group>();
                StringBuilder sbUserIDs = new StringBuilder();
                List<string> oListUserIDs = new List<string>();

                string groupName = string.Empty;
                if (objUserLogin.objRiskmasterDatabase.OrgSecFlag && bRestrictDiariesFlag)
                {

                    ArrayList alBESUsers = new ArrayList();
                    ArrayList alAdd = new ArrayList();
                    string sBESUserId = string.Empty;
                    string sSMSUserId = string.Empty;
                    sSQL = "SELECT GROUP_ID, USER_ID FROM ORG_SECURITY_USER WHERE GROUP_ID IN (SELECT GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID = (SELECT SUPER_GROUP_ID FROM GROUP_MAP WHERE DELETED_FLAG != -1 AND GROUP_ID = " + objUserLogin.BESGroupId + "))";

                    using (DbReader objReader = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                    {
                        while (objReader.Read())
                        {
                            sBESUserId = Conversion.ConvertObjToStr(objReader.GetValue("USER_ID")).Trim();
                            alBESUsers.Add(sBESUserId);
                            sSMSUserId += sBESUserId + ",";
                        }
                    }

                    sSMSUserId = sSMSUserId.Substring(0, sSMSUserId.Length - 1);
                    sSQL = "SELECT DISTINCT USER_GROUPS.GROUP_ID,USER_GROUPS.GROUP_NAME  FROM USER_GROUPS,USER_MEMBERSHIP WHERE USER_MEMBERSHIP.GROUP_ID= USER_GROUPS.GROUP_ID AND USER_MEMBERSHIP.USER_ID in (" + sSMSUserId + ") ";

                    using (DbReader objReader = DbFactory.ExecuteReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                    {
                        while (objReader.Read())
                        {
                            Group objGroupName = new Group();
                            objGroupName.GroupID = Conversion.ConvertStrToInteger(objReader.GetValue("GROUP_ID").ToString().Trim());
                            objGroupName.GroupName = objReader.GetValue("GROUP_NAME").ToString().Trim();
                            objSystemUserList.Group.Add(objGroupName);
                        }
                    }
                }
                else
                {
                    if (p_objRequest.Lookupmode == "grouponly" && !string.IsNullOrEmpty(LookupString))
                    {
                        if (DbFactory.IsOracleDatabase(objUserLogin.objRiskmasterDatabase.ConnectionString))
                        {
                            sSQL = "SELECT GROUP_ID,GROUP_NAME FROM USER_GROUPS WHERE UPPER(GROUP_NAME) LIKE '%' || ~p_sLookupString~ || '%'  ";
                            sqlParameters2.Add("p_sLookupString", LookupString.ToUpper());
                        }
                        else
                        {
                            sSQL = "SELECT GROUP_ID,GROUP_NAME FROM USER_GROUPS WHERE GROUP_NAME LIKE '%' + ~p_sLookupString~ + '%'  ";
                            sqlParameters2.Add("p_sLookupString", LookupString);
                        }
                        using (DbReader objReader = DbFactory.ExecuteReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL, sqlParameters2))
                        {
                            while (objReader.Read())
                            {
                                Group objGroupName = new Group();
                                objGroupName.GroupID = Conversion.ConvertStrToInteger(objReader.GetValue("GROUP_ID").ToString().Trim());
                                objGroupName.GroupName = objReader.GetValue("GROUP_NAME").ToString().Trim();
                                objSystemUserList.Group.Add(objGroupName);
                            }
                        }
                    }
                    else
                    {
                        sSQL = "SELECT GROUP_ID,GROUP_NAME FROM USER_GROUPS";
                        using (DbReader objReader = DbFactory.ExecuteReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                        {
                            while (objReader.Read())
                            {
                                Group objGroupName = new Group();
                                objGroupName.GroupID = Conversion.ConvertStrToInteger(objReader.GetValue("GROUP_ID").ToString().Trim());
                                objGroupName.GroupName = objReader.GetValue("GROUP_NAME").ToString().Trim();
                                objSystemUserList.Group.Add(objGroupName);
                            }
                        }
                    }
                }
                objDynamicUserList = objSystemUserList;
                objSystemUserList.Total = objSystemUserList.Group.Count;
                objDynamicUserList.List = objSystemUserList.Group.ToList();
                objSystemUserList = objDynamicUserList;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                objDynamicUserList = null;
                sSql = null;
                if (objCache != null)
                {
                    objCache.Dispose();
                    objCache = null;
                }
            }
            return objSystemUserList;
        }

    }
}
