using Claims.Common;
using ImportTools.Interfaces;
using ImportTools.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;

namespace ImportTools.Helpers
{
    //sbose34 for XML File
    public class ProcessXml : IProcessFile
    {
        readonly IdatabaseCommonLayer _DbLayer;
        readonly ILoggingProcess _Logger;

        public ProcessXml(IdatabaseCommonLayer DbLayer, ILoggingProcess Logger)
        {
            _DbLayer = DbLayer;
            _Logger = Logger;
        }

        /// <summary>
        /// Process XML File Data To Object
        /// </summary>
        /// <returns></returns>
        /// //sbose34 added a parameter of Globals class object
        public bool ProcessData(char separator, Globals Globals)
        {

            BaseHelper objBasehelp = new BaseHelper(true, _DbLayer, _Logger, Globals);
            try
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ReadFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);

                XmlReadFile(objBasehelp, Globals);
                
            }
            catch (Exception)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ReadingFileError", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
            return true;
        }

        public static void XmlReadFile(BaseHelper baseHelper, Globals Globals)
        {
            try
            {

                DataTable DataTable = new DataTable();
                BaseHelper.ColumnCreation(Globals.RawConfig, DataTable);
                XmlDocument doc = new XmlDocument();
                doc.Load(Globals.FileName);
                XmlNodeList items = doc.SelectNodes(Globals.Metadata.XPath);
               
                IDictionary<string, dynamic> RowObj;
                foreach (XmlNode item in items)
                    {
                        CsvRow row = new CsvRow();
                        DataRow dr1 = DataTable.NewRow();
                        int rows = 0;
                        string value = "";

                        Globals.RawConfig.ForEach(
                        config =>
                        {
                            value = (item[config.SourceFieldName].InnerText);
                            row.Add(value);

                            dr1[rows] = value;
                            rows++;

                        });
                        RowObj = BaseHelper.CreateInputObject(Globals.RawConfig, dr1, Globals);
                        DataTable.Rows.Clear();
                        baseHelper.InsertfileDataintoStaging(RowObj as ExpandoObject, RowObj["RequiredFields"], Globals, RowObj["Sourceobject"]);
                    }
                DataTable.Clear();
               
            }
            catch (Exception)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ReadingFileError", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
        }
    }
}