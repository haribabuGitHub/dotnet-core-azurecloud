using Claims.Common;
using ImportTools.Interfaces;
using ImportTools.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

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
                if (_DbLayer.ImportParallelRecord(lstvalidrecords[irandom - 1], Globals) && _DbLayer.VerifyImportMachineId(lstvalidrecords[irandom - 1].Id, Globals))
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
                    ImportToolDataModel outputobject = objBasehelp.CallruleEngineforDataSave(lstimportrecord[key], Globals);

                    CallAPIProcessLog(Globals, outputobject);
                }

            }
            else
            {
                lstimportrecord.AsParallel().ForAll(record =>
                {
                    ImportToolDataModel outputobject = objBasehelp.CallruleEngineforDataSave(record.Value, Globals);
                    CallAPIProcessLog(Globals, outputobject);

                });
            }
        }

        //sbose34 added a parameter of Globals class object
        public void CallInsertAPI(ImportToolDataModel importToolDataModel, Globals Globals)
        {
            //sbose34 created common and RmAApi class object
            CommonService Common = null;
            Common = new CommonService();
            RmAApi RmAApi = null;
            RmAApi = new RmAApi();
            
            try
            {
                Common.AddChildProperty(importToolDataModel.InputObject, "OptionSet", "sysExData", importToolDataModel.Optionset.SelectedOptionset, false, null, Globals);
                Common.AddChildProperty(importToolDataModel.InputObject, "IsImportTool", "sysExData", true, false, null, Globals);
                Common.AddChildProperty(importToolDataModel.InputObject, "ToolAddedByUser", "sysExData", Globals.ImportTaskType + " " + Globals.FileFormat + " Import Tool", false, null, Globals);
                Common.AddChildProperty(importToolDataModel.InputObject, "ToolUpdatedByUser", "sysExData", Globals.ImportTaskType + " " + Globals.FileFormat + " Import Tool", false, null, Globals);

                string sURL = CommonService.GetBaseAddress(Globals) + Path.AltDirectorySeparatorChar + RmAApi.GetAPIUrl(importToolDataModel.InputObject, Globals);
                string sresponse = Common.CallAPI(sURL, "POST", importToolDataModel.InputObject, Globals).Result;

                AddLogInsertAPI(importToolDataModel, sresponse, Globals);
            }
            catch (Exception e)
            {
                try
                {

                    List<ApiMessage> messagesfunds = JsonConvert.DeserializeObject<List<ApiMessage>>(e.Message);
                    ExpMessageForDeserializeObject(importToolDataModel, messagesfunds);
                }
                catch (Exception)
                {
                    ApiMessage messagesfunds = JsonConvert.DeserializeObject<ApiMessage>(e.Message);
                    string serror = string.Empty;
                    if (messagesfunds != null)
                    {
                        serror = messagesfunds.Message;

                        Common.AddErrorsToDictionary(importToolDataModel, Globals.ImportErrors, serror);

                        importToolDataModel.ImportError = true;
                    }
                    else
                    {
                        importToolDataModel.ImportError = false;
                    }

                }
            }
        }

        //sbose34 added a parameter of Globals class object
        public void AddLogInsertAPI(ImportToolDataModel importToolDataModel, string sresponse, Globals Globals)
        {
            dynamic objDynamic = null;
            string serror = string.Empty;
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();
            RmAApi rmAApi = new RmAApi();
            try
            {
                objDynamic = JsonConvert.DeserializeObject<dynamic>(sresponse);
                importToolDataModel.RecordImported = true;

                if (objDynamic.viewModel == null)
                {
                    importToolDataModel.ImportError = true;
                    Common.AddProcessLog(Globals, importToolDataModel, importToolDataModel.Sourceobject, message: "Error occured while importing payment.Please refer API log file.", recordimported: "false");
                }
                AddlogsForPropertyValue(importToolDataModel, objDynamic, Globals);

                _DbLayer.ReplaceCollection(importToolDataModel, Globals);

                if (importToolDataModel.Errors.ContainsKey(Globals.ImportErrors) && (importToolDataModel.Errors[Globals.ImportErrors].Count > 0))
                {
                    _Logger.LogErrorsinStaging(importToolDataModel.Errors[Globals.ImportErrors], Globals.ImportErrors, importToolDataModel.Sourceobject, Globals, rmAApi.GetSourceErrorField(Globals), Convert.ToString(rmAApi.GetPropertyValue(importToolDataModel.Sourceobject, Globals.Metadata.SourceErrorValue)));
                }

                if (importToolDataModel.Errors.ContainsKey(Globals.ImportWarnings) && (importToolDataModel.Errors[Globals.ImportWarnings].Count > 0))
                {
                    _Logger.LogErrorsinStaging(importToolDataModel.Errors[Globals.ImportWarnings], Globals.ImportWarnings, importToolDataModel.Sourceobject, Globals, rmAApi.GetSourceErrorField(Globals), Convert.ToString(rmAApi.GetPropertyValue(importToolDataModel.Sourceobject, Globals.Metadata.SourceErrorValue)));
                }
            }
            catch (Exception)
            {
                try
                {

                    List<ApiMessage> messagesfunds = objDynamic.errors.ToObject<List<ApiMessage>>();
                    ExpMessages(importToolDataModel, messagesfunds);
                }
                catch (Exception)
                {
                    ApiMessage messagesfunds = objDynamic.ToObject<ApiMessage>();

                    if (messagesfunds != null)
                    {
                        serror = messagesfunds.Message;

                        Common.AddErrorsToDictionary(importToolDataModel, Globals.ImportErrors, serror);

                        importToolDataModel.ImportError = true;
                    }
                    else
                    {
                        importToolDataModel.ImportError = false;
                    }

                }
            }
        }

        //sbose34 added a parameter of Globals class object
        public void AddlogsForPropertyValue(ImportToolDataModel importToolDataModel, dynamic objDynamic, Globals Globals)
        {
            //sbose34 created RmAApi class object
            RmAApi RmAApi = new RmAApi();
            if (RmAApi.GetPropertyValue(objDynamic.viewModel, RmAApi.GetKeyPropertyName(Globals)) > 0)
            {
                try
                {
                    importToolDataModel.ClaimsRefId = RmAApi.GetPropertyValue(objDynamic.viewModel, RmAApi.GetKeyPropertyName(Globals));
                    _DbLayer.ReplaceCollection(importToolDataModel, Globals);
                    List<ApiMessage> messagesfunds = objDynamic.errors.ToObject<List<ApiMessage>>();
                    LogMessages(importToolDataModel, messagesfunds, Globals);
                }
                catch (Exception ex)
                {
                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                    throw;
                }
            }
            else
            {
                CommonService Common = new CommonService();
                List<ApiMessage> messagesfunds = objDynamic.errors.ToObject<List<ApiMessage>>();
                if (messagesfunds != null)
                {
                    if (messagesfunds.Count > 0)
                    {
                        //psable added for RMA-101092
                        Common.AddProcessLog(Globals, importToolDataModel, importToolDataModel.Sourceobject, message: "Record is not imported. Please refer import log file.", recordimported: "false", recordvalid: "true", errorreported: "true");
                        importToolDataModel.ImportError = true;

                    }
                    else
                    {
                        importToolDataModel.ImportError = false;
                    }

                    foreach (ApiMessage list in messagesfunds)
                    {
                        Common.AddErrorsToDictionary(importToolDataModel, Globals.ImportErrors, list.Message);
                    }
                }
            }

        }
        public void ExpMessages(ImportToolDataModel importToolDataModel, List<ApiMessage> messagesfunds)
        {
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();
            if (messagesfunds != null)
            {
                if (messagesfunds.Count > 0)
                {
                    importToolDataModel.ImportError = true;
                }
                else
                {
                    importToolDataModel.ImportError = false;
                }
                foreach (ApiMessage list in messagesfunds)
                {
                    Common.AddErrorsToDictionary(importToolDataModel, Globals.ImportErrors, list.Message);

                }
            }
        }


        public void LogMessages(ImportToolDataModel importToolDataModel, List<ApiMessage> messagesfunds, Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();
            if (messagesfunds != null)
            {
                if (messagesfunds.Count > 0)
                {

                    importToolDataModel.ImportWarning = true;

                    Common.AddProcessLog(Globals, importToolDataModel, importToolDataModel.Sourceobject, message: "Record imported with error.Please refer import log file.", recordimported: "false");
                }
                else
                {
                    importToolDataModel.ImportWarning = false;
                    Common.AddProcessLog(Globals, importToolDataModel, importToolDataModel.Sourceobject, recordimported: "true", recordvalid: "true");
                }

                foreach (ApiMessage list in messagesfunds)
                {
                    Common.AddErrorsToDictionary(importToolDataModel, Globals.ImportWarnings, list.Message);
                }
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
                Common.AddChildProperty(importToolDataModel.InputObject, "ToolAddedByUser", "sysExData", Globals.ImportTaskType+ " " + Globals.FileFormat + " Import Tool", false, null, Globals);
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

                        sURL = CommonService.GetBaseAddress(Globals) + Path.AltDirectorySeparatorChar + RmAApi.GetAPIUrl(importToolDataModel.InputObject, Globals);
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

                    sURL = CommonService.GetBaseAddress(Globals) + Path.AltDirectorySeparatorChar + RmAApi.GetAPIUrl(importToolDataModel.InputObject, Globals);
                    sresponse = Common.CallAPI(sURL, (RmAApi.HTTPMethods(importToolDataModel.InputObject, Globals)), importToolDataModel.InputObject, Globals).Result;

                }

                //sbose34 added for MMSEA
                
                //sbose34 added for Post Rule Engine calling
                finaloutputobject = PostRuleEngineCalling(importToolDataModel, Globals, sresponse);
                if(!string.IsNullOrEmpty(sresponse))
                {
                    AddLog(finaloutputobject, sresponse, Globals);
                }

                if (finaloutputobject.Errors.ContainsKey(Globals.ImportErrors) && (finaloutputobject.Errors[Globals.ImportErrors].Count > 0))
                {
                    _Logger.LogErrorsinStaging(finaloutputobject.Errors[Globals.ImportErrors], Globals.ImportErrors, finaloutputobject.InputObject, Globals, RmAApi.GetSourceErrorField(Globals), Convert.ToString(RmAApi.GetPropertyValue(importToolDataModel.Sourceobject, Globals.Metadata.SourceErrorValue)));
                }
                if (finaloutputobject.Errors.ContainsKey(Globals.ImportWarnings) && (finaloutputobject.Errors[Globals.ImportWarnings].Count > 0))
                {
                    _Logger.LogErrorsinStaging(finaloutputobject.Errors[Globals.ImportWarnings], Globals.ImportWarnings, finaloutputobject.Sourceobject, Globals, RmAApi.GetSourceErrorField(Globals), Convert.ToString(RmAApi.GetPropertyValue(importToolDataModel.Sourceobject, Globals.Metadata.SourceErrorValue)));
                }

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
            string Message;

            objDynamic = JsonConvert.DeserializeObject<dynamic>(sresponse);
            dynamic type = objDynamic.GetType().ToString();


            Message = ProcessLogMessage(Globals, importToolDataModel);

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

                if ((errormessages != null) && (errormessages.Count > 0))
                {

                    importToolDataModel.ImportError = true;
                    importToolDataModel.RecordImported = false;

                    foreach (ApiMessage list in errormessages)
                    {
                        Common.AddErrorsToDictionary(importToolDataModel, Globals.ImportErrors, list.Message);

                    }
                    Common.AddProcessLog(Globals, importToolDataModel, importToolDataModel.Sourceobject, message: "Record is not imported. Please refer import log file.", recordimported: "false", recordvalid: "true", errorreported: "true");
                }

                else
                {

                    importToolDataModel.RecordImported = true;
                    importToolDataModel.ImportWarning = false;
                    importToolDataModel.ImportError = false;
                    Common.AddProcessLog(Globals, importToolDataModel, importToolDataModel.Sourceobject, Message, recordimported: "true", recordvalid: "true", errorreported: "false");
                }

                }
                _DbLayer.ReplaceCollection(importToolDataModel, Globals);
            }
            else
            {
                Log(importToolDataModel, objDynamic, type, Globals,Message);
            }

        }

        public void Log(ImportToolDataModel importToolDataModel, dynamic objDynamic, dynamic type, Globals Globals,string Messsage)
        {
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();
            if ((type == "System.Boolean") && (objDynamic))
            {
                importToolDataModel.RecordImported = true;
                importToolDataModel.ImportWarning = false;
                importToolDataModel.ImportError = false;
                Common.AddProcessLog(Globals, importToolDataModel, importToolDataModel.Sourceobject,Messsage , recordimported: "true", recordvalid: "true", errorreported: "false");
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
                        Common.AddErrorsToDictionary(importToolDataModel, Globals.ImportErrors, Convert.ToString(APIMessage));
                    }


                }
            }
            _DbLayer.ReplaceCollection(importToolDataModel, Globals);

        }

        public void ExpMessageForDeserializeObject(ImportToolDataModel importToolDataModel, List<ApiMessage> messagesfunds)
        {
            CommonService Common = new CommonService();
            if (messagesfunds != null)
            {

                if (messagesfunds.Count > 0)
                {
                    importToolDataModel.ImportError = true;
                }
                else
                {
                    importToolDataModel.ImportError = false;
                }
                foreach (ApiMessage list in messagesfunds)
                {
                    Common.AddErrorsToDictionary(importToolDataModel, Globals.ImportErrors, list.Message);

                }
            }
        }
        
        public void CallAPIProcessLog(Globals Globals,ImportToolDataModel outputobject)
        {
            CommonService common = new CommonService();
            RmAApi rmAApi = new RmAApi();
            string Message = string.Empty;
            string RecordImported = string.Empty;
            string ErrorReported = string.Empty;
            string RecordValid = string.Empty;
            LoggingProcess logging = new LoggingProcess(_DbLayer);

            if (!String.Equals(Globals.Metadata.APICategory, "NONE"))
            {
                if ((String.IsNullOrEmpty(Globals.Metadata.sURL)) && (String.IsNullOrEmpty(Globals.Metadata.HTTPMethods)))
                {
                    CallInsertAPI(outputobject, Globals);
                }
                else
                {
                    GenericAPICall(outputobject, Globals);
                }
            }
            else
            {
                if (!outputobject.Errors.ContainsKey(Globals.ValidationErrors))
                {
                    outputobject.RecordImported = true;
                    outputobject.ClaimsRefId = Convert.ToString(rmAApi.GetPropertyValue(outputobject.InputObject, Globals.Metadata.Keyname));
                    _DbLayer.ReplaceCollection(outputobject, Globals);
                    if (outputobject.Errors.TryGetValue(Globals.ValidationWarnings, out List<string> value) && (value.Count > 0) && (Globals.Mode == "BOTH"))
                    {
                        Message = "Record is imported with warnings.Please refer warning file for more details.";


                    }
                    else
                    {
                        Message = "Record is imported.";
                    }
                    RecordImported = "true";
                    ErrorReported = "false";
                    RecordValid = "true";
                }
                else
                {
                    outputobject.ImportError = true;
                    logging.LogErrorsinStaging(outputobject.Errors[Globals.ValidationErrors], Globals.ValidationErrors, outputobject.Sourceobject, Globals, rmAApi.GetSourceErrorField(Globals), Convert.ToString(rmAApi.GetPropertyValue(outputobject.Sourceobject, Globals.Metadata.SourceErrorValue)));
                    _DbLayer.ReplaceCollection(outputobject, Globals);
                    Message = "Record is not imported.Please refer validation log file for more details.";
                    RecordImported = "false";
                    ErrorReported = "true";
                    RecordValid = "true";
                }

                common.AddProcessLog(Globals, outputobject, outputobject.Sourceobject, Message, RecordImported, RecordValid, ErrorReported);
            }
        }

        public static string ProcessLogMessage(Globals Globals, ImportToolDataModel importToolDataModel)
        {
            string Message;

            if (importToolDataModel.Errors.TryGetValue(Globals.ValidationWarnings, out List<string> value) && (value.Count > 0) && (Globals.Mode == "BOTH"))
            {
                Message = "Record is imported with warnings.Please refer warning file for more details.";

            }
            else
            {
                Message = "Record is imported.";
            }
            return Message;
        }



    }
}
