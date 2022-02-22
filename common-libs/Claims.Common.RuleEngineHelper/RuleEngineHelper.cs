using Newtonsoft.Json;
using Claims.BusinessRule.DataModel;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Scripting;
using Claims.Security;
using Claims.Settings;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using Microsoft.Extensions.Configuration;
using Claims.Cache;

namespace Claims.Common.RuleEngineHelper
{
    public class RuleEngineHelper
    {
        int m_ClientId = 0;
        UserLogin userlogin = null;
        private const string m_assemblyNameOfModel = "Riskmaster.BusinessRule.DataModel";
        private const string m_assemblyNameOfMethod = "Riskmaster.Common.rmARuleEngine";
        private string m_businessRuleTableName = "VBS_BUSINESS_RULE_SCRIPTS";
        private string m_businessRuleDllName = "RMXBusinessRuleCustomScripts.dll";
        private string m_vpmsApiToken = string.Empty;
        public bool CheckPackageImport = false;
        public List<BusinessRuleMethodModelMap> LstBusinessRuleMethodModelMap { get; set; }
        public RuleEngineObject objRuleEngine = null;

        public Hashtable ScriptWarningErrors;
        public Hashtable ScriptValidationErrors;
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;
        public RuleEngineHelper(string sUserName, string sDSNName, int iClientId, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;
            m_ClientId = iClientId;
            userlogin = new UserLogin(sUserName, sDSNName, iClientId, configuration, connectionStrings);
            objRuleEngine = new RuleEngineObject();
            ScriptWarningErrors = new Hashtable();
            ScriptValidationErrors = new Hashtable();
        }
        public RuleEngineHelper(UserLogin p_userLogin, int iClientId)
        {
            m_ClientId = iClientId;
            userlogin = p_userLogin;
            this.configuration = userlogin.Configuration;
            this.connectionStrings = userlogin.ConnectionStrings;
            objRuleEngine = new RuleEngineObject();
            ScriptWarningErrors = new Hashtable();
            ScriptValidationErrors = new Hashtable();
        }

