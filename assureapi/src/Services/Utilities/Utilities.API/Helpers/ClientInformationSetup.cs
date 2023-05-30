// <copyright file="ClientInformationSetup.cs" company="PlaceholderCompany">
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
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.UtilitiesAdaptor;

    /// <summary>
    /// Client Information Setup.
    /// </summary>
    public class ClientInformationSetup : IClientInformationSetup
    {
        /// <summary>
        /// Get MMSEAMedicare List.
        /// </summary>
        /// <param name="oUserLogin">The object user login.</param>
        /// <param name="configJson">The configuration keys.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>object of CmmseaModel list.</returns>
        public List<CmmseaModel> GetMMSEAMedicareList(UserLogin oUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            ClientInformation objClntInfo = new ClientInformation(oUserLogin, configJson, connectionStringKeys);
            return objClntInfo.GetMMSEAMedicareList();
        }

        /// <summary>
        /// Delete MMSEAMedicare Row.
        /// </summary>
        /// <param name="rowId">row id.</param>
        /// <param name="oUserLogin">The object user login.</param>
        /// <param name="configJson">The configuration keys.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>true/false.</returns>
        public bool DeleteMMSEAMedicareRow(int rowId, UserLogin oUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            ClientInformation objClntInfo = new ClientInformation(oUserLogin, configJson, connectionStringKeys);
            return objClntInfo.DeleteMMSEAMedicareRow(rowId);
        }

        /// <summary>
        /// Save MMSEAMedicare List.
        /// </summary>
        /// <param name="objMmsea">objMmsea.</param>
        /// <param name="oUserLogin">The object user login.</param>
        /// <param name="configJson">The configuration keys.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>true/false.</returns>
        public bool CreateMMSEAMedicareList(CmmseaModel objMmsea, UserLogin oUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            this.CheckClientRRE(objMmsea, oUserLogin, configJson, connectionStringKeys);
            ClientInformation objClntInfo = new ClientInformation(oUserLogin, configJson, connectionStringKeys);
            return objClntInfo.CreateMMSEAMedicareList(objMmsea);
        }

        /// <summary>
        /// Check RRE for All Lob.
        /// </summary>
        /// <param name="objMmsea">objMmsea.</param>
        /// <param name="oUserLogin">The object user login.</param>
        /// <param name="configJson">The configuration keys.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        public void CheckClientRRE(CmmseaModel objMmsea, UserLogin oUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            List<CmmseaModel> lstMMSEAMedicare = this.GetMMSEAMedicareList(oUserLogin, configJson, connectionStringKeys);
            if (lstMMSEAMedicare.Any(x => x.LineOfBusCodeValue == "All") || (objMmsea.LineOfBusCodeValue == "All" && lstMMSEAMedicare.Count() >= 1))
            {
                objMmsea = null;
                throw new RMAppException(Globalization.GetString("ErrorLOBAlreadyUsed", oUserLogin.ClientId, oUserLogin.objUser.NlsCode.ToString()));
            }
        }

        /// <summary>
        /// Save MMSEAMedicare List.
        /// </summary>
        /// <param name="objMmsea">objMmsea.</param>
        /// <param name="oUserLogin">The object user login.</param>
        /// <param name="configJson">The configuration keys.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>true/false.</returns>
        public bool SaveMMSEAMedicareList(CmmseaModel objMmsea, UserLogin oUserLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            ClientInformation objClntInfo = new ClientInformation(oUserLogin, configJson, connectionStringKeys);
            return objClntInfo.SaveMMSEAMedicareList(objMmsea);
        }

        /// <summary>
        /// Load Data.
        /// </summary>
        /// <param name="objUserLogin">The object user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="clientInformation">The client information model.</param>
        /// <param name="authToken">The authorization Token.</param>
        /// <param name="connectionStrings">The connectionStrings.</param>
        /// <returns> object of ClientInformationModel model class.</returns>
        internal ClientInformationModel LoadData(UserLogin objUserLogin, IConfiguration configKeys, ClientInformationModel clientInformation, string authToken, ConnectionStrings connectionStrings)
        {
            try
            {
                using (LocalCache objCache = new LocalCache(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, configKeys, connectionStrings))
                {
                    UtilitiesHelper objUtilitiesHelper = new UtilitiesHelper();
                    objUtilitiesHelper.SetCodeInfo(clientInformation.DistributionMedia, objCache);
                }

                JObject resoureItem = this.GetPageResource(555, objUserLogin, configKeys, authToken);
                var resourceData = resoureItem["_embedded"].ToObject<Dictionary<string, object>>().Select(x => x.Value).Where(x => x != null);
                var filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("lobCode")).ToDictionary(x => x.Key, x => x.Value);
                this.BindData(clientInformation, resourceData, ref filteredResoureItem);
            }
            catch (Exception ex)
            {
                ApiMessage objApiMessage = new ApiMessage
                {
                    Message = ex.Message,
                    Type = MessageType.ERROR,
                };
                clientInformation.Errors.Add(objApiMessage);
            }

            return clientInformation;
        }

        private void BindData(ClientInformationModel clientInformation, IEnumerable<object> resourceData, ref Dictionary<string, object> filteredResoureItem)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            dynamic objItem;
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "lobCode_option241":
                        objItem.value = 241;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "lobCode_option242":
                        objItem.value = 242;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "lobCode_option243":
                        objItem.value = 243;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "lobCode_option847":
                        objItem.value = 847;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "lobCode_option1":
                        objItem.value = (int)ConstantId.One;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            clientInformation.LineOfBusinessOptionsList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            filteredResoureItem.Clear();

            filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("lobCode")).ToDictionary(x => x.Key, x => x.Value);
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "lobCode_option241":
                        objItem.value = 241;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "lobCode_option242":
                        objItem.value = 242;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "lobCode_option243":
                        objItem.value = 243;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "lobCode_option847":
                        objItem.value = 847;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            clientInformation.SecondLobOptionsList = lstItem;
        }

        private JObject GetPageResource(int pageId, UserLogin objUserLogin, IConfiguration configKeys, string authToken)
        {
            JObject resoureItem = default;
            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.BaseAddress = new Uri(configKeys.GetValue<string>("ResourceAPIBaseUrl"));
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", authToken.Replace("bearer", string.Empty));
                if (configKeys.GetValue<bool>("CloudDeployed"))
                {
                    httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(objUserLogin.ClientId.ToString()));
                }

                var response = httpClient.GetAsync($"pages/{pageId}/resources?format=all");
                if (response.Result.IsSuccessStatusCode)
                {
                    resoureItem = JsonConvert.DeserializeObject<JObject>(response.Result.Content.ReadAsStringAsync().Result);
                }
            }

            return resoureItem;
        }
    }
}
