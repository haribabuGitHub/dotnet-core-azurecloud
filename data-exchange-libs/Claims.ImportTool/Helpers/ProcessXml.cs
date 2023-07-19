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
            DataTable DataTable = null;
            DataSet ds;
            try
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ReadFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);

                XmlFileReader reader = new XmlFileReader(Globals.FileName);
                ds = reader.XmlReadFile(separator, Globals);

                if (Globals.AllowParallelProcessing)
                {
                    DataTable.AsEnumerable().AsParallel().ForAll(row =>
                    {
                        CreateJson(row, objBasehelp, Globals);
                    });
                }
                else
                {
                    foreach (DataRow objrow in ds.Tables[0].Rows)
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
        public static void CreateJson(DataRow row, BaseHelper objBasehelp, Globals Globals)
        {
            CommonService Common = null;
            Common = new CommonService();
            object propertyvalue = null;
            IDictionary<string, dynamic> RowObj = new ExpandoObject();
            Tuple<string, string> parentProperty = null;

            try
            {

                List<string> requiredfieldvalidation = new List<string>();
                Globals.RawConfig.ForEach(
                           config =>
                           {
                               if (!string.IsNullOrEmpty(config.PropertyName))
                               {
                                   propertyvalue = Common.GetPropertyValue(Convert.ToString(row[config.SourceFieldName]), config, requiredfieldvalidation);
                                   config.Value = Convert.ToString(row[config.SourceFieldName]);
                                   var condition = config.IsList != null;
                                   var isListflag = condition;
                                   parentProperty = new Tuple<string, string>(config.ParentProperty, isListflag.ToString());


                                   if (string.IsNullOrEmpty(config.ParentProperty))
                                   {

                                       (RowObj).Add(config.PropertyName, propertyvalue);

                                   }
                                   else
                                   {

                                       Common.AddChildProperty(RowObj as ExpandoObject, config.PropertyName, config.ParentProperty, propertyvalue, isListflag, config, Globals);

                                   }
                               }
                           });

                var SourceObject = JsonConvert.DeserializeObject<List<MappingConfigField>>(JsonConvert.SerializeObject(Globals.RawConfig));
                RowObj.Add("Sourceobject", SourceObject);
                objBasehelp.InsertfileDataintoStaging(RowObj as ExpandoObject, requiredfieldvalidation, Globals, RowObj["Sourceobject"]);
                RowObj = new ExpandoObject();
            }
            catch (Exception e)
            {
                Common.AddProcessLog(Globals, "", RowObj, message: "Error occured while reading input file: " + e.Message, errorreported: "true");
                throw;
            }
        }
    }
}