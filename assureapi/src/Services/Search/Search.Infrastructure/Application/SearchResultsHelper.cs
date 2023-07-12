// <copyright file="SearchResultsHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Search.Infrastructure.Helpers
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.Dynamic;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Search.API.Helpers;
    using Search.Application.Models;

    /// <summary>
    /// SearchResultsHelper class.
    /// </summary>
    internal class SearchResultsHelper
    {
        private readonly UserLogin userLogin;
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchResultsHelper"/> class.
        /// </summary>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="userLogin">userLogin.</param>
        internal SearchResultsHelper(IConfiguration configuration, ConnectionStrings connectionStrings, UserLogin userLogin)
        {
            this.configuration = configuration;
            this.userLogin = userLogin;
            this.connectionStrings = connectionStrings;
            this.SysSettingsGlobal = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings);
            this.DbConnection = DbFactory.GetDbConnection(userLogin.objRiskmasterDatabase.ConnectionString);
            this.SetDatabasetype(this.DbConnection);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchResultsHelper"/> class.
        /// </summary>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="objConnection">objConnection.</param>
        internal SearchResultsHelper(IConfiguration configuration, ConnectionStrings connectionStrings, UserLogin userLogin, DbConnection objConnection)
        {
            this.configuration = configuration;
            this.userLogin = userLogin;
            this.SysSettingsGlobal = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings);
            this.DbConnection = objConnection;
            this.SetDatabasetype(this.DbConnection);
        }

        /// <summary>
        /// Gets or sets sysSettingsGlobal.
        /// </summary>
        internal SysSettings SysSettingsGlobal { get; set; }

        /// <summary>
        ///  Gets or sets the Db Connection.
        /// </summary>
        internal DbConnection DbConnection { get; set; }

        /// <summary>
        /// Gets or sets the Database Type.
        /// </summary>
        internal string DatabaseType { get; set; }

        /// <summary>
        /// CaseCODE_MULTILOOKUP.
        /// </summary>
        /// <param name="moduleSpecificData">moduleSpecificData.</param>
        /// <param name="objCache">objCache.</param>
        /// <param name="objParm">objParm.</param>
        /// <returns>string.</returns>
        internal static string CaseCODE_MULTILOOKUP(string moduleSpecificData, LocalCache objCache, dynamic objParm)
        {
            string result = string.Empty;
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            List<DisplayField> lstFieldsForCommaSeparatedList = objParm.fieldsForCommaSepaartedList;
            string columnheader = string.IsNullOrEmpty(objParm.columnHeader) ? string.Empty : objParm.columnHeader;
            if (moduleSpecificData != "Yes" && moduleSpecificData != "No")
            {
                if (lstFieldsForCommaSeparatedList != null && lstFieldsForCommaSeparatedList.Any(x => x.Text.ToLower() == columnheader.ToLower()))
                {
                    result = FieldsForCommaSeparated(tmpResult, ref moduleSpecificData, objCache, ref tmp);
                }
                else
                {
                    objCache.GetCodeInfo(Conversion.ConvertStrToInteger(moduleSpecificData), ref tmp, ref tmpResult);
                    if (tmp != string.Empty && tmpResult != string.Empty)
                    {
                        filler = " - ";
                    }

                    result = tmp + filler + tmpResult;
                }
            }
            else
            {
                result = moduleSpecificData;
            }

            return result;
        }

        /// <summary>
        /// Replaces the special character to words.
        /// </summary>
        /// <param name="strReplace">The string replace.</param>
        /// <returns>strRepalceString.</returns>
        internal static string ReplaceSpecialCharacterToWords(string strReplace)
        {
            string strRepalceString = strReplace.Replace(" ", "SBLANK").Replace("/", "SBSLASH")
                    .Replace("~", "STILED").Replace("!", "SXCLAIMATION").Replace("@", "SATADD")
                    .Replace("#", "SHASH").Replace("$", "SDOLLAR").Replace("%", "SPERCENT").Replace("^", "SCAP")
                    .Replace("&", "SAMPERSAND").Replace("*", "SSTAR").Replace("(", "SUBRACE").Replace(")", "SLBRACE")
                    .Replace("-", "SDASH").Replace("\"", "SFSLASH").Replace("?", "SQUES").Replace(".", "SDOTS");
            return strRepalceString;
        }

        /// <summary>
        /// PrepareOtherTempSQL.
        /// </summary>
        /// <param name="fieldNames">fieldNames.</param>
        /// <param name="orderby">orderby.</param>
        /// <param name="startindex">startindex.</param>
        /// <param name="endindex">endindex.</param>
        /// <param name="fromClause">fromClause.</param>
        /// <param name="whereClause">whereClause.</param>
        /// <param name="sendAllResults">sendAllResults.</param>
        /// <returns>string.</returns>
        internal static string PrepareOtherTempSQL(string fieldNames, string orderby, long startindex, long endindex, string fromClause, string whereClause, bool sendAllResults)
        {
            string temp;
            if (!string.IsNullOrEmpty(whereClause))
            {
                temp = "SELECT " + fieldNames + ", ROW_NUMBER() OVER( ORDER BY " + orderby + ")  RNO FROM " + fromClause + " WHERE " + whereClause;
            }
            else
            {
                temp = "SELECT " + fieldNames + ", ROW_NUMBER() OVER( ORDER BY " + orderby + ")  RNO FROM " + fromClause;
            }

            if (sendAllResults)
            {
                return string.IsNullOrEmpty(orderby) ? temp : temp + " ORDER BY " + orderby;
            }

            return "SELECT * FROM  (" + temp + " )  RESULTS WHERE RESULTS.RNO >= " + startindex + " AND RESULTS.RNO <= " + endindex + " ORDER BY  RESULTS.RNO ASC ";
        }

        /// <summary>
        /// GetCurrencyCodeAndAmount.
        /// </summary>
        /// <param name="moduleSpecificData">moduleSpecificData.</param>
        /// <param name="currencyCode">currencyCode.</param>
        /// <param name="amount">amount.</param>
        internal static void GetCurrencyCodeAndAmount(string moduleSpecificData, ref int currencyCode, ref double amount)
        {
            if (!string.IsNullOrEmpty(moduleSpecificData))
            {
                string[] arrCurrency = moduleSpecificData.Split('_');
                if (string.Equals(moduleSpecificData.Trim(), "_"))
                {
                    amount = 0;
                    currencyCode = 0;
                }
                else if (arrCurrency != null)
                {
                    if (arrCurrency.Length > 1)
                    {
                        amount = Conversion.CastToType<double>(arrCurrency[0].Trim(), out bool success);
                        currencyCode = int.Parse(arrCurrency[1].Trim());
                    }
                    else
                    {
                        amount = Conversion.CastToType<double>(arrCurrency[0].Trim(), out bool sucess);
                        currencyCode = 0;
                    }
                }
            }
        }

        private static string GetRestrictTableData(string tableRestrict, ref string[] arrRestrictTables)
        {
            string restrictTables = string.Empty;
            if (!string.IsNullOrEmpty(tableRestrict) && tableRestrict.Trim().Length > 0)
            {
                arrRestrictTables = tableRestrict.Split(",".ToCharArray());
                for (int index = 0; index < arrRestrictTables.Length; index++)
                {
                    restrictTables = index == 0 ? "'" + arrRestrictTables[index] + "'" : restrictTables + ",'" + arrRestrictTables[index] + "'";
                }
            }

            return restrictTables;
        }

        private static void SetSearchJson(bool displayOnly, Field fields, SearchRender outSearchJson, ref int tabIndex)
        {
            if (displayOnly)
            {
                outSearchJson.DisplayFields.Add(fields);
            }
            else
            {
                fields.TabIndex = tabIndex.ToString();
                tabIndex += 1;
                outSearchJson.SearchFields.Add(fields);
            }
        }

        private static void GetFieldsOnLevel(Field fields, LocalCache objCache)
        {
            long level = Convert.ToInt64(fields.ItemType);

            if (level == 0)
            {
                fields.Level = Convert.ToString(level);
                fields.TableId = string.Empty;
                fields.Type = "orghlookuptext";
                fields.Label = fields.Text;
                dynamic params5 = new ExpandoObject();
                params5.tableName = "orgh";
                params5.sFieldName = fields.Name;
                params5.fieldTitle = string.Empty;
                params5.desSearch = string.Empty;
                params5.sFilter = string.Empty;
                params5.key = "orgh";
                fields.Params = params5;
            }
            else if (level >= 1005 && level <= 1012)
            {
                fields.Level = Convert.ToString(level);
                fields.Type = "orghlookuptext";
                fields.Label = fields.Text;
                dynamic params6 = new ExpandoObject();
                params6.tableName = "orgh";
                params6.sFieldName = fields.Name;
                params6.fieldTitle = string.Empty;
                params6.desSearch = string.Empty;
                params6.sFilter = string.Empty;
                params6.key = "orgh";
                fields.Params = params6;
            }
            else
            {
                string sTable = objCache.GetTableName(Convert.ToInt32(level));
                fields.Level = Convert.ToString(sTable);
                if (sTable != "OTHER_PEOPLE")
                {
                    fields.TableId = sTable;
                }

                fields.Type = "entity";
                fields.Label = fields.Text;
                dynamic params10 = new ExpandoObject();
                params10.tableName = fields.Table;
                params10.sFieldName = fields.Name;
                params10.fieldTitle = string.Empty;
                params10.desSearch = string.Empty;
                params10.sFilter = string.Empty;
                params10.key = "codes";
                fields.Params = params10;
            }
        }

        private static string GetQueryOnRestrictTables(string restrictTables, string[] arrRestrictTables, int catId, Field field)
        {
            string query = "SELECT GLOSSARY.TABLE_ID,GLOSSARY_TEXT.TABLE_NAME FROM GLOSSARY,GLOSSARY_TEXT";
            if (restrictTables != "'otherpeople'")
            {
                query += string.Format(" WHERE GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID AND GLOSSARY.GLOSSARY_TYPE_CODE IN ( {0} ) ", field.CodeTable.Replace("|", ","));
                if (arrRestrictTables != null && arrRestrictTables.Length > 1)
                {
                    query += string.Format("AND GLOSSARY.SYSTEM_TABLE_NAME IN ( {0} ) ORDER BY GLOSSARY_TEXT.TABLE_NAME", restrictTables);
                }
                else if (catId == 27)
                {
                    query += " ORDER BY GLOSSARY_TEXT.TABLE_ID";
                }
                else
                {
                    query += " ORDER BY GLOSSARY_TEXT.TABLE_NAME";
                }
            }
            else
            {
                query += " WHERE GLOSSARY_TEXT.TABLE_ID=GLOSSARY.TABLE_ID AND GLOSSARY.GLOSSARY_TYPE_CODE=7 ORDER BY GLOSSARY_TEXT.TABLE_NAME";
            }

            return query;
        }

        private static string GetCodeIdValues(Field objField)
        {
            if (objField.CodeIDValues != null && objField.CodeIDValues.Count > 0)
            {
                return string.Join(",", objField.CodeIDValues.Select(x => x.CodeId));
            }

            return string.Empty;
        }

        private static string GetFormNameOnCatId(SearchRun objSearchRun)
        {
            string formName;
            switch (objSearchRun.CatId)
            {
                case ConstGlobals.ENTITYSEARCH:
                    formName = "ENTITY";
                    break;
                default:
                    formName = objSearchRun.FormName;
                    break;
            }

            return formName;
        }

        private static string GetSafeString(DbReader objReader, string fieldName)
        {
            if (objReader.GetValue(fieldName) != DBNull.Value && objReader.GetValue(fieldName).ToString().ToUpper() != "NULL")
            {
                return Conversion.ConvertObjToStr(objReader.GetValue(fieldName));
            }
            else
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Gets the name of the search.
        /// </summary>
        /// <param name="searchCat">The search cat.</param>
        /// <returns>Search Name.</returns>
        private static string GetSearchName(string searchCat)
        {
            string searchName;
            switch (searchCat.ToLower())
            {
                case "claimgc": // Claim search
                case "claimwc":
                case "claimva":
                case "claimdi":
                case "claim":
                case "claimlc":
                case "claimhc":
                    searchName = "Claim";
                    break;
                case "event": // Event search
                    searchName = "Event";
                    break;
                case "piemployee":
                case "employee": // employee search
                case "employee.lastname":
                case "employees":

                    searchName = "Employee";
                    break;
                case "entity":
                case "people":
                case "entitymaint":
                    searchName = "Entity";
                    break;
                case "vehicle": // vehicle search
                    searchName = "Vehicle";
                    break;
                case "policy": // policy search
                    searchName = "Policy Tracking";
                    break;
                case "payment":
                case "funds": // payment search
                    searchName = "Payment";
                    break;
                case "pipatient":
                case "patient": // patient search
                    searchName = "Patient";
                    break;
                case "piphysician":
                case "physician": // physician search
                    searchName = "Physician";
                    break;
                case "pimedstaff":
                case "medstaff": // medstaff search
                case "staff":
                    searchName = "Medical Staff";
                    break;
                case "adm":
                case "at":
                    searchName = "Admin Tracking";
                    break;
                case "dp":
                case "plan":
                case "displan": // Adding "displan" to execute "Return to Search" in case of Disability Plan
                    searchName = "Disability Plan";
                    break;
                case "policyenh":
                case "policyenhal":
                case "policyenhgl":
                case "policyenhpc":
                case "policyenhwc":
                case "policybilling":
                    searchName = "Policy Management";
                    break;
                case "leaveplan":
                    searchName = "Leave Plan";
                    break;
                case "admintracking":
                    searchName = "Admin Tracking";
                    break;
                case "propertyunit":
                    searchName = "Property";
                    break;
                case "diary":
                    searchName = "Diary";
                    break;
                case "catastrophe":
                    searchName = "Catastrophe";
                    break;
                case "driver":
                    searchName = "Driver";
                    break;
                case "address":
                    searchName = "Address";
                    break;
                case "orghierarchy":
                    searchName = "Org. Hierarchy";
                    break;
                case "customhierarchy":
                    searchName = "Custom Hierarchy";
                    break;
                case "clientprog":
                    searchName = "Client Program";
                    break;
                case "bankaccount":
                    searchName = "Bank Account";
                    break;
                default:
                    searchName = "Entity";
                    break;
            }

            return searchName;
        }

        /// <summary>
        /// ExistsInArray.
        /// </summary>
        /// <param name="p_arrlstArray">p_arrlstArray.</param>
        /// <param name="p_sItem">p_sItem.</param>
        /// <returns>bool.</returns>
        internal static bool ExistsInArray(List<string> p_arrlstArray, string p_sItem)
        {
            return p_arrlstArray.Contains(p_sItem);
        }

        /// <summary>
        /// ReplaceFieldName.
        /// </summary>
        /// <param name="fieldnames">fieldnames.</param>
        /// <returns>string.</returns>
        internal static string ReplaceFieldName(string fieldnames)
        {
            fieldnames = fieldnames.Replace("FUNDS.PMT_CURRENCY_AMOUNT", "CONCAT( CONCAT( FUNDS.PMT_CURRENCY_AMOUNT , '_') , FUNDS.PMT_CURRENCY_CODE)");
            fieldnames = fieldnames.Replace("FUNDS.CLAIM_CURRENCY_AMOUNT", "CONCAT( CONCAT( FUNDS.CLAIM_CURRENCY_AMOUNT , '_') , FUNDS.CLAIM_CURRENCY_CODE)");
            return fieldnames;
        }

        /// <summary>
        /// Get Form name on Entity RoleOn.
        /// </summary>
        /// <param name="p_iTableId">p_iTableId.</param>
        /// <returns>Entity form Name.</returns>
        internal static string GetFormNameEntiyRoleOn(int p_iTableId)
        {
            if (p_iTableId >= 1005 && p_iTableId <= 1012)
            {
                return "orghierarchymaint|" + p_iTableId;
            }
            else
            {
                return "entitymaint";
            }
        }

        /// <summary>
        /// GetClaimFilters.
        /// </summary>
        /// <param name="sql">sql.</param>
        /// <param name="arr">arr.</param>
        /// <param name="lineOfBussiness">lineOfBussiness.</param>
        /// <param name="addBracket">addBracket.</param>
        internal static void GetClaimFilters(StringBuilder sql, string[,] arr, string lineOfBussiness, ref int addBracket)
        {
            StringBuilder typeFilter = new StringBuilder();
            StringBuilder typeFilter1 = new StringBuilder();
            StringBuilder typeFilter2 = new StringBuilder();
            for (int i = 0; i < Convert.ToInt32(arr.Length / 2); i++)
            {
                if (arr[i, 0] != "0" && arr[i, 1] != "0")
                {
                    if (i > 0 && typeFilter.Length > 0)
                    {
                        typeFilter.Append(" AND ");
                    }

                    typeFilter.Append("NOT(CLAIM.CLAIM_TYPE_CODE =" + arr[i, 0]
                            + " AND "
                            + "CLAIM.CLAIM_STATUS_CODE =" + arr[i, 1]
                            + ")");
                }
                else if (arr[i, 0] != "0" || arr[i, 1] != "0")
                {
                    SettypeFilter(ref typeFilter1, arr, i, ref typeFilter2);
                }

                Setsql(typeFilter, typeFilter1, typeFilter2, lineOfBussiness, ref addBracket, ref sql);
            }
        }

        /// <summary>
        /// SettypeFilter.
        /// </summary>
        /// <param name="typeFilter1">typeFilter1.</param>
        /// <param name="arr">arr.</param>
        /// <param name="i">i.</param>
        /// <param name="typeFilter2">typeFilter2.</param>
        internal static void SettypeFilter(ref StringBuilder typeFilter1, string[,] arr, int i, ref StringBuilder typeFilter2)
        {
            if (arr[i, 0] == "0")
            {
                if (i > 0 && typeFilter2.Length > 0)
                {
                    typeFilter2.Append(",");
                }

                typeFilter2.Append(arr[i, 1]);

                return;
            }

            if (i > 0 && typeFilter1.Length > 0)
            {
                typeFilter1.Append(",");
            }

            typeFilter1.Append(arr[i, 0]);
        }

        /// <summary>
        /// Setsql.
        /// </summary>
        /// <param name="typeFilter">typeFilter.</param>
        /// <param name="typeFilter1">typeFilter1.</param>
        /// <param name="typeFilter2">typeFilter2.</param>
        /// <param name="lineOfBussiness">lineOfBussiness.</param>
        /// <param name="addBracket">addBracket.</param>
        /// <param name="sql">sql.</param>
        internal static void Setsql(StringBuilder typeFilter, StringBuilder typeFilter1, StringBuilder typeFilter2, string lineOfBussiness, ref int addBracket, ref StringBuilder sql)
        {
            StringBuilder claimLimitFilter = new StringBuilder();

            if (typeFilter.Length > 0)
            {
                claimLimitFilter.Append(typeFilter);
            }

            if (typeFilter1.Length > 0)
            {
                claimLimitFilter.Append(!string.IsNullOrEmpty(claimLimitFilter.ToString()) ? " AND " : " ");
                claimLimitFilter.Append("CLAIM.CLAIM_TYPE_CODE NOT IN (" + typeFilter1 + ")");
            }

            if (typeFilter2.Length > 0)
            {
                claimLimitFilter.Append(!string.IsNullOrEmpty(claimLimitFilter.ToString()) ? " AND " : " ");
                claimLimitFilter.Append("CLAIM.CLAIM_TYPE_CODE NOT IN (" + typeFilter2 + ")");
            }

            if (string.IsNullOrEmpty(sql.ToString()))
            {
                addBracket = 1;
                sql.Append(" ((CLAIM.LINE_OF_BUS_CODE= " + lineOfBussiness + " AND " + claimLimitFilter + ")");
            }
            else
            {
                sql.Append(" OR (CLAIM.LINE_OF_BUS_CODE= " + lineOfBussiness + " AND " + claimLimitFilter + ")");
            }
        }

        /// <summary>
        /// CaseORGH_LOOKUP.
        /// </summary>
        /// <param name="moduleSpecificData">moduleSpecificData.</param>
        /// <param name="objCache">objCache.</param>
        /// <returns>string.</returns>
        internal static string CaseORGH_LOOKUP(string moduleSpecificData, LocalCache objCache)
        {
            string result;
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            objCache.GetOrgInfo(Conversion.ConvertStrToInteger(moduleSpecificData), ref tmp, ref tmpResult);
            if (tmp != string.Empty && tmpResult != string.Empty)
            {
                filler = " - ";
            }

            result = tmp + filler + tmpResult;
            return result;
        }

        /// <summary>
        /// CaseENTITY.
        /// </summary>
        /// <param name="moduleSpecificData">moduleSpecificData.</param>
        /// <param name="objCache">objCache.</param>
        /// <returns>string.</returns>
        internal static string CaseENTITY(string moduleSpecificData, LocalCache objCache)
        {
            string result;
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            objCache.GetEntityInfo(Conversion.ConvertStrToLong(moduleSpecificData), ref tmp, ref tmpResult);
            result = (!string.IsNullOrEmpty(tmp) && !string.IsNullOrEmpty(tmpResult)) ? tmpResult + ", " + tmp : tmp + " " + tmpResult;
            result = result.Trim();
            return result;
        }

        /// <summary>
        /// FormatDisplayField.
        /// </summary>
        /// <param name="objParm">objParm.</param>
        /// <param name="moduleSpecificData">moduleSpecificData.</param>
        /// <param name="col">col.</param>
        /// <param name="arrlstFieldTypes">arrlstFieldTypes.</param>
        /// <param name="objCache">objCache.</param>
        /// <param name="codeId">codeId.</param>
        /// <param name="langCode">langCode.</param>
        /// <returns>string.</returns>
        internal string FormatDisplayField(dynamic objParm, string moduleSpecificData, int col, ArrayList arrlstFieldTypes, LocalCache objCache, out string codeId, string langCode = "1033")
        {
            string result = string.Empty;
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            bool inSuccess;
            codeId = string.Empty;
            try
            {
                switch (arrlstFieldTypes[col - 1].ToString())
                {
                    case GlobalConstants.CHECK_BOX:
                        result = ((moduleSpecificData != string.Empty) && (moduleSpecificData != "0")) ? "Yes" : "No";
                        break;
                    case GlobalConstants.CODE_LOOKUP:
                    case GlobalConstants.CODE:
                    case GlobalConstants.CODE_MULTILOOKUP:
                        result = CaseCODE_MULTILOOKUP(moduleSpecificData, objCache, objParm);
                        codeId = moduleSpecificData;
                        break;
                    case GlobalConstants.ORGH_LOOKUP:
                        result = CaseORGH_LOOKUP(moduleSpecificData, objCache);
                        codeId = moduleSpecificData;
                        break;
                    case GlobalConstants.ACCOUNT:
                        result = objCache.GetBankAccountName(Conversion.ConvertStrToInteger(moduleSpecificData));
                        break;
                    case GlobalConstants.STATE:
                    case GlobalConstants.MULTI_STATE:
                        objCache.GetStateInfo(Conversion.ConvertStrToInteger(moduleSpecificData), ref tmp, ref tmpResult);
                        if (tmp != string.Empty && tmpResult != string.Empty)
                        {
                            filler = " - ";
                        }

                        result = tmp + filler + tmpResult;
                        codeId = moduleSpecificData;
                        break;
                    case GlobalConstants.ENTITY_LIST:
                    case GlobalConstants.ENTITY:
                        result = CaseENTITY(moduleSpecificData, objCache);

                        break;
                    case GlobalConstants.CURRENCY:
                        result = this.SetCurrency(objParm, moduleSpecificData);
                        break;
                    case GlobalConstants.NUMERIC:
                        result = moduleSpecificData;
                        break;
                    case GlobalConstants.DOUBLE:
                        result = moduleSpecificData;
                        break;
                    case GlobalConstants.TEXT:
                        result = moduleSpecificData;
                        break;

                    case GlobalConstants.SSN:
                        result = this.SetSSNMask(objParm, moduleSpecificData);
                        break;
                    case GlobalConstants.DATE:
                        if (string.IsNullOrEmpty(objParm.UserDateFormat))
                        {
                            result = moduleSpecificData;
                        }
                        else
                        {
                            result = Conversion.GetUIDate(moduleSpecificData, langCode, this.userLogin.ClientId, this.configuration, this.connectionStrings);
                        }

                        break;
                    case GlobalConstants.TIME:
                        result = Conversion.GetDBTimeFormat(moduleSpecificData, "t");
                        break;
                    case GlobalConstants.TABLE_LIST:
                        result = objCache.GetUserTableName(Conversion.ConvertStrToLong(moduleSpecificData));
                        break;
                    case GlobalConstants.TEXTML:
                    case GlobalConstants.FREECODE:

                        result = moduleSpecificData;
                        result = result.Replace((char)13, ' ');
                        result = result.Replace((char)10, ' ');
                        break;
                    case GlobalConstants.ATTACHEDRECORD:
                        result = moduleSpecificData;
                        break;
                    case GlobalConstants.USER_LOOKUP + "|0":
                    case GlobalConstants.USER_LOOKUP + "|1":
                    case GlobalConstants.USER_MULTILOOKUP + "|0":
                    case GlobalConstants.USER_MULTILOOKUP + "|1":
                        string fieldType = arrlstFieldTypes[col - 1].ToString();
                        bool isUser = false;
                        if (Conversion.CastToType<int>(fieldType.Substring(fieldType.IndexOf("|") + 1, 1), out inSuccess) == 0)
                        {
                            isUser = true;
                        }

                        if (!isUser)
                        {
                            result = objCache.GetGroupName(Conversion.CastToType<int>(moduleSpecificData, out inSuccess), this.userLogin.DatabaseId);
                        }

                        break;
                    default:
                        throw new RMAppException(Globalization.GetString("ResultList.FormatDisplayField.FieldError", this.userLogin.ClientId));
                }

                return result;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("SearchResults.FormatDisplayField.FormatError", this.userLogin.ClientId), p_objException);
            }
        }

        /// <summary>
        /// Executes the search SQL.
        /// </summary>
        /// <param name="sqlQuery">The SQL query.</param>
        internal void ExecSearchSQL(string sqlQuery)
        {
            this.DbConnection.ExecuteNonQuery(this.PrepareTempSQL(sqlQuery));
        }

        /// <summary>
        /// PrepareTempSQL.
        /// </summary>
        /// <param name="sqlQuery">sqlQuery.</param>
        /// <returns>string.</returns>
        internal string PrepareTempSQL(string sqlQuery)
        {
            int position;
            int posTemp;
            string temp;
            string tempName;
            string shortTempName;
            string shortUserID;
            string tempOracle;
            temp = sqlQuery;
            position = temp.IndexOf("[INTO ");
            if (position != -1)
            {
                posTemp = temp.IndexOf("]", position + 6);
                tempName = temp.Substring(position + 6, posTemp - position - 6);
                switch (this.DatabaseType)
                {
                    case Constants.DB_SQLSRVR:
                        temp = temp.Substring(0, position - 1) + " INTO #" + tempName + " " + temp.Substring(posTemp + 1);
                        break;
                    case Constants.DB_ORACLE:
                        tempName = "S_" + tempName;
                        shortTempName = tempName.Length > 21 ? tempName.Substring(0, 21) : tempName;
                        shortUserID = this.userLogin.UserId.ToString().Length > 7 ? this.userLogin.UserId.ToString().Substring(0, 8) : this.userLogin.UserId.ToString();
                        this.CleanupSearchStoredProcOracle(shortTempName + "_" + shortUserID);
                        temp = "CREATE TABLE " + shortTempName + "_" + shortUserID + " PARALLEL AS " + temp.Substring(0, position - 1) + " " + temp.Substring(posTemp + 1);
                        break;
                }
            }

            ////replace temp table create (depending on DB)
            this.GetTempUserData(ref temp);

            ////Alter Index names on Oracle

            if (this.DatabaseType == Constants.DB_ORACLE && (temp.Substring(0, 13) == "CREATE INDEX " && temp.Substring(13, 1) != " "))
            {
                int index = temp.IndexOf("ON");
                string name = string.Empty;
                if (index != -1)
                {
                    name = temp.Substring(14);
                    name = name.Split(" ".ToCharArray())[0];
                }

                temp = "CREATE INDEX S_" + temp.Substring(14);
                if (name != string.Empty)
                {
                    tempOracle = "DROP INDEX " + "S_" + name;
                    this.DeleteOracleTables(tempOracle);
                }
            }

            temp = UpdateSquareBrackets(temp);
            return temp;
        }

        /// <summary>
        /// Gets the code list.
        /// </summary>
        /// <param name="tableId">The table identifier.</param>
        /// <param name="connectString">The connection string.</param>
        /// <returns>Code List.</returns>
        internal DataSet GetCodeList(string tableId, string connectString)
        {
            StringBuilder querySql;
            Dictionary<string, object> dictParams;
            querySql = new StringBuilder();
            querySql.Append("SELECT CODES.CODE_ID,CODES.SHORT_CODE,CODES_TEXT.CODE_DESC,CODES.LINE_OF_BUS_CODE FROM CODES,CODES_TEXT");
            querySql.AppendFormat(" WHERE CODES.TABLE_ID ={0}", "~TableID~");
            querySql.Append(" AND CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG = 0 AND CODES.CODE_ID <> 0");
            querySql.Append(" ORDER BY CODES.SHORT_CODE,CODES_TEXT.CODE_DESC");
            dictParams = new Dictionary<string, object>
            {
                { "TableID", tableId },
            };
            return DbFactory.ExecuteDataSet(connectString, querySql.ToString(), dictParams, this.userLogin.ClientId);
        }

        /// <summary>
        /// DeleteOracleTables.
        /// </summary>
        /// <param name="sqlQuery">sqlQuery.</param>
        internal void DeleteOracleTables(string sqlQuery)
        {
            try
            {
                if (this.DbConnection != null && this.DbConnection.State == ConnectionState.Open)
                {
                    this.DbConnection.ExecuteNonQuery(sqlQuery);
                }
                else
                {
                    using (DbConnection objconn = DbFactory.GetDbConnection(this.userLogin.objRiskmasterDatabase.ConnectionString))
                    {
                        if (objconn.State != ConnectionState.Open)
                        {
                            objconn.Open();
                        }

                        objconn.ExecuteNonQuery(sqlQuery);
                    }
                }
            }
            catch (Exception)
            {
                // do nothing
            }
        }

        /// <summary>
        /// GetTempUserData.
        /// </summary>
        /// <param name="temp">temp.</param>
        internal void GetTempUserData(ref string temp)
        {
            int position = temp.IndexOf("[");
            string tempName;
            int posTemp;
            string shortTempName;
            string shortUserID;

            while (position != -1)
            {
                posTemp = temp.IndexOf("]");
                tempName = temp.Substring(position + 1, posTemp - position - 1).Trim();
                switch (this.DatabaseType)
                {
                    case Constants.DB_SQLSRVR:
                        tempName = "#" + tempName;
                        break;
                    case Constants.DB_ORACLE:
                        tempName = "S_" + tempName;
                        shortTempName = tempName.Length > 21 ? tempName.Substring(0, 21) : tempName;
                        shortUserID = this.userLogin.UserId.ToString().Length > 7 ? this.userLogin.UserId.ToString().Substring(0, 8) : this.userLogin.UserId.ToString();
                        tempName = shortTempName + "_" + shortUserID;
                        break;
                }

                temp = temp.Substring(0, position) + tempName + temp.Substring(posTemp + 1);
                position = temp.IndexOf("[");
            }

            ////Replace | with AS or blank (depending on db)
            if (this.DatabaseType == Constants.DB_ORACLE)
            {
                temp = temp.Replace("||", "^%^~rmA^%^~");
                temp = temp.Replace("|", " ");
                temp = temp.Replace("^%^~rmA^%^~", " || ");
            }
            else
            {
                temp = temp.Replace("|", " ");
            }
        }

        /// <summary>
        /// CleanupSearchStoredProcOracle.
        /// </summary>
        /// <param name="tableName">tableName.</param>
        internal void CleanupSearchStoredProcOracle(string tableName)
        {
            DbCommand objCommand;
            DbParameter objParam;
            string strRegExpr = "^(?<CONN_STR_VALUE>[^;].+)UID=(?<UID_VALUE>[^;]+);PWD=(?<PWD_VALUE>[^;]+)[;]*$";
            const string USER_ID = "UID_VALUE";
            string strMatchValue;
            Match regExMatch = Regex.Match(this.userLogin.objRiskmasterDatabase.ConnectionString, strRegExpr, RegexOptions.IgnoreCase);
            strMatchValue = regExMatch.Groups[USER_ID].Value;
            objCommand = this.DbConnection.CreateCommand();
            objCommand.CommandType = System.Data.CommandType.StoredProcedure;
            objCommand.CommandText = "CLEANUPSEARCH";
            objParam = objCommand.CreateParameter();
            objParam.Direction = System.Data.ParameterDirection.Input;
            objParam.Value = tableName;
            objParam.ParameterName = "p_Table_Name";
            objCommand.Parameters.Add(objParam);
            objParam = objCommand.CreateParameter();
            objParam.Direction = System.Data.ParameterDirection.Input;
            objParam.Value = strMatchValue;
            objParam.ParameterName = "patientUserName";
            objCommand.Parameters.Add(objParam);
            objCommand.ExecuteNonQuery();
        }

        /// <summary>
        /// GetLinkOnCategoryId.
        /// </summary>
        /// <param name="catId">catId.</param>
        /// <param name="arrClaimSpecificData">arrClaimSpecificData.</param>
        /// <param name="fieldCount">fieldCount.</param>
        /// <param name="objCache">objCache.</param>
        /// <param name="objResponseJson">objResponseJson.</param>
        /// <param name="httpContextAccessor">HttpContextAccessor.</param>
        internal void GetLinkOnCategoryId(long catId, ref string[] arrClaimSpecificData, ref int fieldCount, LocalCache objCache, IDictionary<string, object> objResponseJson, IHttpContextAccessor httpContextAccessor)
        {
            if (arrClaimSpecificData[0] != string.Empty)
            {
                switch (catId)
                {
                    case 1:
                        this.ClaimCategoryLink(catId, ref arrClaimSpecificData, ref fieldCount, objCache, objResponseJson, httpContextAccessor);
                        break;
                    case 4:
                        this.EntityCategoryLink(ref arrClaimSpecificData, objCache, objResponseJson, httpContextAccessor);
                        break;
                    case 7:
                        this.PaymentCategoryLink(ref arrClaimSpecificData, objResponseJson, httpContextAccessor);
                        break;
                }
            }
        }

        /// <summary>
        /// Claim Category Link.
        /// </summary>
        /// <param name="catId">catId.</param>
        /// <param name="arrClaimSpecificData">arrClaimSpecificData.</param>
        /// <param name="fieldCount">fieldCount.</param>
        /// <param name="objCache">objCache.</param>
        /// <param name="objResponseJson">objResponseJson.</param>
        /// <param name="httpContextAccessor">HttpContextAccessor.</param>
        internal void ClaimCategoryLink(long catId, ref string[] arrClaimSpecificData, ref int fieldCount, LocalCache objCache, IDictionary<string, object> objResponseJson, IHttpContextAccessor httpContextAccessor)
        {
            int eventId = Convert.ToInt32(arrClaimSpecificData[0]);
            int lobCode = Convert.ToInt32(arrClaimSpecificData[1]);
            int claimId = Convert.ToInt32(arrClaimSpecificData[2]);
            arrClaimSpecificData = arrClaimSpecificData.Skip(2).ToArray();
            fieldCount = arrClaimSpecificData.Length - 1;
            string baseRequestUrl = this.GetBaseRequestUrl(httpContextAccessor);
            if (eventId > 0 && claimId > 0 && catId == 1)
            {
                string shortCode = string.Empty;
                string shortCodeDes = string.Empty;
                objCache.GetCodeInfo(lobCode, ref shortCode, ref shortCodeDes);
                var properties = new Dictionary<string, string>
                    {
                        { "href", baseRequestUrl + "/riskmasterapi/events/" + eventId + "/claim" + shortCode.ToLower().ToString() + "/" + claimId },
                        { "method", "GET" },
                        { "recordId", Convert.ToString(claimId) },
                        { "rel", "claim" + shortCode.ToLower().ToString() },
                    };
                var lstLinks = new List<Dictionary<string, string>>
                    {
                        properties,
                    };
                objResponseJson["links"] = lstLinks;
                objResponseJson["searchType"] = "claim";
            }
        }

        /// <summary>
        /// Entity Category Link.
        /// </summary>
        /// <param name="arrClaimSpecificData">arrClaimSpecificData.</param>
        /// <param name="objCache">objCache.</param>
        /// <param name="objResponseJson">objResponseJson.</param>
        /// <param name="httpContextAccessor">HttpContextAccessor.</param>
        internal void EntityCategoryLink(ref string[] arrClaimSpecificData, LocalCache objCache, IDictionary<string, object> objResponseJson, IHttpContextAccessor httpContextAccessor)
        {
            int entityId = Convert.ToInt32(arrClaimSpecificData[0]);
            if (entityId > 0)
            {
                string baseRequestUrl = this.GetBaseRequestUrl(httpContextAccessor);
                string entityFormName = this.GetEntityFormName(entityId, objCache);
                if (entityFormName == "people")
                {
                    var properties = new Dictionary<string, string>();
                    properties.Add("href", baseRequestUrl + "/riskmasterapi/People/" + entityId);
                    properties.Add("method", "GET");
                    properties.Add("recordId", Convert.ToString(entityId));
                    properties.Add("rel", "people");
                    objResponseJson["links"] = properties;
                    objResponseJson["searchType"] = "entity";
                }
                else if (entityFormName.IndexOf("orghierarchymaint") != -1)
                {
                    var properties = new Dictionary<string, string>();
                    properties.Add("href", baseRequestUrl + "/riskmasterapi/orghierarchyentities/" + entityId);
                    properties.Add("method", "GET");
                    properties.Add("recordId", Convert.ToString(entityId));
                    properties.Add("rel", "orghierarchyentities");
                    objResponseJson["links"] = properties;
                    objResponseJson["searchType"] = "entity";
                }
                else
                {
                    var properties = new Dictionary<string, string>();
                    properties.Add("href", baseRequestUrl + "/riskmasterapi/Entities/" + entityId);
                    properties.Add("method", "GET");
                    properties.Add("recordId", Convert.ToString(entityId));
                    properties.Add("rel", "entities");
                    objResponseJson["links"] = properties;
                    objResponseJson["searchType"] = "entity";
                }
            }
        }

        /// <summary>
        /// Payment Category Link.
        /// </summary>
        /// <param name="arrClaimSpecificData">arrClaimSpecificData.</param>
        /// <param name="objResponseJson">objResponseJson.</param>
        /// <param name="httpContextAccessor">HttpContextAccessor.</param>
        internal void PaymentCategoryLink(ref string[] arrClaimSpecificData, IDictionary<string, object> objResponseJson, IHttpContextAccessor httpContextAccessor)
        {
            int transId = Convert.ToInt32(arrClaimSpecificData[0]);
            if (transId > 0)
            {
                string baseRequestUrl = this.GetBaseRequestUrl(httpContextAccessor);
                var properties = new Dictionary<string, string>();
                properties.Add("href", baseRequestUrl + "/riskmasterapi/transaction/" + transId);
                properties.Add("method", "GET");
                properties.Add("recordId", Convert.ToString(transId));
                properties.Add("rel", "transaction");
                objResponseJson["links"] = properties;
                objResponseJson["searchType"] = "diary";
            }
        }

        /// <summary>
        /// Gets the name of the entity form.
        /// </summary>
        /// <param name="entityId">The entity identifier.</param>
        /// <param name="objCache">The Local cache.</param>
        /// <returns>Entity form Name.</returns>
        internal string GetEntityFormName(int entityId, LocalCache objCache)
        {
            int p_iTableId;
            if (entityId == 0)
            {
                return "entitymaint";
            }

            p_iTableId = objCache.GetOrgTableId(entityId);
            if (this.SysSettingsGlobal.UseEntityRole)
            {
                return GetFormNameEntiyRoleOn(p_iTableId);
            }

            if (p_iTableId == objCache.GetTableId("EMPLOYEES"))
            {
                return "employee";
            }
            else if (p_iTableId == objCache.GetTableId("PHYSICIANS"))
            {
                return "physician";
            }
            else if (p_iTableId == objCache.GetTableId("MEDICAL_STAFF"))
            {
                return "staff";
            }
            else
            {
                int glossType = objCache.GetGlossaryType(p_iTableId);
                if (glossType == 7)
                {
                    return "people";
                }
                else
                {
                    return GetFormNameEntiyRoleOn(p_iTableId);
                }
            }
        }

        /// <summary>
        /// Get Base RequestUrl.
        /// </summary>
        /// <param name="httpContextAccessor">httpContextAccessor.</param>
        /// <returns>BaseRequestUrl.</returns>
        internal string GetBaseRequestUrl(IHttpContextAccessor httpContextAccessor)
        {
            var request = httpContextAccessor.HttpContext;
            bool isHttps = request.Request.IsHttps;
            var scheme = CommonFunctions.GetServerRequestScheme(this.configuration, isHttps);
            return string.Concat(scheme, "://", request.Request.Host.ToUriComponent());
        }

        /// <summary>
        /// CaseSSN.
        /// </summary>
        /// <param name="moduleSpecificData">moduleSpecificData.</param>
        /// <returns>string.</returns>
        internal string CaseSSN(string moduleSpecificData)
        {
            string result = string.Empty;
            if (!string.IsNullOrEmpty(moduleSpecificData) && ((this.userLogin.IsAllowed(ConstGlobals.FULLMASK) || this.userLogin.IsAllowed(ConstGlobals.PARTIALMASK)) && this.userLogin.IsAllowed(ConstGlobals.ISMASKON)))
            {
                result = new Regex("\\d").Replace(moduleSpecificData, "#");
            }
            else if (!string.IsNullOrEmpty(moduleSpecificData))
            {
                result = moduleSpecificData.Replace("'", string.Empty);
            }

            return result;
        }

        /// <summary>
        /// CaseCURRENCY.
        /// </summary>
        /// <param name="moduleSpecificData">moduleSpecificData.</param>
        /// <returns>string.</returns>
        internal string CaseCURRENCY(string moduleSpecificData)
        {
            int currencyCode = 0;
            double amount = 0;
            string result;
            if (string.Equals(moduleSpecificData.Trim(), "_"))
            {
                result = CommonFunctions.ConvertByCurrencyCode(this.SysSettingsGlobal.BaseCurrencyType, 0, this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId, this.configuration);
            }
            else
            {
                GetCurrencyCodeAndAmount(moduleSpecificData, ref currencyCode, ref amount);

                if (currencyCode > 0)
                {
                    result = CommonFunctions.ConvertByCurrencyCode(currencyCode, amount, this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId, this.configuration);
                }
                else
                {
                    result = CommonFunctions.ConvertByCurrencyCode(this.SysSettingsGlobal.BaseCurrencyType, amount, this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId, this.configuration);
                }
            }

            return result;
        }

        private static string UpdateSquareBrackets(string query)
        {
            query = query.Replace("squarebracketstart", "[");
            query = query.Replace("squarebracketend", "]");
            return query;
        }

        private static string FieldsForCommaSeparated(string tmpResult, ref string moduleSpecificData, LocalCache objCache, ref string tmp)
        {
            string seperator = "replaceComma";
            StringBuilder result = new StringBuilder();
            string filler = string.Empty;
            moduleSpecificData = moduleSpecificData.Replace(",", seperator);
            string[] codes = moduleSpecificData.Split(seperator);

            foreach (string code in codes)
            {
                objCache.GetCodeInfo(Conversion.ConvertStrToInteger(code.Trim()), ref tmp, ref tmpResult);
                if (tmp != string.Empty && tmpResult != string.Empty)
                {
                    filler = " - ";
                }

                if (result.Length > 0)
                {
                    result.Append(seperator);
                }

                result.Append(tmp);
                result.Append(filler);
                result.Append(tmpResult);
            }

            return Convert.ToString(result);
        }

        private void SetDatabasetype(DbConnection dbConnection)
        {
            if (dbConnection.State == ConnectionState.Open)
            {
                this.DatabaseType = dbConnection.DatabaseType.ToString();
            }
            else
            {
                using (dbConnection = DbFactory.GetDbConnection(this.userLogin.objRiskmasterDatabase.ConnectionString))
                {
                    this.DatabaseType = dbConnection.DatabaseType.ToString();
                }
            }
        }

        /// <summary>
        /// SetSSNMask.
        /// </summary>
        /// <param name="objParm">objParm.</param>
        /// <param name="moduleSpecificData">moduleSpecificData.</param>
        /// <returns>string.</returns>
        private string SetSSNMask(dynamic objParm, string moduleSpecificData)
        {
            string result = (Convert.ToBoolean(objParm.ignoreDynamiSearchSsnMask) && Convert.ToInt32(objParm.viewId) == 0) ? moduleSpecificData : this.CaseSSN(moduleSpecificData);
            return result;
        }

        private string SetCurrency(dynamic objParm, string moduleSpecificData)
        {
            string result;
            int currencyCode = 0;
            double amount = 0;

            if (Convert.ToBoolean(objParm.DoNotFormatCurrencyAmount))
            {
                GetCurrencyCodeAndAmount(moduleSpecificData, ref currencyCode, ref amount);
                result = amount.ToString();
            }
            else
            {
                result = this.CaseCURRENCY(moduleSpecificData);
            }

            return result;
        }
    }
}
