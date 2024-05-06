using ImportTools.Interfaces;
using Claims.Common;
using ImportTools.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.IO;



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
            BaseHelper objBasehelp = new BaseHelper(true, _DbLayer, _Logger, Globals);
            LoggingProcess.ProcessLogger(string.Format(Globalization.GetString("Claims.Scheduler.ImportTool.ReadFile", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), Globals.ReadFileFrom), (int)LoggingProcess.LogType.Information, Globals);
            
            //variables declaration for reading file
            DataTable DataTable = new DataTable();
            DataRow dr = DataTable.NewRow();
            FileRow row = new FileRow();
            bool result = true;
            int i = 0;

            if (Globals.Metadata.AdvancedHeaderTrailerAuthentication == "true")
            {
                ExpandoObject rowobj;
                foreach (var item in Globals.DetailsJson)
                {
                    rowobj = (ExpandoObject)item;
                    objBasehelp.InsertfileDataintoStaging(rowobj, item["RequiredFields"], Globals, item["Sourceobject"]);
                    ((IDictionary<String, Object>)rowobj).Clear();
                }
                Globals.DetailsJson = null;
            }
            else
            {
                BaseHelper.ColumnCreation(Globals.RawConfig, DataTable,Globals);
                using (StreamReader reader = new StreamReader(Globals.FileName))
                {

                    while ((row.LineText = reader.ReadLine()) != null)
                    {
                        i++;
                        if ((Globals.HeaderRawConfig != null && i == 1) || !ReadImportFile(Globals, row, dr, i))
                        {
                            continue;
                        }
                        row.Clear();
                        DataTable.Rows.Add(dr);
                        IDictionary<string, dynamic> RowObj;
                        RowObj = BaseHelper.CreateInputObject(Globals.RawConfig, dr, Globals);
                        objBasehelp.InsertfileDataintoStaging(RowObj as ExpandoObject, RowObj["RequiredFields"], Globals, RowObj["Sourceobject"]);
                        DataTable.Rows.Clear();
                        if (i > Globals.Detailscount && Globals.Detailscount != -1)
                        {
                            break;
                        }
                    }

                    }
                
                DataTable.Clear();
            }
            return result;
        }

        public bool ReadImportFile(Globals Globals, FileRow row, DataRow dr, int RecordNumber)//Pranav
        {
            bool isRecordValid;
            int rowLength = BaseHelper.CalculateConfigLength(Globals);

            if (rowLength != 0 && row.LineText.Length == rowLength)
            {
                CreateDataRow(Globals, row, dr);
                isRecordValid = true;
            }
            else
            {
                _Logger.WriteLoginStaging("Record No: " + RecordNumber + " of the import file was not imported. Length of the input line " + row.LineText.Length + " does not match the length of the record setup.", Globals.ValidationErrors, "", Globals, "Record Number", RecordNumber.ToString());
                isRecordValid = false;
            }
            return isRecordValid;
        }

        public static void CreateDataRow(Globals Globals, FileRow row, DataRow dr)
        {
            int pos = 0;
            int rows = 0;
            string value = "";
            
            Globals.RawConfig.ForEach(
                        config =>
                        {
                            value = String.Empty;
                            int start = pos;
                            while (pos < Convert.ToInt32(config.Length))
                            {
                                pos++;
                                value = row.LineText.Substring(start, pos - start);
                            }
                            if (rows < row.Count)
                            {
                                row[rows] = value;
                            }
                            else
                            {
                                row.Add(value);
                            }
                            dr[rows] = value.Trim();
                            rows++;
                        });
        }
    }
}