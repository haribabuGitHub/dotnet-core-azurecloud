using Claims.Common;
using Claims.ImportTools.Models;
using Claims.Security.Encryption;
using ImportTools.Interfaces;
using ImportTools.Models;
using Microsoft.VisualBasic;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportTools.Helpers
{
    public class CommonService
    {

        public static string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            return string.Empty;
        }


        //sbose34 converts the method from static to non static

        public static void AddErrorsToDictionary(ImportToolDataModel importToolDataModel, string errortype, string error)
        {
            List<string> errorlist = null;

            if (importToolDataModel.Errors == null)
            {
                importToolDataModel.Errors = new Dictionary<string, List<string>>();
            }

            if (importToolDataModel.Errors.ContainsKey(errortype))
            {
                errorlist = importToolDataModel.Errors[errortype];
                errorlist.Add(error);
                importToolDataModel.Errors[errortype] = errorlist;
            }
            else
            {
                errorlist = new List<string>();
                errorlist.Add(error);
                importToolDataModel.Errors.Add(errortype, errorlist);
            }
        }

        //sbose34 modifies for RMA-94668
        //sbose34 added a paramter Globals class 
        public void AddProcessLog(Globals Globals, dynamic inputobject, dynamic sourceobject, string message = "", string recordvalid = "", string recordimported = "", string errorreported = "")
        {
            string srecordname = string.Empty;
            string fieldname = string.Empty;
            string sourcekeyname = string.Empty;
            string sourcekeyvalue = string.Empty;
            //sbose34 added for PPY
            dynamic srecordvalue;
            dynamic obj;
            obj = LoadInputObject(inputobject, Globals);
            //sbose34 created RmAApi class object
            RmAApi RmAApi = null;
            RmAApi = new RmAApi();

            try
            {

                fieldname = Globals.Metadata.Keyname;
                sourcekeyname = RmAApi.GetSourceErrorField(Globals);
                sourcekeyvalue = Convert.ToString(RmAApi.GetPropertyValue(sourceobject, Globals.Metadata.SourceErrorValue));

                if (!String.IsNullOrEmpty(Globals.Metadata.Bodykey))
                {
                    srecordvalue = RmAApi.GetPropertyValue(obj, Globals.Metadata.Keyname);
                    srecordname = GetRecordName(srecordvalue, Globals);
                }
                else
                {
                    srecordname = Convert.ToString(RmAApi.GetPropertyValue(inputobject, Globals.Metadata.Keyname));
                }

                ProcessLogObject ProcessLogObject = null;

                ProcessLogList(Globals);
                if (Globals.ProcessLogList.ContainsKey(fieldname + srecordname + sourcekeyvalue))
                {
                    ProcessLogObject = Globals.ProcessLogList[fieldname + srecordname + sourcekeyvalue];
                    if (!string.IsNullOrEmpty(recordimported))
                    {
                        ProcessLogObject.Recordimported = recordimported;
                    }
                    else if (!string.IsNullOrEmpty(recordvalid))
                    {
                        ProcessLogObject.Recordvalid = recordvalid;
                    }
                    else if (!string.IsNullOrEmpty(errorreported))
                    {
                        ProcessLogObject.Errorreported = errorreported;
                    }

                    if (!string.IsNullOrEmpty(message))
                    {
                        ProcessLogObject.Message = ProcessLogObject.Message + ". " + message;
                    }
                    Globals.ProcessLogList[fieldname + srecordname + sourcekeyvalue] = ProcessLogObject;
                }
                else
                {
                    ProcessLogObject = new ProcessLogObject()
                    {

                        Recordimported = recordimported,
                        Recordvalid = recordvalid,

                        Fieldname = fieldname,
                        Recordname = srecordname,
                        Message = message,
                        Sourcekeyname = sourcekeyname,
                        Sourcekeyvalue = sourcekeyvalue,

                        Errorreported = errorreported,
                        Jobid = Globals.JobId
                    };
                    Globals.ProcessLogList.TryAdd(fieldname + srecordname + sourcekeyvalue, ProcessLogObject);
                    
                }
            }
            catch (Exception e)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + e.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }

        }
        //sbose34 added a paramter Globals class 
        public void ProcessLogList(Globals Globals)
        {
            if (Globals.ProcessLogList == null)
            {
                 Globals.ProcessLogList = new ConcurrentDictionary<string, ProcessLogObject>();
              

            }
        }
        //sbose34 added a paramter Globals class 
        public static dynamic LoadInputObject(dynamic inputobject, Globals Globals)
        {
            dynamic obj;
            System.Type type = inputobject.GetType();
            if (((Globals.Mode == "BOTH") || (Globals.Mode == "DATAIMPORT")) && (type.Name == "ImportToolDataModel"))
            {
                obj = inputobject.InputObject;
            }
            else
            {
                obj = inputobject;
            }

            return obj;
        }
        //sbose34 added a paramter Globals class 
        public static string GetRecordName(dynamic srecordvalue, Globals Globals)
        {
            string srecordname = string.Empty;
            System.Type type = srecordvalue.GetType();

            if (Globals.Mode != "VALIDATION" && type.Name != "String")
            {
                srecordname = String.Join("| ", srecordvalue.ToArray());
            }


            return srecordname;
        }

        //sbose34 added for Header Trailer Record -RMA- 99987

        public void ProcesslogforHeaderTrailer(Globals Globals, string fieldname, string srecordname, string sourcekeyname, string sourcekeyvalue, string message = "")
        {
            ProcessLogObject ProcessLogObject = null;
            
            string recordimported = "false", recordvalid = "false", errorreported = "true";

            ProcessLogList(Globals);
            ProcessLogObject = new ProcessLogObject()
            {
                Recordimported = recordimported,
                Recordvalid = recordvalid,

                Fieldname = fieldname,
                Recordname = srecordname,
                Message = message,
                Sourcekeyname = sourcekeyname,
                Sourcekeyvalue = sourcekeyvalue,

                Errorreported = errorreported,
                Jobid = Globals.JobId
            };

           
            Globals.ProcessLogList.TryAdd(message, ProcessLogObject);

        }

        public static bool PropertyExists(dynamic obj, string name)
        {
            if (obj == null) return false;
            if (obj.GetType() == typeof(IDictionary<String, object>))
            {
                return obj.ContainsKey(name);
            }
            if (obj.GetType() == typeof(System.Dynamic.ExpandoObject))
            {
                return ((IDictionary<String, object>)obj).ContainsKey(name);
            }
            return obj.GetType().GetProperty(name) != null;
        }

        public delegate IProcessFile ServiceResolver(string key);


        /// <summary>
        /// Add Child property to object 
        /// </summary>
        /// //sbose34 converts the method from static to non static
        /// //sbose34 added a paramter Globals class 
        public void AddChildProperty(ExpandoObject expando, string propertyName, string sparentPropertyName, object propertyValue, bool islist, MappingConfigField mappingConfig, Globals Globals)
        {
            try
            {
                var expandoDict = expando as IDictionary<string, object>;
                if (!string.Equals(sparentPropertyName, "supplemental", StringComparison.InvariantCultureIgnoreCase))
                {
                    GetChildProperty(expandoDict, propertyName, sparentPropertyName, propertyValue, islist, mappingConfig, Globals);
                }
                else
                {
                    dynamic tmpSupplemental = new ExpandoObject();
                    tmpSupplemental.FieldName = mappingConfig.SuppFieldName;
                    tmpSupplemental.FieldType = mappingConfig.SuppFieldType;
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
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
        }
        //sbose34 converts the method from static to non static
        //sbose34 added a paramter Globals class 
        public void GetChildProperty(IDictionary<string, object> expandoDict, string propertyName, string sparentPropertyName, object propertyValue, bool islist, MappingConfigField mappingConfig, Globals Globals)
        {
            if (sparentPropertyName.Contains('.'))
            {
                if (sparentPropertyName.Split('.').Length > 1)
                {
                    string stempPropertyName = sparentPropertyName.Substring(sparentPropertyName.IndexOf('.') + 1);
                    dynamic tempexpando = new ExpandoObject();
                    bool bproperExists = false;
                    if (expandoDict.TryGetValue(sparentPropertyName.Split('.')[0],out object SParentPropertyName))
                    {
                        bproperExists = true;
                        tempexpando = SParentPropertyName;
                    }
                    AddChildProperty(tempexpando, propertyName, stempPropertyName, propertyValue, islist, mappingConfig, Globals);
                    if (!bproperExists)
                        expandoDict.Add(sparentPropertyName.Split('.')[0], tempexpando);
                }
            }
            else
            {
                AddToExpandolist(expandoDict, propertyName, sparentPropertyName, propertyValue, islist, mappingConfig, Globals);
            }
        }

        //sbose34 converts the method from static to non static
        //sbose34 added a paramter Globals class 
        public void AddToExpandolist(IDictionary<string, object> expandoDict, string propertyName, string sparentPropertyName, object propertyValue, bool islist, MappingConfigField mappingConfig, Globals Globals)
        {
            if (Convert.ToBoolean(islist))
            {
                //sbose34 added for supplementals
                List<dynamic> objList = null;
                if (expandoDict.TryGetValue(sparentPropertyName,out object SparentPropertyName))
                {
                    List<dynamic> objlistDic = SparentPropertyName as List<dynamic>;
                    objlistDic.Add(propertyValue);
                }
                else
                {
                    if (!string.IsNullOrEmpty(propertyName))
                    {
                        objList = new List<dynamic>();
                        objList.Add(propertyValue);
                        expandoDict.Add(sparentPropertyName, objList);
                    }
                    else
                        expandoDict.Add(sparentPropertyName, propertyValue);
                }
            }
            else
            {
                CheckForParentProperty(expandoDict, propertyName, sparentPropertyName, propertyValue, islist, mappingConfig, Globals);
            }
        }

        //sbose34 converts the method from static to non static
        //sbose34 added a paramter Globals class 
        public void CheckForParentProperty(IDictionary<string, object> expandoDict, string propertyName, string sparentPropertyName, object propertyValue, bool islist, MappingConfigField mappingConfig, Globals Globals)
        {
            if (!string.IsNullOrEmpty(sparentPropertyName))
            {

                if (expandoDict.TryGetValue(sparentPropertyName,out object sparentpropertyname))
                {
                    dynamic objtempexpando = sparentpropertyname;

                    AddChildProperty(objtempexpando as ExpandoObject, propertyName, string.Empty, propertyValue, islist, mappingConfig, Globals);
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

        //sbose34 added for RMA - 103026-start
        public static string GetBaseAddress(Globals Globals)
        {
            switch (Globals.Metadata.APICategory)
            {
                case "ASSURECLAIMS":
                    return Globals.appsettingsConfig.claimsApiUrl;
                case "CUSTOM":
                    return String.Empty;
                default: 
                  return  Globals.appsettingsConfig.rmAApiUrl;
            }
        }

        public async Task<dynamic> CallAPI(string url, string methodtype, dynamic inputobject, Globals Globals)
        {
            try
            {
                dynamic response = null;
                switch (methodtype.ToUpper())
                {
                    case "GET":
                        return await GetAsync(url, Globals);
                    case "POST":
                        return await PostAsync(url, inputobject, Globals);
                    case "PUT":
                        return await PutAsync(url, inputobject, Globals);
                    case "DELETE":
                        return await DeleteAsync(url, inputobject, Globals);

                }

                return response;
            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
        }

        protected static async Task<dynamic> GetAsync(string surl, Globals Globals)
        {

            ImportToolToolHttpHeaders headers = null;

            if (string.IsNullOrEmpty(Globals.AuthToken))
            {
                Helpers.JwtTokenAuth.GetRMAJWT(Globals);
            }
            headers = new ImportToolToolHttpHeaders
            {
                {"Authorization", $"bearer {Globals.AuthToken}"},
                { "clientId", RMCryptography.EncryptString(Globals.ClientId.ToString())}
            };
            using var message = new HttpRequestMessage();
            message.Method = HttpMethod.Get;
            message.RequestUri = new Uri(surl);
            return await ProcessHttpRequestMessage(message, Globals, headers);

        }

        protected static async Task<dynamic> PostAsync(string surl, dynamic inputobject, Globals Globals)
        {

            ImportToolToolHttpHeaders headers = null;

            if (string.IsNullOrEmpty(Globals.AuthToken))
            {
                Helpers.JwtTokenAuth.GetRMAJWT(Globals);
            }
            headers = new ImportToolToolHttpHeaders
            {
                {"Authorization", $"bearer {Globals.AuthToken}"},
                { "clientId",  RMCryptography.EncryptString(Globals.ClientId.ToString())}
            };
            string sJsonString = JsonSerializer.Serialize(inputobject);
            using var message = new HttpRequestMessage();
            message.Method = HttpMethod.Post;
            message.RequestUri = new Uri(surl);
            message.Content = new StringContent(sJsonString, Encoding.UTF8, "application/json");
            return await ProcessHttpRequestMessage(message, Globals, headers);

        }

        protected static async Task<dynamic> PutAsync(string surl, dynamic inputobject, Globals Globals)
        {

            ImportToolToolHttpHeaders headers = null;

            if (string.IsNullOrEmpty(Globals.AuthToken))
            {
                Helpers.JwtTokenAuth.GetRMAJWT(Globals);
            }
            headers = new ImportToolToolHttpHeaders
            {
                {"Authorization", $"bearer {Globals.AuthToken}"},
                { "clientId",  RMCryptography.EncryptString(Globals.ClientId.ToString())}
            };
            string sJsonString = JsonSerializer.Serialize(inputobject);
            using var message = new HttpRequestMessage();
            message.Method = HttpMethod.Put;
            message.RequestUri = new Uri(surl);
            message.Content = new StringContent(sJsonString, Encoding.UTF8, "application/json");
            return await ProcessHttpRequestMessage(message, Globals, headers);

        }
        protected static async Task<dynamic> DeleteAsync(string surl, dynamic inputobject, Globals Globals)
        {

            ImportToolToolHttpHeaders headers = null;

            if (string.IsNullOrEmpty(Globals.AuthToken))
            {
                Helpers.JwtTokenAuth.GetRMAJWT(Globals);
            }
            headers = new ImportToolToolHttpHeaders
            {
                {"Authorization", $"bearer {Globals.AuthToken}"},
                { "clientId", RMCryptography.EncryptString(Globals.ClientId.ToString())}
            };
            string sJsonString = JsonSerializer.Serialize(inputobject);
            using var message = new HttpRequestMessage();
            message.Method = HttpMethod.Delete;
            message.RequestUri = new Uri(surl);
            message.Content = new StringContent(sJsonString, Encoding.UTF8, "application/json");
            return await ProcessHttpRequestMessage(message, Globals, headers);

        }


        private static async Task<dynamic> ProcessHttpRequestMessage(HttpRequestMessage message, Globals Globals, ImportToolToolHttpHeaders headers = null)
        {
            try
            {
                if (headers != null)
                {
                    using var header = headers.GetEnumerator();
                    while (header.MoveNext())
                    {
                        message.Headers.Add(header.Current.Key, header.Current.Value);
                    }
                }
                HttpClient client = new HttpClient();
                client.Timeout = TimeSpan.FromMinutes(Globals.appsettingsConfig.HttpClientTimeOut);
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.SystemDefault | SecurityProtocolType.Tls12;
                var response = await client.SendAsync(message);
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return null;
        }
        //sbose34 added for RMA - 103026-end

        //sbose34 added a paramter Globals class 

        //sbose34 added a paramter Globals class 
        public static void GetConfiguration(Globals Globals)
        {

            LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ReadConfiguration", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
            Globals.appsettingsConfig = new AppsettingsConfig();
            Globals.appsettingsConfig.rmAApiUrl = Globals.RiskmasterAPI.EndsWith("/") ? Globals.RiskmasterAPI.Substring(0, Globals.RiskmasterAPI.Length - 1) : Globals.RiskmasterAPI;
            Globals.appsettingsConfig.claimsApiUrl = Globals.ClaimsAPI.EndsWith("/") ? Globals.ClaimsAPI.Substring(0, Globals.ClaimsAPI.Length - 1) : Globals.ClaimsAPI;
            Globals.appsettingsConfig.HttpClientTimeOut = Convert.ToInt32(Globals.HTTPClientTimeOut);
            Globals.appsettingsConfig.filedownloadpath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ImportResources");


        }
        //sbose34 converts the method from static to non static
        public object GetPropertyValue(string spropertyvalue, MappingConfigField config, List<string> requiredfieldvalidation,Globals Globals)
        {
            object propertyvalue = null;

            //sbose34 added for RMA-96337:Start
            string requirefieldvalue = spropertyvalue.Trim();
            
            if (config.Required && string.IsNullOrEmpty(requirefieldvalue))
            {
                requiredfieldvalidation.Add("Field name " + config.SourceFieldName + " is required.");
            }
            //sbose34 added for RMA-96337:End

            switch (config.Type.ToUpper())
            {
                case "BOOL":
                    propertyvalue = BoolPropertyCheck(spropertyvalue, config );
                    break;
                case "DOUBLE":
                    propertyvalue = 0;
                    if (!string.IsNullOrEmpty(spropertyvalue.Trim()))
                    {
                        propertyvalue = Convert.ToDouble(spropertyvalue);
                    }
                    break;
                case "CODES":
                    dynamic codes = new ExpandoObject();
                    codes.id = 0;
                    codes.desc = string.Empty;
                    codes.CodeTable = config.CodesTable;
                    codes.ShortCode = spropertyvalue;
                    propertyvalue = codes;

                    break;
                case "INT":
                    propertyvalue = 0;
                    if (!string.IsNullOrEmpty(spropertyvalue.Trim()))
                    {
                        propertyvalue = Convert.ToInt32(spropertyvalue);
                    }
                    break;
                case "LONG":
                    propertyvalue = 0;
                    if (!string.IsNullOrEmpty(spropertyvalue.Trim()))
                    {
                        propertyvalue = Convert.ToInt64(spropertyvalue);
                    }
                    break;
                case "DATE":

                    propertyvalue = ValidateDate(spropertyvalue, config, requiredfieldvalidation, propertyvalue,Globals);
                    break;

                //sbose34 added for supplemental fields
                case "SUPPTYPEPRIMARYKEY":
                    dynamic supptypeprimarykey = new ExpandoObject();
                    supptypeprimarykey.caption = config.Caption;
                    supptypeprimarykey.fieldName = config.PropertyName;
                    supptypeprimarykey.fieldType = config.Type;
                    supptypeprimarykey.supptablename = config.SuppTableName;
                    supptypeprimarykey.value = spropertyvalue;
                    propertyvalue = supptypeprimarykey;
                    break;

                case "SUPPTYPETEXT":
                    dynamic supptypetext = new ExpandoObject();
                    supptypetext.caption = config.Caption;
                    supptypetext.fieldName = config.PropertyName;
                    supptypetext.fieldType = config.Type;
                    supptypetext.supptablename = config.SuppTableName;
                    supptypetext.value = ValidateText(spropertyvalue,config,requiredfieldvalidation,supptypetext);
                    propertyvalue = supptypetext;
                    break;
                case "SUPPTYPECODE":
                    dynamic code = new ExpandoObject();
                    code.caption = config.Caption;
                    code.fieldName = config.PropertyName;
                    code.fieldType = config.Type;
                    code.supptablename = config.SuppTableName;
                    code.value = new ExpandoObject();
                    code.value.id = 0;
                    code.value.desc = String.Empty;
                    code.value.ShortCode = spropertyvalue;
                    propertyvalue = code;
                    break;
                case "SUPPTYPEDATE":
                    dynamic date = new ExpandoObject();
                    date.caption = config.Caption;
                    date.fieldName = config.PropertyName;
                    date.fieldType = config.Type;
                    date.format = config.Format;
                    date.supptablename = config.SuppTableName;
                    date.value = ValidateDate(spropertyvalue, config, requiredfieldvalidation, propertyvalue,Globals);
                    propertyvalue = date;
                    break;
                case "SUPPTYPENUMBER":
                    dynamic number = new ExpandoObject();
                    number.caption = config.Caption;
                    number.fieldName = config.PropertyName;
                    number.fieldType = config.Type;
                    number.supptablename = config.SuppTableName;
                    number.value = ValidateNumber(spropertyvalue,requiredfieldvalidation,number);
                    propertyvalue = number;
                    break;
                case "SUPPTYPECURRENCY":
                    dynamic currency = new ExpandoObject();
                    currency.caption = config.Caption;
                    currency.fieldName = config.PropertyName;
                    currency.fieldType = config.Type;
                    currency.supptablename = config.SuppTableName;
                    currency.value = spropertyvalue;
                    propertyvalue = currency;
                    break;
                case "SUPPTYPECHECKBOX":
                    dynamic checkbox = new ExpandoObject();
                    checkbox.caption = config.Caption;
                    checkbox.fieldName = config.PropertyName;
                    checkbox.fieldType = config.Type;
                    checkbox.supptablename = config.SuppTableName;
                    checkbox.value = spropertyvalue;
                    propertyvalue = checkbox;
                    break;
                case "SUPPTYPEEMAIL":
                    dynamic email = new ExpandoObject();
                    email.caption = config.Caption;
                    email.fieldName = config.PropertyName;
                    email.fieldType = config.Type;
                    email.supptablename = config.SuppTableName;
                    email.value = spropertyvalue;
                    propertyvalue = email;
                    break;
                case "SUPPTYPEFREETEXT":
                    dynamic freetext = new ExpandoObject();
                    freetext.caption = config.Caption;
                    freetext.fieldName = config.PropertyName;
                    freetext.fieldType = config.Type;
                    freetext.supptablename = config.SuppTableName;
                    freetext.value = spropertyvalue;
                    propertyvalue = freetext;
                    break;
                case "SUPPTYPEENTITY":
                    dynamic entity = new ExpandoObject();
                    entity.caption = config.Caption;
                    entity.fieldName = config.PropertyName;
                    entity.fieldType = config.Type;
                    entity.supptablename = config.SuppTableName;
                    entity.value = new ExpandoObject();
                    SetEntityLookupId(entity, spropertyvalue);
                    entity.value.desc = String.Empty;
                    propertyvalue = entity;
                    break;
                case "SUPPTYPEHTML":
                    dynamic html = new ExpandoObject();
                    html.caption = config.Caption;
                    html.fieldName = config.PropertyName;
                    html.fieldType = config.Type;
                    html.supptablename = config.SuppTableName;
                    html.value = spropertyvalue;
                    propertyvalue = html;
                    break;
                case "SUPPTYPESTATE":
                    dynamic state = new ExpandoObject();
                    state.caption = config.Caption;
                    state.fieldName = config.PropertyName;
                    state.fieldType = config.Type;
                    state.supptablename = config.SuppTableName;
                    state.value = new ExpandoObject();
                    state.value.id = 0;
                    state.value.desc = String.Empty;
                    state.value.ShortCode = spropertyvalue;
                    propertyvalue = state;
                    break;
                case "SUPPTYPETIME":
                    dynamic time = new ExpandoObject();
                    time.caption = config.Caption;
                    time.fieldName = config.PropertyName;
                    time.fieldType = config.Type;
                    time.supptablename = config.SuppTableName;
                    time.value = spropertyvalue;
                    propertyvalue = time;
                    ValidateTime(spropertyvalue, config, requiredfieldvalidation);
                    break;
                case "SUPPTYPECLAIMLOOKUP":
                    dynamic claimlookup = new ExpandoObject();
                    claimlookup.caption = config.Caption;
                    claimlookup.fieldName = config.PropertyName;
                    claimlookup.fieldType = config.Type;
                    claimlookup.supptablename = config.SuppTableName;
                    claimlookup.value = new ExpandoObject();
                    claimlookup.value.id = 0;
                    claimlookup.value.desc = spropertyvalue;
                    propertyvalue = claimlookup;
                    break;
                case "SUPPTYPEEVENTLOOKUP":
                    dynamic eventlookup = new ExpandoObject();
                    eventlookup.caption = config.Caption;
                    eventlookup.fieldName = config.PropertyName;
                    eventlookup.fieldType = config.Type;
                    eventlookup.supptablename = config.SuppTableName;
                    eventlookup.value = new ExpandoObject();
                    eventlookup.value.id = 0;
                    eventlookup.value.desc = spropertyvalue;
                    propertyvalue = eventlookup;
                    break;
                case "SUPPTYPEVEHICLELOOKUP":
                    dynamic vehiclelookup = new ExpandoObject();
                    vehiclelookup.caption = config.Caption;
                    vehiclelookup.fieldName = config.PropertyName;
                    vehiclelookup.fieldType = config.Type;
                    vehiclelookup.value = spropertyvalue;
                    propertyvalue = vehiclelookup;
                    break;
                case "SUPPTYPEUSERLOOKUP":
                    var userlookup = new ExpandoObject() as IDictionary<string, dynamic>;
                    userlookup.Add("caption", config.Caption);
                    userlookup.Add("fieldName", config.PropertyName);
                    userlookup.Add("fieldType", config.Type);
                    userlookup.Add("supptablename", config.SuppTableName);
                    List<dynamic> objList = new List<dynamic>();
                    userlookup.Add("values", objList);
                    dynamic objdict = new ExpandoObject();
                    objdict.name = String.Empty;
                    if (string.IsNullOrEmpty(spropertyvalue))
                    {
                        objdict.groupID = 0;

                    }
                    else
                    {
                        objdict.groupID = spropertyvalue;

                    }
                    objdict.userID = 0;
                    objdict.type = string.Empty;
                    objList.Add(objdict);
                    propertyvalue = userlookup;
                    break;
                case "SUPPTYPEMEMO":
                    dynamic memo = new ExpandoObject();
                    memo.caption = config.Caption;
                    memo.fieldName = config.PropertyName;
                    memo.fieldType = config.Type;
                    memo.supptablename = config.SuppTableName;
                    memo.value = spropertyvalue;
                    propertyvalue = memo;
                    break;
                case "SUPPTYPEMULTIENTITY":
                    var multientity = new ExpandoObject() as IDictionary<string, dynamic>;
                    multientity.Add("caption", config.Caption);
                    multientity.Add("fieldName", config.PropertyName);
                    multientity.Add("fieldType", config.Type);
                    multientity.Add("supptablename", config.SuppTableName);
                    List<dynamic> list = new List<dynamic>();
                    multientity.Add("values", list);
                    string[] split = spropertyvalue.Split(config.Delimeter);
                    Multiplecodesupplemental(split, list, config.Type);
                    propertyvalue = multientity;
                    break;
                case "SUPPTYPEMULTISTATE":
                    var multistate = new ExpandoObject() as IDictionary<string, dynamic>;
                    multistate.Add("caption", config.Caption);
                    multistate.Add("fieldName", config.PropertyName);
                    multistate.Add("fieldType", config.Type);
                    multistate.Add("supptablename", config.SuppTableName);
                    List<dynamic> multilist = new List<dynamic>();
                    multistate.Add("values", multilist);
                    string[] multisplit = spropertyvalue.Split(config.Delimeter);
                    Multiplecodesupplemental(multisplit, multilist, config.Type);
                    propertyvalue = multistate;
                    break;
                case "SUPPTYPEMULTICODE":
                    var multicode = new ExpandoObject() as IDictionary<string, dynamic>;
                    multicode.Add("caption", config.Caption);
                    multicode.Add("fieldName", config.PropertyName);
                    multicode.Add("fieldType", config.Type);
                    multicode.Add("supptablename", config.SuppTableName);
                    List<dynamic> multicodelist = new List<dynamic>();
                    multicode.Add("values", multicodelist);
                    string[] multicodesplit = spropertyvalue.Split(config.Delimeter);
                    Multiplecodesupplemental(multicodesplit, multicodelist, config.Type);
                    propertyvalue = multicode;
                    break;

                default:
                    propertyvalue = spropertyvalue;
                    break;
            }
            return propertyvalue;
        }

        public static dynamic ValidateNumber(string spropertyvalue, List<string> requiredfieldvalidation,dynamic number)
        {
            if (!Information.IsNumeric(spropertyvalue))
            {
                requiredfieldvalidation.Add("Value provided for " + number.fieldName + " in import file must be a number.");
            }
            return spropertyvalue;
        }

        public static dynamic ValidateText(string spropertyvalue,MappingConfigField config, List<string> requiredfieldvalidation, dynamic supptypetext)
        {
            if (config.DataBaseFieldSize != 0 && spropertyvalue.Length > config.DataBaseFieldSize)
            {
              requiredfieldvalidation.Add("Length provided for the value of " + supptypetext.fieldName +" in import file should be less than the given size of the column in Supplemental Field Data.");
            }
            
            return spropertyvalue;
        }
         //sbose34 added for entitylookupid
        public static void SetEntityLookupId(dynamic entity, string spropertyvalue)
        {
            if (string.IsNullOrEmpty(spropertyvalue))
            {
                entity.value.id = 0;
            }
            else
            {
                entity.value.id = spropertyvalue;
            }

        }
        //sbose34 converts the method from static to non static
        //sbose34 added for multiple supplemental fields
        public static void Multiplecodesupplemental(string[] multisplit, List<dynamic> multicodelist, string Type)
        {

            foreach (string split1 in multisplit)
            {
                dynamic obj = new ExpandoObject();
                if (Type.ToUpper() == "SUPPTYPEMULTIENTITY")
                {
                    if (string.IsNullOrEmpty(split1))
                    {
                        obj.id = 0;
                    }
                    else
                    {
                        obj.id = split1;
                    }
                    obj.shortCode = String.Empty;
                }
                else
                {
                    obj.id = 0;
                    obj.shortCode = split1;
                }
                obj.desc = String.Empty;
                multicodelist.Add(obj);
            }
        }

        //sbose34 added for supplemental fields
        public static void ValidateTime(string spropertyvalue, MappingConfigField config, List<string> requiredfieldvalidation)
        {
            DateTime temp;
            
            if (!string.IsNullOrEmpty(spropertyvalue.Trim()) && !DateTime.TryParseExact(spropertyvalue, "HHmmss", CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out temp))
            {
                requiredfieldvalidation.Add("Time format invalid for column " + config.SourceFieldName);
            }

        }
        //sbose34 converts the method from static to non static
        public static object ValidateDate(string spropertyvalue, MappingConfigField config, List<string> requiredfieldvalidation, object propertyvalue, Globals Globals)
        {
            DateTime temp;

            if (!string.IsNullOrEmpty(spropertyvalue.Trim()))
            {
                if(string.IsNullOrEmpty(config.Format))
                {
                    config.Format = Globals.Metadata.DateFormat;
                }
                if (!DateTime.TryParseExact(spropertyvalue, config.Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out temp))
                {
                    requiredfieldvalidation.Add("Date format invalid for column " + config.SourceFieldName);
                }
                switch (config.Format)
                {
                    case "yyyyMMdd":
                        propertyvalue = Dateconversioncheck(spropertyvalue, config, propertyvalue);
                        break;
                    case "MMddyy":
                        propertyvalue = spropertyvalue.Substring(0, 2) + "/" + spropertyvalue.Substring(2, 2) + "/" + spropertyvalue.Substring(4, 2);
                    break;

                    default:
                        requiredfieldvalidation.Add("Date format invalid for column " + config.SourceFieldName);
                   break;
                }
            }
            return propertyvalue;

        }
        public static object Dateconversioncheck(string spropertyvalue, MappingConfigField config, object propertyvalue)
        {
            if (config.Dateconversion != "false")
            {
                propertyvalue = spropertyvalue.Substring(4, 2) + "/" + spropertyvalue.Substring(6, 2) + "/" + spropertyvalue.Substring(0, 4);
                return propertyvalue;
            }
            else
            {
                propertyvalue = spropertyvalue;
                return propertyvalue;
            } 
        }
        //sbose34 added for Corvel MDB & PIPE
        //sbose34 converts the method from static to non static
        public static object GetPropertyValueCorvel(MappingConfigField config)
        {
            object propertyvalue = null;

            switch (config.Type.ToUpper())
            {
                case "BOOL":

                    propertyvalue = false;

                    break;
                case "DOUBLE":
                    propertyvalue = 0;

                    break;
                case "CODES":
                    dynamic codes = new ExpandoObject();
                    codes.id = 0;
                    codes.desc = string.Empty;
                    codes.CodeTable = config.CodesTable;
                    codes.ShortCode = string.Empty;
                    propertyvalue = codes;

                    break;
                case "INT":
                    propertyvalue = 0;

                    break;
                case "LONG":
                    propertyvalue = 0;

                    break;
                case "DATE":
                    propertyvalue = string.Empty;
                    break;
                default:
                    propertyvalue = "";
                    break;
            }
            return propertyvalue;
        }

        public static bool BoolPropertyCheck(string spropertyvalue, MappingConfigField config)
        {
            string positiveCriteria = string.IsNullOrEmpty(config.PositiveCriteria) ? "-1|y" : config.PositiveCriteria;

            if (Regex.IsMatch(spropertyvalue, "(?i)^(?:" + positiveCriteria + ")$"))
            {
               return true;
            }
            
            return false;
        }
    }
}
