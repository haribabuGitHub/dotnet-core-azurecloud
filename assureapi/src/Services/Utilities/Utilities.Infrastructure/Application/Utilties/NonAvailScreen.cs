using System;using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Db;
using System.Data;
using System.Collections.Generic;
using System.Text;
using Claims.Models;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   NonAvailScreen form
    /// </summary>
    public class NonAvailScreen : UtilitiesUIBase
    {
        /// <summary>
        /// Database fields mapping string array
        /// </summary>
        private string[,] arrFields = {
			{"NonAvailGrid", "ROW_ID"},
            {"AdjusterEID","ENTITY_ID"},
			{"StartDateTime","ENTITY_NON_AVL_START"},
			{"EndDateTime","ENTITY_NON_AVL_END"}
          };
        
        private string DsnName = "";
        private string m_Password = "";
        private string m_UserName = "";
        private int m_iClientId = 0;
        private string m_LangCode = string.Empty;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;
        
        /// <summary>
        /// Default constructor with connection string
        /// </summary>
        /// <param name="p_sConnString">Connection String</param>        
        public NonAvailScreen(string p_UserName, string p_Password, string p_sDatabaseName, string p_sConnString, int p_iClientId, string p_LangCode, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) // rgulati9
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
        {
            m_UserName = p_UserName;
            m_Password = p_Password;
            DsnName = p_sDatabaseName;
            ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
            m_LangCode = p_LangCode;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }

        /// <summary>
        /// Initialize the variables and properties
        /// </summary>
        new private void Initialize()
        {
            TableName = "ENTITY_NON_AVL";
            KeyField = "ROW_ID";
            base.InitFields(arrFields);
            base.Initialize();
        }

        /// <summary>
        /// Ge the structure for a new record
        /// </summary>
        /// <param name="p_objXMLDocument">XML Doc</param>
        /// <returns>Xmldocument with structure</returns>
        public XmlDocument New(XmlDocument p_objXMLDocument)
        {
            try
            {
                return p_objXMLDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("NewError", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Get the data for a particular id
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document</param>
        /// <returns>xml data and structure</returns>
        public XmlDocument Get(XmlDocument p_objXmlDocument)
        {
            XmlElement objElm;
            string sSQL = "";
            DbConnection objConn = null;
            DbReader objDbReader = null;

            string sValue = "";
            string strRowID = string.Empty;
            try
            {
                XMLDoc = p_objXmlDocument;
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RowID']");
                if (objElm != null)
                    strRowID = objElm.InnerText;
                if (strRowID != "")
                {
                    
                    sSQL = String.Format("SELECT * FROM ENTITY_NON_AVL WHERE ROW_ID = {0}","~ROW_ID~");

                    Dictionary<string, object> dictParams = new Dictionary<string, object>();
                    dictParams.Add("ROW_ID", strRowID);

                    objConn = DbFactory.GetDbConnection(ConnectString);
                    objConn.Open();
                    objDbReader = DbFactory.ExecuteReader(ConnectString, sSQL, dictParams);

                    if (objDbReader != null)
                    {
                        if (objDbReader.Read())
                        {
                            sValue = objDbReader["ENTITY_NON_AVL_START"].ToString();
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='sDate']");
                            if (objElm != null)
                                objElm.InnerText = Conversion.ToDate(sValue.Substring(0, 8).ToString()).ToShortDateString();
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='sTime']");
                            if (objElm != null)
                                objElm.InnerText = Conversion.GetTime(sValue.Substring(8).ToString()).ToString();

                            sValue = objDbReader["ENTITY_NON_AVL_END"].ToString();
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='eDate']");
                            if (objElm != null)
                                objElm.InnerText = Conversion.ToDate(sValue.Substring(0, 8).ToString()).ToShortDateString();
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='eTime']");
                            if (objElm != null)
                                objElm.InnerText = Conversion.GetTime(sValue.Substring(8).ToString()).ToString();
                        }
                        objDbReader.Close();
                    }
                    objConn.Dispose();

                }
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("NAGetError", m_iClientId), p_objEx);
            }
            finally
            {
                objElm = null;
                if (objDbReader != null)
                {
                    objDbReader.Close();
                    objDbReader.Dispose();
                }
                if (objConn != null)
                {
                    objConn.Dispose();
                    objConn = null;
                }
            }

        }

        /// <summary>
        /// Deletes a particular record
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document</param>
        /// <returns>next record if any</returns>
        public XmlDocument Delete(XmlDocument p_objXmlDocument)
        {
            XMLDoc = p_objXmlDocument;
            AdjusterScreen objAdjScreen = new AdjusterScreen(m_UserName, m_Password, DsnName, ConnectString, m_iClientId, m_LangCode, configKeys, connectionStrings);  
            XmlElement objElm = null;
            try
            {
                base.Delete();
                objElm = (XmlElement)XMLDoc.SelectSingleNode("//control[@name='blnPostBack']");
                if (objElm != null)
                    objElm.SetAttribute("value", "No");
                XMLDoc = objAdjScreen.ReloadNonAvailPlan(XMLDoc);
                return XMLDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("NADeleteError", m_iClientId), p_objEx);
            }
            finally
            {
                objElm = null;
                objAdjScreen = null;
            }
        }

        /// <summary>
        /// Saves the current record
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document with data to save it</param>
        /// <returns>Saved data alogn with its xml structure</returns>
        public XmlDocument Save(XmlDocument p_objXmlDocument)
        {
            string sAdjID = "";
            string sRowId = "";
            string sStartDate = "";
            string sStartTime = "";
            string sEndDate = "";
            string sEndTime = "";
            DateTime dtmStart = new DateTime();
            DateTime dtmEnd = new DateTime();
            string sSQL = "";
            XmlElement objElm = null;
            DbConnection objConn = null;

            
            StringBuilder strSQL = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            DbCommand objCmd = null;
            
            try
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='AdjusterID']");
                if (objElm != null)
                    sAdjID = objElm.InnerText;

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RowID']");
                if (objElm != null)
                    sRowId = objElm.InnerText;

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='sDate']");
                if (objElm != null)
                    sStartDate = objElm.InnerText;
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='sTime']");
                if (objElm != null)
                    sStartTime = objElm.InnerText;
                if (sStartTime == "")
                {
                    sStartTime = "00:00:00";
                }

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='eDate']");
                if (objElm != null)
                    sEndDate = objElm.InnerText;
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='eTime']");
                if (objElm != null)
                    sEndTime = objElm.InnerText;
                if (sEndTime == "")
                {
                    sEndTime = "23:59:00";
                }

                dtmStart = Conversion.ToDate(Conversion.GetDate(sStartDate) + Conversion.GetTime(sStartTime));
                dtmEnd = Conversion.ToDate(Conversion.GetDate(sEndDate) + Conversion.GetTime(sEndTime));
                objConn = DbFactory.GetDbConnection(ConnectString);
                objConn.Open();

                
                objCmd = objConn.CreateCommand();
                
                if (!dictParams.ContainsKey("ROW_ID"))
                    dictParams.Add("ROW_ID", sRowId);
                if (sRowId != "")
                { 
                    
                    sSQL = string.Format("DELETE FROM ENTITY_NON_AVL WHERE ROW_ID ={0}", "~ROW_ID~");
                    DbFactory.ExecuteNonQuery(ConnectString, sSQL, dictParams);
                    objCmd.Parameters.Clear();
                }

                long lngRowID = Claims.Common.Utilities.GetNextUID(ConnectString, "ENTITY_NON_AVL", m_iClientId);

                
                strSQL = new StringBuilder();
                strSQL.Append("INSERT INTO ENTITY_NON_AVL(ROW_ID,ENTITY_ID,ENTITY_NON_AVL_START,ENTITY_NON_AVL_END)");
                strSQL.Append(string.Format(" VALUES ( {0},{1},{2},{3} )", "~ENTITY_ROW_ID~", "~ENTITY_ID~", "~ENTITY_NON_AVL_START~", "~ENTITY_NON_AVL_END~"));
                objCmd.CommandText = strSQL.ToString();

                dictParams.Clear();
                dictParams.Add("ENTITY_ROW_ID", lngRowID);
                dictParams.Add("ENTITY_ID", sAdjID);
                dictParams.Add("ENTITY_NON_AVL_START", Conversion.ToDbDateTime(dtmStart));
                dictParams.Add("ENTITY_NON_AVL_END", Conversion.ToDbDateTime(dtmEnd));
                string strSqlTemp = null;
                strSqlTemp = string.Format("INSERT INTO ENTITY_NON_AVL(ROW_ID,ENTITY_ID,ENTITY_NON_AVL_START,ENTITY_NON_AVL_END) VALUES ( {0},{1},{2},{3} )", lngRowID, Convert.ToInt32(sAdjID), Conversion.ToDbDateTime(dtmStart), Conversion.ToDbDateTime(dtmEnd));
                DbFactory.ExecuteNonQuery(ConnectString, strSqlTemp);
                objCmd.Parameters.Clear();
                return p_objXmlDocument; 
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("NASaveError", m_iClientId), p_objEx);
            }
            finally
            {
                objElm = null;
                if (objConn != null)
                {
                    objConn.Dispose();
                    objConn = null;
                }
            }
        }


    }
}
