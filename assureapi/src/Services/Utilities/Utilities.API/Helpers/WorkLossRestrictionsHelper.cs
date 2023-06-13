// <copyright file="WorkLossRestrictionsHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Security;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Cache;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Utilities.Application.Models;
    using Utilities.Application.Models.Common;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// WorkLossRestrictionsHelper.
    /// </summary>
    public static class WorkLossRestrictionsHelper
    {
        /// <summary>
        /// Get the WorkLoss List.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="workLossRestrictions">The workLossRestrictions.</param>
        /// <param name="authToken">Authentication Token.</param>
        /// <returns>The workLoss List.</returns>
        internal static WorkLossRestrictionsMapping GetWorkLossList(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IWorkLossRestrictions workLossRestrictions, string authToken)
        {
            WorkLossRestrictionsMapping objWorkLossMapping = new WorkLossRestrictionsMapping();

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplate();
            workLossRestrictions.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlDocument xmlServiceDoc = new XmlDocument();
                xmlServiceDoc.LoadXml(xmlDocumentOut.OuterXml);
                List<WorkLossRestrictions> worklosslist = new List<WorkLossRestrictions>();
                Dictionary<string, string> recordList = GetRocordTypeList(objUserLogin, configKeys, authToken);
                foreach (XmlNode objListHead in xmlServiceDoc.SelectNodes("//WorkLossRestrictionList/listrow"))
                {
                    XmlNode rowId = objListHead.SelectSingleNode("./RowId");
                    XmlNode lineOfBusiness = objListHead.SelectSingleNode("./LOBId");
                    XmlNode transactionType = objListHead.SelectSingleNode("./TransTypeCode");
                    XmlNode recordType = objListHead.SelectSingleNode("./RecordType");

                    WorkLossRestrictions listItem = new WorkLossRestrictions()
                    {
                        RowId = Conversion.ConvertStrToInteger(rowId.InnerText),
                        LineofBusiness = lineOfBusiness.InnerText,
                        LineofBusinessId = Conversion.ConvertStrToInteger(lineOfBusiness.Attributes["codeid"].Value),
                        TransactionType = transactionType.InnerText,
                        TransactionTypeId = Conversion.ConvertStrToInteger(transactionType.Attributes["codeid"].Value),
                        RecordType = recordList.TryGetValue(recordType.InnerText, out string value) ? value : string.Empty,
                    };
                    worklosslist.Add(listItem);
                }

                objWorkLossMapping.Embedded = new WorkLossRestrictionsList() { WorklossRestrictionsMappings = worklosslist };
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return objWorkLossMapping;
        }

        /// <summary>
        /// Delete the WorkLoss.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="workLossRestriction">The workLossRestriction.</param>
        /// <param name="viewId">The viewId.</param>
        /// <returns>true if deleted.</returns>
        internal static bool DeleteWorkLoss(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IWorkLossRestriction workLossRestriction, int viewId)
        {
            bool success;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateforDelete(viewId);
            success = workLossRestriction.Delete(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return success;
        }

        /// <summary>
        /// Save the WorkLoss.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="clientId">The ClientId.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="workLossRestriction">The workLossRestriction.</param>
        /// <param name="workLossRestrictions">The workLossRestrictions.</param>
        /// <returns>Save WorkLoss.</returns>
        internal static WorkLossRestrictions SaveWorkLoss(UserLogin objUserLogin, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IWorkLossRestriction workLossRestriction, WorkLossRestrictions workLossRestrictions)
        {
            WorkLossRestrictions workLossListResponse = new WorkLossRestrictions();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(clientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateforSave(workLossRestrictions);

            workLossRestriction.Save(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, clientId, configKeys, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return workLossListResponse;
        }

        /// <summary>
        /// Gets record type list.
        /// </summary>
        /// <param name="objUserLogin">UserLogin.</param>
        /// <param name="configKeys">IConfiguration.</param>
        /// <param name="authToken">Authentication Token.</param>
        /// <returns>Record list.</returns>
        internal static Dictionary<string, string> GetRocordTypeList(UserLogin objUserLogin, IConfiguration configKeys, string authToken)
        {
            Dictionary<string, string> lstItem = new Dictionary<string, string>();
            JObject jobject = null;
            using (var httpClient = new HttpClient())
            {
                httpClient.BaseAddress = new Uri(configKeys.GetValue<string>("ResourceAPIBaseUrl"));
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", authToken.Replace("bearer", string.Empty));
                if (configKeys.GetValue<bool>("CloudDeployed"))
                {
                    httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(objUserLogin.ClientId.ToString()));
                }

                var response = httpClient.GetAsync("pages/295/resources?format=all");
                GetResponseObject(objUserLogin, ref jobject, response);
            }

            var resourceData = jobject["_embedded"].ToObject<Dictionary<string, object>>().Select(x => x.Value).Where(x => x != null);
            var filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("recordtype")).ToDictionary(x => x.Key, x => x.Value);
            foreach (var item in filteredResoureItem)
            {
                switch (item.Key)
                {
                case "recordtype_option1":
                    lstItem.Add("Work Loss", ((JContainer)((JObject)item.Value).First).First.ToString());
                    break;
                case "recordtype_option2":
                    lstItem.Add("Restrictions", ((JContainer)((JObject)item.Value).First).First.ToString());
                    break;
                default:
                    break;
                }
            }

            filteredResoureItem.Clear();
            return lstItem;
        }

        /// <summary>
        /// Load dropdown List.
        /// </summary>
        /// <param name="workLossObject">The SearchWizard Object.</param>
        /// <param name="objUserLogin">The Userlogin Object.</param>
        /// <param name="configKeys">he Configuration Keys.</param>
        /// <param name="authToken">The Authentication Token.</param>
        /// <param name="localCache">Localcache.</param>
        internal static void LoadDropDownLists(WorkLossList workLossObject, UserLogin objUserLogin, IConfiguration configKeys, string authToken, LocalCache localCache)
        {
            workLossObject.RecordTypeList = GetRocordTypeList(objUserLogin, configKeys, authToken).Select(p => new ComboItems { Label = p.Value, Value = p.Key }).ToList();

            Dictionary<string, string> lstItem = new Dictionary<string, string>
            {
                { "243", GetDropdownItemLabel(243, localCache) },
                { "844", GetDropdownItemLabel(844, localCache) },
            };
            workLossObject.LineofBusinessList = lstItem.Select(p => new ComboItems { Label = p.Value, Value = p.Key }).ToList();
        }

        /// <summary>
        /// Get message template.
        /// </summary>
        /// <returns>Message Template.</returns>
        internal static XmlDocument GetMessageTemplate()
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<WorkLossRestrictionList>");
            sXml = sXml.Append("<listhead>");
            sXml = sXml.Append("<LOBId type='code'>Line of Business</LOBId>");
            sXml = sXml.Append("<RecordType>Record Type</RecordType>");
            sXml = sXml.Append("<TransTypeCode type='code'>Transaction Type</TransTypeCode>");
            sXml = sXml.Append("<RowId>RowId</RowId>");
            sXml = sXml.Append("</listhead></WorkLossRestrictionList>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Get message template for delete.
        /// </summary>
        /// <param name="selectedRowId">The SelectedRowid.</param>
        /// <returns>Message Template.</returns>
        internal static XmlDocument GetMessageTemplateforDelete(int selectedRowId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<WorkLossRestrictionList>");
            sXml = sXml.Append("<control name='RowId'>");
            sXml = sXml.Append(selectedRowId.ToString());
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("</WorkLossRestrictionList>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Get message template for save.
        /// </summary>
        /// <param name="workLossRestrictions">The workLossRestrictions.</param>
        /// <returns>Message Template for delete.</returns>
        internal static XmlDocument GetMessageTemplateforSave(WorkLossRestrictions workLossRestrictions)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<form>");
            sXml = sXml.Append("<group>");
            sXml = sXml.Append("<displaycolumn>");
            sXml = sXml.Append("<control type='RadioButtonList' name='LOBId'>");
            sXml = sXml.Append(workLossRestrictions.LineofBusinessId.ToString());
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control type='RadioButtonList' name='RecordType'>");
            sXml = sXml.Append(workLossRestrictions.RecordType);
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control type='code' name='TransTypeCode' codeid='" + workLossRestrictions.TransactionTypeId + @"'>");
            sXml = sXml.Append(SecurityElement.Escape(workLossRestrictions.TransactionType));
            sXml = sXml.Append("</control>");
            sXml = sXml.Append("<control type='id' name='RowId'/>");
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
        /// Get Response Object.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin Object.</param>
        /// <param name="jobject">The Json Object.</param>
        /// <param name="response">The respons of object.</param>
        private static void GetResponseObject(UserLogin objUserLogin, ref JObject jobject, System.Threading.Tasks.Task<HttpResponseMessage> response)
        {
            if (response.Result.IsSuccessStatusCode)
            {
                jobject = JsonConvert.DeserializeObject<JObject>(response.Result.Content.ReadAsStringAsync().Result);
            }
            else
            {
                ApiMessage objApiMessage = new ApiMessage
                {
                    Message = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("ResourceAPI.Get", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result,
                    Type = MessageType.ERROR,
                };
                throw new RMAppException(objApiMessage.Message);
            }
        }

        /// <summary>
        /// Gets Dropdown Item Label.
        /// </summary>
        /// <param name="codeId">Dropdown item.</param>
        /// <param name="localCache">Localcache.</param>
        /// <returns>Dropdown Item Label.</returns>
        private static string GetDropdownItemLabel(int codeId, LocalCache localCache)
        {
            string shortCode = string.Empty;
            string description = string.Empty;
            localCache.GetCodeInfo(codeId, ref shortCode, ref description);
            string label = shortCode + " " + description;
            return label;
        }
    }
}