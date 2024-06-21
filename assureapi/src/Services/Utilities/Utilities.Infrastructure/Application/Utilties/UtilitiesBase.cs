using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using System.Collections;
using Claims.Db;
using Claims.Common;
using System.Data;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;
using Claims.Security;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   Base Class form
    /// </summary>
    public class UtilitiesBase
    {
        /// <summary>
        /// Key Field
        /// </summary>
        private string m_sKeyField = "";

        /// <summary>
        /// Key Field Value=""
        /// </summary>
        private long m_lKeyFieldValue = 0;

        /// <summary>
        /// Key Field when its non-numeric
        /// </summary>
        private string m_sKeyFieldValue = "";

        /// <summary>
        /// Table Name
        /// </summary>
        private string m_sTableName = "";

        /// <summary>
        /// Input Xml document
        /// </summary>
        private XmlDocument m_objXmlDoc = null;

        /// <summary>
        /// Connection String
        /// </summary>
        private string m_sConnString = "";

        /// <summary>
        /// Key Tag
        /// </summary>
        private string m_sKeyTag = "";

        /// <summary>
        /// Where Clause for SQL query
        /// </summary>
        private string m_sWhereClause = "";

        private readonly string m_sUserName = "";


        private readonly int m_iClientId = 0;

        /// <summary>
        /// Move First Constant
        /// </summary>
        internal const int MOVE_FIRST = 1;

        /// <summary>
        /// Move Last Constant
        /// </summary>
        internal const int MOVE_LAST = 2;

        /// <summary>
        /// Move Next Constant
        /// </summary>
        internal const int MOVE_NEXT = 3;

        /// <summary>
        /// Move Previous Constant
        /// </summary>
        internal const int MOVE_PREVIOUS = 4;

        /// <summary>
        /// Datafield List
        /// </summary>
        internal DataFieldList m_FieldList = new DataFieldList();

        /// <summary>
        /// Child array variable
        /// </summary>
        protected string[,] m_arrChild = new string[10, 5];

        /// <summary>
        /// Property map collection variable
        /// </summary>
        internal Hashtable m_PropertyMap = new Hashtable();

        /// <summary>
        /// IConfiguration Service
        /// </summary>
        private readonly IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        #region "Properties"

        /// <summary>
        /// TableName Property
        /// </summary>
        protected string TableName
        {
            get { return m_sTableName; }
            set { m_sTableName = value; }
        }

        /// <summary>
        /// KeyField Property
        /// </summary>
        protected string KeyField
        {
            get { return m_sKeyField; }
            set { m_sKeyField = value; }
        }

        /// <summary>
        /// WhereClause Property
        /// </summary>
        protected string WhereClause
        {
            get { return m_sWhereClause; }
            set { m_sWhereClause = value; }
        }

        /// <summary>
        /// Xml document Property
        /// </summary>
        protected XmlDocument XMLDoc
        {
            get { return m_objXmlDoc; }
            set { m_objXmlDoc = value; }
        }

        /// <summary>
        /// Connection String Property
        /// </summary>
        internal string ConnectString
        {
            get { return m_sConnString; }
            set { m_sConnString = value; }
        }

        /// <summary>
        /// Child array property
        /// </summary>
        protected string[,] ChildArray
        {
            set { m_arrChild = value; }
            get { return m_arrChild; }
        }

        #endregion

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_sConnString">Connection string</param>
        internal UtilitiesBase(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            localConfig = configJson;
            m_iClientId = p_iClientId;
            connectionStrings = ConnectionStringKeys;
            Initialize();
        }


        internal UtilitiesBase(string p_sConnString, string p_sUserName, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            localConfig = configJson;
            m_iClientId = p_iClientId;
            connectionStrings = ConnectionStringKeys;
            Initialize();
            m_sUserName = p_sUserName;
        }
        internal UtilitiesBase(string p_sConnString, UserLogin objuserlogin, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            localConfig = configJson;
            m_iClientId = p_iClientId;
            connectionStrings = ConnectionStringKeys;
            Initialize();
           
        }


        internal UtilitiesBase(string p_sConnString, int p_sUserId, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            localConfig = configJson;
            m_iClientId = p_iClientId;
            connectionStrings = ConnectionStringKeys;
            Initialize();

        }


        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_sUserName">User Name</param>
        /// <param name="p_sPassword">Password</param>
        /// <param name="p_sDatabaseName">Dsn Name</param>
        internal UtilitiesBase(string p_sUserName, string p_sPassword, string p_sDatabaseName, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            localConfig = configJson;
            Initialize();
        }

        /// <summary>
        /// Blank Implementation
        /// </summary>
        protected void Initialize()
        {
            // Method intentionally left empty.
        }


        /// <summary>
        /// Add all obect Fields into the Field Collection from our Field List.
        /// </summary>
        /// <param name="p_sFields">Fields List</param>
        private protected virtual void InitFields(string[,] p_sFields)
        {
            bool bKeyFound = false;
            for (int i = 0; i < p_sFields.GetLength(0); i++)
            {
                if ((m_sKeyField == p_sFields[i, 1]) && !bKeyFound)
                {
                    m_sKeyTag = p_sFields[i, 0];
                    bKeyFound = true;
                }
                this.m_FieldList[p_sFields[i, 0]] = p_sFields[i, 1];
            }
        }


        /// <summary>
        /// E V E N T S 
        /// </summary>
        //public event InitObjEventHandler InitObj; //To Do : .Net Core implementation


        /// <summary>
        /// MoveFirst
        /// </summary>
        protected virtual void MoveFirst()
        {
            MoveAndLoad(MOVE_FIRST);
        }


        /// <summary>
        /// MoveLast
        /// </summary>
        protected virtual void MoveLast()
        {
            MoveAndLoad(MOVE_LAST);
        }


        /// <summary>
        /// MoveNext
        /// </summary>
        protected virtual void MoveNext()
        {
            m_lKeyFieldValue = GetKeyFieldValue();
            MoveAndLoad(MOVE_NEXT);
        }


        /// <summary>
        /// MovePrevious
        /// </summary>
        protected virtual void MovePrevious()
        {
            m_lKeyFieldValue = GetKeyFieldValue();
            MoveAndLoad(MOVE_PREVIOUS);
        }


        /// <summary>
        /// MoveTo
        /// </summary>
        /// <param name="keyValue">Key Value</param>
        protected virtual void MoveTo(params int[] keyValue) { }


        /// <summary>
        /// MoveAndLoad
        /// </summary>
        /// <param name="moveDirection">Move Direction</param>
        protected void MoveAndLoad(int moveDirection)
        {
            DbReader rdr = null;
            string sSQL = "";
            int lNewID = 0;
            DbConnection objConn = null;
            try
            {
                switch (moveDirection)
                {
                    case MOVE_FIRST:
                        sSQL = String.Format("SELECT MIN({0}) FROM {1} WHERE {2}>0", this.m_sKeyField, this.m_sTableName, this.m_sKeyField);
                        break;
                    case MOVE_LAST:
                        sSQL = String.Format("SELECT MAX({0}) FROM {1}", this.m_sKeyField, this.m_sTableName);
                        break;
                    case MOVE_NEXT:
                        sSQL = String.Format("SELECT MIN({0}) FROM {1} WHERE {2}>{3}", this.m_sKeyField, this.m_sTableName, this.m_sKeyField, m_lKeyFieldValue);
                        break;
                    case MOVE_PREVIOUS:
                        if (m_lKeyFieldValue == 0)
                            sSQL = String.Format("SELECT MIN({0}) FROM {1} WHERE {2}>{3}", this.m_sKeyField, this.m_sTableName, this.m_sKeyField, m_lKeyFieldValue);
                        else
                            sSQL = String.Format("SELECT MAX({0}) FROM {1} WHERE {2}<{3}", this.m_sKeyField, this.m_sTableName, this.m_sKeyField, m_lKeyFieldValue);
                        break;
                }

                using (objConn = DbFactory.GetDbConnection(m_sConnString))
                {
                    objConn.Open();
                    using (rdr = objConn.ExecuteReader(sSQL))
                    {
                        if (rdr.Read())
                            lNewID = rdr.GetInt(0);
                    }
                }

                //Only if New Unique ID is not 0 and New Unique ID different than old one
                if (lNewID != 0 && lNewID != m_lKeyFieldValue)
                {
                    m_lKeyFieldValue = lNewID;
                }
                Get();
            }
            catch (Exception)
            {
                throw;
            }
        }


        /// <summary>
        /// Save method
        /// </summary>
        protected virtual void Save()
        {
            XmlNodeList objXmlNodeList = null;
            DbConnection objConn = null;
            LocalCache objCache = null;
            DbWriter writer = null;


            using (objConn = DbFactory.GetDbConnection(m_sConnString))
            {
                writer = DbFactory.GetDbWriter(objConn);
                writer.Tables.Add(this.m_sTableName);
                if (!ValidateXml())
                {
                    Exception exception = new Exception("Unable to validate the Input XML");
                    throw exception;
                }

                objXmlNodeList = m_objXmlDoc.GetElementsByTagName("control");

                m_lKeyFieldValue = GetKeyFieldValue();

                SaveControlType(m_lKeyFieldValue, objXmlNodeList, writer);
            }
            using (objCache = new LocalCache(m_sConnString, m_iClientId, localConfig, connectionStrings)) objCache.RemoveAnyKeyFromCache("SYSINF_ORACLE_CASE_INS");


        }
        private void SaveControlType(long m_lKeyFieldValue, XmlNodeList objXmlNodeList, DbWriter writer)
        {

            if (m_lKeyFieldValue > 0 || m_sKeyFieldValue != "")
            {
                GetFieldValue(objXmlNodeList, ref writer);

                if (writer.Fields.Count > 0)
                {

                    writer.Fields.Add("UPDATED_BY_USER", m_sUserName);
                    writer.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
                    WhereClause = string.Format("{0}={1}", this.m_sKeyField, m_lKeyFieldValue);

                    if (m_sWhereClause != "")
                    {
                        WhereClause = (WhereClause.Length > 0) ? WhereClause + " AND " + m_sWhereClause : m_sWhereClause;

                    }
                    writer.Where.Add(WhereClause);
                }

            }
            else
            {

                GetWriterCount(objXmlNodeList, ref writer);
            }
            if (writer.Fields.Count > 0)
            {
                writer.Execute();
            }
        }

        private void GetFieldValue(XmlNodeList objXmlNodeList, ref DbWriter writer)
        {

            foreach (XmlElement objXmlElement in objXmlNodeList)
            {
                if (!m_FieldList.ContainsField(objXmlElement.GetAttribute("name")))//For labels and other unwanted controls in UI to be ignored
                    continue;

                if (m_FieldList[objXmlElement.GetAttribute("name")].ToString() != m_sKeyField)//removed blank check as check box can be innertext can be empty
                {
                    SwitchCase(objXmlElement, writer);


                }
            }

        }
        private void SwitchCase(XmlElement objXmlElement, DbWriter writer)
        {
            string sControlType = "";
            string sFieldValue = string.Empty;
            string sFieldName = string.Empty;
            if (m_FieldList[objXmlElement.GetAttribute("name")].ToString() != m_sKeyField)
            {
                sControlType = objXmlElement.GetAttribute("type").Trim().ToLower();
                switch (sControlType)
                {
                    case "radio":
                    case "combobox":

                        sFieldValue = objXmlElement.GetAttribute("value").ToUpper() == "NULL" ? "null" : objXmlElement.GetAttribute("value");

                        break;
                    case "checkbox":
                        sFieldValue = (Conversion.ConvertStrToBool(objXmlElement.InnerText)) ? "-1" : "0";
                        break;
                    case "date":

                        sFieldValue = Conversion.GetDate(objXmlElement.InnerText);

                        break;
                    case "time":

                        sFieldValue = Conversion.GetTime(objXmlElement.InnerText);

                        break;
                    case "code":

                        sFieldValue = objXmlElement.GetAttribute("codeid");

                        break;
                    case "orgh":

                        sFieldValue = objXmlElement.GetAttribute("codeid");

                        break;
                    case "numeric":
                        sFieldValue = objXmlElement.InnerText == "" ? "0" : objXmlElement.InnerText;

                        break;
                    default:

                        sFieldValue = objXmlElement.InnerText.ToUpper() == "NULL" ? "null" : objXmlElement.InnerText;

                        break;
                }

                sFieldName = this.m_FieldList[objXmlElement.GetAttribute("name")].ToString();
                writer.Fields.Add(sFieldName, sFieldValue);

            }
        }
        private void GetWriterCount(XmlNodeList objXmlNodeList, ref DbWriter writer)
        {
            m_lKeyFieldValue = Claims.Common.Utilities.GetNextUID(m_sConnString, m_sTableName, m_iClientId);

            foreach (XmlElement objXmlElement in objXmlNodeList)
            {
                if (!m_FieldList.ContainsField(objXmlElement.GetAttribute("name")))//For labels and other unwanted controls in UI to be ignored
                    continue;

                GetDetails(objXmlElement, ref writer);
            }

            if (writer.Fields.Count > 0)
            {

                writer.Fields.Add("UPDATED_BY_USER", m_sUserName);
                writer.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
            }
        }
        private void GetDetails(XmlElement objXmlElement, ref DbWriter writer)
        {
            string sFieldName = string.Empty;
            string sFieldValue = string.Empty;

            if (m_FieldList[objXmlElement.GetAttribute("name")] != null)
            {
                if (m_FieldList[objXmlElement.GetAttribute("name")].ToString() == m_sKeyField)
                {


                    sFieldName = Convert.ToString(this.m_FieldList[objXmlElement.GetAttribute("name")]);
                    sFieldValue = Convert.ToString(m_lKeyFieldValue);
                    writer.Fields.Add(sFieldName, sFieldValue);

                }
                else if (objXmlElement.InnerText.Trim() != string.Empty)
                {
                    SwitchImplementation(objXmlElement, ref writer);
                }
            }
        }
        private void SwitchImplementation(XmlElement objXmlElement, ref DbWriter writer)
        {
            string sControlType = string.Empty;
            string sFieldName = string.Empty;
            string sFieldValue = string.Empty;
            sControlType = objXmlElement.GetAttribute("type").Trim().ToLower();
            switch (sControlType)
            {
                case "radio":
                case "combobox":

                    sFieldValue = objXmlElement.GetAttribute("value").ToUpper() == "NULL" ? "null" : objXmlElement.GetAttribute("value");

                    break;
                case "checkbox":

                    sFieldValue = (objXmlElement.InnerText.ToLower().Trim().Equals("true")) ? String.Format("{0},", "-1") : String.Format("{0},", "0");

                    break;
                case "date":

                    sFieldValue = objXmlElement.InnerText.ToUpper() == "NULL" ? "null" : Conversion.GetDate(objXmlElement.InnerText);

                    break;
                case "time":

                    sFieldValue = objXmlElement.InnerText.ToUpper() == "NULL" ? "null" : Conversion.GetTime(objXmlElement.InnerText);

                    break;
                case "code":

                    sFieldValue = objXmlElement.InnerText.ToUpper() == "NULL" ? "null" : objXmlElement.GetAttribute("codeid");

                    break;
                case "orgh":

                    sFieldValue = objXmlElement.InnerText.ToUpper() == "NULL" ? "null" : objXmlElement.GetAttribute("codeid");

                    break;
                default:

                    sFieldValue = objXmlElement.InnerText.ToUpper() == "NULL" ? "null" : objXmlElement.InnerText;

                    break;
            }

            sFieldName = this.m_FieldList[objXmlElement.GetAttribute("name")].ToString();
            writer.Fields.Add(sFieldName, sFieldValue);
        }
        /// <summary>
        /// Base Get Implementation
        /// </summary>
        protected virtual void Get()
        {
            string sSQL = "";
            DbConnection objConn = null;
            DbReader objDbReader = null;
            XmlNodeList objNodeList = null;
            string sValue = "";
            string sControlType = "";

            try
            {
                sSQL = GetQuery();
                using (objConn = DbFactory.GetDbConnection(m_sConnString))
                {
                    objConn.Open();
                    using (objDbReader = objConn.ExecuteReader(sSQL))
                    {
                        if (objDbReader != null && objDbReader.Read())
                        {

                            foreach (string sName in m_FieldList.Keys)
                            {
                                sValue = objDbReader[m_FieldList[sName].ToString()].ToString();
                                objNodeList = m_objXmlDoc.GetElementsByTagName("control");
                                foreach (XmlElement objXmlElement in objNodeList)
                                {
                                    if (objXmlElement.GetAttribute("name") == sName)
                                    {
                                        sControlType = objXmlElement.GetAttribute("type").ToLower();
                                        SetXMLElement(sControlType, sValue, objXmlElement);
                                    }
                                }
                            }
                        }

                    }
                }
                LoadChildXml();
            }
            catch (Exception)
            {
                throw;
            }
        }
        /// <summary>
        /// Fetch select query for Get
        /// </summary>
        /// <returns>string query</returns>
        private string GetQuery()
        {
            string sSQL = "";

            if (m_lKeyFieldValue == 0)
                m_lKeyFieldValue = GetKeyFieldValue();
            if (m_lKeyFieldValue == 0 && m_sKeyFieldValue == "")
                sSQL = String.Format("SELECT * FROM {0}", m_sTableName);
            else
                //To take care of case where the key field is a string
                sSQL = (m_lKeyFieldValue > 0) ? String.Format("SELECT * FROM {0} WHERE {1} = {2}", m_sTableName, m_sKeyField, m_lKeyFieldValue) : String.Format("SELECT * FROM {0} WHERE {1} = '{2}'", m_sTableName, m_sKeyField, m_sKeyFieldValue);


            if (m_sWhereClause != "")
            {
                sSQL = (sSQL.IndexOf("WHERE") >= 1) ? sSQL + " AND " + m_sWhereClause : sSQL + " WHERE " + m_sWhereClause;

            }
            return sSQL;


        }
        /// <summary>
        /// Set the input xml 
        /// </summary>
        /// <returns></returns>
        private void SetXMLElement(string sControlType, string sValue, XmlElement objXmlElement)
        {

            switch (sControlType)
            {
                case "checkbox":
                    objXmlElement.InnerText = (sValue.Equals("-1") || sValue.Equals("1") || sValue.Equals("True")) ? "True" : "";
                    break;
                //Radio button and combo are same except appearance
                case "radio":
                case "combobox":
                    objXmlElement.SetAttribute("value", sValue);
                    break;
                case "date":
                    objXmlElement.InnerText = Conversion.GetDBDateFormat(sValue, "d");
                    break;
                case "time":
                    objXmlElement.InnerText = Conversion.GetDBTimeFormat(sValue, "t");
                    break;
                case "code":
                    objXmlElement.SetAttribute("codeid", sValue);
                    objXmlElement.InnerText = UTILITY.GetCode(sValue, m_sConnString, m_iClientId, localConfig, connectionStrings);
                    break;
                case "orgh":
                    objXmlElement.SetAttribute("codeid", sValue);
                    objXmlElement.InnerText = UTILITY.GetOrg(sValue, m_sConnString, m_iClientId, localConfig, connectionStrings);
                    break;
                default:
                    objXmlElement.InnerText = sValue;
                    break;
            }

        }

        /// <summary>
        /// Delete method
        /// </summary>
        /// <returns>boolean success</returns>
        protected virtual bool Delete()
        {
            DbConnection objConn = null;
            try
            {
                m_lKeyFieldValue = GetKeyFieldValue();
                using (objConn = DbFactory.GetDbConnection(m_sConnString))
                {
                    objConn.Open();
                    objConn.ExecuteNonQuery(String.Format("DELETE FROM {0} WHERE {1} = {2}", m_sTableName, m_sKeyField, m_lKeyFieldValue));
                }
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Validate the input xml for consistency
        /// </summary>
        /// <returns>boolean success</returns>
        protected virtual bool ValidateXml()
        {
            XmlNodeList objNodeList;
            bool bFound = false;
            try
            {
                foreach (string sName in m_FieldList.Keys)
                {
                    objNodeList = m_objXmlDoc.GetElementsByTagName("control");

                    foreach (XmlElement objXmlElement in objNodeList)
                    {
                        if (objXmlElement.GetAttribute("name") == sName)
                        {
                            bFound = true;
                            break;
                        }
                    }
                    if (bFound == false)
                        return false;
                    bFound = false;
                }
                return true;
            }
            finally
            {
                objNodeList = null;
            }
        }

        /// <summary>
        /// Gets the key field value from the xml
        /// </summary>
        /// <returns>key field value</returns>
        private long GetKeyFieldValue()
        {
            XmlNodeList objXmlNodeList;
            long lKeyFieldValue = 0;

            try
            {
                objXmlNodeList = m_objXmlDoc.GetElementsByTagName("control");
                foreach (XmlElement objXmlElement in objXmlNodeList)
                {
                    if (objXmlElement.GetAttribute("name") == m_sKeyTag)
                    {
                        if (objXmlElement.GetAttribute("datatype") == "string")
                            m_sKeyFieldValue = objXmlElement.InnerText;
                        else
                            lKeyFieldValue = Conversion.ConvertStrToLong(objXmlElement.InnerText);
                        break;
                    }
                }

                return lKeyFieldValue;
            }
            finally
            {
                objXmlNodeList = null;
            }
        }


        /// <summary>
        /// Populates the combo and other lists
        /// </summary>
        private void LoadChildXml()
        {
            XmlNodeList objNodeList = null;
            XmlElement objNewElm = null;
            DataSet objDs = null;
            string sSQL = "";

            try
            {
                for (int i = 0; i < m_arrChild.GetLength(0); i++)
                {
                    objNodeList = m_objXmlDoc.GetElementsByTagName("control");

                    foreach (XmlElement objElm in objNodeList)
                    {
                        if (objElm.GetAttribute("name") == m_arrChild[i, 0])
                        {
                            sSQL = String.Format("SELECT {0} , {1} FROM {2} WHERE {3}", m_arrChild[i, 1], m_arrChild[i, 2], m_arrChild[i, 3], m_arrChild[i, 4]);
                            using (objDs = DbFactory.GetDataSet(m_sConnString, sSQL, m_iClientId))
                            {
                                foreach (DataRow objRow in objDs.Tables[0].Rows)
                                {
                                    string sDesc = DbRow.GetStringField(objRow, m_arrChild[i, 2]).ToLower();
                                    long lValue = DbRow.GetLngField(objRow, m_arrChild[i, 1]);
                                    if (lValue == 0)
                                        sDesc = "None";
                                    objNewElm = XMLDoc.CreateElement("option");
                                    objNewElm.SetAttribute("value", lValue.ToString());
                                    objNewElm.InnerText = UTILITY.CamelCase(sDesc);
                                    objElm.AppendChild(objNewElm);
                                }
                            }
                        }
                    }
                }
            }
            finally
            {
                objNodeList = null;
                objNewElm = null;
            }
        }
    }

    /// <summary>
    /// DataFieldList contains the list of fields and their values for a single DataObject.
    /// </summary>
    internal class DataFieldList : IEnumerable
    {
        /// <summary>
        /// Fields Collection
        /// </summary>
        protected System.Collections.Hashtable m_Fields = null;

        /// <summary>
        /// Default Constructor
        /// </summary>
        public DataFieldList()
        {
            m_Fields = new System.Collections.Hashtable();
        }

        /// <summary>
        /// Retrieves Item from the collection
        /// </summary>
        public object this[string PropertyName]
        {
            get
            {
                return m_Fields[PropertyName];
            }
            set
            {
                if (!m_Fields.ContainsKey(PropertyName))
                    m_Fields.Add(PropertyName, value);
                else
                    m_Fields[PropertyName] = value;
            }
        }


        //Reset all field values to defaults.
        /// <summary>
        /// Clear
        /// </summary>
        public void Clear()
        {
            //Ugly hack because it is difficult to iterate over the keys collection making changes...
            object[] arr = new object[m_Fields.Keys.Count];
            m_Fields.Keys.CopyTo(arr, 0);

            for (int i = 0; i < arr.Length; i++)
                m_Fields[arr[i]] = "";
        }

        /// <summary>
        /// Initialize the Collection
        /// </summary>
        public void Empty()
        {
            m_Fields = new System.Collections.Hashtable();
        }

        /// <summary>
        /// Returns the no of items in the collection
        /// </summary>
        /// <returns></returns>
        public int Count()
        {
            return m_Fields.Count;
        }

        /// <summary>
        /// Returns the Key collection
        /// </summary>
        internal ICollection Keys { get { return m_Fields.Keys; } }

        /// <summary>
        /// Gets the array for the collection
        /// </summary>
        /// <returns></returns>
        internal object[] GetKeyArray()
        {
            //Ugly hack because it is difficult to iterate over the keys collection making changes...
            object[] arr = new object[m_Fields.Keys.Count];
            m_Fields.Keys.CopyTo(arr, 0);
            return arr;
        }


        /// <summary>
        /// Returns the Enumerator for the collection
        /// </summary>
        /// <returns></returns>
        public System.Collections.IEnumerator GetEnumerator()
        {
            return m_Fields.Keys.GetEnumerator();
        }


        /// <summary>
        /// Checks if the collection contains the particular key item
        /// </summary>
        /// <param name="fieldName">Field Name</param>
        /// <returns>Boolean true false</returns>
        public bool ContainsField(string fieldName)
        {
            return m_Fields.ContainsKey(fieldName);
        }

        /// <summary>
        /// ToString is overridden to provide a comma separated list of field names suitable for use in SQL queries.
        /// </summary>
        /// <returns>String value</returns>
        override public string ToString()
        {
            string ret = "";
            foreach (string s in m_Fields.Keys)
                ret += s.ToUpper() + ",";

            return ret.TrimEnd(',');
        }
    }
}