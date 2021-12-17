// <copyright file="Global360Helper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Utilities.Infrastructure.Global360
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Dynamic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Utilities.Application.Models.Global360;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Utilities.Application.Interfaces;
    using Claims.ExceptionTypes;

    /// <summary>
    /// Global360Helper.
    /// </summary>
    public class Global360Helper : IGlobal360
    {
        private const string APIsuffix = "/services/v3/meeting/";
        private bool bAttachmentExists = false;
        private List<Tuple<string, string, string>> attachmentlinks = null;

        /// <summary>
        /// logger.
        /// </summary>
        private readonly ILogger<Global360Helper> logger;


        /// <summary>
        /// Initializes a new instance of the <see cref="Global360Helper"/> class.
        /// constructor.
        /// </summary>
        public Global360Helper(ILogger<Global360Helper> logger)
        {
            this.logger = logger;
        }

        /// <summary>
        /// MultiParamStruct
        /// </summary>
        struct Global360MultiParamStruct
        {
            public UserLogin userLogin;
            public IConfiguration configuration;
            public ConnectionStrings connectionStrings;
            public LocalCache localCache;
            public HttpRequest request;
            public string parentname;
            public string meetinghref;
            public bool importedrecorted;
            public string formane;
        }

        /// <summary>
        /// Get Template List.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connection strings object.</param>
        /// <param name="templateid">Templete Id.</param>
        /// <returns>Templates.</returns>
        public TemplateList GetGlobalNetTemplateList(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, int templateid)
        {
            GlobalNetTemplateList globalNetTemplateList = null;
            TemplateList templateList = null;
            TemplateResponse templateResponse = null;
            GlobalNetItemDetails globalNetContact = null;

            string response = this.Call360API(userLogin, "/services/v3/requestForEvidenceTemplate", string.Empty, "GET", configuration, connectionStrings);
            globalNetTemplateList = JsonConvert.DeserializeObject<GlobalNetTemplateList>(response);
            templateList = new TemplateList();
            templateList.Templates = new List<TemplateResponse>();

            if (templateid > 0)
            {
                using (DbReader objrdr = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT EXTERNAL_ID FROM TEMPLATE_360_CONFIG WHERE ROW_ID= " + templateid))
                {
                    if (objrdr.Read())
                    {
                        GlobalNetTemplate existingtemplate = globalNetTemplateList.Templates.FirstOrDefault(x => string.Equals(x.ExternalId, objrdr.GetString("EXTERNAL_ID")));
                        globalNetTemplateList.Templates.Clear();
                        if (existingtemplate != null)
                        {
                            globalNetTemplateList.Templates.Add(existingtemplate);
                        }
                    }
                }
            }
            else
            {
                using (DbReader objrdr = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT EXTERNAL_ID FROM TEMPLATE_360_CONFIG"))
                {
                    while (objrdr.Read())
                    {
                        GlobalNetTemplate existingtemplate = globalNetTemplateList.Templates.FirstOrDefault(x => string.Equals(x.ExternalId, objrdr.GetString("EXTERNAL_ID")));
                        if (existingtemplate != null)
                        {
                            globalNetTemplateList.Templates.Remove(existingtemplate);
                        }
                    }
                }
            }

            List<string> location = new List<string>();
            location.Add("addressLine1");
            location.Add("addressLine2");
            location.Add("city");
            location.Add("region");
            location.Add("postcode");

            globalNetTemplateList.Templates.ForEach(
                x =>
                {
                    templateResponse = new TemplateResponse();
                    templateResponse.Name = x.Name;
                    templateResponse.ExternalId = x.ExternalId;
                    templateResponse.Steps = x.Steps;
                    templateResponse.Contacts = new List<GlobalNetItemDetails>();
                    templateResponse.Location = new List<string>();
                    if (x.Schema.SchemaProperties != null && x.Schema.SchemaProperties.Contacts != null)
                    {
                        x.Schema.SchemaProperties.Contacts.Items.ForEach(
                            y =>
                            {
                                globalNetContact = new GlobalNetItemDetails();
                                globalNetContact.Title = y.Title;
                                templateResponse.Contacts.Add(globalNetContact);
                            }
                            );
                    }

                    templateResponse.Location = location;
                    templateList.Templates.Add(templateResponse);
                }
                );

            return templateList;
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
            dynamic digital360Meeting = new ExpandoObject();
            digital360Meeting.externalId = externalid;
            string jsonstring = JsonConvert.SerializeObject(digital360Meeting);
            string response = this.Call360API(userLogin, meetinghref, jsonstring, "POST", configuration, connectionStrings);
            MeetingResponse meetingResponse = JsonConvert.DeserializeObject<MeetingResponse>(response);
            this.MaprmA360Record(userLogin, meetingResponse.Links.Self.Href.Replace(APIsuffix, string.Empty), externalid, new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings).GetTableId(tablename), true);
            return meetingResponse;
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
            string meetingref = Claims.Common.Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT MEETING_ID FROM CLAIMS_360_MAPPING WHERE RMA_REF_ID='" + refernceid + "' AND RMA_TABLE_ID=" + new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings).GetTableId(parenttable)));

            if (string.IsNullOrEmpty(meetingref))
            {
                return false;
            }

            return JsonConvert.DeserializeObject<dynamic>(this.Call360API(userLogin, APIsuffix + meetingref, string.Empty, "GET", configuration, connectionStrings));

        }

        /// <summary>
        /// GetErrorMettings.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="meetingid">meetingid.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <returns>Error Meetings.</returns>
        public OpenMeeting OpenMeeting(UserLogin userLogin, string meetingid, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            OpenMeeting openMeeting = JsonConvert.DeserializeObject<OpenMeeting>(Call360API(userLogin, "/services/integration/v2/share/?type=MEETING&resourceId=" + meetingid, string.Empty, "POST", configuration, connectionStrings));
            return openMeeting;
        }

        /// <summary>
        /// GetErrorMettings.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <returns>Error Meetings.</returns>
        public List<MeetingId> GetErrorMettings(UserLogin userLogin)
        {
            List<MeetingId> lstmeetings = new List<MeetingId>();
            using (DbReader dbReader = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT MEETING_ID FROM CLAIMS_360_MAPPING WHERE (IS_IMPORTED=0 OR IS_IMPORTED IS NULL)"))
            {
                while (dbReader.Read())
                {
                    MeetingId meeting = new MeetingId();
                    meeting.Meeting = dbReader.GetString("MEETING_ID");
                    lstmeetings.Add(meeting);
                }
            }
            return lstmeetings;
        }


        /// <summary>
        /// CreateRecordFrmGlobal360.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connection strings object.</param>
        /// <param name="meetinghref">Template object to be saved.</param>
        public ClaimsRecord CreateRecordFrmGlobal360(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string meetinghref, HttpRequest request)
        {
            LocalCache localCach = null;
            int mappingrowid = 0;
            bool importedrecorted = false;
            string recordname = string.Empty;
            ClaimsRecord claimsRecord = null;
            bool dummymeeting = false;
            int importedtableid = 0;
            
            Global360MultiParamStruct multiparam = new Global360MultiParamStruct();
            multiparam.userLogin = userLogin;
            multiparam.configuration = configuration;
            multiparam.connectionStrings = connectionStrings;
            multiparam.request = request;
            multiparam.meetinghref = meetinghref;
            try
            {
                using (DbReader dbReader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT RMA_REF_ID,IS_IMPORTED,ROW_ID,RMA_TABLE_ID,DUMMY_MEETING FROM CLAIMS_360_MAPPING WHERE MEETING_ID='" + meetinghref + "'"))
                {
                    if (dbReader.Read())
                    {
                        mappingrowid = dbReader.GetInt("ROW_ID");
                        importedrecorted = dbReader.GetBoolean("IS_IMPORTED");
                        dummymeeting = dbReader.GetBoolean("DUMMY_MEETING");
                        recordname = dbReader.GetString("RMA_REF_ID");
                        importedtableid = dbReader.GetInt("RMA_TABLE_ID");
                    }
                }

                localCach = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings);
                multiparam.localCache = localCach;
                multiparam.importedrecorted = importedrecorted;
                if (importedrecorted && mappingrowid > 0)
                {
                    claimsRecord = new ClaimsRecord();
                    claimsRecord.DummyMeeting = dummymeeting;
                    claimsRecord.ClaimsIdentifier = recordname;
                    claimsRecord.Parentname = localCach.GetTableName(importedtableid);
                    claimsRecord.RecordAlreadyExists = true;
                    return claimsRecord;
                }

                claimsRecord = CreateRecord(multiparam, claimsRecord, mappingrowid);
            }
            finally
            {
                if (localCach != null)
                {
                    localCach.Dispose();
                }
            }
            return claimsRecord;
        }

        private ClaimsRecord CreateRecord(Global360MultiParamStruct multiparam, ClaimsRecord claimsRecord, int mappingrowid)
        {
            ExpandoObject rowObj;
            bool btemplatefound = false;
            string parentname ;
            string uri;
            List<int> templateidlist = null;
            string formName = string.Empty;


            int irecordid = 0;
            SysSettings sysSettings = new SysSettings(multiparam.userLogin.objRiskmasterDatabase.ConnectionString, multiparam.userLogin.ClientId, multiparam.configuration, multiparam.connectionStrings);
            string smeetingresponse = this.Call360API(multiparam.userLogin, APIsuffix + multiparam.meetinghref, string.Empty, "GET", multiparam.configuration, multiparam.connectionStrings);
            MeetingResponse meetingResponse = JsonConvert.DeserializeObject<MeetingResponse>(smeetingresponse);

            if (meetingResponse.Data.RequestForEvidence != null)
            {
                parentname = RequestForEvidence(multiparam, meetingResponse, out rowObj, ref btemplatefound, ref templateidlist);
                multiparam.parentname = parentname;
                if (!btemplatefound)
                {
                    throw new RMAppException(Globalization.GetString("Digital360.NoTemplate", multiparam.userLogin.ClientId, multiparam.userLogin.objUser.NlsCode.ToString()));
                }

                if (rowObj != null)
                {
                    Digital360Model digital360Model = new Digital360Model();
                    digital360Model.MeetingObject = meetingResponse;
                    digital360Model.InputObject = rowObj;
                    digital360Model.MeetingID = multiparam.meetinghref;
                    Digital360Model rmAobject;
                    if (sysSettings.UseRuleEngine)
                    {
                        string sresponse = this.CallrmAAPI(multiparam.userLogin, "Digital360", JsonConvert.SerializeObject(digital360Model), multiparam.request, multiparam.configuration, "POST");
                        rmAobject = JsonConvert.DeserializeObject<Digital360Model>(sresponse);
                        if(rmAobject.InputObject != null)
                        {
                            digital360Model = rmAobject;
                        }
                    }
                    claimsRecord = CreateRecordSwitch(multiparam, ref formName, digital360Model, ref mappingrowid, out uri);
                    multiparam.formane = formName; 
                    if (claimsRecord != null)
                    {
                        return claimsRecord;
                    }
                    claimsRecord = RecordIdentifier(multiparam, digital360Model, mappingrowid, uri, ref irecordid, meetingResponse, rowObj);
                    this.logger.LogError("SaveChildObject");
                    SaveChildObject(multiparam, meetingResponse, irecordid, templateidlist);
                }
            }
            return claimsRecord;
        }

        /// <summary>
        /// RecordIdentifier
        /// </summary>
        /// <param name="multiparam"></param>
        /// <param name="parentname"></param>
        /// <param name="meetinghref"></param>
        /// <param name="rmAobject"></param>
        /// <param name="importedrecorted"></param>
        /// <param name="mappingrowid"></param>
        /// <param name="uri"></param>
        private ClaimsRecord RecordIdentifier(Global360MultiParamStruct multiparam, Digital360Model rmAobject, int mappingrowid, string uri, ref int irecordid, MeetingResponse meetingResponse, ExpandoObject rowObj)
        {
            string recordtype = string.Empty;
            int tableid = 0;
            string serror = string.Empty;
            string primarykey = string.Empty;
            bool haserror = false;
            string recordidentifier = string.Empty;
            SysSettings sysSettings = new SysSettings(multiparam.userLogin.objRiskmasterDatabase.ConnectionString, multiparam.userLogin.ClientId, multiparam.configuration, multiparam.connectionStrings);
            string recordsaved = this.CallrmAAPI(multiparam.userLogin, uri, JsonConvert.SerializeObject(rmAobject.InputObject), multiparam.request, multiparam.configuration, "POST");
            this.logger.LogError("recordsaved");
            try
            {
                ExpandoObject objDynamic = JsonConvert.DeserializeObject<ExpandoObject>(recordsaved);
                switch (multiparam.parentname.ToUpper())
                {
                    case "CLAIM":
                        recordtype = "claimNumber";
                        primarykey = "claimId";
                        tableid = multiparam.localCache.GetTableId("CLAIM");
                        this.logger.LogError("tableid:-" + tableid);
                        break;
                    case "EVENT":
                        tableid = multiparam.localCache.GetTableId("EVENT");
                        recordtype = "eventNumber";
                        primarykey = "eventId";
                        break;
                }
                if (((IDictionary<string, object>)objDynamic).ContainsKey(recordtype))
                {
                    haserror = false;
                    recordidentifier = Conversion.ConvertObjToStr(((IDictionary<string, object>)objDynamic)[recordtype]);
                    irecordid = Conversion.ConvertObjToInt(((IDictionary<string, object>)objDynamic)[primarykey], multiparam.userLogin.ClientId);
                    this.logger.LogError("recordidentifier:- " + recordidentifier);
                }

            }
            catch (Exception)
            {
                List<ProdApiMessage> messagesfunds = JsonConvert.DeserializeObject<List<ProdApiMessage>>(recordsaved);
                serror = string.Join(",", messagesfunds.Select(x => x.Message).ToArray());
                recordidentifier = "Error_" + Conversion.ToDbDateTime(DateTime.Now);
                haserror = true;
            }



            this.UpdateRecordinMeeting(multiparam.userLogin, multiparam.configuration, multiparam.connectionStrings, recordidentifier, multiparam.meetinghref);
            this.logger.LogError("UpdateRecordinMeeting in global360");
            if (mappingrowid > 0 && !multiparam.importedrecorted)
            {
                this.MaprmA360Record(multiparam.userLogin, multiparam.meetinghref, recordidentifier, tableid, !haserror, mappingrowid);
            }
            else
            {
                this.MaprmA360Record(multiparam.userLogin, multiparam.meetinghref, recordidentifier, tableid, !haserror);
                this.logger.LogError("MaprmA360Record and meetinghref :-" + multiparam.meetinghref);
            }
            ClaimsRecord claimsRecord = new ClaimsRecord();

            claimsRecord.ClaimsIdentifier = recordidentifier;
            claimsRecord.Parentname = multiparam.parentname;
            claimsRecord.RecordSaved = !haserror;
            claimsRecord.ErrorMessage = serror;
            if (!haserror)
            {
                Digital360Model digital360Model = new Digital360Model();
                digital360Model.MeetingObject = meetingResponse;
                digital360Model.InputObject = rowObj;
                digital360Model.MeetingID = multiparam.meetinghref;
                digital360Model.RecordIdentifier = recordidentifier;
                digital360Model.ObjectType = multiparam.parentname;
                if(sysSettings.UseRuleEngine)
                {
                    this.CallrmAAPI(multiparam.userLogin, "Digital360", JsonConvert.SerializeObject(digital360Model), multiparam.request, multiparam.configuration, "POST");
                }
            }

            if (bAttachmentExists)
            {
                this.logger.LogError("If attachment Exists :-" + bAttachmentExists);
                GetGlobalNetAttachment(multiparam, attachmentlinks, irecordid);
            }
            return claimsRecord;
        }

        private ClaimsRecord CreateRecordSwitch(Global360MultiParamStruct multiparam, ref string formName, Digital360Model rmAobject, ref int mappingrowid, out string uri)
        {
            uri = string.Empty;
            ClaimsRecord claimsRecord = null;
            Dictionary<string, object> inputObject = new Dictionary<string, object>(rmAobject.InputObject, StringComparer.OrdinalIgnoreCase);
            switch (multiparam.parentname.ToUpper())
            {
                case "CLAIM":
                    string lineofbuscode = string.Empty;
                    
                    if (inputObject.ContainsKey("lineOfBusCode") &&
                        ((IDictionary<string, object>)((IDictionary<string, object>)inputObject)["lineOfBusCode"]).ContainsKey("id"))
                    {
                        lineofbuscode = multiparam.localCache.GetShortCode(Conversion.ConvertObjToInt(((IDictionary<string, object>)((IDictionary<string, object>)inputObject)["lineOfBusCode"])["id"], multiparam.userLogin.ClientId));
                    }
                    formName = "claim" + lineofbuscode.ToLower();
                    if (string.IsNullOrEmpty(lineofbuscode))
                    {
                        string errormeetingid = "Error_" + Conversion.ToDbDateTime(DateTime.Now);
                        this.UpdateRecordinMeeting(multiparam.userLogin, multiparam.configuration, multiparam.connectionStrings, errormeetingid, multiparam.meetinghref);
                        if (mappingrowid > 0 && !multiparam.importedrecorted)
                        {
                            this.MaprmA360Record(multiparam.userLogin, multiparam.meetinghref, errormeetingid, multiparam.localCache.GetTableId("CLAIM"), false, mappingrowid);
                        }
                        else
                        {
                            this.MaprmA360Record(multiparam.userLogin, multiparam.meetinghref, errormeetingid, multiparam.localCache.GetTableId("CLAIM"), false);
                        }
                        claimsRecord = new ClaimsRecord();

                        claimsRecord.ClaimsIdentifier = errormeetingid;
                        claimsRecord.Parentname = multiparam.parentname;
                        claimsRecord.RecordSaved = false;
                        claimsRecord.ErrorMessage = Globalization.GetString("Digital360.NoClaimLob", multiparam.userLogin.ClientId, multiparam.userLogin.objUser.NlsCode.ToString());
                        return claimsRecord;
                    }
                    uri = "events/0/claim" + lineofbuscode;
                    break;
                case "EVENT":
                    uri = "events/";
                    formName = "event";
                    break;
            }
            return claimsRecord;
        }


        private string RequestForEvidence(Global360MultiParamStruct multiParam, MeetingResponse meetingResponse, out ExpandoObject rowObj, ref bool btemplatefound, ref List<int> templateidlist)
        {
            string parentname = string.Empty;
            rowObj = new ExpandoObject();
            string templateextID;
            foreach (Global360RequestForEvidenceResponse requestforevidence in meetingResponse.Data.RequestForEvidence)
            {
                templateextID = requestforevidence.TemplateId;

                if (!string.IsNullOrEmpty(templateextID))
                {
                    int templateid = 0;

                    using (DbReader dbReader = DbFactory.ExecuteReader(multiParam.userLogin.objRiskmasterDatabase.ConnectionString, "SELECT ROW_ID,PARENT_NAME FROM TEMPLATE_360_CONFIG WHERE EXTERNAL_ID='" + templateextID + "'"))
                    {
                        if (dbReader.Read())
                        {
                            templateid = dbReader.GetInt("ROW_ID");
                            parentname = dbReader.GetString("PARENT_NAME");
                            btemplatefound = true;
                        }
                    }
                    Requestfortemplateid(multiParam, requestforevidence, rowObj, templateid, ref templateidlist, parentname);
                }
            }
            return parentname;
        }
        

        /// <summary>
        /// Requestfortemplateid
        /// </summary>
        /// <param name="multiParam"></param>
        /// <param name="requestforevidence"></param>
        /// <param name="localCache"></param>
        /// <param name="rowObj"></param>
        /// <param name="templateid"></param>
        private void Requestfortemplateid(Global360MultiParamStruct multiParam, Global360RequestForEvidenceResponse requestforevidence, ExpandoObject rowObj, int templateid, ref List<int> templateidlist, string parentname)
        {
            if (templateid > 0)
            {
                attachmentlinks = new List<Tuple<string, string, string>>();
                templateidlist = new List<int>();
                Dictionary<string, Tuple<string, string>> global360value = new Dictionary<string, Tuple<string, string>>();
                templateidlist.Add(templateid);
                requestforevidence.Steps.ForEach(
                   x =>
                   {
                       if (!string.IsNullOrEmpty(x.FieldName))
                       {
                           

                           if (string.Equals(x.Type, "document", StringComparison.InvariantCultureIgnoreCase) || string.Equals(x.Type, "image", StringComparison.InvariantCultureIgnoreCase) || string.Equals(x.Type, "video", StringComparison.InvariantCultureIgnoreCase))
                           {
                               bAttachmentExists = true;
                               x.StepEmbedded.Evidence.ForEach(
                                y =>
                                {
                                    string doctype = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(multiParam.userLogin.objRiskmasterDatabase.ConnectionString, "SELECT LABEL FROM GLOBAL360_MAPPING INNER JOIN GLOBAL360_DICTIONARY ON GLOBAL360_MAPPING.FIELD_ID=GLOBAL360_DICTIONARY.FIELD_ID WHERE GLOBAL360_MAPPING.TEMPLATE_ID=" + templateid + " AND GLOBAL360_DICTIONARY.FIELD_NAME='ATTACHMENT' AND  GLOBAL360_DICTIONARY.PARENT_NAME='" + parentname + "'"));
                                    Tuple<string, string, string> tuple = Tuple.Create(x.Title, y.Link.Self.Href, doctype);
                                    attachmentlinks.Add(tuple);
                                }
                                   );

                           }
                           else
                           {
                               UpdateGlobal360Obj(x , ref global360value);
                           }
                       }
                   });

                this.CreatermAInputObject(multiParam, templateid, global360value, rowObj);
            }
        }

        private void UpdateGlobal360Obj(Global360Steps x , ref Dictionary<string, Tuple<string, string>> global360value)
        {
            Tuple<string, string> stepinfo = null;
            if (!string.Equals(x.Type, "contact", StringComparison.InvariantCultureIgnoreCase) && !string.Equals(x.Type, "address", StringComparison.InvariantCultureIgnoreCase) && x.StepEmbedded.Evidence.Count > 0)
            {
                if (x.StepEmbedded.Evidence[0].Values != null)
                {
                    UpdateStepInfo(x, ref global360value);
                }
                else
                {
                    stepinfo = Tuple.Create(x.Type, x.StepEmbedded.Evidence[0].Value);
                    global360value.Add(x.FieldName, stepinfo);
                }
            }
        }

        private void UpdateStepInfo(Global360Steps x, ref Dictionary<string, Tuple<string, string>> global360value)
        {
            Tuple<string, string> stepinfo = null;
            if ((x.StepEmbedded.Evidence[0].Values is JArray) && (x.StepEmbedded.Evidence[0].Values as JArray).Count > 0)
            {
                if (x.StepEmbedded.Evidence[0].Values[0] is JObject)
                {
                    UpdateStepEmbeddedValuePairs(x, ref global360value);
                }
                else
                {
                    string value = ((x.StepEmbedded.Evidence[0].Values as JArray).First as JValue).Value.ToString();
                    stepinfo = Tuple.Create(x.Type, value);
                    global360value.Add(x.FieldName, stepinfo);
                }
            }
            else
            {
                if (x.StepEmbedded.Evidence[0].Values is JObject)
                {
                    Dictionary<string, string> valuePairs = new Dictionary<string, string>();
                    foreach (var token in x.StepEmbedded.Evidence[0].Values as JObject)
                    {
                        string sname = token.Key;
                        JToken value = token.Value;
                        valuePairs.Add(sname, value.ToString());
                    }

                    if (valuePairs.Count > 0)
                    {
                        stepinfo = Tuple.Create(x.Type, JsonConvert.SerializeObject(valuePairs));
                        global360value.Add(x.FieldName, stepinfo);
                    }
                }
            }
        }

        private void  UpdateStepEmbeddedValuePairs(Global360Steps x, ref Dictionary<string, Tuple<string, string>> global360value)
        {
            Dictionary<string, string> valuePairs = new Dictionary<string, string>();
            Tuple<string, string> stepinfo = null;
            foreach (var token in (x.StepEmbedded.Evidence[0].Values[0] as JObject))
            {
                string sname = token.Key;
                JToken value = token.Value;

                if (value["values"] != null)
                {
                    string text = ((value["values"] as JArray).First as JValue).Value.ToString();
                    valuePairs.Add(sname, text);

                }
            }
            if (valuePairs.Count > 0)
            {
                stepinfo = Tuple.Create(x.Type, JsonConvert.SerializeObject(valuePairs));
                global360value.Add(x.FieldName, stepinfo);
            }
        } 

        /// Get360Brands.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connection strings object.</param>
        /// <returns>List of Brands in Global 360.</returns>
        public BrandResponse Get360Brands(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            BrandResponse brandResponse = JsonConvert.DeserializeObject<BrandResponse>(this.Call360API(userLogin, APIsuffix, string.Empty, "OPTIONS", configuration, connectionStrings));
            return brandResponse;

        }

        /// <summary>
        /// RequestForEvidence.
        /// </summary>
        /// <param name="userLogin">user login object</param>
        /// <param name="templateStepsRequest">Request for Evidence object.</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connections string object.</param>
        /// <param name="parenttable">parenttable.</param>
        /// <param name="refernceid">refernceid.</param>
        /// <returns>Template schema.</returns>
        public dynamic RequestForEvidence(UserLogin userLogin, RequestForEvidence templateStepsRequest, IConfiguration configuration, ConnectionStrings connectionStrings, string parenttable, string refernceid)
        {
            string meetingref = Claims.Common.Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT MEETING_ID FROM CLAIMS_360_MAPPING WHERE RMA_REF_ID='" + refernceid + "' AND RMA_TABLE_ID=" + new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings).GetTableId(parenttable)));

            if (string.IsNullOrEmpty(meetingref))
            {
                throw new RMAppException(Globalization.GetString("Digital360.NoMeeting", userLogin.ClientId, userLogin.objUser.NlsCode.ToString()));
            }

            MeetingResponse meetingResponse = JsonConvert.DeserializeObject<MeetingResponse>(this.Call360API(userLogin, APIsuffix + meetingref, string.Empty, "GET", configuration, connectionStrings));
            MeetingData existingreqofevidence = meetingResponse.Data;

            TemplateStepsRequestCon(meetingref, existingreqofevidence, ref templateStepsRequest);
            TemplateStepsRequestAddres(meetingref, existingreqofevidence, ref templateStepsRequest);

            string srequestobject = JsonConvert.SerializeObject(templateStepsRequest.Inputobject);
            return JsonConvert.DeserializeObject<dynamic>(this.Call360API(userLogin, templateStepsRequest.Href, srequestobject, "POST", configuration, connectionStrings));
        }

        /// <summary>
        /// TemplateStepsRequestCon
        /// </summary>
        /// <param name="meetingref"></param>
        /// <param name="existingreqofevidence"></param>
        /// <param name="templateStepsRequest"></param>
        private void TemplateStepsRequestCon(string meetingref, MeetingData existingreqofevidence, ref RequestForEvidence templateStepsRequest)
        {
            if (templateStepsRequest.Inputobject.Contacts != null)
            {
                templateStepsRequest.Inputobject.Contacts.ForEach(
              x =>
              {
                  if ((existingreqofevidence.Contacts != null) && (existingreqofevidence.Contacts.Count > 0))
                  {
                      var contact = existingreqofevidence.Contacts.FirstOrDefault(a => string.Equals(a.Label, x.Label, StringComparison.InvariantCultureIgnoreCase));
                      if (contact != null)
                      {
                          string id = contact.Links.Self.Href.Replace(APIsuffix + meetingref + "/contact/", string.Empty);
                          ContactDetails(id, contact, ref x);
                      }
                  }
              });
            }

        }

        /// <summary>
        /// ContactDetails
        /// </summary>
        /// <param name="id"></param>
        /// <param name="contact"></param>
        /// <param name="x"></param>
        private void ContactDetails(string id, Global360ContactResponse contact, ref Global360Contact x)
        {
            if (!string.IsNullOrEmpty(id))
            {
                x.Id = id;
                if (string.IsNullOrEmpty(x.PhoneWork))
                {
                    x.PhoneWork = contact.PhoneWork;
                }
                if (string.IsNullOrEmpty(x.Email))
                {
                    x.Email = contact.Email;
                }
                if (string.IsNullOrEmpty(x.PhoneMobile))
                {
                    x.PhoneMobile = contact.PhoneMobile;
                }
                if (string.IsNullOrEmpty(x.PhoneHome))
                {
                    x.PhoneHome = contact.PhoneHome;
                }
                if (string.IsNullOrEmpty(x.Name))
                {
                    x.Name = contact.Name;
                }
            }
        }

        /// <summary>
        /// TemplateStepsRequestAddres
        /// </summary>
        /// <param name="meetingref"></param>
        /// <param name="existingreqofevidence"></param>
        /// <param name="templateStepsRequest"></param>
        private void TemplateStepsRequestAddres(string meetingref, MeetingData existingreqofevidence, ref RequestForEvidence templateStepsRequest)
        {
            if (templateStepsRequest.Inputobject.Addresses != null)
            {
                templateStepsRequest.Inputobject.Addresses.ForEach(
                 x =>
                 {
                     if ((existingreqofevidence.Addresses != null) && (existingreqofevidence.Addresses.Count > 0))
                     {
                         var address = existingreqofevidence.Addresses.FirstOrDefault(a => string.Equals(a.Label, x.Label, StringComparison.InvariantCultureIgnoreCase));
                         if (address != null)
                         {
                             string id = address.Links.Self.Href.Replace(APIsuffix + meetingref + "/address/", string.Empty);
                             AddressDetails(id, address, ref x);
                         }
                     }
                 });
            }

        }
        /// <summary>
        /// AddressDetails
        /// </summary>
        /// <param name="id"></param>
        /// <param name="address"></param>
        /// <param name="x"></param>

        private void AddressDetails(string id, Global360AddressResponse address, ref Global360Address x)
        {
            if (!string.IsNullOrEmpty(id))
            {
                x.Id = id;
            }
            if (string.IsNullOrEmpty(x.AddressLine1))
            {
                x.AddressLine1 = address.AddressLine1;
            }
            if (string.IsNullOrEmpty(x.City))
            {
                x.City = address.City;
            }
            if (string.IsNullOrEmpty(x.AddressLine2))
            {
                x.AddressLine2 = address.AddressLine2;
            }

            if (string.IsNullOrEmpty(x.Region))
            {
                x.Region = address.Region;
            }

            if (string.IsNullOrEmpty(x.Postcode))
            {
                x.Postcode = address.Postcode;
            }

            if (string.IsNullOrEmpty(x.Country))
            {
                x.Country = address.Country;
            }
        }

        /// <summary>
        /// TemplatelistForRecord.
        /// </summary>
        /// <param name="userLogin">user login object</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connections string object.</param>
        /// <param name="parenttable">parenttable.</param>
        /// <param name="refernceid">refernceid.</param>
        /// <returns>Template schema.</returns>
        public Digital360Templates TemplatelistForRecord(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string parenttable, string refernceid)
        {
            string meetingref = Claims.Common.Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT MEETING_ID FROM CLAIMS_360_MAPPING WHERE RMA_REF_ID='" + refernceid + "' AND RMA_TABLE_ID=" + new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings).GetTableId(parenttable)));

            if (string.IsNullOrEmpty(meetingref))
            {
                throw new RMAppException(Globalization.GetString("Digital360.NoMeeting", userLogin.ClientId, userLogin.objUser.NlsCode.ToString()));
            }

            MeetingResponse meetingResponse = JsonConvert.DeserializeObject<MeetingResponse>(this.Call360API(userLogin, APIsuffix + meetingref, string.Empty, "GET", configuration, connectionStrings));
            return JsonConvert.DeserializeObject<Digital360Templates>(this.Call360API(userLogin, meetingResponse.Links.RequestForEvidence.Href, string.Empty, "OPTIONS", configuration, connectionStrings));

        }

        /// <summary>
        /// SaveTemplateConfiguration.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="template">Template object to be saved.</param>
        public void SaveTemplateConfiguration(UserLogin userLogin, Template template)
        {
            DbTransaction dbTransaction = null;
            DbWriter dbWriter;
            DbConnection objCon = null;
            try
            {

                objCon = DbFactory.GetDbConnection(userLogin.objRiskmasterDatabase.ConnectionString);
                objCon.Open();
                dbTransaction = objCon.BeginTransaction();
                if (template.TemplateId == 0)
                {
                    dbWriter = DbFactory.GetDbWriter(objCon);
                    dbWriter.Tables.Add("TEMPLATE_360_CONFIG");
                    dbWriter.Fields.Add("EXTERNAL_ID", template.ExternalId);
                    dbWriter.Fields.Add("TEMPLATE_NAME", template.Title);
                    dbWriter.Fields.Add("PARENT_NAME", template.ParentName);
                    int templateid = Utilities.GetNextUID(objCon, "TEMPLATE_360_CONFIG", dbTransaction, userLogin.ClientId);
                    dbWriter.Fields.Add("ROW_ID", templateid);
                    dbWriter.Execute(dbTransaction);
                    dbWriter.Reset(true);
                    template.TemplateId = templateid;
                }

                this.SaveTemplateMapping(objCon, template.Mapping, template.TemplateId, userLogin, dbTransaction);
                dbTransaction.Commit();
            }
            catch (Exception)
            {
                if (dbTransaction != null)
                {
                    dbTransaction.Rollback();
                }
                throw;
            }
            finally
            {
                if (dbTransaction != null)
                {
                    dbTransaction.Dispose();
                }
                if (objCon != null)
                {
                    objCon.Close();
                    objCon.Dispose();
                }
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
            List<Template> list;
            Template template;
            Link olink;
            Response<List<Template>> templateList;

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

        /// <summary>
        /// Get template information for specific template id.
        /// </summary>
        /// <param name="userLogin">user login object</param>
        /// <param name="templateid">Assure claims template id.</param>
        /// <returns>Template object.</returns>
        public Template GetTemplate(UserLogin userLogin, int templateid, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            Template template = new Template();
            TemplateMapping templateMapping;

            using (DbReader dbReader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM TEMPLATE_360_CONFIG WHERE ROW_ID=" + templateid))
            {
                if (dbReader.Read())
                {
                    template.TemplateId = dbReader.GetInt("ROW_ID");
                    template.ExternalId = dbReader.GetString("EXTERNAL_ID");
                    template.Title = dbReader.GetString("TEMPLATE_NAME");
                    template.ParentName = dbReader.GetString("PARENT_NAME");
                }
            }
            LocalCache localCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings);

            template.Mapping = new List<TemplateMapping>();
            if (template.TemplateId > 0)
            {
                using (DbReader dbReader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT GLOBAL360_MAPPING.*,GLOBAL360_DICTIONARY.FIELD_NAME FROM GLOBAL360_MAPPING INNER JOIN GLOBAL360_DICTIONARY ON GLOBAL360_MAPPING.FIELD_ID=GLOBAL360_DICTIONARY.FIELD_ID WHERE TEMPLATE_ID=" + template.TemplateId))
                {
                    while (dbReader.Read())
                    {
                        templateMapping = new TemplateMapping();
                        templateMapping.IsSupplemental = dbReader.GetBoolean("IS_SUPPLEMENTAL");
                        templateMapping.FieldId = dbReader.GetInt("FIELD_ID");
                        templateMapping.RowId = dbReader.GetInt("ROW_ID");
                        if (string.Equals(dbReader.GetString("LABEL"), "ATTACHMENT", StringComparison.InvariantCultureIgnoreCase))
                        {
                            Codes doctype = new Codes();
                            doctype.Id = Conversion.ConvertStrToInteger(dbReader.GetString("LABEL"));
                            doctype.ShortCode = localCache.GetShortCode(doctype.Id);
                            doctype.Desc = localCache.GetCodeDesc(doctype.Id);
                            templateMapping.Label = doctype;
                        }
                        else
                        {
                            templateMapping.Label = dbReader.GetString("LABEL");
                        }

                        string value = dbReader.GetString("DEFAULT_VALUE");

                        Codes mappingtype = new Codes();
                        mappingtype.Id = dbReader.GetInt("MAPPING_TYPE");
                        mappingtype.ShortCode = localCache.GetShortCode(mappingtype.Id);
                        mappingtype.Desc = localCache.GetCodeDesc(mappingtype.Id);
                        templateMapping.MappingType = mappingtype;

                        if (string.IsNullOrEmpty(value))
                        {
                            templateMapping.SelectedValue = dbReader.GetString("TEMPLATE_STEP");
                            templateMapping.UseDefault = false;
                        }
                        else
                        {
                            templateMapping.UseDefault = true;

                            templateMapping.SelectedValue = this.MapConfigurationMappedValue(templateMapping.FieldId, templateMapping.IsSupplemental, value, userLogin, localCache);
                        }
                        template.Mapping.Add(templateMapping);
                    }
                }
            }

            localCache.Dispose();
            return template;
        }

        /// <summary>
        /// delete template information for specific template id.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="templateid">Assure claims template id.</param>
        public void DeleteTemplate(UserLogin userLogin, int templateid)
        {
            DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, "DELETE  FROM TEMPLATE_360_CONFIG WHERE ROW_ID=" + templateid);
            DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, "DELETE  FROM GLOBAL360_MAPPING WHERE TEMPLATE_ID=" + templateid);
        }

        /// <summary>
        /// Get assure claim field list.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="tablename">event or claim.</param>
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connectionStrings object.</param>
        /// <returns>list of global 360 mapped fields.</returns>
        public List<AssureClaimFields> GetrmAFieldList(UserLogin userLogin, string tablename, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            AssureClaimFields assureClaimFields;
            List<AssureClaimFields> lstfiellist;
            LocalCache localCache;

            lstfiellist = new List<AssureClaimFields>();
            localCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings);
            using (DbReader objrdr = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM GLOBAL360_DICTIONARY WHERE PARENT_NAME='" + tablename.ToUpper() + "'"))
            {

                while (objrdr.Read())
                {
                    assureClaimFields = new AssureClaimFields();
                    assureClaimFields.IsSupplemental = false;
                    assureClaimFields.ChildObject = objrdr.GetBoolean("CHILD_OBJECT");
                    assureClaimFields.CodeTable = localCache.GetTableName(objrdr.GetInt("CODE_TABLE_ID"));
                    assureClaimFields.DisplayName = objrdr.GetString("DISPLAY_NAME");
                    assureClaimFields.FieldId = objrdr.GetInt("FIELD_ID");
                    assureClaimFields.ControlType = objrdr.GetString("CONTROL_TYPE");
                    assureClaimFields.Required = objrdr.GetBoolean("IS_REQUIRED");
                    lstfiellist.Add(assureClaimFields);
                }
            }

            using (DbReader objrdr = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='" + tablename.ToUpper() + "_SUPP' AND FIELD_TYPE IN (0,3,6,9,31) AND DELETE_FLAG<>-1"))
            {
                while (objrdr.Read())
                {
                    assureClaimFields = new AssureClaimFields();
                    if (objrdr.GetInt("FIELD_TYPE") == 6)
                    {
                        assureClaimFields.CodeTable = localCache.GetTableName(objrdr.GetInt("CODE_FILE_ID"));
                    }
                    else if (objrdr.GetInt("FIELD_TYPE") == 9)
                    {
                        assureClaimFields.CodeTable = "STATES";
                    }

                    assureClaimFields.IsSupplemental = true;
                    assureClaimFields.ChildObject = false;
                    assureClaimFields.DisplayName = objrdr.GetString("USER_PROMPT");
                    assureClaimFields.FieldId = objrdr.GetInt("FIELD_ID");
                    assureClaimFields.ControlType = this.GetFieldTypeForSupp(objrdr.GetInt("FIELD_TYPE"));
                    assureClaimFields.Required = objrdr.GetBoolean("REQUIRED_FLAG");
                    lstfiellist.Add(assureClaimFields);
                }
            }

            return lstfiellist;
        }



        /// <summary>
        /// GetContinuationID.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <returns>continuationID.</returns>
        public string GetContinuationID(UserLogin userLogin)
        {
            string sSql = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME= 'DIGITAL_360_CONT_ID'";
            string continuationID = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, sSql));
            return continuationID;
        }

        /// <summary>
        /// UpdateContinuationID.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="parmValue">parmValue.</param>
        public bool UpdateContinuationID(UserLogin userLogin, string parmValue)
        {
            DbWriter dbWriter = DbFactory.GetDbWriter(userLogin.objRiskmasterDatabase.ConnectionString);
            dbWriter.Tables.Add("PARMS_NAME_VALUE");
            dbWriter.Fields.Add("STR_PARM_VALUE", parmValue);
            dbWriter.Where.Add("PARM_NAME='DIGITAL_360_CONT_ID'");
            int ireturn = dbWriter.Execute();
            if (ireturn > 0)
            {
                return true;
            }
            return false;
        }


        private string GetFieldTypeForSupp(int fieldtype)
        {
            switch (fieldtype)
            {
                case 0:
                    return "TEXT";
                case 3:
                    return "DATE";
                case 6:
                case 9:
                    return "CODE";
                case 31:
                    return "CHECKBOX";

            }
            return string.Empty;
        }
        private void UpdateRecordinMeeting(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string rmaidentifier, string meetingid)
        {

            dynamic digital360Meeting = new ExpandoObject();
            digital360Meeting.externalId = rmaidentifier;
            string jsonstring = JsonConvert.SerializeObject(digital360Meeting);
            this.Call360API(userLogin, APIsuffix + meetingid, jsonstring, "PATCH", configuration, connectionStrings);
        }
        private void SaveClaimant(Global360MultiParamStruct multiparam, Global360Contact global360Contact, int recordid, int entityid, int eventid, string parentname)
        {
            dynamic claimant = new ExpandoObject();
            claimant.claimId = recordid;
            dynamic childobject = new ExpandoObject();
            childobject.id = entityid;
            claimant.claimantEid = childobject;
            dynamic entitydata;

            if (entityid > 0)
            {
                int claimantrowid = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(multiparam.userLogin.objRiskmasterDatabase.ConnectionString, "SELECT CLAIMANT_ROW_ID FROM CLAIMANT WHERE CLAIM_ID=" + recordid + " AND CLAIMANT_EID=" + entityid), multiparam.userLogin.ClientId);
                if (claimantrowid > 0)
                {
                    return;
                }

                entitydata = JsonConvert.DeserializeObject<dynamic>(CallrmAAPI(multiparam.userLogin, "PEOPLE/" + entityid, string.Empty, multiparam.request, multiparam.configuration, "GET"));
                claimant.claimantEntity = entitydata;
            }
            else
            {
                entitydata = new ExpandoObject();
                if (!string.IsNullOrEmpty(global360Contact.Name))
                {
                    if (global360Contact.Name.Split(' ').Length > 1)
                    {
                        entitydata.lastName = global360Contact.Name.Split(' ')[global360Contact.Name.Split(' ').Length - 1];
                        entitydata.firstName = global360Contact.Name.Substring(0, global360Contact.Name.LastIndexOf(' ') + 1);
                    }
                    else
                    {
                        entitydata.lastName = global360Contact.Name;
                    }
                }
                entitydata.abbreviation = entitydata.lastName;
                entitydata.emailAddress = global360Contact.Email;
                claimant.claimantEntity = entitydata;
            }
            dynamic sysexdata = new ExpandoObject();
            sysexdata.claimId = recordid;
            claimant.sysExData = sysexdata;
            this.logger.LogError("CallrmAAPI to save claimant");
            CallrmAAPI(multiparam.userLogin, "events/" + eventid + "/" + parentname + "/" + recordid + "/claimants/claimant", JsonConvert.SerializeObject(claimant), multiparam.request, multiparam.configuration, "POST");
        }
        private void SaveChildObject(Global360MultiParamStruct multiparam, MeetingResponse meetingResponse, int recordid, List<int> templateidlist)
        {
            int eventid ;
            if (multiparam.formane.Contains("CLAIM", StringComparison.InvariantCultureIgnoreCase))
            {
                eventid = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(multiparam.userLogin.objRiskmasterDatabase.ConnectionString, "SELECT EVENT_ID FROM CLAIM WHERE CLAIM_ID=" + recordid), multiparam.userLogin.ClientId);
            }
            else
            {
                eventid = recordid;
            }
            if (meetingResponse.Data.Contacts.Count > 0)
            {
                this.logger.LogError("meetingResponse.Data.Contacts.Count" + meetingResponse.Data.Contacts.Count);
                string duplicationcriteria = RMConfigurationManager.GetAppSetting(multiparam.configuration, "360EntityDuplicationCriteria", multiparam.userLogin.ClientId);
                foreach (int templateid in templateidlist)
                {
                    using (DataSet dataset = DbFactory.GetDataSet(multiparam.userLogin.objRiskmasterDatabase.ConnectionString, "SELECT GLOBAL360_DICTIONARY.FIELD_NAME, GLOBAL360_MAPPING.LABEL FROM GLOBAL360_MAPPING INNER JOIN GLOBAL360_DICTIONARY ON GLOBAL360_MAPPING.FIELD_ID=GLOBAL360_DICTIONARY.FIELD_ID  WHERE GLOBAL360_DICTIONARY.CHILD_OBJECT<>0 AND GLOBAL360_DICTIONARY.CHILD_OBJECT IS NOT NULL  AND  GLOBAL360_MAPPING.TEMPLATE_ID=" + templateid + " AND GLOBAL360_MAPPING.MAPPING_TYPE=" + multiparam.localCache.GetCodeId("CON", "360GLOBALNET_MAPPING_TYPE"), multiparam.userLogin.ClientId))
                    {
                        if (dataset.Tables != null && dataset.Tables.Count > 0)
                        {
                            this.logger.LogError("UpdateClaimantAndPiObject");
                            UpdateClaimantAndPiObject(dataset, meetingResponse, eventid, recordid, multiparam.formane, duplicationcriteria, multiparam);
                        }
                    }
                }
            }
        }

        private void UpdateClaimantAndPiObject(DataSet dataset, MeetingResponse meetingResponse, int eventid, int recordid, string parentname, string duplicationcriteria, Global360MultiParamStruct multiparam)
        {

            foreach (DataRow dataRow in dataset.Tables[0].Rows)
            {
                string label = dataRow["LABEL"].ToString();
                string fieldname = dataRow["FIELD_NAME"].ToString();
                this.logger.LogError("label:-" + label + " FieldName:-" + fieldname);


                Global360Contact global360Contact = meetingResponse.Data.Contacts.FirstOrDefault<Global360Contact>(x => string.Equals(x.Label, label, StringComparison.InvariantCultureIgnoreCase));
                if (global360Contact != null)
                {
                    int entityid = 0;
                    if (!String.IsNullOrEmpty(duplicationcriteria))
                    {
                        entityid = GetDuplicateEntity(global360Contact, multiparam.userLogin, duplicationcriteria);
                    }
                    switch (fieldname.ToUpper())
                    {
                        case "CLAIMANT":
                            if (parentname.Contains("CLAIM", StringComparison.InvariantCultureIgnoreCase))
                            {
                                this.logger.LogError("SaveClaimant");
                                SaveClaimant(multiparam, global360Contact, recordid, entityid, eventid, parentname);
                            }
                            break;
                        case "PI":
                            SavePiObject(multiparam, global360Contact, recordid, parentname, eventid, entityid);
                            break;
                    }
                }
            }
        }
        private void SavePiObject(Global360MultiParamStruct multiparam, Global360Contact global360Contact, int recordid, string parentname, int eventid, int entityid)
        {
            dynamic objpi = new ExpandoObject();

            if (parentname.Contains("CLAIM", StringComparison.InvariantCultureIgnoreCase))
            {
                objpi.parentTableName = "CLAIM";
            }
            else if (parentname.Equals("EVENT", StringComparison.InvariantCultureIgnoreCase))
            {
                objpi.parentTableName = "EVENT";
            }
            else
            {
                return;
            }

            objpi.parentRowId = recordid;
            objpi.eventId = eventid;
            dynamic childobject = new ExpandoObject();
            childobject.id = entityid;
            objpi.piEid = childobject;
            dynamic entitydata;
            dynamic sysexdata = new ExpandoObject();
            if (entityid > 0)
            {
                int pirowid = SetPiRowId(parentname, multiparam, recordid, entityid);
                if (pirowid > 0)
                {
                    return;
                }
                entitydata = JsonConvert.DeserializeObject<dynamic>(CallrmAAPI(multiparam.userLogin, "PEOPLE/" + entityid, string.Empty, multiparam.request, multiparam.configuration, "GET"));
                objpi.piEntity = entitydata;
            }
            else
            {
                entitydata = new ExpandoObject();
                if (!string.IsNullOrEmpty(global360Contact.Name))
                {
                    if (global360Contact.Name.Split(' ').Length > 1)
                    {
                        entitydata.lastName = global360Contact.Name.Split(' ')[global360Contact.Name.Split(' ').Length - 1];
                        entitydata.firstName = global360Contact.Name.Substring(0, global360Contact.Name.LastIndexOf(' ') + 1);
                    }
                    else
                    {
                        entitydata.lastName = global360Contact.Name;
                    }
                }
                entitydata.abbreviation = entitydata.lastName;
                entitydata.emailAddress = global360Contact.Email;
                objpi.claimantEntity = entitydata;
            }

            sysexdata.EntityXTableID = multiparam.localCache.GetTableId("OTHER_PEOPLE");

            objpi.sysExData = sysexdata;

            CallrmAAPI(multiparam.userLogin, parentname + "/" + recordid + "/piother", JsonConvert.SerializeObject(objpi), multiparam.request, multiparam.configuration, "POST");
        }

        private int SetPiRowId(string parentname, Global360MultiParamStruct multiparam, int recordid, int entityid)
        {
            int pirowid = 0;
            if (parentname.Contains("CLAIM", StringComparison.InvariantCultureIgnoreCase))
            {
                pirowid = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(multiparam.userLogin.objRiskmasterDatabase.ConnectionString, "SELECT PI_ROW_ID FROM PERSON_INVOLVED WHERE PARENT_ROW_ID=" + recordid + " AND PARENT_TABLE_NAME ='CLAIM'  AND PI_ROW_ID=" + entityid), multiparam.userLogin.ClientId);
            }
            else if (parentname.Equals("EVENT", StringComparison.InvariantCultureIgnoreCase))
            {
                pirowid = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(multiparam.userLogin.objRiskmasterDatabase.ConnectionString, "SELECT PI_ROW_ID FROM PERSON_INVOLVED WHERE PARENT_ROW_ID=" + recordid + " AND PARENT_TABLE_NAME ='EVENT'  AND PI_ROW_ID=" + entityid), multiparam.userLogin.ClientId);
            }

            return pirowid;
        }
        private void AddChildProperty(ExpandoObject expando, string propertyName, string sparentPropertyName, object propertyValue, bool isupplemental)
        {
            var expandoDict = expando as IDictionary<string, object>;
            if (!isupplemental)
            {
                AddChildPropertyIfNotSupp(ref expandoDict, sparentPropertyName, propertyValue, isupplemental, propertyName);
            }
            else
            {
                dynamic tmpSupplemental = new ExpandoObject();
                tmpSupplemental.FieldName = propertyName;
                tmpSupplemental.Value = propertyValue;
                if (expandoDict.ContainsKey("supplementals"))
                {
                    List<dynamic> objlistDic = expandoDict["supplementals"] as List<dynamic>;
                    objlistDic.Add(tmpSupplemental);
                    expandoDict["supplementals"] = objlistDic;
                }
                else
                {
                    if (!string.IsNullOrEmpty(propertyName))
                    {
                        List<dynamic> objList = new List<dynamic>();
                        objList.Add(tmpSupplemental);
                        expandoDict.Add("supplementals", objList);
                    }
                    else
                        expandoDict.Add(sparentPropertyName, tmpSupplemental);
                }
            }
        }

        private void AddChildPropertyIfNotSupp(ref IDictionary<string, object> expandoDict, string sparentPropertyName, object propertyValue, bool isupplemental, string propertyName)
        {
            if (sparentPropertyName.Contains('.'))
            {
                if (sparentPropertyName.Split('.').Length > 1)
                {
                    string stempPropertyName = sparentPropertyName.Substring(sparentPropertyName.IndexOf('.') + 1);
                    dynamic tempexpando = new ExpandoObject();
                    bool bproperExists = false;
                    if (expandoDict.ContainsKey(sparentPropertyName.Split('.')[0]))
                    {
                        bproperExists = true;
                        tempexpando = expandoDict[sparentPropertyName.Split('.')[0]];
                    }
                    AddChildProperty(tempexpando, propertyName, stempPropertyName, propertyValue, isupplemental);
                    if (!bproperExists)
                        expandoDict.Add(sparentPropertyName.Split('.')[0], tempexpando);
                }
            }
            else
            {
                SinglePropertyNameExists(ref expandoDict, sparentPropertyName, propertyValue, isupplemental, propertyName);

            }
        }

        private void SinglePropertyNameExists(ref IDictionary<string, object> expandoDict, string sparentPropertyName, object propertyValue, bool isupplemental, string propertyName)
        {
            if (!string.IsNullOrEmpty(sparentPropertyName))
            {

                if (expandoDict.ContainsKey(sparentPropertyName))
                {
                    dynamic objtempexpando = expandoDict[sparentPropertyName];

                    AddChildProperty(objtempexpando as ExpandoObject, propertyName, string.Empty, propertyValue, isupplemental);
                }
                else
                {
                    dynamic tempexpando = new ExpandoObject();

                    var tempexpandodict = tempexpando as IDictionary<string, object>;
                    tempexpandodict.Add(propertyName, propertyValue);

                    expandoDict.Add(sparentPropertyName, tempexpando);
                }
            }
            else
            {
                if (expandoDict.ContainsKey(propertyName))
                    expandoDict[propertyName] = propertyValue;
                else
                    expandoDict.Add(propertyName, propertyValue);
            }
        }
        private void CreatermAInputObject(Global360MultiParamStruct multiparam, int templateid, Dictionary<string, Tuple<string, string>> objtemplatesteps, ExpandoObject rowObj)
        {
            using (DataSet dataset = DbFactory.GetDataSet(multiparam.userLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM GLOBAL360_MAPPING WHERE TEMPLATE_ID=" + templateid, multiparam.userLogin.ClientId))
            {
                if ((dataset != null) && (dataset.Tables.Count > 0) && (dataset.Tables[0] != null))
                {
                    DataTable dataTable = dataset.Tables[0];

                    foreach (DataRow dataRow in dataTable.Rows)
                    {
                        string value = dataRow["DEFAULT_VALUE"].ToString();
                        string ctltype = string.Empty;
                        string jsonref = string.Empty;
                        string templatestep = dataRow["TEMPLATE_STEP"].ToString();
                        string label = dataRow["LABEL"].ToString();
                        object propertyvalue;
                        int codetable = 0;
                        bool childobject = false;
                        string parentname = string.Empty;

                        this.SetParameters(dataRow, multiparam, ref ctltype, ref jsonref, ref codetable, ref childobject, ref parentname);

                        if (childobject)
                        {
                            continue;
                        }

                        if (string.IsNullOrEmpty(value))
                        {
                            propertyvalue = !string.IsNullOrEmpty(templatestep) ? this.SetPropertyValue(templatestep, objtemplatesteps, label, multiparam, ctltype, codetable) : string.Empty;
                        }

                        else
                        {
                            propertyvalue = this.GetPropertyValue(multiparam, value, ctltype, true, codetable);
                        }

                        this.AddChildProperty(rowObj, jsonref, parentname, propertyvalue, Conversion.ConvertObjToBool(dataRow["IS_SUPPLEMENTAL"], multiparam.userLogin.ClientId));
                    }
                }
            }
        }

        private void SetParameters(DataRow dataRow, Global360MultiParamStruct multiparam, ref string ctltype,ref string jsonref,ref int codetable,ref bool childobject,ref string parentname)
        {
            if (Conversion.ConvertObjToBool(dataRow["IS_SUPPLEMENTAL"], multiparam.userLogin.ClientId))
            {
                using (DbReader dbreader = DbFactory.GetDbReader(multiparam.userLogin.objRiskmasterDatabase.ConnectionString, "SELECT CODE_FILE_ID,FIELD_TYPE,SYS_FIELD_NAME FROM SUPP_DICTIONARY WHERE FIELD_ID=" + Conversion.ConvertObjToInt(dataRow["FIELD_ID"], multiparam.userLogin.ClientId)))
                {
                    if (dbreader.Read())
                    {
                        ctltype = this.GetFieldTypeForSupp(dbreader.GetInt("FIELD_TYPE"));
                        jsonref = dbreader.GetString("SYS_FIELD_NAME");
                        codetable = dbreader.GetInt("CODE_FILE_ID");
                    }
                }
            }
            else
            {
                using (DbReader dbreader = DbFactory.GetDbReader(multiparam.userLogin.objRiskmasterDatabase.ConnectionString, "SELECT CHILD_OBJECT,CODE_TABLE_ID,JSON_REF,CONTROL_TYPE FROM GLOBAL360_DICTIONARY WHERE FIELD_ID=" + Conversion.ConvertObjToInt(dataRow["FIELD_ID"], multiparam.userLogin.ClientId)))
                {
                    if (dbreader.Read())
                    {
                        childobject = dbreader.GetBoolean("CHILD_OBJECT");
                        ctltype = dbreader.GetString("CONTROL_TYPE");
                        jsonref = dbreader.GetString("JSON_REF");
                        codetable = dbreader.GetInt("CODE_TABLE_ID");
                    }

                }
                if (jsonref.Contains("."))
                {
                    parentname = jsonref.Substring(0, jsonref.LastIndexOf('.') + 1);
                    jsonref = jsonref.Replace(parentname, string.Empty);
                }
            }
        }

        private object SetPropertyValue(string templatestep, Dictionary<string, Tuple<string, string>> objtemplatesteps, string label, Global360MultiParamStruct multiparam, string ctltype, int codetable)
        {
            object propertyvalue;
            
                if (objtemplatesteps.ContainsKey(templatestep))
                {
                    if (!string.IsNullOrEmpty(label))
                    {
                        switch (objtemplatesteps[templatestep].Item1.ToLower())
                        {
                            case "location":
                            case "form":
                                Dictionary<string, string> valuePairs = JsonConvert.DeserializeObject<Dictionary<string, string>>(objtemplatesteps[templatestep].Item2);

                                if (valuePairs.ContainsKey(label))
                                {
                                    propertyvalue = this.GetPropertyValue(multiparam, valuePairs[label], ctltype, false, codetable);
                                }
                                else
                                {
                                    propertyvalue = string.Empty;
                                }
                                break;
                            default:
                                propertyvalue = string.Empty;
                                break;
                        }
                    }
                    else
                    {
                        string templatestepvalue = objtemplatesteps[templatestep].Item2;
                        propertyvalue = this.GetPropertyValue(multiparam, templatestepvalue, ctltype, false, codetable);
                    }
                }
                else
                {
                    propertyvalue = string.Empty;
                }
            
            return propertyvalue;
        }

        private object GetPropertyValue(Global360MultiParamStruct multiparam, string spropertyvalue, string type, bool defaultvalue, int tableid)
        {
            switch (type.ToUpper())
            {

                case "TIME":
                    if (defaultvalue)
                    {
                        string timeshort = Conversion.ToDbDateTime(Conversion.GetOverRideDate(multiparam.userLogin.ClientId, multiparam.configuration, multiparam.connectionStrings));
                        return Conversion.GetUITime(timeshort, multiparam.userLogin.objUser.NlsCode.ToString(), multiparam.userLogin.ClientId, multiparam.configuration, multiparam.connectionStrings);
                    }
                    else
                    {
                        string stime = GetTime(spropertyvalue);
                        if (!string.IsNullOrEmpty(stime))
                        {

                            string hour = stime.Split(':')[0];
                            string minute = stime.Split(':')[1];
                            return Conversion.GetUITime(hour + minute + "00", multiparam.userLogin.objUser.NlsCode.ToString(), multiparam.userLogin.ClientId, multiparam.configuration, multiparam.connectionStrings);
                        }
                    }
                    break;
                case "DATE":
                    if (defaultvalue)
                    {
                        string dateshort = Conversion.ToDbDateTime(Conversion.GetOverRideDate(multiparam.userLogin.ClientId, multiparam.configuration, multiparam.connectionStrings));
                        return Conversion.GetUIDate(dateshort, multiparam.userLogin.objUser.NlsCode.ToString(), multiparam.userLogin.ClientId, multiparam.configuration, multiparam.connectionStrings);
                    }
                    else if(!string.IsNullOrEmpty(spropertyvalue.Split(" ")[0]))
                    {
                        string year = spropertyvalue.Split(" ")[0].Split('-')[0];
                        string month = spropertyvalue.Split(" ")[0].Split('-')[1];
                        string day = spropertyvalue.Split(" ")[0].Split('-')[2];
                        return Conversion.GetUIDate(year + month + day, multiparam.userLogin.objUser.NlsCode.ToString(), multiparam.userLogin.ClientId, multiparam.configuration, multiparam.connectionStrings);
                        
                    }
                    break;
                case "CODE":
                    if (defaultvalue)
                    {
                        dynamic codes = new ExpandoObject();
                        codes.id = Conversion.ConvertStrToInteger(spropertyvalue);
                        codes.desc = string.Empty;
                        codes.ShortCode = multiparam.localCache.GetShortCode(codes.id);
                        return codes;
                    }
                    else
                    {
                        dynamic codes = new ExpandoObject();
                        codes.id = GetCodeIdfromDesc(spropertyvalue, tableid, multiparam.userLogin);
                        codes.desc = string.Empty;
                        codes.ShortCode = multiparam.localCache.GetShortCode(codes.id);
                        return codes;
                    }
                case "ORGHIERARCHY":
                    dynamic orgheirarchy = new ExpandoObject();
                    orgheirarchy.id = Conversion.ConvertStrToInteger(spropertyvalue);
                    orgheirarchy.desc = string.Empty;
                    return orgheirarchy;
                    
                case "INT":

                    if (!string.IsNullOrEmpty(spropertyvalue))
                    {
                        return Convert.ToInt32(spropertyvalue);
                    }

                    break;

                default:
                    return spropertyvalue;
            }
            return null;
        }

        private string GetTime(string spropertyvalue)
        {
            if (spropertyvalue.Split(" ").Length == 2)
            {
                return spropertyvalue.Split(" ")[1];
            }
            else
            {
                return spropertyvalue;
            }
        }

        private void GetGlobalNetAttachment(Global360MultiParamStruct multiparam, List<Tuple<string, string, string>> attachmentlinks, int recorid)
        {
            foreach (Tuple<string, string, string> attachment in attachmentlinks)
            {
                byte[] attachedcontent = this.Call360API(multiparam.userLogin, attachment.Item2, string.Empty, "GET", multiparam.configuration, multiparam.connectionStrings, true);
                GlobalNetAttachment globalNetAttachment = JsonConvert.DeserializeObject<GlobalNetAttachment>(this.Call360API(multiparam.userLogin, attachment.Item2, string.Empty, "GET", multiparam.configuration, multiparam.connectionStrings, false));
                DocumentForm documentForm = new DocumentForm();
                documentForm.Title = globalNetAttachment.OriginalFilename;
                documentForm.AttachRecordId = recorid;
                documentForm.FileSizelst = attachedcontent.Length.ToString();
                documentForm.ParentName = multiparam.formane;
                documentForm.AttachTable = GetAttachmenttable(multiparam.formane);
                documentForm.PsId = GetParentSecurityId(multiparam.formane);
                documentForm.ScreenFlag = string.Empty;
                documentForm.FolderId = "0";
                documentForm.TypeId = attachment.Item3;
                documentForm.TypeDesc = multiparam.localCache.GetCodeDesc(Conversion.ConvertStrToInteger(attachment.Item3));
                UploadAttachmentAsync(attachedcontent, multiparam.configuration, multiparam.request, multiparam.userLogin, multiparam.connectionStrings, documentForm, globalNetAttachment.MimeType);
            }
        }
        private int GetParentSecurityId(string formname)
        {
            switch (formname.ToUpper())
            {
                case "CLAIMGC":
                    return 150;
                case "CLAIMWC":
                    return 3000;
                case "CLAIMLC":
                    return 4800000;
                case "CLAIMDI":
                    return 60000;
                case "CLAIMHC":
                    return 4700000;
                case "CLAIMPC":
                    return 40000;
                case "CLAIMVA":
                    return 6000;
                case "EVENT":
                    return 11000;
                default:
                    return 0;
            }
        }

        private string GetAttachmenttable(string formname)
        {
            switch (formname.ToUpper())
            {
                case "CLAIMGC":
                case "CLAIMWC":
                case "CLAIMLC":
                case "CLAIMDI":
                case "CLAIMHC":
                case "CLAIMPC":
                case "CLAIMVA":
                    return "CLAIM";
                case "EVENT":
                    return "EVENT";
                default:
                    return string.Empty;
            }
        }

        private string RmAAttachmentAPI(byte[] data, UserLogin userLogin, HttpRequest request, IConfiguration configuration, string contentType, string strReportName, string strCurrentDateTime)
        {
            var webClient = new WebClient();
            string address = string.Empty;
            try
            {
                string boundary = "------------------------" + DateTime.Now.Ticks.ToString("x");
                webClient.Headers.Add("Content-Type", "multipart/form-data; boundary=" + boundary);
                webClient.Headers.Add("clientId", RMCryptography.EncryptString(userLogin.ClientId.ToString()));
                webClient.Headers.Add("X-File-Identifier", strReportName + "$^$" + strCurrentDateTime);
                webClient.Headers.Add("Accept", "application/json, text/javascript, */*; q=0.01");
                webClient.Headers.Add("X-Requested-With", "XMLHttpRequest");
                webClient.Headers.Add("Accept-Encoding", "gzip, deflate, br");
                webClient.Headers.Add("Authorization", "bearer " + request.Headers["Authorization"].ToString());
                var fileData = webClient.Encoding.GetString(data);
                var package = string.Format("--{0}\r\nContent-Disposition: form-data; name=\"file\"; filename=\"{1}\"\r\nContent-Type: {2}\r\n\r\n{3}\r\n--{0}--\r\n", boundary, strReportName, contentType, fileData);
                var nfile = webClient.Encoding.GetBytes(package);
                string baseUrl = configuration.GetValue<string>("BaseUrl");
                if (baseUrl.EndsWith("/"))
                    address = baseUrl + "riskmasterapi/upload";
                else
                    address = baseUrl + "/riskmasterapi/upload";
                this.logger.LogError("RmAAttachmentAPI address:-" + address);
                byte[] resp = webClient.UploadData(address , "POST", nfile);
                this.logger.LogError("upload image in riskmaster api");
                string response = Encoding.ASCII.GetString(resp);
                return response;
            }
            finally
            {
                if (webClient != null)
                {
                    webClient.Dispose();
                }
            }

        }
        private void UploadAttachmentAsync(byte[] data, IConfiguration configuration, HttpRequest request, UserLogin userlogin, ConnectionStrings connectionStrings, DocumentForm documentForm, string mimetype)
        {
            this.logger.LogError("UploadAttachmentAsync");
            string currentdttm = Claims.Common.Conversion.GetOverRideDate(userlogin.ClientId, configuration, connectionStrings).ToString("yyyyMMddhhmmtt");
            string response = RmAAttachmentAPI(data, userlogin, request, configuration, mimetype, documentForm.Title, currentdttm);

            if (!string.IsNullOrEmpty(response))
            {
                documentForm.DocumentAttachmentlst = documentForm.Title;
                documentForm.DocumentIdentifierList = documentForm.Title + "$^$" + currentdttm;
                this.logger.LogError("CallrmAAPI for attachments");
                CallrmAAPI(userlogin, "attachments?FormName=" + documentForm.ParentName, JsonConvert.SerializeObject(documentForm), request, configuration, "POST");
            }
        }

        private dynamic Call360API(UserLogin userLogin, string apiurl, string sJsonString, string httpVerb, IConfiguration configuration, ConnectionStrings connectionStrings, bool attachment = false)
        {
            using (HttpClient client = new HttpClient())
            {
                SysSettings sysSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings);
                client.BaseAddress = new Uri(sysSettings.Digital360Url + apiurl);
                if (attachment)
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/octet-stream"));
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("SV1", sysSettings.Digital360Token);
                string urlParameters = string.Empty;
                HttpResponseMessage response = new HttpResponseMessage();

                switch (httpVerb)
                {
                    case "GET":
                        response = client.GetAsync(urlParameters).Result;
                        break;
                    case "POST":
                        response = client.PostAsync(urlParameters, new StringContent(sJsonString, Encoding.UTF8, "application/json")).Result;
                        break;
                    case "PATCH":
                        response = client.PatchAsync(urlParameters, new StringContent(sJsonString, Encoding.UTF8, "application/json")).Result;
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
                    if (attachment)
                    {
                        return response.Content.ReadAsByteArrayAsync().Result;
                    }
                    else
                    {
                        return response.Content.ReadAsStringAsync().Result;
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(response.Content.ReadAsStringAsync().Result))
                    {
                        if (response.StatusCode == HttpStatusCode.Forbidden)
                        {
                            throw new RMAppException(Globalization.GetString("Digital360.InValidAuthKey", userLogin.ClientId, userLogin.objUser.NlsCode.ToString()));
                        }
                        else
                        {
                            throw new RMAppException(Globalization.GetString("Digital360.BadRequest", userLogin.ClientId, userLogin.objUser.NlsCode.ToString()));
                        }
                    }
                    else
                    {
                        Digital360ErrorMessage digital360ErrorMessage = JsonConvert.DeserializeObject<Digital360ErrorMessage>(response.Content.ReadAsStringAsync().Result);

                        throw new RMAppException(digital360ErrorMessage.Message);
                    }
                }
            }
        }

        private string CallrmAAPI(UserLogin userLogin, string value, string sJsonString, HttpRequest request, IConfiguration configuration, string httpverb)
        {
            using (HttpClient client = new HttpClient())
            {
                string baseUrl = configuration.GetValue<string>("BaseUrl");
                if (baseUrl.EndsWith("/"))
                  client.BaseAddress = new Uri(configuration.GetValue<string>("BaseUrl") + "riskmasterapi/" + value);
                else
                    client.BaseAddress = new Uri(configuration.GetValue<string>("BaseUrl") + "/riskmasterapi/" + value);
                this.logger.LogError("Base Address:- " + client.BaseAddress.ToString());
                client.DefaultRequestHeaders.Add("Authorization", request.Headers["Authorization"].ToString());
                this.logger.LogError("Token:- " +request.Headers["Authorization"].ToString());
               client.DefaultRequestHeaders.Add("ClientId", RMCryptography.EncryptString(userLogin.ClientId.ToString()));
                string urlParameters = string.Empty;
                HttpResponseMessage response = new HttpResponseMessage();
                switch (httpverb.ToUpper())
                {
                    case "GET":
                        response = client.GetAsync(urlParameters).Result;
                        break;
                    case "POST":
                        response = client.PostAsync(urlParameters, new StringContent(sJsonString, Encoding.UTF8, "application/json")).Result;
                        break;
                }


                if ((response.StatusCode == HttpStatusCode.OK) || (response.StatusCode == HttpStatusCode.Created))
                {
                    try
                    {
                        ApiMessage ErrorMessage = JsonConvert.DeserializeObject<ApiMessage>(response.Content.ReadAsStringAsync().Result);
                        if ((ErrorMessage != null) && (ErrorMessage.Type == MessageType.ERROR))
                        {
                            throw new RMAppException(ErrorMessage.Message);
                        }
                        return response.Content.ReadAsStringAsync().Result;
                    }
                    catch (Exception)
                    {
                        return response.Content.ReadAsStringAsync().Result;
                    }
                }
                else
                {
                    throw new RMAppException(response.Content.ReadAsStringAsync().Result);
                }
            }
        }
        private void MaprmA360Record(UserLogin userLogin, string meetingid, string rmaref, int tableid, bool importedsuccessfully, int RowId = 0, bool bDummyMeeting = false)
        {
            DbWriter dbWriter = DbFactory.GetDbWriter(userLogin.objRiskmasterDatabase.ConnectionString);
            dbWriter.Tables.Add("CLAIMS_360_MAPPING");
            dbWriter.Fields.Add("RMA_REF_ID", rmaref);
            dbWriter.Fields.Add("MEETING_ID", meetingid);
            dbWriter.Fields.Add("RMA_TABLE_ID", tableid);
            dbWriter.Fields.Add("DUMMY_MEETING", Conversion.ConvertBoolToInt(bDummyMeeting, userLogin.ClientId));
            dbWriter.Fields.Add("IS_IMPORTED", Conversion.ConvertBoolToInt(importedsuccessfully, userLogin.ClientId));
            if (RowId > 0)
            {
                dbWriter.Where.Add("ROW_ID=" + RowId);
            }
            else
            {
                dbWriter.Fields.Add("ROW_ID", Utilities.GetNextUID(userLogin.objRiskmasterDatabase.ConnectionString, "CLAIMS_360_MAPPING", userLogin.ClientId));
            }
            dbWriter.Execute();
        }
        private string GetConfigurationMappedValue(int fieldid, bool supplemenal, dynamic value, UserLogin userLogin)
        {
            string sfieldtype;
            if (supplemenal)
            {
                int fieldtype = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT FIELD_TYPE FROM SUPP_DICTIONARY WHERE FIELD_ID=" + fieldid), userLogin.ClientId);
                sfieldtype = this.GetFieldTypeForSupp(fieldtype);
            }
            else
            {
                sfieldtype = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT CONTROL_TYPE FROM GLOBAL360_DICTIONARY WHERE FIELD_ID=" + fieldid));
            }

            switch (sfieldtype.ToUpper())
            {
                case "DATE":
                case "TIME":
                    return "true";
                case "ORGHIERARCHY":
                case "CODE":
                    return value.id;
                default:
                    return Conversion.ConvertObjToStr(value);
            }
        }

        private object MapConfigurationMappedValue(int fieldid, bool supplemenal, string value, UserLogin userLogin, LocalCache localCache)
        {
            string sfieldtype;
            if (supplemenal)
            {
                int fieldtype = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT FIELD_TYPE FROM SUPP_DICTIONARY WHERE FIELD_ID=" + fieldid), userLogin.ClientId);
                sfieldtype = this.GetFieldTypeForSupp(fieldtype);
            }
            else
            {
                sfieldtype = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT CONTROL_TYPE FROM GLOBAL360_DICTIONARY WHERE FIELD_ID=" + fieldid));
            }

            switch (sfieldtype.ToUpper())
            {
                case "ORGHIERARCHY":
                    Codes department = new Codes();
                    department.Id = Conversion.ConvertStrToInteger(value);
                    department.ShortCode = localCache.GetEntityAbbreviation(department.Id);
                    department.Desc = localCache.GetEntityLastName(department.Id);
                    return department;
                case "CODE":
                    Codes codes = new Codes();
                    codes.Id = Conversion.ConvertStrToInteger(value);
                    codes.ShortCode = localCache.GetShortCode(codes.Id);
                    codes.Desc = localCache.GetCodeDesc(codes.Id, userLogin.objUser.NlsCode);
                    return codes;
                case "CHECKBOX":
                    return Conversion.ConvertStrToBool(value);
                case "DATE":
                case "TIME":
                    return string.Empty;
                default:
                    return value;
            }
        }

        private void SaveTemplateMapping(DbConnection objCon, List<TemplateMapping> mappinglist, int templateid, UserLogin userLogin, DbTransaction dbtrans)
        {
            if (templateid > 0)
            {
                string sql = "DELETE FROM GLOBAL360_MAPPING WHERE TEMPLATE_ID = " + templateid;
                objCon.ExecuteNonQuery(sql, dbtrans);
            }


            foreach (TemplateMapping templateMapping in mappinglist)
            {
                DbWriter dbWriter = DbFactory.GetDbWriter(objCon);
                dbWriter.Tables.Add("GLOBAL360_MAPPING");
                dbWriter.Fields.Add("FIELD_ID", templateMapping.FieldId);

                dbWriter.Fields.Add("LABEL", templateMapping.Label);
                dbWriter.Fields.Add("MAPPING_TYPE", templateMapping.MappingType.Id);
                dbWriter.Fields.Add("IS_SUPPLEMENTAL", Conversion.ConvertBoolToInt(templateMapping.IsSupplemental, userLogin.ClientId));
                dbWriter.Fields.Add("TEMPLATE_ID", templateid);
                if (templateMapping.UseDefault)
                {
                    dbWriter.Fields.Add("DEFAULT_VALUE", this.GetConfigurationMappedValue(templateMapping.FieldId, templateMapping.IsSupplemental, templateMapping.SelectedValue, userLogin));
                }
                else
                {
                    dbWriter.Fields.Add("TEMPLATE_STEP", templateMapping.SelectedValue);
                }

                dbWriter.Fields.Add("ROW_ID", Utilities.GetNextUID(objCon, "GLOBAL360_MAPPING", dbtrans, userLogin.ClientId));
                dbWriter.Execute(dbtrans);
                dbWriter.Reset(true);
            }
        }
        private int GetCodeIdfromDesc(string codedesc, int tableid, UserLogin userLogin)
        {
            int CodeId = 0;
            string SQL = String.Format(@"SELECT CODES.CODE_ID  FROM CODES_TEXT INNER JOIN CODES ON CODES.CODE_ID=CODES_TEXT.CODE_ID WHERE CODES.TABLE_ID={0} AND UPPER(CODES_TEXT.CODE_DESC) = '{1}'", tableid, codedesc.ToUpper().TrimEnd().TrimStart());
            CodeId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, SQL), userLogin.ClientId);
            return CodeId;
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

        private int GetDuplicateEntity(Global360Contact contact, UserLogin userLogin, string duplicationcriteria)
        {

            StringBuilder whereclause = new StringBuilder();
            foreach (string criteria in duplicationcriteria.Split(','))
            {
                switch (criteria.ToUpper())
                {
                    case "NAME":
                        if (!string.IsNullOrEmpty(contact.Name))
                        {
                            SetWhereClause(contact, ref whereclause);
                        }
                        break;
                    case "EMAIL":
                        if (!string.IsNullOrEmpty(contact.Email))
                        {
                            if (whereclause.Length == 0)
                            {
                                whereclause.Append(" ENTITY.EMAIL_ADDRESS ='" + contact.Email + "'");

                            }
                            else
                            {
                                whereclause.Append(" AND ENTITY.EMAIL_ADDRESS ='" + contact.Email + "'");
                            }
                        }
                        break;
                }
            }
            if (whereclause.Length != 0)
            {
                return Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT ENTITY_ID FROM ENTITY WHERE " + whereclause), userLogin.ClientId);
            }
            return 0;
        }

        private void SetWhereClause(Global360Contact contact, ref StringBuilder whereclause)
        {
            if (contact.Name.Split(' ').Length > 1)
            {
                if (whereclause.Length == 0)
                {
                    whereclause.Append(" LAST_NAME ='" + contact.Name.Split(' ')[contact.Name.Split(' ').Length - 1] + "'");
                }
                else
                {
                    whereclause.Append(" ENTITY.LAST_NAME ='" + contact.Name.Split(' ')[contact.Name.Split(' ').Length - 1] + "'");
                }

                whereclause.Append(" AND ENTITY.FIRST_NAME ='" + contact.Name.Substring(0, contact.Name.LastIndexOf(' ') + 1) + "'");
            }
            else
            {
                if (whereclause.Length == 0)
                {
                    whereclause.Append(" ENTITY.LAST_NAME ='" + contact.Name + "'");

                }
                else
                {
                    whereclause.Append(" AND ENTITY.LAST_NAME ='" + contact.Name + "'");
                }
            }
        }

    }
}