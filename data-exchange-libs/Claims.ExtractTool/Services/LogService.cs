using System;
using System.Collections.Generic;
using System.IO;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace Claims.ExtractTool.Services
{
    public class LogService: ILogService
    {        
        private readonly List<string> ProcessLogCollection;
        private readonly List<string> ValidationLogCollection;
        private readonly Globals _globals;
        public ILogger Logger { get; set; }
        public LogService(Globals globals, ILogger logger)
        {
            Logger = logger;
            _globals = globals;            
            ProcessLogCollection = _globals.ProcessLogCollection;
            ValidationLogCollection = new List<string>();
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
                if (_globals.APIResponse.ContainsKey(_globals.Module))
                {
                    _globals.APIResponse[_globals.Module].ProcessLogs = ProcessLogCollection;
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
                if (_globals.APIResponse.ContainsKey(_globals.Module))
                {
                    _globals.APIResponse[_globals.Module].ValidationLogs = ValidationLogCollection;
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
                File.AppendAllLines(outfile, ValidationLogCollection);
                if (!_globals.ExtractFileDetails.Any(x => x.FileName.Contains(FileName)))
                {
                    _globals.ExtractFileDetails.Add(new FileDetails() { FileName = FileName, FileTypeEnum = Enums.FileType.LOG, FullFilePath = outfile });
                }

                ValidationLogCollection.Clear();
                WriteProcessLog(exportDetails);
            }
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
                switch (MessageCode)
                {
                    case 1:
                        Logger.LogError(System.DateTime.Now.ToString() + "---" + content + " ");
                        break;
                    case 2:
                        Logger.LogInformation(System.DateTime.Now.ToString() + "---" + content + " ");
                        break;
                    case 3:
                        Logger.LogWarning(System.DateTime.Now.ToString() + "---" + content + " ");
                        break;

                }
            }
            else
            {
                Console.WriteLine(System.DateTime.Now.ToString() + "---" + content + " ");
            }
        }

        public void AddValidationLog(string content)
        {
            if (Logger != null)
            {
                Logger.LogWarning(System.DateTime.Now.ToString() + "---" + content + " ");
            }
            ValidationLogCollection.Add(System.DateTime.Now.ToString() + " " + content);
        }
        
    }
}
