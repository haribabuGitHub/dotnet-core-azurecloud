using ImportTools.Models;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace ImportTools.Helpers
{
    //sbose34 for pipe

    ///// <summary>
    ///// Class to store one row
    ///// </summary>
    public class PipeRow : List<string>
    {
        public string LineText { get; set; }
    }

    /// <summary>
    /// Class to read data from a Pipe file
    /// </summary>
    public class PipeFileReader : StreamReader
    {
        public PipeFileReader(Stream stream)
            : base(stream)
        {
        }

        public PipeFileReader(string filename)
            : base(filename)
        {
        }

        public void ReadHeaderLineitems(DataTable DataTableH, DataTable DataTableL, char separator)
        {
            CsvRow row = new CsvRow();
            row.LineText = ReadLine();
            int pos = 0;
            int rows = 0;
            int H = 0;
            int L = 0;
            DataRow drH = DataTableH.NewRow();
            DataRow drL = DataTableL.NewRow();
            while (pos < row.LineText.Length)
            {
                string value;
                int start = pos;
                while (pos < row.LineText.Length && row.LineText[pos] != separator)
                    pos++;
                value = row.LineText.Substring(start, pos - start);
                if (pos == 1)
                {
                    switch (value)
                    {
                        case "H":
                            H++;
                            pos++;
                            continue;
                        case "L":
                            L++;
                            pos++;
                            continue;
                    }
                }
                AddValue(rows, value, H, L, drH, drL, row);

                rows++;

                if (pos < row.LineText.Length)
                    pos++;
                if ((pos == row.LineText.Length) && (row.LineText[pos - 1] == separator))
                {
                    PopulateLastItems(H, L, row, rows, value, drH, drL);
                }
            }

            AddRow(H, L, DataTableH, DataTableL, drH, drL);
        }

        public static void AddValue(int rows, string value, int H, int L, DataRow drH, DataRow drL, CsvRow row)
        {
            if (rows < row.Count)
            {
                row[rows] = value;
            }
            else
            {
                row.Add(value);
            }

            if (H == 1)
            {
                drH[rows] = value;
            }
            else if (L == 1)
            {
                drL[rows] = value;
            }

        }
        public static void PopulateLastItems(int H, int L, CsvRow row, int rows, string value, DataRow drH, DataRow drL)
        {
            value = "";
            if (rows < row.Count)
                row[rows] = value;
            else
                row.Add(value);

            if (H == 1)
            {
                drH[rows] = value;
            }
            else if (L == 1)
            {
                drL[rows] = value;
            }

        }

        public static void AddRow(int H, int L, DataTable DataTableH, DataTable DataTableL, DataRow drH, DataRow drL)
        {
            if (H == 1)
            {
                DataTableH.Rows.Add(drH);
            }

            else if (L == 1)
            {
                DataTableL.Rows.Add(drL);

            }

        }

        /// <summary>
        /// Reads a row of data from a Pipe file
        /// </summary>
        /// <param name = "row" ></ param >
        /// < returns ></ returns >
        ///  //sbose34 added a paramter Globals class 
        public DataSet PipeReadFile(char separator, Globals Globals)
        {
            try
            {

                DataSet HL = new DataSet();
                DataTable DataTableH = new DataTable();
                DataTable DataTableL = new DataTable();
                int iindex = 0;
                int i = 0;
                string Lineitem = "";

                Globals.RawConfig.ForEach(
                           config =>
                           {
                               if (config.SourceFieldName.Split('.')[0] == Globals.Metadata.TableName)
                               {

                                   DataTableH.Columns.Add(config.SourceFieldName.Split('.')[1]);

                               }
                               else if (config.SourceFieldName.Split('.')[0] == Globals.Metadata.JoinTables)
                               {
                                   if (i == 0)
                                   {
                                       DataTableL.Columns.Add(config.SourceFieldName.Split('.')[1]);
                                       Lineitem = DataTableL.Columns[i].ColumnName.ToString();
                                       i++;
                                   }

                                   if (Lineitem != (config.SourceFieldName.Split('.')[1]))
                                   {
                                       DataTableL.Columns.Add(config.SourceFieldName.Split('.')[1]);
                                       Lineitem = DataTableL.Columns[i].ColumnName.ToString();
                                       i++;

                                   }

                               }

                               iindex++;
                           });


                while (!EndOfStream)
                {
                    ReadHeaderLineitems(DataTableH, DataTableL, separator);
                }
                HL.Tables.Add(DataTableH);
                HL.Tables.Add(DataTableL);

                return HL;
            }

            finally
            {
                Close();
            }
        }

    }
}
