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

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    public class AutoFroiAcord: UtilitiesBase 
    {

            /// <summary>
            /// Two dimensional array for the fields mapping
            /// </summary>
            private string[,] arrFields = {			    
			    {"RowId","ROW_ID"},						
			    {"Adjusters","ADJUSTERS"},									
                {"EmailFrom","EMAILFROIACORDFROM"},	
	        };

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        int m_iClientId = 0;
            public AutoFroiAcord(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) :base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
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

                DbConnection objCon = null;              
                LocalCache objCache = null;
                XmlNode objNode = null;
                XmlNode objIncNode = null;
                DbReader objReader = null;                
                string sAdjusterList = string.Empty;                
                int iTableId = 0 ;
                string sEmailFROIACORD = string.Empty;
                XmlElement objElement=null;
                XmlElement objIncElement = null;			    
			    DataSet objDS=null;			    
			    StringBuilder sbSql=null;			    
			    XmlDocument objXmlDocument=null;
                SysSettings objSettings = null;
                try
                {
                    using (objCon = DbFactory.GetDbConnection(ConnectString))
                    {
                        objCon.Open();
                        objCache = new LocalCache(ConnectString,m_iClientId, localConfig, connectionStrings);
                        iTableId = objCache.GetTableId("ADJUSTERS");
                        objSettings = new SysSettings(ConnectString, m_iClientId, localConfig, connectionStrings);
                        objXmlDocument = new XmlDocument();
                        sbSql = new StringBuilder();
                        sbSql.Append("<Adjuster>");
                        sbSql.Append("<control name='ExcAdjusters' type='combobox' title='Excluded Adjusters:'> </control>");
                        sbSql.Append("<control name='IncAdjusters' type='combobox' title='Included Adjusters:'> </control>");
                        sbSql.Append("<control name='EmailFrom' type='text' title='Sender Email Address'/>");

                        sbSql.Append("<control name='chkEmailAcord' type='checkbox' title='chk Email Acord'/>");
                        sbSql.Append("<control name='chkEmailFroi' type='checkbox' title='chk Email Froi'/>");
                        
                        sbSql.Append("</Adjuster>");
                        objXmlDocument.LoadXml(sbSql.ToString());

                        objDS = DbFactory.GetDataSet(ConnectString,
                            "SELECT EMAILFROIACORDFROM, USE_CUS_FLD_FROI_FLAG, USE_CUS_FLD_ACORD_FLAG FROM EMAIL_FROI_ACORD", m_iClientId);

                        objNode = objXmlDocument.SelectSingleNode("//control[@name='EmailFrom']");
                        if (objNode != null)
                        {
                            if (objDS.Tables[0].Rows.Count > 0)
                            {
                                objNode.InnerText = objDS.Tables[0].Rows[0]["EMAILFROIACORDFROM"].ToString();
                            }
                            else
                            {
                                objNode.InnerText = "0";
                            }
                        }

                        objNode = objXmlDocument.SelectSingleNode("//control[@name='chkEmailFroi']");
                        if (objNode != null)
                        {
                            if (objDS.Tables[0].Rows.Count > 0)
                            {
                                objNode.InnerText = (objDS.Tables[0].Rows[0]["USE_CUS_FLD_FROI_FLAG"].ToString() == "-1") ? "True" : "False";
                            }
                            else
                            {
                                objNode.InnerText = "False";
                            }

                        }

                        objNode = objXmlDocument.SelectSingleNode("//control[@name='chkEmailAcord']");
                        if (objNode != null)
                        {
                            if (objDS.Tables[0].Rows.Count > 0)
                            {
                                objNode.InnerText = (objDS.Tables[0].Rows[0]["USE_CUS_FLD_ACORD_FLAG"].ToString() == "-1") ? "True" : "False";
                            }
                            else
                            {
                                objNode.InnerText = "False";
                            }

                        }

                        objNode = objXmlDocument.SelectSingleNode("//control[@name='ExcAdjusters']");
                        objIncNode = objXmlDocument.SelectSingleNode("//control[@name='IncAdjusters']");

                        sbSql = new StringBuilder();
                        sbSql.Append("SELECT ADJUSTER_EID FROM ADJUSTER_FROI_ACORD,EMAIL_FROI_ACORD WHERE ADJUSTER_FROI_ACORD.ROW_ID = EMAIL_FROI_ACORD.ROW_ID");
                        objDS = DbFactory.GetDataSet(ConnectString, sbSql.ToString(), m_iClientId);
                        foreach (DataRow dr in objDS.Tables[0].Rows)
                        {
                            sAdjusterList = sAdjusterList + "," + Conversion.ConvertObjToStr(dr["ADJUSTER_EID"]) + ",";
                        }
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
                                objIncElement = objXmlDocument.CreateElement("option");
                                objIncElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["ENTITY_ID"]));
                                objIncElement.InnerText = Conversion.ConvertObjToStr(dr["LAST_NAME"]) + "," + Conversion.ConvertObjToStr(dr["FIRST_NAME"]);
                                objIncNode.AppendChild(objIncElement);
                            }
                            else
                            {
                                objElement = objXmlDocument.CreateElement("option");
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

            /// <summary>
            /// Saves the xml document with data and the form structure
            /// </summary>
            /// <param name="p_objXmlDocument">Input xml document with data</param>
            /// <returns>Saved data</returns>
            public XmlDocument Save(XmlDocument p_objXmlDocument)
            {
                DbConnection objCon = null;
                XmlElement objElm = null;
                
                XmlElement objElmAcord = null;
                XmlElement objElmFroi = null;
                int iRowID = 0;
                string sSQL = string.Empty;
                string[] sAdjusterList;

                System.Collections.Generic.Dictionary<string, string> dictParams = new System.Collections.Generic.Dictionary<string, string>();
                StringBuilder sbSQL = null;       
                try
                {
                    
                    XMLDoc = p_objXmlDocument;
                    sbSQL = new StringBuilder();
                    
                    using (objCon = DbFactory.GetDbConnection(ConnectString))
                    {

                        objCon.Open();
                        
                        iRowID = Claims.Common.Conversion.ConvertObjToInt(objCon.ExecuteScalar("SELECT ROW_ID FROM EMAIL_FROI_ACORD"), m_iClientId);
                        if (iRowID == 0)
                        {
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='EmailFrom']");
                            objElmAcord = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='chkEmailAcord']");
                            objElmFroi = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='chkEmailFroi']");

                            if (objElm != null && objElmAcord != null && objElmFroi != null)
                            {
                                 if (objElmAcord.InnerText.Equals("True", StringComparison.CurrentCultureIgnoreCase))
                                {
                                    objElmAcord.InnerText="-1";
                                }
                                else
                                {
                                    objElmAcord.InnerText = "0";
                                }

                                if (objElmFroi.InnerText.Equals("True", StringComparison.CurrentCultureIgnoreCase))
                                {
                                    objElmFroi.InnerText = "-1";
                                }
                                else
                                {
                                    objElmFroi.InnerText = "0";
                                }
                               
                                sbSQL.Append(string.Format("INSERT INTO EMAIL_FROI_ACORD (ROW_ID,EMAILFROIACORDFROM,ADJUSTERS,USE_CUS_FLD_ACORD_FLAG,USE_CUS_FLD_FROI_FLAG) VALUES(1,{0},'1',{1},{2})", "~EMAIL_FROI_ACORD_FROM~", "~USE_CUS_FLD_ACORD_FLAG~", "~USE_CUS_FLD_FROI_FLAG~"));
                                dictParams.Add("EMAIL_FROI_ACORD_FROM", objElm.InnerText);
                                dictParams.Add("USE_CUS_FLD_ACORD_FLAG", objElmAcord.InnerText);
                                dictParams.Add("USE_CUS_FLD_FROI_FLAG", objElmFroi.InnerText);

                                DbFactory.ExecuteNonQuery(ConnectString, sbSQL.ToString(), dictParams);
                            }

                        }
                        else 
                        {
                            sbSQL.Append(string.Format("UPDATE EMAIL_FROI_ACORD SET EMAILFROIACORDFROM ={0}", "~EMAIL_FROI_ACORD_FROM~"));
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='EmailFrom']");
                           
                            if (objElm != null)
                            {
                                dictParams.Add("EMAIL_FROI_ACORD_FROM", objElm.InnerText);
                                sbSQL.Append(", ADJUSTERS='1' ");                                
                            }
                            objElmAcord = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='chkEmailAcord']");
                            if (objElmAcord != null)
                            {
                                if (objElmAcord.InnerText.Equals("True", StringComparison.CurrentCultureIgnoreCase))
                                {
                                   
                                    sbSQL.Append(",USE_CUS_FLD_ACORD_FLAG=-1");
                                }
                                else
                                {
                                    sbSQL.Append(",USE_CUS_FLD_ACORD_FLAG=0");
                                }
                            }
                            objElmFroi = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='chkEmailFroi']");
                            if (objElmFroi != null)
                            {
                                if (objElmFroi.InnerText.Equals("True", StringComparison.CurrentCultureIgnoreCase))
                                {
                                    sbSQL.Append(",USE_CUS_FLD_FROI_FLAG=-1");
                                }
                                else
                                {
                                    sbSQL.Append(",USE_CUS_FLD_FROI_FLAG=0");
                                }
                            }
                            if (objElm != null && objElmAcord != null && objElmFroi != null)
                            {
                                DbFactory.ExecuteNonQuery(objCon.ConnectionString, sbSQL.ToString(), dictParams);
                            }

                        }
                        
                        sbSQL.Remove(0, sbSQL.Length);
                        dictParams.Clear();
                        objCon.ExecuteNonQuery("DELETE FROM ADJUSTER_FROI_ACORD");
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='IncAdjusters']");
                        if (objElm != null)
                        {
                            objElm.InnerText = objElm.InnerText.Trim();
                            sAdjusterList = objElm.InnerText.Split(' ');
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
                                   DbFactory.ExecuteNonQuery(objCon.ConnectionString, sbSQL.ToString(), dictParams);
                                }
                            }
                        }

                    }
                        return XMLDoc;
                }
                catch (Exception p_objEx)
                {
                    throw new RMAppException(Globalization.GetString("AutoFroiAcord.Save.Error", m_iClientId), p_objEx);
                }
            }
    }
}
