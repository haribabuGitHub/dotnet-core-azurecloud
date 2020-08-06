// <copyright file="UsersGroups.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.CodesAPI.UserGroupList
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Claims.Application.CodeList.Helpers;
    using Claims.CodesAPI.Models;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// UsersGroups Implements IUsersGroups.
    /// </summary>
    public class UsersGroups : IUsersGroups
    {
        protected UserLogin m_userLogin;
        private IConfiguration configuration;
        private ConnectionStrings connectionStrings;
        Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
        private string m_sConnectionString = string.Empty;
        private int m_iClientId = 0;
        public int DedTransType = 0;
        public bool DedTransTrue = false;
        private bool m_bIsOracle = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersGroups"/> class.
        /// Default Constructor.
        /// </summary>
        public UsersGroups()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersGroups"/> class.
        /// UsersGroups.
        /// </summary>
        /// <param name="p_iClientId">p_iClientId.</param>
        /// <param name="oLogin">oLogin.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connStrings">connStrings.</param>
        public UsersGroups(int p_iClientId, UserLogin oLogin, IConfiguration configuration, ConnectionStrings connStrings)
        {
            this.connectionStrings = connStrings;
            this.m_sConnectionString = oLogin.objRiskmasterDatabase.ConnectionString;
            this.m_iClientId = p_iClientId;
            this.m_userLogin = oLogin;
            this.m_bIsOracle = DbFactory.IsOracleDatabase(this.m_sConnectionString);
            this.configuration = configuration;
        }

        /// <summary>
        /// Get User List.
        /// </summary>
        /// <param name="p_objRequest">p_objRequest.</param>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <returns>SystemUserList.</returns>
        public SystemUserList<List<UserList>> GetUserList(SystemUserRequest p_objRequest, Dictionary<string, string> requestParams, UserLogin objUserLogin)
        {
            string objTempNode = null;
            StringBuilder sbSql = null;
            LocalCache objCache = null;
            List<UserList> objTempList = null;
            List<int> objUserId = null;
            string secDSN = this.connectionStrings.RMXSecurity.ToString();
            string sSQL = string.Empty;
            string name = string.Empty;
            string firstName = string.Empty;
            string lastName = string.Empty;
            string parentForm = string.Empty;
            string lookupString = string.Empty;
            string filterKey = string.Empty;
            string filtervalue = string.Empty;
            string tmpUserId = string.Empty;
            bool isAllowGlobalPeek = false;
            string users = string.Empty;
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            Dictionary<string, object> sqlParameters2 = new Dictionary<string, object>();
            bool bRestrictDiariesFlag = false;
            string restrictDiaries = string.Empty;
            string sSql = string.Empty;
            int iRecordId = 0;
            string strcustomizedUserId = string.Empty;
            string strcustomizedUserIdCommaSep = string.Empty;
            string label = string.Empty;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            string subordinatesLoginNameForLoggedInUser = string.Empty;
            SystemUserList<List<UserList>> objSystemUserList = new SystemUserList<List<UserList>>();
            string filterString = "loginName,name,lastName,firstName,userType,text";
            if (string.IsNullOrEmpty(p_objRequest.View))
            {
                p_objRequest.View = "user";
            }

            try
            {
                UserGroupsHelper userGroupsHelper = new UserGroupsHelper();
                objTempList = new List<UserList>();
                parentForm = p_objRequest.ParentForm;
                lookupString = userGroupsHelper.GetFilterString(requestParams, filterString, out filterKey);
                sSQL = "SELECT OS.GROUP_ID, OS.GROUP_NAME, OS.RESTRICTDIARIES_FLAG FROM ORG_SECURITY OS  WHERE OS.GROUP_ID IN (SELECT GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID = (SELECT SUPER_GROUP_ID FROM GROUP_MAP WHERE DELETED_FLAG != -1 AND GROUP_ID = " + objUserLogin.BESGroupId + "))";
                using (DbReader objReader = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {
                    while (objReader.Read())
                    {
                        restrictDiaries = Conversion.ConvertObjToStr(objReader.GetValue("RESTRICTDIARIES_FLAG"));
                        if (!string.IsNullOrEmpty(restrictDiaries) && restrictDiaries.Equals("1"))
                        {
                            bRestrictDiariesFlag = true;
                        }
                    }
                }

                p_objRequest.OptionFlag = (parentForm == "creatediary" || parentForm == "autodiarysetup" || parentForm == "enhancednotes" || parentForm == "emaildocs" || parentForm == "email-doc" || parentForm == "weblinksetup") ?
                    "1" : "0";
                objTempNode = p_objRequest.ParentForm;
                sbSql = new StringBuilder();
                sqlParameters.Add("p_lDSNId", objUserLogin.objRiskmasterDatabase.DataSourceId.ToString());
                if (parentForm == "peekdiary")
                {
                    tmpUserId = " " + objUserLogin.UserId + " ";
                    userGroupsHelper = new UserGroupsHelper();
                    isAllowGlobalPeek = Conversion.ConvertLongToBool(userGroupsHelper.GetSingleLong("ALLOW_GLOBAL_PEEK", "SYS_PARMS", string.Empty, objUserLogin.objRiskmasterDatabase.ConnectionString), this.m_iClientId);
                    sbSql = new StringBuilder();
                    sbSql.Append("SELECT DISTINCT USER_DETAILS_TABLE.USER_ID,LOGIN_NAME,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME,EMAIL_ADDR ");
                    sbSql.Append("FROM USER_DETAILS_TABLE,USER_TABLE");
                    sbSql.Append(" WHERE USER_DETAILS_TABLE.USER_ID = USER_TABLE.USER_ID");
                    sbSql.Append(" AND USER_DETAILS_TABLE.DSNID = ( ~p_lDSNId~ )");
                    sqlParameters.Add("p_lLoginUser", objUserLogin.UserId);
                    sbSql.Append(" AND USER_DETAILS_TABLE.USER_ID <>( ~p_lLoginUser~ )");

                    if (!isAllowGlobalPeek)
                    {
                        subordinatesLoginNameForLoggedInUser = CommonFunctions.GetSubForLoggedInUser(secDSN, objUserLogin.UserId.ToString(), this.m_iClientId, objUserLogin.objRiskmasterDatabase.DataSourceId);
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

                if (parentForm == "email-doc" || parentForm == "emaildocs")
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

                if (!string.IsNullOrEmpty(lookupString))
                {
                    if (DbFactory.IsOracleDatabase(objUserLogin.objRiskmasterDatabase.ConnectionString))
                    {
                        switch (filterKey)
                        {
                            case "loginname":
                                sbSql.Append("  AND (UPPER(USER_DETAILS_TABLE.LOGIN_NAME) LIKE '%' || UPPER(~p_sLookupString~) || '%' )");
                                break;
                            case "name":
                                sbSql.Append("  AND (UPPER(USER_TABLE.LAST_NAME||','||USER_TABLE.FIRST_NAME) LIKE '%' || UPPER(~p_sLookupString~) || '%' )");
                                break;
                            case "lastname":
                                sbSql.Append("  AND (UPPER(USER_TABLE.LAST_NAME) LIKE '%' || UPPER(~p_sLookupString~) || '%' )");
                                break;
                            case "firstname":
                                sbSql.Append("  AND (UPPER(USER_TABLE.FIRST_NAME) LIKE '%' || UPPER(~p_sLookupString~) || '%' )");
                                break;
                            case "usertype":
                                userGroupsHelper = new UserGroupsHelper();
                                userGroupsHelper.GetUserTypeId(objUserLogin, lookupString, ref objUserId);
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
                                {
                                    sbSql.Append("  USER_DETAILS_TABLE.USER_ID = NULL");
                                }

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
                            case "loginname":
                                sbSql.Append("  AND (USER_DETAILS_TABLE.LOGIN_NAME LIKE '%' + ~p_sLookupString~ + '%' )");
                                break;
                            case "name":
                                sbSql.Append("  AND (USER_TABLE.LAST_NAME+','+USER_TABLE.FIRST_NAME LIKE '%' + ~p_sLookupString~ + '%' )");
                                break;
                            case "lastname":
                                sbSql.Append("  AND (USER_TABLE.LAST_NAME LIKE '%' + ~p_sLookupString~ + '%' )");
                                break;
                            case "firstname":
                                sbSql.Append("  AND (USER_TABLE.FIRST_NAME LIKE '%' + ~p_sLookupString~ + '%' )");
                                break;
                            case "usertype":
                                userGroupsHelper = new UserGroupsHelper();
                                userGroupsHelper.GetUserTypeId(objUserLogin, lookupString, ref objUserId);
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
                                {
                                    sbSql.Append("  USER_DETAILS_TABLE.USER_ID = NULL");
                                }

                                sbSql.Append(")");
                                break;
                            case "text":
                                break;
                            default:
                                break;
                        }
                    }

                    sqlParameters.Add("p_sLookupString", lookupString);
                }
                else if (!string.IsNullOrEmpty(p_objRequest.LookupString))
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
                StringBuilder sbUserIDs = new StringBuilder();
                List<string> oListUserIDs = new List<string>();

                if (string.Compare(p_objRequest.IsFavorite, "False") == 0)
                {
                    dictParams.Clear();
                    sSql = string.Empty;
                    iRecordId = Utilities.GetNextUID(objUserLogin.objRiskmasterDatabase.ConnectionString, "CUSTOM_USER_LIST", this.m_iClientId);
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
                        {
                            strcustomizedUserIdCommaSep = strcustomizedUserIdCommaSep.Remove(strcustomizedUserIdCommaSep.LastIndexOf(','), 1);
                        }
                    }
                }

                if (string.Compare(p_objRequest.View, "user") == 0)
                {
                    using (DbReader objReader = DbFactory.ExecuteReader(secDSN, sbSql.ToString(), sqlParameters))
                    {
                        while (objReader.Read())
                        {
                            string[] words = null;
                            string sGroupNameAndId = "";
                            UserList objSystemUser = new UserList();
                            firstName = objReader.GetValue("FIRST_NAME").ToString();
                            lastName = objReader.GetValue("LAST_NAME").ToString();

                            name = lastName + "," + firstName;
                            if (string.IsNullOrEmpty(firstName))
                            {
                                name = lastName;
                            }
                            else if (lastName == "")
                            {
                                name = firstName;
                            }

                            int sUserID = Conversion.ConvertObjToInt(objReader.GetValue("USER_ID"), this.m_iClientId);
                            objSystemUser.Id = sUserID;
                            objSystemUser.IsFavorite = strcustomizedUserIdCommaSep.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                                       .Select(x => int.Parse(x.Trim()))
                                                       .Contains(Convert.ToInt32(sUserID)) ? true : false;
                            objSystemUser.LoginName = objReader.GetValue("LOGIN_NAME").ToString();
                            objSystemUser.Name = name;
                            objSystemUser.FirstName = firstName;
                            objSystemUser.LastName = lastName;
                            userGroupsHelper = new UserGroupsHelper();
                            sGroupNameAndId = userGroupsHelper.GetGroupDetail(sUserID, objUserLogin);
                            if (!string.IsNullOrEmpty(sGroupNameAndId))
                            {
                                words = sGroupNameAndId.Split('|');
                                objSystemUser.GroupName = words[1];
                                objSystemUser.GroupId = Conversion.ConvertStrToInteger(words[0]);
                            }
                            else
                            {
                                objSystemUser.GroupName = string.Empty;
                                objSystemUser.GroupId = 0;
                            }

                            objSystemUser.Email = objReader.GetValue("EMAIL_ADDR").ToString();
                            objSystemUser.Type = "user";
                            objSystemUserList.List.Add(objSystemUser);
                        }
                    }
                }
                else if (string.Compare(p_objRequest.View, "myuser") == 0)
                {
                    using (DbReader objReader = DbFactory.ExecuteReader(secDSN, sbSql.ToString(), sqlParameters))
                    {
                        while (objReader.Read())
                        {
                            string[] words = null;
                            string sGroupNameAndId = string.Empty;
                            UserList objSystemUser = new UserList();

                            firstName = Convert.ToString(objReader.GetValue("FIRST_NAME"));
                            lastName = Convert.ToString(objReader.GetValue("LAST_NAME"));

                            name = lastName + "," + firstName;
                            if (string.IsNullOrEmpty(firstName))
                            {
                                name = lastName;
                            }
                            else if (string.IsNullOrEmpty(lastName))
                            {
                                name = firstName;
                            }

                            int sUserID = Conversion.ConvertObjToInt(objReader.GetValue("USER_ID"), this.m_iClientId);
                            objSystemUser.Id = sUserID;
                            objSystemUser.IsFavorite = strcustomizedUserIdCommaSep.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                                       .Select(x => int.Parse(x.Trim()))
                                                       .Contains(Convert.ToInt32(sUserID)) ? true : false;
                            objSystemUser.LoginName = Convert.ToString(objReader.GetValue("LOGIN_NAME"));
                            objSystemUser.Name = name;
                            objSystemUser.FirstName = firstName;
                            objSystemUser.LastName = lastName;
                            userGroupsHelper = new UserGroupsHelper();
                            sGroupNameAndId = userGroupsHelper.GetGroupDetail(sUserID, objUserLogin);
                            if (!string.IsNullOrEmpty(sGroupNameAndId))
                            {
                                words = sGroupNameAndId.Split('|');
                                objSystemUser.GroupName = words[1];
                                objSystemUser.GroupId = Conversion.ConvertStrToInteger(words[0]);
                            }
                            else
                            {
                                objSystemUser.GroupName = "";
                                objSystemUser.GroupId = 0;
                            }

                            objSystemUser.Type = "user";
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
                            if (dUserList.Id.Equals(sBESUser.Trim()))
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
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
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
        /// GetGroupList.
        /// </summary>
        /// <param name="p_objRequest">p_objRequest</param>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <returns>SystemGroupList.</returns>
        public SystemUserList<List<Group>> GetGroupList(SystemUserRequest p_objRequest, Dictionary<string, string> requestParams, UserLogin objUserLogin)
        {
            LocalCache objCache = null;
            string secDSN = this.connectionStrings.RMXSecurity.ToString();
            string sSQL = string.Empty;
            string parentForm = string.Empty;
            string lookupString = string.Empty;
            string filterKey = string.Empty;
            string filtervalue = string.Empty;
            string users = string.Empty;
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            Dictionary<string, object> sqlParameters2 = new Dictionary<string, object>();
            bool bRestrictDiariesFlag = false;
            string restrictDiaries = string.Empty;
            string sSql = string.Empty;
            string strcustomizedUserId = string.Empty;
            string strcustomizedUserIdCommaSep = string.Empty;
            string label = string.Empty;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            string subordinatesLoginNameForLoggedInUser = string.Empty;
            SystemUserList<List<Group>> objSystemUserList = new SystemUserList<List<Group>>();
            string filterString = "userType,text";
            try
            {
                parentForm = p_objRequest.ParentForm;
                UserGroupsHelper userGroupsHelper = new UserGroupsHelper();
                lookupString = userGroupsHelper.GetFilterString(requestParams, filterString, out filterKey);

                sSQL = "SELECT OS.GROUP_ID, OS.GROUP_NAME, OS.RESTRICTDIARIES_FLAG FROM ORG_SECURITY OS  WHERE OS.GROUP_ID IN (SELECT GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID = (SELECT SUPER_GROUP_ID FROM GROUP_MAP WHERE DELETED_FLAG != -1 AND GROUP_ID = " + objUserLogin.BESGroupId + "))";
                using (DbReader objReader = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {
                    while (objReader.Read())
                    {
                        restrictDiaries = Conversion.ConvertObjToStr(objReader.GetValue("RESTRICTDIARIES_FLAG"));
                        if (!string.IsNullOrEmpty(restrictDiaries) && restrictDiaries.Equals("1"))
                        {
                            bRestrictDiariesFlag = true;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(lookupString))
                {
                    if (DbFactory.IsOracleDatabase(objUserLogin.objRiskmasterDatabase.ConnectionString))
                    {
                        switch (filterKey.ToLower())
                        {
                            case "usertype":
                            case "text":
                                p_objRequest.Lookupmode = "grouponly";
                                break;
                            default:
                                break;
                        }
                    }
                    else
                    {
                        switch (filterKey.ToLower())
                        {
                            case "usertype":
                            case "text":
                                p_objRequest.Lookupmode = "grouponly";
                                break;
                            default:
                                break;
                        }
                    }
                }

                StringBuilder sbUserIDs = new StringBuilder();
                List<string> oListUserIDs = new List<string>();
                objSystemUserList.List = new List<Group>();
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
                            objGroupName.Id = Conversion.ConvertStrToInteger(objReader.GetValue("GROUP_ID").ToString().Trim());
                            objGroupName.Name = objReader.GetValue("GROUP_NAME").ToString().Trim();
                            objGroupName.Type = "group";
                            objSystemUserList.List.Add(objGroupName);
                        }
                    }
                }
                else
                {
                    if (p_objRequest.Lookupmode == "grouponly" && !string.IsNullOrEmpty(lookupString))
                    {
                        if (DbFactory.IsOracleDatabase(objUserLogin.objRiskmasterDatabase.ConnectionString))
                        {
                            sSQL = "SELECT GROUP_ID,GROUP_NAME FROM USER_GROUPS WHERE UPPER(GROUP_NAME) LIKE '%' || ~p_sLookupString~ || '%'  ";
                            sqlParameters2.Add("p_sLookupString", lookupString.ToUpper());
                        }
                        else
                        {
                            sSQL = "SELECT GROUP_ID,GROUP_NAME FROM USER_GROUPS WHERE GROUP_NAME LIKE '%' + ~p_sLookupString~ + '%'  ";
                            sqlParameters2.Add("p_sLookupString", lookupString);
                        }

                        using (DbReader objReader = DbFactory.ExecuteReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL, sqlParameters2))
                        {
                            while (objReader.Read())
                            {
                                Group objGroupName = new Group();
                                objGroupName.Id = Conversion.ConvertStrToInteger(objReader.GetValue("GROUP_ID").ToString().Trim());
                                objGroupName.Name = objReader.GetValue("GROUP_NAME").ToString().Trim();
                                objGroupName.Type = "group";
                                objSystemUserList.List.Add(objGroupName);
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
                                objGroupName.Id = Conversion.ConvertStrToInteger(objReader.GetValue("GROUP_ID").ToString().Trim());
                                objGroupName.Name = objReader.GetValue("GROUP_NAME").ToString().Trim();
                                objGroupName.Type = "group";
                                objSystemUserList.List.Add(objGroupName);
                            }
                        }
                    }
                }

                objSystemUserList.Total = objSystemUserList.List.Count;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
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
        /// SetUserFavourate.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="sysSettings">sysSettings.</param>
        /// <param name="p_objRequest">p_objRequest.</param>
        /// <param name="clientId">clientId.</param>
        /// <returns>Boolean.</returns>
        public bool SetUserFavoriteFlag(UserLogin userLogin, SysSettings sysSettings, SystemUserRequest p_objRequest, int clientId)
        {
            string sSql = string.Empty;
            int iRecordId = 0;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                if (string.Compare(p_objRequest.IsFavorite.ToLower(), "false") == 0)
                {
                    iRecordId = Utilities.GetNextUID(userLogin.objRiskmasterDatabase.ConnectionString, "CUSTOM_USER_LIST", clientId);
                    sSql = string.Format("INSERT INTO CUSTOM_USER_LIST(CUST_USR_ROWID,USER_ID,CUSTOM_USER_ID) VALUES({0},{1},{2})", "~CUST_USR_ROWID~", "~USER_ID~", "~CUSTOM_USER_ID~");
                    dictParams.Add("CUST_USR_ROWID", iRecordId.ToString());
                    dictParams.Add("USER_ID", userLogin.UserId);
                    dictParams.Add("CUSTOM_USER_ID", Convert.ToInt32(p_objRequest.UserId));
                    DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSql, dictParams);
                    return true;
                }
                else if (string.Compare(p_objRequest.IsFavorite.ToLower(), "true") == 0)
                {
                    sSql = string.Empty;
                    sSql = string.Format("DELETE FROM CUSTOM_USER_LIST WHERE USER_ID ={0} AND CUSTOM_USER_ID = {1} ", "~USER_ID~", "~CUSTOM_USER_ID~");
                    dictParams.Add("USER_ID", userLogin.UserId);
                    dictParams.Add("CUSTOM_USER_ID", Convert.ToInt32(p_objRequest.UserId));
                    DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSql, dictParams);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                sSql = null;
            }
        }

        /// <summary>
        /// DeleteCustomUser.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="sysSettings">sysSettings.</param>
        /// <param name="p_objRequest">p_objRequest.</param>
        /// <param name="clientId">clientId.</param>
        /// <returns>Boolean.</returns>
        public bool DeleteCustomUser(UserLogin userLogin, SysSettings sysSettings, SystemUserRequest p_objRequest, int clientId)
        {
            string sSql = string.Empty;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            int recordCount = 0;
            try
            {
                sSql = string.Format("SELECT COUNT(*) as COUNTUSER FROM CUSTOM_USER_LIST WHERE USER_ID ={0} AND CUSTOM_USER_ID = {1} ", "~USER_ID~", "~CUSTOM_USER_ID~");
                dictParams.Add("USER_ID", userLogin.UserId);
                dictParams.Add("CUSTOM_USER_ID", Convert.ToInt32(p_objRequest.UserId));

                recordCount = Convert.ToInt32(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, sSql, dictParams));

                if (recordCount > 0)
                {
                    sSql = string.Empty;
                    sSql = string.Format("DELETE FROM CUSTOM_USER_LIST WHERE USER_ID ={0} AND CUSTOM_USER_ID = {1} ", "~USER_ID~", "~CUSTOM_USER_ID~");
                    DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSql, dictParams);
                    return true;
                }
                else
                {
                    sSql = string.Empty;
                    recordCount = Utilities.GetNextUID(userLogin.objRiskmasterDatabase.ConnectionString, "CUSTOM_USER_LIST", clientId);
                    sSql = string.Format("INSERT INTO CUSTOM_USER_LIST(CUST_USR_ROWID,USER_ID,CUSTOM_USER_ID) VALUES({0},{1},{2})", "~CUST_USR_ROWID~", "~USER_ID~", "~CUSTOM_USER_ID~");
                    dictParams.Add("CUST_USR_ROWID", recordCount.ToString());
                    DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSql, dictParams);
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                sSql = null;
            }
        }
    }
}
