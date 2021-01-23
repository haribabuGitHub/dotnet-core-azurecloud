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
    using Claims.Common;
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
        private const string API_suffix= "/services/v3/meeting/";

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
        /// <param name="tableid">Assure Claims table id.</param>
        /// <returns>Meeting response from 360.</returns>
        public MeetingResponse CreateMeeting(SysSettings sysSettings, string externalid, string meetinghref, int tableid)
        {
            try
            {
                Digital360Meeting digital360Meeting = new Digital360Meeting()
                {
                    ExternalId = externalid,
                };

                string jsonstring = JsonConvert.SerializeObject(digital360Meeting);
                string response = this.Call360API(sysSettings.Digital360Url + meetinghref, sysSettings.Digital360Token, jsonstring, "POST");
                MeetingResponse meetingResponse = JsonConvert.DeserializeObject<MeetingResponse>(response);
                this.MaprmA360Record(meetingResponse._links.self.Href.Replace(API_suffix, ""), externalid, tableid);
                return meetingResponse;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// GetMeetingFrom360.
        /// </summary>
        /// <param name="sysSettings">Assure claims settings object.</param>
        /// <param name="refernceid">Assure claims ref id.</param>
        /// <param name="parenttable">Assure Claim parent table id.</param>
        /// <returns>Meeting response from 360.</returns>
        public string GetMeetingFrom360(SysSettings sysSettings,  string refernceid, int parenttable)
        {
            string meetingref = string.Empty;
            try
            {
                meetingref = Claims.Common.Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(this.userLogin.objRiskmasterDatabase.ConnectionString, "SELECT MEETING_ID FROM RMA_360_MAPPING WHERE RMA_REF_ID='" + refernceid + "' AND RMA_TABLE_ID=" + parenttable));

                if (string.IsNullOrEmpty(meetingref))
                {
                    throw new Exception("Meeting doesnot exists in global 360");
                }

                return this.Call360API(sysSettings.Digital360Url + API_suffix + meetingref, sysSettings.Digital360Token, string.Empty, "GET");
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
                BrandResponse brandResponse = JsonConvert.DeserializeObject<BrandResponse>(this.Call360API(sysSettings.Digital360Url + API_suffix, sysSettings.Digital360Token, string.Empty, "OPTIONS"));
                return brandResponse;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Submit Request for Evidence.
        /// </summary>
        /// <param name="templateStepsRequest">Request object to get steps.</param>
        /// <param name="sysSettings">Assure Claims Settings object.</param>
        /// <returns>List of templates.</returns>
        public string RequestForEvidence(RequestForEvidence templateStepsRequest, SysSettings sysSettings)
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
                         template.Title = dbReader.GetString("TEMPLATE_NAME");
                        template.ExternalId = dbReader.GetString("EXTERNAL_ID");
                        templatelist.Add(template);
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
            Template template = null;
            try
            {
                using (DbReader dbReader = DbFactory.GetDbReader(this.userLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM TEMPLATE_360_CONFIG WHERE TEMPLATE_ID="+ templateid))
                {
                    while (dbReader.Read())
                    {
                        template = new Template();
                        template.RowId = dbReader.GetInt("ROW_ID");
                        template.IsFnolTemplate = dbReader.GetBoolean("IS_FNOL");
                        template.ExternalId = dbReader.GetString("EXTERNAL_ID");
                        template.Title = dbReader.GetString("TEMPLATE_NAME");
                    }
                }

                return template;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// delete template information for specific template id.
        /// </summary>
        /// <param name="templateid">Assure claims template id.</param>
        public void DeleteTemplate(int templateid)
        {
            try
            {
                DbFactory.ExecuteNonQuery(this.userLogin.objRiskmasterDatabase.ConnectionString, "DELETE  FROM TEMPLATE_360_CONFIG WHERE TEMPLATE_ID=" + templateid);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void MaprmA360Record(string meetingid, string rmaref, int tableid)
        {
            DbWriter dbWriter = null;
            try
            {
                dbWriter = DbFactory.GetDbWriter(this.userLogin.objRiskmasterDatabase.ConnectionString);
                dbWriter.Tables.Add("RMA_360_MAPPING");
                dbWriter.Fields.Add("RMA_REF_ID", rmaref);
                dbWriter.Fields.Add("MEETING_ID", meetingid);
                dbWriter.Fields.Add("RMA_TABLE_ID", tableid);
                dbWriter.Fields.Add("ROW_ID", Utilities.GetNextUID(this.userLogin.objRiskmasterDatabase.ConnectionString, "RMA_360_MAPPING", this.userLogin.ClientId));
                dbWriter.Execute();
            }
            catch (Exception)
            {
                throw;
            }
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
