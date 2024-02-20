// <copyright file="EntitySearchResults.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Search.Infrastructure.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;    
    using Search.Application.Models;

    /// <summary>
    /// Class to generate Entity search results.
    /// </summary>
    public class EntitySearchResults
    {
        private readonly UserLogin userLogin;
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// addressesIncluded.
        /// </summary>
        private bool addressesIncluded;

        /// <summary>
        /// Initializes a new instance of the <see cref="EntitySearchResults"/> class.
        /// </summary>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="objConnection">objConnection.</param>
        public EntitySearchResults(IConfiguration configuration, ConnectionStrings connectionStrings, UserLogin userLogin, DbConnection objConnection)
        {
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;
            this.userLogin = userLogin;
            this.DbConnection = objConnection;
        }

        /// <summary>Gets or sets g
        ///  Gets or sets the Db Connection.
        /// </summary>
        internal DbConnection DbConnection { get; set; }

        /// <summary>
        /// Gets or sets the select org levels.
        /// </summary>
        /// <value>
        /// The select org levels.
        /// </value>
        internal string SelOrgLevels { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets the pi parent comp.
        /// </summary>
        /// <value>
        /// The  parent comp.
        /// </value>
        internal string PiParentComp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the phone numbers included.
        /// </summary>
        private bool PhoneNumbersIncluded { get; set; } = false;

        /// <summary>
        /// Does the entity search.
        /// </summary>
        /// <param name="orderBy">The order by.</param>
        /// <param name="arrLstQueryTables">The array list query tables.</param>
        /// <param name="arrLstDisplayTables">The array list display tables.</param>
        /// <param name="p_sEntityData">p_sEntityData.</param>
        /// <param name="objSearchRun">objSearchRun.</param>
        /// <param name="dictParams">dictParams.</param>
        internal void DoEntitySearch(List<Tuple<string, string>> orderBy, List<string> arrLstQueryTables, List<string> arrLstDisplayTables, ref string p_sEntityData, SearchRun objSearchRun, Dictionary<string, object> dictParams)
        {
            SearchResults objSearchResults = new SearchResults(this.configuration, this.connectionStrings, this.userLogin, this.DbConnection);

            string criteriaQuery = objSearchRun.Criteria;
            string justFieldNames = objSearchRun.SearchJustFieldNames;

            objSearchResults.WhereClause = string.Empty;
            objSearchResults.FromClause = "ENTITY";
            objSearchResults.Tablelsadded.Add("ENTITY");

            string where = string.Empty;

            this.SetWhereClauseExcludedRole(objSearchRun, objSearchResults);
            SetWhereForValidPayee(objSearchRun, objSearchResults);

            if (objSearchResults.SysSettingsGlobal.StatusActive)
            {
                string presentDate = Conversion.ToDbDate(Conversion.GetOverRideDate(this.userLogin.ClientId, this.configuration, this.connectionStrings));
                where = where + " ( ENTITY.EFFECTIVE_DATE <='" + presentDate + "'  OR ENTITY.EFFECTIVE_DATE IS NULL OR ENTITY.EFFECTIVE_DATE ='')";
                where = where + " AND ( ENTITY.EXPIRATION_DATE >='" + presentDate + "'  OR ENTITY.EXPIRATION_DATE IS NULL OR ENTITY.EXPIRATION_DATE ='')";
                objSearchResults.AppendWhereClause(where);
            }
            else
            {
                justFieldNames = justFieldNames + ",ENTITY.EFFECTIVE_DATE EFFDATE,ENTITY.EXPIRATION_DATE EXPDATE";
            }

            this.SetWhereClauseOnEntityTableRestrict(objSearchRun, criteriaQuery, objSearchResults);
            this.SetWhereClauseOnOrgSec(objSearchResults);
            this.AddEntityChildInEnitySearch(arrLstDisplayTables, arrLstQueryTables, objSearchRun, objSearchResults);
            objSearchResults.AddSuppMultiValueinSearch(arrLstDisplayTables, "ENTITY");

            ////Now Supplimental Multi-Code Field allowed
            objSearchResults.CreateSMVAlias(arrLstQueryTables, "ENTITY.ENTITY_ID");
            ////add on actual criteria
            if (criteriaQuery.Trim() != string.Empty)
            {
                objSearchResults.AppendWhereClause(criteriaQuery);
            }

            if (this.addressesIncluded && !this.PhoneNumbersIncluded)
            {
                justFieldNames += ",ENTITY_X_ADDRESSES.ADDRESS_ID";
            }
            else if (this.PhoneNumbersIncluded && !this.addressesIncluded)
            {
                justFieldNames += ",ADDRESS_X_PHONEINFO.PHONE_ID";
            }

            if (this.SelOrgLevels != string.Empty)
            {
                if (objSearchResults.SysSettingsGlobal.UseEnhPolFlag == 0)
                {
                    objSearchResults.Tablelist.Add("POLICY p");
                    objSearchResults.Tablelist.Add("POLICY_X_INSURED pxi");
                }
                else
                {
                    objSearchResults.Tablelist.Add("POLICY_ENH p");
                    objSearchResults.Tablelist.Add("POLICY_X_INSRD_ENH pxi");
                }

                if (objSearchResults.TableName == "INSURERS")
                {
                    where = " entity.entity_id = p.insurer_eid AND p.policy_id = pxi.policy_id AND pxi.insured_eid IN (" + this.SelOrgLevels + ")";
                    objSearchResults.AppendWhereClause(where);
                }
                else if (objSearchResults.TableName == "BROKER")
                {
                    where = "  entity.entity_id = p.BROKER_EID AND p.policy_id = pxi.policy_id AND pxi.insured_eid IN (" + this.SelOrgLevels + ")";
                    objSearchResults.AppendWhereClause(where);
                }
            }

            if (!objSearchResults.SysSettingsGlobal.StatusActive)
            {
                justFieldNames = justFieldNames + ", ENTITY.EFFECTIVE_DATE, ENTITY.EXPIRATION_DATE ";
            }

            p_sEntityData = objSearchResults.GetResultString(objSearchRun, justFieldNames, orderBy, "ENTITY.ENTITY_ID", dictParams);
        }
        private static void SetWhereForValidPayee(SearchRun objSearchRun, SearchResults objSearchResults)
        {
            string where = string.Empty;
            Field searchFieldIsValidPayee = objSearchRun.SearchFields.FirstOrDefault(x => x.Name == "IS_VALID_PAYEE");

            if (searchFieldIsValidPayee != null && searchFieldIsValidPayee.SearchInputValue == "true")
            {               
              where= "ENTITY_ID IN (SELECT DISTINCT PAYEE_EID FROM FUNDS WHERE PAYEE_EID <> 0)";                
            }

            objSearchResults.AppendWhereClause(where);



        }

        private void SetWhereClauseExcludedRole(SearchRun objSearchRun, SearchResults objSearchResults)
        {
            string where;
            if (objSearchRun.IncludeDeletedEntities)
            {
                where = " ENTITY.ENTITY_ID > 0";
            }
            else
            {
                where = " ENTITY.ENTITY_ID > 0 AND ENTITY.DELETED_FLAG = 0";
            }
            if (!objSearchResults.SysSettingsGlobal.UseEntityRole && !string.IsNullOrEmpty(this.PiParentComp))
            {
                string excludedRole = CommonFunctions.GetPIIncludedRoles(this.userLogin.objRiskmasterDatabase.ConnectionString, this.PiParentComp, true, false, true);

                if (!string.IsNullOrEmpty(excludedRole))
                {
                    if (objSearchRun.EntityTableRestrict > 0)
                    {
                        where = string.Concat(where, " AND ENTITY.ENTITY_TABLE_ID IN (", excludedRole, ",", objSearchRun.EntityTableRestrict, ")");
                    }
                    else
                    {
                        where = string.Concat(where, " AND ENTITY.ENTITY_TABLE_ID IN (", excludedRole, ")");
                    }
                }
            }

            objSearchResults.AppendWhereClause(where);
        }

        private void SetWhereClauseOnEntityTableRestrict(SearchRun objSearchRun, string criteriaQuery, SearchResults objSearchResults)
        {
            string where;
            if (objSearchRun.EntityTableRestrict >= 1005 && objSearchRun.EntityTableRestrict <= 1012)
            {
                where = $" ENTITY.ENTITY_TABLE_ID = {objSearchRun.EntityTableRestrict} ";
                objSearchResults.AppendWhereClause(where);
            }
            else if (objSearchRun.EntityTableRestrict > 0 && !objSearchResults.SysSettingsGlobal.UseEntityRole)
            {
                where = $"  ENTITY.ENTITY_TABLE_ID = {objSearchRun.EntityTableRestrict}";
                objSearchResults.AppendWhereClause(where);
            }
            else if (objSearchRun.EntityTableRestrict == -1 || objSearchRun.EntityTableRestrict == 0)
            {
                this.GetTableID(criteriaQuery, objSearchResults);
                if (objSearchRun.SysEx != null)
                {
                    this.GetDataToFilterOtherPeople(objSearchRun, objSearchResults);
                }
                else if (objSearchRun.EntityTableRestrict == -1)
                {
                    if (objSearchResults.SysSettingsGlobal.UseEntityRole)
                    {
                        where = " (ENTITY.ENTITY_TABLE_ID=0) ";
                    }
                    else
                    {
                        where = "  (ENTITY.ENTITY_TABLE_ID < 1005 OR ENTITY.ENTITY_TABLE_ID > 1012) ";
                    }

                    objSearchResults.AppendWhereClause(where);
                }
            }
            else if (objSearchRun.EntityTableRestrict == ConstGlobals.OrgheiSearchParm)
            {
                where = " (ENTITY.ENTITY_TABLE_ID >= 1005 AND ENTITY.ENTITY_TABLE_ID <= 1012)";
                objSearchResults.AppendWhereClause(where);
            }
        }

        private void GetDataToFilterOtherPeople(SearchRun objSearchRun, SearchResults objSearchResults)
        {
            bool filterOtherPeople = false;
            string where;
            if (objSearchRun.SysEx != string.Empty && objSearchRun.SysEx.IndexOf("bFunds") != -1)
            {
                using (DbReader objReader = this.DbConnection.ExecuteReader("SELECT * FROM SYS_PARMS"))
                {
                    if (objReader.Read())
                    {
                        filterOtherPeople = Convert.ToBoolean(objReader.GetValue("FILTER_OTH_PEOPLE"));
                    }
                }

                if (objSearchResults.SysSettingsGlobal.UseEntityRole)
                {
                    where = " (ENTITY.ENTITY_TABLE_ID = 0)";
                    objSearchResults.AppendWhereClause(where);
                }
                else
                {
                    if (filterOtherPeople)
                    {
                        where = " ((ENTITY.ENTITY_TABLE_ID < 1005 OR ENTITY.ENTITY_TABLE_ID > 1012) AND ENTITY.ENTITY_TABLE_ID <> 1046)"; ////mwc 05/13/2003
                    }
                    else
                    {
                        where = " (ENTITY.ENTITY_TABLE_ID < 1005 OR ENTITY.ENTITY_TABLE_ID > 1012)";
                    }

                    objSearchResults.AppendWhereClause(where);
                }
            }
        }

        private void GetTableID(string criteriaQuery, SearchResults objSearchResults)
        {
            string tableId;
            StringBuilder sbtableIds = new StringBuilder();
            string stableIds = string.Empty;
            if (objSearchResults.TableName == "PHYSICIANS,MEDICAL_STAFF,EMPLOYEES" && criteriaQuery == string.Empty && objSearchResults.SysSettingsGlobal.PhysicianSearchFlag)
            {
                using (DbReader objReader = this.DbConnection.ExecuteReader("SELECT GLOSSARY.TABLE_ID,GLOSSARY_TEXT.TABLE_NAME FROM GLOSSARY,GLOSSARY_TEXT WHERE GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID  AND GLOSSARY.SYSTEM_TABLE_NAME IN ( 'PHYSICIANS','MEDICAL_STAFF','EMPLOYEES' ) ORDER BY GLOSSARY_TEXT.TABLE_NAME"))
                {
                    while (objReader.Read())
                    {
                        tableId = objReader.GetValue(0).ToString();
                        sbtableIds.Append(tableId + ",");
                    }
                }

                stableIds = sbtableIds.ToString();
                stableIds = stableIds[0..^1];
                string where = "  ENTITY.ENTITY_TABLE_ID IN (" + stableIds + ")";
                objSearchResults.AppendWhereClause(where);
            }
        }

        private void SetWhereClauseOnOrgSec(SearchResults objSearchResults)
        {
            bool entityAdmin = false;

            if (objSearchResults.IsOrgSec)
            {
                string sqlAdmin = "SELECT GROUP_ENTITIES FROM ORG_SECURITY INNER JOIN GROUP_MAP ON ORG_SECURITY.GROUP_ID = GROUP_MAP.SUPER_GROUP_ID INNER JOIN ORG_SECURITY_USER ON GROUP_MAP.GROUP_ID = ORG_SECURITY_USER.GROUP_ID WHERE USER_ID = " + this.userLogin.UserId;
                using (DbReader objDBReader = this.DbConnection.ExecuteReader(sqlAdmin))
                {
                    while (objDBReader.Read())
                    {
                        entityAdmin = objDBReader["GROUP_ENTITIES"].ToString() == "<ALL>";
                    }
                }
            }

            if (objSearchResults.IsOrgSec && !entityAdmin)
            {
                string where = " SEC_DEPT_EID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID=" + this.userLogin.UserId + ")";
                objSearchResults.AppendWhereClause(where);
            }
        }

        /// <summary>
        /// AddEntitySupinEnitySearch.
        /// </summary>
        /// <param name="arrLstDisplayTables">arrLstDisplayTables.</param>
        /// <param name="arrLstQueryTables">arrLstQueryTables.</param>
        /// <param name="objSearchRun">objSearchRun.</param>
        private void AddEntityChildInEnitySearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchRun objSearchRun, SearchResults objSearchResults)
        {
            if (objSearchRun.EntityTableRestrict == ConstGlobals.CUSTOMHIERARCHSEARCH)
            {
                objSearchResults.Tablelist.Add("GLOSSARY");
                objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY.ENTITY_TABLE_ID", "GLOSSARY.TABLE_ID", "GLOSSARY", " GLOSSARY.GLOSSARY_TYPE_CODE=11 ");
            }

            if (SearchResultsHelper.ExistsInArray(arrLstQueryTables, "ADDRESS") || SearchResultsHelper.ExistsInArray(arrLstDisplayTables, "ADDRESS"))
            {
                arrLstDisplayTables.Add("ENTITY_X_ADDRESSES");
                this.addressesIncluded = true;
            }

            objSearchResults.Tablelist.Add("ENTITY_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY.ENTITY_ID", "ENTITY_SUPP.ENTITY_ID", "ENTITY_SUPP");
            objSearchResults.Tablelist.Add("ENT_X_CONTACTINFO");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY.ENTITY_ID", "ENT_X_CONTACTINFO.ENTITY_ID", "ENT_X_CONTACTINFO");
            objSearchResults.Tablelist.Add("ENT_X_OPERATINGAS");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY.ENTITY_ID", "ENT_X_OPERATINGAS.ENTITY_ID", "ENT_X_OPERATINGAS");
            objSearchResults.Tablelist.Add("ADDRESS_X_PHONEINFO");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY.ENTITY_ID", "ADDRESS_X_PHONEINFO.ENTITY_ID", "ADDRESS_X_PHONEINFO");
            objSearchResults.Tablelist.Add("ENTITY_X_ADDRESSES");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY.ENTITY_ID", "ENTITY_X_ADDRESSES.ENTITY_ID", "ENTITY_X_ADDRESSES");
            objSearchResults.Tablelist.Add("ADDRESS");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY_X_ADDRESSES.ADDRESS_ID", "ADDRESS.ADDRESS_ID", "ADDRESS");
            objSearchResults.Tablelist.Add("ENTITY_X_CODELICEN");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY.ENTITY_ID", "ENTITY_X_CODELICEN.ENTITY_ID", "ENTITY_X_CODELICEN");
            objSearchResults.Tablelist.Add("ENT_ID_TYPE");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY.ENTITY_ID", "ENT_ID_TYPE.ENTITY_ID", "ENT_ID_TYPE", "  ENT_ID_TYPE.DELETED_FLAG = 0");
            if (objSearchResults.SysSettingsGlobal.UseEntityRole)
            {
                objSearchResults.Tablelist.Add("ENTITY_X_CATEGORY");
                objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY.ENTITY_ID", "ENTITY_X_CATEGORY.ENTITY_ID", "ENTITY_X_CATEGORY");
            }

            if (SearchResultsHelper.ExistsInArray(arrLstQueryTables, "ADDRESS_X_PHONEINFO"))
            {
                this.PhoneNumbersIncluded = true;
            }
        }
    }
}
