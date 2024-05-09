using System;
using System.Collections.Generic;
using System.IO;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Microsoft.Extensions.Logging;
using System.Linq;
using Claims.ImportExtract.Models;

namespace Claims.ExtractTool.Services
{
    public class LogService: ILogService
    {        
        private readonly List<string> ProcessLogCollection;
        private readonly Dictionary<string, List<string>> ValidationLogCollection;        
        private readonly Dictionary<string, List<string>> InformationLogCollection;
        private readonly Globals _globals;
        public ILogger Logger { get; set; }
        public LogService(Globals globals, ILogger logger)
        {
            Logger = logger;
            _globals = globals;            
            ProcessLogCollection = _globals.ProcessLogCollection;
            ValidationLogCollection = new Dictionary<string, List<string>>(StringComparer.CurrentCultureIgnoreCase);            
            InformationLogCollection = new Dictionary<string, List<string>>(StringComparer.CurrentCultureIgnoreCase);
        }        
        
        private string AppendDateTimeToFileName(string FileNameWithExtension, ExportDetails ExportDetails)
        {
            if (ExportDetails.AppendDateTime)
            {
                return FileNameWithExtension.Split(".")[0] + "_" + _globals.TimeStamp + "." + FileNameWithExtension.Split(".")[1];
            }
            else
            {
                return FileNameWithExtension;
            }
        }
        public void WriteProcessLog(ExportDetails exportDetails)
        {
		    if (_globals.IsAPIExport)
            {
                if (_globals.APIResponse.TryGetValue(_globals.Module, out ExtractToolResponse GlobalsModule))
                {
                    GlobalsModule.ProcessLogs = ProcessLogCollection;
                }
                else
                {
                    ExtractToolResponse modelresponse = new ExtractToolResponse();
                    modelresponse.ProcessLogs = ProcessLogCollection;
                    _globals.APIResponse.Add(_globals.Module, modelresponse);
                }
            }
			else {        
            string OutputLogDirectory = _globals.AppSettings.OutputLogDirectory;
            if (!Directory.Exists(OutputLogDirectory))
            {
                Directory.CreateDirectory(OutputLogDirectory);
            }
                        
            string FileName = _globals.ProcessLogFileName;
            if (exportDetails != null && exportDetails.AppendDateTime)
            {
                FileName = AppendDateTimeToFileName(_globals.ProcessLogFileName, exportDetails);
            }
            var outfile = Path.Join(OutputLogDirectory, FileName);
            
            File.AppendAllLines(outfile, ProcessLogCollection);
            if (!_globals.ExtractFileDetails.Any(x => x.FileName.Contains(FileName)))
            {
                _globals.ExtractFileDetails.Add(new FileDetails() { FileName = FileName, FileTypeEnum = Enums.FileType.LOG, FullFilePath = outfile });
            }
            ProcessLogCollection.Clear();
			}
        }

        public void WriteValidationLog(ExportDetails exportDetails)
        {
            
            if (_globals.IsAPIExport)
            {
                if (_globals.APIResponse.TryGetValue(_globals.Module, out ExtractToolResponse globalsmodule))
                {
                    globalsmodule.ValidationLogs = ValidationLogCollection;
                }
                else
                {
                    ExtractToolResponse modelresponse = new ExtractToolResponse();
                    modelresponse.ValidationLogs = ValidationLogCollection;
                    _globals.APIResponse.Add(_globals.Module, modelresponse);
                }
            }
            else
            {
                string OutputLogDirectory = _globals.AppSettings.OutputLogDirectory;
                if (!Directory.Exists(OutputLogDirectory))
                {
                    Directory.CreateDirectory(OutputLogDirectory);
                }
                string FileName = _globals.ValidationLogFileName;
                if (exportDetails != null && exportDetails.AppendDateTime)
                {
                    FileName = FileName = AppendDateTimeToFileName(_globals.ValidationLogFileName, exportDetails);
                }
                var outfile = Path.Join(OutputLogDirectory, FileName);
                List<string> validationLogs = GetValidationLogCollectionFromDictionary();                
                File.AppendAllLines(outfile, validationLogs);
                if (!_globals.ExtractFileDetails.Any(x => x.FileName.Contains(FileName)))
                {
                    _globals.ExtractFileDetails.Add(new FileDetails() { FileName = FileName, FileTypeEnum = Enums.FileType.LOG, FullFilePath = outfile });
                }
                if(ValidationLogCollection.Count > 0)
                {
                    _globals.ExtractToolCompletionCodes.Add(SchedulerJobStatusCodes.CompletedWithValidationErrors);
                }
                else
                {
                    _globals.ExtractToolCompletionCodes.Add(SchedulerJobStatusCodes.Completed);
                }

                ValidationLogCollection.Clear();
                WriteProcessLog(exportDetails);
            }
        }

