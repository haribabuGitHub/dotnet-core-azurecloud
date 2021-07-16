using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using System.Collections;
using Claims.Db;
using Claims.Common;
using System.Data;
using Claims.Models;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   Base Class for multiple List Type Forms
    /// </summary>
    public class UtilitiesMultiBase
    {
        private int m_iDsnId;

        /// <summary>
        /// Key Field
        /// </summary>
        internal string m_sKeyField;

        /// <summary>
        /// Table Name
        /// </summary>
        private string m_sTableName;

        /// <summary>
        /// XML Document
        /// </summary>
        private XmlDocument m_objXmlDoc;

        /// <summary>
        /// Connection String
        /// </summary>
        private string m_sConnString;

        /// <summary>
        /// Child Connection string
        /// </summary>
        private string m_sChildConnString;

        /// <summary>
        /// User Login Name
        /// </summary>
        private string m_sUserName;

        /// <summary>
        /// Internal Datafield List variable
        /// </summary>
        internal DataFieldList m_FieldList = new DataFieldList();

        /// <summary>
        /// Internal Key Datafield List variable
        /// </summary>
        internal DataFieldList m_KeyFieldList = new DataFieldList();

        /// <summary>
        /// Child array variable
        /// </summary>
        protected string[,] m_arrChild = new string[10, 5];

        /// <summary>
        /// Hash table collection
        /// </summary>
        internal Hashtable m_PropertyMap = new Hashtable();

        private int m_iClientId = 0;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        #region "Properties"

        protected int DsnId
        {
            get { return m_iDsnId; }
            set { m_iDsnId = value; }
        }

        /// <summary>
        /// Table name
        /// </summary>
        protected string TableName
        {
            get { return m_sTableName; }
            set { m_sTableName = value; }
        }

        /// <summary>
        /// Key field
        /// </summary>
        protected string KeyField
        {
            get { return m_sKeyField; }
            set { m_sKeyField = value; }
        }

        /// <summary>
        /// XMl Doc
        /// </summary>
        protected XmlDocument XMLDoc
        {
            get { return m_objXmlDoc; }
            set { m_objXmlDoc = value; }
        }

        /// <summary>
        /// Connection String
        /// </summary>
        internal string ConnectString
        {
            get { return m_sConnString; }
            set { m_sConnString = value; }
        }

        /// <summary>
        /// Child Connection String
        /// </summary>
        internal string ChildConnectString
        {
            get { return m_sChildConnString; }
            set { m_sChildConnString = value; }
        }

        /// <summary>
        /// Child Array
        /// </summary>
        protected string[,] ChildArray
        {
            set { m_arrChild = value; }
        }

        #endregion

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_sConnString"></param>
        internal UtilitiesMultiBase(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_iClientId = p_iClientId;
            connectionStrings = ConnectionStringKeys;
            Initialize();
        }

        /// <summary>
        /// Over Loaded Constructor
        /// </summary>
        /// <param name="p_sUserName">User name</param>
        /// <param name="p_sPassword">password</param>
        /// <param name="p_sDatabaseName">Database Name</param>
        internal UtilitiesMultiBase(string p_sUserName, string p_sPassword, string p_sDatabaseName, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_iClientId = p_iClientId;
            connectionStrings = ConnectionStringKeys;
            Initialize();
        }


        internal UtilitiesMultiBase(string p_sConnString, string p_sUserName, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_iClientId = p_iClientId;
            m_sUserName = p_sUserName;
            connectionStrings = ConnectionStringKeys;
            Initialize();
        }

        /// <summary>
        /// Initialize
        /// </summary>
        protected void Initialize()
        {
            // this is empty
        }

        /// <summary>
        /// Add all obect Fields into the Field Collection from our Field List.
        /// </summary>
        /// <param name="p_sFields">array of fields</param>
        private protected virtual void InitFields(string[,] p_sFields)
        {
            for (int i = 0; i < p_sFields.GetLength(0); i++)
            {

                this.m_FieldList[p_sFields[i, 0]] = p_sFields[i, 1];
            }
        }

        /// <summary>
        /// Add all object Key Fields into the Field Collection from our Field List.
        /// </summary>
        /// <param name="p_sFields"></param>
        private protected virtual void InitKeyFields(string[,] p_sFields)
        {
            for (int i = 0; i < p_sFields.GetLength(0); i++)
            {
                this.m_KeyFieldList[p_sFields[i, 0]] = p_sFields[i, 1];
            }
        }

        /// <summary>
        /// Base Save implementation
        /// </summary>
        /// <param name="p_bIsDelete">boolean for whether deletion should be performed before saving</param>
        protected virtual void Save(bool p_bIsDelete)
        {
            XmlNodeList objXmlNodeList = null;
            DbConnection objConn = null;
            DataFieldList objXMLEleList = new DataFieldList();
            DbWriter writer = null;
            System.Collections.Generic.Dictionary<string, string> dictParams = new System.Collections.Generic.Dictionary<string, string>();
            try
            {
                if (!ValidateXml())
                    throw new Exception("Unable to validate the Input XML");

                objXmlNodeList = m_objXmlDoc.GetElementsByTagName("control");
                foreach (XmlElement objElm in objXmlNodeList)
                {
                    if (objElm.GetAttribute("type").ToLower() == "code")
                        objXMLEleList[objElm.GetAttribute("name")] = Conversion.ConvertStrToInteger(objElm.GetAttribute("codeid"));
                    else
                        objXMLEleList[objElm.GetAttribute("name")] = objElm.InnerText;
                }
                objConn = DbFactory.GetDbConnection(m_sConnString);
                writer = DbFactory.GetDbWriter(objConn);
                foreach (string sName in m_FieldList.Keys)
                {
                    if (m_FieldList[sName].ToString() == m_sKeyField && objXMLEleList[sName].ToString() != "")
                    {
                        SaveXMLEleList(p_bIsDelete, ref objXMLEleList, ref writer, sName);
                        SaveReset(ref writer);
                    }
                }
            }
            finally
            {
                if (objConn != null)
                    objConn.Dispose();
            }
        }

        private void SaveXMLEleList(bool p_bIsDelete, ref DataFieldList objXMLEleList, ref DbWriter writer, string sName)
        {
            string sSQL = string.Empty;
            System.Collections.Generic.Dictionary<string, string> dictParams = new System.Collections.Generic.Dictionary<string, string>();
            if (p_bIsDelete)
            {
                sSQL = string.Format("DELETE FROM {0} WHERE {1} = {2}", m_sTableName, m_sKeyField, "~m_sKeyFieldValue~");
                dictParams.Add("m_sKeyFieldValue", objXMLEleList[sName].ToString());
                DbFactory.ExecuteNonQuery(m_sConnString, sSQL, dictParams);
                dictParams.Clear();
                SaveAndAdd(ref objXMLEleList, ref writer, sName);
            }
            else
            {
                if (!String.IsNullOrEmpty(Conversion.ConvertObjToStr(m_KeyFieldList[objXMLEleList[sName].ToString()])))
                {
                    string[] arrColumnValues = Conversion.ConvertObjToStr(m_KeyFieldList[objXMLEleList[sName].ToString()]).Split(',');
                    for (int i = 0; i < arrColumnValues.Length; i++)
                    {
                        writer.Fields.Add(m_FieldList[arrColumnValues[i].ToString()].ToString(), objXMLEleList[arrColumnValues[i].ToString()].ToString());
                    }
                }
                if (writer.Fields.Count > 0)
                {

                    writer.Where.Add(string.Format(" {0} = '{1}'", m_sKeyField, objXMLEleList[sName].ToString()));
                }
            }
        }

        private void SaveReset(ref DbWriter writer)
        {
            writer.Tables.Add(this.m_sTableName);
            for (int i = 0; i < writer.Fields.Count; i++)
            {
                if (writer.Fields[i].Name.ToUpper() == "USER_ID")
                {
                    if (writer.Fields[i].Value.ToString() == "0")
                    {
                        writer.Reset(true);
                    }
                    else
                    {
                        writer.Execute();
                    }
                }
            }
            writer.Reset(true);
        }

        private void SaveAndAdd(ref DataFieldList objXMLEleList, ref DbWriter writer, string sName)
        {
            if (!String.IsNullOrEmpty(Conversion.ConvertObjToStr(m_KeyFieldList[objXMLEleList[sName].ToString()])))
            {
                string[] arrColumnValues = Conversion.ConvertObjToStr(m_KeyFieldList[objXMLEleList[sName].ToString()]).Split(',');

                for (int i = 0; i < arrColumnValues.Length; i++)
                {
                    writer.Fields.Add(m_FieldList[arrColumnValues[i].ToString()].ToString(), objXMLEleList[arrColumnValues[i].ToString()].ToString());

                }
            }
            if (writer.Fields.Count > 0 && m_sUserName != "")
            {
                writer.Fields.Add("UPDATED_BY_USER", m_sUserName);
                writer.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
            }
        }

        /// <summary>
        /// base get implementation
        /// </summary>
        protected virtual void Get()
        {
            DataSet objDataSet = null;
            string sSQL = string.Empty;

            try
            {
                sSQL = String.Format("SELECT * FROM {0}", m_sTableName);
                objDataSet = DbFactory.GetDataSet(m_sConnString, sSQL, m_iClientId);
                foreach (DataRow objDataRow in objDataSet.Tables[0].Rows)
                {
                    string sColumnNames = "";
                    sColumnNames = (m_KeyFieldList[objDataRow[m_sKeyField].ToString()] != null) ? (m_KeyFieldList[objDataRow[m_sKeyField].ToString()].ToString()) : "0";
                    if (sColumnNames != null && sColumnNames != "0")
                    {
                        GetInnerText(sColumnNames, objDataRow);
                    }
                }
                if (m_sChildConnString != "")
                    LoadChildXml(m_sChildConnString);
            }
            finally
            {
                if (objDataSet != null)
                    objDataSet.Dispose();
            }
        }

        private void GetInnerText(string sColumnNames, DataRow objDataRow)
        {
            XmlNodeList objNodeList = null;
            string[] arrColumns = sColumnNames.Split(',');
            for (int i = 0; i < arrColumns.Length; i++)
            {
                objNodeList = m_objXmlDoc.GetElementsByTagName("control");
                foreach (XmlElement objXmlElement in objNodeList)
                {
                    if (objXmlElement.GetAttribute("name") == arrColumns[i].ToString().Trim())
                    {
                        if (objXmlElement.GetAttribute("type") == "code")
                        {
                            objXmlElement.InnerText = UTILITY.GetUser(Conversion.ConvertStrToInteger(objDataRow[m_FieldList[arrColumns[i].ToString()].ToString()].ToString()), m_iDsnId.ToString(), connectionStrings.RMXSecurity, m_iClientId);
                            objXmlElement.SetAttribute("codeid", objDataRow[m_FieldList[arrColumns[i].ToString()].ToString()].ToString());
                        }
                        else
                            objXmlElement.InnerText = objDataRow[m_FieldList[arrColumns[i].ToString()].ToString()].ToString();
                    }
                }
            }
        }

        /// <summary>
        /// validates the input xml
        /// </summary>
        /// <returns>boolean for success/failure</returns>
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
                    if (bFound == false)
                        return false;

                    bFound = false;
                }
                return true;
            }
            finally
            {
                if (objNodeList != null)
                    objNodeList = null;
            }
        }

        /// <summary>
        /// Loads XML for combobox from the child array
        /// </summary>
        /// <param name="p_sConString">Connection string</param>
        private void LoadChildXml(string p_sConString)
        {
            XmlNodeList objNodeList = null;
            XmlElement objNewElm = null;
            DataSet objDs = null;
            try
            {
                for (int i = 0; i < m_arrChild.GetLength(0); i++)
                {
                    objNodeList = m_objXmlDoc.GetElementsByTagName("control");
                    foreach (XmlElement objElm in objNodeList)
                    {
                        if (objElm.GetAttribute("name") == m_arrChild[i, 0])
                        {
                            LoadChildXmlColumnName(objElm, ref objDs, ref objNewElm, p_sConString, i);
                        }
                    }
                }
            }
            finally
            {
                objNodeList = null;
                objNewElm = null;
                if (objDs != null)
                    objDs.Dispose();
            }
        }

        private void LoadChildXmlColumnName(XmlElement objElm, ref DataSet objDs, ref XmlElement objNewElm, string p_sConString, int i)
        {
            string sSQL = string.Empty;
            string sColumnName = string.Empty;
            string sValue = objElm.InnerText;
            objElm.InnerText = "";
            sSQL = String.Format("SELECT {0} , {1} FROM {2} WHERE {3}", m_arrChild[i, 1], m_arrChild[i, 5], m_arrChild[i, 3], m_arrChild[i, 4]);
            objDs = DbFactory.GetDataSet(p_sConString, sSQL, m_iClientId);
            objNewElm = XMLDoc.CreateElement("option");
            objNewElm.SetAttribute("value", "0");
            objNewElm.InnerText = "";
            objElm.AppendChild(objNewElm);
            foreach (DataRow objRow in objDs.Tables[0].Rows)
            {
                if (m_arrChild[i, 2].ToString().IndexOf('.') >= 0)
                    sColumnName = (m_arrChild[i, 2].Split('.'))[1].ToString();
                else
                    sColumnName = m_arrChild[i, 2].ToString();
                string sDesc = DbRow.GetStringField(objRow, sColumnName).ToLower();
                if (m_arrChild[i, 1].ToString().IndexOf('.') >= 0)
                    sColumnName = (m_arrChild[i, 1].Split('.'))[1].ToString();
                else
                    sColumnName = m_arrChild[i, 1].ToString();
                long lValue = DbRow.GetLngField(objRow, sColumnName);
                if (lValue == 0)
                    sDesc = "None";
                objNewElm = XMLDoc.CreateElement("option");
                objNewElm.SetAttribute("value", lValue.ToString());
                objNewElm.InnerText = sDesc;
                if (sValue == lValue.ToString())
                {
                    objNewElm.SetAttribute("selected", "1");
                    objNewElm.SetAttribute("codeid", lValue.ToString());
                }
                objElm.AppendChild(objNewElm);
            }
        }
    }
}
