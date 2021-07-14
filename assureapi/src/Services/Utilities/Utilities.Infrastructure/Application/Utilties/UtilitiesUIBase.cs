using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using System.Collections;
using Claims.Db;
using Claims.Common;
using System.Data;
using System.Text;
using Claims.Security;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   Base Class form
    /// </summary>
    public class UtilitiesUIBase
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
        /// String Key field value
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

        UserLogin mUserlogin = null;

        /// <summary>
        /// IConfiguration Service
        /// </summary>
        private IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        /// <summary>
        /// Dictionary variable for storing parameter collection
        /// </summary>
        protected System.Collections.Generic.Dictionary<string, object> dictParams = new System.Collections.Generic.Dictionary<string, object>();

        private int m_iClientId = 0;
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
        }

        /// <summary>
        /// Key field value
        /// </summary>
        protected long KeyFieldValue
        {
            get
            {
                return m_lKeyFieldValue;
            }
        }

        #endregion

        internal UtilitiesUIBase(UserLogin oUserlogin, string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            mUserlogin = oUserlogin;
            localConfig = configJson;
            connectionStrings = ConnectionStringKeys;
            Initialize();
        }
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_sConnString">Connection string</param>	
        internal UtilitiesUIBase(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            localConfig = configJson;
            connectionStrings = ConnectionStringKeys;
            Initialize();
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_sUserName">User Name</param>
        /// <param name="p_sPassword">Password</param>
        /// <param name="p_sDatabaseName">Dsn Name</param>
        internal UtilitiesUIBase(string p_sUserName, string p_sPassword, string p_sDatabaseName, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            localConfig = configJson;
            connectionStrings = ConnectionStringKeys;
            Initialize();
        }

        /// <summary>
        /// Blank Implementation
        /// </summary>
        protected void Initialize()
        {
            //this is an empty function
        }

        /// <summary>
        /// Add all obect Fields into the Field Collection from our Field List.
        /// </summary>
        /// <param name="p_sFields">Fields List</param>
        private protected virtual void InitFields(string[,] p_sFields)
        {
            for (int i = 0; i < p_sFields.GetLength(0); i++)
            {
                if (m_sKeyField == p_sFields[i, 1])
                    m_sKeyTag = p_sFields[i, 0];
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
            int lNewID = 0;
            DbConnection objConn = null;
            StringBuilder sbSql = new StringBuilder();
            try
            {
                switch (moveDirection)
                {
                    case MOVE_FIRST:
                        sbSql.Append(String.Format("SELECT MIN({0}) FROM {1} WHERE {2}>0", this.m_sKeyField, this.m_sTableName, this.m_sKeyField));
                        break;
                    case MOVE_LAST:
                        sbSql.Append(String.Format("SELECT MAX({0}) FROM {1} ", this.m_sKeyField, this.m_sTableName));
                        break;
                    case MOVE_NEXT:
                        sbSql.Append(String.Format("SELECT MIN({0}) FROM {1} WHERE {2}>{3}", this.m_sKeyField, this.m_sTableName, this.m_sKeyField, "~m_lKeyFieldValue~"));

                        this.dictParams.Add("m_lKeyFieldValue", m_lKeyFieldValue);
                        break;
                    case MOVE_PREVIOUS:
                        if (m_lKeyFieldValue == 0)
                        {
                            sbSql.Append(String.Format("SELECT MIN({0}) FROM {1} WHERE {2}>{3}", this.m_sKeyField, this.m_sTableName, this.m_sKeyField, "~m_lKeyFieldValue~"));
                            this.dictParams.Add("m_lKeyFieldValue", m_lKeyFieldValue);
                        }
                        else
                        {
                            sbSql.Append(String.Format("SELECT MAX({0}) FROM {1} WHERE {2}<{3}", this.m_sKeyField, this.m_sTableName, this.m_sKeyField, "~m_lKeyFieldValue~"));
                            this.dictParams.Add("m_lKeyFieldValue", m_lKeyFieldValue);
                        }
                        break;
                }
                objConn = DbFactory.GetDbConnection(m_sConnString);
                rdr = DbFactory.ExecuteReader(objConn.ConnectionString, sbSql.ToString(), this.dictParams);
                if (rdr.Read())
                    lNewID = rdr.GetInt(0);
                rdr.Close();
                objConn.Dispose();

                //Only if New Unique ID is not 0 and New Unique ID different than old one
                if (lNewID != 0 && lNewID != m_lKeyFieldValue)
                {
                    m_lKeyFieldValue = lNewID;
                }
                Get();
                this.dictParams.Clear();
            }
            finally
            {
                if (rdr != null)
                {
                    rdr.Close();
                    rdr.Dispose();
                }
            }
        }

        /// <summary>
        /// Save method
        /// </summary>
        protected virtual void Save()
        {
            XmlNodeList objXmlNodeList = null;

            DbConnection objConn = null;

            DbWriter writer = null;


            try
            {
                objXmlNodeList = m_objXmlDoc.GetElementsByTagName("control");

                m_lKeyFieldValue = GetKeyFieldValue();

                objConn = DbFactory.GetDbConnection(m_sConnString);
                writer = DbFactory.GetDbWriter(objConn);
                writer.Tables.Add(this.m_sTableName);

                if (m_lKeyFieldValue > 0)
                {

                    foreach (XmlElement objXmlElement in objXmlNodeList)
                    {
                        if (m_FieldList[objXmlElement.GetAttribute("name")] != null && m_FieldList[objXmlElement.GetAttribute("name")].ToString() != m_sKeyField)
                        {
                            SaveControlType(objXmlElement, ref writer);
                        }
                    }

                    WhereClause = string.Format("{0}={1}", this.m_sKeyField, m_lKeyFieldValue);

                    WhereClause = (m_sWhereClause != "") ? (WhereClause + " AND " + m_sWhereClause) : (WhereClause);

                    writer.Where.Add(WhereClause);
                }
                else
                {
                    SaveFieldList(ref objXmlNodeList, ref writer);
                }
                writer.Execute();
            }
            finally
            {
                objXmlNodeList = null;
                if (objConn != null)
                {
                    objConn.Dispose();
                    objConn = null;
                }
            }
        }

        private void SaveControlType(XmlElement objXmlElement, ref DbWriter writer)
        {
            string sControlType = "";
            string sFieldValue = "";
            string sFieldName = "";
            try
            {
                sControlType = objXmlElement.GetAttribute("type").Trim().ToLower();
                switch (sControlType)
                {
                    case "combobox":
                        sFieldValue = objXmlElement.GetAttribute("value").ToUpper() == "NULL" ? "null" : objXmlElement.GetAttribute("value");
                        break;
                    case "checkbox":
                        sFieldValue = objXmlElement.InnerText.ToLower() == "true" ? "1" : "0";
                        break;
                    case "date":
                        sFieldValue = SaveControlTypeDate(objXmlElement);
                        break;
                    case "time":
                        sFieldValue = Conversion.GetTime(objXmlElement.InnerText);
                        break;
                    case "code":
                        sFieldValue = objXmlElement.GetAttribute("codeid").ToUpper() == "NULL" ? "null" : objXmlElement.GetAttribute("codeid");
                        break;
                    case "orgh":
                        sFieldValue = objXmlElement.GetAttribute("codeid");
                        break;
                    default:
                        sFieldValue = objXmlElement.InnerText.ToUpper() == "NULL" ? "null" : objXmlElement.InnerText;
                        break;

                }

                sFieldName = this.m_FieldList[objXmlElement.GetAttribute("name")].ToString();
                writer.Fields.Add(sFieldName, sFieldValue);
            }
            catch (Exception) { throw; }
        }

        private string SaveControlTypeDate(XmlElement objXmlElement)
        {
            string sFieldValue = "";
            try
            {
                if (this.m_sTableName == "SYS_PARMS")
                {
                    sFieldValue = (objXmlElement.InnerText.ToUpper() == "NULL" || objXmlElement.InnerText.ToUpper() == "") ? null : UTILITY.FormatDate(objXmlElement.InnerText, true, mUserlogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                }
                else
                {
                    sFieldValue = (objXmlElement.InnerText.ToUpper() == "NULL" || objXmlElement.InnerText.ToUpper() == "") ? null : UTILITY.FormatDate(objXmlElement.InnerText, true);
                }
            }
            catch (Exception) { throw; }
            return sFieldValue;
        }

        private void SaveFieldList(ref XmlNodeList objXmlNodeList, ref DbWriter writer)
        {
            string sControlType = "";
            string sFieldName = "";
            string sFieldValue = "";
            try
            {
                m_lKeyFieldValue = Claims.Common.Utilities.GetNextUID(m_sConnString, m_sTableName, m_iClientId);
                foreach (XmlElement objXmlElement in objXmlNodeList)
                {
                    if (m_FieldList[objXmlElement.GetAttribute("name")] != null && m_FieldList[objXmlElement.GetAttribute("name")].ToString() == m_sKeyField)
                    {
                        sFieldName = Convert.ToString(this.m_FieldList[objXmlElement.GetAttribute("name")]);
                        sFieldValue = Convert.ToString(m_lKeyFieldValue);
                        writer.Fields.Add(sFieldName, sFieldValue);
                    }
                    else if (m_FieldList[objXmlElement.GetAttribute("name")] != null && objXmlElement.InnerText.Trim() != string.Empty)
                    {
                        sControlType = objXmlElement.GetAttribute("type").Trim().ToLower();
                        sFieldValue = SavesControlType(ref sControlType, ref sFieldValue, objXmlElement);
                        sFieldName = this.m_FieldList[objXmlElement.GetAttribute("name")].ToString();
                        writer.Fields.Add(sFieldName, sFieldValue);
                    }
                }
            }
            catch (Exception) { throw; }
        }

        private string SavesControlType(ref string sControlType, ref string sFieldValue, XmlElement objXmlElement)
        {
            try
            {
                switch (sControlType)
                {
                    case "radio":
                    case "combobox":

                        sFieldValue = Convert.ToString(m_lKeyFieldValue);

                        break;
                    case "checkbox":
                        sFieldValue = (objXmlElement.InnerText.ToLower().Trim().Equals("true")) ? ("1") : ("0");

                        break;
                    case "date":

                        sFieldValue = objXmlElement.InnerText.ToUpper() == "NULL" ? "null" : UTILITY.FormatDate(objXmlElement.InnerText, true);

                        break;
                    case "time":

                        sFieldValue = objXmlElement.InnerText.ToUpper() == "NULL" ? "null" : Conversion.GetTime(objXmlElement.InnerText);

                        break;
                    case "code":

                        sFieldValue = objXmlElement.GetAttribute("codeid").ToUpper() == "NULL" ? "null" : objXmlElement.GetAttribute("codeid");

                        break;
                    case "orgh":

                        sFieldValue = objXmlElement.InnerText.ToUpper() == "NULL" ? "null" : objXmlElement.GetAttribute("codeid");

                        break;
                    default:

                        sFieldValue = objXmlElement.InnerText.ToUpper() == "NULL" ? "null" : objXmlElement.InnerText;

                        break;
                }
            }
            catch (Exception) { throw; }
            return sFieldValue;
        }

        /// <summary>
        /// Base Get Implementation
        /// </summary>
        protected virtual void Get()
        {
            Get(false);
        }

        /// <summary>
        /// For Oracle database, the value has to be inside single quota if it's a number
        /// </summary>
        /// <param name="bIsString">
        ///     database column data type. true: the value needs to be inside single quota
        ///     false: determined if it can be converted to number
        /// </param>
        protected virtual void Get(bool bIsString)
        {

            DbReader objDbReader = null;
            XmlNodeList objNodeList = null;
            string sValue = "";
            LocalCache objLocalCache = null;
            string sShortCode = string.Empty;
            string sDesc = string.Empty;


            StringBuilder sbSql = new StringBuilder();

            try
            {
                GetsSQL(bIsString, ref sbSql);

                objDbReader = DbFactory.ExecuteReader(m_sConnString, sbSql.ToString(), this.dictParams);
                this.dictParams.Clear();

                objLocalCache = new LocalCache(m_sConnString, m_iClientId, localConfig, connectionStrings);

                if (objDbReader != null && objDbReader.Read())
                {
                    foreach (string sName in m_FieldList.Keys)
                    {
                        sValue = objDbReader[m_FieldList[sName].ToString()].ToString();
                        objNodeList = m_objXmlDoc.GetElementsByTagName("control");
                        foreach (XmlElement objXmlElement in objNodeList)
                        {
                            GetControlType(objXmlElement, sName, sValue, ref objLocalCache);
                        }
                    }
                    objDbReader.Close();
                }

                LoadChildXml();
            }
            finally
            {
                if (objDbReader != null)
                {
                    objDbReader.Dispose();
                    objDbReader = null;
                }
                if (objLocalCache != null)
                {
                    objLocalCache.Dispose();
                    objLocalCache = null;
                }
                objNodeList = null;
            }
        }

        private void GetsSQL(bool bIsString, ref StringBuilder sbSql)
        {
            string sSQL = "";
            try
            {
                if (bIsString)
                {
                    GetStringKeyFieldValue();
                    sbSql.Append(string.Format("SELECT * FROM {0} WHERE {1} = {2}", m_sTableName, m_sKeyField, "~m_sKeyFieldValue~"));

                    this.dictParams.Add("m_sKeyFieldValue", m_sKeyFieldValue);
                }
                else
                {
                    if (m_lKeyFieldValue == 0)
                    {
                        m_lKeyFieldValue = GetKeyFieldValue();
                        //For situation where the key field is a string column
                        if (m_sKeyFieldValue != "" && (Conversion.ConvertStrToInteger(m_sKeyFieldValue) == 0))
                        {

                            sbSql.Append(string.Format("SELECT * FROM {0} WHERE {1} = {2}", m_sTableName, m_sKeyField, "~m_sKeyFieldValue~"));
                            this.dictParams.Add("m_sKeyFieldValue", m_sKeyFieldValue);
                        }
                        else
                        {
                            sbSql.Append(string.Format("SELECT * FROM {0}", m_sTableName));
                        }
                    }
                    else
                    {
                        sbSql.Append(string.Format("SELECT * FROM {0} WHERE {1} = {2}", m_sTableName, m_sKeyField, "~m_lKeyFieldValue~"));
                        this.dictParams.Add("m_lKeyFieldValue", m_lKeyFieldValue);
                    }
                }

                if (m_sWhereClause != "")
                {
                    sSQL = (sSQL.IndexOf("WHERE") >= 0) ? (sSQL + " AND " + m_sWhereClause) : (sSQL + " WHERE " + m_sWhereClause);
                }
            }
            catch (Exception) { throw; }
        }

        private void GetControlType(XmlElement objXmlElement, string sName, string sValue, ref LocalCache objLocalCache)
        {
            string sControlType = "";
            XmlElement multiItemElement = null;
            try
            {
                if (objXmlElement.GetAttribute("name") == sName)
                {
                    sControlType = objXmlElement.GetAttribute("type").ToLower();
                    switch (sControlType)
                    {
                        case "checkbox":
                            objXmlElement.InnerText = (sValue.Equals("-1") || sValue.Equals("1")) ? ("True") : ("");
                            break;
                        case "code":
                            objXmlElement.SetAttribute("codeid", sValue);
                            if (objXmlElement.GetAttribute("codetable") != null)
                            {
                                objXmlElement.InnerText = (objXmlElement.GetAttribute("codetable").Trim().ToUpper() == "STATES") ? (UTILITY.GetState(sValue, m_sConnString, m_iClientId, localConfig, connectionStrings)) : (UTILITY.GetCode(sValue, m_sConnString, m_iClientId, localConfig, connectionStrings));
                            }
                            break;
                        case "state":
                            objXmlElement.SetAttribute("codeid", sValue);
                            objXmlElement.InnerText = UTILITY.GetState(sValue, m_sConnString, m_iClientId, localConfig, connectionStrings);
                            break;
                        case "date":
                            objXmlElement.InnerText = Conversion.GetUIDate(sValue, mUserlogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                            break;
                        //Radio button and combo are same except appearance
                        case "radio":
                        case "combobox":
                            objXmlElement.SetAttribute("value", sValue);
                            break;
                        case "time":
                            objXmlElement.InnerText = Conversion.GetDBTimeFormat(sValue, "t");
                            break;
                        case "orgh":
                            objXmlElement.SetAttribute("codeid", sValue);
                            objXmlElement.InnerText = UTILITY.GetOrg(sValue, m_sConnString, m_iClientId, localConfig, connectionStrings);
                            break;
                        case "orglist":
                            XmlElement objNew = null;
                            objXmlElement.InnerXml = "";
                            objXmlElement.SetAttribute("orgid", sValue);
                            objNew = m_objXmlDoc.CreateElement("option");
                            objNew.SetAttribute("value", sValue);
                            objNew.InnerText = UTILITY.GetOrg(sValue, m_sConnString, m_iClientId, localConfig, connectionStrings);
                            objXmlElement.AppendChild(objNew);
                            break;
                        case "multicode":
                            multiItemElement = objXmlElement;
                            UTILITY.GetXmlMultiCodeInfo(ref multiItemElement, ref m_objXmlDoc, sValue, ref objLocalCache, m_iClientId);
                            break;
                        default:
                            objXmlElement.InnerText = sValue;
                            break;
                    }
                }
            }
            catch (Exception) { throw; }
        }

        /// <summary>
        /// Delete method
        /// </summary>
        /// <returns>boolean success</returns>
        protected virtual bool Delete()
        {

            StringBuilder sbSQL = new StringBuilder();

            try
            {
                m_lKeyFieldValue = GetKeyFieldValue();

                sbSQL.Append(string.Format("DELETE FROM {0} WHERE {1} = {2}", m_sTableName, m_sKeyField, "~m_lKeyFieldValue~"));
                this.dictParams.Add("m_lKeyFieldValue", m_lKeyFieldValue);
                DbFactory.ExecuteScalar(m_sConnString, sbSQL.ToString(), this.dictParams);
                this.dictParams.Clear();
                return true;
            }
            finally
            {
                dictParams.Clear();
            }
        }

        /// <summary>
        /// Validate the input xml for consistency
        /// </summary>
        /// <returns>boolean success</returns>
        protected virtual bool ValidateXml()
        {
            XmlNodeList objNodeList = null;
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
                    if (!bFound)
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
                        if (objXmlElement.GetAttribute("type") == "code")
                        {
                            lKeyFieldValue = Conversion.ConvertStrToLong(objXmlElement.GetAttribute("codeid"));
                            m_sKeyFieldValue = objXmlElement.GetAttribute("codeid");
                        }
                        else
                        {
                            lKeyFieldValue = Conversion.ConvertStrToLong(objXmlElement.InnerText);
                            m_sKeyFieldValue = objXmlElement.InnerText;
                        }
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
        /// Get string value of key field
        /// </summary>
        /// <returns></returns>
        private string GetStringKeyFieldValue()
        {
            string sKeyFieldValue = string.Empty;

            XmlElement objXmlElement = (XmlElement)m_objXmlDoc.SelectSingleNode(string.Format("//control[@name='{0}']", m_sKeyTag));
            if (objXmlElement != null)
            {
                if (objXmlElement.GetAttribute("type") == "code")
                {
                    sKeyFieldValue = objXmlElement.GetAttribute("codeid");
                    m_sKeyFieldValue = objXmlElement.GetAttribute("codeid");
                }
                else
                {
                    sKeyFieldValue = objXmlElement.InnerText;
                    m_sKeyFieldValue = objXmlElement.InnerText;
                }
            }
            return sKeyFieldValue;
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

                            objElm.SetAttribute("value", objElm.InnerText);
                            objElm.InnerText = "";
                            sSQL = String.Format("SELECT {0} , {1} FROM {2} WHERE {3}", m_arrChild[i, 1], m_arrChild[i, 2], m_arrChild[i, 3], m_arrChild[i, 4]);
                            objDs = DbFactory.GetDataSet(m_sConnString, sSQL, m_iClientId);
                            foreach (DataRow objRow in objDs.Tables[0].Rows)
                            {
                                string sDesc = DbRow.GetStringField(objRow, m_arrChild[i, 2]).ToLower();
                                long lValue = DbRow.GetLngField(objRow, m_arrChild[i, 1]);

                                objNewElm = XMLDoc.CreateElement("option");
                                objNewElm.SetAttribute("value", lValue.ToString());
                                objNewElm.InnerText = sDesc;
                                objElm.AppendChild(objNewElm);
                            }
                        }
                    }
                }
            }
            finally
            {
                objNodeList = null;
                objNewElm = null;
                if (objDs != null)
                {
                    objDs.Dispose();
                    objDs = null;
                }
            }
        }
    }
}