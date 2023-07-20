using Claims.Common;
using ImportTools.Helpers;
using ImportTools.Interfaces;
using ImportTools.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;


namespace Claims.ImportTools.Helpers
{
    public class ProcessFileAuthentication
    {
        protected ProcessFileAuthentication() { }

        public static bool FileAuthentication(IdatabaseCommonLayer _DbLayer, ILoggingProcess _Logger, Globals Globals)
        {
            //header and trailer logic
            BaseHelper objBasehelp = new BaseHelper(true, _DbLayer, _Logger, Globals);

            //variables declaration for reading file
            DataTable DataTableHeader = new DataTable();
            DataTable DataTableTrailer = new DataTable();
            IDictionary<string, dynamic> HeaderObject = null;
            IDictionary<string, dynamic> TrailerObject;
            
            FileRow headerrow = new FileRow();
            FileRow trailerrow = new FileRow();
            
            ImportToolDataModel importToolDataModel;
            CommonService Common = new CommonService();
            bool validheader = false, validtrailer = false;
            bool sucess = true;
            LoggingProcess loggingProcess = new LoggingProcess(_DbLayer);
            RmAApi rmAApi = new RmAApi();
            
            //Header Columns Creation
            if (Globals.HeaderRawConfig != null)
            {
                BaseHelper.ColumnCreation(Globals.HeaderRawConfig, DataTableHeader);
            }
            if (Globals.TrailerRawConfig != null)
            {
                //Trailer Columns Creation
                BaseHelper.ColumnCreation(Globals.TrailerRawConfig, DataTableTrailer);
            }

            //Header Section
            if (Globals.HeaderRawConfig != null)
            {
                //Reading Header from import file
                headerrow.LineText = File.ReadLines(Globals.FileName).First();

                //Header Row adding Logic
                DataRow drH = DataTableHeader.NewRow();
                drH = CreateDataRow(Globals.HeaderRawConfig, headerrow, drH);
                headerrow.Clear();
                DataTableHeader.Rows.Add(drH);
                HeaderObject = BaseHelper.CreateInputObject(Globals.HeaderRawConfig, drH, Globals);
                if (HeaderObject["RequiredFields"].Count > 0)
                {
                    loggingProcess.LogErrorsinStaging(HeaderObject["RequiredFields"], Globals.ValidationErrors, HeaderObject, Globals, Globals.HeaderMetadata.Sourcekeyname, Convert.ToString(rmAApi.GetPropertyValue(HeaderObject, Globals.HeaderMetadata.Sourcekeyname)));
                    Common.ProcesslogforHeaderTrailer(Globals, Globals.HeaderMetadata.SourceFieldname, (rmAApi.GetPropertyValue(HeaderObject, Globals.HeaderMetadata.SourceFieldname).ToString()), Globals.HeaderMetadata.Sourcekeyname, (rmAApi.GetPropertyValue(HeaderObject, Globals.HeaderMetadata.Sourcekeyname).ToString()), "Invalid Header Record File. Please refer validation log file for more details.");
                }
                else
                {
                    validheader = true;
                }
                DataTableHeader.Clear();
            }
            //Trailer Section
            if (Globals.TrailerRawConfig != null)
            {
                //Reading trailer from import file
                trailerrow.LineText = File.ReadLines(Globals.FileName).Last();
                //Trailer Row adding Logic
                DataRow drL = DataTableTrailer.NewRow();
                drL = CreateDataRow(Globals.TrailerRawConfig, trailerrow, drL);
                trailerrow.Clear();
                DataTableTrailer.Rows.Add(drL);
                TrailerObject = BaseHelper.CreateInputObject(Globals.TrailerRawConfig, drL, Globals);
                if (TrailerObject["RequiredFields"].Count > 0)
                {
                    loggingProcess.LogErrorsinStaging(TrailerObject["RequiredFields"], Globals.ValidationErrors, TrailerObject, Globals, Globals.TrailerMetadata.Sourcekeyname, Convert.ToString(rmAApi.GetPropertyValue(TrailerObject, Globals.TrailerMetadata.Sourcekeyname)));
                    Common.ProcesslogforHeaderTrailer(Globals, Globals.TrailerMetadata.SourceFieldname, (rmAApi.GetPropertyValue(TrailerObject, Globals.TrailerMetadata.SourceFieldname).ToString()), Globals.TrailerMetadata.Sourcekeyname, (rmAApi.GetPropertyValue(TrailerObject, Globals.TrailerMetadata.Sourcekeyname).ToString()), "Invalid Trailer Record File. Please refer validation log file for more details.");
                }
                else
                {
                    validtrailer = true;
                }
                DataTableTrailer.Clear();

                importToolDataModel= IsAdvancedHeaderTrailerAuthentication(Globals, objBasehelp, HeaderObject, TrailerObject);
                
                
                // if occures any required fields validation then result will false and FileAuthentication ruleengine will not call
                if (validheader && validtrailer)
                {
                    //Rule Engine calling for File Aunthentication
                    sucess = objBasehelp.CallruleEngineforFileAuthentication(importToolDataModel, Globals, _DbLayer);
                }
                else
                {
                    sucess = false;
                }

                LogMessage(sucess, Globals);
            }
            Globals.ImportToolDataModel = null;
            return sucess;
        }

