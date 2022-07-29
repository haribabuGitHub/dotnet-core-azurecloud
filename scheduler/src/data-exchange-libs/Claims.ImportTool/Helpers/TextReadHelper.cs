using ImportTools.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace ImportTools.Helpers
{
    //sbose34 for Text File

    ///// <summary>
    ///// Class to store one row
    ///// </summary>
    public class TextRow : List<string>
    {
        public string LineText { get; set; }
    }

    /// <summary>
    /// Class to read data from a Text file
    /// </summary>
    public class TextFileReader : StreamReader
    {
        public TextFileReader(Stream stream)
            : base(stream)
        {
        }

        public TextFileReader(string filename)
            : base(filename)
        {
        }
        /// <summary>
        /// Reads a row of data from a Text file
        /// </summary>
        /// <param name = "row" ></ param >
        /// < returns ></ returns >
        /// //sbose34 added a parameter of Globals class object
        public DataSet TextReadFile(char separator,Globals Globals)
        {
            try
            {

                DataSet ds = new DataSet();
                DataTable DataTable = new DataTable();
                int iindex = 0;
                Globals.RawConfig.ForEach(
                           config =>
                           {
                               DataTable.Columns.Add(config.SourceFieldName);
                               iindex++;
                           });
                while (!EndOfStream)
                {
                    CsvRow row = new CsvRow();
                    row.LineText = ReadLine();
                    int pos = 0;
                    int rows = 0;
                    string value = "";
                    DataRow dr = DataTable.NewRow();

                    Globals.RawConfig.ForEach(
                          config =>
                          {
                              int start = pos;
                              value = AddValue(pos, start, row, Convert.ToInt32(config.Length), value);
                              pos = Convert.ToInt32(config.Length) + 1;
                              //sbose34 modified for MMSEA
                              if ((pos < row.LineText.Length) || (value != ""))
                              {
                                  AddRow(rows, row, dr, value);
                                  rows++;
                                  pos--;

                              }

                          });

                    DataTable.Rows.Add(dr);


                }
                ds.Tables.Add(DataTable);

                return ds;

            }

            finally
            {
                Close();
            }
        }
        public string AddValue(int pos, int start, CsvRow row, int fixedlength, string value)
        {
            //sbose34 modified for MMSEA
            value = String.Empty;
            if (pos < row.LineText.Length)
            {
                while (pos < fixedlength && row.LineText[pos] != fixedlength)
                {
                    pos++;
                    value = row.LineText.Substring(start, pos - start);
                }
                return value;
            }
            else
            {
                return value;
            }


        }
        public void AddRow(int rows, CsvRow row, DataRow dr, string value)
        {
            if (rows < row.Count)
                row[rows] = value;
            else
                row.Add(value);
            dr[rows] = value;
        }

    }
}
