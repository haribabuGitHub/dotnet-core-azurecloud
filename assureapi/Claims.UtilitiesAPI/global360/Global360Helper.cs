// <copyright file="Global360Helper.cs" company="DXC">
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
    using Claims.UtilitiesAPI.Models.Global360;
    using Newtonsoft.Json;

    /// <summary>
    /// Global360Helper.
    /// </summary>
    public class Global360Helper : IGlobal360
    {
        private const string APIsuffix = "/services/v3/meeting/";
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
                this.MaprmA360Record(meetingResponse.Links.Self.Href.Replace(APIsuffix, string.Empty), externalid, tableid);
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
        public string GetMeetingFrom360(SysSettings sysSettings, string refernceid, int parenttable)
        {
            string meetingref = string.Empty;
            try
            {
                meetingref = Claims.Common.Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(this.userLogin.objRiskmasterDatabase.ConnectionString, "SELECT MEETING_ID FROM RMA_360_MAPPING WHERE RMA_REF_ID='" + refernceid + "' AND RMA_TABLE_ID=" + parenttable));

                if (string.IsNullOrEmpty(meetingref))
                {
                    throw new Exception(Globalization.GetString("Digital360.NoMeeting", this.userLogin.ClientId, this.userLogin.objUser.NlsCode.ToString()));
                }

                return this.Call360API(sysSettings.Digital360Url + APIsuffix + meetingref, sysSettings.Digital360Token, string.Empty, "GET");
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
        public string GetTemplateConfigurationFrom360(SysSettings sysSettings, string refernceid, int parenttable)
        {
            string meetingref = string.Empty;
            try
            {
                MeetingResponse meetingResponse = JsonConvert.DeserializeObject<MeetingResponse>(this.GetMeetingFrom360(sysSettings, refernceid, parenttable));
                return this.Call360API(sysSettings.Digital360Url + meetingResponse.Links.RequestForEvidence.Href, sysSettings.Digital360Token, string.Empty, "OPTIONS");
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
        /// <param name="tableid">Assure Claims table id.</param>
        /// <returns>List of templates.</returns>
        public string Get360Template(SysSettings sysSettings, string dummymeeting, string meetinghref, int tableid)
        {
            try
            {
                Digital360Meeting meeting = new Digital360Meeting()
                {
                    ExternalId = dummymeeting,
                };

                string jsonstring = JsonConvert.SerializeObject(meeting);
                MeetingResponse meetingResponse = JsonConvert.DeserializeObject<MeetingResponse>(this.Call360API(sysSettings.Digital360Url + meetinghref, sysSettings.Digital360Token, jsonstring, "POST"));
                this.MaprmA360Record(meetingResponse.Links.Self.Href.Replace(APIsuffix, string.Empty), dummymeeting, tableid);
                return this.Call360API(sysSettings.Digital360Url + meetingResponse.Links.RequestForEvidence.Href, sysSettings.Digital360Token, jsonstring, "OPTIONS");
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
                BrandResponse brandResponse = JsonConvert.DeserializeObject<BrandResponse>(this.Call360API(sysSettings.Digital360Url + APIsuffix, sysSettings.Digital360Token, string.Empty, "OPTIONS"));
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
        /// SaveTemplateConfiguration.
        /// </summary>
        /// <param name="template">Template object to be saved.</param>
        public void SaveTemplateConfiguration(Template template)
        {
            DbWriter dbWriter = null;
            try
            {
                dbWriter = DbFactory.GetDbWriter(this.userLogin.objRiskmasterDatabase.ConnectionString);
                dbWriter.Tables.Add("TEMPLATE_360_CONFIG");
                dbWriter.Fields.Add("EXTERNAL_ID", template.ExternalId);
                dbWriter.Fields.Add("TEMPLATE_NAME", template.Title);
                dbWriter.Fields.Add("RFE_HREF", template.RFE);
                int templateid = Utilities.GetNextUID(this.userLogin.objRiskmasterDatabase.ConnectionString, "RMA_360_MAPPING", this.userLogin.ClientId);
                dbWriter.Fields.Add("ROW_ID", templateid);
                dbWriter.Execute();
                this.SaveTemplateMapping(template.Mapping, templateid);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// SaveTemplateMapping.
        /// </summary>
        /// <param name="mappinglist">mappinglist.</param>
        /// <param name="templateid">templateid.</param>
        public void SaveTemplateMapping(List<TemplateMapping> mappinglist, int templateid)
        {
            try
            {
                DbFactory.ExecuteNonQuery(this.userLogin.objRiskmasterDatabase.ConnectionString, "DELETE  FROM GLOBAL360_MAPPING WHERE TEMPLATE_ID=" + templateid);
                DbWriter dbWriter = null;
                foreach (TemplateMapping templateMapping in mappinglist)
                {
                    dbWriter = DbFactory.GetDbWriter(this.userLogin.objRiskmasterDatabase.ConnectionString);
                    dbWriter.Tables.Add("GLOBAL360_MAPPING");
                    dbWriter.Fields.Add("FIELD_ID", templateMapping.FieldId);
                    dbWriter.Fields.Add("TEMPLATE_ID", templateid);
                    dbWriter.Fields.Add("DEFAULT_VALUE", templateMapping.Value);
                    dbWriter.Fields.Add("TEMPLATE_STEP", templateMapping.Global360Step);
                    dbWriter.Fields.Add("ROW_ID", Utilities.GetNextUID(this.userLogin.objRiskmasterDatabase.ConnectionString, "GLOBAL360_MAPPING", this.userLogin.ClientId));
                    dbWriter.Execute();
                    dbWriter.Reset(false);
                }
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
                        template.TemplateId = dbReader.GetInt("ROW_ID");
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
            TemplateMapping templateMapping = null;
            try
            {
                using (DbReader dbReader = DbFactory.GetDbReader(this.userLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM TEMPLATE_360_CONFIG WHERE TEMPLATE_ID=" + templateid))
                {
                    if (dbReader.Read())
                    {
                        template = new Template();
                        template.TemplateId = dbReader.GetInt("ROW_ID");
                        template.ExternalId = dbReader.GetString("EXTERNAL_ID");
                        template.Title = dbReader.GetString("TEMPLATE_NAME");
                    }
                }

                if (template.TemplateId > 0)
                {
                    using (DbReader dbReader = DbFactory.GetDbReader(this.userLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM GLOBAL360_MAPPING WHERE TEMPLATE_ID=" + template.TemplateId))
                    {
                        while (dbReader.Read())
                        {
                            templateMapping = new TemplateMapping();
                            templateMapping.FieldId = dbReader.GetInt("FIELD_ID");
                            templateMapping.RowId = dbReader.GetInt("ROW_ID");
                            templateMapping.Value = dbReader.GetString("DEFAULT_VALUE");
                            templateMapping.Global360Step = dbReader.GetString("TEMPLATE_STEP");
                        }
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
        /// Get template configuratin from global 360.
        /// </summary>
        /// <param name="templateid">Assure claims template id.</param>
        /// <param name="sysSettings">Assure claims SysSettings.</param>
        /// <returns>Template object.</returns>
        public string GetTemplateconfigurationFrom360(int templateid, SysSettings sysSettings)
        {
            string href = string.Empty;
            try
            {
                using (DbReader dbReader = DbFactory.GetDbReader(this.userLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM TEMPLATE_360_CONFIG WHERE TEMPLATE_ID=" + templateid))
                {
                    if (dbReader.Read())
                    {
                        href = dbReader.GetString("RFE_HREF");
                    }
                }

                if (!string.IsNullOrEmpty(href))
                {
                    string response = this.Call360API(sysSettings.Digital360Url + href, sysSettings.Digital360Token, string.Empty, "GET");
                }

                return string.Empty;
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
                DbFactory.ExecuteNonQuery(this.userLogin.objRiskmasterDatabase.ConnectionString, "DELETE  FROM GLOBAL360_MAPPING WHERE TEMPLATE_ID=" + templateid);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get assure claim field list.
        /// </summary>
        /// <param name="tablename">event or claim.</param>
        /// <returns>list of global 360 mapped fields.</returns>
        public List<AssureClaimFields> GetrmAFieldList(string tablename)
        {
            AssureClaimFields assureClaimFields = null;
            List<AssureClaimFields> lstfiellist = null;
            try
            {
                lstfiellist = new List<AssureClaimFields>();
                using (DbReader objrdr = DbFactory.GetDbReader(this.userLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM GLOBAL360_DICTIONARY WHERE PARENT_NAME='" + tablename.ToUpper() + "'"))
                {
                    while (objrdr.Read())
                    {
                        assureClaimFields = new AssureClaimFields();
                        assureClaimFields.CodeTable = objrdr.GetString("CODE_TABLE");
                        assureClaimFields.DisplayName = objrdr.GetString("DISPLAY_NAME");
                        assureClaimFields.FieldId = objrdr.GetInt("FIELD_ID");
                        assureClaimFields.ControlType = objrdr.GetString("CONTROL_TYPE");
                        assureClaimFields.Required = objrdr.GetBoolean("IS_REQUIRED");
                    }
                }

                return lstfiellist;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Call 360 API.
        /// </summary>
        /// <param name="apiurl">360 api url.</param>
        /// <param name="authtoken">token.</param>
        /// <param name="sJsonString">json request.</param>
        /// <param name="httpVerb">http verb.</param>
        /// <returns>response from Global Net 360.</returns>
        public string Call360API(string apiurl, string authtoken, string sJsonString, string httpVerb)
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
                            throw new Exception(Globalization.GetString("Digital360.InValidAuthKey", this.userLogin.ClientId, this.userLogin.objUser.NlsCode.ToString()));
                        }
                        else
                        {
                            throw new Exception(Globalization.GetString("Digital360.BadRequest", this.userLogin.ClientId, this.userLogin.objUser.NlsCode.ToString()));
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
    }
}