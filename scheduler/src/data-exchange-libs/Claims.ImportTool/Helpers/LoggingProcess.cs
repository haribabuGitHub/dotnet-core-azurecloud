using ImportTools.Interfaces;
using ImportTools.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;

namespace ImportTools.Helpers
{
   public class LoggingProcess: ILoggingProcess
    {
         readonly IdatabaseCommonLayer _Dblayer;
        public LoggingProcess(IdatabaseCommonLayer Dblayer)
        {
            _Dblayer = Dblayer;
        }

        public enum LogType
        {
            Error =1 , Information = 2, Validation =3
        }

        public void CreateLogfiles()
        {
            WriteProcessLoginStaging();
            if (Globals.JobId > 0)
            {
                CreateProcessLogcsvFile();
                CreateerrorcsvFile(Globals.ValidationErrors);
                CreateerrorcsvFile(Globals.ImportErrors);
                CreateerrorcsvFile(Globals.ImportWarnings);
                _Dblayer.DeleteFromStaging(Globals.ProcessLog);
                _Dblayer.DeleteFromStaging(Globals.ValidationErrors);
                _Dblayer.DeleteFromStaging(Globals.ImportErrors);
                _Dblayer.DeleteFromStaging(Globals.ImportWarnings);
            }
        }

        public void WriteProcessLoginStaging()
        {
            if (Globals.ProcessLogList != null)
            {
                foreach (ProcessLogObject item in Globals.ProcessLogList.Values)
                {
                    WriteProcessLoginStaging(item);
                }
            }
        }
        public void WriteProcessLoginStaging(ProcessLogObject ProcessLogObject)
        {
            try
            {
                _Dblayer.SaveerrorJsonToDatabase(Newtonsoft.Json.JsonConvert.SerializeObject(ProcessLogObject), Globals.ProcessLog);
            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger("Error Occured while writing log file: " + ex.Message, (int)LoggingProcess.LogType.Error);
                throw ;
            }
        }
        public  void WriteLoginStaging(string Errs, string errortype, dynamic sourceobject)
        {

            string srecordname = string.Empty;
            StagingErrorJson stagingErrorJson ;
            string fieldname = string.Empty;
            try
            {
                fieldname = RmAApi.GetSourceErrorField();
                srecordname = Convert.ToString(RmAApi.GetPropertyValue(sourceobject, Globals.Metadata.SourceErrorValue));
            }
            catch
            { 
                //do nothing
            }

            try
            {
                stagingErrorJson = new StagingErrorJson
                {
                    Jobid = Globals.JobId,
                    Recordname = srecordname,
                    Fieldname = fieldname,
                    Error = Errs
                };
                _Dblayer.SaveerrorJsonToDatabase(Newtonsoft.Json.JsonConvert.SerializeObject(stagingErrorJson), errortype);


            }
            catch (Exception ex)
            {

                LoggingProcess.ProcessLogger("Error Occured while writing log file: " + ex.Message, (int)LoggingProcess.LogType.Error);
                throw;
                
            }
        }
      
        public  void CreateerrorcsvFile(string errortype)
        {

            string filePath = Globals.appsettingsConfig.filedownloadpath + @"\\" + errortype + "_" + Globals.JobId + ".csv";
            List<StagingErrorJson> errorlog;
            FileStream fs = null;
            try
            {
                errorlog = _Dblayer.SelectStagingErrorJsonLog(errortype);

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
                LoggingProcess.ProcessLogger("Error Occured while writing log file: " + ex.Message, (int)LoggingProcess.LogType.Error);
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
        public  void CreateProcessLogcsvFile()
        {

            string filePath = Globals.appsettingsConfig.filedownloadpath + @"\\" + Globals.ProcessLog + "_" + Globals.JobId + ".csv";
            List<ProcessLogObject> errorlog;
            FileStream fs = null;
            try
            {
                errorlog = _Dblayer.SelectProcessLog(Globals.ProcessLog);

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
                LoggingProcess.ProcessLogger("Error Occured while writing log file: " + ex.Message, (int)LoggingProcess.LogType.Error);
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

        public void LogErrorsinStaging(List<string> Errs, string errortype, dynamic sourceobject)
        {
            foreach (string serror in Errs)
            {
                WriteLoginStaging(serror, errortype, sourceobject);
            }
        }

        //sbose34 modifies for RMA-94669
        public void LogValidationErrorsinStaging(ImportToolDataModel importToolDataModel)
        {

            if (importToolDataModel.Errors.ContainsKey(Globals.ValidationErrors) && (importToolDataModel.Errors[Globals.ValidationErrors].Count > 0))
            {
                Common.AddProcessLog(importToolDataModel.InputObject, importToolDataModel.Sourceobject, message: "Record is invalid. Refer validation file for more details.", recordvalid: "false", recordimported: "false", errorreported: "true");
                LogErrorsinStaging(importToolDataModel.Errors[Globals.ValidationErrors], Globals.ValidationErrors, importToolDataModel.Sourceobject);
            }
            else if (!importToolDataModel.Errors.ContainsKey(Globals.ValidationErrors) && Globals.ImportToolsOptionset.MainTab.Mode == "VALIDATION")
            {
                Common.AddProcessLog(importToolDataModel.InputObject, importToolDataModel.Sourceobject, message: "Record is valid and ready for import", recordvalid: "true", recordimported: "false", errorreported: "false");
            }
        }

        public static void ProcessLogger(string content, int MessageCode)
        {
            switch (MessageCode)
            {
                case 1:
                    Globals.Logger.LogError(MessageCode + "---" + System.DateTime.Now.ToString() + "---" + content + " ");
                    break;
                case 2:
                    Globals.Logger.LogInformation(MessageCode + "---" + System.DateTime.Now.ToString() + "---" + content + " ");
                    break;
                case 3:
                    Globals.Logger.LogWarning(MessageCode + "---" + System.DateTime.Now.ToString() + "---" + content + " ");
                    break;
            }
        }
    }
}
