using ImportTools.Models;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Xml;

namespace ImportTools.Helpers
{
    //sbose34 for XML File

    ///// <summary>
    ///// Class to store one row
    ///// </summary>
    public class XmlRow : List<string>
    {
        public string LineText { get; set; }
    }

    /// <summary>
    /// Class to read data from a XML file
    /// </summary>
    public class XmlFileReader : StreamReader
    {
        public XmlFileReader(Stream stream)
            : base(stream)
        {
        }

        public XmlFileReader(string filename)
            : base(filename)
        {
        }
        /// <summary>
        /// Reads a row of data from a Xml file
        /// </summary>
        /// <param name = "row" ></ param >
        /// < returns ></ returns >
        /// //sbose34 added a parameter of Globals class object
        public DataSet XmlReadFile(char separator, Globals Globals)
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


                XmlDocument doc = new XmlDocument();
                doc.Load(Globals.FileName);
                XmlNodeList items = doc.SelectNodes(Globals.Metadata.XPath);

                foreach (XmlNode item in items)
                {
                    CsvRow row = new CsvRow();
                    DataRow dr = DataTable.NewRow();
                    int rows = 0;
                    string value = "";

                    Globals.RawConfig.ForEach(
                    config =>
                    {
                        value = (item[config.SourceFieldName].InnerText);
                        row.Add(value);

                        dr[rows] = value;
                        rows++;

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

    }
}
