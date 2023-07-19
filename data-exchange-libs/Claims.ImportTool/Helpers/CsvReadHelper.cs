using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace ImportTools.Helpers
{

    ///// <summary>
    ///// Class to store one CSV row
    ///// </summary>
    public class CsvRow : List<string>
    {
        public string LineText { get; set; }
    }

    /// <summary>
    /// Class to read data from a CSV file
    /// </summary>
    public class CsvFileReader:StreamReader
    {
        public CsvFileReader(Stream stream)
            : base(stream)
        {
        }

        public CsvFileReader(string filename)
            : base(filename)
        {
        }

        /// <summary>
        /// Reads a row of data from a CSV file
        /// </summary>
        /// <param name = "row" ></ param >
        /// < returns ></ returns >
        public DataTable ReadFile(char separator)
        {
            try
            {
                DataTable dataTable = new DataTable();
                bool bAddHeader = true;
                

                while (!EndOfStream)
                {
                    CsvRow row = new CsvRow();
                    row.LineText = ReadLine();
                    if (String.IsNullOrEmpty(row.LineText))
                        return dataTable;

                    DataRow dr = dataTable.NewRow();
                    ReadData(dataTable,row,separator,dr,bAddHeader);
                    bAddHeader = false;
                    dataTable.Rows.Add(dr);
                }


                return dataTable;
            }
            finally
            {
                Close();
            }
        }

        public void ReadData(DataTable dataTable, CsvRow row, char separator, DataRow dr, bool bAddHeader)
        {

            int iindex = 0;
            int pos = 0;
            int rows = 0;
            while (pos < row.LineText.Length)
            {
                string value;
                if (row.LineText[pos] == '"')
                {
                    pos++;
                    int start = pos;
                    Readvalue(row, pos);
                    value = row.LineText.Substring(start, pos - start);
                    value = value.Replace("\"\"", "\"");
                }
                else
                {
                    int start = pos;
                    while (pos < row.LineText.Length && row.LineText[pos] != separator)
                        pos++;
                    value = row.LineText.Substring(start, pos - start);
                }

                AddColumn(dataTable,row,rows,value,bAddHeader,iindex);
                dr[rows] = value;
                rows++;

                while (pos < row.LineText.Length && row.LineText[pos] != separator)
                    pos++;
                if (pos < row.LineText.Length)
                    pos++;

            }
        }

        public static void AddColumn(DataTable dataTable, CsvRow row, int rows, string value, bool bAddHeader, int iindex)
        {
            if (rows < row.Count)
                row[rows] = value;
            else
                row.Add(value);

            if (bAddHeader)
            {
                dataTable.Columns.Add("Column_" + (iindex));
                
            }
        }
        public static void Readvalue(CsvRow row, int pos)
        {
            while (pos < row.LineText.Length)
            {
                if (row.LineText[pos] == '"')
                {
                    pos++;
                    if (pos >= row.LineText.Length || row.LineText[pos] != '"')
                    {
                        
                        break;
                    }
                }
                pos++;
            }
        }

    }
}

