// <copyright file="QueryDesignerHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Utilities.API.Helpers.QueryDesigner
{
    using System.Xml;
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
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="queryDesignerAdaptor">The queryDesignerAdaptor.</param>
        /// <param name="pageId">The PageId.</param>
        /// <returns>The QuerySearch List.</returns>
        internal static QuerySearchListResponse GetQuerySearchList(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IQueryDesignerAdaptor queryDesignerAdaptor, string pageId)
        {
            QuerySearchListResponse querySearchListResponse = new QuerySearchListResponse();

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = SearchTemplateHelper.LoadSearchTemplate(pageId, objUserLogin.objUser.NlsCode.ToString());
            queryDesignerAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);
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
            success = queryDesignerAdaptor.Delete(ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys, viewId);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return success;
        }
    }
}
