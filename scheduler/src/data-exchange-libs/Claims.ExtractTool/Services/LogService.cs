using System;
using System.IO;
using Claims.ExtractTool.Models;
using Microsoft.Extensions.Logging;

namespace Claims.ExtractTool.Services
{
    static class LogService
    {
        public static ILogger Logger { get; set; }
        public  enum LogType
        {
            Error = 1, Information = 2, Vaildation=3
        }
        public static void WriteProcessLog()
        {
            SetLogDirectory();
            string OutputLogDirectory = Path.Combine(Globals.AppSettings.OutputLogDirectory, Globals.SubDirForLog);
            if (!Directory.Exists(OutputLogDirectory))
            {
                Directory.CreateDirectory(OutputLogDirectory);
            }
            
            var outfile = Path.Join(OutputLogDirectory, Globals.ProcessLogFileName);
            AddProcessLog("Process log file location :" + outfile, (int)LogService.LogType.Information);
            File.AppendAllLines(outfile, Globals.ProcessLogCollection);
            Globals.ProcessLogCollection.Clear();
        }

        public static void WriteValidationLog()
        {
            SetLogDirectory();
            string OutputLogDirectory = Path.Combine(Globals.AppSettings.OutputLogDirectory, Globals.SubDirForLog);
            if (!Directory.Exists(OutputLogDirectory))
            {
                Directory.CreateDirectory(OutputLogDirectory);
            }
            var outfile = Path.Join(OutputLogDirectory, Globals.ValidationLogFileName);            
            File.AppendAllLines(outfile, Globals.ValidationLogCollection);
            AddProcessLog("validation log file location :" + outfile, (int)LogService.LogType.Vaildation);
            Globals.ValidationLogCollection.Clear();
            WriteProcessLog();            
        }

        /// <summary>
        /// Build a string builder object for process log which will finally be written into the process log file.
        /// </summary>
        /// <param name="content"></param>
        /// <param name="MessageCode"></param>
        public static void AddProcessLog(string content, int MessageCode=0)
        {
            Globals.ProcessLogCollection.Add(System.DateTime.Now.ToString() + " " + content);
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

        public static void AddValidationLog(string content)
        {
            Globals.ValidationLogCollection.Add(System.DateTime.Now.ToString() + " " + content);
        }

        private static void SetLogDirectory()
        {
            Globals.SubDirForLog = string.IsNullOrEmpty(Globals.SubDirForLog) ? Globals.Module.ToUpper() + "-" + Globals.JobId + "-" + System.DateTime.Now.ToString("yyyyMMdd") : Globals.SubDirForLog;
        }
        
        
    }
}
