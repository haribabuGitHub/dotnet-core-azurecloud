using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Utilities.Infrastructure.Application.Utilties.Helpers;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    public class TPAProcessCodeMapping
    {
        private readonly string connString = string.Empty;
        private readonly int clientId = 0;
        private readonly string userName = string.Empty;

        /// <summary>
        /// IConfiguration Service.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property.
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Initializes a new instance of the <see cref="TPAProcessCodeMapping"/> class.
        /// </summary>
        /// <param name="p_sConnectString">p_sConnectString.</param>
        /// <param name="p_iClientId">p_iClientId.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        public TPAProcessCodeMapping(string p_sConnectString, int p_iClientId, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            this.connString = p_sConnectString;
            this.clientId = p_iClientId;
            this.configKeys = configJson;
            this.connectionStrings = connectionStringKeys;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TPAProcessCodeMapping"/> class.
        /// </summary>
        /// <param name="p_sConnectString">p_sConnectString.</param>
        /// <param name="p_iClientId">p_iClientId.</param>
        /// <param name="p_usermame">p_usermame.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        public TPAProcessCodeMapping(string p_sConnectString, int p_iClientId, string p_usermame, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            this.connString = p_sConnectString;
            this.clientId = p_iClientId;
            this.userName = p_usermame;
            this.configKeys = configJson;
            this.connectionStrings = connectionStringKeys;
        }

        /// <summary>
        /// GetProcessName.
        /// </summary>
        /// <param name="p_objXmlDocument">p_objXmlDocument.</param>
        /// <returns>XmlDocument.</returns>
        public XmlDocument GetProcessName(XmlDocument p_objXmlDocument)
        {
            string sProcessRowId = string.Empty;
            XmlElement objXMLElement = null;
            string sProcessName = string.Empty;
            string sSQL = string.Empty;
            XmlElement objProcessNode = null;
            XmlElement objElemTemp = null;
            DbReader objReader = null;
            try
            {
                objXMLElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//ProcessId");
                if (objXMLElement != null)
                {
                    sProcessRowId = objXMLElement.InnerText;
                }

                sSQL = "SELECT INTERFACE_SYSTEM FROM TPI_INTERFACE_NAME WHERE INTERFACE_ROW_ID = " + Convert.ToInt32(sProcessRowId);
                using (objReader = DbFactory.GetDbReader(this.connString, sSQL))
                {
                    if (objReader.Read())
                    {
                        sProcessName = objReader.GetString(0);
                    }
                }
                objElemTemp = p_objXmlDocument.CreateElement("ProcessType");
                objProcessNode = (XmlElement)p_objXmlDocument.CreateNode(XmlNodeType.Element, "AvailableProcessList", "");
                objElemTemp.SetAttribute("ProcessName", sProcessName);
                objProcessNode.AppendChild(objElemTemp);
                p_objXmlDocument.FirstChild.AppendChild(objProcessNode);
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.GetProcessName.Error", this.clientId), p_objEx);
            }
        }

        /// <summary>
        /// GetTableDetails.
        /// </summary>
        /// <param name="p_objXmlDocument">p_objXmlDocument.</param>
        /// <returns>XmlDocument.</returns>
        public XmlDocument GetTableDetails(XmlDocument p_objXmlDocument)
        {
            XmlDocument objDOM = null;
            XmlElement objElemParent = null;
            XmlElement objElemChild = null;
            XmlElement objElemTemp = null;
            DbReader objReader = null;
            string dbQuery = null;
            string value = string.Empty;
            try
            {
                dbQuery = "SELECT GLOSSARY.TABLE_ID, TABLE_NAME FROM GLOSSARY,GLOSSARY_TEXT WHERE GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID AND GLOSSARY_TYPE_CODE IN (1,2,3,1064) ORDER BY TABLE_NAME ASC";
                using (objReader = DbFactory.GetDbReader(this.connString, dbQuery))
                {
                    objDOM = new XmlDocument();
                    objElemParent = objDOM.CreateElement("TableCodeMapping");
                    objDOM.AppendChild(objElemParent);
                    objElemChild = objDOM.CreateElement("SystemName");
                    while (objReader.Read())
                    {
                        objElemTemp = objDOM.CreateElement("option");
                        value = Conversion.ConvertObjToStr(objReader.GetValue("TABLE_ID"));
                        objElemTemp.SetAttribute("value", value);
                        objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TABLE_NAME"));
                        objElemChild.AppendChild(objElemTemp);
                    }

                    objDOM.FirstChild.AppendChild(objElemChild);
                }

                return objDOM;
            }
            catch (RMAppException p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.GetTPASystem.Error", this.clientId), p_objEx);
            }
            catch (Exception p_objEx)
            {
                throw p_objEx;
            }
            finally
            {
                objDOM = null;
                objElemParent = null;
                objElemChild = null;
                objElemTemp = null;
            }
        }

        /// <summary>
        /// GetTableMapping.
        /// </summary>
        /// <param name="p_objXmlDocument">p_objXmlDocument.</param>
        /// <returns>XmlDocument.</returns>
        public XmlDocument GetTableMapping(XmlDocument p_objXmlDocument)
        {
            string dbQuery = string.Empty;
            string processRowId = string.Empty;
            XmlElement objElm = null;
            XmlElement objTPANode = null;
            XmlElement objElemTemp = null;
            DbReader objDbReader = null;
            XmlElement objXMLElement = null;
            try
            {
                if (p_objXmlDocument != null)
                {
                    objXMLElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//ProcessId");
                    if (objXMLElement != null)
                    {
                        processRowId = objXMLElement.InnerText;
                    }

                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//TPACodeMappingAdaptor/AddCode");
                    objTPANode = (XmlElement)p_objXmlDocument.CreateNode(XmlNodeType.Element, "AvailableTableList", "");
                    dbQuery = "SELECT TPI_MAP_ROW_ID,RMX_TABLE_ID,TPI_TABLE_ID FROM TPI_MAP_TABLES WHERE INTERFACE_ROW_ID = " + Convert.ToInt32(processRowId);
                    using (objDbReader = DbFactory.GetDbReader(this.connString, dbQuery))
                    {
                        ThirdPartySetupHelper thirdPartySetupHelper = new ThirdPartySetupHelper(this.connString, this.clientId, this.configKeys, this.connectionStrings);
                        while (objDbReader.Read())
                        {
                            objElemTemp = p_objXmlDocument.CreateElement("TableMapping");
                            objElemTemp.SetAttribute("MapRowId", Conversion.ConvertObjToStr(objDbReader.GetValue("TPI_MAP_ROW_ID")));
                            objElemTemp.SetAttribute("RMXTable", thirdPartySetupHelper.TableName(Conversion.ConvertObjToInt(objDbReader.GetValue("RMX_TABLE_ID"), this.clientId)));
                            objElemTemp.SetAttribute("ThirdPartyTable", thirdPartySetupHelper.TableName(Conversion.ConvertObjToInt(objDbReader.GetValue("TPI_TABLE_ID"), this.clientId)));
                            objTPANode.AppendChild(objElemTemp);
                        }
                    }

                    p_objXmlDocument.FirstChild.AppendChild(objTPANode);
                }

                return p_objXmlDocument;
            }
            catch (RMAppException p_objRMExp)
            {
                throw p_objRMExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.GetTPAMapping.Error", this.clientId), p_objExp);
            }
            finally
            {
                if (objElm != null)
                {
                    objElm = null;
                }
            }
        }

        /// <summary>
        /// AddNewTableMapping.
        /// </summary>
        /// <param name="p_objInputXMLDoc">p_objXmlDocument.</param>
        /// <param name="sError">sError.</param>
        /// <returns>XmlDocument.</returns>
        public bool AddNewTableMapping(XmlDocument p_objInputXMLDoc, out string sError)
        {
            string dbQuery = string.Empty;
            DbConnection objConn = null;
            XmlElement objTPASysXMLEle = null;
            string processTableName = string.Empty;
            string rmTableName = string.Empty;
            string processId = string.Empty;
            string lossCode = string.Empty;
            string reserveType = string.Empty;
            string reserveAmount = string.Empty;
            string coverageLossLOBID = string.Empty;
            int mapCount = 0;
            int rowId = 0;
            sError = string.Empty;

            try
            {
                if (p_objInputXMLDoc != null)
                {
                    objTPASysXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//TPACodeMappingAdaptor/AddCode");
                    if (objTPASysXMLEle != null)
                    {
                        processTableName = objTPASysXMLEle.GetElementsByTagName("ProcessTable").Item(0).InnerText;
                        rmTableName = objTPASysXMLEle.GetElementsByTagName("RMTable").Item(0).InnerText;
                        processId = objTPASysXMLEle.GetElementsByTagName("ProcessID").Item(0).InnerText;
                        dbQuery = "SELECT COUNT(*) FROM TPI_MAP_TABLES WHERE RMX_TABLE_ID = " + rmTableName + " AND TPI_TABLE_ID = " + processTableName + " AND INTERFACE_ROW_ID = " + processId;
                        using (objConn = DbFactory.GetDbConnection(this.connString))
                        {
                            objConn.Open();
                            mapCount = Conversion.ConvertObjToInt(objConn.ExecuteScalar(dbQuery), this.clientId);
                            if (mapCount != 0)
                            {
                                sError = Globalization.GetString("TPACodeMapping.SaveTPA.Validation", this.clientId);
                            }
                            else
                            {
                                dbQuery = string.Empty;
                                if (DbFactory.GetDatabaseType(this.connString) == eDatabaseType.DBMS_IS_ORACLE)
                                {
                                    dbQuery = "SELECT SEQ_PK_TPI_MAP_TABLES.NEXTVAL FROM DUAL";
                                    rowId = Conversion.ConvertObjToInt(objConn.ExecuteScalar(dbQuery), this.clientId);
                                    dbQuery = string.Empty;
                                    dbQuery = "INSERT INTO TPI_MAP_TABLES(TPI_MAP_ROW_ID,RMX_TABLE_ID,TPI_TABLE_ID,TPI_SYSTEM_ID,INTERFACE_ROW_ID) VALUES (" + rowId + "," + rmTableName + "," + processTableName + "," + 0 + "," + Convert.ToInt32(processId) + ")";
                                }
                                else
                                {
                                    dbQuery = string.Empty;
                                    dbQuery = "INSERT INTO TPI_MAP_TABLES(RMX_TABLE_ID,TPI_TABLE_ID,TPI_SYSTEM_ID,INTERFACE_ROW_ID) VALUES (" + rmTableName + "," + processTableName + "," + 0 + "," + Convert.ToInt32(processId) + ")";
                                }

                                DbFactory.ExecuteNonQuery(this.connString, dbQuery);
                                sError = string.Empty;
                            }
                        }
                    }
                }

                return true;
            }
            catch (RMAppException p_objRMExp)
            {
                throw p_objRMExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.SaveTPA.Error", this.clientId), p_objExp);
            }
            finally
            {
                if (objTPASysXMLEle != null)
                {
                    objTPASysXMLEle = null;
                }
            }
        }

        /// <summary>
        /// DeleteTableMapping.
        /// </summary>
        /// <param name="p_objXmlDocument">p_objXmlDocument.</param>
        /// <returns>XmlDocument.</returns>
        public XmlDocument DeleteTableMapping(XmlDocument p_objXmlDocument)
        {
            string rowId = string.Empty;
            string processId = string.Empty;
            XmlElement objElm = null;
            string dbQuery = string.Empty;
            Dictionary<string, string> dictParams = null;
            try
            {
                dictParams = new Dictionary<string, string>();
                if (p_objXmlDocument != null)
                {
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//DeletedCode");
                    if (objElm != null)
                    {
                        rowId = objElm.InnerText;
                    }

                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//ProcessId");
                    if (objElm != null)
                    {
                        processId = objElm.InnerText;
                    }

                    if (!string.IsNullOrEmpty(rowId) && !string.IsNullOrEmpty(processId))
                    {
                        dbQuery = "DELETE FROM TPI_MAP_TABLES WHERE INTERFACE_ROW_ID = ~processId~ AND TPI_MAP_ROW_ID in (" + rowId + ")";
                        dictParams.Add("processId", processId);
                        DbFactory.ExecuteNonQuery(this.connString, dbQuery, dictParams);
                    }
                }

                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.DeleteTableMapping.Error", this.clientId), p_objEx);
            }
            finally
            {
                objElm = null;
            }
        }
    }
}