        public void WriteInformationLog(ExportDetails exportDetails)
        {

            if (_globals.IsAPIExport)
            {
                if (_globals.APIResponse.TryGetValue(_globals.Module, out ExtractToolResponse globalsmodule))
                {
                    globalsmodule.InformationLogs = InformationLogCollection;
                }
                else
                {
                    ExtractToolResponse modelresponse = new ExtractToolResponse();
                    modelresponse.InformationLogs = InformationLogCollection;
                    _globals.APIResponse.Add(_globals.Module, modelresponse);
                }
            }
            else
            {
                string OutputLogDirectory = _globals.AppSettings.OutputLogDirectory;
                if (InformationLogCollection.Count > 0 && !Directory.Exists(OutputLogDirectory))
                {
                    Directory.CreateDirectory(OutputLogDirectory);
                }
                string FileName = _globals.InformationLogFileName;
                if (exportDetails != null && exportDetails.AppendDateTime)
                {
                    FileName = FileName = AppendDateTimeToFileName(_globals.InformationLogFileName, exportDetails);
                }
                var outfile = Path.Join(OutputLogDirectory, FileName);
                List<string> informationLogs = GetInformationLogCollectionFromDictionary();
                if (InformationLogCollection.Count > 0)
                {
                    File.AppendAllLines(outfile, informationLogs);
                }
                if (!_globals.ExtractFileDetails.Any(x => x.FileName.Contains(FileName)))
                {
                    _globals.ExtractFileDetails.Add(new FileDetails() { FileName = FileName, FileTypeEnum = Enums.FileType.LOG, FullFilePath = outfile });
                }

                InformationLogCollection.Clear();
            }
        }

        private List<string> GetValidationLogCollectionFromDictionary()
        {
            List<string> validationLogs = new List<string>();
            foreach(KeyValuePair<string,List<string>> logs in ValidationLogCollection)
            {
                validationLogs.AddRange(logs.Value);
            }
            return validationLogs;
        }

        private List<string> GetInformationLogCollectionFromDictionary()
        {
            List<string> informationLogs = new List<string>();
            foreach (KeyValuePair<string, List<string>> logs in InformationLogCollection)
            {
                informationLogs.AddRange(logs.Value);
            }
            return informationLogs;
        }

        /// <summary>
        /// Build a string builder object for process log which will finally be written into the process log file.
        /// </summary>
        /// <param name="content"></param>
        /// <param name="MessageCode"></param>
        public void AddProcessLog(string content, int MessageCode=0)
        {
            ProcessLogCollection.Add(System.DateTime.Now.ToString() + " " + content);
            if (Logger != null)
            {
                string Date = System.DateTime.Now.ToString();
                switch (MessageCode)
                {
                    case 1:
                        Logger.LogError("{Date:l}---{content} ", Date,content);
                        break;
                    case 2:
                        Logger.LogInformation("{Date:l}---{content} ", Date, content);
                        break;
                    case 3:
                        Logger.LogWarning("{Date:l}---{content} ", Date, content);
                        break;

                }
            }
            else
            {
                Console.WriteLine(System.DateTime.Now.ToString() + "---" + content + " ");
            }
        }

        /// <summary>
        /// Generates validation log. 
        /// </summary>
        /// <param name="content">the validation message.</param>
        /// <param name="UniqueKeyValue">the unique key or primary key or unique identifier for which the log is being generated.</param>
        public void AddValidationLog(string content, string UniqueKeyValue)
        {            
			if(ValidationLogCollection.TryGetValue(UniqueKeyValue, out List<string> value))
            {
                List<string> validationLogs = value;
                validationLogs.Add(content);
            }
            else
            {                
                ValidationLogCollection.Add(UniqueKeyValue, new List<string>() { content });
            }            
            
        }        

        /// <summary>
        /// Generates information log. 
        /// </summary>
        /// <param name="content">the information message.</param>
        /// <param name="UniqueKeyValue">the unique key or primary key or unique identifier for which the log is being generated.</param>
        public void AddInformationLog(string content, string UniqueKeyValue)
        {
            if (InformationLogCollection.TryGetValue(UniqueKeyValue, out List<string> value))
            {
                List<string> informationLogs = value;
                informationLogs.Add(content);
            }
            else
            {
                InformationLogCollection.Add(UniqueKeyValue, new List<string>() { content });
            }

        }

        public List<string> GetValidationLogs(string UniqueValue)
        {
            var logList = ValidationLogCollection.Select(logKey => logKey.Key).Where(logKey => _globals.ExtractValidationLogKeys.Any(x => x.Contains(logKey.Split('_')[0]))).Select(logKey => ValidationLogCollection[logKey].Select(log => (logKey, log))).ToList();
            if(logList.Count > 0)
            {
                List<string> UniqueValueLogList= new List<string>();
                var vLogList= ValidationLogCollection.Select(logKey => logKey.Key).Where(logKey =>logKey.EndsWith(UniqueValue)).Select(logKey => ValidationLogCollection[logKey].Select(log => (logKey, log))).ToList();
                foreach(var logDetail in vLogList.SelectMany(x => x))
                {
                    UniqueValueLogList.Add(logDetail.log);
                }
                return UniqueValueLogList;
            }
            return ValidationLogCollection.TryGetValue(UniqueValue, out List<string> value) ? value : new List<string>();
        }       

    }
}