        public static DataRow CreateDataRow(List<MappingConfigField> RawConfig, FileRow row, DataRow dr)
        {
            int pos = 0;
            int rows = 0;
            string value = "";

            RawConfig.ForEach(
                config =>
                {
                    value = String.Empty;
                    int start = pos;
                    while (pos < Convert.ToInt32(config.Length) && row.LineText[pos] != Convert.ToInt32(config.Length))
                    {
                        pos++;
                        value = row.LineText.Substring(start, pos - start);
                    }
                    if (rows < row.Count)
                        row[rows] = value;
                    else
                        row.Add(value);
                    dr[rows] = value;
                    rows++;
                });
            return dr;
        }

        private static ImportToolDataModel CreateImportToolDataModelforRuleEngine(IDictionary<string, dynamic> HeaderObject, IDictionary<string, dynamic> TrailerObject, List<IDictionary<string, dynamic>> DetailsJson, Globals Globals, int detailscount)
        {
            RmAApi RmAApi = new RmAApi();
            ImportToolDataModel Json = new ImportToolDataModel
            {
                HeaderJson = HeaderObject,
                TrailerJson = TrailerObject,
                DetailsCount = detailscount,
                DetailsJson= DetailsJson,
                FileFormat = Globals.FileFormat,
                ImportType = Globals.ImportType,
                FieldsmappingPath = Globals.FieldMappingfile,
                TaskType = Globals.ImportTaskType
            };
            Json.Optionset = new Optionset
            {
                OptionsetId = Globals.OptionSetId,
                SelectedOptionset = RmAApi.CreateOptionSet(Globals)
            };
            return Json;
        }
        public static int GetDetailsCount(Globals Globals)
        {
            int Detailscount = 0;

            if ((Globals.HeaderRawConfig != null) && (Globals.TrailerRawConfig != null))
            {
                Detailscount = File.ReadLines(Globals.FileName).Skip(1).SkipLast(1).Count();
            }
            else if (Globals.HeaderRawConfig != null)
            {
                Detailscount = File.ReadLines(Globals.FileName).Skip(1).Count();
            }
            else if (Globals.TrailerRawConfig != null)
            {
                Detailscount = File.ReadLines(Globals.FileName).SkipLast(1).Count();
            }
            return Detailscount;
        }

        public static dynamic GetDetailsRecord(Globals Globals)
        {
            dynamic detailsrecord =null;
            
            if ((Globals.HeaderRawConfig != null) && (Globals.TrailerRawConfig != null))
            {
                detailsrecord = File.ReadLines(Globals.FileName).Skip(1).SkipLast(1);
            }
            else if (Globals.HeaderRawConfig != null)
            {
                detailsrecord = File.ReadLines(Globals.FileName).Skip(1);
            }
            else if (Globals.TrailerRawConfig != null)
            {
                detailsrecord = File.ReadLines(Globals.FileName).SkipLast(1);
                
            }
            return detailsrecord;
        }

        public static void LogMessage(bool sucess,Globals Globals)
        {
            if (sucess)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ProcessHeaderTrailerFileAuthenticationPassed", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
            }
            else
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ProcessHeaderTrailerFileAuthenticationFailed", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
            }
        }

        public static ImportToolDataModel IsAdvancedHeaderTrailerAuthentication(Globals Globals,BaseHelper objBasehelp,IDictionary<string,dynamic> HeaderObject, IDictionary<string, dynamic> TrailerObject)
        {
            dynamic textdata;
            int Detailscount = 0;
            FileRow detailsrow = new FileRow();
            ImportToolDataModel importToolDataModel;
            DataTable DataTableDetails = new DataTable();
            IDictionary<string, dynamic> DetailObject = null;
            List<IDictionary<string, dynamic>> DetailsJson = new List<IDictionary<string, dynamic>>();

            if (Globals.Metadata.AdvancedHeaderTrailerAuthentication != "true")
            {
                //Get Details count from import file
                Detailscount = GetDetailsCount(Globals);
                //Importtool data model creation for Rule Engine
                importToolDataModel = CreateImportToolDataModelforRuleEngine(HeaderObject, TrailerObject, null, Globals, Detailscount);
            }
            else
            {
                BaseHelper.ColumnCreation(Globals.RawConfig, DataTableDetails);
                //Get Details record from import file
                textdata = ProcessFileAuthentication.GetDetailsRecord(Globals);
                    foreach (var item in textdata)
                    {
                        Detailscount++;
                        DataRow drD = DataTableDetails.NewRow();
                        detailsrow.LineText = item;
                        drD = CreateDataRow(Globals.RawConfig, detailsrow, drD);
                        DetailObject = BaseHelper.CreateInputObject(Globals.RawConfig, drD, Globals);
                        DetailsJson.Add(DetailObject);
                    }
                
                //Importtool data model creation for Rule Engine
                importToolDataModel = CreateImportToolDataModelforRuleEngine(HeaderObject, TrailerObject, DetailsJson, Globals, Detailscount);
                Globals.DetailsJson = DetailsJson;
            }
            Globals.ImportToolDataModel = importToolDataModel;  
            Globals.Detailscount = Detailscount;

            DataTableDetails.Clear();
            return importToolDataModel;
        }
        

    }
}
