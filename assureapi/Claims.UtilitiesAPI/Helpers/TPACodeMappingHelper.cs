// <copyright file="TPACodeMappingHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Helpers
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Dynamic;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Claims.UtilitiesAPI.Models;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// TPA Code Mapping Helper Class.
    /// </summary>
    internal class TPACodeMappingHelper
    {
        /// <summary>
        /// Load TPA Code Mappings.
        /// </summary>
        /// <param name="userLogin">userLogin instance.</param>
        /// <returns>TPA Code Mappings.</returns>
        internal List<TPACodeMapping> LoadTPACodeMappings(UserLogin userLogin)
        {
            List<TPACodeMapping> lstTPACodeMappping = new List<TPACodeMapping>();
            TPACodeMapping objTPACodeMapping;
            try
            {
                string sSQL = "SELECT TPA_ROW_ID,TPA_SYSTEM_NAME,TPA_SYSTEM FROM TPA_SYSTEM_NAME";
                using (DbReader objDbReader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {
                    while (objDbReader.Read())
                    {
                        objTPACodeMapping = new TPACodeMapping();
                        objTPACodeMapping.TPAId = objDbReader.GetInt32("TPA_ROW_ID");
                        objTPACodeMapping.TPASystemName = Conversion.ConvertObjToStr(objDbReader.GetValue("TPA_SYSTEM_NAME"));
                        objTPACodeMapping.TPAName = Conversion.ConvertObjToStr(objDbReader.GetValue("TPA_SYSTEM"));
                        lstTPACodeMappping.Add(objTPACodeMapping);
                    }
                }

                return lstTPACodeMappping;
            }
            catch (RMAppException p_objRMExp)
            {
                throw p_objRMExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.GetTPAMapping.Error", userLogin.ClientId), p_objExp);
            }
        }

        /// <summary>
        /// Add New TPA CodeMapping.
        /// </summary>
        /// <param name="tpaCodeMapping">tpaCodeMapping instance.</param>
        /// <param name="userLogin">userLogin instance.</param>
        /// <param name="configKeys">appsetting keys.</param>
        /// <param name="connectionStringKeys">connectionString list.</param>
        /// <returns>TPA CodeMapping.</returns>
        internal TPACodeMapping AddNewMapping(TPACodeMapping tpaCodeMapping, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            int iTPACount = 0;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();

            try
            {
                string sSQLTPA = "SELECT COUNT(*) FROM TPA_SYSTEM_NAME WHERE TPA_SYSTEM_NAME = ~TPASystemName~";
                dictParams.Add("TPASystemName", tpaCodeMapping.TPASystemName);
                iTPACount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, sSQLTPA, dictParams), userLogin.ClientId);

                if (iTPACount > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = Globalization.GetString("TPACodeMapping.SaveTPA.Duplicate", userLogin.ClientId, userLogin.objUser.NlsCode.ToString());
                    objApiMessage.Type = MessageType.ERROR;
                    tpaCodeMapping.Errors.Add(objApiMessage);
                    return tpaCodeMapping;
                }
                else
                {
                    int iTPAId = Utilities.GetNextUID(userLogin.objRiskmasterDatabase.ConnectionString, "TPA_SYSTEM_NAME", userLogin.ClientId);
                    this.InsertTPAMapTablesIntoGlossary(userLogin, tpaCodeMapping.TPASystemName, iTPAId, configKeys, connectionStringKeys);
                    dictParams.Clear();
                    string sSQL = "INSERT INTO TPA_SYSTEM_NAME(TPA_ROW_ID,TPA_SYSTEM_NAME,TPA_SYSTEM)" +
                           "VALUES(~TPAId~,~TPASystemName~,~TPAName~)";
                    dictParams.Add("TPAId", iTPAId);
                    dictParams.Add("TPASystemName", tpaCodeMapping.TPASystemName);
                    dictParams.Add("TPAName", tpaCodeMapping.TPAName);
                    DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams);
                    tpaCodeMapping.TPAId = iTPAId;
                    return tpaCodeMapping;
                }
            }
            catch (RMAppException p_objRMExp)
            {
                throw p_objRMExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.SaveTPA.Error", userLogin.ClientId), p_objExp);
            }
        }

        /// <summary>
        /// Delete TPA Code Mapping.
        /// </summary>
        /// <param name="tpaMappingId">tpaMapping Id.</param>
        /// <param name="userLogin">userLogin instance.</param>
        /// <returns>True if deleted.</returns>
        internal bool DeleteMapping(int tpaMappingId, UserLogin userLogin)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                dictParams.Add("TPAMAPPINGId", tpaMappingId);
                string sSQL = "SELECT TPI_TABLE_ID FROM TPI_MAP_TABLES WHERE TPI_SYSTEM_ID = ~TPAMAPPINGId~";

                using (DbReader objReader = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams))
                {
                    if (objReader.Read())
                    {
                        dictParams.Clear();
                        dictParams.Add("tpaTableId", objReader.GetInt("TPI_TABLE_ID"));
                        DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, "DELETE FROM GLOSSARY WHERE TABLE_ID = ~tpaTableId~", dictParams);
                        DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, "DELETE FROM GLOSSARY_TEXT WHERE TABLE_ID = ~tpaTableId~", dictParams);
                    }
                }

                dictParams.Clear();
                dictParams.Add("TPAMAPPINGId", tpaMappingId);
                sSQL = "DELETE FROM TPI_MAP_TABLES WHERE TPI_SYSTEM_ID = ~TPAMAPPINGId~";
                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams);

                sSQL = "DELETE FROM TPA_SYSTEM_NAME WHERE TPA_ROW_ID = ~TPAMAPPINGId~";
                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams);
                return true;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.DeleteTPA.Error", userLogin.ClientId), p_objEx);
            }
        }

        /// <summary>
        /// Load ClaimDeletion Users.
        /// </summary>
        /// <param name="userLogin">userLogin instance.</param>
        /// <param name="securityConStr">security Connection String.</param>
        /// <returns>ClaimDeletion Users.</returns>
        internal ClaimDeletion LoadClaimDeletionUsers(UserLogin userLogin, string securityConStr)
        {
            string sql = string.Empty;
            DbReader objReader = null;
            ClaimDeletion objClaimDeletion = new ClaimDeletion();
            dynamic objItem = null;
            Hashtable objHashForms = null;
            Hashtable objHashUsers = null;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            Dictionary<string, object> dictElement;

            try
            {
                objHashForms = new Hashtable();
                objHashUsers = new Hashtable();
                sql = "SELECT * FROM USER_GROUPS ORDER BY GROUP_NAME";
                objClaimDeletion.AvailableUserGroups = new List<IDictionary<string, object>>();
                objClaimDeletion.SelectedUserList = new List<Dictionary<string, object>>();

                using (objReader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, sql))
                {
                    if (objReader != null)
                    {
                        while (objReader.Read())
                        {
                            objItem = new ExpandoObject() as IDictionary<string, object>;
                            objItem.value = objReader.GetInt32("GROUP_ID");
                            objItem.label = "*" + objReader.GetString("GROUP_NAME");
                            objClaimDeletion.AvailableUserGroups.Add(objItem);

                            objHashUsers.Add("g" + objReader["GROUP_ID"].ToString(), objReader["GROUP_NAME"].ToString());
                        }
                    }
                }

                dictParams.Add("DSNId", userLogin.DatabaseId);
                sql = "SELECT USER_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME, USER_DETAILS_TABLE.LOGIN_NAME FROM USER_TABLE,USER_DETAILS_TABLE WHERE USER_TABLE.USER_ID=USER_DETAILS_TABLE.USER_ID AND USER_DETAILS_TABLE.DSNID= ~DSNId~ ORDER BY USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME";

                using (objReader = DbFactory.ExecuteReader(securityConStr, sql, dictParams))
                {
                    if (objReader != null)
                    {
                        while (objReader.Read())
                        {
                            objItem = new ExpandoObject() as IDictionary<string, object>;
                            objItem.value = objReader.GetInt32("USER_ID");
                            objItem.label = (objReader.GetString("FIRST_NAME") + " "
                               + objReader.GetString("LAST_NAME")).Trim() + " (" + objReader.GetString("LOGIN_NAME") + ")";
                            objClaimDeletion.AvailableUserGroups.Add(objItem);

                            objHashUsers.Add("u" + objReader["USER_ID"].ToString(), objItem.label);
                        }
                    }
                }

                sql = "SELECT * FROM CLAIMS_DEL_USERS WHERE CLAIMS_DEL_USERS.DATA_SOURCE_ID = ~DSNId~";
                using (objReader = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql, dictParams))
                {
                    if (objReader != null)
                    {
                        while (objReader.Read())
                        {
                            objItem = new ExpandoObject() as IDictionary<string, object>;
                            dictElement = new Dictionary<string, object>();
                            dictElement.Add("value", objReader.GetInt32("MEMBER_ID"));

                            if (objReader.GetBoolean("ISGROUP"))
                            {
                                dictElement.Add("usertype", "G");
                                if (objHashUsers.ContainsKey("g" + objReader["MEMBER_ID"].ToString()))
                                {
                                    dictElement.Add("title", objHashUsers["g" + objReader["MEMBER_ID"].ToString()].ToString());
                                }
                                else
                                {
                                    dictElement.Add("title", string.Empty);
                                }

                                if (string.IsNullOrEmpty(objClaimDeletion.SelectedUsers))
                                {
                                    objClaimDeletion.SelectedUsers = "g" + dictElement["value"];
                                }
                                else
                                {
                                    objClaimDeletion.SelectedUsers += "|" + "g" + dictElement["value"];
                                }
                            }
                            else
                            {
                                dictElement.Add("usertype", "U");
                                if (objHashUsers.ContainsKey("u" + objReader["MEMBER_ID"].ToString()))
                                {
                                    dictElement.Add("title", objHashUsers["u" + objReader["MEMBER_ID"].ToString()].ToString());
                                }
                                else
                                {
                                    dictElement.Add("title", string.Empty);
                                }

                                if (string.IsNullOrEmpty(objClaimDeletion.SelectedUsers))
                                {
                                    objClaimDeletion.SelectedUsers = "u" + dictElement["value"];
                                }
                                else
                                {
                                    objClaimDeletion.SelectedUsers += "|" + "u" + dictElement["value"];
                                }
                            }

                            objClaimDeletion.SelectedUserList.Add(dictElement);
                        }
                    }
                }

                return objClaimDeletion;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ClaimDeletionTool.Get.Error"), p_objEx);
            }
            finally
            {
                if (objHashForms != null)
                {
                    objHashForms.Clear();
                }

                if (objHashUsers != null)
                {
                    objHashUsers.Clear();
                }
            }
        }

        /// <summary>
        /// Save ClaimDeletion User.
        /// </summary>
        /// <param name="claimDeletion">claimDeletion user instance.</param>
        /// <param name="userLogin">userLogin instance.</param>
        /// <returns>True if deleted.</returns>
        internal bool SaveUser(ClaimDeletion claimDeletion, UserLogin userLogin)
        {
            string sql = string.Empty;
            string[] arrUsers;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();

            try
            {
                dictParams.Add("DSNID", userLogin.DatabaseId);
                sql = "DELETE FROM CLAIMS_DEL_USERS WHERE  DATA_SOURCE_ID = ~DSNID~";
                DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, sql, dictParams);

                if (!string.IsNullOrEmpty(claimDeletion.SelectedUsers))
                {
                    arrUsers = claimDeletion.SelectedUsers.Split('|');
                    if (arrUsers.Length > 0)
                    {
                        for (int i = 0; i < arrUsers.Length; i++)
                        {
                            if (arrUsers[i].ToString().Trim() != string.Empty)
                            {
                                dictParams.Clear();
                                dictParams.Add("MEMBERID", arrUsers[i].ToString().Substring(1));
                                dictParams.Add("DSNID", userLogin.DatabaseId);
                                if (arrUsers[i].ToString().Substring(0, 1) == "g")
                                {
                                    dictParams.Add("ISGROUP", 1);
                                }
                                else
                                {
                                    dictParams.Add("ISGROUP", 0);
                                }

                                sql = "INSERT INTO CLAIMS_DEL_USERS(MEMBER_ID, DATA_SOURCE_ID,ISGROUP) VALUES(~MEMBERID~, ~DSNID~, ~ISGROUP~)";
                                DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, sql, dictParams);
                            }
                        }
                    }
                }

                return true;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ClaimDeletionTool.Save.Error"), p_objEx);
            }
        }

        /// <summary>
        /// Retrieves System Setting.
        /// </summary>
        /// <param name="key">key of the setting</param>
        /// <param name="userLogin">UserLogin instance.</param>
        /// <param name="configKeys">appsetting keys.</param>
        /// <param name="connectionStringKeys">connectionString Keys.</param>
        /// <returns>True if setting is enabled; Flase if setting is disabled.</returns>
        internal bool GetSysSettings(string key, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            SysSettings objSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionStringKeys);
            return Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings(key));
        }

        private bool InsertTPAMapTablesIntoGlossary(UserLogin userLogin, string p_SystemTableName, int iTPAid, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            DbReader objReader = null;
            int iCount = 0;
            int iPSTableId = 0;
            string sPSTableName = string.Empty;
            string sSQL = string.Empty;
            string sSQLInsert = string.Empty;
            int iRMXTableId = 0;
            int iRowId = 0;
            string sRMXTableName = string.Empty;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();

            try
            {
                using (LocalCache objCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionStringKeys))
                {
                    sSQL = "SELECT TPARISK_TABLE_NAME,TPARISK_ROW_ID FROM TPA_RISMASTER_TABLES";

                    using (objReader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                    {
                        while (objReader.Read())
                        {
                            dictParams.Clear();
                            sRMXTableName = objReader.GetString("TPARISK_TABLE_NAME");
                            iRowId = objReader.GetInt32("TPARISK_ROW_ID");
                            sPSTableName = p_SystemTableName + "_" + sRMXTableName;
                            iRMXTableId = objCache.GetTableId(sRMXTableName);
                            sSQL = "SELECT COUNT(TABLE_ID) FROM GLOSSARY WHERE SYSTEM_TABLE_NAME= ~TableName~";
                            dictParams.Add("TableName", sPSTableName);
                            iCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams), userLogin.ClientId);

                            if (iCount == 0)
                            {
                                sSQL = "SELECT NEXT_UNIQUE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = 'GLOSSARY'";
                                using (DbReader objReaderGlos = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                                {
                                    if (objReaderGlos.Read())
                                    {
                                        iPSTableId = objReaderGlos.GetInt("NEXT_UNIQUE_ID");
                                        objReaderGlos.Close();
                                        dictParams.Clear();
                                        dictParams.Add("TABLEID", iPSTableId + 1);
                                        DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, "UPDATE GLOSSARY SET NEXT_UNIQUE_ID=~TABLEID~ WHERE SYSTEM_TABLE_NAME='GLOSSARY'", dictParams);
                                    }
                                }

                                // insert values into glossary table
                                dictParams.Clear();
                                dictParams.Add("TableId", iPSTableId);
                                dictParams.Add("TableName", sPSTableName);
                                sSQLInsert = "INSERT INTO GLOSSARY (TABLE_ID, SYSTEM_TABLE_NAME, GLOSSARY_TYPE_CODE, NEXT_UNIQUE_ID, DELETED_FLAG, REQD_REL_TABL_FLAG, ATTACHMENTS_FLAG, REQD_IND_TABL_FLAG, LINE_OF_BUS_FLAG) VALUES( ~TableId~ ,~TableName~,3,1,0,0,0,0,0)";
                                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSQLInsert, dictParams);

                                // insert values into GLOSSARY_TEXT table
                                dictParams.Clear();
                                dictParams.Add("TableId", iPSTableId);
                                dictParams.Add("TableName", sPSTableName);
                                dictParams.Add("DateAdded", DateTime.Now.ToString("yyyyMMddHHmmss"));
                                dictParams.Add("DateUpdated", DateTime.Now.ToString("yyyyMMddHHmmss"));
                                dictParams.Add("AddedUser", userLogin.objUser.Name);
                                dictParams.Add("UpdatedUser", userLogin.objUser.Name);
                                sSQLInsert = "INSERT INTO GLOSSARY_TEXT (TABLE_ID, TABLE_NAME, LANGUAGE_CODE ,DTTM_RCD_ADDED ,DTTM_RCD_LAST_UPD ,ADDED_BY_USER ,UPDATED_BY_USER) VALUES(~TableId~,~TableName~,1033,~DateAdded~,~DateUpdated~,~AddedUser~,~UpdatedUser~)";
                                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSQLInsert, dictParams);

                                // update glosary timestamp
                                string sTimeStamp = DateTime.Now.ToString("yyyyMMddHHmm00");
                                dictParams.Clear();
                                dictParams.Add("TimeStamp", sTimeStamp);
                                dictParams.Add("TableName", sPSTableName);
                                sSQLInsert = "UPDATE GLOSSARY SET DTTM_LAST_UPDATE = ~TimeStamp~  WHERE SYSTEM_TABLE_NAME = ~TableName~";
                                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSQLInsert, dictParams);

                                dictParams.Clear();
                                dictParams.Add("RMXTableId", iRMXTableId);
                                dictParams.Add("TableId", iPSTableId);
                                dictParams.Add("TPAid", iTPAid);
                                sSQLInsert = "INSERT INTO TPI_MAP_TABLES(RMX_TABLE_ID,TPI_TABLE_ID,TPI_SYSTEM_ID) VALUES (~RMXTableId~,~TableId~,~TPAid~)";
                                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSQLInsert, dictParams);
                            }
                        }
                    }
                }

                return true;
            }
            catch (RMAppException p_objRMExp)
            {
                Log.Write(p_objRMExp.Message + " Stack Trace: " + p_objRMExp.StackTrace, Log.LOG_CATEGORY_DEFAULT, userLogin.ClientId);
                throw p_objRMExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("SetUpTPASystem.InsertTPAMapTablesIntoGlossary.Error", userLogin.ClientId), p_objExp);
            }
        }
    }
}
