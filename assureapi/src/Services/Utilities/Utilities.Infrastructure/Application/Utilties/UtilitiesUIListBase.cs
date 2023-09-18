using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Db;
using System.Data;
using Claims.Common;
using Claims.Security;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   Base Class for List Type Forms
    /// </summary>
    public class UtilitiesUIListBase
    {
        /// <summary>
        /// Key Field
        /// </summary>
        private string m_sKeyField = "";

        /// <summary>
        /// Key Field Value
        /// </summary>
        private string m_sKeyFieldValue = "";

        /// <summary>
        /// Table Name
        /// </summary>
        private string m_sTableName = "";

        /// <summary>
        /// Radio Name
        /// </summary>
        private string m_sRadioName = "";

        /// <summary>
        /// Where Clause
        /// </summary>
        private string m_sWhereClause = "";

        /// <summary>
        /// Order By Clause
        /// </summary>
        private string m_sOrderByClause = "";

        /// <summary>
        /// Xml Document
        /// </summary>
        private XmlDocument m_objXmlDoc = null;

        /// <summary>
        /// Connection String
        /// </summary>
        private string m_sConnString = "";

        /// <summary>
        /// Client ID
        /// </summary>
        private int m_iClientId = 0;

        protected int pageSize = 0;

        protected int start = 0;

        protected string viewType = "";

        /// <summary>
        /// userLogin
        /// </summary>
        UserLogin m_oUserLogin = null;

        /// <summary>
        /// IConfiguration Service
        /// </summary>
        private IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        /// <summary>
        /// Internal Datafield List variable
        /// </summary>
        internal DataFieldList m_FieldList = new DataFieldList();

        /// <summary>
        /// Child array variable
        /// </summary>
        protected string[,] m_arrChild = new string[10, 5];
        ///
        /// <summary>
        /// Parameter listing
        /// </summary>

        protected System.Collections.Generic.Dictionary<string, string> dictParams = new System.Collections.Generic.Dictionary<string, string>();

        #region "Properties"

        /// <summary>
        /// TableName
        /// </summary>
        protected string TableName
        {
            get { return m_sTableName; }
            set { m_sTableName = value; }
        }

        /// <summary>
        /// KeyField
        /// </summary>
        protected string KeyField
        {
            get { return m_sKeyField; }
            set { m_sKeyField = value; }
        }

        /// <summary>
        /// KeyFieldValue
        /// </summary>
        protected string KeyFieldValue
        {
            get { return m_sKeyFieldValue; }
            set { m_sKeyFieldValue = value; }
        }

        /// <summary>
        /// RadioName
        /// </summary>
        protected string RadioName
        {
            get { return m_sRadioName; }
            set { m_sRadioName = value; }
        }

        /// <summary>
        /// WhereClause
        /// </summary>
        protected string WhereClause
        {
            get { return m_sWhereClause; }
            set { m_sWhereClause = value; }
        }

        /// <summary>
        /// OrderByClause
        /// </summary>
        protected string OrderByClause
        {
            get { return m_sOrderByClause; }
            set { m_sOrderByClause = value; }
        }

        /// <summary>
        /// XMLDoc
        /// </summary>
        protected XmlDocument XMLDoc
        {
            get { return m_objXmlDoc; }
            set { m_objXmlDoc = value; }
        }

        /// <summary>
        /// ConnectString
        /// </summary>
        public string ConnectString
        //internal string ConnectString
        {
            get { return m_sConnString; }
            set { m_sConnString = value; }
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
        /// For Getting User Login 
        /// </summary>
        /// <param name="p_sConnString"></param>
        /// <param name="p_iClientId"></param>
        /// <param name="p_oUserLogin"></param>
        internal UtilitiesUIListBase(string p_sConnString, int p_iClientId, UserLogin p_oUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)//RMA-47049
        {
            m_oUserLogin = p_oUserLogin;
            m_iClientId = p_iClientId;
            localConfig = configJson;
            connectionStrings = ConnectionStringKeys;
            Initialize();
        }


        /// <summary>
        /// Initialize
        /// </summary>
        protected void Initialize()
        {
            //this is an empty method
        }

        public UtilitiesUIListBase(UserLogin p_oUserLogin, int p_iClientId)
        {
            m_iClientId = p_iClientId;
            m_oUserLogin = p_oUserLogin;
            Initialize();
        }

        /// <summary>
        /// Add all obect Fields into the Field Collection from our Field List.
        /// </summary>
        /// <param name="p_sFields">Fields Collection</param>
        private protected virtual void InitFields(string[,] p_sFields)
        {
            for (int i = 0; i < p_sFields.GetLength(0); i++)
            {
                this.m_FieldList[p_sFields[i, 0]] = p_sFields[i, 1];
            }
        }

        /// <summary>
        /// FieldsToSelect
        /// </summary>
        /// <returns>string list</returns>
        private string FieldsToSelect()
        {
            string sFieldsToSelect = "";
            foreach (string key in m_FieldList.Keys)
            {
                if (m_FieldList[key].ToString() != m_sKeyField)   // don't include key field again since it is automatically included. Oracle doesn't like it appearing twice.
                {
                    sFieldsToSelect = (sFieldsToSelect == "") ? (m_FieldList[key].ToString()) : (sFieldsToSelect + "," + m_FieldList[key].ToString());
                }
            }
            return sFieldsToSelect;
        }

        /// <summary>
        /// Base Get Implementation
        /// </summary>
        protected virtual void Get()
        {
            DataSet objDs = null;
            XmlElement objLstRow = null;
            XmlElement objRowTxt = null;
            XmlNode objNode = null;
            XmlNodeList objNodLst = null;
            string sColumnName = string.Empty;
            LocalCache objCache = null;
            System.Text.StringBuilder sbSQL = null;
            try
            {
                objCache = new LocalCache(this.ConnectString, m_iClientId, localConfig, connectionStrings);
                sbSQL = new System.Text.StringBuilder();
                sbSQL.Append(String.Format("SELECT {0},{1} FROM {2}", m_sKeyField, FieldsToSelect(), m_sTableName));
                if (m_sWhereClause != null && m_sWhereClause != "")
                {
                    sbSQL.Append(string.Format(" WHERE {0}", m_sWhereClause));
                }
                if (string.IsNullOrEmpty(m_sOrderByClause) && m_sTableName == "WPA_AUTO_SET")
                {
                    m_sOrderByClause = "AUTO_NAME";
                }
                if (m_sOrderByClause != null && m_sOrderByClause != "")
                {
                    sbSQL.Append(string.Format(" ORDER BY {0}", m_sOrderByClause));
                }
                objDs = DbFactory.ExecuteDataSet(m_sConnString, sbSQL.ToString(), dictParams, m_iClientId);
                if (this.pageSize > 0 && this.start > 0 && string.IsNullOrEmpty(this.viewType))
                {
                    PagingSpecificData(objDs, ref objLstRow, ref objRowTxt, out objNode, out objNodLst, ref sColumnName, ref objCache);
                }
                else
                {
                    GetData(objDs, ref objLstRow, ref objRowTxt, out objNode, out objNodLst, ref sColumnName, ref objCache);
                }
            }
            finally
            {
                if (objDs != null)
                {
                    objDs.Dispose();
                    objDs = null;
                }
                if (objCache != null)
                {
                    objCache.Dispose();
                    objCache = null;
                }
                objLstRow = null;
                objRowTxt = null;
                objNode = null;
                objNodLst = null;
            }
        }

        private void GetData(DataSet objDs, ref XmlElement objLstRow, ref XmlElement objRowTxt, out XmlNode objNode, out XmlNodeList objNodLst, ref string sColumnName, ref LocalCache objCache)
        {
            objNode = m_objXmlDoc.SelectSingleNode("//*[name()='" + m_sRadioName + "']");
            objNodLst = objNode.ChildNodes.Item(0).ChildNodes;
            foreach (DataRow objRow in objDs.Tables[0].Rows)
            {
                objLstRow = m_objXmlDoc.CreateElement("listrow");
                for (int i = 0; i < objNodLst.Count - 1; i++)
                {
                    objRowTxt = GetObjRowTxt(ref objNodLst, ref objRowTxt, ref objCache, ref objLstRow, objRow, i);
                }
                sColumnName = (m_sKeyField.IndexOf('.') >= 0) ? ((m_sKeyField.ToString().Split('.'))[1].ToString()) : (m_sKeyField.ToString());
                objRowTxt = m_objXmlDoc.CreateElement("RowId");
                objRowTxt.InnerText = objRow[sColumnName].ToString();
                objLstRow.AppendChild(objRowTxt);
                objNode.AppendChild((XmlNode)objLstRow);
            }
        }

        private void PagingSpecificData(DataSet objDs, ref XmlElement objLstRow, ref XmlElement objRowTxt, out XmlNode objNode, out XmlNodeList objNodLst, ref string sColumnName, ref LocalCache objCache)
        {
            int totalRecords = objDs.Tables[0].Rows.Count;

            int iTotalPages = ((totalRecords - 1) / pageSize) + 1;

            int iRowStart = (start - 1) * pageSize;
            int iRowEnd = iRowStart + pageSize;
            if (iRowEnd > (totalRecords - 1))
            {
                iRowEnd = totalRecords;
            }

            objNode = m_objXmlDoc.SelectSingleNode("//*[name()='" + m_sRadioName + "']");
            objNodLst = objNode.ChildNodes.Item(0).ChildNodes;
            for (int r = iRowStart; r < iRowEnd; r++)
            {
                objLstRow = m_objXmlDoc.CreateElement("listrow");
                for (int i = 0; i < objNodLst.Count - 1; i++)
                {
                    objRowTxt = GetObjRowTxt(ref objNodLst, ref objRowTxt, ref objCache, ref objLstRow, objDs.Tables[0].Rows[r], i);
                }
                sColumnName = (m_sKeyField.IndexOf('.') >= 0) ? ((m_sKeyField.ToString().Split('.'))[1].ToString()) : (m_sKeyField.ToString());
                objRowTxt = m_objXmlDoc.CreateElement("RowId");
                objRowTxt.InnerText = objDs.Tables[0].Rows[r][sColumnName].ToString();
                objLstRow.AppendChild(objRowTxt);
                objNode.AppendChild((XmlNode)objLstRow);
            }

            XmlElement objPaging = m_objXmlDoc.CreateElement("Paging");
            XmlElement objrow = m_objXmlDoc.CreateElement("RowStart");
            objrow.InnerText = iRowStart.ToString();
            objPaging.AppendChild(objrow);
            XmlElement RowEnd = m_objXmlDoc.CreateElement("RowEnd");
            RowEnd.InnerText = iRowEnd.ToString();
            objPaging.AppendChild((XmlNode)RowEnd);
            XmlElement objtotalRecord = m_objXmlDoc.CreateElement("TotalRecords");
            objtotalRecord.InnerText = totalRecords.ToString();
            objPaging.AppendChild((XmlNode)objtotalRecord);
            XmlElement objpageSize = m_objXmlDoc.CreateElement("PageSize");
            objpageSize.InnerText = pageSize.ToString();
            objPaging.AppendChild((XmlNode)objpageSize);
            XmlElement objstart = m_objXmlDoc.CreateElement("PageNumber");
            objstart.InnerText = start.ToString();
            objPaging.AppendChild((XmlNode)objstart);
            XmlElement TotalPages = m_objXmlDoc.CreateElement("TotalPages");
            TotalPages.InnerText = iTotalPages.ToString();
            objPaging.AppendChild((XmlNode)TotalPages);
            objNode.AppendChild((XmlNode)objPaging);
        }

        private XmlElement GetObjRowTxt(ref XmlNodeList objNodLst, ref XmlElement objRowTxt, ref LocalCache objCache, ref XmlElement objLstRow, DataRow objRow, int i)
        {
            XmlElement objElm = null;
            string sShortCode = "";
            string sShortDesc = "";
            objElm = (XmlElement)objNodLst[i];
            objRowTxt = m_objXmlDoc.CreateElement(objNodLst[i].Name);
            if (m_FieldList.ContainsField(objElm.Name))
            {
                if (objNodLst[i].Attributes["type"] != null)
                {
                    if (objNodLst[i].Attributes["type"].Value.ToLower() == "date")
                    {
                        objRowTxt.InnerText = objRow[m_FieldList[objElm.Name].ToString()].ToString();
                        objRowTxt.InnerText = UTILITY.FormatDate(objRowTxt.InnerText, false, m_oUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                    }
                    else if (objNodLst[i].Attributes["type"].Value.ToLower() == "code")
                    {
                        objCache.GetCodeInfo(Conversion.ConvertStrToInteger(objRow[m_FieldList[objElm.Name].ToString()].ToString()), ref sShortCode, ref sShortDesc);
                        objRowTxt.InnerText = sShortCode + " " + sShortDesc;
                        objRowTxt.SetAttribute("codeid", objRow[m_FieldList[objElm.Name].ToString()].ToString());
                    }
                    else if (objNodLst[i].Attributes["type"].Value.ToLower() == "bool")
                    {
                        objRowTxt.InnerText = objRow[m_FieldList[objElm.Name].ToString()].ToString();
                        objRowTxt.InnerText = (objRowTxt.InnerText == "-1") ? ("Yes") : ("No");
                    }
                    else
                        objRowTxt.InnerText = objRow[m_FieldList[objElm.Name].ToString()].ToString();
                }
                else
                    objRowTxt.InnerText = objRow[m_FieldList[objElm.Name].ToString()].ToString();
            }
            objLstRow.AppendChild(objRowTxt);
            return objRowTxt;
        }

        /// <summary>
        /// Delete method
        /// </summary>
        /// <returns>boolean success</returns>
        protected virtual bool Delete()
        {
            DbConnection objConn = null;
            string sSQL = "";
            try
            {
                sSQL = String.Format("DELETE FROM {0} WHERE {1} = {2}", m_sTableName, m_sKeyField, m_sKeyFieldValue);
                if (m_sWhereClause != "")
                    sSQL += " AND " + m_sWhereClause;
                objConn = DbFactory.GetDbConnection(m_sConnString);
                objConn.Open();
                objConn.ExecuteNonQuery(sSQL);
                return true;
            }
            finally
            {
                if (objConn != null)
                {
                    objConn.Dispose();
                    objConn = null;
                }
            }
        }
    }
}