using Claims.Common;
using ImportTools.Interfaces;
using ImportTools.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;


namespace ImportTools.Helpers
{
    public class ProcessCsv : IProcessFile
    {
        readonly IdatabaseCommonLayer _DbLayer;
        readonly ILoggingProcess _Logger;

        public ProcessCsv(IdatabaseCommonLayer DbLayer, ILoggingProcess Logger)
        {
            _DbLayer = DbLayer;
            _Logger = Logger;
        }

        /// <summary>
        /// Process Csv File Data To Object
        /// </summary>
        /// <returns></returns>
        /// //sbose34 added a parameter of Globals class object
        public bool ProcessData(char separator, Globals Globals)
        {
            BaseHelper objBasehelp = new BaseHelper(true, _DbLayer, _Logger, Globals);
            DataTable DataTable = null;
            try
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ReadFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                CsvFileReader reader = new CsvFileReader(Globals.FileName);
                DataTable = reader.ReadFile(separator);
                if (Globals.AllowParallelProcessing)
                {
                    DataTable.AsEnumerable().AsParallel().ForAll(row =>
                        {
                            CreateJson(row, objBasehelp, Globals);
                        });
                }
                else
                {
                    foreach (DataRow objrow in DataTable.Rows)
                    {
                        CreateJson(objrow, objBasehelp, Globals);
                    }
                }
            }
            catch (Exception)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ReadingFileError", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
            return true;
        }

        //sbose34 added a parameter of Globals class object
        public void CreateJson(DataRow row, BaseHelper objBasehelp, Globals Globals)
        {
            CommonService Common = null;
            Common = new CommonService();
            ExpandoObject RowObj = new ExpandoObject();
            int IndexPos = 0;
            try
            {
                IndexPos = 0;
                List<string> requiredfieldvalidation = new List<string>();
                Globals.RawConfig.ForEach(
                           config =>
                           {
                               if (!string.IsNullOrEmpty(config.PropertyName))
                               {
                                   object propertyvalue;
                                   propertyvalue = Common.GetPropertyValue(Convert.ToString(row[IndexPos]), config, requiredfieldvalidation);
                                   config.Value = Convert.ToString(row[IndexPos]);
                                   if (string.IsNullOrEmpty(config.ParentProperty))
                                   {
                                       foreach (var splitObj in config.PropertyName.Split(','))
                                       {
                                           (RowObj as IDictionary<string, dynamic>).Add(splitObj, propertyvalue);
                                       }
                                   }
                                   else
                                   {
                                       AddParentProp(config, RowObj, propertyvalue, Globals);
                                   }
                               }
                               IndexPos++;
                           });

                var SourceObject = JsonConvert.DeserializeObject<List<MappingConfigField>>(JsonConvert.SerializeObject(Globals.RawConfig));
                objBasehelp.InsertfileDataintoStaging(RowObj, requiredfieldvalidation, Globals, SourceObject);
                RowObj = new ExpandoObject();
            }
            catch (Exception e)
            {
                Common.AddProcessLog(Globals, "", RowObj, message: "Error occured while reading input file: " + e.Message, errorreported: "true");
                throw;
            }
        }
        //sbose34 added a parameter of Globals class object
        public void AddParentProp(MappingConfigField config, ExpandoObject RowObj, object propertyvalue, Globals Globals)
        {
            CommonService Common = null;
            Common = new CommonService();
            string parentProp = string.Empty;
            if (config.ParentProperty.Contains(','))
            {
                SplitingObject(config, RowObj, propertyvalue, parentProp, Globals);
            }
            else
            {
                if (config.IsList == "false")
                    parentProp = !config.ParentProperty.Contains('.') ? config.ParentProperty + "." + config.PropertyName : config.ParentProperty;
                else
                    parentProp = config.ParentProperty;
                Common.AddChildProperty(RowObj, config.PropertyName, parentProp, propertyvalue, Convert.ToBoolean(config.IsList), config, Globals);
            }
        }
        //sbose34 added a parameter of Globals class object
        public static void SplitingObject(MappingConfigField config, ExpandoObject RowObj, object propertyvalue, string parentProp, Globals Globals)
        {
            CommonService Common = null;
            Common = new CommonService();
            foreach (var splitObj in config.ParentProperty.Split(',').Zip(config.PropertyName.Split(',')).Zip(config.IsList.Split(',')))
            {
                if (string.IsNullOrEmpty(splitObj.Second))
                {
                    (RowObj as IDictionary<string, dynamic>).Add(splitObj.First.Second, propertyvalue);
                }
                else
                {

                    if (splitObj.Second == "false")
                        parentProp = !splitObj.First.First.Contains('.') ? splitObj.First.First + "." + splitObj.First.Second : splitObj.First.First;
                    else
                        parentProp = splitObj.First.First;
                    Common.AddChildProperty(RowObj, splitObj.First.Second, parentProp, propertyvalue, Convert.ToBoolean(config.IsList), config, Globals);
                }
            }
        }
    }
}
