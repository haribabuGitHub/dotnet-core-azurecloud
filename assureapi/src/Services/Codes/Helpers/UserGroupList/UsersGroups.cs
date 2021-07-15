// <copyright file="UsersGroups.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Claims.CodesAPI.Helpers
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Claims.Application.CodeList.Helpers;
    using Claims.Cache;
    using Claims.CodesAPI.Models;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Conversion = Claims.Common.Conversion;
    using Utilities = Claims.Common.Utilities;

    /// <summary>
    /// UsersGroups Implements IUsersGroups.
    /// </summary>
    public class UsersGroups : IUsersGroups
    {
        private readonly int maxRecordPerPage = 1;
        private readonly ConnectionStrings connectionStrings;
        private readonly int clientId = 0;

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersGroups"/> class.
        /// </summary>
        public UsersGroups()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersGroups"/> class.
        /// </summary>
        /// <param name="p_iClientId">p_iClientId.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connStrings">connStrings.</param>
        /// <param name="maxRecordOnPage">maxRecordOnPage.</param>
        public UsersGroups(int p_iClientId, IConfiguration configuration, ConnectionStrings connStrings, int maxRecordOnPage)
        {
            this.connectionStrings = connStrings;
            this.clientId = p_iClientId;
            this.maxRecordPerPage = maxRecordOnPage;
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
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            string sSql;
            if (string.Compare(p_objRequest.IsFavorite.ToLower(), "false") == 0)
            {
                sSql = string.Format("DELETE FROM CUSTOM_USER_LIST WHERE USER_ID ={0} AND CUSTOM_USER_ID = {1} ", "~USER_ID~", "~CUSTOM_USER_ID~");
                dictParams.Add("USER_ID", userLogin.UserId);
                dictParams.Add("CUSTOM_USER_ID", p_objRequest.UserId);
                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSql, dictParams);
                return true;
            }
            else if (string.Compare(p_objRequest.IsFavorite.ToLower(), "true") == 0)
            {
                int iRecordId = Utilities.GetNextUID(userLogin.objRiskmasterDatabase.ConnectionString, "CUSTOM_USER_LIST", clientId);
                sSql = string.Format("INSERT INTO CUSTOM_USER_LIST(CUST_USR_ROWID,USER_ID,CUSTOM_USER_ID) VALUES({0},{1},{2})", "~CUST_USR_ROWID~", "~USER_ID~", "~CUSTOM_USER_ID~");
                dictParams.Add("CUST_USR_ROWID", iRecordId.ToString());
                dictParams.Add("USER_ID", userLogin.UserId);
                dictParams.Add("CUSTOM_USER_ID", p_objRequest.UserId);
                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSql, dictParams);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Get User List.
        /// </summary>
        /// <param name="p_objRequest">p_objRequest.</param>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <param name="start">start.</param>
        /// <returns>SystemUserList.</returns>
        public SystemUserList<List<UserList>> GetUserList(SystemUserRequest p_objRequest, Dictionary<string, string> requestParams, UserLogin objUserLogin, int start)
        {
            string objTempNode = null;
            StringBuilder sbSql = null;
            LocalCache objCache = null;
            List<UserList> objTempList = null;
            string secDSN = this.connectionStrings.RMXSecurity.ToString();
            string sSQL = string.Empty;
            string parentForm = string.Empty;
            string lookupString = string.Empty;
            string filterKey = string.Empty;
            string tmpUserId = string.Empty;
            bool isAllowGlobalPeek = false;
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            bool bRestrictDiariesFlag = false;
            string sSql = string.Empty;
            int iRecordId = 0;
            string strcustomizedUserIdCommaSep = string.Empty;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            string subordinatesLoginNameForLoggedInUser = string.Empty;
            SystemUserList<List<UserList>> objSystemUserList = new SystemUserList<List<UserList>>();
            string filterString = "loginName,name,lastName,firstName,userType,text";
            this.GetRequestView(ref p_objRequest);

            try
            {
                UserGroupsHelper userGroupsHelper = new UserGroupsHelper();
                objTempList = new List<UserList>();
                parentForm = p_objRequest.ParentForm;
                lookupString = userGroupsHelper.GetFilterString(requestParams, filterString, out filterKey);
                sSQL = "SELECT OS.GROUP_ID, OS.GROUP_NAME, OS.RESTRICTDIARIES_FLAG FROM ORG_SECURITY OS  WHERE OS.GROUP_ID IN (SELECT GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID = (SELECT SUPER_GROUP_ID FROM GROUP_MAP WHERE DELETED_FLAG != -1 AND GROUP_ID = " + objUserLogin.BESGroupId + "))";
                bRestrictDiariesFlag = this.GetUserRestrictedDiary(objUserLogin, sSQL);

                this.GetOptionFlag(parentForm, ref p_objRequest);
                objTempNode = p_objRequest.ParentForm;
                sbSql = new StringBuilder();
                sqlParameters.Add("p_lDSNId", objUserLogin.objRiskmasterDatabase.DataSourceId.ToString());
                if (parentForm == "peekdiary")
                {
                    tmpUserId = " " + objUserLogin.UserId + " ";
                    userGroupsHelper = new UserGroupsHelper();
                    isAllowGlobalPeek = Conversion.ConvertLongToBool(userGroupsHelper.GetSingleLong("ALLOW_GLOBAL_PEEK", "SYS_PARMS", string.Empty, objUserLogin.objRiskmasterDatabase.ConnectionString), this.clientId);
                    sbSql = new StringBuilder();
                    sbSql.Append("SELECT DISTINCT USER_DETAILS_TABLE.USER_ID,LOGIN_NAME,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME,EMAIL_ADDR ");
                    sbSql.Append("FROM USER_DETAILS_TABLE,USER_TABLE");
                    sbSql.Append(" WHERE USER_DETAILS_TABLE.USER_ID = USER_TABLE.USER_ID");
                    sbSql.Append(" AND USER_DETAILS_TABLE.DSNID = ( ~p_lDSNId~ )");
                    sqlParameters.Add("p_lLoginUser", objUserLogin.UserId);
                    sbSql.Append(" AND USER_DETAILS_TABLE.USER_ID <>( ~p_lLoginUser~ )");

                    if (!isAllowGlobalPeek)
                    {
                        subordinatesLoginNameForLoggedInUser = CommonFunctions.GetSubForLoggedInUser(secDSN, objUserLogin.UserId.ToString(), this.clientId, objUserLogin.objRiskmasterDatabase.DataSourceId);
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

                this.AppendEmailDocxQuery(sbSql, parentForm, objUserLogin);
                this.LookupUpStringQuery(objUserLogin, lookupString, filterKey, sbSql, p_objRequest, sqlParameters);

                sbSql.Append(" ORDER BY USER_DETAILS_TABLE.USER_ID");

                objSystemUserList.List = new List<UserList>();

                if (string.Compare(p_objRequest.IsFavorite, "False") == 0)
                {
                    sSql = string.Empty;
                    iRecordId = Utilities.GetNextUID(objUserLogin.objRiskmasterDatabase.ConnectionString, "CUSTOM_USER_LIST", this.clientId);
                    sSql = string.Format("INSERT INTO CUSTOM_USER_LIST(CUST_USR_ROWID,USER_ID,CUSTOM_USER_ID) VALUES({0},{1},{2})", "~CUST_USR_ROWID~", "~USER_ID~", "~CUSTOM_USER_ID~");
                    dictParams.Add("CUST_USR_ROWID", iRecordId.ToString());
                    dictParams.Add("USER_ID", objUserLogin.UserId);
                    dictParams.Add("CUSTOM_USER_ID", Convert.ToInt32(p_objRequest.UserId));
                    DbFactory.ExecuteNonQuery(objUserLogin.objRiskmasterDatabase.ConnectionString, sSql, dictParams);
                }
                else if (string.Compare(p_objRequest.IsFavorite, "True") == 0)
                {
                    sSql = string.Empty;
                    sSql = string.Format("DELETE FROM CUSTOM_USER_LIST WHERE USER_ID ={0} AND CUSTOM_USER_ID = {1} ", "~USER_ID~", "~CUSTOM_USER_ID~");
                    dictParams.Add("USER_ID", objUserLogin.UserId);
                    dictParams.Add("CUSTOM_USER_ID", Convert.ToInt32(p_objRequest.UserId));
                    DbFactory.ExecuteNonQuery(objUserLogin.objRiskmasterDatabase.ConnectionString, sSql, dictParams);
                }

                strcustomizedUserIdCommaSep = this.GetCustomizedUserId(p_objRequest, dictParams, objUserLogin);

                this.UserViewQuery(p_objRequest, objUserLogin, sbSql, secDSN, sqlParameters, strcustomizedUserIdCommaSep, ref objSystemUserList);

                this.MyUserViewQuery(p_objRequest, objUserLogin, sbSql, secDSN, sqlParameters, strcustomizedUserIdCommaSep, ref objSystemUserList);

                this.RestrictedFlagQuery(objUserLogin, bRestrictDiariesFlag, ref objSystemUserList);
                if (!string.IsNullOrEmpty(p_objRequest.Sort))
                {
                    objSystemUserList.List = ExtensionMethodsHelper.OrderByField(objSystemUserList.List.AsQueryable(), p_objRequest.Sort, p_objRequest.AscSortOrder).ToList();
                }

                if (p_objRequest.UserId > 0)
                {
                    objSystemUserList.List = objSystemUserList.List.Where(x => x.Id == p_objRequest.UserId).ToList();
                }

                objSystemUserList.Total = objSystemUserList.List.Count;
                int startat = userGroupsHelper.GetPageSize(start, this.maxRecordPerPage, objSystemUserList.List.Count, out long pageCount);
                objSystemUserList.List = objSystemUserList.List.Skip(startat).Take(this.maxRecordPerPage).ToList();
                objSystemUserList.Count = objSystemUserList.List.Count;
            }
            finally
            {
                objTempList = null;
                sbSql = null;
                sSql = null;
                if (objCache != null)
                {
                    objCache.Dispose();
                }
            }

            return objSystemUserList;
        }

        /// <summary>
        /// GetGroupList.
        /// </summary>
        /// <param name="p_objRequest">p_objRequest.</param>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <param name="start">start.</param>
        /// <returns>SystemGroupList.</returns>
        public SystemUserList<List<Group>> GetGroupList(SystemUserRequest p_objRequest, Dictionary<string, string> requestParams, UserLogin objUserLogin, int start)
        {
            LocalCache objCache = null;
            SystemUserList<List<Group>> objSystemUserList = new SystemUserList<List<Group>>();
            string filterString = "userType,text,name,groupName";
            try
            {
                UserGroupsHelper userGroupsHelper = new UserGroupsHelper();
                string lookupString = userGroupsHelper.GetFilterString(requestParams, filterString, out string filterKey);

                bool bRestrictDiariesFlag = this.GetRestrictedDiaryFlag(objUserLogin);

                this.GetLookupMode(lookupString, filterKey, ref p_objRequest);

                objSystemUserList.List = new List<Group>();
                if (objUserLogin.objRiskmasterDatabase.OrgSecFlag && bRestrictDiariesFlag)
                {
                    ArrayList alBESUsers = new ArrayList();
                    string sBESUserId = string.Empty;
                    string sSMSUserId = string.Empty;
                    string sSQL = "SELECT GROUP_ID, USER_ID FROM ORG_SECURITY_USER WHERE GROUP_ID IN (SELECT GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID = (SELECT SUPER_GROUP_ID FROM GROUP_MAP WHERE DELETED_FLAG != -1 AND GROUP_ID = " + objUserLogin.BESGroupId + "))";
                    List<string> userIds = new List<string>();
                    using (DbReader objReader = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                    {
                        while (objReader.Read())
                        {
                            sBESUserId = Conversion.ConvertObjToStr(objReader.GetValue("USER_ID")).Trim();
                            alBESUsers.Add(sBESUserId);
                            userIds.Add(sBESUserId);
                        }
                    }

                    sSMSUserId = string.Join(',', userIds);
                    sSQL = "SELECT DISTINCT USER_GROUPS.GROUP_ID,USER_GROUPS.GROUP_NAME  FROM USER_GROUPS,USER_MEMBERSHIP WHERE USER_MEMBERSHIP.GROUP_ID= USER_GROUPS.GROUP_ID AND USER_MEMBERSHIP.USER_ID in (" + sSMSUserId + ") ";

                    using (DbReader objReader = DbFactory.ExecuteReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                    {
                        while (objReader.Read())
                        {
                            Group objGroupName = new Group
                            {
                                Id = Conversion.ConvertStrToInteger(objReader.GetValue("GROUP_ID").ToString().Trim()),
                                Name = objReader.GetValue("GROUP_NAME").ToString().Trim(),
                                Type = "group",
                            };
                            objSystemUserList.List.Add(objGroupName);
                        }
                    }
                }
                else
                {
                    if (p_objRequest.Lookupmode == "grouponly" && !string.IsNullOrEmpty(lookupString))
                    {
                        this.GroupOnlyList(objUserLogin, lookupString, ref objSystemUserList);
                    }
                    else
                    {
                        this.ListGroup(objUserLogin, ref objSystemUserList);
                    }
                }

                if (!string.IsNullOrEmpty(p_objRequest.Sort))
                {
                    objSystemUserList.List = ExtensionMethodsHelper.OrderByField(objSystemUserList.List.AsQueryable(), p_objRequest.Sort, p_objRequest.AscSortOrder).ToList();
                }

                objSystemUserList.Total = objSystemUserList.List.Count;
                int startat = userGroupsHelper.GetPageSize(start, this.maxRecordPerPage, objSystemUserList.List.Count, out long pageCount);
                objSystemUserList.List = objSystemUserList.List.Skip(startat).Take(this.maxRecordPerPage).ToList();
                objSystemUserList.Count = objSystemUserList.List.Count;
            }
            finally
            {
                if (objCache != null)
                {
                    objCache.Dispose();
                }
            }

            return objSystemUserList;
        }

        /// <summary>
        /// My user viewq uery.
        /// </summary>
        /// <param name="p_objRequest">The request object.</param>
        /// <param name="objUserLogin">The user login.</param>
        /// <param name="sbSql">Sql.</param>
        /// <param name="secDSN">Security dsn.</param>
        /// <param name="sqlParameters">SQL parameters.</param>
        /// <param name="strcustomizedUserIdCommaSep">User ids.</param>
        /// <param name="objSystemUserList">System user list.</param>
        private void MyUserViewQuery(SystemUserRequest p_objRequest, UserLogin objUserLogin, StringBuilder sbSql, string secDSN, Dictionary<string, object> sqlParameters, string strcustomizedUserIdCommaSep, ref SystemUserList<List<UserList>> objSystemUserList)
        {
            if (string.Compare(p_objRequest.View, "myuser") == 0)
            {
                string firstName = string.Empty;
                string lastName = string.Empty;
                string name = string.Empty;
                UserGroupsHelper userGroupsHelper = null;
                using DbReader objReader = DbFactory.ExecuteReader(secDSN, sbSql.ToString(), sqlParameters);
                while (objReader.Read())
                {
                    string[] words = null;
                    string sGroupNameAndId = string.Empty;
                    UserList objSystemUser = new UserList();

                    firstName = Convert.ToString(objReader.GetValue("FIRST_NAME"));
                    lastName = Convert.ToString(objReader.GetValue("LAST_NAME"));
                    name = this.SetName(firstName, lastName);

                    int sUserID = Conversion.ConvertObjToInt(objReader.GetValue("USER_ID"), this.clientId);
                    objSystemUser.Id = sUserID;
                    objSystemUser.IsFavorite = strcustomizedUserIdCommaSep.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                               .Select(x => int.Parse(x.Trim()))
                                               .Contains(Convert.ToInt32(sUserID));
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
                        objSystemUser.GroupName = string.Empty;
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

        /// <summary>
        /// RestrictedFlagQuery.
        /// </summary>
        /// <param name="objUserLogin">The userlogin.</param>
        /// <param name="bRestrictDiariesFlag">Is Diaries restricted.</param>
        /// <param name="objSystemUserList">System user list.</param>
        private void RestrictedFlagQuery(UserLogin objUserLogin, bool bRestrictDiariesFlag, ref SystemUserList<List<UserList>> objSystemUserList)
        {
            if (objUserLogin.objRiskmasterDatabase.OrgSecFlag && bRestrictDiariesFlag)
            {
                ArrayList alBESUsers = new ArrayList();
                ArrayList alAdd = new ArrayList();
                string sSQL = "SELECT GROUP_ID, USER_ID FROM ORG_SECURITY_USER WHERE GROUP_ID IN (SELECT GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID = (SELECT SUPER_GROUP_ID FROM GROUP_MAP WHERE DELETED_FLAG != -1 AND GROUP_ID = " + objUserLogin.BESGroupId + "))";

                using (DbReader objReader = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {
                    while (objReader.Read())
                    {
                        string sBESUserId = Conversion.ConvertObjToStr(objReader.GetValue("USER_ID")).Trim();
                        alBESUsers.Add(sBESUserId);
                    }
                }

                foreach (UserList dUserList in objSystemUserList.List)
                {
                    foreach (string sBESUser in alBESUsers)
                    {
                        if (dUserList.Id.Equals(Conversion.ConvertStrToInteger(sBESUser.Trim())))
                        {
                            alAdd.Add(dUserList);
                            break;
                        }
                    }
                }

                objSystemUserList.List.Clear();

                foreach (UserList sUser in alAdd)
                {
                    objSystemUserList.List.Add(sUser);
                }
            }
        }

        /// <summary>
        /// SetName.
        /// </summary>
        /// <param name="firstName">First name.</param>
        /// <param name="lastName">Last name.</param>
        /// <returns>The name.</returns>
        private string SetName(string firstName, string lastName)
        {
            if (string.IsNullOrEmpty(firstName))
            {
                return lastName;
            }
            else if (string.IsNullOrEmpty(lastName))
            {
                return firstName;
            }

            return string.Empty;
        }

        private void UserViewQuery(SystemUserRequest p_objRequest, UserLogin objUserLogin, StringBuilder sbSql, string secDSN, Dictionary<string, object> sqlParameters, string strcustomizedUserIdCommaSep, ref SystemUserList<List<UserList>> objSystemUserList)
        {
            if (string.Compare(p_objRequest.View, "user") == 0)
            {
                string firstName = string.Empty;
                string lastName = string.Empty;
                string name = string.Empty;
                UserGroupsHelper userGroupsHelper = null;
                using DbReader objReader = DbFactory.ExecuteReader(secDSN, sbSql.ToString(), sqlParameters);
                while (objReader.Read())
                {
                    string[] words = null;
                    string sGroupNameAndId = string.Empty;
                    UserList objSystemUser = new UserList();
                    firstName = objReader.GetValue("FIRST_NAME").ToString();
                    lastName = objReader.GetValue("LAST_NAME").ToString();

                    name = lastName + "," + firstName;
                    if (string.IsNullOrEmpty(firstName))
                    {
                        name = lastName;
                    }
                    else if (string.IsNullOrEmpty(lastName))
                    {
                        name = firstName;
                    }

                    int sUserID = Conversion.ConvertObjToInt(objReader.GetValue("USER_ID"), this.clientId);
                    objSystemUser.Id = sUserID;
                    objSystemUser.IsFavorite = strcustomizedUserIdCommaSep.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                               .Select(x => int.Parse(x.Trim()))
                                               .Contains(Convert.ToInt32(sUserID));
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

        private string GetCustomizedUserId(SystemUserRequest p_objRequest, Dictionary<string, object> dictParams, UserLogin objUserLogin)
        {
            string strcustomizedUserIdCommaSep = string.Empty;
            if ((string.Compare(p_objRequest.View, "user") == 0) || (string.Compare(p_objRequest.View, "myuser") == 0))
            {
                dictParams.Clear();
                string sSql = string.Format("SELECT CUSTOM_USER_ID from CUSTOM_USER_LIST where USER_ID ={0}", "~USER_ID~");
                dictParams.Add("USER_ID", objUserLogin.UserId);
                List<string> userIds = new List<string>();
                using DbReader objRead = DbFactory.ExecuteReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSql.ToString(), dictParams);
                while (objRead.Read())
                {
                    userIds.Add(Convert.ToString(objRead.GetValue("CUSTOM_USER_ID")).Trim());
                }

                strcustomizedUserIdCommaSep = string.Join(',', userIds);
            }

            return strcustomizedUserIdCommaSep;
        }

        private bool GetRestrictedDiaryFlag(UserLogin objUserLogin)
        {
            string sSQL = "SELECT OS.GROUP_ID, OS.GROUP_NAME, OS.RESTRICTDIARIES_FLAG FROM ORG_SECURITY OS  WHERE OS.GROUP_ID IN (SELECT GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID = (SELECT SUPER_GROUP_ID FROM GROUP_MAP WHERE DELETED_FLAG != -1 AND GROUP_ID = " + objUserLogin.BESGroupId + "))";
            using (DbReader objReader = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
            {
                while (objReader.Read())
                {
                    string restrictDiaries = Conversion.ConvertObjToStr(objReader.GetValue("RESTRICTDIARIES_FLAG"));
                    if (!string.IsNullOrEmpty(restrictDiaries) && restrictDiaries.Equals("1"))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private void GetLookupMode(string lookupString, string filterKey, ref SystemUserRequest p_objRequest)
        {
            if (!string.IsNullOrEmpty(lookupString))
            {
                switch (filterKey.ToLower())
                {
                    case "name":
                    case "groupname":
                    case "usertype":
                    case "text":
                        p_objRequest.Lookupmode = "grouponly";
                        break;
                    default:
                        break;
                }
            }
        }

        private void ListGroup(UserLogin objUserLogin, ref SystemUserList<List<Group>> objSystemUserList)
        {
            string sSQL = "SELECT GROUP_ID,GROUP_NAME FROM USER_GROUPS";
            using DbReader objReader = DbFactory.ExecuteReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL);
            while (objReader.Read())
            {
                Group objGroupName = new Group
                {
                    Id = Conversion.ConvertStrToInteger(objReader.GetValue("GROUP_ID").ToString().Trim()),
                    Name = objReader.GetValue("GROUP_NAME").ToString().Trim(),
                    Type = "group",
                };
                objSystemUserList.List.Add(objGroupName);
            }
        }

        private void GroupOnlyList(UserLogin objUserLogin, string lookupString, ref SystemUserList<List<Group>> objSystemUserList)
        {
            Dictionary<string, object> sqlParameters2 = new Dictionary<string, object>();
            string sSQL;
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

            using DbReader objReader = DbFactory.ExecuteReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL, sqlParameters2);
            while (objReader.Read())
            {
                Group objGroupName = new Group
                {
                    Id = Conversion.ConvertStrToInteger(objReader.GetValue("GROUP_ID").ToString().Trim()),
                    Name = objReader.GetValue("GROUP_NAME").ToString().Trim(),
                    Type = "group",
                };
                objSystemUserList.List.Add(objGroupName);
            }
        }

        private bool GetUserRestrictedDiary(UserLogin objUserLogin, string sSQL)
        {
            using (DbReader objReader = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
            {
                while (objReader.Read())
                {
                    string restrictDiaries = Conversion.ConvertObjToStr(objReader.GetValue("RESTRICTDIARIES_FLAG"));
                    if (!string.IsNullOrEmpty(restrictDiaries) && restrictDiaries.Equals("1"))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private void GetOptionFlag(string parentForm, ref SystemUserRequest p_objRequest)
        {
            p_objRequest.OptionFlag = (parentForm == "creatediary" || parentForm == "autodiarysetup" || parentForm == "enhancednotes" || parentForm == "emaildocs" || parentForm == "email-doc" || parentForm == "weblinksetup") ?
                    "1" : "0";
        }

        private void GetRequestView(ref SystemUserRequest p_objRequest)
        {
            if (string.IsNullOrEmpty(p_objRequest.View))
            {
                p_objRequest.View = "user";
            }
        }

        private void AppendEmailDocxQuery(StringBuilder sbSql, string parentForm, UserLogin objUserLogin)
        {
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
        }

        private void LookupUpStringQuery(UserLogin objUserLogin, string lookupString, string filterKey, StringBuilder sbSql, SystemUserRequest p_objRequest, Dictionary<string, object> sqlParameters)
        {
            List<int> objUserId = null;
            if (!string.IsNullOrEmpty(lookupString))
            {
                if (DbFactory.IsOracleDatabase(objUserLogin.objRiskmasterDatabase.ConnectionString))
                {
                    this.OracleLookupQuery(filterKey, sbSql, objUserLogin, lookupString);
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
                            UserGroupsHelper userGroupsHelper = new UserGroupsHelper();
                            userGroupsHelper.GetUserTypeId(objUserLogin, lookupString, ref objUserId);
                            sbSql.Append("  AND (");
                            this.AppendUserIdQuery(objUserId, sbSql);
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
                this.AppendLikeQuery(objUserLogin, sbSql, p_objRequest, sqlParameters);
            }
        }

        private void AppendUserIdQuery(List<int> objUserId, StringBuilder sbSql)
        {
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
        }

        private void AppendLikeQuery(UserLogin objUserLogin, StringBuilder sbSql, SystemUserRequest p_objRequest, Dictionary<string, object> sqlParameters)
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

        private void OracleLookupQuery(string filterKey, StringBuilder sbSql, UserLogin objUserLogin, string lookupString)
        {
            List<int> objUserId = null;
            switch (filterKey)
            {
                case "loginname":
                    sbSql.Append(" AND (UPPER(USER_DETAILS_TABLE.LOGIN_NAME) LIKE '%' || UPPER(~p_sLookupString~) || '%' )");
                    break;
                case "name":
                    sbSql.Append(" AND (UPPER(USER_TABLE.LAST_NAME||','||USER_TABLE.FIRST_NAME) LIKE '%' || UPPER(~p_sLookupString~) || '%' )");
                    break;
                case "lastname":
                    sbSql.Append(" AND (UPPER(USER_TABLE.LAST_NAME) LIKE '%' || UPPER(~p_sLookupString~) || '%' )");
                    break;
                case "firstname":
                    sbSql.Append(" AND (UPPER(USER_TABLE.FIRST_NAME) LIKE '%' || UPPER(~p_sLookupString~) || '%' )");
                    break;
                case "usertype":
                    UserGroupsHelper userGroupsHelper = new UserGroupsHelper();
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
    }
}