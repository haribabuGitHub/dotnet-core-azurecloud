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
    //sbose34 for pipe
    public class ProcessPipeHL : IProcessFile
    {

        readonly IdatabaseCommonLayer _DbLayer;
        readonly ILoggingProcess _Logger;

        public ProcessPipeHL(IdatabaseCommonLayer DbLayer, ILoggingProcess Logger)
        {
            _DbLayer = DbLayer;
            _Logger = Logger;
        }
        /// <summary>
        /// Process Pipe File Data To Object
        /// </summary>
        /// <returns></returns>
        /// //sbose34 added a parameter of Globals class object
        public bool ProcessData(char separator, Globals Globals)
        {
            BaseHelper objBasehelp = new BaseHelper(true, _DbLayer, _Logger, Globals);
            DataTable DataTable = null;
            DataSet HL = new DataSet();
            try
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ReadFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);

                PipeFileReader reader1 = new PipeFileReader(Globals.FileName);
                HL = reader1.ReadFile(separator, Globals,objBasehelp);
                if (Globals.Metadata.JoinTables != null)
                {
                    PipeFileValidation(HL, Globals);
                    if (Globals.AllowParallelProcessing)
                    {
                        DataTable.AsEnumerable().AsParallel().ForAll(row =>
                        {
                            CreateJson(row, HL.Tables[1], objBasehelp, Globals);
                        });
                    }
                    else
                    {
                        foreach (DataRow objrow in HL.Tables[0].Rows)
                        {
                            CreateJson(objrow, HL.Tables[1], objBasehelp, Globals);
                        }
                    }
                }
                else
                {
                    if (Globals.AllowParallelProcessing)
                    {
                        DataTable.AsEnumerable().AsParallel().ForAll(row =>
                        {
                            IDictionary<string, dynamic> RowObj;
                            RowObj = BaseHelper.CreateInputObject(Globals.RawConfig, row, Globals);
                            objBasehelp.InsertfileDataintoStaging(RowObj as ExpandoObject, RowObj["RequiredFields"], Globals, RowObj["Sourceobject"]);
                        });
                    }
                    else
                    {
                        foreach (DataRow objrow in HL.Tables[0].Rows)
                        {
                            IDictionary<string, dynamic> RowObj;
                            RowObj = BaseHelper.CreateInputObject(Globals.RawConfig, objrow, Globals);
                            objBasehelp.InsertfileDataintoStaging(RowObj as ExpandoObject, RowObj["RequiredFields"], Globals, RowObj["Sourceobject"]);
                        }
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
        public void CreateJson(DataRow objrow, DataTable L, BaseHelper objBasehelp, Globals Globals)
        {
            CommonService Common = null;
            Common = new CommonService();
            object propertyvalue = null;
            string PrimaryKeyValue = "";
            bool containsChild = true;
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

                                Common.AddChildProperty(RowObj as ExpandoObject, config.PropertyName, config.ParentProperty, propertyvalue, isListflag, config, Globals);

                            }
                        }

                    });


                containsChild = AddChildProperty(RowObj as ExpandoObject, PrimaryKeyValue, propertyvalue, L, requiredfieldvalidation, Globals);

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
        public bool AddChildProperty(ExpandoObject RowObj, string PrimaryKeyValue, object propertyvalue, DataTable L, List<string> requiredfieldvalidation, Globals Globals)
        {
            CommonService Common = null;
            Common = new CommonService();
            List<IDictionary<string, dynamic>> childRecordList = new List<IDictionary<string, dynamic>>();
            IDictionary<string, dynamic> childRecord = new ExpandoObject();

            Tuple<string, string> parentProperty = null;

            DataView dv = new DataView(L);
            dv.RowFilter = string.Format("{0}='{1}'", (Globals.Metadata.JoinColumn).Split('.')[1], PrimaryKeyValue);

            DataRow[] rows = dv.ToTable().Select();


            foreach (DataRow childrow in rows)
            {
                Globals.RawConfig.ForEach(
                    config =>
                    {
                        if ((!string.IsNullOrEmpty(config.PropertyName)) && (config.SourceFieldName.Split('.')[0] == Globals.Metadata.JoinTables))
                        {
                            //sbose34 changes for supplemntals
                            var condition = config.IsList != null;
                            var isListflag = condition;
                            config.Value = Convert.ToString(childrow[config.SourceFieldName.Split('.')[1]]);
                            propertyvalue = Common.GetPropertyValue(Convert.ToString(childrow[config.SourceFieldName.Split('.')[1]]), config, requiredfieldvalidation);
                            //Network Service code issue fix//sbose34 added for RMA-94693
                            if (config.ParentProperty == "supplementals")
                            {
                                Common.AddChildProperty(RowObj, config.PropertyName, config.ParentProperty, propertyvalue, isListflag, config, Globals);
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

            if (dv.Count == 0)
            {
                return false;
            }

            if ((dv.Count > 0) && (PrimaryKeyValue == ""))
            {
                return false;
            }

            Common.AddChildProperty(RowObj, string.Empty, parentProperty.Item1, childRecordList, Convert.ToBoolean(parentProperty.Item2), null, Globals);

            return true;
        }
        //sbose34 added a parameter of Globals class object
        public void PipeFileValidation(DataSet HL, Globals Globals)
        {
            CommonService Common = null;
            Common = new CommonService();
            DataView InvalidLineitemsWithBlank = new DataView(HL.Tables[1]);

            InvalidLineitemsWithBlank.RowFilter = string.Format("{0}='{1}'", (Globals.Metadata.JoinColumn).Split('.')[1], null);

            DataRow[] InvalidLineitemrows = InvalidLineitemsWithBlank.ToTable().Select();

            if (InvalidLineitemrows.Any())
            {
                foreach (DataRow objrowL in InvalidLineitemrows)
                {
                    Common.AddProcessLog(Globals, "", objrowL, message: "Invalid " + Globals.Metadata.JoinColumn + "  is a required field", errorreported: "true");
                }
            }


            DataView InvalidHeaderitemsWithBlank = new DataView(HL.Tables[0]);

            InvalidHeaderitemsWithBlank.RowFilter = string.Format("{0}='{1}'", (Globals.Metadata.JoinColumn).Split('.')[1], null);

            DataRow[] InvalidHeaderitemrows = InvalidHeaderitemsWithBlank.ToTable().Select();

            if (InvalidHeaderitemrows.Any())
            {
                foreach (DataRow objrowL in InvalidHeaderitemrows)
                {
                    Common.AddProcessLog(Globals, "", objrowL, message: "Invalid "+ Globals.Metadata.TableName + "." + Globals.Metadata.Primarykey +" is a required field", errorreported: "true");
                }
            }
            HeaderLineItemsNotMapped(HL, Globals);
        }
        public void HeaderLineItemsNotMapped(DataSet HL, Globals Globals)
        {
            CommonService Common = null;
            Common = new CommonService();
            DataView AllHeaderItems = new DataView(HL.Tables[0]);

            DataView AllLineItems = new DataView(HL.Tables[1]);

            DataRow[] AllHeaderRows = AllHeaderItems.ToTable().Select();

            DataRow[] AllLineItemRows = AllLineItems.ToTable().Select();


            foreach (DataRow objrowH in AllHeaderRows)
            {
                if (Convert.ToString(objrowH[2]) != "")
                {
                    AllLineItems.RowFilter = string.Format("{0}='{1}'", (Globals.Metadata.JoinColumn).Split('.')[1], objrowH[2]);
                    DataRow[] InvalidHeaderitemrows1 = AllLineItems.ToTable().Select();

                    if (!InvalidHeaderitemrows1.Any())
                    {
                        Common.AddProcessLog(Globals, "", objrowH, message: "Invalid" + Globals.Metadata.TableName + "." + Globals.Metadata.Primarykey +" is not mapped to any Line Items", errorreported: "true");
                    }
                }
            }

            foreach (DataRow objrowL in AllLineItemRows)
            {
                if (Convert.ToString(objrowL[1]) != "")
                {
                    AllHeaderItems.RowFilter = string.Format("{0}='{1}'", (Globals.Metadata.JoinColumn).Split('.')[1], objrowL[1]);
                    DataRow[] InvalidLineitemrows1 = AllHeaderItems.ToTable().Select();

                    if (!InvalidLineitemrows1.Any())
                    {
                        Common.AddProcessLog(Globals, "", objrowL, message: "Invalid " + Globals.Metadata.JoinColumn +" is not mapped to any Header", errorreported: "true");
                    }
                }
            }
        }

    }
}
