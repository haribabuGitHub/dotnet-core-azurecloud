using ImportTools.Interfaces;
using ImportTools.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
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
        public void SaveDatatormA()
        {
            try
            {
                LoggingProcess.ProcessLogger("get valid records to import. ", (int)LoggingProcess.LogType.Information);
                BaseHelper objBasehelp = new BaseHelper(false, _DbLayer, _Logger);
                if (Globals.IsSilentmode)
                {
                    bool bcontinue = true;
                    do
                    {

                        List<ImportToolDataModel> lstvalidrecords = _DbLayer.GetValidRecordsforDataImport();
                        if (lstvalidrecords.Count > 0)
                        {
                            Random random = new Random();
                            int irandom = 1;
                            CheckLastvalidrecord(objBasehelp, lstvalidrecords, random, irandom);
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

                    Dictionary<string, ImportToolDataModel> lstimportrecord = new Dictionary<string, ImportToolDataModel>();
                    CheckLastimportrecord(lstimportrecord);

                    if (lstimportrecord.Keys.Count > 0)
                    {
                        ApiCall(objBasehelp, lstimportrecord);
                        LoggingProcess.ProcessLogger("records  imported. ", (int)LoggingProcess.LogType.Information);
                    }
                    else
                    {
                        LoggingProcess.ProcessLogger("no record exists to import. ", (int)LoggingProcess.LogType.Information);
                    }
                }
            }
            catch (Exception)
            {
                LoggingProcess.ProcessLogger("error occured while importing data. ", (int)LoggingProcess.LogType.Error);
                throw;
            }

        }

        public void CheckLastvalidrecord(BaseHelper objBasehelp, List<ImportToolDataModel> lstvalidrecords, Random random, int irandom)
        {
            do
            {
                if ((lstvalidrecords.Count) > 1)
                {
                    irandom = random.Next(1, lstvalidrecords.Count);
                }
                if (_DbLayer.ImportParallelRecord(lstvalidrecords[irandom - 1]) && _DbLayer.VerifyImportMachineId(lstvalidrecords[irandom - 1].Id))
                {
                    ImportToolDataModel outputobject = objBasehelp.CallruleEngineforDataSave(lstvalidrecords[irandom - 1]);

                    //sbose34 added for PPY
                    if ((String.IsNullOrEmpty(Globals.Metadata.sURL)) && (String.IsNullOrEmpty(Globals.Metadata.HTTPMethods)))
                    {
                        CallInsertAPI(outputobject);
                    }
                    else
                    {
                        GenericAPICall(outputobject);
                    }


                    _DbLayer.ReplaceCollection(outputobject);
                }

                lstvalidrecords.RemoveAt(irandom - 1);


            }
            while (lstvalidrecords.Count > 0);
        }

        public void CheckLastimportrecord(Dictionary<string, ImportToolDataModel> lstimportrecord)
        {
            bool hasRecordExists = true;
            do
            {


                List<ImportToolDataModel> lstvalidrecord = _DbLayer.GetValidRecordsforDataImport();
                if (lstvalidrecord != null && lstvalidrecord.Count > 0)
                {
                    foreach (ImportToolDataModel validrecord in lstvalidrecord)
                    {
                        hasRecordExists = true;
                        if (_DbLayer.ImportParallelRecord(validrecord) && _DbLayer.VerifyImportMachineId(validrecord.Id))
                        {
                            lstimportrecord.Add(validrecord.Id, validrecord);
                        }
                    }

                }
                else
                {
                    hasRecordExists = false;

                }
            }
            while (hasRecordExists);
        }

        public void ApiCall(BaseHelper objBasehelp, Dictionary<string, ImportToolDataModel> lstimportrecord)
        {
            if (!Globals.ImportToolsOptionset.MainTab.AllowParallelProcessing)
            {
                foreach (string key in lstimportrecord.Keys)
                {
                    ImportToolDataModel outputobject = objBasehelp.CallruleEngineforDataSave(lstimportrecord[key]);

                    //sbose34 added for PPY

                    if ((String.IsNullOrEmpty(Globals.Metadata.sURL)) && (String.IsNullOrEmpty(Globals.Metadata.HTTPMethods)))
                    {
                        CallInsertAPI(outputobject);
                    }
                    else
                    {
                        GenericAPICall(outputobject);
                    }
                    _DbLayer.ReplaceCollection(outputobject);
                }

            }
            else
            {
                lstimportrecord.AsParallel().ForAll(record =>
                {
                    ImportToolDataModel outputobject = objBasehelp.CallruleEngineforDataSave(record.Value);

                    //sbose34 added for PPY
                    if ((String.IsNullOrEmpty(Globals.Metadata.sURL)) && (String.IsNullOrEmpty(Globals.Metadata.HTTPMethods)))
                    {
                        CallInsertAPI(outputobject);
                    }
                    else
                    {
                        GenericAPICall(outputobject);
                    }

                    _DbLayer.ReplaceCollection(outputobject);
                });
            }
        }

        public void CallInsertAPI(ImportToolDataModel importToolDataModel)
        {
            try
            {

                Common.AddChildProperty(importToolDataModel.InputObject, "OptionSet", "sysExData", importToolDataModel.Optionset.SelectedOptionset, false, null);
                Common.AddChildProperty(importToolDataModel.InputObject, "IsImportTool", "sysExData", true, false, null);
                Common.AddChildProperty(importToolDataModel.InputObject, "ToolAddedByUser", "sysExData", Globals.ImportToolsOptionset.MainTab.ImportTaskType.ShortCode + " " + Globals.FileFormat + " Import Tool", false, null);
                Common.AddChildProperty(importToolDataModel.InputObject, "ToolUpdatedByUser", "sysExData", Globals.ImportToolsOptionset.MainTab.ImportTaskType.ShortCode + " " + Globals.FileFormat + " Import Tool", false, null);

                string sresponse = Common.CallAPI(RmAApi.GetAPIUrl(importToolDataModel.InputObject), "POST", importToolDataModel.InputObject);

                AddLogInsertAPI(importToolDataModel, sresponse);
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

        public void AddLogInsertAPI(ImportToolDataModel importToolDataModel, string sresponse)
        {
            dynamic objDynamic = null;
            string serror = string.Empty;
            try
            {
                objDynamic = JsonConvert.DeserializeObject<dynamic>(sresponse);
                importToolDataModel.RecordImported = true;

                if (objDynamic.viewModel == null)
                {
                    importToolDataModel.ImportError = true;
                    Common.AddProcessLog(importToolDataModel, importToolDataModel.Sourceobject, message: "Error occured while importing payment.Please refer API log file.", recordimported: "false");
                }
                AddlogsForPropertyValue(importToolDataModel, objDynamic);


                if (importToolDataModel.Errors.ContainsKey(Globals.ImportErrors) && (importToolDataModel.Errors[Globals.ImportErrors].Count > 0))
                {
                    _Logger.LogErrorsinStaging(importToolDataModel.Errors[Globals.ImportErrors], Globals.ImportErrors, importToolDataModel.Sourceobject);
                }

                if (importToolDataModel.Errors.ContainsKey(Globals.ImportWarnings) && (importToolDataModel.Errors[Globals.ImportWarnings].Count > 0))
                {
                    _Logger.LogErrorsinStaging(importToolDataModel.Errors[Globals.ImportWarnings], Globals.ImportWarnings, importToolDataModel.Sourceobject);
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
        public void AddlogsForPropertyValue(ImportToolDataModel importToolDataModel, dynamic objDynamic)
        {

            if (RmAApi.GetPropertyValue(objDynamic.viewModel, RmAApi.GetKeyPropertyName()) > 0)
            {
                try
                {
                    importToolDataModel.ClaimsRefId = RmAApi.GetPropertyValue(objDynamic.viewModel, RmAApi.GetKeyPropertyName());
                    List<ApiMessage> messagesfunds = objDynamic.errors.ToObject<List<ApiMessage>>();
                    LogMessages(importToolDataModel, messagesfunds);
                }
                catch (Exception ex)
                {
                    LoggingProcess.ProcessLogger(ex.Message, (int)LoggingProcess.LogType.Error);
                    throw;
                }
            }
            else
            {
                List<ApiMessage> messagesfunds = objDynamic.errors.ToObject<List<ApiMessage>>();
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

        }
        public void ExpMessages(ImportToolDataModel importToolDataModel, List<ApiMessage> messagesfunds)
        {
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



        public void LogMessages(ImportToolDataModel importToolDataModel, List<ApiMessage> messagesfunds)
        {
            if (messagesfunds != null)
            {
                if (messagesfunds.Count > 0)
                {

                    importToolDataModel.ImportWarning = true;

                    Common.AddProcessLog(importToolDataModel, importToolDataModel.Sourceobject, message: "Record imported with error.Please refer import log file.", recordimported: "false");
                }
                else
                {
                    importToolDataModel.ImportWarning = false;
                    Common.AddProcessLog(importToolDataModel, importToolDataModel.Sourceobject, recordimported: "true", recordvalid: "true");
                }

                foreach (ApiMessage list in messagesfunds)
                {
                    Common.AddErrorsToDictionary(importToolDataModel, Globals.ImportWarnings, list.Message);
                }
            }
        }
        public void GenericAPICall(ImportToolDataModel importToolDataModel)
        {

            try
            {

                Common.AddChildProperty(importToolDataModel.InputObject, "OptionSet", "sysExData", importToolDataModel.Optionset.SelectedOptionset, false, null);
                Common.AddChildProperty(importToolDataModel.InputObject, "IsImportTool", "sysExData", true, false, null);
                Common.AddChildProperty(importToolDataModel.InputObject, "ToolAddedByUser", "sysExData", Globals.ImportToolsOptionset.MainTab.ImportTaskType.ShortCode + " " + Globals.FileFormat + " Import Tool", false, null);
                Common.AddChildProperty(importToolDataModel.InputObject, "ToolUpdatedByUser", "sysExData", Globals.ImportToolsOptionset.MainTab.ImportTaskType.ShortCode + " " + Globals.FileFormat + " Import Tool", false, null);

                dynamic inputobject = importToolDataModel.InputObject;
                string sresponse = string.Empty;
                if (!String.IsNullOrEmpty(Globals.Metadata.Bodykey))
                {
                    List<dynamic> apibody;
                    apibody = RmAApi.GetPropertyValue(inputobject, Globals.Metadata.Bodykey);
                    if (apibody.Count > 0)
                    {
                        sresponse = Common.CallAPI(RmAApi.GetAPIUrl(importToolDataModel.InputObject), Globals.Metadata.HTTPMethods, apibody);
                    }
                    else
                    {
                        Common.AddProcessLog(importToolDataModel, importToolDataModel.Sourceobject, message: "No matching record found in database.", recordimported: "false", recordvalid: "false", errorreported: "true");
                    }
                }
                else
                {
                    sresponse = Common.CallAPI(RmAApi.GetAPIUrl(importToolDataModel.InputObject), Globals.Metadata.HTTPMethods, importToolDataModel.InputObject);
                }



                if (!String.IsNullOrEmpty(sresponse))
                {
                    AddLog(importToolDataModel, sresponse);
                }

                if (importToolDataModel.Errors.ContainsKey(Globals.ImportErrors) && (importToolDataModel.Errors[Globals.ImportErrors].Count > 0))
                {
                    _Logger.LogErrorsinStaging(importToolDataModel.Errors[Globals.ImportErrors], Globals.ImportErrors, importToolDataModel.InputObject);
                }
                if (importToolDataModel.Errors.ContainsKey(Globals.ImportWarnings) && (importToolDataModel.Errors[Globals.ImportWarnings].Count > 0))
                {
                    _Logger.LogErrorsinStaging(importToolDataModel.Errors[Globals.ImportWarnings], Globals.ImportWarnings, importToolDataModel.Sourceobject);
                }

            }

            catch (Exception e)
            {
                LoggingProcess.ProcessLogger(e.Message, (int)LoggingProcess.LogType.Error);
                throw;
            }

        }
        public void AddLog(ImportToolDataModel importToolDataModel, string sresponse)
        {
            dynamic objDynamic;
            objDynamic = JsonConvert.DeserializeObject<dynamic>(sresponse);
            dynamic type = objDynamic.GetType().ToString();
            if ((type == "Newtonsoft.Json.Linq.JObject") && (objDynamic.ContainsKey("viewModel")))
            {
                if (objDynamic.viewModel == null)
                {
                    importToolDataModel.ImportError = true;
                    Common.AddProcessLog(importToolDataModel, importToolDataModel.Sourceobject, message: "Error occured while " + Globals.ImportType + " importing. Please refer API log file.", recordimported: "false", recordvalid: "false", errorreported: "true");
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
                        Common.AddProcessLog(importToolDataModel, importToolDataModel.Sourceobject, message: "Record is not imported. Please refer import log file.", recordimported: "false", recordvalid: "true", errorreported: "true");
                    }

                    else
                    {
                        importToolDataModel.ClaimsRefId = RmAApi.GetPropertyValue(objDynamic.viewModel, Globals.Metadata.Keyname);
                        importToolDataModel.RecordImported = true;
                        importToolDataModel.ImportWarning = false;
                        importToolDataModel.ImportError = false;
                        Common.AddProcessLog(importToolDataModel, importToolDataModel.Sourceobject, message: "Record is imported", recordimported: "true", recordvalid: "true", errorreported: "false");
                    }

                }

            }
            else
            {
                Log(importToolDataModel, objDynamic, type);
            }

        }
        public void Log(ImportToolDataModel importToolDataModel, dynamic objDynamic, dynamic type)
        {
            if ((type == "System.Boolean") && (objDynamic))
            {
                importToolDataModel.RecordImported = true;
                importToolDataModel.ImportWarning = false;
                importToolDataModel.ImportError = false;
                Common.AddProcessLog(importToolDataModel, importToolDataModel.Sourceobject, message: "Record is imported", recordimported: "true", recordvalid: "true", errorreported: "false");
            }
            else
            {
                if (type != "System.Boolean")
                {
                    importToolDataModel.RecordImported = false;
                    importToolDataModel.ImportError = true;
                    Common.AddProcessLog(importToolDataModel, importToolDataModel.Sourceobject, message: "Error occured while calling " + Globals.Metadata.sURL + " Please refer API log file.", recordimported: "false", recordvalid: "true", errorreported: "true");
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

        }

        public void ExpMessageForDeserializeObject(ImportToolDataModel importToolDataModel, List<ApiMessage> messagesfunds)
        {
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


    }
}
