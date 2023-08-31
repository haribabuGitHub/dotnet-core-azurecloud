using Claims.Common;
using ImportTools.Interfaces;
using ImportTools.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ImportTools.Helpers
{
   public class LoggingProcess : ILoggingProcess
    {
         readonly IdatabaseCommonLayer _Dblayer;
        public LoggingProcess(IdatabaseCommonLayer Dblayer)
        {
            _Dblayer = Dblayer;
        }

        public enum LogType
        {
            Error = 1, Information = 2, Validation = 3
        }

        //sbose34 added a paramter Globals class 
        public void CreateLogfiles(Globals Globals)
        {
            WriteProcessLoginStaging(Globals);
            if (Globals.JobId > 0)
            {
                CreateProcessLogcsvFile(Globals);
                CreateerrorcsvFile(Globals.ValidationErrors, Globals);
                CreateerrorcsvFile(Globals.ValidationWarnings, Globals);
                CreateerrorcsvFile(Globals.ImportErrors, Globals);
                CreateerrorcsvFile(Globals.ImportWarnings, Globals);
                _Dblayer.DeleteFromStaging(Globals.ProcessLog, Globals);
                _Dblayer.DeleteFromStaging(Globals.ValidationErrors, Globals);
                _Dblayer.DeleteFromStaging(Globals.ImportErrors, Globals);
                _Dblayer.DeleteFromStaging(Globals.ImportWarnings, Globals);
                _Dblayer.DeleteFromStaging(Globals.ValidationWarnings, Globals);
            }
        }
        //sbose34 added a paramter Globals class 
        public void WriteProcessLoginStaging(Globals Globals)
        {
            if (Globals.ProcessLogList != null)
            {
                foreach (ProcessLogObject item in Globals.ProcessLogList.Values)
                {
                    WriteProcessLoginStaging(item, Globals);
                }
            }
        }
        //sbose34 added a paramter Globals class 
        public void WriteProcessLoginStaging(ProcessLogObject ProcessLogObject, Globals Globals)
        {
            try
            {
                _Dblayer.SaveerrorJsonToDatabase(Newtonsoft.Json.JsonConvert.SerializeObject(ProcessLogObject), Globals.ProcessLog, Globals);
            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.LogError", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
        }
        //sbose34 added a paramter Globals class 
        public void WriteLoginStaging(string Errs, string errortype, dynamic sourceobject, Globals Globals, string fieldname, string srecordname)
        {

            StagingErrorJson stagingErrorJson;

            try
            {
                stagingErrorJson = new StagingErrorJson
                {
                    Jobid = Globals.JobId,
                    Recordname = srecordname,
                    Fieldname = fieldname,
                    Error = Errs
                };
                _Dblayer.SaveerrorJsonToDatabase(Newtonsoft.Json.JsonConvert.SerializeObject(stagingErrorJson), errortype, Globals);


            }
            catch (Exception ex)
            {

                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.LogError", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;

            }
        }

        //sbose34 added a paramter Globals class 
        public void CreateerrorcsvFile(string errortype, Globals Globals)
        {
            string filePath = Path.Combine(Globals.appsettingsConfig.filedownloadpath, errortype + "_" + Globals.JobId + ".csv");
            LoggingProcess.ProcessLogger("Filedownloadpath in CreateerrorcsvFile -" + filePath, (int)LoggingProcess.LogType.Information, Globals);

            List<StagingErrorJson> errorlog;
            FileStream fs = null;
            try
            {
                errorlog = _Dblayer.SelectStagingErrorJsonLog(errortype, Globals);

                switch (errortype)
                {
                    case Globals.ValidationErrors:
                        Globals.validationerrorcount = errorlog.Count;
                        break;
                    case Globals.ImportErrors:
                        Globals.importerrorcount = errorlog.Count;
                        break;
                    case Globals.ImportWarnings:
                        Globals.importwarningcount = errorlog.Count;
                        break;
                }
                if (errorlog.Count > 0)
                {

                    fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
                    using (StreamWriter sw = new StreamWriter(fs))
                    {
                        fs = null;
                        string header = string.Format("{0},{1},{2}", "Field Name", "Unique identifier", "Message");

                        sw.WriteLine(header);

                        foreach (StagingErrorJson mongoErrorJson in errorlog)
                        {
                            string csvRow = string.Format("{0},{1},{2}", mongoErrorJson.Fieldname, mongoErrorJson.Recordname, mongoErrorJson.Error);
                            sw.WriteLine(csvRow);
                        }
                        sw.Flush();
                    }



                }

            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.LogError", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
            finally
            {
                if (fs != null)
                {
                    fs.Dispose();
                }
            }


        }
        //sbose34 added a paramter Globals class 
        public void CreateProcessLogcsvFile(Globals Globals)
        {
            string filePath = Path.Combine(Globals.appsettingsConfig.filedownloadpath, Globals.ProcessLog + "_" + Globals.JobId + ".csv");
            LoggingProcess.ProcessLogger("Filedownloadpath in CreateProcessLogcsvFile -" + filePath, (int)LoggingProcess.LogType.Information, Globals);

            List<ProcessLogObject> errorlog;
            FileStream fs = null;
            try
            {
                errorlog = _Dblayer.SelectProcessLog(Globals.ProcessLog, Globals);

                if (errorlog.Count > 0)
                {
                    fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);



                    using (StreamWriter sw = new StreamWriter(fs))
                    {
                        fs = null;
                        string header = string.Format("{0},{1},{2},{3},{4},{5},{6},{7}", "Field Name", "Unique identifier", "Source Field Name", "Source Value", "Record Valid", "Record Imported", "Error Reported", "Message");



                        sw.WriteLine(header);



                        foreach (ProcessLogObject stagingProcessLogJson in errorlog)
                        {
                            string csvRow = string.Format("{0},{1},{2},{3},{4},{5},{6},{7}", stagingProcessLogJson.Fieldname, stagingProcessLogJson.Recordname, stagingProcessLogJson.Sourcekeyname, stagingProcessLogJson.Sourcekeyvalue, stagingProcessLogJson.Recordvalid, stagingProcessLogJson.Recordimported, stagingProcessLogJson.Errorreported, stagingProcessLogJson.Message);
                            sw.WriteLine(csvRow);
                        }
                        sw.Flush();
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.LogError", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
            finally
            {
                if (fs != null)
                {
                    fs.Dispose();
                }
            }



        }
        //sbose34 added a paramter Globals class 
        public void LogErrorsinStaging(List<string> Errs, string errortype, dynamic sourceobject, Globals Globals, string fieldname, string srecordname)
        {
            foreach (string serror in Errs)
            {
                WriteLoginStaging(serror, errortype, sourceobject, Globals, fieldname, srecordname);
            }
        }

        //sbose34 modifies for RMA-94669
        //sbose34 added a paramter Globals class 
        public void LogValidationErrorsinStaging(ImportToolDataModel importToolDataModel, Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();
            RmAApi rmAApi = new RmAApi();

            //sbose34 added for RMA-104073-start

            if (importToolDataModel.Errors.TryGetValue(Globals.ValidationErrors, out List<string> GlobalsValidationErrors) && (GlobalsValidationErrors.Count > 0))
            {
                Common.AddProcessLog(Globals, importToolDataModel.InputObject, importToolDataModel.Sourceobject, message: "Record is invalid. Refer validation file for more details.", recordvalid: "false", recordimported: "false", errorreported: "true");
                LogErrorsinStaging(importToolDataModel.Errors[Globals.ValidationErrors], Globals.ValidationErrors, importToolDataModel.Sourceobject, Globals, RmAApi.GetSourceErrorField(Globals), Convert.ToString(rmAApi.GetPropertyValue(importToolDataModel.Sourceobject, Globals.Metadata.SourceErrorValue)));
                if (importToolDataModel.Errors.TryGetValue(Globals.ValidationWarnings, out List<string> value) && (value.Count > 0))
                {
                    LogErrorsinStaging(importToolDataModel.Errors[Globals.ValidationWarnings], Globals.ValidationWarnings, importToolDataModel.Sourceobject, Globals, RmAApi.GetSourceErrorField(Globals), Convert.ToString(rmAApi.GetPropertyValue(importToolDataModel.Sourceobject, Globals.Metadata.SourceErrorValue)));
                }
            }
            else if (importToolDataModel.Errors.TryGetValue(Globals.ValidationWarnings, out List<string> value) && (value.Count > 0))
            {
                if (Globals.Mode == "VALIDATION")
                {
                    LogErrorsinStaging(importToolDataModel.Errors[Globals.ValidationWarnings], Globals.ValidationWarnings, importToolDataModel.Sourceobject, Globals, RmAApi.GetSourceErrorField(Globals), Convert.ToString(rmAApi.GetPropertyValue(importToolDataModel.Sourceobject, Globals.Metadata.SourceErrorValue)));
                    Common.AddProcessLog(Globals, importToolDataModel.InputObject, importToolDataModel.Sourceobject, message: "Record is valid however having some warnings. Please refer warning log file for more details.", recordvalid: "true", recordimported: "false", errorreported: "false");
                }
                else
                {
                    LogErrorsinStaging(importToolDataModel.Errors[Globals.ValidationWarnings], Globals.ValidationWarnings, importToolDataModel.Sourceobject, Globals, RmAApi.GetSourceErrorField(Globals), Convert.ToString(rmAApi.GetPropertyValue(importToolDataModel.Sourceobject, Globals.Metadata.SourceErrorValue)));
                }
            }
            else if (Globals.Mode == "VALIDATION")
            {
                Common.AddProcessLog(Globals, importToolDataModel.InputObject, importToolDataModel.Sourceobject, message: "Record is valid and ready for import", recordvalid: "true", recordimported: "false", errorreported: "false");
            }
            //sbose34 added for RMA-104073-end 
        }

        //sbose34 added a paramter Globals class 
        public static void ProcessLogger(string content, int MessageCode, Globals Globals)
        {
            string Date = System.DateTime.Now.ToString();
            switch (MessageCode)
            {
                case 1:
                    Globals.Logger.LogError("{MessageCode}---{Date:l}---{content:l} ", MessageCode, Date, content);
                    break;
                case 2:
                    Globals.Logger.LogInformation("{MessageCode}---{Date:l}---{content:l} ", MessageCode, Date, content);
                    break;
                case 3:
                    Globals.Logger.LogWarning("{MessageCode}---{Date:l}---{content:l} ", MessageCode, Date, content);
                    break;
            }
        }
    }
}
