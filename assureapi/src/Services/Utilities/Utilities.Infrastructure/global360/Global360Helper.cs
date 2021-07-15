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
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Utilities.Application;
    using Utilities.Application.Models.Global360;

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
        /// MultiParamStruct
        /// </summary>
        struct MultiParamStruct
        {
            public UserLogin userLogin;
            public Dictionary<string, string> objtemplatesteps;
            public IConfiguration configuration;
            public ConnectionStrings connectionStrings;
            public LocalCache localCache;
            public HttpRequest request;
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
                string inputobject = JsonConvert.SerializeObject(templateStepsRequest.Inputobject);
                return JsonConvert.DeserializeObject<dynamic>(this.Call360API(userLogin, templateStepsRequest.Href, inputobject, "POST", configuration, connectionStrings));
            }
            catch (Exception)
            {
                throw;
            }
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
                this.MaprmA360Record(userLogin, meetingResponse.Links.Self.Href.Replace(APIsuffix, string.Empty), externalid, new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings).GetTableId(tablename), true);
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
                    return false;
                }

                return JsonConvert.DeserializeObject<dynamic>(this.Call360API(userLogin, APIsuffix + meetingref, string.Empty, "GET", configuration, connectionStrings));
            }
            catch (Exception)
            {
                throw;
            }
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
            OpenMeeting openMeeting = null;
            try
            {
                openMeeting = JsonConvert.DeserializeObject<OpenMeeting>(Call360API(userLogin, "/services/integration/v2/share/?type=MEETING&resourceId=" + meetingid, string.Empty, "POST", configuration, connectionStrings));
            }
            catch (Exception)
            {
                throw;
            }
            return openMeeting;
        }

        /// <summary>
        /// GetErrorMettings.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <returns>Error Meetings.</returns>
        public List<MeetingId> GetErrorMettings(UserLogin userLogin)
        {
            string meetingref = string.Empty;
            List<MeetingId> lstmeetings = null;

            MeetingId meeting = null;
            try
            {
                lstmeetings = new List<MeetingId>();
                using (DbReader dbReader = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT MEETING_ID FROM CLAIMS_360_MAPPING WHERE (IS_IMPORTED=0 OR IS_IMPORTED IS NULL)"))
                {
                    while (dbReader.Read())
                    {
                        meeting = new MeetingId();
                        meeting.Meeting = dbReader.GetString("MEETING_ID");
                        lstmeetings.Add(meeting);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return lstmeetings;
        }

        /// <summary>
        /// RequestforevidenceDetails
        /// </summary>
        /// <param name="multiParam"></param>
        /// <param name="requestforevidence"></param>
        /// <param name="localCache"></param>
        /// <param name="rowObj"></param>
        /// <param name="templateid"></param>
        private void RequestforevidenceDetails(Global360Steps x, ref Dictionary<string, string> global360value)
        {
            if (!string.IsNullOrEmpty(x.FieldName) && !global360value.ContainsKey(x.FieldName) && x.StepEmbedded.Evidence.Count > 0)
            {

                if ((x.StepEmbedded.Evidence[0].Values != null))
                {
                    List<string> lst = x.StepEmbedded.Evidence[0].Values as List<string>;
                    if ((lst != null) && lst.Count > 0)
                    {
                        global360value.Add(x.FieldName, lst[0]);
                    }
                    else
                    {
                        Newtonsoft.Json.Linq.JArray objarray = x.StepEmbedded.Evidence[0].Values as Newtonsoft.Json.Linq.JArray;
                        if (objarray != null && objarray.Count > 0)
                        {
                            global360value.Add(x.FieldName, objarray[0].ToString());
                        }

                    }
                }
                else
                {
                    global360value.Add(x.FieldName, x.StepEmbedded.Evidence[0].Value);
                }
            }
        }

        /// <summary>
        /// Requestfortemplateid
        /// </summary>
        /// <param name="multiParam"></param>
        /// <param name="requestforevidence"></param>
        /// <param name="localCache"></param>
        /// <param name="rowObj"></param>
        /// <param name="templateid"></param>
        private void Requestfortemplateid(MultiParamStruct multiParam, Global360RequestForEvidenceResponse requestforevidence, LocalCache localCache, ExpandoObject rowObj, int templateid)
        {
            if (templateid > 0)
            {
                Dictionary<string, string> global360value = new Dictionary<string, string>();

                requestforevidence.Steps.ForEach(
                   x =>
                   {
                       RequestforevidenceDetails(x, ref global360value);

                   });

                this.CreatermAInputObject(multiParam, templateid, global360value, localCache, rowObj);
            }
        }


        private void Requestforevidence(MultiParamStruct multiParam, LocalCache localCache, MeetingResponse meetingResponse, out ExpandoObject rowObj, ref string parentname, ref bool btemplatefound)
        {
            rowObj = new ExpandoObject();
            string templateextID = string.Empty;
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

                    Requestfortemplateid(multiParam, requestforevidence, localCache, rowObj, templateid);/// mkaur24 pending
                }
            }
        }




        private ClaimsRecord CreateRecordSwitch(MultiParamStruct multiparam, string parentname, string meetinghref, Digital360Model rmAobject, ref bool importedrecorted, ref int mappingrowid, out string uri)
        {
            uri = string.Empty;
            ClaimsRecord claimsRecord = null;
            switch (parentname.ToUpper())
            {
                case "CLAIM":
                    string lineofbuscode = string.Empty;
                    if (((IDictionary<string, object>)rmAobject.InputObject).ContainsKey("lineOfBusCode") && ((IDictionary<string, object>)((IDictionary<string, object>)rmAobject.InputObject)["lineOfBusCode"]).ContainsKey("id"))
                    {
                        lineofbuscode = multiparam.localCache.GetShortCode(Conversion.ConvertObjToInt(((IDictionary<string, object>)((IDictionary<string, object>)rmAobject.InputObject)["lineOfBusCode"])["id"], multiparam.userLogin.ClientId));
                    }

                    if (string.IsNullOrEmpty(lineofbuscode))
                    {
                        string errormeetingid = "Error_" + Conversion.ToDbDateTime(DateTime.Now);
                        this.UpdateRecordinMeeting(multiparam.userLogin, multiparam.configuration, multiparam.connectionStrings, errormeetingid, meetinghref);
                        if (mappingrowid > 0 && !importedrecorted)
                        {
                            this.MaprmA360Record(multiparam.userLogin, meetinghref, errormeetingid, multiparam.localCache.GetTableId("CLAIM"), false, mappingrowid);
                        }
                        else
                        {
                            this.MaprmA360Record(multiparam.userLogin, meetinghref, errormeetingid, multiparam.localCache.GetTableId("CLAIM"), false);
                        }
                        claimsRecord = new ClaimsRecord();

                        claimsRecord.ClaimsIdentifier = errormeetingid;
                        claimsRecord.Parentname = parentname;
                        claimsRecord.RecordSaved = false;
                        claimsRecord.ErrorMessage = Globalization.GetString("Digital360.NoClaimLob", multiparam.userLogin.ClientId, multiparam.userLogin.objUser.NlsCode.ToString());
                        return claimsRecord;
                    }
                    uri = "events/0/claim" + lineofbuscode;
                    break;
                case "EVENT":
                    uri = "events/";
                    break;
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
        private ClaimsRecord RecordIdentifier(MultiParamStruct multiparam, string parentname, string meetinghref, Digital360Model rmAobject, bool importedrecorted, int mappingrowid, string uri)

        {
            string recordidentifier = string.Empty;
            string recordtype = string.Empty;
            int tableid = 0;
            string serror = string.Empty;
            bool haserror = false;
            string recordsaved = this.CallrmAAPI(multiparam.userLogin, uri, JsonConvert.SerializeObject(rmAobject.InputObject), multiparam.request, multiparam.configuration);
            try
            {
                ExpandoObject objDynamic = JsonConvert.DeserializeObject<ExpandoObject>(recordsaved);
                switch (parentname.ToUpper())
                {
                    case "CLAIM":
                        recordtype = "claimNumber";
                        tableid = multiparam.localCache.GetTableId("CLAIM");
                        break;
                    case "EVENT":
                        tableid = multiparam.localCache.GetTableId("EVENT");
                        recordtype = "eventNumber";
                        break;
                }
                if (((IDictionary<string, object>)objDynamic).ContainsKey(recordtype))
                {
                    haserror = false;
                    recordidentifier = Conversion.ConvertObjToStr(((IDictionary<string, object>)objDynamic)[recordtype]);
                }

            }
            catch (Exception)
            {
                List<ProdAPIMessage> messagesfunds = JsonConvert.DeserializeObject<List<ProdAPIMessage>>(recordsaved);
                serror = string.Join(",", messagesfunds.Select(x => x.Message).ToArray());
                recordidentifier = "Error_" + Conversion.ToDbDateTime(DateTime.Now);
                haserror = true;
            }



            this.UpdateRecordinMeeting(multiparam.userLogin, multiparam.configuration, multiparam.connectionStrings, recordidentifier, meetinghref);
            if (mappingrowid > 0 && !importedrecorted)
            {
                this.MaprmA360Record(multiparam.userLogin, meetinghref, recordidentifier, tableid, !haserror, mappingrowid);
            }
            else
            {
                this.MaprmA360Record(multiparam.userLogin, meetinghref, recordidentifier, tableid, !haserror);
            }


            ClaimsRecord claimsRecord = new ClaimsRecord();

            claimsRecord.ClaimsIdentifier = recordidentifier;
            claimsRecord.Parentname = parentname;
            claimsRecord.RecordSaved = !haserror;
            claimsRecord.ErrorMessage = serror;
            return claimsRecord;
        }

        private ClaimsRecord CreateRecord(MultiParamStruct multiparam,string meetinghref, HttpRequest request, ClaimsRecord claimsRecord, int mappingrowid , bool importedrecorted)
        {
            ExpandoObject rowObj = null;
            bool btemplatefound = false;
            string parentname = string.Empty;
            string uri = string.Empty;
            string smeetingresponse = this.Call360API(multiparam.userLogin, APIsuffix + meetinghref, string.Empty, "GET", multiparam.configuration, multiparam.connectionStrings);
            MeetingResponse meetingResponse = JsonConvert.DeserializeObject<MeetingResponse>(smeetingresponse);

            if (meetingResponse.Data.RequestForEvidence != null)
            {
               
                Requestforevidence(multiparam, multiparam.localCache, meetingResponse, out rowObj, ref parentname, ref btemplatefound);

                if (!btemplatefound)
                {
                    throw new Exception(Globalization.GetString("Digital360.NoTemplate", multiparam.userLogin.ClientId, multiparam.userLogin.objUser.NlsCode.ToString()));
                }

                if (rowObj != null)
                {
                    Digital360Model digital360Model = new Digital360Model();
                    digital360Model.MeetingObject = JsonConvert.DeserializeObject<ExpandoObject>(smeetingresponse);
                    digital360Model.InputObject = rowObj;
                    digital360Model.MeetingID = meetinghref;
                    string sresponse = this.CallrmAAPI(multiparam.userLogin, "Digital360", JsonConvert.SerializeObject(digital360Model), request, multiparam.configuration);

                    Digital360Model rmAobject = JsonConvert.DeserializeObject<Digital360Model>(sresponse);
                    if (rmAobject.InputObject != null)
                    {
                        claimsRecord = CreateRecordSwitch(multiparam, parentname, meetinghref, rmAobject, ref importedrecorted, ref mappingrowid, out uri);
                        if (claimsRecord != null)
                        {
                            return claimsRecord;
                        }

                        claimsRecord = RecordIdentifier( multiparam,  parentname,  meetinghref,  rmAobject,  importedrecorted,  mappingrowid,  uri);



                    }
                }
            }

            return claimsRecord;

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
            MultiParamStruct multiparam = new MultiParamStruct();
            multiparam.userLogin = userLogin;
            multiparam.configuration = configuration;
            multiparam.connectionStrings = connectionStrings;
            multiparam.request = request;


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
                if (importedrecorted && mappingrowid > 0)
                {
                    claimsRecord = new ClaimsRecord();
                    claimsRecord.DummyMeeting = dummymeeting;
                    claimsRecord.ClaimsIdentifier = recordname;
                    claimsRecord.Parentname = localCach.GetTableName(importedtableid);
                    claimsRecord.RecordAlreadyExists = true;
                    return claimsRecord;
                }

                claimsRecord = CreateRecord(multiparam, meetinghref, request, claimsRecord, mappingrowid, importedrecorted);
   




            }
            catch (Exception)
            {
                throw;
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

        private void UpdateRecordinMeeting(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string rmaidentifier, string meetingid)
        {
            try
            {

                dynamic digital360Meeting = new ExpandoObject();
                digital360Meeting.externalId = rmaidentifier;
                string jsonstring = JsonConvert.SerializeObject(digital360Meeting);
                this.Call360API(userLogin, APIsuffix + meetingid, jsonstring, "PATCH", configuration, connectionStrings);

            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// ParentPropertyName
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="sparentPropertyName"></param>
        /// <param name="propertyValue"></param>
        /// <param name="isupplemental"></param>
        /// <param name="expandoDict"></param>
        private void ParentPropertyName(string propertyName, string sparentPropertyName, object propertyValue, bool isupplemental, ref IDictionary<string, object> expandoDict)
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

        /// <summary>
        /// AddChildProperty
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="sparentPropertyName"></param>
        /// <param name="propertyValue"></param>
        /// <param name="isupplemental"></param>
        /// <param name="expandoDict"></param>
        private void AddChildProperty(string propertyName, string sparentPropertyName, object propertyValue, bool isupplemental, ref IDictionary<string, object> expandoDict)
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
                ParentPropertyName(propertyName, sparentPropertyName, propertyValue, isupplemental, ref expandoDict);

            }
        }

        /// <summary>
        /// AddChildProperty
        /// </summary>
        /// <param name="expando"></param>
        /// <param name="propertyName"></param>
        /// <param name="sparentPropertyName"></param>
        /// <param name="propertyValue"></param>
        /// <param name="isupplemental"></param>

        private void AddChildProperty(ExpandoObject expando, string propertyName, string sparentPropertyName, object propertyValue, bool isupplemental)
        {
            try
            {
                var expandoDict = expando as IDictionary<string, object>;

                if (!isupplemental)
                {
                    AddChildProperty(propertyName, sparentPropertyName, propertyValue, isupplemental, ref expandoDict);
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
                            List<dynamic> objList = null;
                            objList = new List<dynamic>();
                            objList.Add(tmpSupplemental);
                            expandoDict.Add("supplementals", objList);
                        }
                        else
                            expandoDict.Add(sparentPropertyName, tmpSupplemental);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }



        private void CreatermAInputObject(MultiParamStruct multiparam, int templateid, Dictionary<string, string> objtemplatesteps, LocalCache localCache, ExpandoObject rowObj)
        {
            multiparam.objtemplatesteps = objtemplatesteps;
            string sql = string.Empty;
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

                        object propertyvalue = null;
                        int codetable = 0;
                        string parentname = string.Empty;
                        CreatermAInputObjectISSUPP(multiparam.userLogin, dataRow, ref parentname, ref ctltype, ref jsonref, ref codetable);
                        CreatermAInpuvalue(multiparam, localCache, ref value, ref templatestep, ref ctltype, ref codetable, out propertyvalue);


                        this.AddChildProperty(rowObj, jsonref, parentname, propertyvalue, Conversion.ConvertObjToBool(dataRow["IS_SUPPLEMENTAL"], multiparam.userLogin.ClientId));
                    }
                }
            }
        }

        /// <summary>
        /// CreatermAInputObjectISSUPP
        /// </summary>
        /// <param name="userLogin"></param>
        /// <param name="dataRow"></param>
        /// <param name="parentname"></param>
        /// <param name="ctltype"></param>
        /// <param name="jsonref"></param>
        /// <param name="codetable"></param>
        private void CreatermAInputObjectISSUPP(UserLogin userLogin, DataRow dataRow, ref string parentname, ref string ctltype, ref string jsonref, ref int codetable)
        {

            if (Conversion.ConvertObjToBool(dataRow["IS_SUPPLEMENTAL"], userLogin.ClientId))
            {
                using (DbReader dbreader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT CODE_FILE_ID,FIELD_TYPE,SYS_FIELD_NAME FROM SUPP_DICTIONARY WHERE FIELD_ID=" + Conversion.ConvertObjToInt(dataRow["FIELD_ID"], userLogin.ClientId)))
                {
                    while (dbreader.Read())
                    {
                        ctltype = this.GetFieldTypeForSupp(dbreader.GetInt("FIELD_TYPE"));
                        jsonref = dbreader.GetString("SYS_FIELD_NAME");
                        codetable = dbreader.GetInt("CODE_FILE_ID");
                    }

                }

            }
            else
            {
                using (DbReader dbreader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT CODE_TABLE_ID,JSON_REF,CONTROL_TYPE FROM GLOBAL360_DICTIONARY WHERE FIELD_ID=" + Conversion.ConvertObjToInt(dataRow["FIELD_ID"], userLogin.ClientId)))
                {
                    while (dbreader.Read())
                    {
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


        /// <summary>
        /// multiparam
        /// </summary>
        /// <param name="multiparam"></param>
        /// <param name="value"></param>
        /// <param name="templatestep"></param>
        /// <param name="ctltype"></param>
        /// <param name="codetable"></param>
        /// <param name="propertyvalue"></param>
        private void CreatermAInpuvalue(MultiParamStruct multiparam, LocalCache localCache, ref string value, ref string templatestep, ref string ctltype, ref int codetable, out object propertyvalue)
        {

            propertyvalue = null;
            if (string.IsNullOrEmpty(value))
            {
                if (!string.IsNullOrEmpty(templatestep))
                {
                    if (multiparam.objtemplatesteps.ContainsKey(templatestep))
                    {
                        templatestep = multiparam.objtemplatesteps[templatestep];
                        propertyvalue = this.GetPropertyValue(templatestep, ctltype, false, multiparam, localCache, codetable);
                    }
                    else
                    {
                        propertyvalue = string.Empty;
                    }
                }
                else
                {
                    propertyvalue = string.Empty;
                }
            }
            else
            {
                propertyvalue = this.GetPropertyValue(value, ctltype, true, multiparam, localCache, codetable);
            }
        }


        private object GetPropertyValue(string spropertyvalue, string type, bool defaultvalue, MultiParamStruct multiparam, LocalCache localCache, int tableid)
        {


            switch (type.ToUpper())
            {
                case "TIME":
                    CaseTime(spropertyvalue, defaultvalue, multiparam.userLogin, multiparam.configuration, multiparam.connectionStrings);
                    break;
                case "DATE":
                    if (defaultvalue)
                    {
                        string dateshort = Conversion.ToDbDateTime(Conversion.GetOverRideDate(multiparam.userLogin.ClientId, multiparam.configuration, multiparam.connectionStrings));
                        return Conversion.GetUIDate(dateshort, multiparam.userLogin.objUser.NlsCode.ToString(), multiparam.userLogin.ClientId, multiparam.configuration, multiparam.connectionStrings);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(spropertyvalue.Split(" ")[0]))
                        {
                            string year = spropertyvalue.Split(" ")[0].Split('-')[0];
                            string month = spropertyvalue.Split(" ")[0].Split('-')[1];
                            string day = spropertyvalue.Split(" ")[0].Split('-')[2];
                            return Conversion.GetUIDate(year + month + day, multiparam.userLogin.objUser.NlsCode.ToString(), multiparam.userLogin.ClientId, multiparam.configuration, multiparam.connectionStrings);
                        }
                    }
                    break;
                case "CODE":
                    if (defaultvalue)
                    {
                        dynamic codes = new ExpandoObject();
                        codes.id = Conversion.ConvertStrToInteger(spropertyvalue);
                        codes.desc = string.Empty;
                        codes.ShortCode = localCache.GetShortCode(codes.id);
                        return codes;
                    }
                    else
                    {
                        dynamic codes = new ExpandoObject();
                        codes.id = GetCodeIdfromDesc(spropertyvalue, tableid, multiparam.userLogin);
                        codes.desc = string.Empty;
                        codes.ShortCode = localCache.GetShortCode(codes.id);
                        return codes;
                    }
                    break;
                case "ORGHIERARCHY":
                    dynamic orgheirarchy = new ExpandoObject();
                    orgheirarchy.id = Conversion.ConvertStrToInteger(spropertyvalue);
                    orgheirarchy.desc = string.Empty;
                    return orgheirarchy;

                    break;
                case "INT":

                    if (!string.IsNullOrEmpty(spropertyvalue))
                    {
                        return Convert.ToInt32(spropertyvalue);
                    }

                    break;

                default:
                    return spropertyvalue;
                    break;
            }
            return null;
        }

        /// <summary>
        /// CaseTime
        /// </summary>
        /// <param name="spropertyvalue"></param>
        /// <param name="defaultvalue"></param>
        /// <param name="userLogin"></param>
        /// <param name="configuration"></param>
        /// <param name="connectionStrings"></param>
        /// <returns></returns>
        private object CaseTime(string spropertyvalue, bool defaultvalue, UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            if (defaultvalue)
            {
                string timeshort = Conversion.ToDbDateTime(Conversion.GetOverRideDate(userLogin.ClientId, configuration, connectionStrings));
                return Conversion.GetUITime(timeshort, userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, configuration, connectionStrings);
            }
            else
            {
                string stime = string.Empty;
                if (spropertyvalue.Split(" ").Length == 2)
                {
                    stime = spropertyvalue.Split(" ")[1];
                }
                else
                {
                    stime = spropertyvalue;
                }

                if (!string.IsNullOrEmpty(stime))
                {

                    string hour = stime.Split(':')[0];
                    string minute = stime.Split(':')[1];
                    return Conversion.GetUITime(hour + minute + "00", userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, configuration, connectionStrings);
                }

            }
            return spropertyvalue;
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
        public Digital360Templates Get360Template(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string meetinghref, string tablename)
        {
            try
            {
                string dummymeeting = RMConfigurationManager.GetAppSetting(configuration, "360GlobalNetDummyMeeting", userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId) + Claims.Common.Conversion.ToDbDateTime(Claims.Common.Conversion.GetOverRideDate(userLogin.ClientId, configuration, connectionStrings));

                dynamic digital360Meeting = new ExpandoObject();
                digital360Meeting.externalId = dummymeeting;
                string jsonstring = JsonConvert.SerializeObject(digital360Meeting);
                MeetingResponse meetingResponse = JsonConvert.DeserializeObject<MeetingResponse>(this.Call360API(userLogin, meetinghref, jsonstring, "POST", configuration, connectionStrings));
                this.MaprmA360Record(userLogin, meetingResponse.Links.Self.Href.Replace(APIsuffix, string.Empty), dummymeeting, new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings).GetTableId(tablename), true, 0, true);
                Digital360Templates templates = JsonConvert.DeserializeObject<Digital360Templates>(this.Call360API(userLogin, meetingResponse.Links.RequestForEvidence.Href, jsonstring, "OPTIONS", configuration, connectionStrings));

                templates.Templates.ForEach(
                    x =>
                    {
                        string stemplateid = x.Href.Replace(meetingResponse.Links.RequestForEvidence.Href, string.Empty);
                        stemplateid = stemplateid.Substring(0, stemplateid.IndexOf("&version")).Replace("?template=", string.Empty);
                        x.ExternalId = stemplateid;
                    });

                using (DbReader objrdr = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM TEMPLATE_360_CONFIG"))
                {
                    while (objrdr.Read())
                    {
                        Digital360Template Digital360Templates = templates.Templates.Where(x => string.Equals(x.ExternalId, objrdr.GetString("EXTERNAL_ID"))).FirstOrDefault();

                        if (Digital360Templates != null)
                        {
                            templates.Templates.Remove(Digital360Templates);
                        }
                    }
                }
                return templates;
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
        /// <param name="parenttable">parenttable.</param>
        /// <param name="refernceid">refernceid.</param>
        /// <returns>Template schema.</returns>
        public dynamic RequestForEvidence(UserLogin userLogin, RequestForEvidence templateStepsRequest, IConfiguration configuration, ConnectionStrings connectionStrings, string parenttable, string refernceid)
        {
            string meetingref = string.Empty;
            try
            {
                meetingref = Claims.Common.Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT MEETING_ID FROM CLAIMS_360_MAPPING WHERE RMA_REF_ID='" + refernceid + "' AND RMA_TABLE_ID=" + new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings).GetTableId(parenttable)));

                if (string.IsNullOrEmpty(meetingref))
                {
                    throw new Exception(Globalization.GetString("Digital360.NoMeeting", userLogin.ClientId, userLogin.objUser.NlsCode.ToString()));
                }

                MeetingResponse meetingResponse = JsonConvert.DeserializeObject<MeetingResponse>(this.Call360API(userLogin, APIsuffix + meetingref, string.Empty, "GET", configuration, connectionStrings));
                MeetingData existingreqofevidence = meetingResponse.Data;
                TemplateStepsRequestCon(meetingref, existingreqofevidence, ref templateStepsRequest);

                TemplateStepsRequestAddres(meetingref, existingreqofevidence, ref templateStepsRequest);
                string srequestobject = JsonConvert.SerializeObject(templateStepsRequest.Inputobject);
                return JsonConvert.DeserializeObject<dynamic>(this.Call360API(userLogin, templateStepsRequest.Href, srequestobject, "POST", configuration, connectionStrings));
            }
            catch (Exception)
            {
                throw;
            }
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
                      var contact = existingreqofevidence.Contacts.Where(a => string.Equals(a.Label, x.Label, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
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
                         var address = existingreqofevidence.Addresses.Where(a => string.Equals(a.Label, x.Label, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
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
            string meetingref = string.Empty;
            try
            {
                meetingref = Claims.Common.Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT MEETING_ID FROM CLAIMS_360_MAPPING WHERE RMA_REF_ID='" + refernceid + "' AND RMA_TABLE_ID=" + new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings).GetTableId(parenttable)));

                if (string.IsNullOrEmpty(meetingref))
                {
                    throw new Exception(Globalization.GetString("Digital360.NoMeeting", userLogin.ClientId, userLogin.objUser.NlsCode.ToString()));
                }

                MeetingResponse meetingResponse = JsonConvert.DeserializeObject<MeetingResponse>(this.Call360API(userLogin, APIsuffix + meetingref, string.Empty, "GET", configuration, connectionStrings));
                return JsonConvert.DeserializeObject<Digital360Templates>(this.Call360API(userLogin, meetingResponse.Links.RequestForEvidence.Href, string.Empty, "OPTIONS", configuration, connectionStrings));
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
            DbTransaction dbTransaction = null;
            DbWriter dbWriter = null;
            DbConnection objCon = null;
            try
            {

                objCon = DbFactory.GetDbConnection(userLogin.objRiskmasterDatabase.ConnectionString);
                objCon.Open();
                dbTransaction = objCon.BeginTransaction();
                dbWriter = DbFactory.GetDbWriter(objCon);
                dbWriter.Tables.Add("TEMPLATE_360_CONFIG");
                dbWriter.Fields.Add("EXTERNAL_ID", template.ExternalId);
                dbWriter.Fields.Add("TEMPLATE_NAME", template.Title);
                dbWriter.Fields.Add("PARENT_NAME", template.ParentName);
                int templateid = Utilities.GetNextUID(objCon, "TEMPLATE_360_CONFIG", dbTransaction, userLogin.ClientId);
                dbWriter.Fields.Add("ROW_ID", templateid);
                dbWriter.Execute(dbTransaction);
                dbWriter.Reset(true);
                this.SaveTemplateMapping(objCon, template.Mapping, templateid, userLogin, dbTransaction);
                template.TemplateId = templateid;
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
        public Template GetTemplate(UserLogin userLogin, int templateid, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            Template template = null;
            TemplateMapping templateMapping = null;
            try
            {
                using (DbReader dbReader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM TEMPLATE_360_CONFIG WHERE ROW_ID=" + templateid))
                {
                    if (dbReader.Read())
                    {
                        template = new Template();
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
                    using (DbReader dbReader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM GLOBAL360_MAPPING WHERE TEMPLATE_ID=" + template.TemplateId))
                    {
                        while (dbReader.Read())
                        {
                            templateMapping = new TemplateMapping();
                            templateMapping.IsSupplemental = dbReader.GetBoolean("IS_SUPPLEMENTAL");
                            templateMapping.FieldId = dbReader.GetInt("FIELD_ID");
                            templateMapping.RowId = dbReader.GetInt("ROW_ID");
                            string value = dbReader.GetString("DEFAULT_VALUE");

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
                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, "DELETE  FROM TEMPLATE_360_CONFIG WHERE ROW_ID=" + templateid);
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
        /// <param name="configuration">configuration object.</param>
        /// <param name="connectionStrings">connectionStrings object.</param>
        /// <returns>list of global 360 mapped fields.</returns>
        public List<AssureClaimFields> GetrmAFieldList(UserLogin userLogin, string tablename, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            AssureClaimFields assureClaimFields = null;
            List<AssureClaimFields> lstfiellist = null;
            LocalCache localCache = null;
            try
            {
                lstfiellist = new List<AssureClaimFields>();
                localCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings);
                using (DbReader objrdr = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM GLOBAL360_DICTIONARY WHERE PARENT_NAME='" + tablename.ToUpper() + "'"))
                {

                    while (objrdr.Read())
                    {
                        assureClaimFields = new AssureClaimFields();
                        assureClaimFields.IsSupplemental = false;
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
                        assureClaimFields.DisplayName = objrdr.GetString("USER_PROMPT");
                        assureClaimFields.FieldId = objrdr.GetInt("FIELD_ID");
                        assureClaimFields.ControlType = this.GetFieldTypeForSupp(objrdr.GetInt("FIELD_TYPE"));
                        assureClaimFields.Required = objrdr.GetBoolean("REQUIRED_FLAG");
                        lstfiellist.Add(assureClaimFields);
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
        /// GetContinuationID.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <returns>continuationID.</returns>
        public string GetContinuationID(UserLogin userLogin)
        {
            string continuationID = string.Empty;
            try
            {
                string sSql = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME= 'DIGITAL_360_CONT_ID'";
                continuationID = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, sSql));
            }
            catch (Exception)
            {
                throw;
            }

            return continuationID;
        }

        /// <summary>
        /// UpdateContinuationID.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="parmValue">parmValue.</param>
        public bool UpdateContinuationID(UserLogin userLogin, string parmValue)
        {
            string continuationID = string.Empty;
            DbWriter dbWriter = null;
            try
            {
                dbWriter = DbFactory.GetDbWriter(userLogin.objRiskmasterDatabase.ConnectionString);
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
            catch (Exception)
            {
                throw;
            }
        }


        private string GetFieldTypeForSupp(int fieldtype)
        {
            switch (fieldtype)
            {
                case 0:
                    return "TEXT";
                    break;
                case 3:
                    return "DATE";
                    break;
                case 6:
                case 9:
                    return "CODE";
                    break;
                case 31:
                    return "CHECKBOX";
                    break;

            }
            return string.Empty;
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

        private string CallrmAAPI(UserLogin userLogin, string uri, string sJsonString, HttpRequest request, IConfiguration configuration)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(configuration.GetValue<string>("BaseUrl") + "RiskmasterAPI/" + uri);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("Authorization", request.Headers["Authorization"].ToString());
                client.DefaultRequestHeaders.Add("ClientId", RMCryptography.EncryptString(userLogin.ClientId.ToString()));
                string urlParameters = string.Empty;
                HttpResponseMessage response = null;
                string jsonOutput = string.Empty;

                response = client.PostAsync(urlParameters, new StringContent(sJsonString, Encoding.UTF8, "application/json")).Result;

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
        private void MaprmA360Record(UserLogin userLogin, string meetingid, string rmaref, int tableid, bool importedsuccessfully, int RowId = 0, bool bDummyMeeting = false)
        {
            DbWriter dbWriter = null;
            try
            {
                dbWriter = DbFactory.GetDbWriter(userLogin.objRiskmasterDatabase.ConnectionString);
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
            catch (Exception)
            {
                throw;
            }
        }

        private string GetConfigurationMappedValue(int fieldid, bool supplemenal, dynamic value, UserLogin userLogin)
        {
            string sfieldtype = string.Empty;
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
                    break;
                case "ORGHIERARCHY":
                case "CODE":
                    return value.id;
                    break;
                default:
                    return Conversion.ConvertObjToStr(value);
            }
        }

        private object MapConfigurationMappedValue(int fieldid, bool supplemenal, string value, UserLogin userLogin, LocalCache localCache)
        {
            string sfieldtype = string.Empty;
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
                    break;
                case "CODE":
                    Codes codes = new Codes();
                    codes.Id = Conversion.ConvertStrToInteger(value);
                    codes.ShortCode = localCache.GetShortCode(codes.Id);
                    codes.Desc = localCache.GetCodeDesc(codes.Id, userLogin.objUser.NlsCode);
                    return codes;
                    break;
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
            try
            {
                DbWriter dbWriter = null;
                foreach (TemplateMapping templateMapping in mappinglist)
                {
                    dbWriter = DbFactory.GetDbWriter(objCon);
                    dbWriter.Tables.Add("GLOBAL360_MAPPING");
                    dbWriter.Fields.Add("FIELD_ID", templateMapping.FieldId);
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
            catch (Exception)
            {
                throw;
            }
        }

        private int GetCodeIdfromDesc(string codedesc, int tableid, UserLogin userLogin)
        {

            try
            {
                int CodeId = 0;
                string SQL = String.Format(@"SELECT CODES.CODE_ID  FROM CODES_TEXT INNER JOIN CODES ON CODES.CODE_ID=CODES_TEXT.CODE_ID WHERE CODES.TABLE_ID={0} AND UPPER(CODES_TEXT.CODE_DESC) = '{1}'", tableid, codedesc.ToUpper().TrimEnd().TrimStart());
                CodeId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, SQL), userLogin.ClientId);
                return CodeId;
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