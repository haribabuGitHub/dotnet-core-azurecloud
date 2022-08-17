using System;
using System.Collections.Generic;
using System.IO;
using Claims.Common;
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
        
        public void WriteProcessLog()
        {            
            string OutputLogDirectory = _globals.AppSettings.OutputLogDirectory;
            if (!Directory.Exists(OutputLogDirectory))
            {
                Directory.CreateDirectory(OutputLogDirectory);
            }
                        
            var outfile = Path.Join(OutputLogDirectory, _globals.ProcessLogFileName);
            AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.ProcessLogFile", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode) + outfile, (int)LogType.Information);       
            File.AppendAllLines(outfile, ProcessLogCollection);
            if (!_globals.ExtractFileDetails.Any(x => x.FileName.Contains(_globals.ProcessLogFileName)))
            {
                _globals.ExtractFileDetails.Add(new FileDetails() { FileName = _globals.ProcessLogFileName, FileTypeEnum = Enums.FileType.LOG, FullFilePath = outfile });
            }
            ProcessLogCollection.Clear();
        }

        public void WriteValidationLog()
        {            
            string OutputLogDirectory = _globals.AppSettings.OutputLogDirectory;
            if (!Directory.Exists(OutputLogDirectory))
            {
                Directory.CreateDirectory(OutputLogDirectory);
            }
         
            var outfile = Path.Join(OutputLogDirectory, _globals.ValidationLogFileName);
            File.AppendAllLines(outfile, ValidationLogCollection);
            if (!_globals.ExtractFileDetails.Any(x => x.FileName.Contains(_globals.ValidationLogFileName)))
            {
                _globals.ExtractFileDetails.Add(new FileDetails() { FileName = _globals.ValidationLogFileName, FileTypeEnum = Enums.FileType.LOG, FullFilePath = outfile });
            }
            AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.ValidationLogFile", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode) + outfile, (int)LogType.Vaildation);
            ValidationLogCollection.Clear();
            WriteProcessLog();            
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
