using Claims.Common;
using ImportTools.Interfaces;
using ImportTools.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Dynamic;
using System.Linq;

namespace ImportTools.Helpers
{
    public class ProcessMdbCorvel : IProcessFile
    {
        readonly IdatabaseCommonLayer _DbLayer;
        readonly ILoggingProcess _Logger;
        public ProcessMdbCorvel(IdatabaseCommonLayer DbLayer, ILoggingProcess Logger)
        {
            _DbLayer = DbLayer;
            _Logger = Logger;
        }
        /// <summary>
        /// sbose34 changes for Process Mdb Corvel File Data To Object
        /// </summary>
        /// <returns></returns>
        /// //sbose34 added a parameter of Globals class object
        public bool ProcessData(char separator, Globals Globals)
        {
            string ConnectionString = string.Empty;

            BaseHelper objBasehelp = new BaseHelper(true, _DbLayer, _Logger, Globals);
            DataSet ds = null;
            try
            {
                LoggingProcess.ProcessLogger(string.Format(Globalization.GetString("Claims.Scheduler.ImportTool.ReadFileFrom", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), Globals.ReadFileFrom), (int)LoggingProcess.LogType.Information, Globals);
                ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Globals.FileName;
                using (OleDbConnection connection = new OleDbConnection(ConnectionString))
                {
                    ds = new DataSet();
                    string query = string.Format("SELECT * FROM {0} ", Globals.Metadata.TableName);
                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        using (OleDbDataAdapter adapter = new OleDbDataAdapter(command))
                        {
                            adapter.Fill(ds);
                        }
                    }
                }

                try
                {
                    if (Globals.AllowParallelProcessing)
                    {
                        ds.Tables[0].AsEnumerable().AsParallel().ForAll(objrow =>
                        {

                            CreateJson(objrow, objBasehelp, Globals);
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
                catch (Exception ex)
                {
                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                    throw;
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
            IDictionary<string, dynamic> RowObj = new ExpandoObject();
            try
            {
                List<string> requiredfieldvalidation = new List<string>();

                Globals.RawConfig.ForEach(
                    config =>
                    {

                        if ((config.SourceFieldName.Split('.')[0] == Globals.Metadata.TableName) && (!string.IsNullOrEmpty(config.PropertyName)))
                        {
                            propertyvalue = Common.GetPropertyValue(Convert.ToString(objrow[config.SourceFieldName.Split('.')[1]]), config, requiredfieldvalidation, Globals);
                            config.Value = Convert.ToString(objrow[config.SourceFieldName.Split('.')[1]]);
                            //sbose34 changes for supplemntals
                            var condition = config.IsList != null;
                            var isListflag = condition;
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
                    AddChildPropertyforCorvel(propertyvalue, RowObj, objrow, objBasehelp, requiredfieldvalidation, child, Globals);
                }
            }
            catch (Exception e)
            {
                Common.AddProcessLog(Globals, "", RowObj, message: "Error occured while reading input file: " + e.Message, errorreported: "true");
                throw;
            }
        }
        //sbose34 added a parameter of Globals class object
        public static void AddChildPropertyforCorvel(Object propertyvalue, IDictionary<string, dynamic> RowObj, DataRow objrow, BaseHelper objBasehelp, List<string> requiredfieldvalidation, (string First, string Second) child, Globals Globals)
        {
            CommonService Common = null;
            Common = new CommonService();
            List<IDictionary<string, dynamic>> childRecordList = new List<IDictionary<string, dynamic>>();
            IDictionary<string, dynamic> childRecord = new ExpandoObject();
            Tuple<string, string> parentProperty = new Tuple<string, string>(string.Empty, string.Empty);
            Globals.RawConfig.ForEach(
                config =>
                {

                    if (!string.IsNullOrEmpty(config.PropertyName) && (config.SourceFieldName.Split('.')[0] == child.First))
                    {

                        if ((config.SourceFieldName.Split('.')[1]) == (Globals.Metadata.JoinColumn).Split('.')[1])
                        {
                            propertyvalue = objrow[Globals.Metadata.Primarykey];
                        }
                        else
                        {
                            propertyvalue = CommonService.GetPropertyValueCorvel(config);
                        }

                        childRecord.Add(config.PropertyName, propertyvalue);
                        parentProperty = new Tuple<string, string>(config.ParentProperty, config.IsList.ToString());
                    }

                });

            childRecordList.Add(childRecord);
            childRecord = new ExpandoObject();
            Common.AddChildProperty(RowObj as ExpandoObject, string.Empty, parentProperty.Item1, childRecordList, Convert.ToBoolean(parentProperty.Item2), null, Globals);
            var SourceObject = JsonConvert.DeserializeObject<List<MappingConfigField>>(JsonConvert.SerializeObject(Globals.RawConfig));
            RowObj.Add("Sourceobject", SourceObject);
            objBasehelp.InsertfileDataintoStaging(RowObj as ExpandoObject, requiredfieldvalidation, Globals, RowObj["Sourceobject"]);

        }
    }

}
