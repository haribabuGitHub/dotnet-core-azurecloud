// <copyright file="ResourceProvider.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.Xsl;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.ResourceAPI.Models;
    using Claims.ResourceAPI.Resources;
    using Claims.Security;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// ResourceProvider class.
    /// </summary>
    public class ResourceProvider : IResources
    {
        private readonly string contentRootPath;

        private XslCompiledTransform viewXMLConvert = default;

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceProvider"/> class.
        /// </summary>
        /// <param name="webHostEnvironment">The webHostEnvironment.</param>
        public ResourceProvider(IWebHostEnvironment webHostEnvironment)
        {
            this.contentRootPath = webHostEnvironment.ContentRootPath;
        }

        /// <summary>
        /// Gets the view ml convert.
        /// </summary>
        /// <value>
        /// The view ml convert.
        /// </value>
        private XslCompiledTransform XslJsonTransform
        {
            get
            {
                if (this.viewXMLConvert == default(XslCompiledTransform))
                {
                    this.viewXMLConvert = new XslCompiledTransform();
                    this.viewXMLConvert.Load(Path.Combine(this.contentRootPath, Path.Combine("App_Data", "TaskManagerJsonTransformer.xslt")));
                }

                return this.viewXMLConvert;
            }
        }

        /// <summary>
        /// Gets the local resources for page.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connection strings providers.</param>
        /// <param name="pageId">The page identifier.</param>
        /// <param name="pageName">Name of the page.</param>
        /// <param name="userLanguageCode">The user language code.</param>
        /// <returns>Dictionary.</returns>
        public Dictionary<string, object> GetLocalResourcesForPage(string connectionString, int clientId, IConfiguration configuration, ConnectionStrings connectionStringProvider, int pageId, string pageName, string userLanguageCode)
        {
            using (LocalCache localCache = new LocalCache(connectionString, clientId, configuration, connectionStringProvider))
            {
                string sKey = string.Format("local_{0}_{1}_{2}", pageId, clientId, userLanguageCode);
                return localCache.GetLocalResourcesByPage(sKey, pageId, pageName, userLanguageCode);
            }
        }

        /// <summary>
        /// Gets the state of the grid.
        /// </summary>
        /// <param name="gridId">The grid identifier.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>string value.</returns>
        public string GetGridState(string gridId, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            string griState = SqlHelper.GetGridState(gridId, userLogin, configKeys, connectionStringKeys, false);
            return griState;
        }

        /// <summary>
        /// save the state of the grid.
        /// </summary>
        /// <param name="gridId">The grid identifier.</param>
        /// <param name="gridState"> Grid State.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns> Updated Successfully or not.</returns>
        public bool SaveGridState(string gridId, string gridState, UserLogin userLogin)
        {
            SqlHelper.SaveGridState(gridId, gridState, userLogin);
            return true;
        }

        /// <summary>
        /// Gets the state of the grid.
        /// </summary>
        /// <param name="gridId">The grid identifier.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>dynamic value.</returns>
        public object GetGridView(string gridId, ConnectionStrings connectionStringKeys)
        {
            string result = CommonFunctions.GetXmlNetFormViewsExt(gridId, connectionStringKeys.ViewDataSource);
            XmlDocument viewXmlDoc = new XmlDocument();
            viewXmlDoc.LoadXml(result);
            XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
            XsltArgumentList xsltArgs = new XsltArgumentList();
            JsonExtensionObject obj2 = new JsonExtensionObject(document);
            StringWriter sw = new StringWriter();
            xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
            this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
            object returnValue = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));

            return returnValue;
        }

        /// <summary>
        /// Gets the global resources.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        /// <param name="configuration">The configuration instance.</param>
        /// <param name="format">The format.</param>
        /// <param name="start">The start.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="request">The request.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>
        /// the object of GlobalResourcesHalModel class.
        /// </returns>
        public GlobalResources GetGlobalResources(string connectionString, IConfiguration configuration, string format, int start, int pageSize, HttpRequest request, IHttpContextAccessor httpContextAccessor, UserLogin userLogin, ConnectionStrings connectionStringKeys)
        {
            Dictionary<string, object> globalResource;
            ResourceHelper helper = new ResourceHelper();
            GlobalResources globalResourcesHalModel = new GlobalResources();

            using (LocalCache localCache = new LocalCache(connectionString, userLogin.ClientId, configuration, connectionStringKeys))
            {
                string sKey = string.Format("global_{0}_{1}", userLogin.ClientId, userLogin.objUser.NlsCode.ToString());
                globalResource = localCache.GetGlobalResources(sKey, userLogin.objUser.NlsCode);
            }

            switch (format)
            {
                case "all":
                    {
                        globalResourcesHalModel.Embedded.GlobalResources = globalResource;
                        globalResourcesHalModel.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(request), start, globalResource.Count, httpContextAccessor, globalResource.Count, configuration, format);
                    }

                    break;
                default:
                    {
                        start--;
                        HalResources objResources = helper.FormatResourceResonse(globalResource, start, pageSize, request, configuration, httpContextAccessor);
                        globalResourcesHalModel.Embedded.GlobalResources = objResources.Embedded.PageResources;
                        globalResourcesHalModel.Links = objResources.Links;
                    }

                    break;
            }

            return globalResourcesHalModel;
        }

        /// <summary>
        /// Gets the Last Updated Date.
        /// </summary>
        /// <param name="connectionString">connectionString.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="request">The request.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>
        /// the object of LastUpdated class.
        /// </returns>
        public LastUpdated GetLastUpdated(string connectionString, IConfiguration configuration, HttpRequest request, IHttpContextAccessor httpContextAccessor, UserLogin userLogin, ConnectionStrings connectionStringKeys)
        {
            LastUpdated lastUpdatedHalModel = new LastUpdated
            {
                LastUpdatedDate = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(connectionStringKeys.ViewDataSource, "SELECT MAX (DTTM_RCD_LAST_UPD) FROM GLOBAL_RESOURCE")),
            };
            return lastUpdatedHalModel;
        }
    }
}
