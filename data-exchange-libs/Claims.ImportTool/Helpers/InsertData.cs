using Claims.Common;
using ImportTools.Interfaces;
using ImportTools.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Threading.Tasks;

namespace ImportTools.Helpers
{
    class InsertData : IInsertData
    {
        readonly IdatabaseCommonLayer _DbLayer;
        readonly ILoggingProcess _Logger;

        public InsertData(IdatabaseCommonLayer DbLayer, ILoggingProcess Logger)
        {
            _DbLayer = DbLayer;
            _Logger = Logger;
        }
        //sbose34 added a parameter of Globals class object
        public void SaveDatatormA(Globals Globals)
        {
            try
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.GetRecordToImport", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                BaseHelper objBasehelp = new BaseHelper(false, _DbLayer, _Logger, Globals);
                if (Globals.IsSilentmode)
                {
                    bool bcontinue = true;
                    do
                    {

                        List<ImportToolDataModel> lstvalidrecords = _DbLayer.GetValidRecordsforDataImport(Globals);
                        if (lstvalidrecords.Count > 0)
                        {
                            Random random = new Random();
                            int irandom = 1;
                            CheckLastvalidrecord(objBasehelp, lstvalidrecords, random, irandom, Globals);
                            bcontinue = true;
                        }
                        else
                        {
                            bcontinue = false;
                        }
                    }
                    while (bcontinue);
                }
                else
                {
                    CallDataImportforClaimScheduler(objBasehelp, Globals);

                }
            }
            catch (Exception)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ImportDataError", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }

        }

