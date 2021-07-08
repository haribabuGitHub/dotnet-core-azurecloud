// <copyright file="UsersGroups.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.CodesAPI.Helpers
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Text;
    using Claims.Application.CodeList.Helpers;
    using Claims.Cache;
    using Claims.CodesAPI.Helpers;
    using Claims.CodesAPI.Models;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Oracle.ManagedDataAccess.Client;
    using Conversion = Common.Conversion;
    using Utilities = Common.Utilities;

    /// <summary>
    /// UsersGroups Implements IUsersGroups.
    /// </summary>
    public class UsersGroups : IUsersGroups
    {
        public int maxRecordPerPage = 1;
        private int dedTransType = 0;
        private ConnectionStrings connectionStrings;
        private Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
        private string connectionString = string.Empty;
        private int clientId = 0;
        private bool dedTransTrue = false;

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
        /// <param name="maxRecordOnPage">maxRecordOnPage.</param>
        public UsersGroups(int p_iClientId, UserLogin oLogin, IConfiguration configuration, ConnectionStrings connStrings, int maxRecordOnPage)
        {
            this.connectionStrings = connStrings;
            this.connectionString = oLogin.objRiskmasterDatabase.ConnectionString;
            this.clientId = p_iClientId;
            this.maxRecordPerPage = maxRecordOnPage;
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
            string sSql = string.Empty;
            int iRecordId = 0;
            string strcustomizedUserId = string.Empty;
            string strcustomizedUserIdCommaSep = string.Empty;
            string label = string.Empty;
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
                StringBuilder sbUserIDs = new StringBuilder();
                List<string> oListUserIDs = new List<string>();

                if (string.Compare(p_objRequest.IsFavorite, "False") == 0)
                {
                    dictParams.Clear();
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
                    dictParams.Clear();
                    sSql = string.Empty;
                    sSql = string.Format("DELETE FROM CUSTOM_USER_LIST WHERE USER_ID ={0} AND CUSTOM_USER_ID = {1} ", "~USER_ID~", "~CUSTOM_USER_ID~");
                    dictParams.Add("USER_ID", objUserLogin.UserId);
                    dictParams.Add("CUSTOM_USER_ID", Convert.ToInt32(p_objRequest.UserId));
                    DbFactory.ExecuteNonQuery(objUserLogin.objRiskmasterDatabase.ConnectionString, sSql, dictParams);
                }

                strcustomizedUserIdCommaSep = this.GetCustomizedUserId(p_objRequest, dictParams, objUserLogin);

                this.UserViewQuery(p_objRequest, dictParams, objUserLogin, sbSql, secDSN, sqlParameters, strcustomizedUserIdCommaSep, ref objSystemUserList);

                this.MyUserViewQuery(p_objRequest, dictParams, objUserLogin, sbSql, secDSN, sqlParameters, strcustomizedUserIdCommaSep, ref objSystemUserList);

                string groupName = string.Empty;
                this.RestrictedFlagQuery(objUserLogin, bRestrictDiariesFlag, ref objSystemUserList);
                long pageCount = 0;
                if (!string.IsNullOrEmpty(p_objRequest.Sort))
                {
                    objSystemUserList.List = ExtensionMethodsHelper.OrderByField(objSystemUserList.List.AsQueryable(), p_objRequest.Sort, p_objRequest.AscSortOrder).ToList();
                }

                if (p_objRequest.UserId > 0)
                {
                    objSystemUserList.List = objSystemUserList.List.Where(x => x.Id == p_objRequest.UserId).ToList();
                }

                objSystemUserList.Total = (objSystemUserList.List as List<UserList>).Count;
                int startat = userGroupsHelper.GetPageSize(start, this.maxRecordPerPage, objSystemUserList.List.Count(), out pageCount);
                objSystemUserList.List = objSystemUserList.List.Skip(startat).Take(this.maxRecordPerPage).ToList();
                objSystemUserList.Count = objSystemUserList.List.Count;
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
        /// MyUserViewQuery.
        /// </summary>
        /// <param name="p_objRequest"></param>
        /// <param name="dictParams"></param>
        /// <param name="objUserLogin"></param>
        /// <param name="sbSql"></param>
        /// <param name="secDSN"></param>
        /// <param name="sqlParameters"></param>
        /// <param name="strcustomizedUserIdCommaSep"></param>
        /// <param name="objSystemUserList"></param>
        private void MyUserViewQuery(SystemUserRequest p_objRequest, Dictionary<string, object> dictParams, UserLogin objUserLogin, StringBuilder sbSql, string secDSN, Dictionary<string, object> sqlParameters, string strcustomizedUserIdCommaSep, ref SystemUserList<List<UserList>> objSystemUserList)
        {
            if (string.Compare(p_objRequest.View, "myuser") == 0)
            {
                string firstName = string.Empty;
                string lastName = string.Empty;
                string parentForm = string.Empty;
                string lookupString = string.Empty;
                string name = string.Empty;
                UserGroupsHelper userGroupsHelper = null;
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
                        name = this.SetName(firstName, lastName);

                        int sUserID = Conversion.ConvertObjToInt(objReader.GetValue("USER_ID"), this.clientId);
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
        }

        /// <summary>
        /// RestrictedFlagQuery.
        /// </summary>
        /// <param name="objUserLogin"></param>
        /// <param name="bRestrictDiariesFlag"></param>
        /// <param name="objSystemUserList"></param>
        private void RestrictedFlagQuery(UserLogin objUserLogin, bool bRestrictDiariesFlag, ref SystemUserList<List<UserList>> objSystemUserList)
        {
            if (objUserLogin.objRiskmasterDatabase.OrgSecFlag && bRestrictDiariesFlag)
            {
                ArrayList alBESUsers = new ArrayList();
                ArrayList alAdd = new ArrayList();
                string sBESUserId = string.Empty;
                string sSMSUserId = string.Empty;
                string sSQL = "SELECT GROUP_ID, USER_ID FROM ORG_SECURITY_USER WHERE GROUP_ID IN (SELECT GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID = (SELECT SUPER_GROUP_ID FROM GROUP_MAP WHERE DELETED_FLAG != -1 AND GROUP_ID = " + objUserLogin.BESGroupId + "))";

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
                        if (dUserList.Id.Equals(Conversion.ConvertStrToInteger(sBESUser.Trim())))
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
        }

        /// <summary>
        /// SetName.
        /// </summary>
        /// <param name="firstName"></param>
        /// <param name="lastName"></param>
        /// <returns></returns>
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

        private void UserViewQuery(SystemUserRequest p_objRequest, Dictionary<string, object> dictParams, UserLogin objUserLogin, StringBuilder sbSql, string secDSN, Dictionary<string, object> sqlParameters, string strcustomizedUserIdCommaSep, ref SystemUserList<List<UserList>> objSystemUserList)
        {
            if (string.Compare(p_objRequest.View, "user") == 0)
            {
                string firstName = string.Empty;
                string lastName = string.Empty;
                string parentForm = string.Empty;
                string lookupString = string.Empty;
                string name = string.Empty;
                UserGroupsHelper userGroupsHelper = null;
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

                        int sUserID = Conversion.ConvertObjToInt(objReader.GetValue("USER_ID"), this.clientId);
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
        }

        private string GetCustomizedUserId(SystemUserRequest p_objRequest, Dictionary<string, object> dictParams, UserLogin objUserLogin)
        {
            string strcustomizedUserIdCommaSep = string.Empty;
            string strcustomizedUserId = string.Empty;
            if ((string.Compare(p_objRequest.View, "user") == 0) || (string.Compare(p_objRequest.View, "myuser") == 0))
            {
                dictParams.Clear();
                string sSql = string.Empty;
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

            return strcustomizedUserIdCommaSep;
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
            string secDSN = this.connectionStrings.RMXSecurity.ToString();

            string parentForm = string.Empty;
            string lookupString = string.Empty;
            string filterKey = string.Empty;
            string filtervalue = string.Empty;
            string users = string.Empty;
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            string sSQL = string.Empty;
            bool bRestrictDiariesFlag = false;
            string sSql = string.Empty;
            string strcustomizedUserId = string.Empty;
            string strcustomizedUserIdCommaSep = string.Empty;
            string label = string.Empty;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            string subordinatesLoginNameForLoggedInUser = string.Empty;
            SystemUserList<List<Group>> objSystemUserList = new SystemUserList<List<Group>>();
            string filterString = "userType,text,name,groupName";
            try
            {
                parentForm = p_objRequest.ParentForm;
                UserGroupsHelper userGroupsHelper = new UserGroupsHelper();
                lookupString = userGroupsHelper.GetFilterString(requestParams, filterString, out filterKey);

                bRestrictDiariesFlag = this.GetRestrictedDiaryFlag(objUserLogin);

                this.GetLookupMode(lookupString, objUserLogin, filterKey, ref p_objRequest);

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
                        this.GroupOnlyList(objUserLogin, lookupString, ref objSystemUserList);
                    }
                    else
                    {
                        this.ListGroup(objUserLogin, ref objSystemUserList);
                    }
                }

                long pageCount = 0;
                if (!string.IsNullOrEmpty(p_objRequest.Sort))
                {
                    objSystemUserList.List = ExtensionMethodsHelper.OrderByField(objSystemUserList.List.AsQueryable(), p_objRequest.Sort, p_objRequest.AscSortOrder).ToList();
                }

                objSystemUserList.Total = (objSystemUserList.List as List<Group>).Count;
                int startat = userGroupsHelper.GetPageSize(start, this.maxRecordPerPage, objSystemUserList.List.Count(), out pageCount);
                objSystemUserList.List = objSystemUserList.List.Skip(startat).Take(this.maxRecordPerPage).ToList();
                objSystemUserList.Count = objSystemUserList.List.Count;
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

        private bool GetRestrictedDiaryFlag(UserLogin objUserLogin)
        {
            string restrictDiaries = string.Empty;
            string sSQL = "SELECT OS.GROUP_ID, OS.GROUP_NAME, OS.RESTRICTDIARIES_FLAG FROM ORG_SECURITY OS  WHERE OS.GROUP_ID IN (SELECT GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID = (SELECT SUPER_GROUP_ID FROM GROUP_MAP WHERE DELETED_FLAG != -1 AND GROUP_ID = " + objUserLogin.BESGroupId + "))";
            using (DbReader objReader = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
            {
                while (objReader.Read())
                {
                    restrictDiaries = Conversion.ConvertObjToStr(objReader.GetValue("RESTRICTDIARIES_FLAG"));
                    if (!string.IsNullOrEmpty(restrictDiaries) && restrictDiaries.Equals("1"))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private void GetLookupMode(string lookupString, UserLogin objUserLogin, string filterKey, ref SystemUserRequest p_objRequest)
        {
            if (!string.IsNullOrEmpty(lookupString))
            {
                if (DbFactory.IsOracleDatabase(objUserLogin.objRiskmasterDatabase.ConnectionString))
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
                else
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
        }

        private void ListGroup(UserLogin objUserLogin, ref SystemUserList<List<Group>> objSystemUserList)
        {
            string sSQL = "SELECT GROUP_ID,GROUP_NAME FROM USER_GROUPS";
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

        private void GroupOnlyList(UserLogin objUserLogin, string lookupString, ref SystemUserList<List<Group>> objSystemUserList)
        {
            string sSQL = string.Empty;
            Dictionary<string, object> sqlParameters2 = new Dictionary<string, object>();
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

        private bool GetUserRestrictedDiary(UserLogin objUserLogin, string sSQL)
        {
            string restrictDiaries = string.Empty;
            using (DbReader objReader = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
            {
                while (objReader.Read())
                {
                    restrictDiaries = Conversion.ConvertObjToStr(objReader.GetValue("RESTRICTDIARIES_FLAG"));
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
            UserGroupsHelper userGroupsHelper = null;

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
                            userGroupsHelper = new UserGroupsHelper();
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
            UserGroupsHelper userGroupsHelper = null;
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
                    dictParams.Clear();
                    sSql = string.Empty;
                    sSql = string.Format("DELETE FROM CUSTOM_USER_LIST WHERE USER_ID ={0} AND CUSTOM_USER_ID = {1} ", "~USER_ID~", "~CUSTOM_USER_ID~");
                    dictParams.Add("USER_ID", userLogin.UserId);
                    dictParams.Add("CUSTOM_USER_ID", p_objRequest.UserId);
                    DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSql, dictParams);
                    return true;
                }
                else if (string.Compare(p_objRequest.IsFavorite.ToLower(), "true") == 0)
                {
                    dictParams.Clear();
                    sSql = string.Empty;
                    iRecordId = Utilities.GetNextUID(userLogin.objRiskmasterDatabase.ConnectionString, "CUSTOM_USER_LIST", clientId);
                    sSql = string.Format("INSERT INTO CUSTOM_USER_LIST(CUST_USR_ROWID,USER_ID,CUSTOM_USER_ID) VALUES({0},{1},{2})", "~CUST_USR_ROWID~", "~USER_ID~", "~CUSTOM_USER_ID~");
                    dictParams.Add("CUST_USR_ROWID", iRecordId.ToString());
                    dictParams.Add("USER_ID", userLogin.UserId);
                    dictParams.Add("CUSTOM_USER_ID", p_objRequest.UserId);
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
    }
}