        private bool IsPackageSuccessfullyImported(int iFuncId)
        {
            string sImportStatus = string.Empty;
            using (DbReader objRdr = DbFactory.GetDbReader(userlogin.objRiskmasterDatabase.ConnectionString, "SELECT IMPORT_STATUS FROM PACKAGE_IMPORT_VERSION WHERE  FUNCTIONALITY_ID =" + iFuncId + " ORDER BY ROW_ID DESC"))
            {
                if (objRdr.Read())
                {
                    sImportStatus = Conversion.ConvertObjToStr(objRdr.GetValue("IMPORT_STATUS"));
                }
            }
            if (string.IsNullOrEmpty(sImportStatus) || string.Equals(sImportStatus, "SUCCESS", StringComparison.InvariantCultureIgnoreCase))
            {
                return true;
            }
            return false;
        }
        public dynamic PostRequestToRuleEngine(RuleEngineObject objRuleEngineobject)
        {
            dynamic obj = null;
            try
            {
                LocalCache objCache = new LocalCache(userlogin.objRiskmasterDatabase.ConnectionString, m_ClientId, this.configuration, this.connectionStrings);
                object modelClassInstance;
                //string sRuleengine = "RULEEDITOR";
                //switch (sRuleengine)
                SysSettings oSettings = new SysSettings(userlogin.objRiskmasterDatabase.ConnectionString, m_ClientId, this.configuration, this.connectionStrings);
                if (objRuleEngineobject.RuleEngineId == 0)
                {
                    throw new RMAppException("(" + objCache.GetCodeDesc(objCache.GetCodeId(objRuleEngineobject.FunctionalityName, "BUSSINESS_FUNCTIONS")) + ")" + " " + Globalization.GetString("RuleEngineHelper.RuleEngineNotDefined", m_ClientId) + Globalization.GetString("RuleEngineHelper.CheckMapping", m_ClientId));
                }
                if (oSettings.UseRuleEngine)
                {
                    switch (objCache.GetShortCode(RuleEngineType(objRuleEngineobject.RuleEngineId)))
                    {
                        case "RULEEDITOR":
                            try
                            {
                                if (CheckPackageImport && !IsPackageSuccessfullyImported(objCache.GetCodeId(objRuleEngineobject.FunctionalityName, "BUSSINESS_FUNCTIONS")))
                                {
                                    throw new Exception(Globalization.GetString("RuleEngineHelper.PackageNotImportedSuccessfully", m_ClientId));
                                }
                                
                                modelClassInstance = objRuleEngineobject.ParameterObject;
                                (modelClassInstance as RuleEngineBaseModel).ClientId = m_ClientId;
                                (modelClassInstance as RuleEngineBaseModel).UserLogin = userlogin;
                                BusinessRuleScriptEngine objBRSEobject = new BusinessRuleScriptEngine(userlogin, userlogin.objRiskmasterDatabase.ConnectionString, m_ClientId);

                                ScriptEngine objScriptEngine=objBRSEobject.InitilizeBusinessRuleScriptEngine(m_businessRuleTableName, m_businessRuleDllName);

                            obj = ExecuteScriptEditor(objRuleEngineobject.BusinessRuleMethodModelMapObject.MethodName, modelClassInstance, objScriptEngine, objBRSEobject);

                            //ScriptWarningErrors = new Hashtable();
                            ScriptWarningErrors = objBRSEobject.ScriptWarningErrors;

                                //ScriptValidationErrors = new Hashtable();
                                ScriptValidationErrors = objBRSEobject.ScriptValidationErrors;
                            }
                            catch (Exception e)
                            {
                                
                                if (e.Message == "METHODNOTFOUND")
                                {
                                    throw new ExceptionTypes.ScriptException(Globalization.GetString("RuleEngineHelper.RuleEditor.ScriptErrorPart1", m_ClientId) + " " + objRuleEngineobject.FunctionalityName + " " + Globalization.GetString("RuleEngineHelper.RuleEditor.ScriptErrorPart2", m_ClientId) + " " + objCache.GetShortCode(RuleEngineType(objRuleEngineobject.RuleEngineId)) + " " + Globalization.GetString("RuleEngineHelper.RuleEditor.ScriptErrorPart3", m_ClientId));
                                }
                                else
                                {
                                    throw new Exception(Globalization.GetString("RuleEngineHelper.RuleEditor.ScriptErrorPart1", m_ClientId) + " " + objRuleEngineobject.FunctionalityName + " " + Globalization.GetString("RuleEngineHelper.RuleEditor.ScriptErrorPart2", m_ClientId) + " " + objCache.GetShortCode(RuleEngineType(objRuleEngineobject.RuleEngineId)) + " , " + e.Message);
                                }
                            }

                        break;
                    case "VPMS":
                            var objRuleEngineDoc = XDocument.Load(RMConfigurationManager.GetAppSetting(this.configuration, "BasePath") + @"\appfiles\RuleEngine\RuleEngine.xml");
                        XElement objele = objRuleEngineDoc.XPathSelectElement("./RuleEngine//" + objRuleEngineobject.FunctionalityName + "//" + objRuleEngineobject.FunctionName);
                        Object objClassObject = objRuleEngineobject.ParameterObject;
                        VPMSInputModel objVpmsInputModel = new VPMSInputModel();
                        if (objele != null)
                        {
                            IEnumerable<XElement> objArgList = objele.Descendants();
                            var xVpmFileName = objele.Attribute("VPMFileName");
                            if (xVpmFileName != null)
                            {
                                objVpmsInputModel.VPMFileName = xVpmFileName.Value;
                            }
                            var xVpmFunctionName = objele.Attribute("VPMFunctionName");
                            if (xVpmFunctionName != null)
                            {
                                objVpmsInputModel.FunctionToCall = xVpmFunctionName.Value;
                            }
                            objVpmsInputModel.Inputobject = new List<VPMSInputobject>();
                            foreach (var prop in objClassObject.GetType().GetProperties())
                            {
                                XElement objTempEle = objArgList.FirstOrDefault(node => node.Attribute("rmAArgumentName") != null && (prop.Name).Equals((string)node.Attribute("rmAArgumentName")));
                                if (objTempEle != null)
                                {
                                    VPMSInputobject objVpmsInputobject = new VPMSInputobject();
                                    XAttribute xAttribute = objTempEle.Attribute("VPMArgumentName");
                                    if (xAttribute != null)
                                    {
                                        objVpmsInputobject.InputObjectName = xAttribute.Value;

                                        if ((objTempEle.Attribute("rmAType") != null) && (objTempEle.Attribute("rmAType").Value == "bool"))
                                        {
                                            if (Conversion.ConvertStrToBool(prop.GetValue(objClassObject, null).ToString()))
                                            {

                                                    objVpmsInputobject.InputObjectValue = "1";
                                                }
                                                else
                                                {
                                                    objVpmsInputobject.InputObjectValue = "0";
                                                }
                                            }
                                            else
                                            {
                                                objVpmsInputobject.InputObjectValue = prop.GetValue(objClassObject, null).ToString();
                                            }
                                            objVpmsInputModel.Inputobject.Add(objVpmsInputobject);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                throw new ExceptionTypes.ScriptException(Globalization.GetString("RuleEngineHelper.VPMS.RuleEngineXmlNotFoundPart1", m_ClientId) +" " + objRuleEngineobject.FunctionalityName +" , " + Globalization.GetString("RuleEngineHelper.VPMS.RuleEngineXmlNotFoundPart2", m_ClientId));
                            }

                            if (string.IsNullOrEmpty(m_vpmsApiToken))
                            {
                                m_vpmsApiToken = AuthorizeVpmsApi(RuleEngineDomain(objRuleEngineobject.RuleEngineId), objRuleEngineobject.FunctionalityName);
                            }

                            var vpmsResponse = PostRequestToVPMSAPI(objVpmsInputModel, RuleEngineDomain(objRuleEngineobject.RuleEngineId) , objRuleEngineobject.FunctionalityName);

                        var objClassInstant = CreateClassInstance(m_assemblyNameOfModel, objRuleEngineobject.BusinessRuleMethodModelMapObject.ModelClassName);
                        var objPropColl = objClassInstant.GetType().GetProperties();
                        var myProp = objPropColl.FirstOrDefault(p => p.Name == "BusinessRuleModelOut");
                        if (myProp != null)
                        {
                            myProp.SetValue(objClassInstant, vpmsResponse);
                        }
                        obj = objClassInstant;

                            break;
                            //case "RMA":
                            //default:
                            //modelClassInstance = objRuleEngineobject.ParameterObject;
                            //var methodClassInstance = CreateClassInstance(m_assemblyNameOfMethod, objRuleEngineobject.BusinessRuleMethodModelMapObject.MethodClassName);
                            //var type = methodClassInstance.GetType();
                            //var methodInfo = type.GetMethod(objRuleEngineobject.BusinessRuleMethodModelMapObject.MethodName);
                            //if (methodInfo != null)
                            //{
                            //    obj = methodInfo.Invoke(methodClassInstance, new object[] { modelClassInstance });
                            //    if (obj == null)
                            //    {
                            //        obj = modelClassInstance;
                            //    }
                            //}
                            //break;
                    }
                }
                else
                {
                    throw new Exception(objRuleEngineobject.FunctionalityName + " " +Globalization.GetString("RuleEngineHelper.RuleEngineSettingDisabledPart1", m_ClientId) + ", " + Globalization.GetString("RuleEngineHelper.RuleEngineSettingDisabledPart2", m_ClientId));
                }
            }
            catch (RMAppException e)
            {
                m_vpmsApiToken = string.Empty;
                throw e;
            }
            catch (Exception e)
            {
                m_vpmsApiToken = string.Empty;
                throw e;
            }
            return obj;
        }

        private object GetInstantiatedClass(RuleEngineObject objRuleEngineobject)
        {
            var objClassInstant = CreateClassInstance(m_assemblyNameOfModel, objRuleEngineobject.BusinessRuleMethodModelMapObject.ModelClassName);
            var objPropColl = objClassInstant.GetType().GetProperties();
            foreach (var dicnObj in objRuleEngineobject.InputObject)
            {
                string dicnKey = dicnObj.Key;
                var myProp = objPropColl.FirstOrDefault(p => p.Name == dicnKey);
                if (myProp != null)
                {
                    myProp.SetValue(objClassInstant, dicnObj.Value);
                }
            }
            return objClassInstant;
        }

        public object CreateClassInstance(string assemblyName, string classNameToBeInstantiated)
        {
            Assembly assembly;
            if (string.IsNullOrWhiteSpace(assemblyName))
            {
                assembly = Assembly.GetExecutingAssembly();
            }
            else
            {
                assembly = Assembly.Load(assemblyName);
            }
            var type = assembly.GetTypes().First(t => t.Name == classNameToBeInstantiated);
            return Activator.CreateInstance(type);
        }

        private string Serialize<T>(T obj)
        {
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(obj.GetType());
            MemoryStream ms = new MemoryStream();
            serializer.WriteObject(ms, obj);
            string retVal = Encoding.UTF8.GetString(ms.ToArray());
            ms.Close();
            return retVal;
        }

        public dynamic PostRequestToVPMSAPI(VPMSInputModel objInputModel, string sMachineIP , string functionalityName)
        {
            HttpClient client = new HttpClient();
            string sJsonString = string.Empty;
            try
            {
                client.BaseAddress = new Uri(sMachineIP + "/VPMSAPI/VPMS");
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", m_vpmsApiToken);
                sJsonString = Serialize(objInputModel);
                string urlParameters = string.Empty;
                HttpResponseMessage response = client.PostAsync(urlParameters, new StringContent(sJsonString, Encoding.UTF8, "application/json")).Result;
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    throw new RMAppException(Globalization.GetString("RuleEngineHelper.AuthorizeVpmsApi.ErrorPart1", m_ClientId)+ " " + functionalityName + ", "+ Globalization.GetString("RuleEngineHelper.AuthorizeVpmsApi.ErrorPart2", m_ClientId));
                }
                Dictionary<string, string> result = JsonConvert.DeserializeObject<Dictionary<string, string>>(response.Content.ReadAsStringAsync().Result);

                if (result.Keys.Count > 0)
                {
                    if (result["Output"] != null)
                    {
                        return result["Output"];
                    }
                    else if (result["ErrorMessage"] != null)
                    {
                        if (result["ErrorMessage"] == "Trying to use session with invalid id: 0.")
                        {
                            throw new RMAppException(functionalityName + " " + Globalization.GetString("RuleEngineHelper.VPMFileNotExistsPart1", m_ClientId) + ", " + Globalization.GetString("RuleEngineHelper.VPMFileNotExistsPart2", m_ClientId));
                        }
                        else
                        {
                            throw new RMAppException(result["ErrorMessage"]);
                        }
                    }

                }

                return null;
            }
            catch (RMAppException e)
            {
                throw e;
            }
            catch (Exception e)
            {
                throw new RMAppException(Globalization.GetString("RuleEngineHelper.PostRequestToAPI", m_ClientId), e);
            }

        }

        // Authorization Call for VPMS Service
        public dynamic AuthorizeVpmsApi(string sMachineIP,string functionalityName)
        {
            HttpClient client = new HttpClient();
            string sJsonString = string.Empty;
            string licenseKey = string.Empty;
            string encryptedLicenseKey = string.Empty;
            try
            {
                licenseKey = ReadLicenseFile();
                encryptedLicenseKey = EncryptionHelper.Encrypt(licenseKey);
                LoginRequest objLoginnRequest = new LoginRequest()
                {
                    EncryptedLicenseKey = encryptedLicenseKey
                };

                client.BaseAddress = new Uri(sMachineIP + "/VPMSAPI/AUTHENTICATE");
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                sJsonString = Serialize(objLoginnRequest);
                string urlParameters = string.Empty;
                HttpResponseMessage response = client.PostAsync(urlParameters, new StringContent(sJsonString, Encoding.UTF8, "application/json")).Result;
                if(response.StatusCode != HttpStatusCode.OK)
                {
                    throw new RMAppException(HttpStatusCode.Unauthorized.ToString() + ", " + Globalization.GetString("RuleEngineHelper.AuthorizeVpmsApi.ErrorPart1", m_ClientId) + " "+ functionalityName + ", "+ Globalization.GetString("RuleEngineHelper.AuthorizeVpmsApi.ErrorPart2", m_ClientId));
                }
                LoginResponse objLoginResponse = new LoginResponse();
                objLoginResponse = JsonConvert.DeserializeObject<LoginResponse>(response.Content.ReadAsStringAsync().Result);
                if (objLoginResponse.responseMsg.StatusCode == HttpStatusCode.OK)
                {
                    return objLoginResponse.Token;
                }
                else
                {
                    throw new RMAppException(HttpStatusCode.Unauthorized.ToString());
                }
            }
            catch (RMAppException e)
            {
                throw e;
            }
            catch (Exception e)
            {
                throw new RMAppException(Globalization.GetString("RuleEngineHelper.PostRequestToAPI", m_ClientId), e);
            }
        }

        public void RuleEngineforFunctionality(string functionalityName, ref int iRuleEngineType, ref int iRuleEngineID, ref int iFunctionalityId)
        {
            LocalCache localCache = null;
            try
            {
                localCache = new LocalCache(userlogin.objRiskmasterDatabase.ConnectionString, m_ClientId, this.configuration, this.connectionStrings);

                using (DbReader objRdr = DbFactory.ExecuteReader(userlogin.objRiskmasterDatabase.ConnectionString, "SELECT FRM.FUNCTIONALITY_ID, RES.ROW_ID,RES.RULE_ENGINE_TYPE FROM FUNC_RULE_ENGINE_MAPPING FRM INNER JOIN RULE_ENGINE_SETUP RES ON RES.ROW_ID=FRM.RULE_ENGINE_ID WHERE FRM.FUNCTIONALITY_ID = "+ localCache.GetCodeId(functionalityName, "BUSSINESS_FUNCTIONS")))
                {
                    if (objRdr.Read())
                    {
                        iRuleEngineID = Conversion.ConvertObjToInt(objRdr.GetValue("ROW_ID"), m_ClientId);
                        iRuleEngineType = Conversion.ConvertObjToInt(objRdr.GetValue("RULE_ENGINE_TYPE"), m_ClientId);
                        iFunctionalityId = localCache.GetCodeId(functionalityName, "BUSSINESS_FUNCTIONS");

                    }
                }

                //if (iRuleEngineType == 0)
                //{
                //    localCache = new LocalCache(userlogin.objRiskmasterDatabase.ConnectionString, m_ClientId);

                //    iRuleEngineType = localCache.GetCodeId("RMA", "RULE_ENGINE_TYPE");
                //}
            }
            catch (Exception e)
            {
                throw e;
            }


        }

        public int RuleEngineType(int iRuleEngineID)
        {
            try
            {
                int iRuleEngineType = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(userlogin.objRiskmasterDatabase.ConnectionString, "SELECT RULE_ENGINE_TYPE FROM RULE_ENGINE_SETUP WHERE ROW_ID=" + iRuleEngineID), m_ClientId);
                return iRuleEngineType;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public string RuleEngineDomain(int iRuleEngineID)
        {
            string sRuleEngineIP = string.Empty;
            try
            {
                using (DbReader objRdr = DbFactory.ExecuteReader(userlogin.objRiskmasterDatabase.ConnectionString, "SELECT RULE_ENGINE_IP,IS_HTTPS FROM RULE_ENGINE_SETUP WHERE ROW_ID=" + iRuleEngineID))
                {
                    if (objRdr.Read())
                    {
                        if (Conversion.ConvertObjToBool(objRdr.GetValue("IS_HTTPS"), m_ClientId))
                        {
                            sRuleEngineIP = "https://" + Conversion.ConvertObjToStr(objRdr.GetValue("RULE_ENGINE_IP"));
                        }
                        else
                        {
                            sRuleEngineIP = "http://" + Conversion.ConvertObjToStr(objRdr.GetValue("RULE_ENGINE_IP"));
                        }
                    }
                }
                return sRuleEngineIP;
            }
            catch (Exception e)
            {
                throw e;
            }


        }

       public  dynamic ExecuteScriptEditor(string scriptEngineFunctionName, object classInstance, ScriptEngine objScriptEngine,BusinessRuleScriptEngine objBRSEobject)
        {
            if (!string.IsNullOrWhiteSpace(scriptEngineFunctionName))
            {
               object value = objScriptEngine.RunScriptMethod(scriptEngineFunctionName, classInstance);
                if ((value == null && (classInstance as RuleEngineBaseModel).BusinessRuleModelOut == null)  && (objBRSEobject.ScriptValidationErrors.Count == 0) && (objBRSEobject.ScriptWarningErrors.Count ==0))
                {
                    throw new Exception("METHODNOTFOUND");
                }
            }
            return classInstance;
        }

        public List<BusinessRuleMethodModelMap> GetBusinessRuleMethodModelMap(string functionalityName)
        {
            List<BusinessRuleMethodModelMap> lstBusinessRuleMethodModelMap = new List<BusinessRuleMethodModelMap>();
            LocalCache objCache = new LocalCache(userlogin.objRiskmasterDatabase.ConnectionString, m_ClientId, this.configuration, this.connectionStrings);

            using (DbReader objRdr = DbFactory.ExecuteReader(userlogin.objRiskmasterDatabase.ConnectionString,
                    "SELECT * FROM BR_METHOD_MODEL_MAPPING WHERE FUNCTIONALITY_ID =" + objCache.GetCodeId(functionalityName, "BUSSINESS_FUNCTIONS")))
            {
                while (objRdr.Read())
                {
                    var businessRuleMethodModelMap = new BusinessRuleMethodModelMap
                    {
                        MethodIdentifier = Conversion.ConvertObjToStr(objRdr.GetValue("METHOD_IDENTIFIER")),
                        FunctionalityId = Conversion.ConvertObjToInt(objRdr.GetValue("FUNCTIONALITY_ID"), m_ClientId),
                        MethodClassName = Conversion.ConvertObjToStr(objRdr.GetValue("METHOD_CLASS_NAME")),
                        MethodName = Conversion.ConvertObjToStr(objRdr.GetValue("METHOD_NAME")),
                        ModelClassName = Conversion.ConvertObjToStr(objRdr.GetValue("MODEL_CLASS_NAME"))
                    };
                    lstBusinessRuleMethodModelMap.Add(businessRuleMethodModelMap);
                }
            }
            return lstBusinessRuleMethodModelMap;
        }

        private string ReadLicenseFile()
        {
            XmlDocument doc = new XmlDocument();

            string xmlFilePath = RMConfigurationManager.GetAppSetting(this.configuration, "BasePath") + @"\appfiles\RuleEngine\" + RMConfigurationManager.GetAppSetting(this.configuration, "VpmsLicenseFile");
            doc.Load(xmlFilePath);
            string licenseKey = string.Empty;

            XmlNodeList nodeList = doc.SelectNodes("licenses/envelope");
            if (nodeList != null)
            {
                foreach (XmlNode node in nodeList)
                {
                    XmlNode mainNode = node.SelectSingleNode("content/group/license");
                    if (mainNode != null)
                    {
                        if (mainNode.Attributes["id"].InnerText == "com.csc.dip.wb")
                        {
                            var selectSingleNode = node.SelectSingleNode("signature");
                            if (selectSingleNode != null)
                            {
                                licenseKey = selectSingleNode.InnerText;
                            }
                            break;
                        }
                    }
                }
            }
            return licenseKey;
        }

        public void InitializeParameters(dynamic oDataModel, int iRuleEngineId, string methodIdentifier, string m_functionalityName)
        {
            try
            {
                
                //  RuleEngineObject objRuleengine = new RuleEngineObject();
               this.objRuleEngine.ParameterObject = oDataModel;
                this.objRuleEngine.FunctionName = methodIdentifier;
                this.objRuleEngine.RuleEngineId = iRuleEngineId;
                this.objRuleEngine.FunctionalityName = m_functionalityName;

                if (LstBusinessRuleMethodModelMap == null)
                {
                    LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
                }

                var objBusinessRuleMethodModelMap = LstBusinessRuleMethodModelMap.FirstOrDefault(x => String.Equals(x.MethodIdentifier.ToUpper(), methodIdentifier.ToUpper(), StringComparison.InvariantCultureIgnoreCase));

                if (objBusinessRuleMethodModelMap != null)
                {
                    this.objRuleEngine.BusinessRuleMethodModelMapObject = new BusinessRuleMethodModelMap()
                    {
                        FunctionalityId = objBusinessRuleMethodModelMap.FunctionalityId,
                        MethodClassName = objBusinessRuleMethodModelMap.MethodClassName,
                        MethodName = objBusinessRuleMethodModelMap.MethodName,
                        ModelClassName = objBusinessRuleMethodModelMap.ModelClassName
                    };
                }

                

            }
            catch (Exception e)
            {
                throw e;
            }
        }
        #region -- Web API Calls--

     

        // Creates text for new script
        public string CreateScript(string modelClassName, string methodName, string methodClassName)
        {
            try
            {
                StringBuilder script = new StringBuilder();

                script.Append("Public Sub ");
                script.Append(methodName);
                script.Append("(ByVal obj" + modelClassName + " As " + modelClassName + ")\n");

                object modelClassInstance = CreateClassInstance(m_assemblyNameOfModel, modelClassName);

                foreach (var prop in modelClassInstance.GetType().GetProperties())
                {
                    script.Append("\tDim " + prop.Name.ToLower() + " = " + "obj" + modelClassName + "." + prop.Name + "\n");
                }
                script.Append("\tDim finalOutput As Object\n\n");
                script.Append("\t'Start User Code\n\n\n\n");
                script.Append("\t'End User Code\n\n");
                if (!string.IsNullOrEmpty(methodClassName))
                {
                    script.Append("\t'Dim " + "obj" + methodClassName + " As " + methodClassName + " = New " + methodClassName + "()\n");
                    script.Append("\t'obj" + methodClassName + "." + methodName + "(" + "obj" + modelClassName + ")" + "\n\n");
                }
                    script.Append("\tobj" + modelClassName + "." + "BusinessRuleModelOut =  finalOutput\n");
                
                script.Append("End Sub\n\n");
                return script.ToString();
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        

        // Saves and Compiles the script in DB
      
        public void SaveScriptInDb(string scriptText, int functionId, string author, string createdOn, string modifiedBy, string modifiedOn)
        {
            DbConnection objConn = null;

            try
            {
                var sScriptText = scriptText;
                var functionalityId = functionId;
                //var sAuthor = author;
                //var sCreatedOn = createdOn;
                //var sModifiedBy = modifiedBy;
                //var sModifiedOn = modifiedOn;
                var sAuthor = string.Empty;
                var sCreatedOn = string.Empty;
                var sModifiedBy = string.Empty;
                var sModifiedOn = string.Empty; ;
                var sObjectName = "String";
                if (!GetExistingFunctionalityId(m_businessRuleTableName, functionalityId))
                {
                    sAuthor = author;
                    sCreatedOn = createdOn;
                }
                else
                {
                    sModifiedBy = modifiedBy;
                    sModifiedOn = modifiedOn;
                   string description = string.Empty;
                using (DbReader objRdr = DbFactory.ExecuteReader(userlogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM " + m_businessRuleTableName + " Where FUNCTIONALITY_ID = " + functionalityId))
                {
                    if (objRdr.Read())
                    {
                        description = Conversion.ConvertObjToStr(objRdr.GetValue("DESCRIPTION"));
                    }

                    string[] descArray = description.Split('|');
                    if (descArray.Length == 4)
                    {
                        sAuthor = descArray[0];
                        sCreatedOn = descArray[1];
                       
                    }
                }
                }


                var sDescription = sAuthor + "|" + sCreatedOn + "|" + sModifiedBy + "|" + sModifiedOn;
                var arrByte = new byte[1];
                objConn = DbFactory.GetDbConnection(userlogin.objRiskmasterDatabase.ConnectionString);
                objConn.Open();

                var objWriter = DbFactory.GetDbWriter(objConn);
                objWriter.Tables.Add(m_businessRuleTableName);
                objWriter.Fields.Add("OBJECT_NAME", sObjectName);
                objWriter.Fields.Add("SCRIPT", sScriptText);
                objWriter.Fields.Add("BINARY", arrByte);
                objWriter.Fields.Add("DESCRIPTION", sDescription);
                objWriter.Fields.Add("UPDATED_BY_USER", sAuthor);
                objWriter.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));

                if (GetExistingFunctionalityId(m_businessRuleTableName, functionalityId))
                {
                    objWriter.Where.Add("FUNCTIONALITY_ID='" + functionalityId + "'");
                }
                else
                {
                    objWriter.Fields.Add("FUNCTIONALITY_ID", functionalityId);
                }

                objWriter.Execute();
                objConn.Close();
            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
                if (objConn != null) objConn.Close();
            }
        }

        private bool GetExistingFunctionalityId(string tableName, int functionalityId)
        {
            bool blnFunctionalityIdExists = false;
            try
            {
                int iRmUserId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(userlogin.objRiskmasterDatabase.ConnectionString, "SELECT FUNCTIONALITY_ID FROM " + tableName + " Where FUNCTIONALITY_ID = " + functionalityId), m_ClientId);
                if (iRmUserId > 0)
                {
                    blnFunctionalityIdExists = true;
                }

                return blnFunctionalityIdExists;
            }
            catch (Exception e)
            {
                throw e;
            }
        }        

        #endregion
    }
}