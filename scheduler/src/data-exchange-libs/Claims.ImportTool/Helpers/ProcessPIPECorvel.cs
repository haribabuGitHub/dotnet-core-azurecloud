using ImportTools.Interfaces;
using ImportTools.Models;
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

      readonly  IdatabaseCommonLayer _DbLayer;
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
        public void ProcessData(char separator)
        {

            BaseHelper objBasehelp = new BaseHelper(true, _DbLayer, _Logger);
            DataTable DataTable = null;
            DataSet HL;
            try
            {
                LoggingProcess.ProcessLogger("Reading  file. ", (int)LoggingProcess.LogType.Information);
                PipeFileReader reader = new PipeFileReader(Globals.FileName);
                HL = reader.PipeReadFile(separator);
                if (Globals.ImportToolsOptionset.MainTab.AllowParallelProcessing)
                {
                    DataTable.AsEnumerable().AsParallel().ForAll(row =>
                    {
                        CreateJson(row, objBasehelp);
                    });
                }
                else
                {
                    foreach (DataRow objrow in HL.Tables[0].Rows)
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

        public void CreateJson(DataRow objrow, BaseHelper objBasehelp)
        {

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
                            propertyvalue = Common.GetPropertyValue(Convert.ToString(objrow[config.SourceFieldName.Split('.')[1]]), config, requiredfieldvalidation);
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

                                Common.AddChildProperty(RowObj as ExpandoObject, config.PropertyName, config.ParentProperty, propertyvalue, isListflag, config);

                            }
                        }

                    });

                foreach (var child in Globals.Metadata.JoinTables.Split('|').Zip(Globals.Metadata.JoinColumn.Split('|')))
                {


                    AddChildProperty(RowObj as ExpandoObject, PrimaryKeyValue, propertyvalue);

                }

                objBasehelp.InsertfileDataintoStaging(RowObj as ExpandoObject, requiredfieldvalidation);

            }
            catch (Exception e)
            {

                Common.AddProcessLog("", RowObj, message: "Error occured while reading input file: " + e.Message, errorreported: "true");
                throw;
            }
        }

        public void AddChildProperty(ExpandoObject RowObj, string PrimaryKeyValue, object propertyvalue)
        {
            List<IDictionary<string, dynamic>> childRecordList = new List<IDictionary<string, dynamic>>();
            IDictionary<string, dynamic> childRecord = new ExpandoObject();
            Tuple<string, string> parentProperty = null;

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
                                propertyvalue = Common.GetPropertyValueCorvel(config);
                                childRecord.Add(config.PropertyName, propertyvalue);
                                parentProperty = new Tuple<string, string>(config.ParentProperty, config.IsList.ToString());
                            }


                        }

                    });
            childRecordList.Add(childRecord);
            childRecord = new ExpandoObject();
            Common.AddChildProperty(RowObj, string.Empty, parentProperty.Item1, childRecordList, Convert.ToBoolean(parentProperty.Item2), null);

        }


    }
}