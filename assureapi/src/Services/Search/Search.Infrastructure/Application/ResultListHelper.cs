namespace Search.Infrastructure.Helpers
{
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Search.API.Helpers;
    using Search.Application.Models;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;

    /// <summary>
    /// Result List Helper Class
    /// </summary>
    internal class ResultListHelper
    {
        /// <summary>
        /// Enums
        /// </summary>
        internal enum SupplementalFieldTypes
        {
            SuppTypeText = 0,
            SuppTypeNumber = 1,
            SuppTypeCurrency = 2,
            SuppTypeDate = 3,
            SuppTypeTime = 4,
            SuppTypeMemo = 5,
            SuppTypeCode = 6,
            SuppTypePrimaryKey = 7,
            SuppTypeEntity = 8,
            SuppTypeState = 9,
            SuppTypeClaimLookup = 10,
            SuppTypeFreeText = 11,
            SuppTypeEventLookup = 12,
            SuppTypeVehicleLookup = 13,
            SuppTypeMultiCode = 14,
            SuppTypeMultiState = 15,
            SuppTypeMultiEntity = 16,
            SuppTypeGrid = 17,
            SuppTypePolicyTrackingLookup = 18,
            SuppTypePolicyManagementLookup = 19,
            SuppTypeSecondaryKey = 20,
            SuppTypeAttachedRecord = 21,
            SuppTypeUserLookup = 22,
            SuppTypeHyperlink = 23,
            SuppTypeHTML = 25,
            SuppHistoryGrid = 26,
            SuppTypeCheckBox = 31,
            SuppTypeMultiTextCode = 34,
            SuppTypeAttachmentIC = 35,
            SuppTypeMultiEntityIC = 36,
            SuppTypeProgressNoteIC = 40,
            SuppTypeAdminTrackingLookup = 41,
            SuppTypeEmail = 42
        }
        internal readonly UserLogin Userlogin = null;
        internal readonly IConfiguration configuration;
        internal readonly ConnectionStrings connectionStrings;
        internal ResultListHelper(UserLogin userlogin, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            this.Userlogin = userlogin;
            this.connectionStrings = connectionStrings;
            this.configuration = configuration;
        }

        /// <summary>
        /// set the distinct.
        /// </summary>
        /// <param name="fieldsList">The fields list.</param>
        /// <param name="arrlstTextSuppFields">The array list text fields.</param>
        /// <returns>Evaluate Distinct</returns>
        internal string EvaluateDistinct(string fieldsList, List<string> arrlstTextSuppFields)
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
                { 39, "DESCRIPTION" }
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

        internal int SetViewID(SearchRun objSearchRun)
        {
            int viewId;
            if (Convert.ToInt64(objSearchRun.LookUpId) != 0)
            {
                objSearchRun.LookUpId = "-1";
            }

            if (!Convert.ToBoolean(Convert.ToInt32(objSearchRun.LookUpId)))
            {
                objSearchRun.SoundEx = "-1";

                if ((objSearchRun.ViewId == 0) && !string.IsNullOrEmpty(objSearchRun.ViewName))
                {
                    Dictionary<string, string> dicparms = new Dictionary<string, string>
                    {
                        { "viewname", objSearchRun.ViewName },
                    };
                    objSearchRun.ViewId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.Userlogin.objRiskmasterDatabase.ConnectionString, "SELECT VIEW_ID FROM SEARCH_VIEW WHERE VIEW_NAME=~viewname~", dicparms), this.Userlogin.ClientId);
                }

                viewId = objSearchRun.ViewId;
            }
            else
            {
                objSearchRun.SoundEx = "0";
                viewId = Convert.ToInt32(objSearchRun.LookUpId);
            }
            return viewId;
        }

        internal string SetSearchOperator(string searchOperator)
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

        internal void SuppleFieldCheck(Field objField)
        {
            switch (Convert.ToInt32(objField.FieldType))
            {
                case 14:
                case 15:
                case 16:
                    if (!objField.IsSupp)
                    {
                        throw new RMAppException(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ResultList.DoSearch.SupplementalError", this.Userlogin.ClientId), this.Userlogin.objUser.NlsCode.ToString(), this.configuration) + objField.Type);
                    }

                    break;
                default:
                    throw new RMAppException(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ResultList.DoSearch.FieldError", this.Userlogin.ClientId), this.Userlogin.objUser.NlsCode.ToString(), this.configuration) + objField.Type);
            }
        }


        internal void GetCriteriaOnOperater(Field objField, ref string criteria, string searchOperator, string searchValue, int caseSen)
        {
            if (string.Compare(searchOperator, "=", true) == 0 && (string.Compare(objField.Name, "DTTM_RCD_ADDED", true) == 0) || (string.Compare(objField.Name, "DTTM_RCD_LAST_UPD", true) == 0))
            {
                criteria = caseSen == 1 ? criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " " + "LIKE" + " '" + Conversion.ToDbDate(DateTime.Parse(searchValue)) + "%" + "'" : criteria + objField.Table + "." + objField.Name + " " + "LIKE" + " '" + Conversion.ToDbDate(DateTime.Parse(searchValue)) + "%" + "'";
            }
            else
            {
                criteria = caseSen == 1 ? criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " " + searchOperator + " '" + Conversion.ToDbDate(DateTime.Parse(searchValue)) + "'" : criteria + objField.Table + "." + objField.Name + " " + searchOperator + " '" + Conversion.ToDbDate(DateTime.Parse(searchValue)) + "'";
            }
        }

        internal void GetCriteriaOnOperaterBetween(Field objField, ref string criteria, string searchValueEnd, string searchValue, int caseSen)
        {
            if (searchValueEnd != string.Empty)
            {
                if (caseSen == 1)
                {
                    criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " BETWEEN '" + Conversion.ToDbDate(DateTime.Parse(searchValue)) + "' AND '" + Conversion.ToDbDate(DateTime.Parse(searchValueEnd)) + "'";
                }
                else
                {
                    criteria = criteria + objField.Table + "." + objField.Name + " BETWEEN '" + Conversion.ToDbDate(DateTime.Parse(searchValue)) + "' AND '" + Conversion.ToDbDate(DateTime.Parse(searchValueEnd)) + "'";
                }
            }
            else
            {
                if (caseSen == 1)
                {
                    criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " >= '" + Conversion.ToDbDate(DateTime.Parse(searchValue)) + "'";
                }
                else
                {
                    criteria = criteria + objField.Table + "." + objField.Name + " >= '" + Conversion.ToDbDate(DateTime.Parse(searchValue)) + "'";
                }
            }

        }
        internal void GetCriteriaOnsecondaryValue(string secondaryValue, ref string criteria, string secondaryField, string searchOperator, Field objField, bool includeSecondaryCritria, int caseSen)
        {
            if (includeSecondaryCritria && secondaryValue != string.Empty)
            {
                criteria = this.GetCriteria(secondaryValue, objField.Table, secondaryField, searchOperator, caseSen);
            }
        }

        internal void GetCriteriaOnsearchValue(string searchValue, ref string criteria, string searchOperator, Field objField, int caseSen)
        {
            criteria = this.GetCriteria(searchValue, objField.Table, objField.Name, searchOperator, caseSen);
        }

        private string GetCriteria(string searchValue, string table, string name, string searchOperator, int caseSen)
        {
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
                    criteria = criteria + "(UPPER(LTRIM(RTRIM(" + table + "." + name + "))))" + searchOperator + " N'" + searchValue.ToUpper() + "'";
                }
                else
                {
                    criteria = criteria + "(LTRIM(RTRIM(" + table + "." + name + ")))" + searchOperator + " N'" + searchValue + "'";
                }
            }
            return criteria;
        }

        internal void SetArrlstFieldTypes(ArrayList arrlstFieldTypes, Field objField)
        {
            if (!string.IsNullOrEmpty(objField.CodeTable) && objField.CodeTable.ToUpper() == "STATES")
            {
                arrlstFieldTypes.Add("state");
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

        internal List<Tuple<string, string>> SetOrderByList(Field objField, SearchRun objSearchRun, int cnt, ArrayList arrlstFieldTypes)
        {
            List<Tuple<string, string>> orderbylist;
            orderbylist = new List<Tuple<string, string>>();
            string sort1 = string.Empty;
            string sort2 = string.Empty;
            string sort3 = string.Empty;
            Tuple<string, string> orderby;
            if (!string.IsNullOrEmpty(objSearchRun.SortFields))
            {
                string[] sort = objSearchRun.SortFields.Split(',');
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

            if ((!Convert.ToBoolean(Convert.ToInt16(objSearchRun.LookUpId))) && (string.Equals(objField.Table + "." + objField.Name, sort1, StringComparison.InvariantCultureIgnoreCase))
                    ||
                    (string.Equals(objField.Table + "." + objField.Name, sort2, StringComparison.InvariantCultureIgnoreCase))
                        ||
                    (string.Equals(objField.Table + "." + objField.Name, sort3, StringComparison.InvariantCultureIgnoreCase)))
            {
                orderby = Tuple.Create(objField.Table + "." + objField.Name, arrlstFieldTypes[cnt - 1].ToString());
                orderbylist.Add(orderby);
            }

            return orderbylist;
        }
        internal void CriteriaonsearchValueTime(string searchValue, ref string criteria, Field objField, int caseSen)
        {
            string searchValueEnd = string.Empty;
            if (objField.EndTime != null)
            {
                searchValueEnd = objField.EndTime.Trim();
            }

            if (searchValueEnd != string.Empty)
            {
                if (caseSen == 1)
                {
                    if (Convert.ToInt32(objField.StartTime.Replace(":", string.Empty)) > Convert.ToInt32(objField.EndTime.Replace(":", string.Empty)))
                    {
                        criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " BETWEEN '" + Conversion.GetTime(searchValue) + "' AND '" + "235959" + "' OR '" + "UPPER(" + objField.Table + "." + objField.Name + ")" + " BETWEEN '" + "000000" + "' AND '" + Conversion.GetTime(searchValueEnd) + "'";
                    }
                    else
                    {
                        criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " BETWEEN '" + Conversion.GetTime(searchValue) + "' AND '" + Conversion.GetTime(searchValueEnd) + "'";
                    }
                }
                else
                {
                    criteria = Convert.ToInt32(objField.StartTime.Replace(":", string.Empty)) > Convert.ToInt32(objField.EndTime.Replace(":", string.Empty)) ? criteria + objField.Table + "." + objField.Name + " BETWEEN '" + Conversion.GetTime(searchValue) + "' AND '" + "235959" + "'" + " OR " + objField.Table + "." + objField.Name + " BETWEEN '" + "000000" + "' AND '" + Conversion.GetTime(searchValueEnd) + "'" : criteria + objField.Table + "." + objField.Name + " BETWEEN '" + Conversion.GetTime(searchValue) + "' AND '" + Conversion.GetTime(searchValueEnd) + "'";
                }
            }
            else
            {
                criteria = caseSen == 1 ? criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " >= '" + Conversion.GetTime(searchValue) + "'" : criteria + objField.Table + "." + objField.Name + " >= '" + Conversion.GetTime(searchValue) + "'";
            }
        }

        internal void SetSearchQueryTable(SearchRender objGetSearchJSON, List<string> arrlstQueryTables)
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
                        this.AddUnique(arrlstQueryTables, "EVENT");
                        break;
                    case "EVENT_X_OSHA_SUPP":
                        this.AddUnique(arrlstQueryTables, "EVENT_X_OSHA_SUPP");
                        break;
                    case "PI_X_INJURY_SUPP":
                        this.AddUnique(arrlstQueryTables, "PI_X_INJURY_SUPP");
                        break;
                    case "CLAIM_X_ARB":
                        this.AddUnique(arrlstQueryTables, "CLAIM_X_ARB");
                        break;
                }

                switch (objField.SearchInputValue)
                {
                    case "PropSalvage":
                        this.AddUnique(arrlstQueryTables, "CLAIM_X_PROPERTYLOSS");
                        break;
                    case "UnitSalvage":
                        this.AddUnique(arrlstQueryTables, "UNIT_X_CLAIM");
                        break;
                }

            });

        }

        public string SetsearchJustFieldNames(string searchJustFieldNames, Field objField, List<string> arrlstTextSuppFields, int cnt, ref bool multiValues)
        {
            if (objField.SubTable != null)
            {
                objField.Table += objField.SubTable;
            }

            this.SetSearchSuppField(objField, arrlstTextSuppFields, ref multiValues);
            if (!string.IsNullOrEmpty(objField.Table) && !string.IsNullOrEmpty(objField.Name))
            {
                if (searchJustFieldNames != string.Empty)
                {
                    searchJustFieldNames += ",";
                }

                searchJustFieldNames = searchJustFieldNames + objField.Table + "." + objField.Name + "  FLD" + cnt;
            }
            return searchJustFieldNames;
        }

        internal void GetSearchfields(Field objField, List<Field> lstfield)
        {
            foreach (Field obj1 in lstfield)
            {
                if (!string.IsNullOrEmpty(obj1.FieldLink))
                {
                    string[] sFieldLink = obj1.FieldLink.Split("|");
                    if (sFieldLink.Length > 0)
                    {
                        obj1.Table = sFieldLink[1];
                        obj1.Name = sFieldLink[2];
                    }
                }

                if (string.Equals(objField.Name, obj1.Name, StringComparison.InvariantCultureIgnoreCase) && string.Equals(objField.Table, obj1.Table, StringComparison.InvariantCultureIgnoreCase))
                {
                    objField.SearchInputValue = obj1.SearchInputValue;
                    objField.Text = obj1.Text;
                    objField.Operation = obj1.Operation;
                    objField.StartCurrency = obj1.StartCurrency;
                    objField.EndCurrency = obj1.EndCurrency;
                    objField.StartDate = obj1.StartDate;
                    objField.StartTime = obj1.StartTime;
                    objField.EndDate = obj1.EndDate;
                    objField.EndTime = obj1.EndTime;
                    objField.CodeList = obj1.CodeList;
                    objField.CodeId = obj1.CodeId;
                    objField.TableID = obj1.TableID;
                    objField.TableValues = obj1.TableValues;
                    objField.FirstName = obj1.FirstName;
                    objField.First = true;
                }

                if (objField.First)
                {
                    break;
                }
            }
        }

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
                using DbReader objDBReader = DbFactory.ExecuteReader(this.Userlogin.objRiskmasterDatabase.ConnectionString, querySql.ToString(), dictParams);
                if (objDBReader.Read())
                {
                    fieldTextType = objDBReader.GetInt("FIELD_TYPE");
                    if (fieldTextType.Equals((int)SupplementalFieldTypes.SuppTypeMemo) || fieldTextType.Equals((int)SupplementalFieldTypes.SuppTypeFreeText) || fieldTextType.Equals((int)SupplementalFieldTypes.SuppTypeMultiTextCode))
                    {
                        this.AddUnique(arrlstTextSuppFields, objField.Table + "." + objField.Name);
                    }
                }
            }


            ////For Multi-Code, Multi-State, Multi-Entity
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

        internal void SetSearchArrayDisplayField(List<string> arrlstDisplayFields, Field objField, List<string> arrlstDisplayTables, int cnt, bool multiValues)
        {
            int index;
            ResultListHelper objResultListHelper = new ResultListHelper(this.Userlogin, this.configuration, this.connectionStrings);

            string tmpFieldTable = ((objField.IsSupp && multiValues) ? "SUPP_MULTI_VALUE " : string.Empty) + objField.Table;
            this.AddUnique(arrlstDisplayTables, tmpFieldTable);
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

            index = objResultListHelper.IndexInArray(arrlstDisplayTables, tmpFieldTable);
            if (arrlstDisplayFields[index].ToString() != string.Empty)
            {
                arrlstDisplayFields[index] = arrlstDisplayFields[index] + ",";
            }

            arrlstDisplayFields[index] = arrlstDisplayFields[index] + objField.Table + "." + objField.Name + "  FLD" + cnt.ToString().Trim();

        }


        /// <summary>
        /// Adds the unique.
        /// </summary>
        /// <param name="arrlstTable">The array list table.</param>
        /// <param name="item">The item.</param>
        internal void AddUnique(List<string> arrlstTable, string item)
        {
            if (!arrlstTable.Contains(item))
            {
                arrlstTable.Add(item);
            }
        }
        internal void SetValues(Field objField, ref StringBuilder values, ref string opt, ref string criteria)
        {
            foreach (TableValue obj2 in objField.TableValues)
            {
                if (values.Length != 0)
                {
                    values.Append(",");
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

        internal string SetSearchValue(ref string searchOperator, Field objField, string searchEntityTableId)
        {
            string searchValue = string.Empty;
            StringBuilder querySql;
            Dictionary<string, object> dictParams;
            querySql = new StringBuilder();
            dictParams = new Dictionary<string, object>();
            querySql.AppendFormat("SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = {0}", "~EntityType~");
            dictParams.Add("EntityType", Convert.ToInt16(searchEntityTableId));
            using (DbReader objReader = DbFactory.ExecuteReader(this.Userlogin.objRiskmasterDatabase.ConnectionString, querySql.ToString(), dictParams))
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
        /// Gets the value
        /// </summary>
        /// <returns></returns>
        internal bool GetMultiLanguageSetting()
        {
            string sQuery = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_MULTI_LANG'";
            using (DbReader reader = DbFactory.GetDbReader(this.Userlogin.objRiskmasterDatabase.ConnectionString, sQuery))
            {
                if (reader.Read())
                {
                    return Conversion.ConvertStrToBool(Conversion.ConvertObjToStr(reader.GetValue("STR_PARM_VALUE")));
                }
            }
            return false;
        }

        /// <summary>
        /// Checks the utility settings.
        /// </summary>
        /// <param name="searchFieldTable">The search field table.</param>
        /// <param name="searchFieldName">Name of the search field.</param>
        /// <param name="objSettings">The object settings.</param>
        /// <returns>Utility Settings</returns>
        internal bool CheckUtilSettings(Field objField, SysSettings objSettings)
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
        /// Sets the org level.
        /// </summary>
        /// <param name="orgEntityTblId">The org entity table identifier.</param>
        /// <returns>Org Level</returns>
        public string SetOrgLevel(string orgEntityTblId)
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

        internal int IndexInArray(List<string> p_arrlstArray, string p_sItem)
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

        internal bool IsDate(string p_sDate, string dateFormat)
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

        /// <summary>
        /// Gets the result page.
        /// </summary>
        /// <param name="page">The page.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchResultPath">The search result path.</param>
        /// <param name="objSearchResultList">The object search result list.</param>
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
                throw new RMAppException(Globalization.GetString("ResultList.GetResultPage.Error", this.Userlogin.ClientId), p_objException);
            }
        }

        /// <summary>
        /// Gets the code field restricted.
        /// </summary>
        /// <param name="objSearchRun">The object search run.</param>
        internal string GetCodeFieldRestricted(SearchRun objSearchRun)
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
                { "CodeFieldRestrict", codeFieldRestrict }
            };
            using (DbReader objreader = DbFactory.ExecuteReader(this.Userlogin.objRiskmasterDatabase.ConnectionString, querySql.ToString(), dictParams))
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

            return codeFieldRestrict;
        }


        /// <summary>
        /// Gets the org hierarchy children.
        /// </summary>
        /// <param name="orgEntityId">The org entity identifier.</param>
        /// <param name="orgEntityLevel">The org entity level.</param>
        /// <returns>Hierarchy Children</returns>
        internal string GetOrgHierarchyChilden(string orgEntityId, int orgEntityLevel)
        {
            string querySql;
            try
            {
                string searchEntityLevel = this.SetOrgLevel(orgEntityLevel.ToString());
                ArrayList arrChildEntityLevels = new ArrayList();
                while (orgEntityLevel < 1012)
                {
                    orgEntityLevel++;
                    arrChildEntityLevels.Add(this.SetOrgLevel(orgEntityLevel.ToString()));
                }

                StringBuilder childEntities = new StringBuilder();
                childEntities.Append(orgEntityId);
                foreach (string searchLevel in arrChildEntityLevels)
                {
                    querySql = string.Format("SELECT DISTINCT {0} FROM ORG_HIERARCHY WHERE {1} = {2}", searchLevel, searchEntityLevel, orgEntityId);
                    using DbReader objDb = DbFactory.GetDbReader(this.Userlogin.objRiskmasterDatabase.ConnectionString, querySql);
                    while (objDb.Read())
                    {
                        childEntities.AppendFormat(",{0}", objDb.GetInt32(searchLevel));
                    }
                }

                return childEntities.ToString();
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("ResultList.GetOrgHierarchyChilden.Error", this.Userlogin.ClientId), p_objException);
            }
        }
        internal void SetCriteriaTABLELIST(SearchRun objSearchRun, ref string criteria, string searchValue, string searchOperator, Field objField, List<string> arrlstQueryTables)
        {
            long entityTableRestrict = 0;

            if ((objSearchRun.CatId != ConstGlobals.ENTITY_SEARCH) || (entityTableRestrict <= 0) || (objField.Name != "ENTITY_TABLE_ID") && (!(entityTableRestrict >= 1005 && entityTableRestrict <= 1012) && (criteria != string.Empty)))
            {
                if (Conversion.ConvertStrToDouble(searchValue) != 0 && searchValue != searchOperator)
                {
                    criteria += " AND ";
                    criteria = criteria + objField.Table + "." + objField.Name + " " + searchOperator + " " + Conversion.ConvertStrToDouble(searchValue);
                }

                ////Add table to table list (if not already there)
                this.AddUnique(arrlstQueryTables, objField.Table);
            }

        }


    }
}
