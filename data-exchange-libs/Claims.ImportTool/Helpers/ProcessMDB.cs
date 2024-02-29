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
    public class ProcessMdb : IProcessFile
    {
        readonly IdatabaseCommonLayer _DbLayer;
        readonly ILoggingProcess _Logger;

        public ProcessMdb(IdatabaseCommonLayer DbLayer, ILoggingProcess Logger)
        {
            _DbLayer = DbLayer;
            _Logger = Logger;
        }
        /// <summary>
        /// Process Mdb File Data To Object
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
                LoggingProcess.ProcessLogger(string.Format(Globalization.GetString("Claims.Scheduler.ImportTool.ReadFileFrom", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()),Globals.ReadFileFrom), (int)LoggingProcess.LogType.Information, Globals);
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

                            CreateJson(objrow, ConnectionString, objBasehelp, Globals);
                        });
                    }
                    else
                    {
                        foreach (DataRow objrow in ds.Tables[0].Rows)
                        {
                            CreateJson(objrow, ConnectionString, objBasehelp, Globals);
                        }
                    }

                    FileValidation(ConnectionString, Globals);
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
        public static void FileValidation(string ConnectionString, Globals Globals)
        {
            CommonService Common = null;
            Common = new CommonService();
            DataSet childds1 = null;
            DataSet childds2 = null;
            DataSet childds3 = null;
            DataSet childds4 = null;
            string queryInvalidHeaderNotMapped = null;
            string queryInvalidHeaderWithBlank = null;
            string queryInvalidLineItemWithBlank = null;
            string queryInvalidLineItemNotMapped = null;
            IDictionary<string, dynamic> RowObj = new ExpandoObject();
            try
            {
                using (OleDbConnection connection = new OleDbConnection(ConnectionString))
                {
                    childds1 = new DataSet();
                    childds2 = new DataSet();
                    childds3 = new DataSet();
                    childds4 = new DataSet();
                    queryInvalidHeaderWithBlank = string.Format("SELECT * FROM {0} WHERE {1} IS NULL", (Globals.Metadata.TableName), (Globals.Metadata.JoinColumn).Split('.')[1]);
                    queryInvalidLineItemWithBlank = string.Format("SELECT * FROM {0} WHERE {1} IS NULL", (Globals.Metadata.JoinTables), (Globals.Metadata.JoinColumn).Split('.')[1]);
                    queryInvalidHeaderNotMapped = string.Format("SELECT {1} FROM {0} WHERE {1} NOT IN (SELECT {1} FROM {2} WHERE {1} IS NOT NULL) AND {1} IS NOT NULL", (Globals.Metadata.TableName), ((Globals.Metadata.JoinColumn).Split('.')[1]), (Globals.Metadata.JoinTables));
                    queryInvalidLineItemNotMapped = string.Format("SELECT {1} FROM {0} WHERE {1} NOT IN (SELECT {1} FROM {2} WHERE {1} IS NOT NULL) AND {1} IS NOT NULL", (Globals.Metadata.JoinTables), ((Globals.Metadata.JoinColumn).Split('.')[1]), (Globals.Metadata.TableName));


                    using (OleDbCommand command = new OleDbCommand(queryInvalidHeaderWithBlank, connection))
                    {
                        using (OleDbDataAdapter adapter = new OleDbDataAdapter(command))
                        {
                            adapter.Fill(childds1);
                        }
                    }

                    using (OleDbCommand command = new OleDbCommand(queryInvalidLineItemWithBlank, connection))
                    {
                        using (OleDbDataAdapter adapter = new OleDbDataAdapter(command))
                        {
                            adapter.Fill(childds2);
                        }
                    }

                    if (childds1.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow objrow in childds1.Tables[0].Rows)
                            Common.AddProcessLog(Globals, "", objrow, message: "Invalid "+ Globals.Metadata.TableName +"."+Globals.Metadata.Primarykey + " is a required field", errorreported: "true");
                    }

                    if (childds2.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow objrow in childds2.Tables[0].Rows)
                            Common.AddProcessLog(Globals, "", objrow, message: "Invalid " + Globals.Metadata.JoinColumn +" number is a required field", errorreported: "true");
                    }




                    using (OleDbCommand command = new OleDbCommand(queryInvalidHeaderNotMapped, connection))
                    {
                        using (OleDbDataAdapter adapter = new OleDbDataAdapter(command))
                        {
                            adapter.Fill(childds3);
                        }
                    }

                    if (childds3.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow objrow in childds3.Tables[0].Rows)
                            Common.AddProcessLog(Globals, "", objrow, message: "Invalid "+ Globals.Metadata.TableName +"."+ Globals.Metadata.Primarykey + " is not mapped to any Line Item" + " " + (Globals.Metadata.JoinColumn).Split('.')[1], errorreported: "true");
                    }

                    using (OleDbCommand command = new OleDbCommand(queryInvalidLineItemNotMapped, connection))
                    {
                        using (OleDbDataAdapter adapter = new OleDbDataAdapter(command))
                        {
                            adapter.Fill(childds4);
                        }
                    }

                    if (childds4.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow objrow in childds4.Tables[0].Rows)
                            Common.AddProcessLog(Globals, "", objrow, message: "Invalid " + Globals.Metadata.JoinColumn +" is not mapped to any Header" + " " + (Globals.Metadata.JoinColumn).Split('.')[1], errorreported: "true");
                    }


                }
            }
            catch (Exception e)
            {
                Common.AddProcessLog(Globals, "", RowObj, message: "Error occured while executing method FileValidation: " + e.Message, errorreported: "true");
                throw;
            }

        }
        //sbose34 added a parameter of Globals class object
        public void CreateJson(DataRow objrow, string ConnectionString, BaseHelper objBasehelp, Globals Globals)
        {
            CommonService Common = null;
            Common = new CommonService();
            object propertyvalue = null;
            bool containsChild = true;
            IDictionary<string, dynamic> RowObj = new ExpandoObject();
            try
            {
                List<string> requiredfieldvalidation = new List<string>();

                Globals.RawConfig.ForEach(
                    config =>
                    {

                        if (config.SourceFieldName.Split('.')[0] == Globals.Metadata.TableName && !string.IsNullOrEmpty(config.PropertyName))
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

                containsChild = AddChild(objrow, ConnectionString, objBasehelp, RowObj, propertyvalue, requiredfieldvalidation, Globals);
                if (containsChild)
                {
                    var SourceObject = JsonConvert.DeserializeObject<List<MappingConfigField>>(JsonConvert.SerializeObject(Globals.RawConfig));
                    RowObj.Add("Sourceobject", SourceObject);
                    objBasehelp.InsertfileDataintoStaging(RowObj as ExpandoObject, requiredfieldvalidation, Globals, RowObj["Sourceobject"]);
                }

            }
            catch (Exception e)
            {
                Common.AddProcessLog(Globals, "", RowObj, message: "Error occured while reading input file: " + e.Message, errorreported: "true");
                throw;
            }
        }
        //sbose34 added a parameter of Globals class object
        public bool AddChild(DataRow objrow, string ConnectionString, BaseHelper objBasehelp, IDictionary<string, dynamic> RowObj, object propertyvalue, List<string> requiredfieldvalidation, Globals Globals)
        {
            CommonService Common = null;
            Common = new CommonService();
            foreach (var (First, Second) in Globals.Metadata.JoinTables.Split('|').Zip(Globals.Metadata.JoinColumn.Split('|')))
            {
                List<IDictionary<string, dynamic>> childRecordList = new List<IDictionary<string, dynamic>>();
                IDictionary<string, dynamic> childRecord = new ExpandoObject();
                DataSet childds = null;
                string query = null;
                using (OleDbConnection connection = new OleDbConnection(ConnectionString))
                {
                    childds = new DataSet();
                    System.Type type = objrow[Globals.Metadata.Primarykey].GetType();

                    query = GetQuery(type, query, First, Second, objrow, Globals);

                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        using (OleDbDataAdapter adapter = new OleDbDataAdapter(command))
                        {
                            adapter.Fill(childds);
                        }

                    }
                }


                if (childds.Tables[0].Rows.Count > 0)
                {
                    Tuple<string, string> parentProperty = null;

                    foreach (DataRow childrow in childds.Tables[0].Rows)
                    {
                        Globals.RawConfig.ForEach(
                            config =>
                            {
                                //sbose34 changes for supplemntals
                                var condition = config.IsList != null;
                                var isListflag = condition;
                                if (!string.IsNullOrEmpty(config.PropertyName) && (config.SourceFieldName.Split('.')[0] == First))
                                {
                                    config.Value = Convert.ToString(childrow[config.SourceFieldName.Split('.')[1]]);
                                    propertyvalue = Common.GetPropertyValue(Convert.ToString(childrow[config.SourceFieldName.Split('.')[1]]), config, requiredfieldvalidation, Globals);
                                    //Network Service code issue fix//sbose34 added for RMA-94693
                                    if (config.ParentProperty == "supplementals")
                                    {
                                        Common.AddChildProperty(RowObj as ExpandoObject, config.PropertyName, config.ParentProperty, propertyvalue, isListflag, config, Globals);
                                    }
                                    else
                                    {
                                        childRecord.Add(config.PropertyName, propertyvalue);
                                        parentProperty = new Tuple<string, string>(config.ParentProperty, config.IsList.ToString());
                                    }

                                }
                            });

                        childRecordList.Add(childRecord);
                        childRecord = new ExpandoObject();
                    }

                    Common.AddChildProperty(RowObj as ExpandoObject, string.Empty, parentProperty.Item1, childRecordList, Convert.ToBoolean(parentProperty.Item2), null, Globals);


                }
                if (childds.Tables[0].Rows.Count == 0)
                {
                    return false;
                }
            }
            return true;
        }
        //sbose34 added for RMA-94693

        public static string GetQuery(System.Type type, string query, string First, string Second, DataRow objrow, Globals Globals)
        {

            if (type == typeof(string) || (type == typeof(System.DBNull)))
            {
                query = string.Format("SELECT * FROM {0} where {1}='{2}' ", First, Second, objrow[Globals.Metadata.Primarykey]);
            }
            else
            {
                query = string.Format("SELECT * FROM {0} where {1}={2} ", First, Second, objrow[Globals.Metadata.Primarykey]);
            }

            return query;

        }
    }
}
