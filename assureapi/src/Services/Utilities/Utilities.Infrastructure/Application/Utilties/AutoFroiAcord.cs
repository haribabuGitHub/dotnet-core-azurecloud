using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Settings;
using System;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;
using System.Xml;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;
using System.Collections.Generic;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    public class AutoFroiAcord : UtilitiesBase
    {

        /// <summary>
        /// Two dimensional array for the fields mapping
        /// </summary>
        private readonly string[,] arrFields = {
                {"RowId","ROW_ID"},
                {"Adjusters","ADJUSTERS"},
                {"EmailFrom","EMAILFROIACORDFROM"},
            };

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        readonly int m_iClientId = 0;
        public AutoFroiAcord(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
        {
            localConfig = configJson;
            connectionStrings = ConnectionStringKeys;
            ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
            this.Initialize();
        }

        public AutoFroiAcord(string p_sConnString, string p_sUserName, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_sUserName, p_iClientId, configJson, ConnectionStringKeys)
        {
            localConfig = configJson;
            connectionStrings = ConnectionStringKeys;
            ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
            this.Initialize();
        }

        /// <summary>
        /// Initialize the variables
        /// </summary>
        new private void Initialize()
        {
            TableName = "EMAIL_FROI_ACORD";
            KeyField = "ROW_ID";
            base.InitFields(arrFields);
            base.Initialize();
        }

        /// <summary>
        /// Get method returns the data
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml structure document</param>
        /// <returns>Xml Document with Data</returns>
        /// <summary>            
        /// <param name="p_objXmlDocument">Input xml document with form structure</param>
        /// <returns>Xml document with data and structure</returns>            

        public XmlDocument Get(XmlDocument p_objDoc)
        {
            LocalCache objCache = null;
            DbReader objReader = null;
            XmlDocument objXmlDocument = null;
            try
            {
                DbConnection objCon;
                using (objCon = DbFactory.GetDbConnection(ConnectString))
                {
                    objCon.Open();
                    objCache = new LocalCache(ConnectString, m_iClientId, localConfig, connectionStrings);
                    int iTableId = objCache.GetTableId("ADJUSTERS");
                    SysSettings objSettings = new SysSettings(ConnectString, m_iClientId, localConfig, connectionStrings);
                    objXmlDocument = new XmlDocument();
                    string SbSql = GetXML();
                    objXmlDocument.LoadXml(SbSql);
                    DataSet objDS = DbFactory.GetDataSet(ConnectString, "SELECT EMAILFROIACORDFROM, USE_CUS_FLD_FROI_FLAG, USE_CUS_FLD_ACORD_FLAG FROM EMAIL_FROI_ACORD", m_iClientId);
                    objXmlDocument = SetData(objDS, objXmlDocument, "EmailFrom", "EMAILFROIACORDFROM");
                    objXmlDocument = SetData(objDS, objXmlDocument, "chkEmailFroi", "USE_CUS_FLD_FROI_FLAG");
                    objXmlDocument = SetData(objDS, objXmlDocument, "chkEmailAcord", "USE_CUS_FLD_ACORD_FLAG");
                    XmlNode objNode = objXmlDocument.SelectSingleNode("//control[@name='ExcAdjusters']");
                    XmlNode objIncNode = objXmlDocument.SelectSingleNode("//control[@name='IncAdjusters']");
                    StringBuilder sbSql = new StringBuilder();
                    sbSql.Append("SELECT ADJUSTER_EID FROM ADJUSTER_FROI_ACORD,EMAIL_FROI_ACORD WHERE ADJUSTER_FROI_ACORD.ROW_ID = EMAIL_FROI_ACORD.ROW_ID");
                    objDS = DbFactory.GetDataSet(ConnectString, sbSql.ToString(), m_iClientId);
                    List<string> adjusterList = new List<string>();
                    foreach (DataRow dr in objDS.Tables[0].Rows)
                    {
                        adjusterList.Add(Conversion.ConvertObjToStr(dr["ADJUSTER_EID"]));
                    }

                    string sAdjusterList = $",{string.Join(',', adjusterList)},";
                    sbSql = new StringBuilder();
                    if (objSettings.UseEntityRole)
                    {
                        sbSql.Append("SELECT FIRST_NAME, LAST_NAME, ENTITY_ID FROM ENTITY WHERE   DELETED_FLAG <> -1 AND ENTITY_ID IN (SELECT DISTINCT ADJUSTER_EID FROM CLAIM_ADJUSTER) " + " ORDER BY LAST_NAME");
                    }
                    else
                    {
                        sbSql.Append("SELECT FIRST_NAME, LAST_NAME, ENTITY_ID FROM ENTITY WHERE ENTITY_TABLE_ID = " + iTableId + "AND DELETED_FLAG <> -1" + " ORDER BY LAST_NAME");
                    }
                    objDS = DbFactory.GetDataSet(ConnectString, sbSql.ToString(), m_iClientId);
                    foreach (DataRow dr in objDS.Tables[0].Rows)
                    {
                        if (sAdjusterList.Contains("," + (Conversion.ConvertObjToStr(dr["ENTITY_ID"])) + ","))
                        {
                            XmlElement objIncElement = objXmlDocument.CreateElement("option");
                            objIncElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["ENTITY_ID"]));
                            objIncElement.InnerText = Conversion.ConvertObjToStr(dr["LAST_NAME"]) + "," + Conversion.ConvertObjToStr(dr["FIRST_NAME"]);
                            objIncNode.AppendChild(objIncElement);
                        }
                        else
                        {
                            XmlElement objElement = objXmlDocument.CreateElement("option");
                            objElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["ENTITY_ID"]));
                            objElement.InnerText = Conversion.ConvertObjToStr(dr["LAST_NAME"]) + "," + Conversion.ConvertObjToStr(dr["FIRST_NAME"]);
                            objNode.AppendChild(objElement);
                        }
                    }
                    objCon.Close();
                }

                return objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("AutoFroiAcord.Get.Error", m_iClientId), p_objEx);
            }
            finally
            {
                if (objCache != null)
                    objCache.Dispose();
                if (objReader != null)
                {
                    objReader.Dispose();
                }

            }
        }

        public string GetXML()
        {
            StringBuilder sbSql = new StringBuilder();
            sbSql.Append("<Adjuster>");
            sbSql.Append("<control name='ExcAdjusters' type='combobox' title='Excluded Adjusters:'> </control>");
            sbSql.Append("<control name='IncAdjusters' type='combobox' title='Included Adjusters:'> </control>");
            sbSql.Append("<control name='EmailFrom' type='text' title='Sender Email Address'/>");

            sbSql.Append("<control name='chkEmailAcord' type='checkbox' title='chk Email Acord'/>");
            sbSql.Append("<control name='chkEmailFroi' type='checkbox' title='chk Email Froi'/>");

            sbSql.Append("</Adjuster>");

            return sbSql.ToString();

        }

        /// <summary>
        /// set the data on XML
        /// </summary>
        /// <param name="objDS"></param>
        /// <param name="objXmlDocument"></param>
        /// <param name="node"></param>
        /// <param name="column"></param>
        /// <returns></returns>
        public XmlDocument SetData(DataSet objDS, XmlDocument objXmlDocument, string node, string column)
        {
            XmlNode objNode = objXmlDocument.SelectSingleNode("//control[@name=" + node + "]");
            if (objNode != null)
            {
                if (node.Equals("EmailFrom"))
                {
                    objNode.InnerText = objDS.Tables[0].Rows.Count > 0 ? objDS.Tables[0].Rows[0][column].ToString() : "0";
                }
                else
                {
                    if (objDS.Tables[0].Rows.Count > 0)
                    {
                        objNode.InnerText = (objDS.Tables[0].Rows[0][column].ToString() == "-1") ? "True" : "False";
                    }
                    else
                    {
                        objNode.InnerText = "False";
                    }

                }
            }

            return objXmlDocument;
        }
        /// <summary>
        /// Saves the xml document with data and the form structure
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document with data</param>
        /// <returns>Saved data</returns>
        public XmlDocument Save(XmlDocument p_objXmlDocument)
        {
            XmlElement objAdjElm = null;
            string[] sAdjusterList;
            try
            {

                XMLDoc = p_objXmlDocument;
                StringBuilder sbSQL = new StringBuilder();
                DbConnection objCon;
                using (objCon = DbFactory.GetDbConnection(ConnectString))
                {

                    objCon.Open();
                    XmlElement objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='EmailFrom']");
                    XmlElement objElmAcord = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='chkEmailAcord']");
                    XmlElement objElmFroi = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='chkEmailFroi']");
                    objAdjElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='IncAdjusters']");

                    int iRowID = Claims.Common.Conversion.ConvertObjToInt(objCon.ExecuteScalar("SELECT ROW_ID FROM EMAIL_FROI_ACORD"), m_iClientId);
                    if (iRowID == 0)
                    {
                        sbSQL.Append(string.Format("INSERT INTO EMAIL_FROI_ACORD (ROW_ID,EMAILFROIACORDFROM,ADJUSTERS,USE_CUS_FLD_ACORD_FLAG,USE_CUS_FLD_FROI_FLAG) VALUES(1,{0},'1',{1},{2})", "~EMAIL_FROI_ACORD_FROM~", "~USE_CUS_FLD_ACORD_FLAG~", "~USE_CUS_FLD_FROI_FLAG~"));
                        SaveNode(iRowID, sbSQL.ToString(), objElm, objElmAcord, objElmFroi);
                    }
                    else
                    {
                        sbSQL.Append(string.Format("UPDATE EMAIL_FROI_ACORD SET EMAILFROIACORDFROM ={0}", "~EMAIL_FROI_ACORD_FROM~"));

                        if (objElm != null && objElmAcord != null && objElmFroi != null)
                        {
                            sbSQL.Append(", ADJUSTERS='1' ");

                            string sql = objElmAcord.InnerText.Equals("True", StringComparison.CurrentCultureIgnoreCase) ? ",USE_CUS_FLD_ACORD_FLAG=-1" : ",USE_CUS_FLD_ACORD_FLAG=0";
                            sbSQL.Append(sql);

                            sql = objElmFroi.InnerText.Equals("True", StringComparison.CurrentCultureIgnoreCase) ? ",USE_CUS_FLD_FROI_FLAG=-1" : ",USE_CUS_FLD_FROI_FLAG=0";
                            sbSQL.Append(sql);
                        }
                        SaveNode(iRowID, sbSQL.ToString(), objElm, objElmAcord, objElmFroi);
                    }

                    sbSQL.Remove(0, sbSQL.Length);

                    objCon.ExecuteNonQuery("DELETE FROM ADJUSTER_FROI_ACORD");



                    if (objAdjElm != null)
                    {
                        sAdjusterList = objAdjElm.InnerText.Trim().Split(' ');
                        UpdateAdjuster(sAdjusterList);
                    }

                }
                return XMLDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("AutoFroiAcord.Save.Error", m_iClientId), p_objEx);
            }
        }
        public string GetNodevalue(XmlNode xmlNode)
        {
            if (xmlNode.InnerText.Equals("True", StringComparison.CurrentCultureIgnoreCase))
            {
                xmlNode.InnerText = "-1";
            }
            else
            {
                xmlNode.InnerText = "0";
            }
            return xmlNode.InnerText;
        }

        private void SaveNode(int rowid, string sbSQL, XmlNode objElm, XmlNode objElmAcord, XmlNode objElmFroi)
        {
            System.Collections.Generic.Dictionary<string, string> dictParams = new System.Collections.Generic.Dictionary<string, string>();
            if (rowid.Equals(0) && objElm != null && objElmAcord != null && objElmFroi != null)
            {
                string accordeFlag = GetNodevalue(objElmAcord);
                string froiFlag = GetNodevalue(objElmFroi);
                dictParams.Add("USE_CUS_FLD_ACORD_FLAG", accordeFlag);
                dictParams.Add("USE_CUS_FLD_FROI_FLAG", froiFlag);
                dictParams.Add("EMAIL_FROI_ACORD_FROM", objElm.InnerText);
            }

            DbFactory.ExecuteNonQuery(ConnectString, sbSQL, dictParams);
        }

        public void UpdateAdjuster(string[] sAdjusterList)
        {
            System.Collections.Generic.Dictionary<string, string> dictParams = new System.Collections.Generic.Dictionary<string, string>();
            StringBuilder sbSQL = new StringBuilder();
            if (sAdjusterList.Length > 0)
            {
                sbSQL.Append(string.Format("INSERT INTO ADJUSTER_FROI_ACORD VALUES(1, {0})", "~ADJUSTER_EID~"));
                dictParams.Add("ADJUSTER_EID", "0");

            }
            foreach (string sAdjusterEid in sAdjusterList)
            {
                if (!string.IsNullOrEmpty(sAdjusterEid))
                {
                    dictParams["ADJUSTER_EID"] = sAdjusterEid;
                    DbFactory.ExecuteNonQuery(ConnectString, sbSQL.ToString(), dictParams);
                }
            }
        }
    }
}