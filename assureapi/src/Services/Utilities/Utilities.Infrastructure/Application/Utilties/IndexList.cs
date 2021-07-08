namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;

    /// <summary>
    /// Purpose :   Index List.
    /// </summary>
    public class IndexList
    {
        /// <summary>
        /// Connection String variable.
        /// </summary>
        private readonly string connString;
        private readonly int clientId = 0;

        /// <summary>
        /// Initializes a new instance of the <see cref="IndexList"/> class.
        /// Default Constructor with Connection String.
        /// </summary>
        /// <param name="connectionString">Input Connection String parameter</param>
        public IndexList(string connectionString, int clientId)
        {
            this.connString = connectionString;
            this.clientId = clientId;
        }

        /// <summary>
        /// Get the data for the holidays list.
        /// </summary>
        /// <param name="objXmlDocument">Input xml document with data and structure.</param>
        /// <returns>xml structure and data</returns>
        public XmlDocument GetIndexList(XmlDocument objXmlDocument)
        {
            try
            {
                XmlNode objNode = objXmlDocument.SelectSingleNode("//SysTableName");
                string tableName = objNode.InnerText;
                DataSet objDataIndex = this.GetIndexes(tableName);

                objNode = objXmlDocument.SelectSingleNode("//IndexList");
                if (objDataIndex.Tables.Count > 0)
                {
                    foreach (DataRow objRow in objDataIndex.Tables[0].Rows)
                    {
                        XmlElement objListRow = objXmlDocument.CreateElement("listrow");
                        objNode.AppendChild(objListRow);  // Listrow created

                        // Add rowid name
                        XmlElement objColumn = objXmlDocument.CreateElement("RowId");
                        objColumn.InnerText = objRow["INDEX_NAME"].ToString();
                        objListRow.AppendChild(objColumn);

                        // Add index name
                        objColumn = objXmlDocument.CreateElement("IndexName");
                        objColumn.InnerText = objRow["INDEX_NAME"].ToString();
                        objListRow.AppendChild(objColumn);

                        // Add field list
                        objColumn = objXmlDocument.CreateElement("IndexField");
                        objColumn.InnerText = objRow["INDEX_KEYS"].ToString();
                        objListRow.AppendChild(objColumn);

                        // Add Unique
                        objColumn = objXmlDocument.CreateElement("Unique");
                        if (objRow["INDEX_DESCRIPTION"].ToString().ToUpper().IndexOf("UNIQUE") >= 0)
                        {
                            objColumn.InnerText = "True";
                        }
                        else
                        {
                            objColumn.InnerText = "False";
                        }

                        objListRow.AppendChild(objColumn);

                    }
                }

                return objXmlDocument;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("IndexList.GetIndexList.Err", this.clientId), objException);
            }
        }

        /// <summary>
        /// Get the data for the holidays list
        /// </summary>
        /// <param name="objXmlDocument">Input xml document with data and structure</param>
        /// <returns>xml structure and data</returns>
        public XmlDocument CreateIndex(XmlDocument objXmlDocument)
        {
            DbConnection objCon;
            try
            {
                XmlNode objNode = objXmlDocument.SelectSingleNode("//control[@name='SysTableName']");
                string tableName = objNode.InnerText;

                objNode = objXmlDocument.SelectSingleNode("//control[@name='IndexName']");
                string indexName = objNode.InnerText;
                if (indexName.Length > 18)
                {
                    indexName = indexName.Substring(0, 18);
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='SelectedFieldList']");
                string indexFields = objNode.InnerText;

                using (objCon = DbFactory.GetDbConnection(this.connString))
                {
                    objCon.Open();
                    objCon.ExecuteNonQuery("CREATE INDEX " + indexName + " ON " + tableName + " (" + indexFields + ")");
                }

                return objXmlDocument;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("IndexList.CreateIndex.Err", this.clientId), objException);
            }
        }

        /// <summary>
        /// Get the data for the holidays list.
        /// </summary>
        /// <param name="objXmlDocument">Input xml document with data and structure</param>
        /// <returns>xml structure and data</returns>
        public XmlDocument GetAddIndex(XmlDocument objXmlDocument)
        {
            try
            {
                XmlNode objNode = objXmlDocument.SelectSingleNode("//control[@name='SysTableName']");
                string tableName = objNode.InnerText;
                DbConnection objConn = null;
                objNode = objXmlDocument.SelectSingleNode("//control[@name='AvlFieldsList']");
                string sqlCommand = string.Empty;
                Dictionary<string, string> dictParams = new Dictionary<string, string>();
                using (objConn = DbFactory.GetDbConnection(this.connString))
                {
                    objConn.Open();
                    switch (objConn.DatabaseType)
                    {
                        case eDatabaseType.DBMS_IS_SQLSRVR:
                            sqlCommand = string.Format("SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME  ={0}", "~tableName~");
                            break;
                        case eDatabaseType.DBMS_IS_ORACLE:
                            sqlCommand = string.Format("SELECT COLUMN_NAME FROM ALL_TAB_COLUMNS WHERE TABLE_NAME ={0}", "~tableName~");
                            break;
                    }

                    dictParams.Add("tableName", tableName);
                    using DataSet objDataIndexName = DbFactory.ExecuteDataSet(this.connString, sqlCommand, dictParams, this.clientId);
                    foreach (DataRow objRow in objDataIndexName.Tables[0].Rows)
                    {
                        XmlElement objElement = objXmlDocument.CreateElement("option");
                        objElement.SetAttribute("value", objRow["COLUMN_NAME"].ToString());
                        objElement.SetAttribute("label", objRow["COLUMN_NAME"].ToString());
                        objElement.InnerText = objRow["COLUMN_NAME"].ToString();
                        objNode.AppendChild(objElement);
                    }
                }

                return objXmlDocument;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("IndexList.CreateIndex.Err", this.clientId), objException);
            }
        }

        private DataSet GetIndexes(string tableName)
        {
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            string sqlCommand = string.Empty;
            try
            {
                using (DbConnection objConn = DbFactory.GetDbConnection(this.connString))
                {
                    objConn.Open();
                    switch (objConn.DatabaseType)
                    {
                        case eDatabaseType.DBMS_IS_SQLSRVR:
                            sqlCommand = "SP_HELPINDEX ~tableName~";
                            dictParams.Add("tableName", tableName);
                            return DbFactory.ExecuteDataSet(this.connString, sqlCommand, dictParams, this.clientId);
                        case eDatabaseType.DBMS_IS_ORACLE:
                            sqlCommand = string.Format("SELECT INDEX_NAME,UNIQUENESS FROM USER_INDEXES WHERE TABLE_NAME={0}", "~tableName~");
                            dictParams.Add("tableName", tableName);
                            DataSet objRetDataset = new DataSet();
                            using (DataSet objDataIndexName = DbFactory.ExecuteDataSet(this.connString, sqlCommand, dictParams, this.clientId))
                            {
                                dictParams.Clear();
                                DataSet objDataIndexColumn = null;
                                DataTable dataTable = new DataTable("USER_IND_COLUMNS");
                                DataColumn dataColumn = new DataColumn("INDEX_NAME", System.Type.GetType("System.String"));
                                dataTable.Columns.Add(dataColumn);
                                dataColumn = new DataColumn("INDEX_DESCRIPTION", System.Type.GetType("System.String"));
                                dataTable.Columns.Add(dataColumn);
                                dataColumn = new DataColumn("INDEX_KEYS", System.Type.GetType("System.String"));
                                dataTable.Columns.Add(dataColumn);
                                objRetDataset.Tables.Add(dataTable);

                                foreach (DataRow objRow in objDataIndexName.Tables[0].Rows)
                                {
                                    DataRow objNewRow = objRetDataset.Tables[0].NewRow();
                                    sqlCommand = string.Format("SELECT COLUMN_NAME FROM USER_IND_COLUMNS WHERE INDEX_NAME={0}", "~INDEX_NAME~");
                                    dictParams.Add("INDEX_NAME", objRow["INDEX_NAME"].ToString());
                                    string keysName = string.Empty;
                                    using (objDataIndexColumn = DbFactory.ExecuteDataSet(this.connString, sqlCommand, dictParams, this.clientId))
                                    {
                                        dictParams.Clear();
                                        foreach (DataRow dataRowSet in objDataIndexColumn.Tables[0].Rows)
                                        {
                                            keysName = (keysName == string.Empty) ? dataRowSet["COLUMN_NAME"].ToString() : string.Join(dataRowSet["COLUMN_NAME"].ToString(), ",", keysName);
                                        }
                                    }

                                    objNewRow["INDEX_NAME"] = objRow["INDEX_NAME"].ToString();
                                    objNewRow["INDEX_DESCRIPTION"] = (objRow["UNIQUENESS"].ToString().IndexOf("NONUNIQUE") >= 0 || string.IsNullOrEmpty(keysName)) ? string.Empty : objRow["UNIQUENESS"].ToString();

                                    objNewRow["INDEX_KEYS"] = keysName;
                                    objRetDataset.Tables[0].Rows.Add(objNewRow);
                                }
                            }

                            return objRetDataset;
                    }
                }

                return DbFactory.GetDataSet(this.connString, sqlCommand, this.clientId);
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("IndexList.GetIndexList.Err", this.clientId), objException);
            }
        }
    }
}
