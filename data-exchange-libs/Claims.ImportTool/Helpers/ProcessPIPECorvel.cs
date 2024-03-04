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
    //sbose34 for pipe corvel
    public class ProcessPipeCorvel : IProcessFile
    {

        readonly IdatabaseCommonLayer _DbLayer;
        readonly ILoggingProcess _Logger;

        public ProcessPipeCorvel(IdatabaseCommonLayer DbLayer, ILoggingProcess Logger)
        {
            _DbLayer = DbLayer;
            _Logger = Logger;
        }
        /// <summary>
        /// Process Corvel Pipe File Data To Object
        /// </summary>
        /// <returns></returns>
        /// //sbose34 added a parameter of Globals class object
        public bool ProcessData(char separator, Globals Globals)
        {

            BaseHelper objBasehelp = new BaseHelper(true, _DbLayer, _Logger, Globals);
            DataSet HL;
            try
            {
                try
                {
                    LoggingProcess.ProcessLogger(string.Format(Globalization.GetString("Claims.Scheduler.ImportTool.ReadFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), Globals.ReadFileFrom), (int)LoggingProcess.LogType.Information, Globals);

                }

                catch (Exception ex)
                {
                    LoggingProcess.ProcessLogger("Check error for file", (int)LoggingProcess.LogType.Information, Globals);
                    LoggingProcess.ProcessLogger(ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                    throw;
                }
                PipeFileReader reader = new PipeFileReader(Globals.FileName);
                HL = reader.ReadFile(separator, Globals, objBasehelp);
                if (Globals.AllowParallelProcessing)
                {
                    HL.Tables[0].AsEnumerable().AsParallel().ForAll(row =>
                    {
                        CreateJson(row, objBasehelp, Globals);
                    });
                }
                else
                {
                    foreach (DataRow objrow in HL.Tables[0].Rows)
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
        public void CreateJson(DataRow objrow, BaseHelper objBasehelp, Globals Globals)
        {
            CommonService Common = null;
            Common = new CommonService();
            object propertyvalue = null;
            string PrimaryKeyValue = "";
            IDictionary<string, dynamic> RowObj = new ExpandoObject();
            try
            {
                List<string> requiredfieldvalidation = new List<string>();

                Globals.RawConfig.ForEach(
                    config =>
                    {

                        if ((config.SourceFieldName.Split('.')[0] == Globals.Metadata.TableName) && (!string.IsNullOrEmpty(config.PropertyName)))
                        {
                            propertyvalue = Common.GetPropertyValue(Convert.ToString(objrow[config.SourceFieldName.Split('.')[1]]), config, requiredfieldvalidation,Globals);
                            config.Value = Convert.ToString(objrow[config.SourceFieldName.Split('.')[1]]);
                            //sbose34 changes for supplemntals
                            var condition = config.IsList != null;
                            var isListflag = condition;
                            if ((config.SourceFieldName.Split('.')[1]) == (Globals.Metadata.JoinColumn).Split('.')[1])
                            {
                                PrimaryKeyValue = config.Value;
                            }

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

                foreach (var child in Globals.Metadata.JoinTables.Split('|').Zip(Globals.Metadata.JoinColumn.Split('|')))
                {


                    AddChildProperty(RowObj as ExpandoObject, PrimaryKeyValue, propertyvalue, Globals);

                }
                var SourceObject = JsonConvert.DeserializeObject<List<MappingConfigField>>(JsonConvert.SerializeObject(Globals.RawConfig));
                RowObj.Add("Sourceobject", SourceObject);
                objBasehelp.InsertfileDataintoStaging(RowObj as ExpandoObject, requiredfieldvalidation, Globals, RowObj["Sourceobject"]);

            }
            catch (Exception e)
            {

                Common.AddProcessLog(Globals, "", RowObj, message: "Error occured while reading input file: " + e.Message, errorreported: "true");
                throw;
            }
        }
        //sbose34 added a parameter of Globals class object
        public static void AddChildProperty(ExpandoObject RowObj, string PrimaryKeyValue, object propertyvalue, Globals Globals)
        {
            CommonService Common = null;
            Common = new CommonService();
            List<IDictionary<string, dynamic>> childRecordList = new List<IDictionary<string, dynamic>>();
            IDictionary<string, dynamic> childRecord = new ExpandoObject();
            Tuple<string, string> parentProperty = new Tuple<string, string>(string.Empty, string.Empty);

            Globals.RawConfig.ForEach(
                    config =>
                    {
                        if ((!string.IsNullOrEmpty(config.PropertyName)) && (config.SourceFieldName.Split('.')[0] == Globals.Metadata.JoinTables))
                        {
                            if ((config.SourceFieldName.Split('.')[1]) == (Globals.Metadata.JoinColumn).Split('.')[1])
                            {
                                propertyvalue = PrimaryKeyValue;
                                childRecord.Add(config.PropertyName, propertyvalue);
                                parentProperty = new Tuple<string, string>(config.ParentProperty, config.IsList.ToString());
                            }
                            else
                            {
                                propertyvalue = CommonService.GetPropertyValueCorvel(config);
                                childRecord.Add(config.PropertyName, propertyvalue);
                                parentProperty = new Tuple<string, string>(config.ParentProperty, config.IsList.ToString());
                            }


                        }

                    });
            childRecordList.Add(childRecord);
            childRecord = new ExpandoObject();
            Common.AddChildProperty(RowObj, string.Empty, parentProperty.Item1, childRecordList, Convert.ToBoolean(parentProperty.Item2), null, Globals);

        }


    }
}