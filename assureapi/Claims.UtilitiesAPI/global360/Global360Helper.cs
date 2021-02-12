// <copyright file="Global360Helper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Claims.UtilitiesAPI.Global360
{
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Claims.UtilitiesAPI.Models.Global360;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;

    /// <summary>
    /// Global360Helper.
    /// </summary>
    public class Global360Helper : IGlobal360
    {
        private const string APIsuffix = "/services/v3/meeting/";

        /// <summary>
        /// Initializes a new instance of the <see cref="Global360Helper"/> class.
        /// constructor.
        /// </summary>
        public Global360Helper()
        {
        }

        /// <summary>
        /// Create Meeting.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connection strings object.</param>
        /// <param name="externalid">Assure Claims claim number.</param>
        /// <param name="meetinghref">Meeting Link.</param>
        /// <param name="tablename">Assure Claims table name.</param>
        /// <returns>Meeting response from 360.</returns>
        public MeetingResponse CreateMeeting(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string externalid, string meetinghref, string tablename)
        {
            try
            {
                dynamic digital360Meeting = new ExpandoObject();
                digital360Meeting.externalId = externalid;
                string jsonstring = JsonConvert.SerializeObject(digital360Meeting);
                string response = this.Call360API(userLogin, meetinghref, jsonstring, "POST", configuration, connectionStrings);
                MeetingResponse meetingResponse = JsonConvert.DeserializeObject<MeetingResponse>(response);
                this.MaprmA360Record(userLogin, meetingResponse.Links.Self.Href.Replace(APIsuffix, string.Empty), externalid, new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings).GetTableId(tablename));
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
        /// <param name="userLogin">user login object.</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connection strings object.</param>
        /// <param name="refernceid">Assure claims ref id.</param>
        /// <param name="parenttable">Assure Claim parent table.</param>
        /// <returns>Meeting response from 360.</returns>
        public dynamic GetMeetingFrom360(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string refernceid, string parenttable)
        {
            string meetingref = string.Empty;
            try
            {
                meetingref = Claims.Common.Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT MEETING_ID FROM CLAIMS_360_MAPPING WHERE RMA_REF_ID='" + refernceid + "' AND RMA_TABLE_ID=" + new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings).GetTableId(parenttable)));

                if (string.IsNullOrEmpty(meetingref))
                {
                    throw new Exception(Globalization.GetString("Digital360.NoMeeting", userLogin.ClientId, userLogin.objUser.NlsCode.ToString()));
                }

                return JsonConvert.DeserializeObject<dynamic>(this.Call360API(userLogin, APIsuffix + meetingref, string.Empty, "GET", configuration, connectionStrings));
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get 360 template list.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connection strings object.</param>
        /// <param name="meetinghref">Meeting Link.</param>
        /// <param name="tablename">Assure Claims table.</param>
        /// <returns>List of templates.</returns>
        public dynamic Get360Template(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string meetinghref, string tablename)
        {
            try
            {
                string dummymeeting = configuration["Digital360dummymeeting"] + Claims.Common.Conversion.ToDbDateTime(Claims.Common.Conversion.GetOverRideDate(userLogin.ClientId, configuration, connectionStrings));

                dynamic digital360Meeting = new ExpandoObject();
                digital360Meeting.externalId = dummymeeting;
                string jsonstring = JsonConvert.SerializeObject(digital360Meeting);
                MeetingResponse meetingResponse = JsonConvert.DeserializeObject<MeetingResponse>(this.Call360API(userLogin, meetinghref, jsonstring, "POST", configuration, connectionStrings));
                this.MaprmA360Record(userLogin, meetingResponse.Links.Self.Href.Replace(APIsuffix, string.Empty), dummymeeting, new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings).GetTableId(tablename));
                return JsonConvert.DeserializeObject<dynamic>(this.Call360API(userLogin, meetingResponse.Links.RequestForEvidence.Href, jsonstring, "OPTIONS", configuration, connectionStrings));
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get360Brands.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connection strings object.</param>
        /// <returns>List of Brands in Global 360.</returns>
        public BrandResponse Get360Brands(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            try
            {
                BrandResponse brandResponse = JsonConvert.DeserializeObject<BrandResponse>(this.Call360API(userLogin, APIsuffix, string.Empty, "OPTIONS", configuration, connectionStrings));
                return brandResponse;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// RequestForEvidence.
        /// </summary>
        /// <param name="userLogin">user login object</param>
        /// <param name="templateStepsRequest">Request for Evidence object.</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connections string object.</param>
        /// <returns>Template schema.</returns>
        public dynamic RequestForEvidence(UserLogin userLogin, RequestForEvidence templateStepsRequest, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            try
            {
                return JsonConvert.DeserializeObject<dynamic>(this.Call360API(userLogin, templateStepsRequest.Href, templateStepsRequest.Inputobject, templateStepsRequest.Method, configuration, connectionStrings));
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// SaveTemplateConfiguration.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="template">Template object to be saved.</param>
        public void SaveTemplateConfiguration(UserLogin userLogin, Template template)
        {
            DbWriter dbWriter = null;
            try
            {
                dbWriter = DbFactory.GetDbWriter(userLogin.objRiskmasterDatabase.ConnectionString);
                dbWriter.Tables.Add("TEMPLATE_360_CONFIG");
                dbWriter.Fields.Add("EXTERNAL_ID", template.ExternalId);
                dbWriter.Fields.Add("TEMPLATE_NAME", template.Title);
                dbWriter.Fields.Add("RFE_HREF", template.RFE);
                int templateid = Utilities.GetNextUID(userLogin.objRiskmasterDatabase.ConnectionString, "CLAIMS_360_MAPPING", userLogin.ClientId);
                dbWriter.Fields.Add("ROW_ID", templateid);
                dbWriter.Execute();
                this.SaveTemplateMapping(userLogin, template.Mapping, templateid);
                template.TemplateId = templateid;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// SaveTemplateMapping.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="mappinglist">mappinglist.</param>
        /// <param name="templateid">templateid.</param>
        public void SaveTemplateMapping(UserLogin userLogin, List<TemplateMapping> mappinglist, int templateid)
        {
            try
            {
                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, "DELETE  FROM GLOBAL360_MAPPING WHERE TEMPLATE_ID=" + templateid);
                DbWriter dbWriter = null;
                foreach (TemplateMapping templateMapping in mappinglist)
                {
                    dbWriter = DbFactory.GetDbWriter(userLogin.objRiskmasterDatabase.ConnectionString);
                    dbWriter.Tables.Add("GLOBAL360_MAPPING");
                    dbWriter.Fields.Add("FIELD_ID", templateMapping.FieldId);
                    dbWriter.Fields.Add("TEMPLATE_ID", templateid);
                    dbWriter.Fields.Add("DEFAULT_VALUE", templateMapping.Value);
                    dbWriter.Fields.Add("TEMPLATE_STEP", templateMapping.Global360Step);
                    dbWriter.Fields.Add("ROW_ID", Utilities.GetNextUID(userLogin.objRiskmasterDatabase.ConnectionString, "GLOBAL360_MAPPING", userLogin.ClientId));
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
        /// <param name="userLogin">user login object</param>
        /// <param name="Url">Urlhelper object.</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="https">is https configured.</param>
        /// <returns>List of Templates.</returns>
        public Response<List<Template>> GetTemplateList(UserLogin userLogin, IUrlHelper Url, IConfiguration configuration, bool https)
        {
            List<Template> list = null;
            Template template = null;
            Link olink = null;
            Response<List<Template>> templateList = null;
            try
            {
                list = new List<Template>();
                using (DbReader dbReader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM TEMPLATE_360_CONFIG"))
                {
                    while (dbReader.Read())
                    {
                        template = new Template();
                        template.TemplateId = dbReader.GetInt("ROW_ID");
                        template.Title = dbReader.GetString("TEMPLATE_NAME");
                        template.ExternalId = dbReader.GetString("EXTERNAL_ID");
                        List<Link> optionlinks = new List<Link>();
                        olink = this.GetTemplateLink(Url, template.TemplateId, configuration, https);
                        optionlinks.Add(olink);
                        Options option = new Options()
                        {
                            Links = optionlinks,
                        };
                        template.Options = option;
                        list.Add(template);
                    }
                }

                templateList = new Response<List<Template>>();
                templateList.Embedded = list;
                templateList.Links = new NavigationLinks();
                templateList.Links.Self = new Self();
                templateList.Links.Self.Href = Url.Link("templatelist_get", null);
                return templateList;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get template information for specific template id.
        /// </summary>
        /// <param name="userLogin">user login object</param>
        /// <param name="templateid">Assure claims template id.</param>
        /// <returns>Template object.</returns>
        public Template GetTemplate(UserLogin userLogin, int templateid)
        {
            Template template = null;
            TemplateMapping templateMapping = null;
            try
            {
                using (DbReader dbReader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM TEMPLATE_360_CONFIG WHERE TEMPLATE_ID=" + templateid))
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
                    using (DbReader dbReader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM GLOBAL360_MAPPING WHERE TEMPLATE_ID=" + template.TemplateId))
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
        /// <param name="userLogin">user login object.</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connection strings object.</param>
        /// <returns>Template object.</returns>
        public string GetTemplateconfigurationFrom360(int templateid, UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            string href = string.Empty;
            try
            {
                using (DbReader dbReader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM TEMPLATE_360_CONFIG WHERE TEMPLATE_ID=" + templateid))
                {
                    if (dbReader.Read())
                    {
                        href = dbReader.GetString("RFE_HREF");
                    }
                }

                if (!string.IsNullOrEmpty(href))
                {
                    string response = this.Call360API(userLogin, href, string.Empty, "GET", configuration, connectionStrings);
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
        /// <param name="userLogin">user login object.</param>
        /// <param name="templateid">Assure claims template id.</param>
        public void DeleteTemplate(UserLogin userLogin, int templateid)
        {
            try
            {
                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, "DELETE  FROM TEMPLATE_360_CONFIG WHERE TEMPLATE_ID=" + templateid);
                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, "DELETE  FROM GLOBAL360_MAPPING WHERE TEMPLATE_ID=" + templateid);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get assure claim field list.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="tablename">event or claim.</param>
        /// <returns>list of global 360 mapped fields.</returns>
        public List<AssureClaimFields> GetrmAFieldList(UserLogin userLogin, string tablename)
        {
            AssureClaimFields assureClaimFields = null;
            List<AssureClaimFields> lstfiellist = null;
            try
            {
                lstfiellist = new List<AssureClaimFields>();
                using (DbReader objrdr = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM GLOBAL360_DICTIONARY WHERE PARENT_NAME='" + tablename.ToUpper() + "'"))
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

        private string Call360API(UserLogin userLogin, string apiurl, string sJsonString, string httpVerb, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            using (HttpClient client = new HttpClient())
            {
                SysSettings sysSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings);
                client.BaseAddress = new Uri(sysSettings.Digital360Url + apiurl);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("SV1", sysSettings.Digital360Token);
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
                            throw new Exception(Globalization.GetString("Digital360.InValidAuthKey", userLogin.ClientId, userLogin.objUser.NlsCode.ToString()));
                        }
                        else
                        {
                            throw new Exception(Globalization.GetString("Digital360.BadRequest", userLogin.ClientId, userLogin.objUser.NlsCode.ToString()));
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

        private void MaprmA360Record(UserLogin userLogin, string meetingid, string rmaref, int tableid)
        {
            DbWriter dbWriter = null;
            try
            {
                dbWriter = DbFactory.GetDbWriter(userLogin.objRiskmasterDatabase.ConnectionString);
                dbWriter.Tables.Add("CLAIMS_360_MAPPING");
                dbWriter.Fields.Add("RMA_REF_ID", rmaref);
                dbWriter.Fields.Add("MEETING_ID", meetingid);
                dbWriter.Fields.Add("RMA_TABLE_ID", tableid);
                dbWriter.Fields.Add("ROW_ID", Utilities.GetNextUID(userLogin.objRiskmasterDatabase.ConnectionString, "CLAIMS_360_MAPPING", userLogin.ClientId));
                dbWriter.Execute();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private Link GetTemplateLink(IUrlHelper Url, int templateid, IConfiguration configuration, bool https)
        {
            Link olink = new Link();
            olink.Method = HttpMethod.Get.Method;
            olink.Rel = "template_get";
            olink.Title = "Get Template";
            olink.Href = CommonFunctions.FormatHref(Url.Link("template_get", new { templateid = templateid }), configuration, https);
            return olink;
        }

    }
}