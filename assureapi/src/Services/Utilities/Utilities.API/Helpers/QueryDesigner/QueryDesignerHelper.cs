// <copyright file="QueryDesignerHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Utilities.API.Helpers.QueryDesigner
{
    using System.Xml;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.QueryDesigner;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// QueryDesignerHelper.
    /// </summary>
    public static class QueryDesignerHelper
    {
        /// <summary>
        /// Get the QuerySearch List.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="queryDesignerAdaptor">The queryDesignerAdaptor.</param>
        /// <param name="pageId">The PageId.</param>
        /// <returns>The QuerySearch List.</returns>
        internal static QuerySearchListResponse GetQuerySearchList(UserLogin objUserLogin, IQueryDesignerAdaptor queryDesignerAdaptor, string pageId)
        {
            QuerySearchListResponse querySearchListResponse = new QuerySearchListResponse();

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = SearchTemplateHelper.LoadSearchTemplate(pageId, objUserLogin.objUser.NlsCode.ToString());
            queryDesignerAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                querySearchListResponse = SearchTemplateHelper.LoadSearchlistResponse(xmlDocumentOut.OuterXml);
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return querySearchListResponse;
        }

        /// <summary>
        /// Get the QuerySearch List for List view.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="queryDesignerAdaptor">The queryDesignerAdaptor.</param>
        /// <param name="pageId">The PageId.</param>
        /// <param name="viewId">The Optional ViewId.</param>
        /// <param name="pageSize">Records Per page.</param>
        /// <param name="start">Start.</param>
        /// <param name="viewType">List View/Card View.</param>
        /// <returns>The QuerySearch List.</returns>
        internal static QueryDesignerListViewResponse GetQuerySearchListView(UserLogin objUserLogin, IQueryDesignerAdaptor queryDesignerAdaptor, string pageId, string viewId, int pageSize, int start, string viewType)
        {
            SearchListView querySearchListResponse;
            QueryDesignerListViewResponse queryDesignerListViewResponse = new QueryDesignerListViewResponse();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = SearchTemplateHelper.LoadSearchTemplate(pageId, objUserLogin.objUser.NlsCode.ToString(), pageSize, start, viewType, viewId);
            queryDesignerAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            XmlNode outxml = xmlDocumentOut.SelectSingleNode("//SearchView");
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                querySearchListResponse = outxml.OuterXml.DeserializeXML<SearchListView>();
                queryDesignerListViewResponse.Embedded = querySearchListResponse.SearchCategory;
            }

            return queryDesignerListViewResponse;
        }

        /// <summary>
        /// Delete the Search.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="queryDesignerAdaptor">The queryDesignerAdaptor.</param>
        /// <param name="viewId">The viewId.</param>
        /// <returns>true if deleted.</returns>
        internal static bool DeleteSearch(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IQueryDesignerAdaptor queryDesignerAdaptor, string viewId)
        {
            bool success;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            success = queryDesignerAdaptor.Delete(ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, viewId);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return success;
        }
    }
}
