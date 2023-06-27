// <copyright file="SearchOptions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Search.Infrastructure.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Text;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.Configuration;
    using NJsonSchema;
    using NJsonSchema.Generation;
    using Search.API.Helpers;
    using Search.Application.Models;

    /// <summary>
    /// Contains methods for search options.
    /// </summary>
    public class SearchOptions
    {
        private const int CLAIMSEARCH = 8000001;
        private const int FLEXIBLESEARCHCLAIM = 8100001;
        private const int ENTITYSEARCH = 8000004;
        private const int FLEXIBLESEARCHENTITY = 8100004;
        private const int PAYMENTSEARCH = 8000007;
        private const int FLEXIBLESSEARCHPAYMENT = 8100007;
        private readonly UserLogin userLogin;
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly LinkGenerator linkGenerator;
        private readonly HttpRequest request;

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchOptions"/> class.
        /// Get Search Options constructior.
        /// </summary>
        /// <param name="configuration">config keys.</param>
        /// <param name="connectionStrings">connection string.</param>
        /// <param name="userLogin">user login oject.</param>
        /// <param name="httpContextAccessor">http context acceesor.</param>
        /// <param name="generator">link generator.</param>
        /// <param name="request">request.</param>
        public SearchOptions(IConfiguration configuration, ConnectionStrings connectionStrings, UserLogin userLogin, IHttpContextAccessor httpContextAccessor, LinkGenerator generator, HttpRequest request)
        {
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;
            this.userLogin = userLogin;
            this.SysSettingsGlobal = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings);
            this.httpContextAccessor = httpContextAccessor;
            this.linkGenerator = generator;
            this.request = request;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchOptions"/> class.
        /// Get Search Options constructior.
        /// </summary>
        /// <param name="configuration">config keys.</param>
        /// <param name="connectionStrings">connection string.</param>
        /// <param name="userLogin">user login oject.</param>
        /// <param name="httpContextAccessor">http context acceesor.</param>
        /// <param name="generator">link generator.</param>
        public SearchOptions(IConfiguration configuration, ConnectionStrings connectionStrings, UserLogin userLogin, IHttpContextAccessor httpContextAccessor, LinkGenerator generator)
        {
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;
            this.userLogin = userLogin;
            this.SysSettingsGlobal = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings);
            this.httpContextAccessor = httpContextAccessor;
            this.linkGenerator = generator;
        }

        private enum SerachFieldItemType
        {
            SearchField = 0,
            DisplayField = 1,
        }

        /// <summary>
        /// Gets or sets the system settings global.
        /// </summary>
        /// <value>
        /// The system settings global.
        /// </value>
        public SysSettings SysSettingsGlobal
        {
            get; set;
        }

        /// <summary>
        /// Gets complete serach dictionary.
        /// </summary>
        /// <param name="searchCategoryId">search category id.</param>
        /// <param name="viewId">search view name.</param>
        /// <param name="formname">form name.</param>
        /// <returns>Search Dictionary.</returns>
        public SearchRun GetSearchRunObject(int searchCategoryId, int viewId, string formname)
        {
            Dictionary<string, string> requestParams = NavigationLinkHelper.GetQueryStrings(this.request);
            List<HrefLink> itemHref = new List<HrefLink>();
            SearchRun objsearchRunTemplate = new SearchRun();
            string tableRestrict;
            List<DisplayField> fields = new List<DisplayField>();
            DisplayField fieldObj = null;
            objsearchRunTemplate.LookUpId = "0";
            objsearchRunTemplate.ViewId = viewId;
            objsearchRunTemplate.CatId = searchCategoryId;
            XmlDocument userPrefXml = this.GetUserPrefNode(this.userLogin.UserId);
            XmlNodeList userPrefXmlRemovedSearchField = null;
            string formNameWithViewId = formname.ToLower() + "_" + viewId;
            if (userPrefXml != null && userPrefXml.SelectSingleNode("//UserPrefSearchField") != null && userPrefXml.SelectSingleNode("//UserPrefSearchField/" + formNameWithViewId) != null)
            {
                userPrefXmlRemovedSearchField = userPrefXml.SelectNodes("//" + formNameWithViewId + "/SearchField");
            }

            tableRestrict = this.GetRestrictedTable(ref formname);
            objsearchRunTemplate.UserDateFormat = Conversion.GetDateFormatForLanguageCode(this.userLogin.objUser.NlsCode.ToString(), this.userLogin.ClientId, this.configuration, this.connectionStrings);
            bool isDynamicSearch = this.IsDynamicSearchView(objsearchRunTemplate.ViewId);
            objsearchRunTemplate.ViewName = viewId != 0 ? this.GetSearchViewName(viewId) : string.Empty;
            objsearchRunTemplate.SearchFields = this.GetSearchFields(searchCategoryId, viewId, formname, (int)SerachFieldItemType.SearchField, tableRestrict);
            objsearchRunTemplate.ViewSearchFields = objsearchRunTemplate.SearchFields;
            if ((viewId == 0 && searchCategoryId != 20) || isDynamicSearch)
            {
                objsearchRunTemplate.SearchFields.ForEach(searchproperty =>
                {
                    fieldObj = new DisplayField
                    {
                        IsSupp = searchproperty.IsSupp,
                        Name = searchproperty.Name,
                        SeqNum = searchproperty.SeqNum,
                        Table = searchproperty.Table,
                        Text = searchproperty.Text,
                        FieldLink = searchproperty.FieldLink,
                        FieldDescription = searchproperty.FieldDescription,
                    };
                    fields.Add(fieldObj);
                });
                objsearchRunTemplate.DisplayFields = fields;
            }

            objsearchRunTemplate.SearchFields = this.FilterTheSearchFieldListUsingUserPrefXml(userPrefXmlRemovedSearchField, objsearchRunTemplate.SearchFields);
            objsearchRunTemplate.Links = NavigationLinkHelper.GetSelfLink(requestParams, this.httpContextAccessor, itemHref, this.configuration);
            return objsearchRunTemplate;
        }

        /// <summary>
        /// Get Query for complate serach dictionary based on search type(category).
        /// </summary>
        /// <param name="iCatId">Search Category ID.</param>
        /// <param name="dictParams">out parameter - dictionary parameters.</param>
        /// <returns>retrn sql.</returns>
        public StringBuilder GetQueryForCompleteSearchDictionary(int iCatId, out Dictionary<string, object> dictParams)
        {
            StringBuilder sSQL = new StringBuilder();
            dictParams = new Dictionary<string, object>();
            sSQL.Append("SELECT DISTINCT DISPLAY_CAT,FIELD_ID,FIELD_DESC,FIELD_TYPE,FIELD_TABLE,FIELD_NAME,CODE_TABLE, SEARCH_CAT.CAT_NAME, GLOSSARY_TEXT.TABLE_NAME , DISPLAY_CAT,FIELD_DESC FROM SEARCH_DICTIONARY SD ");
            sSQL.Append(" LEFT OUTER JOIN GLOSSARY on GLOSSARY.SYSTEM_TABLE_NAME = SD.FIELD_TABLE ");
            sSQL.Append(" LEFT OUTER JOIN GLOSSARY_TEXT on GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID");
            sSQL.Append(" LEFT OUTER JOIN SEARCH_CAT on SD.CAT_ID = SEARCH_CAT.CAT_ID");
            sSQL.Append(" WHERE SD.CAT_ID = ~iCatId~ ");
            if (iCatId == 2)
            {
                sSQL.Append(" AND SD.FIELD_TABLE != 'CLAIM' AND SD.FIELD_TABLE != 'ADJUSTER_ENTITY' ");
            }

            if (!this.SysSettingsGlobal.UseClientProgram)
            {
                sSQL.Append(" AND SD.FIELD_TABLE != 'CLIENT_PROGRAM' AND SD.FIELD_TABLE != 'CLIENT_PROGRAM_SUPP' ");
            }

            sSQL.Append(" ORDER BY SD.DISPLAY_CAT,SD.FIELD_DESC");
            dictParams.Add("iCatId", iCatId);
            return sSQL;
        }

        /// <summary>
        /// Get Serach Fields for serach options.
        /// </summary>search
        /// <param name="iCatId">search category id.</param>
        /// <param name="viewId">search view id.</param>
        /// <param name="formname">search form name.</param>
        /// <param name="searchFieldItemType">search field item type- 0 for searchfields, 1 for diaply fields.</param>
        /// <param name="tableRestrict">Restricted table.</param>
        /// <returns>List of serach fields.</returns>
        public List<Field> GetSearchFields(int iCatId, int viewId, string formname, int searchFieldItemType, string tableRestrict)
        {
            List<Field> searchFields = new List<Field>();
            string sSQL;
            Dictionary<string, object> dictParams;
            if (iCatId == 0 && viewId != 0)
            {
                iCatId = this.GetCategoryIdFromSearchView(viewId);
            }

            if (viewId == 0 && iCatId != 20)
            {
                searchFields = this.GetCompleteSearchFields(iCatId, formname, tableRestrict);
            }
            else if (viewId != 0)
            {
                bool isDynamicSearch = this.IsDynamicSearchView(viewId);
                sSQL = !isDynamicSearch ? this.GetQueryForSearchViewDef(viewId, searchFieldItemType, iCatId, out dictParams).ToString() : this.GetQueryForDynamicSearchDefinition(viewId, iCatId, out dictParams).ToString();
                using (DbReader objRdr = DbFactory.ExecuteReader(this.userLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams))
                {
                    this.GetFields(objRdr, formname, iCatId, ref searchFields, tableRestrict);
                }

                if (!isDynamicSearch)
                {
                    sSQL = this.GetQueryForSearchViewDefSupplemental(viewId, searchFieldItemType, iCatId, out dictParams).ToString();

                    using (DbReader objRdr = DbFactory.ExecuteReader(this.userLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams))
                    {
                        this.GetSupplFields(objRdr, formname, ref searchFields);
                    }
                }

                this.GetFieldsInSequence(ref searchFields);
            }

            return searchFields;
        }

        /// <summary>
        /// Gets the field in order.
        /// </summary>
        /// <param name="searchFields">Search Fields</param>
        public void GetFieldsInSequence(ref List<Field> searchFields)
        {
            searchFields = searchFields.OrderBy(o => o.SeqNum).ToList();
        }

        /// <summary>
        /// Gets the sql query along with dictionary parameters to obtain serach view definition for dynamic search.
        /// </summary>
        /// <param name="viewId">Search View ID.</param>
        /// <param name="iCatId">iCatId.</param>
        /// <param name="dictParams">Dictionary object for sql query parameters.</param>
        /// <returns>returns string builder for sql query.</returns>
        public string GetQueryForDynamicSearchDefinition(int viewId, int iCatId, out Dictionary<string, object> dictParams)
        {
            dictParams = new Dictionary<string, object>();
            StringBuilder query = new StringBuilder();
            query.Append("SELECT DISTINCT SEARCH_DICTIONARY.FIELD_ID,");
            query.Append(" SEARCH_DICTIONARY.FIELD_DESC,SEARCH_DICTIONARY.FIELD_NAME,SEARCH_DICTIONARY.FIELD_TABLE,SEARCH_DICTIONARY.FIELD_TYPE,");
            query.Append(" SEARCH_DICTIONARY.OPT_MASK, SEARCH_DICTIONARY.CODE_TABLE,SEARCH_CAT.CAT_NAME, GLOSSARY_TEXT.TABLE_NAME , DISPLAY_CAT,FIELD_DESC ,");
            query.Append(" SEARCH_DICTIONARY.DISPLAY_CAT FROM SEARCH_VIEW ");
            query.Append(" INNER JOIN SEARCH_DICTIONARY On SEARCH_DICTIONARY.CAT_ID = SEARCH_VIEW.CAT_ID ");
            query.Append(" INNER JOIN SEARCH_VIEW_PERM on SEARCH_VIEW.VIEW_ID = SEARCH_VIEW_PERM.VIEW_ID ");
            query.Append(" LEFT OUTER JOIN GLOSSARY on GLOSSARY.SYSTEM_TABLE_NAME = SEARCH_DICTIONARY.FIELD_TABLE ");
            query.Append(" LEFT OUTER JOIN GLOSSARY_TEXT on GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID ");
            query.Append(" LEFT OUTER JOIN SEARCH_CAT on SEARCH_DICTIONARY.CAT_ID = SEARCH_CAT.CAT_ID ");
            query.Append(" WHERE SEARCH_VIEW.VIEW_ID = ~ViewID~");
            query.Append(" AND SEARCH_DICTIONARY.CAT_ID = SEARCH_VIEW.CAT_ID ");
            query.Append(" AND SEARCH_VIEW.VIEW_ID = SEARCH_VIEW_PERM.VIEW_ID ");
            query.Append(" AND SEARCH_DICTIONARY.CAT_ID = ~CatId~");
            query.Append(" AND (SEARCH_VIEW_PERM.USER_ID = ~UserID~ OR SEARCH_VIEW_PERM.GROUP_ID = ~GroupID~ OR (SEARCH_VIEW_PERM.USER_ID = 0 AND SEARCH_VIEW_PERM.GROUP_ID = 0))");
            query.Append(" ORDER BY SEARCH_DICTIONARY.DISPLAY_CAT,SEARCH_DICTIONARY.FIELD_DESC ");
            dictParams.Add("ViewID", viewId.ToString());
            dictParams.Add("CatId", iCatId);
            dictParams.Add("UserID", this.userLogin.UserId.ToString());
            dictParams.Add("GroupID", this.userLogin.GroupId.ToString());
            return query.ToString();
        }

        /// <summary>
        /// Gets the sql query along with dictionary parameters to obtain supplement fields based on supp table and supp field.
        /// </summary>
        /// <param name="suppFiledTable">Supp Table Name.</param>
        /// <param name="iCatId">CatId.</param>
        /// <param name="dictParams">Dictionary object for sql query parameters.</param>
        /// <returns>returns string builder for sql query.</returns>
        public StringBuilder GetQueryForSupplimentFields(string suppFiledTable, int iCatId, out Dictionary<string, object> dictParams)
        {
            StringBuilder query = new StringBuilder();
            dictParams = new Dictionary<string, object>();
            query.Append("SELECT DISTINCT SUPP_DICTIONARY.FIELD_ID,");
            query.Append(" SUPP_DICTIONARY.USER_PROMPT,SUPP_DICTIONARY.SUPP_TABLE_NAME,SUPP_DICTIONARY.SYS_FIELD_NAME,SUPP_DICTIONARY.FIELD_TYPE, ");
            query.Append(" SUPP_DICTIONARY.CODE_FILE_ID,SUPP_DICTIONARY.MULTISELECT ,SEARCH_DICTIONARY.DISPLAY_CAT,SEARCH_CAT.CAT_NAME, GLOSSARY_TEXT.TABLE_NAME ,");
            query.Append(" DISPLAY_CAT,FIELD_DESC FROM SUPP_DICTIONARY  ");
            query.Append(" INNER JOIN SEARCH_DICTIONARY on SUPP_DICTIONARY.SUPP_TABLE_NAME = SEARCH_DICTIONARY.FIELD_TABLE");
            query.Append(" LEFT OUTER JOIN GLOSSARY on GLOSSARY.SYSTEM_TABLE_NAME = SEARCH_DICTIONARY.FIELD_TABLE");
            query.Append(" LEFT OUTER JOIN GLOSSARY_TEXT on GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID");
            query.Append(" LEFT OUTER JOIN SEARCH_CAT on SEARCH_DICTIONARY.CAT_ID = SEARCH_CAT.CAT_ID  ");
            query.Append(" WHERE SUPP_DICTIONARY.DELETE_FLAG <> -1 AND SUPP_DICTIONARY.FIELD_TYPE <> 7 AND SUPP_DICTIONARY.FIELD_TYPE <> 20 AND SUPP_DICTIONARY.FIELD_TYPE <> 4 AND SUPP_DICTIONARY.FIELD_TYPE <> 17 AND SUPP_DICTIONARY.FIELD_TYPE<> 25 AND SUPP_DICTIONARY.FIELD_TYPE<> 23 AND SUPP_DICTIONARY.FIELD_TYPE<> 26 AND SUPP_DICTIONARY.FIELD_TYPE<> 41 AND SUPP_DICTIONARY.SUPP_TABLE_NAME =~SUPP_TABLE~ AND SEARCH_DICTIONARY.CAT_ID=~CATID~ ");
            query.Append(" ORDER BY USER_PROMPT");
            dictParams.Add("SUPP_TABLE", suppFiledTable);
            dictParams.Add("CATID", iCatId);
            return query;
        }

        /// <summary>
        /// Search Category Options.
        /// </summary>
        /// <param name="searchformname">Search Category(formname).</param>
        /// <param name="httpRequest">httpRequest.</param>
        /// <param name="catID">Search Cat.</param>
        /// <returns>Dynamic.</returns>
        public dynamic SearchFormOptions(string searchformname, HttpRequest httpRequest, int catID)
        {
            ResultList outResultList = new ResultList(this.userLogin, this.configuration, this.connectionStrings);

            Dictionary<string, string> requestParams = NavigationLinkHelper.GetQueryStrings(httpRequest);
            bool isCount = requestParams.ContainsKey("_count");
            if (isCount)
            {
                requestParams.Remove("_count");
            }

            JsonSchemaGeneratorSettings setting = new JsonSchemaGeneratorSettings
            {
                FlattenInheritanceHierarchy = true,
            };
            List<Link> linkoptions = new List<Link>();
            var schema = JsonSchema.FromType<SearchRun>(setting);
            PageLinkBuilder paging = new PageLinkBuilder();
            int start = NavigationLinkHelper.GetQueryString(httpRequest, "_start") != string.Empty ? Convert.ToInt32(NavigationLinkHelper.GetQueryString(httpRequest, "_start")) : 0;
            int pageSize = outResultList.GetRecordsPerPage();
            if (!string.IsNullOrEmpty(NavigationLinkHelper.GetQueryString(httpRequest, "_num")))
            {
                pageSize = Convert.ToInt32(NavigationLinkHelper.GetQueryString(httpRequest, "_num"));
            }

            start = start == 0 ? 0 : start / pageSize;
            string qs = paging.PagingFromQueryStringNoCount(requestParams, start, pageSize);
            linkoptions.Add(this.GenerateLink("GET", "FETCH", "searchformviews", new { formname = searchformname }, null, "get search views", string.Empty));
            if (this.userLogin.IsAllowedEx(FLEXIBLESEARCHCLAIM) && catID == ConstGlobals.CLAIMSEARCH)
            {
                linkoptions.Add(this.GenerateLink("GET", "FETCH", "flexiblesearchrequestremplate", new { formname = searchformname }, null, "Get Flexible Search Request Template", string.Empty));
            }

            if (this.userLogin.IsAllowedEx(FLEXIBLESEARCHENTITY) && catID == ConstGlobals.ENTITYSEARCH)
            {
                linkoptions.Add(this.GenerateLink("GET", "FETCH", "flexiblesearchrequestremplate", new { formname = searchformname }, null, "Get Flexible Search Request Template", string.Empty));
            }

            if (this.userLogin.IsAllowedEx(FLEXIBLESSEARCHPAYMENT) && catID == ConstGlobals.PAYMENTSEARCH)
            {
                linkoptions.Add(this.GenerateLink("GET", "FETCH", "flexiblesearchrequestremplate", new { formname = searchformname }, null, "Get Flexible Search Request Template", string.Empty));
            }

            linkoptions.Add(this.GenerateLink("POST", "POST", "searchformresults", new { formname = searchformname }, schema, "Do Search", qs));

            var requiredFields = schema.ActualProperties.Where(x => x.Value.IsRequired).Select(x => char.ToLowerInvariant(x.Key[0]) + x.Key.Substring(1));
            var myAnonymousType = new { links = linkoptions, properties = schema.ActualProperties, required = requiredFields, title = "Search Options" };
            return myAnonymousType;
        }

        /// <summary>
        /// Search View Options.
        /// </summary>
        /// <param name="searchformname">Search category(search form name).</param>
        /// <param name="viewId">Search View.</param>
        /// <param name="catID">Search Cat.</param>
        /// <returns>Dynamic.</returns>
        public dynamic SearchFormViewOptions(string searchformname, int viewId, int catID)
        {
            List<Link> linkoptions = new List<Link>();
            Link oLink = this.GenerateLink("GET", "FETCH", "searchformviewdefinition", new { formname = searchformname, viewId = viewId }, null, "search-view-definition");
            linkoptions.Add(oLink);
            if (this.userLogin.IsAllowedEx(CLAIMSEARCH) && catID == ConstGlobals.CLAIMSEARCH)
            {
                var schema = JsonSchema.FromType<SearchRun>();
                linkoptions.Add(this.GenerateLink("POST", "POST", "searchformresults", new { formname = searchformname }, schema, "Do Search", string.Empty));
            }

            if (this.userLogin.IsAllowedEx(ENTITYSEARCH) && catID == ConstGlobals.ENTITYSEARCH)
            {
                var schema = JsonSchema.FromType<SearchRun>();
                linkoptions.Add(this.GenerateLink("POST", "POST", "searchformresults", new { formname = searchformname }, schema, "Do Search", string.Empty));
            }

            if (this.userLogin.IsAllowedEx(PAYMENTSEARCH) && catID == ConstGlobals.PAYMENTSEARCH)
            {
                var schema = JsonSchema.FromType<SearchRun>();
                linkoptions.Add(this.GenerateLink("POST", "POST", "searchformresults", new { formname = searchformname }, schema, "Do Search", string.Empty));
            }

            var myAnonymousType = new { links = linkoptions, title = "Search View Options" };
            return myAnonymousType;
        }

        /// <summary>
        /// Search View Options.
        /// </summary>
        /// <param name="searchformname">Search category(search form name).</param>
        /// <returns>Dynamic.</returns>
        public dynamic FlexibleSearchOptions(string searchformname)
        {
            List<Link> linkoptions = new List<Link>();
            Link oLink = this.GenerateLink("GET", "FETCH", "flexiblesearchrequestremplate", new { formname = searchformname }, null, "Get Flexible Search Request Template");
            linkoptions.Add(oLink);
            var myAnonymousType = new { links = linkoptions, title = "Flexible Search Options" };
            return myAnonymousType;
        }

        /// <summary>
        /// Get search views.
        /// </summary>
        /// <param name="iCatId">searchCategoryId.</param>
        /// <param name="formname">formname.</param>
        /// <param name="needDefaultEntitySearch">Need Default Entity Search.</param>
        /// <returns>search categories.</returns>
        public ApiResponse<ViewList> GetSearchFormViews(int iCatId, string formname, bool needDefaultEntitySearch = true)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            List<HrefLink> itemHrefs = new List<HrefLink>();
            List<SearchView> lstViews = new List<SearchView>();
            StringBuilder query = new StringBuilder();
            XmlDocument objPrefXml;
            int viewId = 1;
            objPrefXml = this.GetUserPrefNode(this.userLogin.UserId);
            if (objPrefXml != null && needDefaultEntitySearch)
            {
                XmlElement objElem = (XmlElement)objPrefXml.SelectSingleNode("//SearchDefault");
                if (objElem != null && !string.IsNullOrEmpty(objElem.GetAttribute("Cat_" + iCatId.ToString())))
                {
                    viewId = Convert.ToInt32(objElem.GetAttribute("Cat_" + iCatId.ToString()));
                }
            }

            query.Append("SELECT DISTINCT SEARCH_VIEW.VIEW_ID, SEARCH_VIEW.VIEW_NAME,SEARCH_VIEW.VIEW_DESC,SEARCH_VIEW.CAT_ID,SEARCH_VIEW.DYNAMIC_SEARCH FROM SEARCH_VIEW,SEARCH_VIEW_PERM ");
            query.Append(" WHERE SEARCH_VIEW.CAT_ID = ~CatID~ ");
            query.Append(" AND SEARCH_VIEW.VIEW_ID > -100 ");
            query.Append(" AND SEARCH_VIEW.VIEW_ID = SEARCH_VIEW_PERM.VIEW_ID ");
            query.Append(" AND (SEARCH_VIEW_PERM.USER_ID = ~UserID~ OR SEARCH_VIEW_PERM.GROUP_ID =~GroupID~ OR (SEARCH_VIEW_PERM.USER_ID = 0 AND SEARCH_VIEW_PERM.GROUP_ID = 0)) ");
            query.Append(" AND SEARCH_VIEW.VIEW_NAME NOT IN ('workflow_claims','workflow_events','workflow_transaction') ");
            dictParams.Add("CatID", iCatId.ToString());
            dictParams.Add("UserID", this.userLogin.UserId.ToString());
            dictParams.Add("GroupID", this.userLogin.GroupId.ToString());
            using (DbReader objRdr = DbFactory.ExecuteReader(this.userLogin.objRiskmasterDatabase.ConnectionString, query.ToString(), dictParams))
            {
                while (objRdr.Read())
                {
                    SearchView view = new SearchView
                    {
                        CatId = objRdr.GetInt32("CAT_ID"),
                        ViewId = objRdr.GetInt32("VIEW_ID"),
                        ViewDesc = objRdr.GetString("VIEW_DESC").ToString(),
                        SearchViewName = objRdr.GetString("VIEW_NAME").ToString(),
                        IsDynamicSearch = objRdr.GetBoolean("DYNAMIC_SEARCH"),
                        IsDefaultView = objRdr.GetInt32("VIEW_ID") == viewId,
                    };
                    view.Options = new Options { Links = this.SearchFormViewLinks(formname, view.ViewId, ref itemHrefs) };
                    lstViews.Add(view);
                }
            }

            ViewList views = new ViewList { Views = lstViews };
            Dictionary<string, string> requestParams = NavigationLinkHelper.GetQueryStrings(this.request);
            ApiResponse<ViewList> viewResponse = new ApiResponse<ViewList>
            {
                Embedded = views,
                Links = NavigationLinkHelper.GetSelfLink(requestParams, this.httpContextAccessor, itemHrefs, this.configuration),
            };

            return viewResponse;
        }

        /// <summary>
        /// Gets the user preference node.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>User ID.</returns>
        public XmlDocument GetUserPrefNode(int userId)
        {
            StringBuilder sql;
            XmlDocument objPrefXml = null;
            string xml;
            Dictionary<string, object> dictParams;
            dictParams = new Dictionary<string, object>();
            sql = new StringBuilder();
            sql.AppendFormat("SELECT PREF_XML FROM USER_PREF_XML WHERE USER_ID = {0}", "~UserId~");
            dictParams.Add("UserId", userId.ToString());
            using (DbReader objReader = DbFactory.ExecuteReader(this.userLogin.objRiskmasterDatabase.ConnectionString, sql.ToString(), dictParams))
            {
                if (objReader.Read() && ((Convert.ToString(objReader.GetValue("PREF_XML")) != null) || (Convert.ToString(objReader.GetValue("PREF_XML")) != string.Empty) || objReader.GetValue("PREF_XML") != System.DBNull.Value))
                {
                    objPrefXml = new XmlDocument();
                    xml = Convert.ToString(objReader.GetValue("PREF_XML"));
                    objReader.Close();
                    objPrefXml.LoadXml(xml);
                }
            }

            return objPrefXml;
        }

        /// <summary>
        /// Create User Pref Xml.
        /// </summary>
        /// <param name="p_objUserPrefXML"> User Pref Xml.</param>
        public void CreateUserPrefXML(XmlDocument p_objUserPrefXML)
        {
            XmlElement objTempNode;
            XmlElement objParentNode;
            try
            {
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("/setting");
                if (objTempNode == null)
                {
                    objTempNode = p_objUserPrefXML.CreateElement("setting");
                    p_objUserPrefXML.AppendChild(objTempNode);
                }

                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("//UserPrefSearchField");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("//setting");
                    objTempNode = p_objUserPrefXML.CreateElement("UserPrefSearchField");
                    objParentNode.AppendChild(objTempNode);
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(p_objException.Message);
            }
        }

        /// <summary>
        /// Insert node in User Pref Xml.
        /// </summary>
        /// <param name="p_objUserPrefXML"> User Pref Xml.</param>
        /// <param name="field"> Field.</param>
        /// <param name="formName"> FormName.</param>
        /// <param name="viewId">View Id.</param>
        /// <param name="actionType"> Add/Edit.</param>
        public void InsertNodeInUserPrefXML(XmlDocument p_objUserPrefXML, Field field, string formName, int viewId, int actionType)
        {
            XmlElement objTempNode;
            XmlElement objParentNode;
            string formNameWithViewId = formName.ToLower() + "_" + viewId.ToString();
            string formNameWithViewIdNode = "//UserPrefSearchField/" + formNameWithViewId;
            try
            {
                objTempNode = p_objUserPrefXML.SelectSingleNode("//UserPrefSearchField").HasChildNodes ? (XmlElement)p_objUserPrefXML.SelectSingleNode(formNameWithViewIdNode) : null;

                if (actionType.Equals(1))
                {
                    if (objTempNode == null)
                    {
                        objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("//UserPrefSearchField");
                        objTempNode = p_objUserPrefXML.CreateElement(formNameWithViewId);
                        objParentNode.AppendChild(objTempNode);
                    }

                    if (p_objUserPrefXML.SelectSingleNode("//UserPrefSearchField").SelectSingleNode(formNameWithViewId).HasChildNodes)
                    {
                        objTempNode = (XmlElement)p_objUserPrefXML.SelectNodes(formNameWithViewIdNode + "/SearchField").Cast<XmlNode>().FirstOrDefault(n =>
                        n.Attributes["Name"].InnerText.Equals(field.Name) && n.Attributes["Table"].InnerText.Equals(field.Table));
                        if (objTempNode == null)
                        {
                            this.AddSearchElement(p_objUserPrefXML, field, formNameWithViewIdNode);
                        }
                    }
                    else
                    {
                        this.AddSearchElement(p_objUserPrefXML, field, formNameWithViewIdNode);
                    }
                }
                else
                {
                    if (objTempNode != null)
                    {
                        this.RemoveSearchField(p_objUserPrefXML, field, formNameWithViewId, formNameWithViewIdNode);
                    }
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(p_objException.Message);
            }
        }

        /// <summary>
        /// It will remove element from prefered XML.
        /// </summary>
        /// <param name="p_objUserPrefXML">Prefered XML.</param>
        /// <param name="field">Field.</param>
        /// <param name="formNameWithViewId">FormName.</param>
        /// <param name="formNameWithViewIdNode">Form Node.</param>
        public void RemoveSearchField(XmlDocument p_objUserPrefXML, Field field, string formNameWithViewId, string formNameWithViewIdNode)
        {
            if (p_objUserPrefXML.SelectSingleNode("//UserPrefSearchField").SelectSingleNode(formNameWithViewId).HasChildNodes)
            {
                XmlElement objTempNode = (XmlElement)p_objUserPrefXML.SelectNodes(formNameWithViewIdNode + "/SearchField").Cast<XmlNode>().FirstOrDefault(n =>
                    n.Attributes["Name"].InnerText.Equals(field.Name) && n.Attributes["Table"].InnerText.Equals(field.Table));
                if (objTempNode != null)
                {
                    p_objUserPrefXML.SelectSingleNode("//UserPrefSearchField").SelectSingleNode(formNameWithViewId).RemoveChild(objTempNode);
                }
            }
        }

        /// <summary>
        /// It will Add element from prefered XML.
        /// </summary>
        /// <param name="p_objUserPrefXML">Prefered XML.</param>
        /// <param name="field">Search Field.</param>
        /// <param name="formNameWithViewIdNode">Form Node.</param>
        public void AddSearchElement(XmlDocument p_objUserPrefXML, Field field, string formNameWithViewIdNode)
        {
            XmlElement objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode(formNameWithViewIdNode);
            XmlElement objTempNode = p_objUserPrefXML.CreateElement("SearchField");
            objTempNode.SetAttribute("Table", field.Table);
            objTempNode.SetAttribute("Name", field.Name);
            objParentNode.AppendChild(objTempNode);
        }

        /// <summary>
        /// Method to update user pref xml.
        /// </summary>
        /// <param name="connstring">Connection string.</param>
        /// <param name="userID">User id.</param>
        /// <param name="xml">xml string.</param>
        /// <param name="isNewRecord">Is New Record.</param>
        public void SaveUserPrefXML(string connstring, long userID, string xml, bool isNewRecord)
        {
            string updateSql;
            try
            {
                using DbConnection objConn = DbFactory.GetDbConnection(connstring);
                objConn.Open();
                using DbCommand objCommand = objConn.CreateCommand();
                if (isNewRecord)
                {
                    updateSql = "INSERT INTO USER_PREF_XML(USER_ID,PREF_XML) VALUES(" + userID + ", ~PXML~)";
                }
                else
                {
                    updateSql = "UPDATE USER_PREF_XML SET PREF_XML=~PXML~ WHERE USER_ID=" + userID;
                }

                objCommand.Parameters.Clear();
                DbParameter objParam = objCommand.CreateParameter();
                objParam.Direction = ParameterDirection.Input;
                objParam.Value = xml;
                objParam.ParameterName = "PXML";
                objParam.SourceColumn = "PREF_XML";
                objCommand.Parameters.Add(objParam);
                objCommand.CommandText = updateSql;
                objCommand.ExecuteNonQuery();
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(p_objException.Message);
            }
        }

        /// <summary>
        /// Insert node in User Pref Xml.
        /// </summary>
        /// <param name="p_objUserPrefXML"> User Pref Xml.</param>
        /// <param name="formName"> FormName.</param>
        /// <param name="objSearchrun">Search view object.</param>
        public void SetDefaultUserPrefXML(XmlDocument p_objUserPrefXML, string formName, SearchRun objSearchrun)
        {
            int viewId = objSearchrun.ViewId;
            int searchCatId;
            string useFullEntitySearch = objSearchrun.UseFullEntitySearch;
            try
            {
                searchCatId = !string.IsNullOrEmpty(formName) ? this.GetCatID(formName) : objSearchrun.CatId;

                XmlElement objElem = (XmlElement)p_objUserPrefXML.SelectSingleNode("//SearchDefault");
                if (objElem != null)
                {
                    objElem.SetAttribute("Cat_" + searchCatId, viewId.ToString());
                }
                else
                {
                    objElem = p_objUserPrefXML.CreateElement("SearchDefault");
                    objElem.SetAttribute("Cat_" + searchCatId, viewId.ToString());
                    p_objUserPrefXML.FirstChild.AppendChild(objElem);
                }

                if ((!string.IsNullOrEmpty(useFullEntitySearch)) && useFullEntitySearch == "1")
                {
                    useFullEntitySearch = string.Compare(useFullEntitySearch, "true") == 0 ? "-1" : "0";
                    objElem = (XmlElement)p_objUserPrefXML.SelectSingleNode("//UseFullEntitySearch");
                    if (objElem != null)
                    {
                        objElem.SetAttribute("value", useFullEntitySearch);
                    }
                    else
                    {
                        objElem = p_objUserPrefXML.CreateElement("UseFullEntitySearch");
                        objElem.SetAttribute("value", useFullEntitySearch);
                        p_objUserPrefXML.FirstChild.AppendChild(objElem);
                    }
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(p_objException.Message);
            }
        }

        private static bool GetIgnoreField(string tableRestrict, string fieldname, string fieldtype, bool ignoreFields, string sFieldTable)
        {
            if (tableRestrict != string.Empty && (tableRestrict.ToLower() == "adjusters" || tableRestrict.ToLower() == "claim_admin_tpa" || tableRestrict.ToLower() == "wc_def_claim_admin" || tableRestrict.ToLower() == "insurers" || tableRestrict.ToLower() == "default_parent" || tableRestrict.ToLower() == "tax_entity") && ((fieldname.ToUpper().Equals("ENTITY_TABLE_ID") && fieldtype.Equals("9")) || (sFieldTable.ToUpper().Equals("ENTITY_X_CATEGORY") && fieldname.Equals("CODE_ID") && fieldtype.Equals("3"))))
            {
                ignoreFields = true;
            }

            return ignoreFields;
        }

        /// <summary>
        /// GetFiedTypeString.
        /// </summary>
        /// <param name="field">Field.</param>
        /// <returns>Type.</returns>
        private static string GetFieldTypeStringForSupp(Field field)
        {
            switch (Convert.ToInt32(field.FieldType))
            {
                case 0: //// Text
                case 10:
                case 12:
                case 13:
                case 18:
                case 19:
                case 42:
                    return "text";
                case 1:
                    return "numeric";
                case 2:
                    return "currency";
                case 3:
                    return "date";
                case 4:
                    return "time";
                case 5:
                    return "freecode";
                case 6:
                    return "codelookuptext";
                case 8:
                    return "orghlookuptext";
                case 9:
                    return "codelookuptext";
                case 11:
                    return "textml";
                case 14:
                    return "codelookupmultitext";
                case 15:
                    return "codelookupmultitext";
                case 16:
                    return "entitylist";
                case 21:
                    return "attachedrecord";
                case 22:
                    if (field.MultiSelect != "-1")
                    {
                        return "userlookuptext";
                    }
                    else
                    {
                        return "userlookupmultitext";
                    }

                case 31:
                    return "checkbox";
            }

            return string.Empty;
        }

        private string GetRestrictedTable(ref string formname)
        {
            string tableRestrict;
            if (formname.ToLower().Equals("entity") || formname.ToLower().Equals("orghierarchy") || string.IsNullOrEmpty(formname))
            {
                tableRestrict = string.Empty;
            }
            else
            {
                tableRestrict = formname;
                if (tableRestrict.ToLower() == "adjusters" || tableRestrict.ToLower() == "claim_admin_tpa" || tableRestrict.ToLower() == "wc_def_claim_admin" || tableRestrict.ToLower() == "insurers" || tableRestrict.ToLower() == "default_parent" || tableRestrict.ToLower() == "tax_entity")
                {
                    formname = "entity";
                }
            }

            return tableRestrict;
        }

        /// <summary>
        /// Get Category id from search view name.
        /// </summary>
        /// <param name="viewId">search view id.</param>
        /// <returns>category id.</returns>
        private int GetCategoryIdFromSearchView(int viewId)
        {
            int iCatId = 0;
            string sSQL = "SELECT CAT_ID FROM SEARCH_VIEW WHERE VIEW_ID = ~viewiD~ ";
            Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
                { "viewiD", viewId },
            };

            using (DbReader objReader = DbFactory.ExecuteReader(this.userLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams))
            {
                if (objReader.Read())
                {
                    iCatId = objReader.GetInt32("CAT_ID");
                }
            }

            return iCatId;
        }

        /// <summary>
        /// Is Dynamic search .
        /// </summary>
        /// <param name="viewId">search view id.</param>
        /// <returns>category id.</returns>
        private bool IsDynamicSearchView(int viewId)
        {
            bool isDynamicSearch = false;
            string sSQL = "SELECT DYNAMIC_SEARCH FROM SEARCH_VIEW WHERE VIEW_ID = ~viewiD~ ";
            Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
                { "viewiD", viewId },
            };

            using (DbReader objReader = DbFactory.ExecuteReader(this.userLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams))
            {
                if (objReader.Read())
                {
                    isDynamicSearch = objReader.GetBoolean("DYNAMIC_SEARCH");
                }
            }

            return isDynamicSearch;
        }

        private List<Field> GetCompleteSearchFields(int iCatId, string formname, string tableRestrict)
        {
            List<Field> searchFields = new List<Field>();
            string sSQL = this.GetQueryForCompleteSearchDictionary(iCatId, out Dictionary<string, object> dictParams).ToString();
            using (DbReader objRdr = DbFactory.ExecuteReader(this.userLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams))
            {
                this.GetFields(objRdr, formname, iCatId, ref searchFields, tableRestrict);
            }

            return searchFields;
        }

        private Link GenerateLink(string method, string rel, string routeName, object routeValue = null, JsonSchema schema = null, string title = "", string queryString = "")
        {
            var route = this.linkGenerator.GetUriByRouteValues(this.httpContextAccessor.HttpContext, routeName, routeValue);
            var href = CommonFunctions.FormatHref(route, this.configuration, this.httpContextAccessor.HttpContext.Request.IsHttps) + queryString;
            Link link = new Link
            {
                Href = href,
                Method = method,
                Rel = rel,
                Title = title,
            };
            if (schema != null)
            {
                var requiredFields = schema.ActualProperties.Where(x => x.Value.IsRequired).Select(x => char.ToLowerInvariant(x.Key[0]) + x.Key.Substring(1));
                link.Schema = new { properties = schema.ActualProperties, required = requiredFields };
            }

            return link;
        }

        private void GetFields(DbReader objRdr, string formname, int iCatId, ref List<Field> searchFields, string tableRestrict)
        {
            List<string> multCurrFields = new List<string>() { "CLAIM_CURRENCY_AMOUNT", "PMT_CURRENCY_AMOUNT", "PMT_CURRENCY_INVOICE_AMOUNT", "PMT_CURRENCY_AUTO_DISCOUNT", "CLAIM_CURRENCY_INVOICE_AMOUNT", "CLAIM_CURRENCY_AUTO_DISCOUNT" };
            string sCatName;
            string fieldname;
            string sFieldTable;
            string fieldType;
            while (objRdr.Read())
            {
                fieldType = objRdr.GetInt32("FIELD_TYPE").ToString();
                sCatName = objRdr.GetString("DISPLAY_CAT").ToString();
                fieldname = objRdr.GetString("FIELD_NAME").ToString();
                sFieldTable = objRdr.GetString("FIELD_TABLE").ToString();
                if (!this.IgnoreFields(multCurrFields, sCatName, fieldname, sFieldTable, iCatId, tableRestrict, fieldType))
                {
                    this.SetFields(objRdr, fieldType, formname, iCatId, searchFields);
                }
            }
        }

        private bool IgnoreFields(List<string> multCurrFields, string sCatName, string fieldname, string sFieldTable, int iCatId, string tableRestrict, string fieldtype)
        {
            bool ignoreFields = false;
            int useMultiCurrency = this.SysSettingsGlobal.UseMultiCurrency;
            if ((sCatName == "Liability Info") || (useMultiCurrency == 0 && (multCurrFields.IndexOf(fieldname) >= 0)))
            {
                ignoreFields = true;
            }

            if (this.SysSettingsGlobal != null && !this.SysSettingsGlobal.UseEntityRole && sFieldTable == "ENTITY_X_CATEGORY")
            {
                ignoreFields = true;
            }

            if (iCatId == 7 && fieldname == "IS_FIRST_FINAL")
            {
                ignoreFields = true;
            }

            if (fieldname.ToUpper() == "ENTITY_APPROVAL_STATUS" && !this.SysSettingsGlobal.UseEntityApproval)
            {
                ignoreFields = true;
            }

            if ((string.Compare(sFieldTable, "entity_x_addresses", true) == 0 || string.Compare(sFieldTable, "address", true) == 0) && !this.SysSettingsGlobal.UseMultipleAddresses)
            {
                switch (iCatId)
                {
                    case 3:
                    case 4:
                    case 8:
                    case 9:
                    case 10:
                    case 27:
                        ignoreFields = true;
                        break;
                }
            }

            ignoreFields = GetIgnoreField(tableRestrict, fieldname, fieldtype, ignoreFields, sFieldTable);

            return ignoreFields;
        }

        /// <summary>
        /// SetFields.
        /// </summary>
        /// <param name="objRdr">objRdr.</param>
        /// <param name="fieldType">fieldType.</param>
        /// <param name="formname">formname.</param>
        /// <param name="iCatId">iCatId.</param>
        /// <param name="searchFields">searchFields.</param>
        private void SetFields(DbReader objRdr, string fieldType, string formname, int iCatId, List<Field> searchFields)
        {
            string userPrompt;
            string sSQL;
            string sTableName = string.Empty;
            string sCategoryname;
            string sDisplayname;
            string sFielddesc;
            string p_Description;
            if (fieldType != "8")
            {
                if (!string.IsNullOrEmpty(objRdr.GetString("TABLE_NAME").ToString()))
                {
                    sTableName = objRdr.GetString("TABLE_NAME").ToString();
                }

                sCategoryname = objRdr.GetString("CAT_NAME").ToString();
                sDisplayname = objRdr.GetString("DISPLAY_CAT").ToString();
                sFielddesc = objRdr.GetString("FIELD_DESC").ToString();
                p_Description = this.GetFieldDescription(sTableName, sCategoryname, sDisplayname, sFielddesc);
                Field field = new Field
                {
                    FieldId = objRdr.GetInt32("FIELD_ID").ToString(),
                    SeqNum = objRdr.GetInt32("SEQ_NUM"),
                    FieldType = objRdr.GetInt32("FIELD_TYPE").ToString(),
                    Name = objRdr.GetString("FIELD_NAME").ToString(),
                    Table = objRdr.GetString("FIELD_TABLE").ToString(),
                    IsSupp = false,
                    Text = objRdr.GetString("FIELD_DESC").ToString(),
                    CodeTable = objRdr.GetString("FIELD_NAME").ToString() == "STATE_ID" ? "STATES" : objRdr.GetString("CODE_TABLE").ToString(),
                    Operation = "=",
                    FieldLink = RMCryptography.EncryptString(formname.ToUpper() + "|" + objRdr.GetString("FIELD_TABLE").ToString().ToUpper() + "|" + objRdr.GetString("FIELD_NAME").ToString().ToUpper()),
                    FieldDescription = p_Description,
                    CodeValues = new List<CodeValue>(),
                    CodeIDValues = new List<CodeIdValues>(),
                    SearchInputArray = new List<SearchInputValues>(),
                    Required = Conversion.ConvertObjToBool(objRdr.GetInt32("IS_REQUIRED"), this.userLogin.ClientId),
                    MultiSelect = (objRdr.GetInt32("QUERY_FIELD_TYPE") == 14).ToString(),
                };
                field.CodeValues.Add(new CodeValue { CodeId = string.Empty, ShortCode = string.Empty });
                field.CodeIDValues.Add(new CodeIdValues { CodeId = string.Empty });
                field.Type = this.GetFiedTypeString(field);
                searchFields.Add(field);
            }
            else
            {
                sSQL = this.GetQueryForSupplimentFields(objRdr.GetString("FIELD_TABLE"), iCatId, out Dictionary<string, object> dictParams).ToString();
                using (DbReader objRdrSupp = DbFactory.ExecuteReader(this.userLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams))
                {
                    while (objRdrSupp.Read())
                    {
                        if (!string.IsNullOrEmpty(objRdrSupp.GetString("TABLE_NAME").ToString()))
                        {
                            sTableName = objRdrSupp.GetString("TABLE_NAME").ToString();
                        }

                        sCategoryname = objRdrSupp.GetString("CAT_NAME").ToString();
                        sDisplayname = objRdrSupp.GetString("DISPLAY_CAT").ToString();
                        userPrompt = objRdrSupp.GetString("USER_PROMPT");
                        userPrompt = userPrompt.Replace("_", " ");

                        p_Description = this.GetFieldDescription(sTableName, sCategoryname, sDisplayname, userPrompt);

                        Field field = new Field
                        {
                            FieldId = objRdr.GetInt32("FIELD_ID").ToString(),
                            FieldType = objRdrSupp.GetInt32("FIELD_TYPE").ToString(),
                            Text = userPrompt,
                            Name = objRdrSupp.GetString("SYS_FIELD_NAME"),
                            IsSupp = true,
                            Table = objRdrSupp.GetString("SUPP_TABLE_NAME").ToString(),
                            CodeTable = objRdrSupp.GetInt32("CODE_FILE_ID").ToString(),
                            Operation = "=",
                            FieldLink = RMCryptography.EncryptString(formname.ToUpper() + "|" + objRdrSupp.GetString("SUPP_TABLE_NAME").ToString().ToUpper() + "|" + objRdrSupp.GetString("SYS_FIELD_NAME").ToUpper()),
                            FieldDescription = p_Description,
                            CodeValues = new List<CodeValue>(),
                            SearchInputArray = new List<SearchInputValues>(),
                            Required = Conversion.ConvertObjToBool(objRdr.GetInt32("IS_REQUIRED"), this.userLogin.ClientId),
                        };
                        field.CodeValues.Add(new CodeValue { CodeId = string.Empty, ShortCode = string.Empty });
                        field.Type = this.GetFiedTypeString(field);
                        searchFields.Add(field);
                    }
                }
            }
        }

        /// <summary>
        /// GetFiedTypeString.
        /// </summary>
        /// <param name="field">Field.</param>
        /// <returns>Type.</returns>
        private string GetFiedTypeString(Field field)
        {
            switch (Convert.ToInt32(field.FieldType))
            {
                case 1: ////Text
                    if (field.Name == "TAX_ID")
                    {
                        return "ssn";
                    }
                    else
                    {
                        return "text";
                    }

                case 2: ////Currency
                    return "currency";

                case 3: ////Code
                    return field.MultiSelect == "True" ? "codelookupmultitext" : "codelookuptext";

                case 4: ////Org. Hierarchy
                    return "orghlookuptext";

                case 5: ////Flag
                    return "checkbox";

                case 6: ////State
                    return "codelookuptext";

                case 7: ////Date
                    return "date";

                case 9: ////Glossary
                    return "tablelist";

                case 10: ////Free Text (memo)
                    return "textml";

                case 11: ////Number
                    return "numeric";

                case 14:
                    return "codelookupmultitext";

                case 15: ////multistate
                    return "codelookupmultitext";

                case 18: ////Float
                    return "double";

                case 21: ////attached record
                    return "attachedrecord";

                case 35: ////time
                    return "time";

                case 31: ////check Box
                    return "checkbox";
            }

            return string.Empty;
        }

        /// <summary>
        /// GetFieldDescription.
        /// </summary>
        /// <param name="tableName">tableName.</param>
        /// <param name="catname">catname.</param>
        /// <param name="displayname">displayname.</param>
        /// <param name="fielddesc">fielddesc.</param>
        /// <returns>FieldDescription.</returns>
        private string GetFieldDescription(string tableName, string catname, string displayname, string fielddesc)
        {
            StringBuilder sb = new StringBuilder();
            if (!string.IsNullOrEmpty(tableName))
            {
                sb.Append(catname + "->" + tableName + "->" + displayname + "->" + fielddesc);
            }
            else
            {
                sb.Append(catname + "->" + displayname + "->" + fielddesc);
            }

            return sb.ToString();
        }

        private void GetSupplFields(DbReader objRdrSupp, string formname, ref List<Field> searchFields)
        {
            string userPrompt;
            string sTableName = string.Empty;
            string sCategoryname;
            string sDisplayname;
            string p_Description;

            while (objRdrSupp.Read())
            {
                userPrompt = objRdrSupp.GetString("USER_PROMPT");
                userPrompt = userPrompt.Replace("_", " ");

                if (!string.IsNullOrEmpty(objRdrSupp.GetString("TABLE_NAME").ToString()))
                {
                    sTableName = objRdrSupp.GetString("TABLE_NAME").ToString();
                }

                sCategoryname = objRdrSupp.GetString("CAT_NAME").ToString();
                sDisplayname = objRdrSupp.GetString("DISPLAY_CAT").ToString();
                p_Description = this.GetFieldDescription(sTableName, sCategoryname, sDisplayname, userPrompt);
                Field field = new Field
                {
                    FieldId = objRdrSupp.GetInt32("FIELD_ID").ToString(),
                    SeqNum = objRdrSupp.GetInt32("SEQ_NUM"),
                    FieldType = objRdrSupp.GetInt32("FIELD_TYPE").ToString(),
                    Text = userPrompt,
                    Name = objRdrSupp.GetString("SYS_FIELD_NAME"),
                    IsSupp = true,
                    Table = objRdrSupp.GetString("SUPP_TABLE_NAME").ToString(),
                    CodeTable = objRdrSupp.GetInt32("CODE_FILE_ID").ToString(),
                    Operation = "=",
                    FieldLink = RMCryptography.EncryptString(formname.ToUpper() + "|" + objRdrSupp.GetString("SUPP_TABLE_NAME").ToString().ToUpper() + "|" + objRdrSupp.GetString("SYS_FIELD_NAME").ToString().ToUpper()),
                    FieldDescription = p_Description,
                    CodeValues = new List<CodeValue>(),
                    CodeIDValues = new List<CodeIdValues>(),
                    SearchInputArray = new List<SearchInputValues>(),
                    Required = Conversion.ConvertObjToBool(objRdrSupp.GetInt32("IS_REQUIRED"), this.userLogin.ClientId),
                };
                field.CodeValues.Add(new CodeValue { CodeId = string.Empty, ShortCode = string.Empty });
                field.CodeIDValues.Add(new CodeIdValues { CodeId = string.Empty });
                field.Type = GetFieldTypeStringForSupp(field);
                searchFields.Add(field);
            }
        }

        private List<Link> SearchFormViewLinks(string searchformname, int searchviewId, ref List<HrefLink> itemHref)
        {
            List<Link> links = new List<Link>();
            Link oLink = this.GenerateLink("GET", "FETCH", "searchformviewdefinition", new { formname = searchformname, viewId = searchviewId }, null, "Get search view definition");
            links.Add(oLink);
            itemHref.Add(new HrefLink { Href = oLink.Href });
            return links;
        }

        private StringBuilder GetQueryForSearchViewDef(int viewId, int searchFieldItemType, int iCatId, out Dictionary<string, object> dictParams)
        {
            dictParams = new Dictionary<string, object>();
            StringBuilder query = new StringBuilder();
            query.Append("SELECT DISTINCT SEARCH_DICTIONARY.FIELD_ID,SEARCH_VIEW_DEF.SEQ_NUM,SEARCH_VIEW_DEF.VIEW_ID,");
            query.Append(" SEARCH_DICTIONARY.FIELD_DESC,SEARCH_DICTIONARY.FIELD_NAME,SEARCH_DICTIONARY.FIELD_TABLE,SEARCH_DICTIONARY.FIELD_TYPE,");
            query.Append(" SEARCH_DICTIONARY.OPT_MASK, SEARCH_DICTIONARY.CODE_TABLE,SEARCH_VIEW_DEF.ITEM_TYPE,SEARCH_VIEW_DEF.QUERY_FIELD_TYPE AS QUERY_FIELD_TYPE,");
            query.Append(" SEARCH_DICTIONARY.DISPLAY_CAT, SEARCH_VIEW_DEF.IS_REQUIRED AS IS_REQUIRED ,SEARCH_CAT.CAT_NAME, GLOSSARY_TEXT.TABLE_NAME , DISPLAY_CAT,FIELD_DESC FROM SEARCH_VIEW_DEF");
            query.Append(" INNER JOIN  SEARCH_DICTIONARY on  SEARCH_DICTIONARY.FIELD_ID =SEARCH_VIEW_DEF.FIELD_ID  ");
            query.Append(" INNER JOIN SEARCH_VIEW_PERM on SEARCH_VIEW_DEF.VIEW_ID = SEARCH_VIEW_PERM.VIEW_ID  ");
            query.Append(" LEFT OUTER JOIN GLOSSARY on GLOSSARY.SYSTEM_TABLE_NAME = SEARCH_DICTIONARY.FIELD_TABLE ");
            query.Append(" LEFT OUTER JOIN GLOSSARY_TEXT on GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID ");
            query.Append(" LEFT OUTER JOIN SEARCH_CAT on SEARCH_DICTIONARY.CAT_ID = SEARCH_CAT.CAT_ID ");
            query.AppendFormat(" WHERE SEARCH_VIEW_DEF.VIEW_ID = {0}", "~ViewID~");
            query.AppendFormat(" AND SEARCH_VIEW_DEF.ITEM_TYPE = {0}", "~ItemType~");
            query.AppendFormat(" AND SEARCH_DICTIONARY.CAT_ID = {0}", "~CatId~");
            query.Append(" AND SUPP_FIELD_FLAG = 0 AND SEARCH_DICTIONARY.FIELD_TYPE <> 8");
            query.AppendFormat(" AND (SEARCH_VIEW_PERM.USER_ID = {0} OR SEARCH_VIEW_PERM.GROUP_ID = {1} OR (SEARCH_VIEW_PERM.USER_ID = 0 AND SEARCH_VIEW_PERM.GROUP_ID = 0))", "~UserID~", "~GroupID~");
            query.Append(" ORDER BY SEQ_NUM ");
            dictParams.Add("ViewID", viewId.ToString());
            dictParams.Add("ItemType", searchFieldItemType.ToString());
            dictParams.Add("CatId", iCatId);
            dictParams.Add("UserID", this.userLogin.UserId.ToString());
            dictParams.Add("GroupID", this.userLogin.GroupId.ToString());
            return query;
        }

        private StringBuilder GetQueryForSearchViewDefSupplemental(int viewId, int searchFieldItemType, int iCatId, out Dictionary<string, object> dictParams)
        {
            dictParams = new Dictionary<string, object>();
            StringBuilder query = new StringBuilder();

            query.Append("SELECT DISTINCT SUPP_DICTIONARY.FIELD_ID,SEARCH_VIEW_DEF.SEQ_NUM,SEARCH_VIEW_DEF.VIEW_ID,");
            query.Append(" SUPP_DICTIONARY.USER_PROMPT,SUPP_DICTIONARY.SUPP_TABLE_NAME,SUPP_DICTIONARY.SYS_FIELD_NAME,SUPP_DICTIONARY.FIELD_TYPE,");
            query.Append(" SUPP_DICTIONARY.IS_PATTERNED,SUPP_DICTIONARY.PATTERN,SUPP_DICTIONARY.CODE_FILE_ID,SEARCH_VIEW_DEF.ITEM_TYPE,");
            query.Append(" SUPP_DICTIONARY.MULTISELECT ,SEARCH_VIEW_DEF.IS_REQUIRED  AS IS_REQUIRED,SEARCH_DICTIONARY.DISPLAY_CAT,SEARCH_CAT.CAT_NAME, GLOSSARY_TEXT.TABLE_NAME , DISPLAY_CAT,FIELD_DESC FROM SEARCH_VIEW_DEF ");
            query.Append(" INNER JOIN SUPP_DICTIONARY on SEARCH_VIEW_DEF.FIELD_ID = SUPP_DICTIONARY.FIELD_ID");
            query.Append(" INNER JOIN SEARCH_VIEW_PERM on SEARCH_VIEW_DEF.VIEW_ID = SEARCH_VIEW_PERM.VIEW_ID");
            query.Append(" INNER JOIN SEARCH_DICTIONARY on SUPP_DICTIONARY.SUPP_TABLE_NAME = SEARCH_DICTIONARY.FIELD_TABLE");
            query.Append(" LEFT OUTER JOIN GLOSSARY on GLOSSARY.SYSTEM_TABLE_NAME = SEARCH_DICTIONARY.FIELD_TABLE");
            query.Append(" LEFT OUTER JOIN GLOSSARY_TEXT on GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID");
            query.Append(" LEFT OUTER JOIN SEARCH_CAT on SEARCH_DICTIONARY.CAT_ID = SEARCH_CAT.CAT_ID");
            query.AppendFormat(" WHERE SEARCH_VIEW_DEF.VIEW_ID = {0}", "~ViewID~");
            query.AppendFormat(" AND SEARCH_VIEW_DEF.ITEM_TYPE = {0}", "~ItemType~");
            query.AppendFormat(" AND SEARCH_DICTIONARY.CAT_ID = {0}", "~CatId~");
            query.Append(" AND SUPP_FIELD_FLAG <> 0");
            query.Append(" AND SUPP_DICTIONARY.DELETE_FLAG <> -1");
            query.AppendFormat(" AND (SEARCH_VIEW_PERM.USER_ID = {0} OR SEARCH_VIEW_PERM.GROUP_ID = {1} OR (SEARCH_VIEW_PERM.USER_ID = 0 AND SEARCH_VIEW_PERM.GROUP_ID = 0))", "~UserID~", "~GroupID~");
            query.Append(" ORDER BY SEARCH_VIEW_DEF.SEQ_NUM ");

            dictParams.Add("ViewID", viewId.ToString());
            dictParams.Add("ItemType", searchFieldItemType.ToString());
            dictParams.Add("CatId", iCatId);
            dictParams.Add("UserID", this.userLogin.UserId.ToString());
            dictParams.Add("GroupID", this.userLogin.GroupId.ToString());
            return query;
        }

        /// <summary>
        /// Get search view name from view id.
        /// </summary>
        /// <param name="viewId">search view id.</param>
        private string GetSearchViewName(int viewId)
        {
            string searchViewName = string.Empty;
            string sSQL = "SELECT VIEW_NAME FROM SEARCH_VIEW WHERE VIEW_ID = ~viewiD~ ";
            Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
                { "viewiD", viewId },
            };

            using (DbReader objReader = DbFactory.ExecuteReader(this.userLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams))
            {
                if (objReader.Read())
                {
                    searchViewName = objReader.GetString("VIEW_NAME").ToString();
                }
            }

            return searchViewName;
        }

        /// <summary>
        /// Check whether the Field exist in the User Pref Xml which means it has been removed.
        /// </summary>
        /// <param name="userPrefXmlRemovedSearchFields">User Pref Xml Removed Search Field.</param>
        /// <param name="searchFields"> searchFieldList.</param>
        /// <returns>Filtered Field from User.</returns>
        private List<Field> FilterTheSearchFieldListUsingUserPrefXml(XmlNodeList userPrefXmlRemovedSearchFields, List<Field> searchFields)
        {
            if (userPrefXmlRemovedSearchFields != null && userPrefXmlRemovedSearchFields.Count > 0)
            {
                List<Field> filteredSearchField = searchFields
                       .Where(x => !userPrefXmlRemovedSearchFields.Cast<XmlNode>().Any(n =>
                     n.Attributes["Name"].InnerText.Equals(x.Name) && n.Attributes["Table"].InnerText.Equals(x.Table))).ToList();
                return filteredSearchField;
            }
            else
            {
                return searchFields;
            }
        }

        /// <summary>
        /// Gets the cat identifier.
        /// </summary>
        /// <param name="p_sSearchCat">The search cat.</param>
        /// <returns>Cat ID.</returns>
        private int GetCatID(string p_sSearchCat)
        {
            int searchCatId = 0;
            switch (p_sSearchCat.ToLower())
            {
                case "claimgc":
                case "claimwc":
                case "claimva":
                case "claimdi":
                case "claimlc":
                case "claimhc":
                case "claim":
                    searchCatId = 1;
                    break;
                case "event":
                    searchCatId = 2;
                    break;
                case "piemployee":
                case "employee":
                    searchCatId = 3;
                    break;
                case "entity":
                case "people":
                case "entitymaint":
                    searchCatId = 4;
                    break;
                case "vehicle":
                    searchCatId = 5;
                    break;
                case "policy":
                    searchCatId = 6;
                    break;
                case "policybillinglookup":
                case "policyenh":
                    searchCatId = 21;
                    break;
                case "payment":
                    searchCatId = 7;
                    break;
                case "pipatient":
                case "patient":
                    searchCatId = 8;
                    break;
                case "piphysician":
                case "physician":
                    searchCatId = 9;
                    break;
                case "pimedstaff":
                case "medstaff":
                case "staff":
                    searchCatId = 10;
                    break;
                case "at":
                    searchCatId = 20;
                    break;
                case "dp":
                case "displan":
                    searchCatId = 11;
                    break;
                case "leaveplan":
                    searchCatId = 23;
                    break;
                case "propertyunit":
                    searchCatId = 12;
                    break;
                case "diary":
                    searchCatId = 13;
                    break;
                case "catastrophe":
                    searchCatId = 24;
                    break;
                case "driver":
                    searchCatId = 25;
                    break;
                case "address":
                    searchCatId = 26;
                    break;

                // asrivasta238: RMA-60162 start
                case "orghierarchy":
                    searchCatId = 27;
                    break;

                // asrivasta238: RMA-60162 end
                default:
                    searchCatId = 4;
                    break;
            }

            return searchCatId;
        }
    }
}