        public void CallDataImportforClaimScheduler(BaseHelper objBasehelp, Globals Globals)
        {
            Dictionary<string, ImportToolDataModel> lstimportrecord = new Dictionary<string, ImportToolDataModel>();
            bool bcontinue = true;
            bool recordsExists = false;
            do
            {
                lstimportrecord.Clear();
                CheckLastimportrecord(lstimportrecord, Globals);

                if (lstimportrecord.Keys.Count > 0)
                {
                    APICall(objBasehelp, lstimportrecord, Globals);
                    if (!recordsExists)
                    {
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.RecordsImported", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                    }
                    recordsExists = true;
                }
                else
                {
                    bcontinue = false;
                    if (!recordsExists)
                    {
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.NoRecordToImport", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                    }
                }
            }
            while (bcontinue);
        }
        //sbose34 added a parameter of Globals class object
        public void CheckLastvalidrecord(BaseHelper objBasehelp, List<ImportToolDataModel> lstvalidrecords, Random random, int irandom, Globals Globals)
        {

            do
            {
                if ((lstvalidrecords.Count) > 1)
                {
                    irandom = random.Next(1, lstvalidrecords.Count);
                }
                if (_DbLayer.ImportParallelRecord(lstvalidrecords[irandom - 1], Globals) && _DbLayer.VerifyImportMachineId(lstvalidrecords[irandom - 1].Id, Globals) && (Globals.Metadata.PreImportApiCall != "true" || PreImportApiCall(lstvalidrecords[irandom - 1], Globals)))
                {
                        ImportToolDataModel outputobject = objBasehelp.CallruleEngineforDataSave(lstvalidrecords[irandom - 1], Globals);
                    CallAPIProcessLog(Globals, outputobject);
                }

                lstvalidrecords.RemoveAt(irandom - 1);


            }
            while (lstvalidrecords.Count > 0);
        }
        //sbose34 added a parameter of Globals class object
        public void CheckLastimportrecord(Dictionary<string, ImportToolDataModel> lstimportrecord, Globals Globals)
        {
            List<ImportToolDataModel> lstvalidrecord = _DbLayer.GetValidRecordsforDataImport(Globals);
            if (lstvalidrecord != null && lstvalidrecord.Count > 0)
            {
                foreach (ImportToolDataModel validrecord in lstvalidrecord)
                {
                    if (_DbLayer.ImportParallelRecord(validrecord, Globals) && _DbLayer.VerifyImportMachineId(validrecord.Id, Globals))
                    {
                        lstimportrecord.Add(validrecord.Id, validrecord);
                    }
                }

            }

        }

        //sbose34 added a parameter of Globals class object
        public void APICall(BaseHelper objBasehelp, Dictionary<string, ImportToolDataModel> lstimportrecord, Globals Globals)
        { 
            if (!Globals.AllowParallelProcessing)
            {
                foreach (string key in lstimportrecord.Keys)
                {
                    if (Globals.Metadata.PreImportApiCall != "true" || PreImportApiCall(lstimportrecord[key], Globals))
                    {
                    ImportToolDataModel outputobject = objBasehelp.CallruleEngineforDataSave(lstimportrecord[key], Globals);
                    CallAPIProcessLog(Globals, outputobject);
                    }
                }

            }
            else
            {
                Parallel.ForEach(lstimportrecord.Values, new ParallelOptions
                {
                    MaxDegreeOfParallelism = Environment.ProcessorCount - Globals.ExcludedProcessorCount
                },
                (ImportToolDataModel item) =>
                {
                    if (Globals.Metadata.PreImportApiCall != "true" || PreImportApiCall(item, Globals))
                    {
                    ImportToolDataModel outputobject = objBasehelp.CallruleEngineforDataSave(item, Globals);
                    CallAPIProcessLog(Globals, outputobject);
                    }
                });
            }
        }


        public void GenericAPICall(ImportToolDataModel importToolDataModel, Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();
            RmAApi RmAApi = new RmAApi();
            ImportToolDataModel finaloutputobject = null;
            try
            {

                Common.AddChildProperty(importToolDataModel.InputObject, "OptionSet", "sysExData", importToolDataModel.Optionset.SelectedOptionset, false, null, Globals);
                Common.AddChildProperty(importToolDataModel.InputObject, "IsImportTool", "sysExData", true, false, null, Globals);
                Common.AddChildProperty(importToolDataModel.InputObject, "ToolAddedByUser", "sysExData", Globals.ImportTaskType + " " + Globals.FileFormat + " Import Tool", false, null, Globals);
                Common.AddChildProperty(importToolDataModel.InputObject, "ToolUpdatedByUser", "sysExData", Globals.ImportTaskType + " " + Globals.FileFormat + " Import Tool", false, null, Globals);

                dynamic inputobject = importToolDataModel.InputObject;
                string sresponse = string.Empty;
                string sURL = string.Empty;
                if (!String.IsNullOrEmpty(Globals.Metadata.Bodykey))
                {
                    List<dynamic> apibody;
                    apibody = RmAApi.GetPropertyValue(inputobject, Globals.Metadata.Bodykey);
                    if (apibody.Count > 0)
                    {

                        sURL = CommonService.GetBaseAddress(Globals) + Path.AltDirectorySeparatorChar + RmAApi.GetAPIUrl(importToolDataModel.InputObject,Globals.Metadata.sURL);
                        sresponse = Common.CallAPI(sURL, Globals.Metadata.HTTPMethods, apibody, Globals).Result;
                    }
                    else
                    {
                        Common.AddProcessLog(Globals, importToolDataModel, importToolDataModel.Sourceobject, message: "No matching record found in database.", recordimported: "false", recordvalid: "false", errorreported: "true");
                    }
                }
                else
                {
                    //sbose34 added for RMA - 103026-start

                    sURL = CommonService.GetBaseAddress(Globals) + Path.AltDirectorySeparatorChar + RmAApi.GetAPIUrl(importToolDataModel.InputObject,Globals.Metadata.sURL);
                    sresponse = Common.CallAPI(sURL, (RmAApi.HTTPMethods(importToolDataModel.InputObject, Globals)), importToolDataModel.InputObject, Globals).Result;

                }

                //sbose34 added for MMSEA
                
                //sbose34 added for Post Rule Engine calling
                finaloutputobject = PostRuleEngineCalling(importToolDataModel, Globals, sresponse);
                if(!string.IsNullOrEmpty(sresponse))
                {
                    AddLog(finaloutputobject, sresponse, Globals);
                }

                //sbose34 changes for RMA-101956
                ImportErrorWarningLogging(Globals, finaloutputobject);

            }

            catch (Exception e)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + e.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }

        }

       

        //sbose34 added for Post Rule Engine calling
        public ImportToolDataModel PostRuleEngineCalling(ImportToolDataModel importToolDataModel, Globals Globals, string sresponse)
        {
            ImportToolDataModel outputobject = null;
            BaseHelper objBasehelp = new BaseHelper(false, _DbLayer, _Logger, Globals);

            RmAApi RmAApi = new RmAApi();
            dynamic objDynamic;


            if (!String.IsNullOrEmpty(Globals.Metadata.PostRuleEngineMethod) && (Globals.Metadata.PostRuleEngineMethod == "true"))
            {
                outputobject = objBasehelp.CallruleEngineforPostDataSave(importToolDataModel, Globals);
                objDynamic = outputobject.InputObject;
                outputobject.ClaimsRefId = Convert.ToString(RmAApi.GetPropertyValue(objDynamic, Globals.Metadata.Keyname));
                _DbLayer.ReplaceCollection(outputobject, Globals);
            }
            else
            {
                outputobject = importToolDataModel;
                if (sresponse != "true" && sresponse != "false")
                {
                    try
                    {
                        objDynamic = JsonConvert.DeserializeObject<dynamic>(sresponse);
                        outputobject.ClaimsRefId = RmAApi.GetPropertyValue(objDynamic.viewModel, Globals.Metadata.Keyname);
                        _DbLayer.ReplaceCollection(outputobject, Globals);

                    }
                    catch (Exception)
                    {
                        //this is a fail safe mechanism however we do not expect to reach this catch block.
                    }
                }
            }
            return outputobject;
        }

        public void AddLog(ImportToolDataModel importToolDataModel, string sresponse, Globals Globals)
        {
            dynamic objDynamic;
            CommonService Common = null;
            Common = new CommonService();

            objDynamic = JsonConvert.DeserializeObject<dynamic>(sresponse);
            dynamic type = objDynamic.GetType().ToString();

            if ((type == "Newtonsoft.Json.Linq.JObject") && (objDynamic.ContainsKey("viewModel")))
            {

                if (objDynamic.viewModel == null)
                {
                    importToolDataModel.ImportError = true;
                    Common.AddProcessLog(Globals, importToolDataModel, importToolDataModel.Sourceobject, message: "Error occured while " + Globals.ImportType + " importing. Please refer API log file.", recordimported: "false", recordvalid: "false", errorreported: "true");
                }
                else
                {
                    List<ApiMessage> errormessages = objDynamic.errors.ToObject<List<ApiMessage>>();
                    LogErrorMessage(errormessages, importToolDataModel);

                }
                ProcessLogMessage(Globals, importToolDataModel);

                _DbLayer.ReplaceCollection(importToolDataModel, Globals);
            }
            else
            {
                Log(importToolDataModel, objDynamic, type, Globals);
            }

        }

        public void Log(ImportToolDataModel importToolDataModel, dynamic objDynamic, dynamic type, Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();
            if ((type == "System.Boolean") && (objDynamic))
            {
                ProcessLogMessage(Globals, importToolDataModel);
            }
            else
            {
                if (type != "System.Boolean")
                {
                    importToolDataModel.RecordImported = false;
                    importToolDataModel.ImportError = true;
                    Common.AddProcessLog(Globals, importToolDataModel, importToolDataModel.Sourceobject, message: "Error occured while calling " + Globals.Metadata.sURL + " Please refer API log file.", recordimported: "false", recordvalid: "true", errorreported: "true");
                    dynamic APIMessage = string.Empty;


                    foreach (var item in objDynamic)
                    {
                        if (item.Name == "message")
                        {
                            APIMessage = item.Value;
                        }


                    }
                    if (APIMessage != null)
                    {

                        importToolDataModel.ImportError = true;
                        CommonService.AddErrorsToDictionary(importToolDataModel, Globals.ImportErrors, Convert.ToString(APIMessage));
                    }


                }
            }
            _DbLayer.ReplaceCollection(importToolDataModel, Globals);

        }

        public void CallAPIProcessLog(Globals Globals, ImportToolDataModel outputobject)
        {

            RmAApi rmAApi = new RmAApi();

            if (!String.Equals(Globals.Metadata.APICategory, "NONE"))
            {
                GenericAPICall(outputobject, Globals);
            }
            else
            {
                outputobject.ClaimsRefId = Convert.ToString(rmAApi.GetPropertyValue(outputobject.InputObject, Globals.Metadata.Keyname));
                _DbLayer.ReplaceCollection(outputobject, Globals);
                ProcessLogMessage(Globals, outputobject);

            }
        }

        public static void ProcessLogMessage(Globals Globals, ImportToolDataModel importToolDataModel)
        {
            string Message;
            CommonService Common = new CommonService();

            if (importToolDataModel.Errors.TryGetValue(Globals.ValidationWarnings, out List<string> validationwarnings) && (validationwarnings.Count > 0) && (Globals.Mode == "BOTH"))
            {
                importToolDataModel.RecordImported = true;
                Message = "Record is imported with validation warnings. Please refer warning file for more details.";
                Common.AddProcessLog(Globals, importToolDataModel, importToolDataModel.Sourceobject, Message, recordimported: "true", recordvalid: "true", errorreported: "false");
            }
            else if (importToolDataModel.Errors.TryGetValue(Globals.ImportErrors, out List<string> importerrors) && (importerrors.Count > 0))
            {
                importToolDataModel.ImportError = true;
                Message = "Record is not imported. Please refer import error file for more details.";
                Common.AddProcessLog(Globals, importToolDataModel, importToolDataModel.Sourceobject, Message, recordimported: "false", recordvalid: "true", errorreported: "true");
            }
            else if (importToolDataModel.Errors.TryGetValue(Globals.ImportWarnings, out List<string> importwarnings) && (importwarnings.Count > 0))
            {
                importToolDataModel.RecordImported = true;
                importToolDataModel.ImportWarning = true;
                Message = "Record is imported with import warnings. Please refer warning file for more details.";
                Common.AddProcessLog(Globals, importToolDataModel, importToolDataModel.Sourceobject, Message, recordimported: "true", recordvalid: "true", errorreported: "false");

            }
            else
            {
                importToolDataModel.RecordImported = true;
                Message = "Record is imported.";
                Common.AddProcessLog(Globals, importToolDataModel, importToolDataModel.Sourceobject, Message, recordimported: "true", recordvalid: "true", errorreported: "false");
            }
        }

        public static void AddDictionary(ImportToolDataModel importToolDataModel, string type, List<ApiMessage> errormessages)
        {
            foreach (ApiMessage list in errormessages)
            {
                CommonService.AddErrorsToDictionary(importToolDataModel, type, list.Message);

            }
        }

        public static void LogErrorMessage(List<ApiMessage> errormessages, ImportToolDataModel importToolDataModel)
        {
            if ((errormessages != null) && (errormessages.Count > 0))
            {
                if (!string.IsNullOrEmpty(importToolDataModel.ClaimsRefId) && importToolDataModel.ClaimsRefId != "0")
                {
                    AddDictionary(importToolDataModel, Globals.ImportWarnings, errormessages);
                }
                else
                {
                    AddDictionary(importToolDataModel, Globals.ImportErrors, errormessages);
                }

            }
        }

        private bool PreImportApiCall(ImportToolDataModel importToolDataModel, Globals Globals)
        {
            dynamic inputobject = importToolDataModel.InputObject;

            if(string.IsNullOrEmpty(Globals.Metadata.DynamicPreImportApiCallUpdate) || (Globals.Metadata.DynamicPreImportApiCallUpdate == "true" && inputobject.preApiCall == "true"))
            {
                CommonService Common = new CommonService();

                string sURL = CommonService.GetBaseAddress(Globals) + Path.AltDirectorySeparatorChar +
                    RmAApi.GetAPIUrl(importToolDataModel.InputObject, Globals.Metadata.PreImportApiCallUrl);
                string sresponse = Common.CallAPI(sURL, Globals.Metadata.PreImportApiCallHTTPMethod, null, Globals).Result;
                bool response = false;
                if (!string.IsNullOrEmpty(sresponse))
                {

                    if (!LogErrorForPreImportApiCall(sresponse, importToolDataModel, Globals))
                    {
                        importToolDataModel.PreImportApiObject = JsonConvert.DeserializeObject<ExpandoObject>(sresponse);
                        response = true;
                    }
                    return response;
                }
                else
                {
                    return false;
                }
            }
            return true;

        }
        public void ImportErrorWarningLogging(Globals Globals,ImportToolDataModel importToolDataModel)
        {
            RmAApi RmAApi = new RmAApi();
            if (importToolDataModel.Errors.TryGetValue(Globals.ImportErrors, out List<string> globalsImport) && (globalsImport.Count > 0))
            {
                _Logger.LogErrorsinStaging(importToolDataModel.Errors[Globals.ImportErrors], Globals.ImportErrors, importToolDataModel.InputObject, Globals, Models.RmAApi.GetSourceErrorField(Globals), Convert.ToString(RmAApi.GetPropertyValue(importToolDataModel.Sourceobject, Globals.Metadata.SourceErrorValue)));
            }
            if (importToolDataModel.Errors.TryGetValue(Globals.ImportWarnings, out List<string> globalsimportwarnings) && (globalsimportwarnings.Count > 0))
            {
                _Logger.LogErrorsinStaging(importToolDataModel.Errors[Globals.ImportWarnings], Globals.ImportWarnings, importToolDataModel.Sourceobject, Globals, Models.RmAApi.GetSourceErrorField(Globals), Convert.ToString(RmAApi.GetPropertyValue(importToolDataModel.Sourceobject, Globals.Metadata.SourceErrorValue)));
            }
        }
        public bool LogErrorForPreImportApiCall(string sresponse, ImportToolDataModel importToolDataModel, Globals Globals)
        {
            List<ApiMessage> errormessages = new List<ApiMessage>();
            CommonService Common = new CommonService();
            bool isError = false;
            dynamic objDynamic = JsonConvert.DeserializeObject<dynamic>(sresponse);
            if (objDynamic is JArray && !string.IsNullOrEmpty(objDynamic[0].message.ToString()))
            {
                ApiMessage ApiMessage = new ApiMessage()
                {
                    Message = objDynamic[0].message,
                    Type = objDynamic[0].type
                };

                errormessages.Add(ApiMessage);
            }

            else if (objDynamic is JObject && objDynamic.ContainsKey("errors"))
            {
                errormessages = objDynamic.errors.ToObject<List<ApiMessage>>();
            }

            if (errormessages.Count > 0)
            {
                isError = true;
                importToolDataModel.ImportError = true;
                LogErrorMessage(errormessages, importToolDataModel);
                Common.AddProcessLog(Globals, importToolDataModel, importToolDataModel.Sourceobject, message: "Error occured while " + Globals.ImportType + " importing. Please refer API log file.", recordimported: "false", recordvalid: "false", errorreported: "true");
                ImportErrorWarningLogging(Globals, importToolDataModel);
            }

            return isError;
        }
    }
}
