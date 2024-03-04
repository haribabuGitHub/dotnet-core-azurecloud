// <copyright file="WebLinksSetupHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// WebLinksSetupHelper.
    /// </summary>
    internal static class WebLinksSetupHelper
    {
        /// <summary>
        /// Get the web links setup.
        /// </summary>
        /// <param name="objUserLogin">User login.</param>
        /// <param name="weblinksetup">interface weblinksetup.</param>
        /// <param name="request">http request.</param>
        /// <param name="httpContextAccessor">http context accessor.</param>
        /// <param name="start">start number.</param>
        /// <param name="pageSize">page size.</param>
        /// <param name="format">format.</param>
        /// <returns>web links setup.</returns>
        internal static WebLinksSetupMapping GetWebLinksSetup(UserLogin objUserLogin, IWebLinksSetup weblinksetup, HttpRequest request, IHttpContextAccessor httpContextAccessor, int start, int pageSize, string format)
        {
            WebLinksSetupMapping objMapping = new ();
            BusinessAdaptorErrors businessAdaptorErrors = new (objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new ();
            XmlDocument xmlTemplate = GetMessageTemplate();
            weblinksetup.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlDocument xmlServiceDoc = new ();
                xmlServiceDoc.LoadXml(xmlDocumentOut.OuterXml);
                List<WebLinksSetup> weblinklist = new ();
                foreach (XmlNode objListHead in xmlServiceDoc.SelectNodes("//WebLink/control"))
                {
                    XmlNode rowid = objListHead.SelectSingleNode("@id");
                    XmlNode urltype = objListHead.SelectSingleNode("./UserList");
                    XmlNode shortname = objListHead.SelectSingleNode("@URLShortName");
                    XmlNode urlstring = objListHead.SelectSingleNode("@URLString");
                    XmlNode supplementlink = objListHead.SelectSingleNode("@UseAsSupplementalLink");

                    WebLinksSetup weblinks = new ()
                    {
                        RowId = Conversion.ConvertStrToInteger(rowid.InnerText),
                        URLType = urltype?.Attributes["URLType"].Value,
                        URLShortName = shortname.InnerText,
                        UseAsSupplementalLink = supplementlink.InnerText,
                        URLString = urlstring.InnerText,
                        UserList = GetUserData(objListHead),
                    };
                    for (int i = 0; i < weblinks.UserList.Count; i++)
                    {
                        weblinks.Users = i == 0 ? weblinks.UserList[i].Name : string.Join(" , ", weblinks.Users, weblinks.UserList[i].Name);
                    }

                    weblinklist.Add(weblinks);
                }

                start--;
                objMapping.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(request), start, pageSize, httpContextAccessor, weblinklist.Count, objUserLogin.Configuration, format);
                start = start == 0 ? 0 : start * pageSize;
                objMapping.Embedded = new () { WebLinksSetup = weblinklist.Skip(start).Take(start + pageSize).ToList() };
            }

            return objMapping;
        }

        /// <summary>
        /// Gets the User Data who can access the links.
        /// </summary>
        /// <param name="xmlnode">XML Node.</param>
        /// <returns>web links setup.</returns>
        internal static List<UserGroup> GetUserData(XmlNode xmlnode)
        {
            XmlNode rowid = xmlnode.SelectSingleNode("@id");
            int id = Conversion.ConvertStrToInteger(rowid.InnerText);
            XmlNode urltype = xmlnode.SelectSingleNode($"//control[@id='{id}']/UserList");
            string urlType = urltype?.Attributes["URLType"].Value;
            List<UserGroup> list = new ();
            if (urlType == "PUBLIC")
            {
                XmlNode label = urltype.SelectSingleNode(".");
                XmlNode value = urltype.SelectSingleNode("@value");
                UserGroup userdetails = new ()
                {
                    Id = Conversion.ConvertStrToInteger(value.InnerText),
                    Name = label.InnerText,
                    Type = "User",
                };
                list.Add(userdetails);
            }

            if (urlType == "PRIVATE" && xmlnode.SelectNodes($"//control[@id='{id}']/UserList/UserListOption") != null)
            {
                foreach (XmlNode objListHead in xmlnode.SelectNodes($"//control[@id='{id}']/UserList/UserListOption"))
                {
                    XmlNode label = objListHead.SelectSingleNode(".");
                    XmlNode value = objListHead.SelectSingleNode("@value");
                    UserGroup userdetails = new ()
                    {
                        Id = Conversion.ConvertStrToInteger(value.InnerText),
                        Name = label.InnerText,
                        Type = "User",
                    };
                    list.Add(userdetails);
                }
            }

            return list;
        }

        /// <summary>
        /// Load dropdown List.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin Object.</param>
        /// <returns>dropdown list.</returns>
        internal static WebLinksDropdownList LoadDropDownLists(UserLogin objUserLogin)
        {
            WebLinksDropdownList listObject = new ();
            List<IDictionary<string, object>> lstItem = new ();
            dynamic objItem;
            JObject jobject = null;
            using (var httpClient = new HttpClient())
            {
                httpClient.BaseAddress = new Uri(objUserLogin.Configuration.GetValue<string>("ResourceAPIBaseUrl"));
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", objUserLogin.AuthToken.Replace("bearer", string.Empty));
                if (objUserLogin.Configuration.GetValue<bool>("CloudDeployed"))
                {
                    httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(objUserLogin.ClientId.ToString()));
                }

                var response = httpClient.GetAsync("pages/390/resources?format=all");
                GetResponseObject(listObject, objUserLogin, ref jobject, response);
            }

            var resourceData = jobject["_embedded"].ToObject<Dictionary<string, object>>().Select(x => x.Value).Where(x => x != null);

            var filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("selectparameter_option")).ToDictionary(x => x.Key, x => x.Value);
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "selectparameter_option1":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectparameter_option2":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectparameter_option3":
                        objItem.value = 3;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectparameter_option4":
                        objItem.value = 4;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectparameter_option5":
                        objItem.value = 5;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectparameter_option6":
                        objItem.value = 6;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectparameter_option7":
                        objItem.value = 7;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectparameter_option8":
                        objItem.value = 8;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectparameter_option9":
                        objItem.value = 9;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectparameter_option10":
                        objItem.value = 10;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectparameter_option11":
                        objItem.value = 11;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectparameter_option12":
                        objItem.value = 12;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectparameter_option13":
                        objItem.value = 13;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectparameter_option14":
                        objItem.value = 14;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectparameter_option15":
                        objItem.value = 15;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectparameter_option16":
                        objItem.value = 16;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectparameter_option17":
                        objItem.value = 17;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectparameter_option18":
                        objItem.value = 18;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectparameter_option19":
                        objItem.value = 19;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectparameter_option20":
                        objItem.value = 20;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            listObject.SelectParameterList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            filteredResoureItem.Clear();

            filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("selectfunction_option")).ToDictionary(x => x.Key, x => x.Value);
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "selectfunction_option1":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectfunction_option2":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectfunction_option3":
                        objItem.value = 3;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectfunction_option4":
                        objItem.value = 4;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectfunction_option5":
                        objItem.value = 5;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectfunction_option6":
                        objItem.value = 6;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectfunction_option7":
                        objItem.value = 7;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectfunction_option8":
                        objItem.value = 8;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectfunction_option9":
                        objItem.value = 9;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectfunction_option10":
                        objItem.value = 10;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectfunction_option11":
                        objItem.value = 11;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectfunction_option12":
                        objItem.value = 12;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectfunction_option13":
                        objItem.value = 13;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectfunction_option14":
                        objItem.value = 14;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectfunction_option15":
                        objItem.value = 15;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            listObject.SelectFunctionList = lstItem;
            filteredResoureItem.Clear();
            lstItem = new List<IDictionary<string, object>>();

            filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("urltype_option")).ToDictionary(x => x.Key, x => x.Value);
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "urltype_option1":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "urltype_option2":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                }
            }

            listObject.UrlTypeList = lstItem;
            filteredResoureItem.Clear();
            return listObject;
        }

        /// <summary>
        /// Creates the web links setup.
        /// </summary>
        /// <param name="objUserLogin">User login.</param>
        /// <param name="weblinksetup">interface weblinksetup.</param>
        /// <param name="weblinks">weblinksetup.</param>
        /// <param name="rowid">row Id.</param>
        /// <returns>web links setup.</returns>
        internal static bool CreateWebLinkSetup(UserLogin objUserLogin, IWebLinksSetup weblinksetup, WebLinksSetup weblinks, int rowid)
        {
            bool result;
            BusinessAdaptorErrors businessAdaptorErrors = new (objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new ();
            XmlDocument xmlTemplate = SaveTemplate(weblinks, rowid);
            result = weblinksetup.Save(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return result;
        }

        /// <summary>
        /// Deletes the web links setup.
        /// </summary>
        /// <param name="objUserLogin">User login.</param>
        /// <param name="weblinksetup">interface weblinksetup.</param>
        /// <param name="rowId">row Id.</param>
        /// <returns>web links setup.</returns>
        internal static bool DeleteWebLinkSetup(UserLogin objUserLogin, IWebLinksSetup weblinksetup, int rowId)
        {
            bool result;
            BusinessAdaptorErrors businessAdaptorErrors = new (objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new ();
            XmlDocument xmlTemplate = DeleteMessageTemplate(rowId);
            result = weblinksetup.Delete(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return result;
        }

        /// <summary>
        /// Gets the weblinksetup xml template.
        /// </summary>
        /// <param name="rowId">row Id.</param>
        /// <returns>XML Template of weblinksetup.</returns>
        internal static XmlDocument GetMessageTemplate()
        {
            XmlDocument xmlNodeDoc = new ();
            StringBuilder sXml = new ();
            sXml.Append("<form><group>");
            sXml.Append("<WebLink/>");
            sXml.Append("<UrlList/>");
            sXml.Append("<AvialUser/>");
            sXml.Append("</group></form>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Saves the weblinksetup xml template.
        /// </summary>
        /// <param name="weblinks">weblinksetup.</param>
        /// <param name="rowId">row Id.</param>
        /// <returns>XML Template of weblinksetup.</returns>
        internal static XmlDocument SaveTemplate(WebLinksSetup weblinks, int rowId)
        {
            XmlDocument xmlNodeDoc = new ();
            StringBuilder sXml = new ();
            sXml.Append("<form><group><WebLink>");
            weblinks.URLType = weblinks.URLType == "1" ? "PUBLIC" : "PRIVATE";
            sXml.Append("<URLType>" + weblinks.URLType + "</URLType>");
            sXml.Append("<rowId>" + rowId + "</rowId>");
            sXml.Append("</WebLink>");
            sXml.Append("<displaycolumn><control>");
            sXml.Append("<URLShortName>" + weblinks.URLShortName + "</URLShortName>");
            sXml.Append("<UseAsSupplementalLink>" + weblinks.UseAsSupplementalLink + "</UseAsSupplementalLink>");
            if (weblinks.URLString != null)
            {
                weblinks.URLString = UrlContainsSpecialCharacter(weblinks.URLString);
            }

            sXml.Append("<URLString>" + weblinks.URLString + "</URLString>");
            sXml.Append("<SelectedUsersID>");
            if (weblinks.UserList != null)
            {
                for (int i = 0; i < weblinks.UserList.Count; i++)
                {
                    sXml.Append(weblinks.UserList[i].Id);
                    sXml.Append(' ');
                }
            }

            sXml.Append("</SelectedUsersID>");
            sXml.Append("</control></displaycolumn></group></form>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Gets the weblinksetup xml template.
        /// </summary>
        /// <param name="rowId">row Id.</param>
        /// <returns>XML Template of weblinksetup.</returns>
        internal static XmlDocument DeleteMessageTemplate(int rowId)
        {
            XmlDocument xmlNodeDoc = new ();
            StringBuilder sXml = new ();
            sXml.Append("<form><group><WebLink>");
            sXml.Append("<rowId>" + rowId + "</rowId>");
            sXml.Append("</WebLink></group></form>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Get Response Object.
        /// </summary>
        /// <param name="listobject">The WorkLoss Object.</param>
        /// <param name="objUserLogin">The Userlogin Object.</param>
        /// <param name="jobject">The Json Object.</param>
        /// <param name="response">The respons of object.</param>
        private static void GetResponseObject(WebLinksDropdownList listobject, UserLogin objUserLogin, ref JObject jobject, System.Threading.Tasks.Task<HttpResponseMessage> response)
        {
            if (response.Result.IsSuccessStatusCode)
            {
                jobject = JsonConvert.DeserializeObject<JObject>(response.Result.Content.ReadAsStringAsync().Result);
            }
            else
            {
                ApiMessage objApiMessage = new ()
                {
                    Message = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("ResourceAPI.Get", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result,
                    Type = MessageType.ERROR,
                };
                listobject.Errors.Add(objApiMessage);
            }
        }

        private static string UrlContainsSpecialCharacter(string urlString)
        {
            if (urlString.Contains('='))
            {
                urlString = urlString.Replace("=", "&#61;");
            }

            if (urlString.Contains('&'))
            {
                urlString = urlString.Replace("&", "&#38;");
            }

            if (urlString.Contains('<'))
            {
                urlString = urlString.Replace("<", "&#60;");
            }

            if (urlString.Contains('>'))
            {
                urlString = urlString.Replace(">", "&#62;");
            }

            return urlString;
        }
    }
}