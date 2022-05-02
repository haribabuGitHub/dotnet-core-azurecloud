using System;
using System.IO;
using Claims.ExtractTool.Models;

namespace Claims.ExtractTool.Services
{
    static class LogService
    {
        public static void WriteProcessLog()
        {
            SetLogDirectory();
            string OutputLogDirectory = Path.Combine(Globals.AppSettings.OutputLogDirectory, Globals.SubDirForLog);
            if (!Directory.Exists(OutputLogDirectory))
            {
                Directory.CreateDirectory(OutputLogDirectory);
            }
            
            var outfile = Path.Join(OutputLogDirectory, Globals.ProcessLogFileName);
            AddProcessLog("Process log file location :" + outfile);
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
            AddProcessLog("validation log file location :" + outfile);
            Globals.ValidationLogCollection.Clear();
            WriteProcessLog();            
        }

        /// <summary>
        /// Build a string builder object for process log which will finally be written into the process log file.
        /// </summary>
        /// <param name="content"></param>
        public static void AddProcessLog(string content, string MessageCode="")
        {
            MessageCode = string.IsNullOrEmpty(MessageCode) ? "0 ^*^*^ " : MessageCode;
            Globals.ProcessLogCollection.Add(System.DateTime.Now.ToString() + " " + content);
            Console.WriteLine(MessageCode + System.DateTime.Now.ToString() + "---" + content + " ");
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
