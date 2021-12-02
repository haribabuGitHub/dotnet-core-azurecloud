// <copyright file="NcciStateHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Reflection;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Ganss.XSS;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.Common;
    using Utilities.Application.Models.NcciStates;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// NcciStateHelper.
    /// </summary>
    public static class NcciStateHelper
    {
        /// <summary>
        /// GetQueryString.
        /// </summary>
        /// <param name="request">request.</param>
        /// <param name="key">key.</param>
        /// <returns>queryStrings.</returns>
        internal static string GetQueryString(HttpRequest request, string key)
        {
            HtmlSanitizer objHtmlSanitizer = new HtmlSanitizer();
            var queryStrings = request.Query;
            if (queryStrings == null)
            {
                return string.Empty;
            }

            var match = queryStrings.FirstOrDefault(kv => string.Compare(kv.Key, key, true) == 0);
            if (string.IsNullOrEmpty(match.Value))
            {
                return string.Empty;
            }

            return objHtmlSanitizer.Sanitize(match.Value);
        }

        /// <summary>
        /// GetQueryStrings.
        /// </summary>
        /// <param name="request">request.</param>
        /// <param name="includeHtmlFragment">includeHtmlFragment.</param>
        /// <returns>Query.</returns>
        internal static Dictionary<string, string> GetQueryStrings(HttpRequest request, bool includeHtmlFragment = false)
        {
            HtmlSanitizer objHtmlSanitizer = new HtmlSanitizer();
            return request.Query.Keys.ToDictionary(k => k, v => includeHtmlFragment ? request.Query[v].ToString() : objHtmlSanitizer.Sanitize(request.Query[v].ToString()), StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// SortingExpression.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <returns>SortingExpression string.</returns>
        internal static string SortingExpression(NcciStateRequestParam requestParams)
        {
            string sortColumn = requestParams.Sort;
            if (requestParams.Sort.StartsWith('-'))
            {
                sortColumn = requestParams.Sort[1..];
                requestParams.SortOrder = "DESC";
            }
            else
            {
                requestParams.SortOrder = "ASC";
            }

            requestParams.SortColumn = sortColumn.ToLower() switch
            {
                "primarycodedesc" => "code_desc",
                "secondarycodedesc" => "state_name",
                "effectivedate" => "effective_date",
                "expirationdate" => "expiration_date",
                _ => string.Empty,
            };
            if ((!string.IsNullOrWhiteSpace(requestParams.SortOrder)) && (!string.Equals(requestParams.SortOrder, "none")))
            {
                return requestParams.SortColumn + " " + requestParams.SortOrder.ToUpper();
            }

            string sortExpression = requestParams.SortColumn;
            return sortExpression;
        }

        /// <summary>
        /// CreateResponse.
        /// </summary>
        /// <param name="totalCount">totalCount.</param>
        /// <param name="start">start.</param>
        /// <param name="pageSize">pageSize.</param>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="httpcontextaccessor">httpcontextaccessor.</param>
        /// <param name="configuration">configuration.</param>
        /// <returns>NavigationLinks.</returns>
        internal static NavigationLinks CreateResponse(int totalCount, int start, int pageSize, Dictionary<string, string> requestParams, IHttpContextAccessor httpcontextaccessor, IConfiguration configuration)
        {
            var total = totalCount;
            NavigationLinks links;
            if (total > 0)
            {
                links = GetNavigationLinks(requestParams, start, pageSize, httpcontextaccessor, total, configuration);
            }
            else
            {
                links = NoNavigationPage(requestParams, httpcontextaccessor, configuration, start, pageSize);
            }

            return links;
        }

        /// <summary>
        /// GetNavigationLinks.
        /// </summary>
        /// <param name="requestParams">requestParams,.</param>
        /// <param name="start">start.</param>
        /// <param name="pageSize">pageSize.</param>
        /// <param name="httpcontextaccessor">httpcontextaccessor.</param>
        /// <param name="total">total.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="hrefs">hrefs.</param>
        /// <returns>NavigationItems.</returns>
        internal static NavigationItems GetNavigationLinks(Dictionary<string, string> requestParams, int start, int pageSize, IHttpContextAccessor httpcontextaccessor, int total, IConfiguration configuration, List<HrefLink> hrefs = null)
        {
            var linkBuilder = new PageLinkBuilder(requestParams, start, pageSize, httpcontextaccessor, total, configuration);

            NavigationItems navigationLinks = new NavigationItems
            {
                First = new First() { Href = linkBuilder.FirstPage },
                Last = new Last() { Href = linkBuilder.LastPage },
                Next = new Next() { Href = linkBuilder.NextPage },
                Prev = new Prev() { Href = linkBuilder.PreviousPage },
                Self = new Self() { Href = linkBuilder.Self },
                Item = hrefs,
            };
            return navigationLinks;
        }

        /// <summary>
        /// No Navigation Page.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="httpcontextaccessor">httpcontextaccessor.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="start">start.</param>
        /// <param name="pageSize">pageSize.</param>
        /// <returns>NavigationItems.</returns>
        internal static NavigationItems NoNavigationPage(Dictionary<string, string> requestParams, IHttpContextAccessor httpcontextaccessor, IConfiguration configuration, int start, int pageSize = 0)
        {
            PageLinkBuilder paging = new PageLinkBuilder();
            var request = httpcontextaccessor.HttpContext;
            bool isHttps = request.Request.IsHttps;
            var scheme = CommonFunctions.GetServerRequestScheme(configuration, isHttps);
            string baseRequestUrl = string.Concat(scheme, "://", request.Request.Host.ToUriComponent(), request.Request.PathBase.ToUriComponent(), request.Request.Path.ToUriComponent());
            string self = requestParams.Count == 0 ? baseRequestUrl : string.Concat(baseRequestUrl, paging.PagingFromQueryString(requestParams, start, pageSize));
            NavigationItems navigationLinks = new NavigationItems
            {
                First = new First() { Href = string.Empty },
                Last = new Last() { Href = string.Empty },
                Next = new Next() { Href = string.Empty },
                Prev = new Prev() { Href = string.Empty },
                Self = new Self() { Href = self },
            };
            return navigationLinks;
        }

        /// <summary>
        /// Dictionary To Object.
        /// </summary>
        /// <typeparam name="T">Generic Type.</typeparam>
        /// <param name="dict">dict.</param>
        /// <returns>Object.</returns>
        internal static T DictionaryToObject<T>(IDictionary<string, string> dict)
            where T : new()
        {
            var t = new T();
            PropertyInfo[] properties = t.GetType().GetProperties();

            foreach (PropertyInfo property in properties)
            {
                if (!dict.Any(x => x.Key.Equals(property.Name, StringComparison.InvariantCultureIgnoreCase)))
                {
                    continue;
                }

                KeyValuePair<string, string> item = dict.First(x => x.Key.Equals(property.Name, StringComparison.InvariantCultureIgnoreCase));
                Type tPropertyType = t.GetType().GetProperty(property.Name).PropertyType;
                Type newT = Nullable.GetUnderlyingType(tPropertyType) ?? tPropertyType;
                object newA = Convert.ChangeType(WebUtility.HtmlDecode(item.Value), newT);
                t.GetType().GetProperty(property.Name).SetValue(t, newA, null);
            }

            return t;
        }

        /// <summary>
        /// Get Lookup Filter.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionstring">connectionstring.</param>
        /// <returns>string filterExpression.</returns>
        internal static string GetLookupFilter(Dictionary<string, string> requestParams, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionstring)
        {
            string filterString = "primaryCodeDesc,secondaryCodeDesc,effectiveDate,effectiveDate";
            List<string> filterColumns;
            filterColumns = filterString.Split(",").ToList();
            int count = 0;
            string filterExpression = string.Empty;
            foreach (var filterPair in filterColumns)
            {
                ProcessFilter(requestParams, userLogin, configJson, connectionstring, ref count, ref filterExpression, filterPair);
            }

            return filterExpression;
        }

        /// <summary>
        /// RelationshipTypes.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionstring">connectionstring.</param>
        /// <param name="request">request.</param>
        /// <param name="ncciStateManagersAdaptor">ncciStateManagersAdaptor.</param>
        /// <returns>object of MappingLists.</returns>
        internal static MappingLists RelationshipTypes(UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring, HttpRequest request, INcciStateManagersAdaptor ncciStateManagersAdaptor)
        {
            Dictionary<string, string> requestParams = UtilitiesHelper.GetQueryStrings(request);
            NcciStateRequestParam ncciStateRequestParam = UtilitiesHelper.DictionaryToObject<NcciStateRequestParam>(requestParams);
            string sortExpression = string.Empty;
            int pageSize = 0;

            if (!string.IsNullOrEmpty(userLogin.objRiskmasterDatabase.ConnectionString))
            {
                SysSettings sysSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionstring);
                pageSize = Conversion.ConvertObjToInt(sysSettings.CodeUserLimit, userLogin.ClientId);
            }

            if (!string.IsNullOrEmpty(GetQueryString(request, "_num")))
            {
                pageSize = Convert.ToInt32(GetQueryString(request, "_num"));
            }

            int start;
            if (GetQueryString(request, "_start") == string.Empty)
            {
                start = (GetQueryString(request, "_start") != string.Empty ? Convert.ToInt32(GetQueryString(request, "_start")) : 0) + 1;
            }
            else
            {
                if (pageSize == 1)
                {
                    int startPage = Convert.ToInt32(GetQueryString(request, "_start"));
                    start = startPage - 1;
                }
                else
                {
                    start = Convert.ToInt32(GetQueryString(request, "_start")) / pageSize == 0 ? 1 : (Convert.ToInt32(GetQueryString(request, "_start")) / pageSize) + 1;
                }
            }

            if (!string.IsNullOrEmpty(GetQueryString(request, "_sort")))
            {
                string sortColumn = GetQueryString(request, "_sort");
                ncciStateRequestParam.Sort = sortColumn;
                sortExpression = SortingExpression(ncciStateRequestParam);
            }

            string lookupSearchFilter = GetLookupFilter(requestParams, userLogin, configKeys, connectionstring);

            PagingOptions objPagingOptions = new PagingOptions
            {
                PageNumber = start,
                PageSize = pageSize,
                SortExpression = sortExpression,
                LookupSearchFilter = lookupSearchFilter,
            };
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            XElement xmlTemplate = InputXmlForNcciRelationship("CODE_REL_TYPE", "NCCTOST", "SUBRELTYPE", "NCCTOST");
            MappingLists relTypeList = ncciStateManagersAdaptor.GetRelationshipType(xmlTemplate, ref businessAdaptorErrors, userLogin, configKeys, connectionstring, requestParams, objPagingOptions);

            return relTypeList;
        }

        /// <summary>
        /// Get NCCI State Mappings.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionstring">connectionstring.</param>
        /// <param name="httpContextAccessor">httpContextAccessor.</param>
        /// <param name="request">request.</param>
        /// <param name="ncciStateManagersAdaptor">ncciStateManagersAdaptor.</param>
        /// <returns>object of CodeRelationship.</returns>
        internal static HalResponse<CodeRelationship> GetNCCIStateMappings(UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring, IHttpContextAccessor httpContextAccessor, HttpRequest request, INcciStateManagersAdaptor ncciStateManagersAdaptor)
        {
            HalResponse<CodeRelationship> objLookupCodeList = new HalResponse<CodeRelationship>();
            Dictionary<string, string> requestParams = UtilitiesHelper.GetQueryStrings(request);
            NcciStateRequestParam ncciStateRequestParam = UtilitiesHelper.DictionaryToObject<NcciStateRequestParam>(requestParams);
            string sortExpression = string.Empty;

            int pageSize = 0;

            if (!string.IsNullOrEmpty(userLogin.objRiskmasterDatabase.ConnectionString))
            {
                SysSettings sysSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionstring);
                pageSize = Conversion.ConvertObjToInt(sysSettings.CodeUserLimit, userLogin.ClientId);
            }

            if (!string.IsNullOrEmpty(GetQueryString(request, "_num")))
            {
                pageSize = Convert.ToInt32(GetQueryString(request, "_num"));
            }

            int start;
            if (GetQueryString(request, "_start") == string.Empty)
            {
                start = (GetQueryString(request, "_start") != string.Empty ? Convert.ToInt32(GetQueryString(request, "_start")) : 0) + 1;
            }
            else
            {
                if (pageSize == 1)
                {
                    int startPage = Convert.ToInt32(GetQueryString(request, "_start"));
                    start = startPage - 1;
                }
                else
                {
                    start = Convert.ToInt32(GetQueryString(request, "_start")) / pageSize == 0 ? 1 : (Convert.ToInt32(GetQueryString(request, "_start")) / pageSize) + 1;
                }
            }

            if (!string.IsNullOrEmpty(GetQueryString(request, "_sort")))
            {
                string sortColumn = GetQueryString(request, "_sort");
                ncciStateRequestParam.Sort = sortColumn;
                sortExpression = SortingExpression(ncciStateRequestParam);
            }

            PagingOptions objPagingOptions = new PagingOptions
            {
                PageNumber = start,
                PageSize = pageSize,
                SortExpression = sortExpression,
                LookupSearchFilter = GetLookupFilter(requestParams, userLogin, configKeys, connectionstring),
            };

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            XElement xmlTemplate = InputXmlForNcci(ncciStateRequestParam.RelationTypeId, ncciStateRequestParam.RelationTypeCode);
            CodeRelationship codeRelationshipList = ncciStateManagersAdaptor.GetCodeRelationship(xmlTemplate, ref businessAdaptorErrors, userLogin, configKeys, connectionstring, objPagingOptions);

            if (codeRelationshipList != null)
            {
                start--;
                objLookupCodeList.Links = NcciStateHelper.CreateResponse(Conversion.ConvertObjToInt(codeRelationshipList.TotalCount, userLogin.ClientId), start, pageSize, requestParams, httpContextAccessor, configKeys);
                objLookupCodeList.Embedded = codeRelationshipList;
            }

            return objLookupCodeList;
        }

        /// <summary>
        /// Initializes static members of the <see cref="NcciStateHelper"/> class.
        /// Delete NcciMapping.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionstring">connectionstring.</param>
        /// <param name="ncciStateManagersAdaptor">ncciStateManagersAdaptor.</param>
        /// <param name="rowId">rowId.</param>
        /// <returns>true/false.</returns>
        internal static bool DeleteNcciMapping(UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring, INcciStateManagersAdaptor ncciStateManagersAdaptor, int rowId)
        {
            bool success;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateforDelete(rowId);
            success = ncciStateManagersAdaptor.DeleteCodeRelationship(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, userLogin, configKeys, connectionstring);
            return success;
        }

        /// <summary>
        /// Save the WorkLoss.
        /// </summary>
        /// <param name="userLogin">The userLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionstring">The connectionstring.</param>
        /// <param name="ncciStateManagersAdaptor">The ncciStateManagersAdaptor.</param>
        /// <param name="objCodeRelationshipModel">The objCodeRelationshipModel.</param>
        /// <param name="request">The request.</param>
        /// <returns>Add CodeRelationship.</returns>
        internal static CodeRelationshipModel AddCodeRelationship(UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring, INcciStateManagersAdaptor ncciStateManagersAdaptor, CodeRelationshipModel objCodeRelationshipModel, HttpRequest request)
        {
            CodeRelationshipModel ncciAddCodeRelationship = new CodeRelationshipModel();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            Dictionary<string, string> requestParams = UtilitiesHelper.GetQueryStrings(request);
            NcciStateRequestParam ncciStateRequestParam = UtilitiesHelper.DictionaryToObject<NcciStateRequestParam>(requestParams);
            objCodeRelationshipModel.RowId = 0;
            XmlDocument xmlTemplate = GetMessageTemplateforSave(objCodeRelationshipModel, ncciStateRequestParam.RelationTypeId, false);

            ncciStateManagersAdaptor.Save(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, userLogin, configKeys, connectionstring);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return ncciAddCodeRelationship;
        }

        /// <summary>
        /// Save the WorkLoss.
        /// </summary>
        /// <param name="userLogin">The userLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionstring">The connectionstring.</param>
        /// <param name="ncciStateManagersAdaptor">The ncciStateManagersAdaptor.</param>
        /// <param name="objCodeRelationshipModel">The objCodeRelationshipModel.</param>
        /// <returns>Update CodeRelationship.</returns>
        internal static CodeRelationshipModel UpdateCodeRelationship(UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring, INcciStateManagersAdaptor ncciStateManagersAdaptor, CodeRelationshipModel objCodeRelationshipModel)
        {
            CodeRelationshipModel ncciAddCodeRelationship = new CodeRelationshipModel();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(userLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateforSave(objCodeRelationshipModel, objCodeRelationshipModel.RelationshipTypeId.ToString(), true);

            ncciStateManagersAdaptor.Update(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, userLogin, configKeys, connectionstring);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return ncciAddCodeRelationship;
        }

        /// <summary>
        /// Get message template for save.
        /// </summary>
        /// <param name="objCodeRelationshipModel">The objCodeRelationshipModel.</param>
        /// <param name="relationshipTypeId">The relation type id.</param>
        /// <param name="isEdit">Edit identifier.</param>
        /// <returns>Message Template for save.</returns>
        internal static XmlDocument GetMessageTemplateforSave(CodeRelationshipModel objCodeRelationshipModel, string relationshipTypeId, bool isEdit)
        {
            if (isEdit)
            {
                objCodeRelationshipModel.PrimaryCode = objCodeRelationshipModel.PrimaryCodeId.ToString();
                objCodeRelationshipModel.SecondaryCode = objCodeRelationshipModel.SecondaryCodeId.ToString();
                objCodeRelationshipModel.SecondaryToPrimary = false;
            }
            else
            {
                if (objCodeRelationshipModel.PrimaryCodeIds != null)
                {
                    objCodeRelationshipModel.PrimaryCode = string.Join(",", objCodeRelationshipModel.PrimaryCodeIds.Select(c => c.Id).ToList());
                    objCodeRelationshipModel.SecondaryCode = objCodeRelationshipModel.SecondaryCodeId.ToString();
                    objCodeRelationshipModel.SecondaryToPrimary = true;
                }
                else
                {
                    objCodeRelationshipModel.SecondaryCode = objCodeRelationshipModel.AllState ? "0" : string.Join(",", objCodeRelationshipModel.SecondaryCodeIds.Select(c => c.Id).ToList());
                    objCodeRelationshipModel.PrimaryCode = objCodeRelationshipModel.PrimaryCodeId.ToString();
                    objCodeRelationshipModel.SecondaryToPrimary = false;
                }
            }

            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<form name='CodeRelationshipModel' title='Ncci'>");
            sXml = sXml.Append("<group name='CodeRelationshipModel' title='Ncci'>");
            sXml = sXml.Append("<displaycolumn>");
            sXml = sXml.Append("<control name='RowId'>" + objCodeRelationshipModel.RowId.ToString() + " </control>");
            sXml = sXml.Append("<control name='RelationshipTypeId'>" + relationshipTypeId + " </control>");
            sXml.Append("<control name = 'PrimaryCodeId' codeid ='" + objCodeRelationshipModel.PrimaryCode + @"' type = 'code' ></control>");
            sXml.Append("<control name = 'SecondaryCodeId' codeid ='" + objCodeRelationshipModel.SecondaryCode + @"' type = 'code' ></control>");
            sXml = sXml.Append("<control name='SecondaryToPrimary'>" + objCodeRelationshipModel.SecondaryToPrimary.ToString() + "</control>");
            sXml = sXml.Append("<control name='AllStateFlag'>" + objCodeRelationshipModel.AllState.ToString() + "</control>");
            sXml = sXml.Append("<control name='EffectiveDate'>" + objCodeRelationshipModel.EffectiveDate + " </control>");
            sXml = sXml.Append("<control name='ExpirationDate'>" + objCodeRelationshipModel.ExpirationDate + " </control>");
            sXml = sXml.Append("</displaycolumn>");
            sXml = sXml.Append("</group></form>");

            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// InputXmlForOshaReportQueue.
        /// </summary>
        /// <param name="relationTypeId">relationType Id.</param>
        /// <param name="relationTypeCode">relationType Code.</param>
        /// <returns>InputDoc For OSHA Report.</returns>
        internal static XElement InputXmlForNcci(string relationTypeId, string relationTypeCode)
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml = sXml.Append("<Document><NcciList>");
            sXml = sXml.Append("<RelationTypeId>" + relationTypeId.Trim() + " </RelationTypeId>");
            sXml = sXml.Append("<RelationTypeCode>" + relationTypeCode.Trim() + " </RelationTypeCode>");
            sXml = sXml.Append("</NcciList></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// InputXmlForNcciRelationship.
        /// </summary>
        /// <param name="relationType">relation Type.</param>
        /// <param name="relationTypeShortCode">relationType ShortCode.</param>
        /// <param name="relationSubType">relationSub Type.</param>
        /// <param name="relationSubTypeShortCode">relationSubType ShortCode.</param>
        /// <returns>InputDoc For NcciRelationship.</returns>
        internal static XElement InputXmlForNcciRelationship(string relationType, string relationTypeShortCode, string relationSubType, string relationSubTypeShortCode)
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml = sXml.Append("<Document><NcciRelationShip>");
            sXml = sXml.Append("<RelationShipType>" + relationType.Trim() + " </RelationShipType>");
            sXml = sXml.Append("<RelationShipTypeShortCode>" + relationTypeShortCode.Trim() + " </RelationShipTypeShortCode>");
            sXml = sXml.Append("<RelationShipSubType>" + relationSubType.Trim() + " </RelationShipSubType>");
            sXml = sXml.Append("<RelationShipSubTypeShortCode>" + relationSubTypeShortCode.Trim() + " </RelationShipSubTypeShortCode>");
            sXml = sXml.Append("</NcciRelationShip></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Get message template for delete.
        /// </summary>
        /// <param name="rowId">The rowId.</param>
        /// <returns>Message Template.</returns>
        internal static XmlDocument GetMessageTemplateforDelete(int rowId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<NcciList>");
            sXml = sXml.Append("<RowId>");
            sXml = sXml.Append(rowId.ToString());
            sXml = sXml.Append("</RowId>");
            sXml = sXml.Append("</NcciList>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// ProcessFilter.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionstring">connectionstring.</param>
        /// <param name="count">count.</param>
        /// <param name="filterExpression">filterExpression.</param>
        /// <param name="filterPair">filterPair.</param>
        private static void ProcessFilter(Dictionary<string, string> requestParams, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionstring, ref int count, ref string filterExpression, string filterPair)
        {
            if (requestParams.Any(x => x.Key.ToLower() == filterPair.ToLower()))
            {
                string key = requestParams.FirstOrDefault(x => x.Key.ToLower() == filterPair.ToLower()).Key;
                string value = requestParams.FirstOrDefault(x => x.Key.ToLower() == filterPair.ToLower()).Value;
                if (count > 0 && !string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                {
                    filterExpression = filterExpression.ToUpper() + " AND ";
                }

                if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                {
                    switch (key.ToLower())
                    {
                        case "primarycodedesc":
                            key = "code_desc";
                            break;
                        case "secondarycodedesc":
                            key = "state_name";
                            break;
                        case "effectivedate":
                            key = "effective_date";
                            break;
                        case "expirationdate":
                            key = "expiration_date";
                            break;
                    }

                    if (key.Equals("effective_date", StringComparison.InvariantCultureIgnoreCase) || key.Equals("expiration_date", StringComparison.InvariantCultureIgnoreCase))
                    {
                        filterExpression = string.Format("{0} {1} LIKE '%{2}%'", filterExpression.ToUpper(), key.ToUpper(), Conversion.GetUIDate(value.ToUpper(), userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, configJson, connectionstring).ToString().ToUpper());
                    }
                    else
                    {
                        filterExpression = string.Format("{0} {1} LIKE '%{2}%'", filterExpression.ToUpper(), key.ToUpper(), value.ToUpper());
                    }
                }

                count++;
            }
        }
    }
}