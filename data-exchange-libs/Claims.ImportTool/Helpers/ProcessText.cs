using ImportTools.Interfaces;
using ImportTools.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.IO;
using System.Linq;


namespace ImportTools.Helpers
{
    public class ProcessText : IProcessFile
    {
        readonly IdatabaseCommonLayer _DbLayer;
        readonly ILoggingProcess _Logger;
        public ProcessText(IdatabaseCommonLayer DbLayer, ILoggingProcess Logger)
        {
            _DbLayer = DbLayer;
            _Logger = Logger;
        }

        public bool ProcessData(char separator, Globals Globals)
        {
            //header and trailer logic
            BaseHelper objBasehelp = new BaseHelper(true, _DbLayer, _Logger, Globals);

            //variables declaration for reading file
            DataSet ds = new DataSet();
            DataTable DataTableHeader = new DataTable();
            DataTable DataTableTrailer = new DataTable();
            DataTable DataTableDetails = new DataTable();
            IDictionary<string, dynamic> HeaderObject = null;
            IDictionary<string, dynamic> TrailerObject = null;
            List<IDictionary<string, dynamic>> DetailsJson = new List<IDictionary<string, dynamic>>();
            CsvRow headerrow = new CsvRow();
            CsvRow trailerrow = new CsvRow();
            CsvRow detailsrow = new CsvRow();
            ImportToolDataModel importToolDataModel;
            CommonService Common = new CommonService();
            bool result = true, validheader = false, validtrailer = false;
            LoggingProcess loggingProcess = new LoggingProcess(_DbLayer);
            dynamic textdata = null;
            RmAApi rmAApi = new RmAApi();
            int Detailscount = 0;

            //Header Columns Creation
            if (Globals.HeaderRawConfig != null)
            {
                Globals.HeaderRawConfig.ForEach(Config =>
                {
                    DataTableHeader.Columns.Add(Config.SourceFieldName);
                });
            }
            if (Globals.TrailerRawConfig != null)
            {
                //Trailer Columns Creation
                Globals.TrailerRawConfig.ForEach(Config =>
                {
                    DataTableTrailer.Columns.Add(Config.SourceFieldName);
                });
            }

            //Details Column Creation
            Globals.RawConfig.ForEach(Config =>
            {
                DataTableDetails.Columns.Add(Config.SourceFieldName);
            });

            //Header Section
            if (Globals.HeaderRawConfig != null)
            {
                //Reading Header from import file
                headerrow.LineText = File.ReadLines(Globals.FileName).First();

                //Header Row adding Logic
                DataRow drH = DataTableHeader.NewRow();
                drH = RowData(Globals.HeaderRawConfig, headerrow, drH);
                headerrow.Clear();
                DataTableHeader.Rows.Add(drH);
                HeaderObject = RowObject(Globals.HeaderRawConfig, drH, Globals);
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
                drL = RowData(Globals.TrailerRawConfig, trailerrow, drL);
                trailerrow.Clear();
                DataTableTrailer.Rows.Add(drL);
                TrailerObject = RowObject(Globals.TrailerRawConfig, drL, Globals);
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
            }

            //Reading Details from import file

            textdata = ReadImportFile(Globals);

            foreach (var item in textdata)
            {
                DataRow drD = DataTableDetails.NewRow();
                detailsrow.LineText = item;
                drD = RowData(Globals.RawConfig, detailsrow, drD);
                DataTableDetails.Rows.Add(drD);
                detailsrow.Clear();
            }

            ds.Tables.Add(DataTableDetails);

            Detailscount = AddDetailsJson(Globals, DataTableDetails, ds, DetailsJson);
            ds.Clear();

            importToolDataModel = IsAdvancedHeaderTrailerAuthentication(HeaderObject, TrailerObject, DetailsJson, Globals, Detailscount);

            Globals.DetailsJson = DetailsJson;

            // if occures any required fields validation then result will false and FileAuthentication ruleengine will not call

            if (validheader && validtrailer)
            {
                //Rule Engine calling for File Aunthentication
                result = objBasehelp.CallruleEngineforFileAuthentication(importToolDataModel, Globals, _DbLayer);
            }
            else
            {
                result = false;
            }

            return result;
        }

