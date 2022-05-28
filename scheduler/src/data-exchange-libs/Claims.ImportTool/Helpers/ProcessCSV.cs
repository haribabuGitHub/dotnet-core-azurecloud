using ImportTools.Interfaces;
using ImportTools.Models;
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
        public void ProcessData(char separator)
        {
            BaseHelper objBasehelp = new BaseHelper(true, _DbLayer, _Logger);
            DataTable DataTable = null;
            try
            {
                LoggingProcess.ProcessLogger("Reading  file. ", (int)LoggingProcess.LogType.Information);
                CsvFileReader reader = new CsvFileReader(Globals.FileName);
                DataTable = reader.ReadFile(separator);
                if (Globals.ImportToolsOptionset.MainTab.AllowParallelProcessing)
                {
                    DataTable.AsEnumerable().AsParallel().ForAll(row =>
                        {
                            CreateJson(row, objBasehelp);
                        });
                }
                else
                {
                    foreach (DataRow objrow in DataTable.Rows)
                    {
                        CreateJson(objrow, objBasehelp);
                    }
                }
            }
            catch (Exception)
            {
                LoggingProcess.ProcessLogger("Error occured while reading file. ", (int)LoggingProcess.LogType.Error);
                throw;
            }
        }

        public void CreateJson(DataRow row, BaseHelper objBasehelp)
        {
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
                                       AddParentProp(config, RowObj, propertyvalue);
                                   }
                               }
                               IndexPos++;
                           });


                objBasehelp.InsertfileDataintoStaging(RowObj, requiredfieldvalidation);
                RowObj = new ExpandoObject();
            }
            catch (Exception e)
            {
                Common.AddProcessLog("", RowObj, message: "Error occured while reading input file: " + e.Message, errorreported: "true");
                throw;
            }
        }

        public void AddParentProp(MappingConfigField config, ExpandoObject RowObj, object propertyvalue)
        {
            string parentProp = string.Empty;
            if (config.ParentProperty.Contains(","))
            {
                SplitingObject(config, RowObj, propertyvalue, parentProp);
            }
            else
            {
                if (config.IsList == "false")
                    parentProp = !config.ParentProperty.Contains('.') ? config.ParentProperty + "." + config.PropertyName : config.ParentProperty;
                else
                    parentProp = config.ParentProperty;
                Common.AddChildProperty(RowObj, config.PropertyName, parentProp, propertyvalue, Convert.ToBoolean(config.IsList), config);
            }
        }

        public void SplitingObject(MappingConfigField config, ExpandoObject RowObj, object propertyvalue, string parentProp)
        {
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
                    Common.AddChildProperty(RowObj, splitObj.First.Second, parentProp, propertyvalue, Convert.ToBoolean(config.IsList), config);
                }
            }
        }
    }
}
