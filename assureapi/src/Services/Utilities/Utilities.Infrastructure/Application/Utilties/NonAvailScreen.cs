namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using Microsoft.Extensions.Configuration;
    using System.Xml;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Db;
    using System.Collections.Generic;
    using System.Text;
    using Claims.Models;

    /// <summary>
    ///Purpose :   NonAvailScreen form
    /// </summary>
    public class NonAvailScreen : UtilitiesUIBase
    {
        /// <summary>
        /// Database fields mapping string array
        /// </summary>
        private readonly string[,] arrFields = {
			{"NonAvailGrid", "ROW_ID"},
            {"AdjusterEID","ENTITY_ID"},
			{"StartDateTime","ENTITY_NON_AVL_START"},
			{"EndDateTime","ENTITY_NON_AVL_END"}
          };
        

        private readonly int m_iClientId = 0;

        
        /// <summary>
        /// Default constructor with connection string
        /// </summary>
        /// <param name="p_sConnString">Connection String</param>        
        public NonAvailScreen( string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) 
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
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
            try
            {
                XMLDoc = p_objXmlDocument;
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RowID']");

                if (objElm != null && objElm.InnerText != "")
                {
                    string strRowID = objElm.InnerText;
                    string sSQL = String.Format("SELECT * FROM ENTITY_NON_AVL WHERE ROW_ID = {0}", "~ROW_ID~");
                    Dictionary<string, object> dictParams = new Dictionary<string, object>
                    {
                        { "ROW_ID", strRowID }
                    };

                    using DbReader objDbReader = DbFactory.ExecuteReader(ConnectString, sSQL, dictParams);
                    if (objDbReader.Read())
                    {
                        string sValueStartDate = objDbReader["ENTITY_NON_AVL_START"].ToString();
                        string sValueEndDate = objDbReader["ENTITY_NON_AVL_END"].ToString();

                        SetDateTimeElement(p_objXmlDocument, sValueStartDate, sValueEndDate);
                    }
                }                
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("NAGetError", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Set Date Time Attribute Values
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        /// <param name="sValueStartDate"></param>
        /// <param name="sValueEndDate"></param>
        public static void SetDateTimeElement(XmlDocument p_objXmlDocument,string sValueStartDate, string sValueEndDate)
        {
            XmlElement objElm;
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='sDate']");
            if (objElm != null)
                objElm.InnerText = Conversion.ToDate(sValueStartDate.Substring(0, 8).ToString()).ToShortDateString();
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='sTime']");
            if (objElm != null)
                objElm.InnerText = Conversion.GetTime(sValueStartDate.Substring(8).ToString()).ToString();

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='eDate']");
            if (objElm != null)
                objElm.InnerText = Conversion.ToDate(sValueEndDate.Substring(0, 8).ToString()).ToShortDateString();
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='eTime']");
            if (objElm != null)
                objElm.InnerText = Conversion.GetTime(sValueEndDate.Substring(8).ToString()).ToString();
        }

        /// <summary>
        /// Deletes a particular record
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document</param>
        /// <returns>next record if any</returns>
        public XmlDocument Delete(XmlDocument p_objXmlDocument)
        {
            XMLDoc = p_objXmlDocument;

            try
            {
                base.Delete();
                return XMLDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("NADeleteError", m_iClientId), p_objEx);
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
            DbConnection objConn = null;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            XmlElement objElm;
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

                DateTime dtmStart = Conversion.ToDate(Conversion.GetDate(sStartDate) + Conversion.GetTime(sStartTime));
                DateTime dtmEnd = Conversion.ToDate(Conversion.GetDate(sEndDate) + Conversion.GetTime(sEndTime));
                if (dtmEnd < dtmStart)
                {
                    throw new RMAppException(Globalization.GetString("NAStartEndError", m_iClientId));
                }
                objConn = DbFactory.GetDbConnection(ConnectString);
                objConn.Open();


                DbCommand objCmd = objConn.CreateCommand();
                if (!dictParams.ContainsKey("ROW_ID"))
                    dictParams.Add("ROW_ID", sRowId);
                if (sRowId != "")
                {

                    string sSQL = string.Format("DELETE FROM ENTITY_NON_AVL WHERE ROW_ID ={0}", "~ROW_ID~");
                    DbFactory.ExecuteNonQuery(ConnectString, sSQL, dictParams);
                    objCmd.Parameters.Clear();
                }

                long lngRowID = Claims.Common.Utilities.GetNextUID(ConnectString, "ENTITY_NON_AVL", m_iClientId);


                StringBuilder strSQL = new StringBuilder();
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
                objConn?.Dispose();
            }
        }


    }
}