        private static ImportToolDataModel IsAdvancedHeaderTrailerAuthentication(IDictionary<string, dynamic> HeaderObject, IDictionary<string, dynamic> TrailerObject, List<IDictionary<string, dynamic>> DetailsJson, Globals Globals, int detailscount)
        {
            ImportToolDataModel importToolDataModel = null;
            if (Globals.Metadata.AdvancedHeaderTrailerAuthentication == "true")
            {
                importToolDataModel = CreateJsonforRuleEngine(HeaderObject, TrailerObject, DetailsJson, Globals, detailscount);
            }
            else
            {
                importToolDataModel = CreateJsonforRuleEngine(HeaderObject, TrailerObject, null, Globals, detailscount);

            }
            Globals.ImportToolDataModel = importToolDataModel;
            return importToolDataModel;
        }

        //Json creation for HeaderTrailer Data
        private static ImportToolDataModel CreateJsonforRuleEngine(IDictionary<string, dynamic> HeaderObject, IDictionary<string, dynamic> TrailerObject, List<IDictionary<string, dynamic>> DetailsJson, Globals Globals, int detailscount)
        {
            RmAApi RmAApi = new RmAApi();
            ImportToolDataModel Json = new ImportToolDataModel
            {
                HeaderJson = HeaderObject,
                TrailerJson = TrailerObject,
                DetailsJson = DetailsJson,
                DetailsCount = detailscount,
                FileFormat = Globals.FileFormat,
                ImportType = Globals.ImportType,
                FieldsmappingPath = Globals.FieldMappingfile,
                TaskType = Globals.ImportTaskType
            };
            Json.Optionset = new Optionset
            {
                OptionsetId = Globals.OptionSetId,
                SelectedOptionset = Models.RmAApi.CreateOptionSet(Globals)
            };
            return Json;
        }
        //Creation of Header Trailer Row Data from import file
        private static DataRow RowData(List<MappingConfigField> RawConfig, CsvRow row, DataRow dr)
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

        //Creation of Header trailer ExpandoObject from Header-Trailer Data table
        private static IDictionary<string, dynamic> RowObject(List<MappingConfigField> RawConfig, DataRow row, Globals Globals)
        {
            CommonService Common = null;
            Common = new CommonService();
            object propertyvalue = null;
            IDictionary<string, dynamic> RowObj = new ExpandoObject();
            List<string> requiredfieldvalidation = new List<string>();
            
            try
            {
                RawConfig.ForEach(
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

                                       Common.AddChildProperty(RowObj as ExpandoObject, config.PropertyName, config.ParentProperty, propertyvalue, Convert.ToBoolean(config.IsList), config, Globals);

                                   }
                               }
                           });

                var SourceObject = JsonConvert.DeserializeObject<List<MappingConfigField>>(JsonConvert.SerializeObject(RawConfig));
                RowObj.Add("Sourceobject", SourceObject);
                RowObj.Add("RequiredFields", requiredfieldvalidation);

                return RowObj;
            }
            catch (Exception e)
            {
                Common.AddProcessLog(Globals, "", RowObj, message: "Error occured while reading input file: " + e.Message, errorreported: "true");
                throw;
            }
        }
        private static dynamic ReadImportFile(Globals Globals)
        {
            dynamic textdata = null;
            if ((Globals.HeaderRawConfig != null) && (Globals.TrailerRawConfig != null))
            {
                textdata = File.ReadLines(Globals.FileName).Skip(1).SkipLast(1).ToArray();
            }
            else if (Globals.HeaderRawConfig != null)
            {
                textdata = File.ReadLines(Globals.FileName).Skip(1).ToArray();
            }
            else if (Globals.TrailerRawConfig != null)
            {
                textdata = File.ReadLines(Globals.FileName).SkipLast(1).ToArray();
            }
            else
            {
                textdata = File.ReadLines(Globals.FileName).ToArray();
            }
            return textdata;
        }

        private static int AddDetailsJson(Globals Globals, DataTable DataTableDetails, DataSet ds, List<IDictionary<string, dynamic>> DetailsJson)
        {
            int detailscount = 0;
            if (Globals.AllowParallelProcessing)
            {
                DataTableDetails.AsEnumerable().AsParallel().ForAll(row =>
                {
                    detailscount++;
                    DetailsJson.Add(RowObject(Globals.RawConfig, row, Globals));
                });
            }
            else
            {
                foreach (DataRow objrow in ds.Tables[0].Rows)
                {
                    detailscount++;
                    DetailsJson.Add(RowObject(Globals.RawConfig, objrow, Globals));
                }
            }
            DataTableDetails.Clear();
            return detailscount;

        }
    }
}