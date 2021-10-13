namespace Utilities.API.Helpers.Scripts
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Threading.Tasks;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Utilities.Application.Models.Scripts;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Utilities.Application;
    using NetCore.AutoRegisterDi;

    /// <summary>
    /// Script Model.
    /// </summary>
    [RegisterAsTransient]
    public class ScriptModel : IScriptModel
    {
        /// <summary>
        /// configKeys.
        /// </summary>
        private readonly IConfiguration configKeys;

        private enum ModelHelpType
        {
            Lookup = 1,
            GlobalStroage,
            DB,
            Supplemental,
            General,
            Debug,
            Property,
        }

        /// <summary>
        /// Xdoc.
        /// </summary>
        private XDocument xDoc;

        /// <summary>
        /// Hosting Env.
        /// </summary>
        private readonly IWebHostEnvironment hostingEnv;
        private readonly IHttpContextAccessor httpcontextaccessor;
        private static readonly object LockObject = new object();

        public ScriptModel(IConfiguration configKeys, IWebHostEnvironment env, IHttpContextAccessor httpcontextaccessor)
        {
            this.configKeys = configKeys;
            this.hostingEnv = env;
            this.httpcontextaccessor = httpcontextaccessor;
        }

        public ScriptEditorModelHelpList GetModelHelpList(UserLogin userLogin, string authToken)
        {
            ScriptEditorModelHelpList helpItems = new ScriptEditorModelHelpList();
            helpItems.Embedded = new EditorModelHelpList();
            helpItems.Embedded.Helps = new List<ScriptEditorModel>();
            ////var parentNode = this.ScriptHelperDoc.Descendants("item").ToList();
            ScriptEditorModel helpItem = new ScriptEditorModel
            {
                Name = "db",
                Value = ModelHelpType.DB.ToString(),
                Label = this.GetModelLabel(ModelHelpType.DB),
                IconName = "storage",
                Type = (int)ModelHelpType.DB,
            };

            helpItems.Embedded.Helps.Add(helpItem);

            helpItem = new ScriptEditorModel
            {
                Name = "general",
                Value = ModelHelpType.General.ToString(),
                Label = this.GetModelLabel(ModelHelpType.General),
                IconName = "line_style",
                Type = (int)ModelHelpType.General,
            };

            helpItems.Embedded.Helps.Add(helpItem);

            helpItem = new ScriptEditorModel
            {
                Name = "property",
                Value = ModelHelpType.Property.ToString(),
                Label = this.GetModelLabel(ModelHelpType.Property),
                IconName = "nfc",
                Type = (int)ModelHelpType.Property,
            };

            helpItems.Embedded.Helps.Add(helpItem);

            helpItem = new ScriptEditorModel
            {
                Name = "debug",
                Value = ModelHelpType.Debug.ToString(),
                Label = this.GetModelLabel(ModelHelpType.Debug),
                IconName = "adb",
                Type = (int)ModelHelpType.Debug,
            };

            helpItems.Embedded.Helps.Add(helpItem);

            helpItem = new ScriptEditorModel
            {
                Name = "globalstroage",
                Value = ModelHelpType.GlobalStroage.ToString(),
                Label = this.GetModelLabel(ModelHelpType.GlobalStroage),
                IconName = "dns",
                Type = (int)ModelHelpType.GlobalStroage,
            };

            helpItems.Embedded.Helps.Add(helpItem);
            helpItem = new ScriptEditorModel
            {
                Name = "lookup",
                Value = ModelHelpType.Lookup.ToString(),
                Label = this.GetModelLabel(ModelHelpType.Lookup),
                IconName = "plagiarism",
                Type = (int)ModelHelpType.Lookup,
            };

            helpItems.Embedded.Helps.Add(helpItem);
            helpItem = new ScriptEditorModel
            {
                Name = "supplemental",
                Value = ModelHelpType.Supplemental.ToString(),
                Label = this.GetModelLabel(ModelHelpType.Supplemental),
                IconName = "text_fields",
                Type = (int)ModelHelpType.Supplemental,
            };

            helpItems.Embedded.Helps.Add(helpItem);

            helpItems.Embedded.Helps = helpItems.Embedded.Helps.OrderBy((x) => x.Label).ToList();

            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            helpItems.Links = Utility.GetNavigationLinks(requestParams, 0, helpItems.Embedded.Helps.Count(),
                this.httpcontextaccessor, helpItems.Embedded.Helps.Count(), this.configKeys);
            ////this.LoadResouce(helpItems, userLogin, authToken);
            return helpItems;
        }

        private string GetModelLabel(ModelHelpType modelHelpType)
        {
            string label = string.Empty;

            switch (modelHelpType)
            {
                case ModelHelpType.DB:
                    label = "DataModel Access/Direct DB Data";
                    break;
                case ModelHelpType.General:
                    label = "General Purpose Functions";
                    break;
                case ModelHelpType.GlobalStroage:
                    label = "Global Storage";
                    break;
                case ModelHelpType.Lookup:
                    label = "Code/Entity/Org/State Lookup Functions";
                    break;
                case ModelHelpType.Supplemental:
                    label = "Supplemental Access";
                    break;
                case ModelHelpType.Debug:
                    label = "Log/Advanced Debug";
                    break;
                case ModelHelpType.Property:
                    label = "Model Property";
                    break;
            }

            return label;
        }

        public ScriptEditorModelHelpDetailList GetModelHelp(UserLogin userLogin, string authToken, int type)
        {
            ScriptEditorModelHelpDetailList helpItems = new ScriptEditorModelHelpDetailList();
            helpItems.Embedded = new EditorModelHelpDetailList();
            helpItems.Embedded.Helps = new List<ScriptEditorModelDetail>();
            var parentNode = this.ScriptHelperDoc.Descendants("item").ToList();
            foreach (XElement node in parentNode)
            {
                int nodeType = Conversion.ConvertStrToInteger(node.Element("type").Value);

                if (nodeType == type)
                {
                    ScriptEditorModelDetail helpItem = new ScriptEditorModelDetail
                    {
                        Name = node.Element("name").Value,
                        Type = type,
                        Syntax = node.Element("syntax") != null ? node.Element("syntax").Value : string.Empty,
                        Description = node.Element("description") != null ? node.Element("description").FirstNode.ToString() : string.Empty
                    };

                    helpItems.Embedded.Helps.Add(helpItem);
                }
            }

            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            helpItems.Links = Utility.GetNavigationLinks(requestParams, 0, helpItems.Embedded.Helps.Count(),
                this.httpcontextaccessor, helpItems.Embedded.Helps.Count(), this.configKeys);
            ////this.LoadResouce(helpItems, userLogin, authToken);
            return helpItems;
        }

        public async Task<ScriptEditorModelList> GetModelKeys(UserLogin userLogin, string authToken)
        {
            ScriptEditorModelList scriptEditorModelList = new ScriptEditorModelList();
            using (var httpClient = new HttpClient())
            {
                httpClient.BaseAddress = new Uri(this.configKeys.GetValue<string>("BaseUrl"));
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", authToken.Replace("bearer", string.Empty));
                if (this.configKeys.GetValue<bool>("CloudDeployed"))
                {
                    httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(userLogin.ClientId.ToString()));
                }

                var response = httpClient.GetAsync("riskmasterapi/scripteditor/models");
                {
                    if (response.Result.IsSuccessStatusCode)
                    {
                        scriptEditorModelList.Embedded = new EditorModelList();
                        scriptEditorModelList.Embedded.Models = JsonConvert.DeserializeObject<List<ScriptEditorModel>>(response.Result.Content.ReadAsStringAsync().Result);
                        Dictionary<string, string> requestParams = new Dictionary<string, string>();
                        scriptEditorModelList.Links = Utility.GetNavigationLinks(requestParams, 0, scriptEditorModelList.Embedded.Models.Count(),
                            this.httpcontextaccessor, scriptEditorModelList.Embedded.Models.Count(), this.configKeys);
                    }
                    else
                    {
                        string errorMsg = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ?
                            Globalization.GetString("ResourceAPI.Get", userLogin.ClientId, userLogin.objUser.NlsCode.ToString()) + " - " +
                            response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result;
                        throw new RMAppException(errorMsg);
                    }
                }
            }
            return scriptEditorModelList;
        }

        /// <summary>
        /// Gets script Helper Doc.
        /// </summary>
        private XDocument ScriptHelperDoc
        {
            get
            {
                lock (LockObject)
                {
                    if (object.ReferenceEquals(this.xDoc, null))
                    {
                        this.xDoc = XDocument.Load(Path.Combine(this.hostingEnv.ContentRootPath, Path.Combine("App_Data", "ScriptHelper.xml")));
                    }

                    return this.xDoc;
                }
            }
        }

        private void LoadResouce(ScriptEditorModelHelpList scriptEditorModelList, UserLogin objUserLogin, string authToken)
        {
            JObject resoureItem = default(JObject);
            Dictionary<string, object> resourceData = new Dictionary<string, object>();
            try
            {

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

                    var response = httpClient.GetAsync("pages/19012/resources?format=all");
                    {
                        if (response.Result.IsSuccessStatusCode)
                        {
                            resoureItem = JsonConvert.DeserializeObject<JObject>(response.Result.Content.ReadAsStringAsync().Result);
                        }
                        else
                        {
                            ApiMessage objApiMessage = new ApiMessage();
                            objApiMessage.Message = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("ResourceAPI.Get", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result;
                            objApiMessage.Type = MessageType.ERROR;
                            scriptEditorModelList.Errors.Add(objApiMessage);
                            return;
                        }
                        resourceData = resoureItem["_embedded"]["pageResources"].ToObject<Dictionary<string, object>>();
                    }
                }

                foreach (ScriptEditorModel model in scriptEditorModelList.Embedded.Helps)
                {
                    string label = ((JContainer)((JObject)resourceData[model.Name.ToLower()]).First).First.ToString();
                    model.Label = label;
                }

                ////scriptEditorModelList.Models.Where((x) => x.Name != null).Select((y) => y.Label = resourceData.ContainsKey(y.Name) ? ((JContainer)((JObject)resourceData[y.Name.ToLower()]).First).First.ToString() : string.Empty);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<ScriptEditorModel> GetModelKey(string tableName, UserLogin userLogin, string authToken)
        {
            ScriptEditorModelList scriptEditorModelList = await this.GetModelKeys(userLogin, authToken);
            List<ScriptEditorModel> scriptEditorModelListFilter = scriptEditorModelList.Embedded.
                Models.Where((x) => x.Value.Equals(tableName, StringComparison.InvariantCultureIgnoreCase)).ToList();

            if (scriptEditorModelListFilter.Count == 1)
            {
                return scriptEditorModelListFilter.First();
            }

            return new ScriptEditorModel();
        }

        /// <summary>
        /// GetModelDiscover.
        /// </summary>
        /// <param name="tableName">tableName.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="authToken">authToken.</param>
        /// <returns>Get Model Discover.</returns>
        public async Task<List<Property>> GetModelDiscover(string tableName, UserLogin userLogin, string authToken)
        {
            List<Property> properrty = new List<Property>();
            using (var httpClient = new HttpClient())
            {
                httpClient.BaseAddress = new Uri(this.configKeys.GetValue<string>("BaseUrl"));
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", authToken.Replace("bearer", string.Empty));
                if (this.configKeys.GetValue<bool>("CloudDeployed"))
                {
                    httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(userLogin.ClientId.ToString()));
                }

                var response = httpClient.GetAsync(string.Format("riskmasterapi/scriptmodel/{0}/discover", tableName));
                {
                    if (response.Result.IsSuccessStatusCode)
                    {
                        properrty = JsonConvert.DeserializeObject<List<Property>>(response.Result.Content.ReadAsStringAsync().Result);
                    }
                    else
                    {
                        string errorMsg = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ?
                            Globalization.GetString("ResourceAPI.Get", userLogin.ClientId, userLogin.objUser.NlsCode.ToString()) + " - " +
                            response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result;
                        throw new RMAppException(errorMsg);
                    }
                }
            }

            return properrty;
        }

    }
}
