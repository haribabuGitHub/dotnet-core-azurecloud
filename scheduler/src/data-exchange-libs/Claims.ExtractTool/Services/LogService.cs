using System;
using System.Collections.Generic;
using System.IO;
using Claims.Common;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Microsoft.Extensions.Logging;

namespace Claims.ExtractTool.Services
{
    public class LogService: ILogService
    {
        private readonly Dictionary<string, string> _config;
        private readonly List<string> ProcessLogCollection;
        private readonly List<string> ValidationLogCollection;
        private readonly Globals Globals;
        public ILogger Logger { get; set; }
        public LogService(Dictionary<string,string> config, ILogger logger,Globals globals)
        {
            Globals = globals;
            Logger = logger;
            _config = config;
            ProcessLogCollection = new List<string>();
            ValidationLogCollection = new List<string>();
        }        
        
        public void WriteProcessLog()
        {            
            string OutputLogDirectory = Path.Combine(GetValueFromDictionary("OutputLogDirectory"), GetValueFromDictionary("SubDirForLog"));
            if (!Directory.Exists(OutputLogDirectory))
            {
                Directory.CreateDirectory(OutputLogDirectory);
            }
            
            var outfile = Path.Join(OutputLogDirectory, GetValueFromDictionary("ProcessLogFileName"));
            //AddProcessLog("Process log file location :" + outfile, (int)LogType.Information);
            AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.ProcessLogFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + outfile, (int)LogType.Information);       
            File.AppendAllLines(outfile, ProcessLogCollection);
            ProcessLogCollection.Clear();
        }

        public void WriteValidationLog()
        {            
            string OutputLogDirectory = Path.Combine(GetValueFromDictionary("OutputLogDirectory"), GetValueFromDictionary("SubDirForLog"));
            if (!Directory.Exists(OutputLogDirectory))
            {
                Directory.CreateDirectory(OutputLogDirectory);
            }
            var outfile = Path.Join(OutputLogDirectory, GetValueFromDictionary("ValidationLogFileName"));            
            File.AppendAllLines(outfile, ValidationLogCollection);
            //AddProcessLog("validation log file location :" + outfile, (int)LogType.Vaildation);
            AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.ValidationLogFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + outfile, (int)LogType.Vaildation);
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
            switch (MessageCode)
            {
                case 1:
                    Logger.LogError(System.DateTime.Now.ToString() + "---" + content + " ");
                    break;
                case 2:
                    Logger.LogInformation( System.DateTime.Now.ToString() + "---" + content + " ");
                    break;
                case 3:
                    Logger.LogWarning(System.DateTime.Now.ToString() + "---" + content + " ");
                    break;

            }
        }

        public void AddValidationLog(string content)
        {
            ValidationLogCollection.Add(System.DateTime.Now.ToString() + " " + content);
        }
        private string GetValueFromDictionary(string key)
        {
            if (_config.ContainsKey(key))
            {
                return _config[key];
            }
            else
            {
                return string.Empty;
            }

        }
    }
}
