using Claims.Application;
using Claims.Db;
using Claims.Models;
using Claims.Security;
using Claims.Settings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Claims.API
{
    public class CommonLinkService
    {
        /// <summary>
        /// The user login
        /// </summary>
        private readonly UserLogin userLogin;

        /// <summary>
        /// The child screen document
        /// </summary>
        private readonly XDocument childScreenDoc;

        /// <summary>
        /// The client identifier
        /// </summary>
        private readonly int clientId;

        /// <summary>
        /// The request data
        /// </summary>
        private readonly IUrlHelper url;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommonLinkService"/> class.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="clientId">The client identifier.</param>
        public CommonLinkService(UserLogin userLogin)
        {
            this.userLogin = userLogin;
            clientId = userLogin.ClientId;
            string langCodeString = userLogin.objUser.NlsCode.ToString();
            if (childScreenDoc == null)
            {
                string str = Convert.ToString(DbFactory.ExecuteScalar(this.userLogin.ConnectionStrings.ViewDataSource, $"SELECT UX_CHILDSCREEN_XML FROM MDI_MENU WHERE LANGUAGE_CODE={langCodeString}"));
                if (string.IsNullOrEmpty(str))
                {
                    str = Convert.ToString(DbFactory.ExecuteScalar(this.userLogin.ConnectionStrings.ViewDataSource, "SELECT UX_CHILDSCREEN_XML FROM MDI_MENU WHERE LANGUAGE_CODE=1033"));
                }

                childScreenDoc = XDocument.Parse(str);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CommonLinkService"/> class.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="isHalData">Is HAL data.</param>
        /// <param name="routeData">The route data</param>
        /// <param name="url">URL helper object</param>
        /// <param name="clientId">The client identifier.</param>
        public CommonLinkService(UserLogin userLogin, IUrlHelper url)
            : this(userLogin)
        {
            this.url = url;
        }

        /// <summary>
        /// Determines whether the specified screen name has siblings.
        /// </summary>
        /// <param name="screenName">Name of the screen.</param>
        /// <returns>
        ///   <c>true</c> if the specified screen name has siblings; otherwise, <c>false</c>.
        /// </returns>
        public bool HasSiblings(string screenName)
        {
            bool hasSibling = default;
            if (screenName.StartsWith("admintracking|"))
            {
                screenName = "admintracking";
            }

            if (screenName.StartsWith("entitymaint"))
            {
                screenName = "entity";
            }

            if (screenName.StartsWith("bankinginfo"))
            {
                screenName = "bankinginformations";
            }

            if (childScreenDoc.Root.Element(screenName) is not null)
            {
                XElement element = childScreenDoc.Root.Element(screenName);
                if (element is not null)
                {
                    XElement oneToOneElement = element.Element("oneToOne");
                    if (oneToOneElement is not null)
                    {
                        hasSibling = oneToOneElement.Value.Equals("no", StringComparison.InvariantCultureIgnoreCase);
                    }
                }
            }

            return hasSibling;
        }

        /// <summary>
        /// Gets the associated links.
        /// </summary>
        /// <param name="parentScreenName">Name of the parent screen.</param>
        /// <param name="absolutePath">The absolute path.</param>
        /// <param name="killChildNodes">The kill child nodes.</param>
        /// <returns>
        /// Associated links.
        /// </returns>
        public void GetAssociatedLinks(string parentScreenName, string absolutePath, List<string> killChildNodes, IDictionary<string, LinkObject> links)
        {
            if (!links.ContainsKey("self"))
            {
                return;
            }
            parentScreenName = GetUpdatedParentScreenName(parentScreenName);
            if (childScreenDoc.Root.Element(parentScreenName) == null)
            {
                return;
            }

            foreach (XElement child in childScreenDoc.Root.Element(parentScreenName).Element("childscreen")?.Descendants("name"))
            {
                if ((child.Attribute("skipUX") is not null && child.Attribute("skipUX").Value.Equals("true", StringComparison.InvariantCultureIgnoreCase))
                    || child.Attribute("ignore") is not null || (killChildNodes is not null && killChildNodes.Contains(child.Value)))
                {
                    continue;
                }

                if (string.Equals(parentScreenName.ToLower(), "piemployee") || string.Equals(parentScreenName.ToLower(), "claimwc") || string.Equals(parentScreenName.ToLower(), "claimant"))
                {
                    SysSettings sysSettingsObj = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin.Configuration, userLogin.ConnectionStrings);
                    if ((child.Attribute("routeName") != null) && string.Equals(child.Attribute("routeName").Value, "bodyinjuryillness") && !sysSettingsObj.UseMulBodyInjIllMapping)
                    {
                        continue;
                    }
                }
#pragma warning disable S125//To be done later
                //if (string.Equals(parentScreenName.ToLower(), "claimantmmsea"))
                //{
                //    SysSettings sysSettingsObj = new SysSettings(this.userLogin.objRiskmasterDatabase.ConnectionString, this.clientId, this.userLogin.Configuration, userLogin.ConnectionStrings);
                //    if (!sysSettingsObj.UseFrancoSignor)
                //    {
                //        return null;
                //    }

                //    absolutePath = absolutePath.Substring(0, absolutePath.IndexOf("?") > 0 ? absolutePath.IndexOf("?") : absolutePath.Length);
                //}
#pragma warning restore S125//To be done later

                Link link = new Link
                {
                    Rel = child.Attribute("HALTitle")?.Value ?? child.Value
                };
                RouteValueDictionary routeValues = url.ActionContext.RouteData.Values;
                routeValues.Remove("controller");
                routeValues.Remove("action");
                link.Href = url.Link(child.Attribute("actionName").Value, routeValues).Split('?').First();
                links.Add(link.Rel, new LinkObject(link.Href));
                break;
            }
        }

        private static string GetUpdatedParentScreenName(string parentScreenName)
        {
            if (parentScreenName == "orghierarchymaint")
            {
                parentScreenName = "orghierarchyentity";
            }

            if (parentScreenName == "entitymaint")
            {
                parentScreenName = "entity";
            }

            if (parentScreenName.StartsWith("admintracking|"))
            {
                parentScreenName = "admintracking";
            }

            return parentScreenName;
        }
    }
}