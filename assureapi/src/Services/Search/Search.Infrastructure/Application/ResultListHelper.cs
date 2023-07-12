// <copyright file="ResultListHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Search.Infrastructure.Helpers
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Search.API.Helpers;
    using Search.Application.Models;

    /// <summary>
    /// Result List Helper Class.
    /// </summary>
    internal class ResultListHelper
    {
        private readonly UserLogin userlogin = null;
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Initializes a new instance of the <see cref="ResultListHelper"/> class.
        /// ResultListHelper Constructor.
        /// </summary>
        /// <param name="userlogin">userlogin.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        internal ResultListHelper(UserLogin userlogin, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            this.userlogin = userlogin;
            this.connectionStrings = connectionStrings;
            this.configuration = configuration;
        }

        /// <summary>
        /// Enums.
        /// </summary>
        internal enum SupplementalFieldTypes
        {
            /// <summary>
            /// SuppTypeText.
            /// </summary>
            SuppTypeText = 0,

            /// <summary>
            /// SuppTypeNumber
            /// </summary>
            SuppTypeNumber = 1,

            /// <summary>
            /// SuppTypeCurrency
            /// </summary>
            SuppTypeCurrency = 2,

            /// <summary>
            /// SuppTypeDate.
            /// </summary>
            SuppTypeDate = 3,

            /// <summary>
            /// SuppTypeTime.
            /// </summary>
            SuppTypeTime = 4,

            /// <summary>
            /// SuppTypeMemo.
            /// </summary>
            SuppTypeMemo = 5,

            /// <summary>
            /// SuppTypeCode.
            /// </summary>
            SuppTypeCode = 6,

            /// <summary>
            /// SuppTypePrimaryKey.
            /// </summary>
            SuppTypePrimaryKey = 7,

            /// <summary>
            /// SuppTypeEntity.
            /// </summary>
            SuppTypeEntity = 8,

            /// <summary>
            /// SuppTypeState.
            /// </summary>
            SuppTypeState = 9,

            /// <summary>
            /// SuppTypeClaimLookup.
            /// </summary>
            SuppTypeClaimLookup = 10,

            /// <summary>
            /// SuppTypeFreeText.
            /// </summary>
            SuppTypeFreeText = 11,

            /// <summary>
            /// SuppTypeEventLookup.
            /// </summary>
            SuppTypeEventLookup = 12,

            /// <summary>
            /// SuppTypeVehicleLookup.
            /// </summary>
            SuppTypeVehicleLookup = 13,

            /// <summary>
            /// SuppTypeMultiCode.
            /// </summary>
            SuppTypeMultiCode = 14,

            /// <summary>
            /// SuppTypeMultiState.
            /// </summary>
            SuppTypeMultiState = 15,

            /// <summary>
            /// SuppTypeMultiEntity.
            /// </summary>
            SuppTypeMultiEntity = 16,

            /// <summary>
            /// SuppTypeGrid.
            /// </summary>
            SuppTypeGrid = 17,

            /// <summary>
            /// SuppTypePolicyTrackingLookup.
            /// </summary>
            SuppTypePolicyTrackingLookup = 18,

            /// <summary>
            /// SuppTypePolicyManagementLookup.
            /// </summary>
            SuppTypePolicyManagementLookup = 19,

            /// <summary>
            /// SuppTypeSecondaryKey.
            /// </summary>
            SuppTypeSecondaryKey = 20,

            /// <summary>
            /// SuppTypeAttachedRecord.
            /// </summary>
            SuppTypeAttachedRecord = 21,

            /// <summary>
            /// SuppTypeUserLookup.
            /// </summary>
            SuppTypeUserLookup = 22,

            /// <summary>
            /// SuppTypeHyperlink.
            /// </summary>
            SuppTypeHyperlink = 23,

            /// <summary>
            /// SuppTypeHTML.
            /// </summary>
            SuppTypeHTML = 25,

            /// <summary>
            /// SuppHistoryGrid.
            /// </summary>
            SuppHistoryGrid = 26,

            /// <summary>
            /// SuppTypeCheckBox.
            /// </summary>
            SuppTypeCheckBox = 31,

            /// <summary>
            /// SuppTypeMultiTextCode.
            /// </summary>
            SuppTypeMultiTextCode = 34,

            /// <summary>
            /// SuppTypeAttachmentIC.
            /// </summary>
            SuppTypeAttachmentIC = 35,

            /// <summary>
            /// SuppTypeMultiEntityIC.
            /// </summary>
            SuppTypeMultiEntityIC = 36,

            /// <summary>
            /// SuppTypeProgressNoteIC.
            /// </summary>
            SuppTypeProgressNoteIC = 40,

            /// <summary>
            /// SuppTypeAdminTrackingLookup.
            /// </summary>
            SuppTypeAdminTrackingLookup = 41,

            /// <summary>
            /// SuppTypeEmail.
            /// </summary>
            SuppTypeEmail = 42,
        }

        /// <summary>
        /// Sets the org level.
        /// </summary>
        /// <param name="orgEntityTblId">The org entity table identifier.</param>
        /// <returns>Org Level.</returns>
        public static string SetOrgLevel(string orgEntityTblId)
        {
            var setOrgLevel = orgEntityTblId switch
            {
                "1005" => "CLIENT_EID",
                "1006" => "COMPANY_EID",
                "1007" => "OPERATION_EID",
                "1008" => "REGION_EID",
                "1009" => "DIVISION_EID",
                "1010" => "LOCATION_EID",
                "1011" => "FACILITY_EID",
                "1012" => "DEPARTMENT_EID",
                _ => "DEPARTMENT_EID",
            };
            return setOrgLevel;
        }

        /// <summary>
        /// SetsearchJustFieldNames.
        /// </summary>
        /// <param name="searchJustFieldNames">searchJustFieldNames.</param>
        /// <param name="objField">objField.</param>
        /// <param name="arrlstTextSuppFields">arrlstTextSuppFields.</param>
        /// <param name="cnt">cnt.</param>
        /// <param name="multiValues">multiValues.</param>
        /// <param name="dTempTables">dTempTables.</param>
        /// <param name="objSearchRun">objSearchRun.</param>
        /// <returns>string.</returns>
        public string SetsearchJustFieldNames(string searchJustFieldNames, Field objField, List<string> arrlstTextSuppFields, int cnt, ref bool multiValues, Dictionary<string, string> dTempTables, SearchRun objSearchRun)
        {
            if (objField.SubTable != null)
            {
                objField.Table += objField.SubTable;
            }

            bool bIsTempTable = false;
            this.SetSearchSuppField(objField, arrlstTextSuppFields, ref multiValues);
            objField.Table = this.CheckForTempTable(objField.Table, ref bIsTempTable);

            if (!string.IsNullOrEmpty(objField.Table) && !string.IsNullOrEmpty(objField.Name))
            {
                if (searchJustFieldNames != string.Empty)
                {
                    searchJustFieldNames += ",";
                }

                searchJustFieldNames = searchJustFieldNames + objField.Table + "." + objField.Name + "  FLD" + cnt;
                searchJustFieldNames = SetMultiCurrencyCodeFields(searchJustFieldNames, objField, cnt, objSearchRun);
                if (bIsTempTable)
                {
                    if (!dTempTables.ContainsKey(objField.Table))
                    {
                        dTempTables.Add(objField.Table, objField.Name);
                    }
                    else
                    {
                        dTempTables[objField.Table] = dTempTables[objField.Table] + "," + objField.Name;
                    }
                }
            }

            return searchJustFieldNames;
        }

        /// <summary>
        /// set the distinct.
        /// </summary>
        /// <param name="fieldsList">The fields list.</param>
        /// <param name="arrlstTextSuppFields">The array list text fields.</param>
        /// <returns>Evaluate Distinct.</returns>
        internal static string EvaluateDistinct(string fieldsList, List<string> arrlstTextSuppFields)
        {
            Hashtable textFieldColloction = new Hashtable
            {
                ////Entity
                { 1, "COMMENTS" },
                { 2, "HTMLCOMMENTS" },
                ////Claimant
                { 3, "INJURY_DESCRIPTION" },
                { 4, "DAMAGE_DESCRIPTION" },
                { 5, "DAMAGE_DESCRIPTION" },
                ////Unit_X_Claim
                { 8, "DAMAGE" },
                ////Vehicle
                { 9, "TYPE_OF_SERVICE" },
                { 10, "INSURANCE_COVERAGE" },
                ////CLAIM_X_LITIGATION
                { 11, "DEMAND_ALLEGATIONS" },
                ////EXPERT
                { 12, "SPECIALTY" },
                { 13, "CASE_DESCRIPTION" },
                ////ADJUST_DATED_TEXT
                { 14, "DATED_TEXT" },
                { 15, "DATED_TEXT_HTMLCOMMENTS" },
                ////FUNDS
                { 16, "NOTES" },
                ////PERSON_INVOLVED
                { 17, "REHAB_TEXT" },
                { 18, "DESC_BY_WITNESS" },
                { 19, "ADMISSION_REASON" },
                { 20, "WHY_AT_FACILITY" },
                { 21, "OTHER_TREATMENTS" },
                { 22, "OTHER_MEDCOND" },
                ////EVENT
                { 23, "EVENT_DESCRIPTION" },
                { 24, "LOCATION_AREA_DESC" },
                { 25, "PHYS_NOTES" },
                { 26, "EVENT_DESCRIPTION_HTMLCOMMENTS" },
                ////POLICY_X_CVG_TYPE
                { 27, "REMARKS" },
                { 28, "EXCEPTIONS" },
                { 29, "PA_COMMENTS" },
                { 30, "PA_REC_ACTIONS" },
                { 31, "IR_COMMENTS" },
                { 32, "IR_REC_ACTIONS" },
                { 33, "CD_COMMENTS" },
                { 34, "CD_REC_ACTIONS" },
                { 35, "QM_COMMENTS" },
                { 36, "QM_REC_ACTIONS" },
                { 37, "NOTE_MEMO_CARETECH" },
                { 38, "LOSS_DESCRIPTION" },
                { 39, "DESCRIPTION" },
            };
            foreach (object objField in textFieldColloction)
            {
                if (fieldsList.IndexOf(((DictionaryEntry)objField).Value.ToString()) >= 0)
                {
                    return string.Empty;
                }
            }

            foreach (object objTextSuppField in arrlstTextSuppFields)
            {
                if (fieldsList.IndexOf(objTextSuppField.ToString()) >= 0)
                {
                    return string.Empty;
                }
            }

            return " DISTINCT ";
        }

        /// <summary>
        /// SetSearchOperator.
        /// </summary>
        /// <param name="searchOperator">searchOperator.</param>
        /// <returns>string.</returns>
        internal static string SetSearchOperator(string searchOperator)
        {
            switch (searchOperator)
            {
                case "=":
                    searchOperator = "IN";
                    break;
                case "<>":
                    searchOperator = "NOT IN";
                    break;
            }

            return searchOperator;
        }

        /// <summary>
        /// GetCriteriaOnOperater.
        /// </summary>
        /// <param name="objField">objField.</param>
        /// <param name="criteria">criteria.</param>
        /// <param name="searchOperator">searchOperator.</param>
        /// <param name="searchValue">searchValue.</param>
        /// <param name="caseSen">caseSen.</param>
        /// <param name="dictParamsQuery">dictParamsQuery.</param>
        /// <param name="cntcriteria">cntcriteria.</param>
        internal static void GetCriteriaOnOperater(Field objField, ref string criteria, string searchOperator, string searchValue, int caseSen, Dictionary<string, object> dictParamsQuery, int cntcriteria)
        {
            string searchName = objField.Name + cntcriteria;

            if (string.Compare(searchOperator, "=", true) == 0 && ((string.Compare(objField.Name, "DTTM_RCD_ADDED", true) == 0) || (string.Compare(objField.Name, "DTTM_RCD_LAST_UPD", true) == 0)))
            {
                dictParamsQuery.Add(searchName, searchValue + "%");

                criteria = caseSen == 1 ? criteria + "UPPER(" + objField.Table + "." + objField.Name + ")  LIKE " + "~" + searchName + "~" : criteria + objField.Table + "." + objField.Name + " LIKE " + "~" + searchName + "~";
            }
            else
            {
                dictParamsQuery.Add(searchName, searchValue);

                criteria = caseSen == 1 ? criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " " + searchOperator + "~" + searchName + "~" : criteria + objField.Table + "." + objField.Name + " " + searchOperator + "~" + searchName + "~";
            }
        }

        /// <summary>
        /// GetCriteriaOnOperaterBetween.
        /// </summary>
        /// <param name="objField">objField.</param>
        /// <param name="criteria">criteria.</param>
        /// <param name="searchValueEnd">searchValueEnd.</param>
        /// <param name="searchValue">searchValue.</param>
        /// <param name="caseSen">caseSen.</param>
        /// <param name="dictParamsQuery">dictParamsQuery.</param>
        /// <param name="cntcriteria">cntcriteria.</param>
        internal static void GetCriteriaOnOperaterBetween(Field objField, ref string criteria, string searchValueEnd, string searchValue, int caseSen, Dictionary<string, object> dictParamsQuery, int cntcriteria)
        {
            string searchName1 = "value1" + cntcriteria;
            string searchName2 = "value2" + cntcriteria;
            dictParamsQuery.Add(searchName1, searchValue);
            dictParamsQuery.Add(searchName2, searchValueEnd);

            if (searchValueEnd != string.Empty)
            {
                if (caseSen == 1)
                {
                    criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " BETWEEN " + "~" + searchName1 + "~" + " AND " + "~" + searchName2 + "~";
                }
                else
                {
                    criteria = criteria + objField.Table + "." + objField.Name + " BETWEEN " + "~" + searchName1 + "~" + " AND " + "~" + searchName2 + "~";
                }
            }
            else
            {
                if (caseSen == 1)
                {
                    criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " >= " + "~" + searchName1 + "~";
                }
                else
                {
                    criteria = criteria + objField.Table + "." + objField.Name + " >= " + "~" + searchName1 + "~";
                }
            }
        }

        /// <summary>
        /// GetCriteriaOnsearchValue.
        /// </summary>
        /// <param name="searchValue">searchValue.</param>
        /// <param name="criteria">criteria.</param>
        /// <param name="searchOperator">searchOperator.</param>
        /// <param name="objField">objField.</param>
        /// <param name="caseSen">caseSen.</param>
        /// <param name="dictParamsQuery">dictParamsQuery.</param>
        /// <param name="cntcriteria">cntcriteria.</param>
        internal static void GetCriteriaOnsearchValue(string searchValue, ref string criteria, string searchOperator, Field objField, int caseSen, Dictionary<string, object> dictParamsQuery, int cntcriteria)
        {
            criteria = GetCriteria(searchValue, objField.Table, objField.Name, searchOperator, caseSen, dictParamsQuery, cntcriteria);
        }

        /// <summary>
        /// SetArrlstFieldTypes.
        /// </summary>
        /// <param name="arrlstFieldTypes">arrlstFieldTypes.</param>
        /// <param name="objField">objField.</param>
        internal static void SetArrlstFieldTypes(ArrayList arrlstFieldTypes, Field objField)
        {
            if (!string.IsNullOrEmpty(objField.CodeTable) && objField.CodeTable.ToUpper() == "STATES")
            {
                arrlstFieldTypes.Add("state");
            }
            else if (!string.IsNullOrEmpty(objField.CodeTable) && objField.CodeTable.ToUpper() == "ACCOUNT")
            {
                arrlstFieldTypes.Add("account");
            }
            else if (!string.IsNullOrEmpty(objField.Type) && objField.Type.ToLower() == GlobalConstants.USER_LOOKUP)
            {
                arrlstFieldTypes.Add(objField.Type + '|' + objField.UserGroups);
            }
            else if (!string.IsNullOrEmpty(objField.Type) && objField.Type.ToLower() == GlobalConstants.USER_MULTILOOKUP)
            {
                arrlstFieldTypes.Add(objField.Type + '|' + objField.UserGroups);
            }
            else
            {
                arrlstFieldTypes.Add(objField.Type);
            }
        }

        /// <summary>
        /// Construct Sort fields from Feildlink.
        /// </summary>
        /// <param name="objSearchRun">objSearchRun.</param>
        /// <returns>sFinalSort.</returns>
        internal static string[] ConstructSortFields(SearchRun objSearchRun)
        {
            string[] sFinalSort = null;
            if (!string.IsNullOrEmpty(objSearchRun.SortFields))
            {
                string[] sortEncryptString = objSearchRun.SortFields.Split(',');
                sFinalSort = new string[sortEncryptString.Length];

                List<string> sortDecryptString = new List<string>();
                for (int i = 0; i < sortEncryptString.Length; i++)
                {
                        sortDecryptString.Add(RMCryptography.DecryptString(sortEncryptString[i].Trim()));
                        string[] sSplitFieldLink = sortDecryptString[i].Split("|");
                        string sSortField = sSplitFieldLink[1] + "." + sSplitFieldLink[2];
                        sFinalSort[i] = sSortField;
                }
            }

            return sFinalSort;
        }

        /// <summary>
        /// SetOrderByList.
        /// </summary>
        /// <param name="objField">objField.</param>
        /// <param name="objSearchRun">objSearchRun.</param>
        /// <param name="cnt">cnt.</param>
        /// <param name="arrlstFieldTypes">arrlstFieldTypes.</param>
        /// <param name="sortOrder">sortOrder.</param>
        /// <param name="orderbylist">orderbylist.</param>
        internal static void SetOrderByList(Field objField, SearchRun objSearchRun, int cnt, ArrayList arrlstFieldTypes, string sortOrder, ref List<Tuple<string, string>> orderbylist)
        {
            string sort1 = string.Empty;
            string sort2 = string.Empty;
            string sort3 = string.Empty;
            Tuple<string, string> orderby;
            if (!string.IsNullOrEmpty(objSearchRun.SortFields))
            {
                string[] sort = ConstructSortFields(objSearchRun);

                if (sort != null)
                {
                    switch (sort.Length)
                    {
                        case 1:
                            sort1 = sort[0];
                            break;
                        case 2:
                            sort1 = sort[0];
                            sort2 = sort[1];
                            break;
                        case 3:
                            sort1 = sort[0];
                            sort2 = sort[1];
                            sort3 = sort[2];
                            break;
                    }
                }
            }

            if (((!Convert.ToBoolean(Convert.ToInt16(objSearchRun.LookUpId))) && string.Equals(objField.Table + "." + objField.Name, sort1, StringComparison.InvariantCultureIgnoreCase))
                ||
                string.Equals(objField.Table + "." + objField.Name, sort2, StringComparison.InvariantCultureIgnoreCase)
                    ||
                string.Equals(objField.Table + "." + objField.Name, sort3, StringComparison.InvariantCultureIgnoreCase))
            {
                if (sortOrder == "desc")
                {
                    orderby = Tuple.Create(objField.Table + "." + objField.Name + " DESC", arrlstFieldTypes[cnt - 1].ToString());
                }
                else
                {
                    orderby = Tuple.Create(objField.Table + "." + objField.Name + " ASC", arrlstFieldTypes[cnt - 1].ToString());
                }

                orderbylist.Add(orderby);
            }
        }

        /// <summary>
        /// CriteriaonsearchValueTime.
        /// </summary>
        /// <param name="searchValue">searchValue.</param>
        /// <param name="criteria">criteria.</param>
        /// <param name="objField">objField.</param>
        /// <param name="caseSen">caseSen.</param>
        /// <param name="dictParamsQuery">dictParamsQuery.</param>
        /// <param name="cntcriteria">cntcriteria.</param>
        internal static void CriteriaonsearchValueTime(string searchValue, ref string criteria, Field objField, int caseSen, Dictionary<string, object> dictParamsQuery, int cntcriteria)
        {
            string searchName1 = "value1" + cntcriteria;
            string searchName2 = "value2" + cntcriteria;
            string searchValueEnd = string.Empty;
            if (objField.EndTime != null)
            {
                searchValueEnd = objField.EndTime.Trim();
            }

            if (searchValueEnd != string.Empty)
            {
                dictParamsQuery.Add(searchName1, Conversion.GetTime(searchValue));
                dictParamsQuery.Add(searchName2, Conversion.GetTime(searchValueEnd));
                if (caseSen == 1)
                {
                    if (Convert.ToInt32(objField.StartTime.Replace(":", string.Empty)) > Convert.ToInt32(objField.EndTime.Replace(":", string.Empty)))
                    {
                        criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " BETWEEN " + "~" + searchName1 + "~" + " AND " + "235959" + " OR " + "UPPER(" + objField.Table + "." + objField.Name + ")" + " BETWEEN " + "000000" + " AND " + "~" + searchName2 + "~";
                    }
                    else
                    {
                        criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " BETWEEN " + "~" + searchName1 + "~" + " AND " + "~" + searchName2 + "~";
                    }
                }
                else
                {
                    criteria = Convert.ToInt32(objField.StartTime.Replace(":", string.Empty)) > Convert.ToInt32(objField.EndTime.Replace(":", string.Empty)) ? criteria + objField.Table + "." + objField.Name + " BETWEEN " + "~" + searchName1 + "~" + " AND " + "235959" + " OR " + objField.Table + "." + objField.Name + " BETWEEN " + "000000" + " AND " + searchName2 : criteria + objField.Table + "." + objField.Name + " BETWEEN " + "~" + searchName1 + "~" + " AND " + searchName2;
                }
            }
            else
            {
                criteria = caseSen == 1 ? criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " >= " + "~" + searchName1 + "~" : criteria + objField.Table + "." + objField.Name + " >= " + "~" + searchName2 + "~";
            }
        }

        /// <summary>
        /// SetSearchQueryTable.
        /// </summary>
        /// <param name="objGetSearchJSON">objGetSearchJSON.</param>
        /// <param name="arrlstQueryTables">arrlstQueryTables.</param>
        internal static void SetSearchQueryTable(SearchRender objGetSearchJSON, List<string> arrlstQueryTables)
        {
            objGetSearchJSON.DisplayFields.ForEach(objdisplayfields =>
            {
                Field objField = objdisplayfields;

                switch (objField.Table)
                {
                    case "PERSON_INVOLVED":
                    case "PI_ENTITY":
                    case "EVENT_SUPP":
                    case "PI_X_BODY_PART":
                    case "RPTD_ENTITY":
                    case "PI_SUPP":
                    case "EVENT":
                        AddUnique(arrlstQueryTables, "EVENT");
                        break;
                    case "EVENT_X_OSHA_SUPP":
                        AddUnique(arrlstQueryTables, "EVENT_X_OSHA_SUPP");
                        break;
                    case "PI_X_INJURY_SUPP":
                        AddUnique(arrlstQueryTables, "PI_X_INJURY_SUPP");
                        break;
                    case "CLAIM_X_ARB":
                        AddUnique(arrlstQueryTables, "CLAIM_X_ARB");
                        break;
                }

                switch (objField.SearchInputValue)
                {
                    case "PropSalvage":
                        AddUnique(arrlstQueryTables, "CLAIM_X_PROPERTYLOSS");
                        break;
                    case "UnitSalvage":
                        AddUnique(arrlstQueryTables, "UNIT_X_CLAIM");
                        break;
                }
            });
        }

        /// <summary>
        /// Adds the unique.
        /// </summary>
        /// <param name="arrlstTable">The array list table.</param>
        /// <param name="item">The item.</param>
        internal static void AddUnique(List<string> arrlstTable, string item)
        {
            if (!arrlstTable.Contains(item))
            {
                arrlstTable.Add(item);
            }
        }

        /// <summary>
        /// SetValues.
        /// </summary>
        /// <param name="objField">objField.</param>
        /// <param name="values">values.</param>
        /// <param name="opt">opt.</param>
        /// <param name="criteria">criteria.</param>
        internal static void SetValues(Field objField, ref StringBuilder values, ref string opt, ref string criteria)
        {
            foreach (TableValue obj2 in objField.TableValues)
            {
                if (values.Length != 0)
                {
                    values.Append(',');
                }

                values.Append(obj2.TableId);
                opt = "IN";
            }

            if (criteria != string.Empty)
            {
                criteria += " AND ";
            }

            criteria = criteria + objField.Table + "." + objField.Name + " " + opt + " " + "(" + values + ")";
        }

        /// <summary>
        /// for entuty type field, support mu;ti values for search.
        /// </summary>
        /// <param name="objField">objField.</param>
        /// <param name="values">values.</param>
        /// <param name="opt">operator.</param>
        /// <param name="criteria">criteria.</param>
        internal static void SetMultiValuesForEntityTableId(Field objField, ref StringBuilder values, ref string opt, ref string criteria)
        {
            foreach (CodeValue code in objField.CodeValues)
            {
                if (values.Length != 0)
                {
                    values.Append(',');
                }

                values.Append(code.CodeId);
                opt = "IN";
            }

            if (criteria != string.Empty)
            {
                criteria += " AND ";
            }

            criteria = criteria + objField.Table + "." + objField.Name + " " + opt + " " + "(" + values + ")";
        }

        /// <summary>
        /// Checks the utility settings.
        /// </summary>
        /// <param name="objField">objField.</param>
        /// <param name="objSettings">objSettings.</param>
        /// <returns>Utility Settings.</returns>
        internal static bool CheckUtilSettings(Field objField, SysSettings objSettings)
        {
            bool returnValue = true;

            switch (objField.Table)
            {
                case "ENTITY_X_ADDRESSES":
                    returnValue = objSettings.UseMultipleAddresses;
                    break;
                case "PATIENT_ENTITY":
                case "PHYS_ENTITY":
                case "ENTITY":
                case "MED_ENTITY":
                case "ORG_ENTITY":
                    if (objField.Name == "ENTITY_APPROVAL_STATUS")
                    {
                        returnValue = objSettings.UseEntityApproval;
                    }

                    break;
            }

            return returnValue;
        }

        /// <summary>
        /// IndexInArray.
        /// </summary>
        /// <param name="p_arrlstArray">p_arrlstArray.</param>
        /// <param name="p_sItem">p_sItem.</param>
        /// <returns>int.</returns>
        internal static int IndexInArray(List<string> p_arrlstArray, string p_sItem)
        {
            if (p_arrlstArray.Contains(p_sItem))
            {
                return p_arrlstArray.IndexOf(p_sItem);
            }
            else
            {
                return -1;
            }
        }

        /// <summary>
        /// IsDate.
        /// </summary>
        /// <param name="p_sDate">p_sDate.</param>
        /// <param name="dateFormat">dateFormat.</param>
        /// <returns>bool.</returns>
        internal static bool IsDate(string p_sDate, string dateFormat)
        {
            bool bRetVal;
            try
            {
                DateTime.ParseExact(p_sDate, dateFormat, CultureInfo.InvariantCulture);
                bRetVal = true;
            }
            catch
            {
                return false;
            }

            return bRetVal;
        }

        private static string SetMultiCurrencyCodeFields(string searchJustFieldNames, Field objField, int cnt, SearchRun objSearchRun)
        {
            switch (objField.Table.ToUpper())
            {
                case "FUNDS":
                    return ProcessMultiCurrencyFieldsForFunds(searchJustFieldNames, objField, cnt, objSearchRun);
                case "FUNDS_TRANS_SPLIT":
                    return ProcessMultiCurrencyFieldsForFundsSplit(searchJustFieldNames, objField, cnt, objSearchRun);
                case "FUNDS_TRANS_SPLIT_BENEFIT":
                    return ProcessMultiCurrencyFieldsForFundsSplitBenifit(searchJustFieldNames, objField, cnt, objSearchRun);
                default:
                    return searchJustFieldNames;
            }
        }

        private static string ProcessMultiCurrencyFieldsForFundsSplit(string searchJustFieldNames, Field objField, int cnt, SearchRun objSearchRun)
        {
            switch (objField.Name.ToUpper())
            {
                case "INVOICE_AMOUNT":
                    string invoiceCurrencyCodeAlias = "FLD" + cnt + "_INVOICE_CURRENCY_CODE";
                    string invoiceCurrencyCodeField = objField.Table + ".INVOICE_CURRENCY_CODE " + invoiceCurrencyCodeAlias;
                    searchJustFieldNames = string.IsNullOrEmpty(searchJustFieldNames) ? searchJustFieldNames : searchJustFieldNames + ",";
                    searchJustFieldNames += invoiceCurrencyCodeField;
                    objSearchRun.MultiCurrencyCodeFields.Add(invoiceCurrencyCodeAlias);
                    break;
                default:
                    return searchJustFieldNames;
            }

            return searchJustFieldNames;
        }

        private static string ProcessMultiCurrencyFieldsForFundsSplitBenifit(string searchJustFieldNames, Field objField, int cnt, SearchRun objSearchRun)
        {
            switch (objField.Name.ToUpper())
            {
                case "ELIGIBLE_AMOUNT":
                case "INELIGIBLE_AMOUNT":
                    string pmtCurrencyCodeAlias = "FLD" + cnt + "_PMT_CURRENCY_CODE";
                    string pmtCurrencyCodeField = "FUNDS.PMT_CURRENCY_CODE " + pmtCurrencyCodeAlias;
                    searchJustFieldNames = string.IsNullOrEmpty(searchJustFieldNames) ? searchJustFieldNames : searchJustFieldNames + ",";
                    searchJustFieldNames += pmtCurrencyCodeField;
                    objSearchRun.MultiCurrencyCodeFields.Add(pmtCurrencyCodeAlias);
                    break;
                default:
                    return searchJustFieldNames;
            }

            return searchJustFieldNames;
        }

        private static string ProcessMultiCurrencyFieldsForFunds(string searchJustFieldNames, Field objField, int cnt, SearchRun objSearchRun)
        {
            switch (objField.Name.ToUpper())
            {
                case "PMT_CURRENCY_AMOUNT":
                    string pmtCurrencyCodeAlias = "FLD" + cnt + "_PMT_CURRENCY_CODE";
                    string pmtCurrencyCodeField = objField.Table + ".PMT_CURRENCY_CODE " + pmtCurrencyCodeAlias;
                    searchJustFieldNames = string.IsNullOrEmpty(searchJustFieldNames) ? searchJustFieldNames : searchJustFieldNames + ",";
                    searchJustFieldNames += pmtCurrencyCodeField;
                    objSearchRun.MultiCurrencyCodeFields.Add(pmtCurrencyCodeAlias);
                    break;
                case "CLAIM_CURRENCY_AMOUNT":
                    string claimCurrencyCodeAlias = "FLD" + cnt + "_CLAIM_CURRENCY_CODE";
                    string claimCurrencyCodeField = objField.Table + ".CLAIM_CURRENCY_CODE " + claimCurrencyCodeAlias;
                    searchJustFieldNames = string.IsNullOrEmpty(searchJustFieldNames) ? searchJustFieldNames : searchJustFieldNames + ",";
                    searchJustFieldNames += claimCurrencyCodeField;
                    objSearchRun.MultiCurrencyCodeFields.Add(claimCurrencyCodeAlias);
                    break;
                default:
                    return searchJustFieldNames;
            }

            return searchJustFieldNames;
        }

        /// <summary>
        /// GetCriteriaOnsecondaryValue.
        /// </summary>
        /// <param name="secondaryValue">secondaryValue.</param>
        /// <param name="criteria">criteria.</param>
        /// <param name="secondaryField">secondaryField.</param>
        /// <param name="searchOperator">searchOperator.</param>
        /// <param name="objField">objField.</param>
        /// <param name="includeSecondaryCritria">includeSecondaryCritria.</param>
        /// <param name="caseSen">caseSen.</param>
        internal void GetCriteriaOnsecondaryValue(string secondaryValue, ref string criteria, string secondaryField, string searchOperator, Field objField, bool includeSecondaryCritria, int caseSen)
        {
            ResultList objResultList = new ResultList(this.userlogin, this.configuration, this.connectionStrings);

            if (includeSecondaryCritria && secondaryValue != string.Empty)
            {
                criteria = GetCriteria(secondaryValue, objField.Table, secondaryField, searchOperator, caseSen, objResultList.DictParamsQuery, objResultList.Cntcriteria);
            }
        }

        /// <summary>
        /// SetViewID.
        /// </summary>
        /// <param name="objSearchRun">objSearchRun.</param>
        /// <returns>view id.</returns>
        internal int SetViewID(SearchRun objSearchRun)
        {
            int viewId;
            if (Convert.ToInt64(objSearchRun.LookUpId) != 0)
            {
                objSearchRun.LookUpId = "-1";
            }

            if (!Convert.ToBoolean(Convert.ToInt32(objSearchRun.LookUpId)))
            {
                if (objSearchRun.IsSoundexEnabled == null)
                {
                    objSearchRun.IsSoundexEnabled = "false";
                }

                if ((objSearchRun.ViewId == 0) && !string.IsNullOrEmpty(objSearchRun.ViewName))
                {
                    Dictionary<string, string> dicparms = new Dictionary<string, string>
                    {
                        { "viewname", objSearchRun.ViewName },
                    };
                    objSearchRun.ViewId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.userlogin.objRiskmasterDatabase.ConnectionString, "SELECT VIEW_ID FROM SEARCH_VIEW WHERE VIEW_NAME=~viewname~", dicparms), this.userlogin.ClientId);
                }

                viewId = objSearchRun.ViewId;
            }
            else
            {
                objSearchRun.IsSoundexEnabled = "false";
                viewId = Convert.ToInt32(objSearchRun.LookUpId);
            }

            return viewId;
        }

        /// <summary>
        /// SuppleFieldCheck.
        /// </summary>
        /// <param name="objField">objField.</param>
        internal void SuppleFieldCheck(Field objField)
        {
            switch (Convert.ToInt32(objField.FieldType))
            {
                case 3:
                case 6:
                case 14:
                case 15:
                case 16:
                    break;
                default:
                    throw new RMAppException(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ResultList.DoSearch.FieldError", this.userlogin.ClientId), this.userlogin.objUser.NlsCode.ToString(), this.configuration) + objField.Type);
            }
        }

        /// <summary>
        /// SetSearchSuppField.
        /// </summary>
        /// <param name="objField">objField.</param>
        /// <param name="arrlstTextSuppFields">arrlstTextSuppFields.</param>
        /// <param name="multiValues">multiValues.</param>
        internal void SetSearchSuppField(Field objField, List<string> arrlstTextSuppFields, ref bool multiValues)
        {
            StringBuilder querySql;
            Dictionary<string, object> dictParams;

            if (objField.IsSupp && (objField.Type.Equals("textml") || objField.Type.Equals("text") || objField.Type.Equals("freecode")))
            {
                querySql = new StringBuilder();
                querySql.AppendFormat("SELECT FIELD_TYPE FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME = {0} AND SYS_FIELD_NAME = {1} ", "~FieldTable~", "~FieldName~");
                dictParams = new Dictionary<string, object>
                {
                    { "FieldTable", objField.Table },
                    { "FieldName", objField.Name },
                };
                int fieldTextType;
                using DbReader objDBReader = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, querySql.ToString(), dictParams);
                if (objDBReader.Read())
                {
                    fieldTextType = objDBReader.GetInt("FIELD_TYPE");
                    if (fieldTextType.Equals((int)SupplementalFieldTypes.SuppTypeMemo) || fieldTextType.Equals((int)SupplementalFieldTypes.SuppTypeFreeText) || fieldTextType.Equals((int)SupplementalFieldTypes.SuppTypeMultiTextCode))
                    {
                        AddUnique(arrlstTextSuppFields, objField.Table + "." + objField.Name);
                    }
                }
            }

            // For Multi-Code, Multi-State, Multi-Entity.
            multiValues = false;
            if (objField.IsSupp)
            {
                switch (Convert.ToInt32(objField.FieldType))
                {
                    case 14:
                    case 15:
                    case 16:
                    //// Handled the case for User Lookup
                    case 22:
                        objField.Table = "SMV" + Conversion.ConvertStrToDouble(objField.Id.Substring(5));
                        objField.Name = "CODE_ID";
                        multiValues = true;
                        break;
                }
            }
        }

        /// <summary>
        /// SetSearchArrayDisplayField.
        /// </summary>
        /// <param name="arrlstDisplayFields">arrlstDisplayFields.</param>
        /// <param name="objField">objField.</param>
        /// <param name="arrlstDisplayTables">arrlstDisplayTables.</param>
        /// <param name="cnt">cnt.</param>
        /// <param name="multiValues">multiValues.</param>
        internal void SetSearchArrayDisplayField(List<string> arrlstDisplayFields, Field objField, List<string> arrlstDisplayTables, int cnt, bool multiValues)
        {
            int index;
            ResultListHelper objResultListHelper = new ResultListHelper(this.userlogin, this.configuration, this.connectionStrings);

            string tmpFieldTable = ((objField.IsSupp && multiValues) ? "SUPP_MULTI_VALUE " : string.Empty) + objField.Table;
            AddUnique(arrlstDisplayTables, tmpFieldTable);
            if (arrlstDisplayTables.Count != arrlstDisplayFields.Count)
            {
                if (arrlstDisplayFields.Capacity < arrlstDisplayTables.Count)
                {
                    arrlstDisplayFields.Capacity = arrlstDisplayTables.Count;
                }

                for (int countArray = arrlstDisplayFields.Count; countArray < arrlstDisplayTables.Count; countArray++)
                {
                    arrlstDisplayFields.Add(string.Empty);
                }
            }

            index = IndexInArray(arrlstDisplayTables, tmpFieldTable);
            if (arrlstDisplayFields[index].ToString() != string.Empty)
            {
                arrlstDisplayFields[index] = arrlstDisplayFields[index] + ",";
            }

            arrlstDisplayFields[index] = arrlstDisplayFields[index] + objField.Table + "." + objField.Name + "  FLD" + cnt.ToString().Trim();
        }

        /// <summary>
        /// checks for temp table case.
        /// </summary>
        /// <param name="item">The item.</param>
        /// <param name="isTempTable">boolean indicating is table is temp table.</param>
        /// <returns>Db Specific Temp Table Name for given table.</returns>
        internal string CheckForTempTable(string item, ref bool isTempTable)
        {
            string returnVal;
            switch (item.ToUpper())
            {
                case "POLICY":
                    returnVal = this.GetDbSpecificTempTableName(ConstGlobals.POLICYTEMPTABLE);
                    isTempTable = true;
                    break;
                case "CT_MMS_X_DIAGNOSIS_ICD10":
                    returnVal = this.GetDbSpecificTempTableName(ConstGlobals.MMSEAICD10TEMPTABLE);
                    isTempTable = true;
                    break;
                case "CT_MMS_X_DIAGNOSIS":
                    returnVal = this.GetDbSpecificTempTableName(ConstGlobals.MMSEAICD9TEMPTABLE);
                    isTempTable = true;
                    break;
                default:
                    returnVal = item;
                    break;
            }

            return returnVal;
        }

        /// <summary>
        /// SetSearchValue.
        /// </summary>
        /// <param name="searchOperator">searchOperator.</param>
        /// <param name="objField">objField.</param>
        /// <param name="searchEntityTableId">searchEntityTableId.</param>
        /// <returns>string.</returns>
        internal string SetSearchValue(ref string searchOperator, Field objField, string searchEntityTableId)
        {
            string searchValue = string.Empty;
            StringBuilder querySql;
            Dictionary<string, object> dictParams;
            querySql = new StringBuilder();
            dictParams = new Dictionary<string, object>();
            querySql.AppendFormat("SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = {0}", "~EntityType~");
            dictParams.Add("EntityType", searchEntityTableId);
            using (DbReader objReader = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, querySql.ToString(), dictParams))
            {
                if (objReader.Read())
                {
                    searchValue = objReader.GetString("TABLE_ID");
                    searchOperator = "=";
                }
                else
                {
                    foreach (TableValue obj2 in objField.TableValues)
                    {
                        if (obj2.TableIdText == searchEntityTableId.ToUpper())
                        {
                            searchValue = obj2.TableId;
                            searchOperator = "=";
                        }
                    }
                }
            }

            return searchValue;
        }

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <returns>bool.</returns>
        internal bool GetMultiLanguageSetting()
        {
            string sQuery = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_MULTI_LANG'";
            using (DbReader reader = DbFactory.GetDbReader(this.userlogin.objRiskmasterDatabase.ConnectionString, sQuery))
            {
                if (reader.Read())
                {
                    return Conversion.ConvertStrToBool(Conversion.ConvertObjToStr(reader.GetValue("STR_PARM_VALUE")));
                }
            }

            return false;
        }

        /// <summary>
        /// Gets the result page.
        /// </summary>
        /// <param name="start">start.</param>
        /// <param name="objSearchResultList">objSearchResultList.</param>
        internal void GetResultPage(long start, Results objSearchResultList)
        {
            try
            {
                long totalRecords = Convert.ToInt32(objSearchResultList.AdditionalParams.TotalCount);
                long totalPages = Convert.ToInt32(objSearchResultList.AdditionalParams.TotalPages);
                long pageSize = Convert.ToInt32(objSearchResultList.AdditionalParams.PageSize);
                if ((totalRecords <= 0) || (totalPages <= 0))
                {
                    return;
                }

                long rowStart = start;
                long rowEnd = rowStart - 1 + pageSize;
                if (rowEnd > (totalRecords - 1))
                {
                    rowEnd = totalRecords;
                }

                objSearchResultList.AdditionalParams.RowStart = rowStart.ToString();
                objSearchResultList.AdditionalParams.RowEnd = rowEnd.ToString();
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("ResultList.GetResultPage.Error", this.userlogin.ClientId), p_objException);
            }
        }

        /// <summary>
        /// Gets the code field restricted.
        /// </summary>
        /// <param name="objSearchRun">The object search run.</param>
        internal void GetCodeFieldRestricted(SearchRun objSearchRun)
        {
            string codeFieldRestrictID = string.Empty;
            string codeFieldRestrict = string.Empty;

            objSearchRun.SearchFields = new List<Field>();
            Field objfield = new Field();
            if (!string.IsNullOrEmpty(objSearchRun.CodeFieldRestrict))
            {
                codeFieldRestrict = objSearchRun.CodeFieldRestrict.Trim();
            }

            if (!string.IsNullOrEmpty(objSearchRun.CodeFieldRestrictId))
            {
                codeFieldRestrictID = objSearchRun.CodeFieldRestrictId;
            }

            StringBuilder querySql = new StringBuilder();
            querySql.AppendFormat("SELECT  FIELD_NAME,FIELD_DESC,FIELD_TABLE,FIELD_TYPE,CODE_TABLE FROM SEARCH_DICTIONARY WHERE FIELD_ID = {0}", "~CodeFieldRestrict~");
            Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
                { "CodeFieldRestrict", codeFieldRestrict },
            };
            using (DbReader objreader = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, querySql.ToString(), dictParams))
            {
                if (objreader.Read())
                {
                    objfield.IsSupp = false;
                    objfield.Table = objreader.GetString("FIELD_TABLE");
                    objfield.Name = objreader.GetString("FIELD_NAME");
                    objfield.CodeTable = objreader.GetString("CODE_TABLE");
                    objfield.Type = objreader.GetInt16("FIELD_TYPE").ToString();
                    objfield.Text = objreader.GetString("FIELD_DESC");
                    objfield.CodeId = codeFieldRestrictID;
                    objfield.TableID = objreader.GetString("FIELD_TABLE");
                    objfield.Operation = "=";
                    objSearchRun.SearchFields.Add(objfield);
                }
            }
        }

        /// <summary>
        /// Gets the org hierarchy children.
        /// </summary>
        /// <param name="orgEntityId">The org entity identifier.</param>
        /// <param name="orgEntityLevel">The org entity level.</param>
        /// <returns>Hierarchy Children.</returns>
        internal string GetOrgHierarchyChilden(string orgEntityId, int orgEntityLevel)
        {
            string querySql;
            try
            {
                string searchEntityLevel = SetOrgLevel(orgEntityLevel.ToString());
                ArrayList arrChildEntityLevels = new ArrayList();
                while (orgEntityLevel < 1012)
                {
                    orgEntityLevel++;
                    arrChildEntityLevels.Add(SetOrgLevel(orgEntityLevel.ToString()));
                }

                StringBuilder childEntities = new StringBuilder();
                childEntities.Append(orgEntityId);
                foreach (string searchLevel in arrChildEntityLevels)
                {
                    querySql = string.Format("SELECT DISTINCT {0} FROM ORG_HIERARCHY WHERE {1} = {2}", searchLevel, searchEntityLevel, orgEntityId);
                    using DbReader objDb = DbFactory.GetDbReader(this.userlogin.objRiskmasterDatabase.ConnectionString, querySql);
                    while (objDb.Read())
                    {
                        childEntities.AppendFormat(",{0}", objDb.GetInt32(searchLevel));
                    }
                }

                return childEntities.ToString();
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("ResultList.GetOrgHierarchyChilden.Error", this.userlogin.ClientId), p_objException);
            }
        }

        /// <summary>
        /// SetCriteriaTABLELIST.
        /// </summary>
        /// <param name="objSearchRun">objSearchRun.</param>
        /// <param name="criteria">criteria.</param>
        /// <param name="searchValue">searchValue.</param>
        /// <param name="searchOperator">searchOperator.</param>
        /// <param name="objField">objField.</param>
        /// <param name="arrlstQueryTables">arrlstQueryTables.</param>
        /// <param name="dictParamsQuery">dictParamsQuery.</param>
        internal void SetCriteriaTABLELIST(SearchRun objSearchRun, ref string criteria, string searchValue, string searchOperator, Field objField, List<string> arrlstQueryTables, Dictionary<string, object> dictParamsQuery)
        {
            ResultList objResultList = new ResultList(this.userlogin, this.configuration, this.connectionStrings);
            string searchName = objField.Name + objResultList.Cntcriteria;
            if ((objSearchRun.CatId != ConstGlobals.ENTITYSEARCH) || (objSearchRun.EntityTableRestrict <= 0) || ((objField.Name != "ENTITY_TABLE_ID") && (!(objSearchRun.EntityTableRestrict >= 1005 && objSearchRun.EntityTableRestrict <= 1012) && (criteria != string.Empty))))
            {
                if (Conversion.ConvertStrToDouble(searchValue) != 0 && searchValue != searchOperator && (objField.CodeValues != null && objField.CodeValues.Count == 1))
                {
                    if (criteria != string.Empty)
                    {
                        criteria += " AND ";
                    }

                    dictParamsQuery.Add(searchName, Conversion.ConvertStrToDouble(searchValue));
                    criteria = criteria + objField.Table + "." + objField.Name + " " + searchOperator + " " + "~" + searchName + "~";
                }

                ////Add table to table list (if not already there)
                AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private static string GetCriteria(string searchValue, string table, string name, string searchOperator, int caseSen, Dictionary<string, object> dictParamsQuery, int cntcriteria)
        {
            string searchName = name + cntcriteria;
            string criteria = string.Empty;
            searchValue = searchValue.IndexOf("*", 0) > -1 ? searchValue.Replace("*", "%") : "%" + searchValue + "%";

            if (searchValue != string.Empty)
            {
                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                if (caseSen == 1)
                {
                    dictParamsQuery.Add(searchName, searchValue.ToUpper());
                    criteria = criteria + "(UPPER(LTRIM(RTRIM(" + table + "." + name + "))))" + searchOperator + " N'" + "~" + searchName + "~" + "'";
                }
                else
                {
                    dictParamsQuery.Add(searchName, searchValue);
                    criteria = criteria + "(LTRIM(RTRIM(" + table + "." + name + ")))" + searchOperator + " N'" + "~" + searchName + "~" + "'";
                }
            }

            return criteria;
        }

        private string GetDbSpecificTempTableName(string tempTable)
        {
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userlogin);
            return objSearchResultsHelper.PrepareTempSQL(tempTable);
        }
   }
}