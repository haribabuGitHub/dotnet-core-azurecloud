using ImportTools.Interfaces;
using ImportTools.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;


namespace ImportTools.Helpers
{
    //sbose34 for Text
    public class ProcessText : IProcessFile
    {
      readonly  IdatabaseCommonLayer _DbLayer;
        readonly ILoggingProcess _Logger;

        public ProcessText(IdatabaseCommonLayer DbLayer, ILoggingProcess Logger)
        {
            _DbLayer = DbLayer;
            _Logger = Logger;
        }

        /// <summary>
        /// Process Pipe File Data To Object
        /// </summary>
        /// <returns></returns>
        public void ProcessData(char separator)
        {

            BaseHelper objBasehelp = new BaseHelper(true, _DbLayer, _Logger);
            DataTable DataTable = null;
            DataSet ds;
            try
            {
                LoggingProcess.ProcessLogger("Reading  file. ", (int)LoggingProcess.LogType.Information);

                TextFileReader reader = new TextFileReader(Globals.FileName);
                ds = reader.TextReadFile(separator);

                if (Globals.ImportToolsOptionset.MainTab.AllowParallelProcessing)
                {
                    DataTable.AsEnumerable().AsParallel().ForAll(row =>
                    {
                        CreateJson(row, objBasehelp);
                    });
                }
                else
                {
                    foreach (DataRow objrow in ds.Tables[0].Rows)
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
            object propertyvalue = null;
            IDictionary<string, dynamic> RowObj = new ExpandoObject();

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


                                   if (string.IsNullOrEmpty(config.ParentProperty))
                                   {

                                       (RowObj).Add(config.PropertyName, propertyvalue);

                                   }
                                   else
                                   {

                                       Common.AddChildProperty(RowObj as ExpandoObject, config.PropertyName, config.ParentProperty, propertyvalue, Convert.ToBoolean(config.IsList), config);

                                   }
                               }
                           });


                objBasehelp.InsertfileDataintoStaging(RowObj as ExpandoObject, requiredfieldvalidation);
                RowObj = new ExpandoObject();
            }
            catch (Exception e)
            {
                Common.AddProcessLog("", RowObj, message: "Error occured while reading input file: " + e.Message, errorreported: "true");
                throw;
            }
        }
    }
}