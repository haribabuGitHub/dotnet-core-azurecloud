// <copyright file="Global360.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Claims.UtilitiesAPI.Global360
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using Claims.Db;
    using Claims.Security;
    using Claims.Settings;
    using Claims.UtilitiesAPI.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Global360Helper.
    /// </summary>
    public class Global360Helper : IGlobal360
    {
        private UserLogin userLogin = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="Global360Helper"/> class.
        /// constructor.
        /// </summary>
        public Global360Helper()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Global360Helper"/> class.
        /// constructor.
        /// </summary>
        /// <param name="userLogin">Userlogin object.</param>
        public Global360Helper(UserLogin userLogin)
        {
            this.userLogin = userLogin;
        }

        /// <summary>
        /// Create Meeting.
        /// </summary>
        /// <param name="sysSettings">Assure Claims Settings object.</param>
        /// <param name="externalid">Assure Claims claim number.</param>
        /// <param name="meetinghref">Meeting Link.</param>
        public string CreateMeeting(SysSettings sysSettings, string externalid, string meetinghref)
        {
            try
            {
                Digital360Meeting digital360Meeting = new Digital360Meeting()
                {
                    ExternalId = externalid,
                };

                string jsonstring = JsonConvert.SerializeObject(digital360Meeting);
                return this.Call360API(sysSettings.Digital360Url + meetinghref, sysSettings.Digital360Token, jsonstring, "POST");
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get 360 template list.
        /// </summary>
        /// <param name="sysSettings">Assure Claims Settings object.</param>
        /// <param name="dummymeeting">Dummy meeting id.</param>
        /// <param name="meetinghref">Meeting Link.</param>
        /// <returns>List of templates.</returns>
        public string Get360Template(SysSettings sysSettings, string dummymeeting, string meetinghref)
        {
            try
            {
                Digital360Meeting meeting = new Digital360Meeting()
                {
                    ExternalId = dummymeeting,
                };

                string jsonstring = JsonConvert.SerializeObject(meeting);
                MeetingResponse meetingResponse = JsonConvert.DeserializeObject<MeetingResponse>(this.Call360API(sysSettings.Digital360Url + meetinghref, sysSettings.Digital360Token, jsonstring, "POST"));

                return this.Call360API(sysSettings.Digital360Url + meetingResponse._links.RequestForEvidence.Href, sysSettings.Digital360Token, jsonstring, "OPTIONS");
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get360Brands.
        /// </summary>
        /// <param name="sysSettings">Assure Claims Settings.</param>
        /// <returns>Brand list.</returns>
        public BrandResponse Get360Brands(SysSettings sysSettings)
        {
            try
            {
                BrandResponse brandResponse = JsonConvert.DeserializeObject<BrandResponse>(this.Call360API(sysSettings.Digital360Url + "/services/v3/meeting/", sysSettings.Digital360Token, string.Empty, "OPTIONS"));
                return brandResponse;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get 360 template list.
        /// </summary>
        /// <param name="templateStepsRequest">Request object to get steps.</param>
        /// <param name="sysSettings">Assure Claims Settings object.</param>
        /// <returns>List of templates.</returns>
        public string Get360TemplateSteps(TemplateStepsRequest templateStepsRequest, SysSettings sysSettings)
        {
            try
            {
                return this.Call360API(sysSettings.Digital360Url + templateStepsRequest.Href, sysSettings.Digital360Token, templateStepsRequest.Inputobject, templateStepsRequest.Method);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get List of Templates configured in Assure Claims.
        /// </summary>
        /// <returns>List of Templates.</returns>
        public List<Template> GetTemplateList()
        {
            List<Template> templatelist = null;
            Template template = null;
            try
            {
                templatelist = new List<Template>();
                using (DbReader dbReader = DbFactory.GetDbReader(this.userLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM TEMPLATE_360_CONFIG"))
                {
                    while (dbReader.Read())
                    {
                        template = new Template();
                        template.RowId = dbReader.GetInt("ROW_ID");
                        template.IsFnolTemplate = dbReader.GetBoolean("IS_FNOL");
                        template.ExternalId = dbReader.GetString("EXTERNAL_ID");
                    }
                }

                return templatelist;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get template information for specific template id.
        /// </summary>
        /// <param name="templateid">Assure claims template id.</param>
        /// <returns>Template object.</returns>
        public Template GetTemplate(int templateid)
        {
            return null;
        }

        private string Call360API(string apiurl, string authtoken, string sJsonString, string httpVerb)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(apiurl);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("SV1", authtoken);
                string urlParameters = string.Empty;
                HttpResponseMessage response = null;
                string jsonOutput = string.Empty;

                switch (httpVerb)
                {
                    case "GET":
                        response = client.GetAsync(urlParameters).Result;
                        break;
                    case "POST":
                        //response = client.PostAsync(urlParameters, encodedContent).Result;
                        response = client.PostAsync(urlParameters, new StringContent(sJsonString, Encoding.UTF8, "application/json")).Result;
                        break;
                    case "OPTIONS":
                        var patchmethod = new HttpMethod("OPTIONS");
                        HttpContent httpContent = new StringContent(sJsonString, System.Text.Encoding.UTF8, "application/json");

                        var request = new HttpRequestMessage(patchmethod, client.BaseAddress)
                        {
                            Content = httpContent,
                        };

                        response = client.SendAsync(request).Result;
                        break;
                }

                if ((response.StatusCode == HttpStatusCode.OK) || (response.StatusCode == HttpStatusCode.Created))
                {
                    return response.Content.ReadAsStringAsync().Result;
                }
                else
                {
                    if (string.IsNullOrEmpty(response.Content.ReadAsStringAsync().Result))
                    {
                        if (response.StatusCode == HttpStatusCode.Forbidden)
                        {
                            throw new Exception("Invalid Authorization token");
                        }
                        else
                        {
                            throw new Exception("Bad Request");
                        }
                    }
                    else
                    {
                        Digital360ErrorMessage digital360ErrorMessage = JsonConvert.DeserializeObject<Digital360ErrorMessage>(response.Content.ReadAsStringAsync().Result);

                        throw new Exception(digital360ErrorMessage.Message);
                    }
                }
            }
        }
    }
}
