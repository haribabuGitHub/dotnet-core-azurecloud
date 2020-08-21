// <copyright file="UtilitiesHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.UtilitiesAPI.Models;

    /// <summary>
    /// Constant Id.
    /// </summary>
    internal enum ConstantId
    {
        /// <summary>
        /// Zero - 0.
        /// </summary>
        Zero,

        /// <summary>
        /// One -1.
        /// </summary>
        One,

        /// <summary>
        /// Two -2.
        /// </summary>
        Two,

        /// <summary>
        /// Three -3.
        /// </summary>
        Three,

        /// <summary>
        /// Four -4.
        /// </summary>
        Four,

        /// <summary>
        /// Five -5.
        /// </summary>
        Five,

        /// <summary>
        /// Six -6.
        /// </summary>
        Six,

        /// <summary>
        /// Seven -7.
        /// </summary>
        Seven,

        /// <summary>
        /// Eight -8.
        /// </summary>
        Eight,

        /// <summary>
        /// Nine -9.
        /// </summary>
        Nine,

        /// <summary>
        /// Ten -10.
        /// </summary>
        Ten,

        /// <summary>
        /// Eleven -11.
        /// </summary>
        Eleven,

        /// <summary>
        /// Twelve -12.
        /// </summary>
        Twelve,

        /// <summary>
        /// Thirteen -13.
        /// </summary>
        Thirteen,

        /// <summary>
        /// Fourteen -14.
        /// </summary>
        Fourteen,

        /// <summary>
        /// Fifteen -15.
        /// </summary>
        Fifteen,

        /// <summary>
        /// Twenty -20.
        /// </summary>
        Twenty = 20,

        /// <summary>
        /// Thirty -30.
        /// </summary>
        Thirty = 30,
    }

    /// <summary>
    /// Helper Class for Utilities.
    /// </summary>
    internal class UtilitiesHelper
    {
        /// <summary>
        /// Sets CodeList Details.
        /// </summary>
        /// <param name="sourceCode">Code Id List.</param>
        /// <param name="objCache">LocalCache Instance.</param>
        /// <returns>CodeList.</returns>
        internal List<Codes> SetCodeListInfo(string sourceCode, LocalCache objCache)
        {
            Codes code;
            string[] sourceCodeArray = sourceCode.Split(' ');
            List<Codes> lstCodes = new List<Codes>();
            foreach (string codeId in sourceCodeArray)
            {
                if (!string.IsNullOrEmpty(codeId.Trim()))
                {
                    code = new Codes();
                    code.Id = Conversion.ConvertStrToInteger(codeId);
                    code.Desc = objCache.GetCodeDesc(code.Id);
                    code.ShortCode = objCache.GetShortCode(code.Id);
                    lstCodes.Add(code);
                }
            }

            return lstCodes;
        }

        /// <summary>
        /// Loads OrgHierarchy List.
        /// </summary>
        /// <param name="conString">connection String.</param>
        /// <returns>OrgHierarchy List.</returns>
        internal List<IDictionary<string, object>> LoadOrgHierarchy(string conString)
        {
            List<IDictionary<string, object>> lstOrgHierarchy = new List<IDictionary<string, object>>();
            IDictionary<string, object> objItem;
            using (DbReader objRdr = DbFactory.GetDbReader(conString, "select GLOSSARY_TEXT.table_id,table_name from glossary,GLOSSARY_TEXT where glossary_type_code=5 and GLOSSARY_TEXT.table_id=glossary.table_id"))
            {
                while (objRdr.Read())
                {
                    objItem = new Dictionary<string, object>
                    {
                        { "value", objRdr.GetInt16("table_id") },
                        { "label", objRdr.GetString("table_name") },
                    };
                    lstOrgHierarchy.Add(objItem);
                }
            }

            return lstOrgHierarchy;
        }

        /// <summary>
        /// Sets proper codes to the property.
        /// </summary>
        /// <param name="codes">codes instance.</param>
        /// <param name="objCache">LocalCache instance.</param>
        internal void SetCodeInfo(Codes codes, LocalCache objCache)
        {
            if (codes.Id > 0)
            {
                codes.Desc = objCache.GetCodeDesc(codes.Id);
                codes.ShortCode = objCache.GetShortCode(codes.Id);
            }
            else if (codes.Id == 0 && codes.Desc != string.Empty)
            {
                codes.Id = Convert.ToInt32(codes.Desc);
                codes.Desc = objCache.GetCodeDesc(codes.Id);
                codes.ShortCode = objCache.GetShortCode(codes.Id);
            }
        }

        /// <summary>
        /// Sets Organisation heirarchy Code.
        /// </summary>
        /// <param name="codes">Organisation heirarchy Code.</param>
        /// <param name="objCache">LocalCache instance.</param>
        internal void SetOrghInfo(Codes codes, LocalCache objCache)
        {
            if (codes.Id == 0 && codes.Desc != string.Empty)
            {
                if (codes.Desc == "-1")
                {
                    codes.Desc = "0";
                }

                codes.Id = Convert.ToInt32(codes.Desc);
                codes.Desc = objCache.GetEntityLastName(codes.Id);
                codes.ShortCode = objCache.GetEntityAbbreviation(codes.Id);
            }
            else if (codes.Id > 0)
            {
                codes.Desc = objCache.GetEntityLastName(codes.Id);
                codes.ShortCode = objCache.GetEntityAbbreviation(codes.Id);
            }
        }

        /// <summary>
        /// Sets UserGroup Details.
        /// </summary>
        /// <param name="sourceCodeList">UserGroup Id List.</param>
        /// <param name="objCache">LocalCache Instance.</param>
        /// <param name="dsnId">DSN Id.</param>
        /// <param name="secConStr">Security Connection String.</param>
        /// <returns>UserGroup List.</returns>
        internal List<UserGroup> SetUserGroupList(List<string> sourceCodeList, LocalCache objCache, int dsnId, string secConStr)
        {
            UserGroup userGroup;
            List<UserGroup> lstUserGroup = new List<UserGroup>();
            foreach (string sId in sourceCodeList)
            {
                if (!string.IsNullOrEmpty(sId))
                {
                    userGroup = new UserGroup();
                    userGroup.Id = Conversion.ConvertStrToInteger(sId.Split("_")[1]);
                    if (sId.ToUpper().StartsWith("G"))
                    {
                        userGroup.Type = "Group";
                        userGroup.Name = objCache.GetGroupName(userGroup.Id, dsnId);
                    }
                    else
                    {
                        userGroup.Type = "User";
                        userGroup.Name = objCache.GetSystemUserFullName(userGroup.Id, secConStr, dsnId);
                    }

                    lstUserGroup.Add(userGroup);
                }
            }

            return lstUserGroup;
        }

        /// <summary>
        /// Sets CodeList Details.
        /// </summary>
        /// <param name="sourceCode">Code Id List.</param>
        /// <param name="objCache">LocalCache Instance.</param>
        /// <returns>CodeList.</returns>
        internal List<Codes> SetCodeListInfo(List<int> sourceCode, LocalCache objCache)
        {
            Codes code;
            List<Codes> lstCodes = new List<Codes>();
            foreach (int codeId in sourceCode)
            {
                if (codeId > 0)
                {
                    code = new Codes();
                    code.Id = codeId;
                    code.Desc = objCache.GetCodeDesc(code.Id);
                    code.ShortCode = objCache.GetShortCode(code.Id);
                    lstCodes.Add(code);
                }
            }

            return lstCodes;
        }

        /// <summary>
        /// Sets User Information.
        /// </summary>
        /// <param name="objGeneralSystemParameter">GeneralSystemParameter instance.</param>
        /// <param name="stratawareUserId">strataware UserId.</param>
        /// <param name="dsnId">dsn Id.</param>
        /// <param name="secConStr">Security connnection string.</param>
        /// <param name="objCache">LocalCache instance.</param>
        internal void SetUserInfo(GeneralSystemParameter objGeneralSystemParameter, int stratawareUserId, int dsnId, string secConStr, LocalCache objCache)
        {
            Users userCode = new Users();
            if (stratawareUserId > 0)
            {
                userCode.Id = Convert.ToInt32(stratawareUserId);
                userCode.Name = objCache.GetSystemUserFullName(stratawareUserId, secConStr);
                userCode.LoginName = objCache.GetSystemLoginName(stratawareUserId, dsnId, secConStr);
            }

            objGeneralSystemParameter.StratawareUserName = userCode;
        }
    }
}