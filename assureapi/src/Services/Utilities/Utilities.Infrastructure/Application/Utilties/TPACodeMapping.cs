using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;
using Utilities = Claims.Common.Utilities;
using System.Collections.Generic;
using Utilities.Infrastructure.Application.Utilties.Helpers;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    public class TPACodeMapping
    {
        private readonly string connString = string.Empty;
        private readonly int clientId = 0;
        private readonly string userName = string.Empty;

        /// <summary>
		/// IConfiguration Service.
		/// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Initializes a new instance of the <see cref="TPACodeMapping"/> class.
        /// </summary>
        /// <param name="p_sConnectString"></param>
        /// <param name="p_iClientId"></param>
        /// <param name="configJson"></param>
        /// <param name="connectionStringKeys"></param>
        public TPACodeMapping(string p_sConnectString, int p_iClientId, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            this.connString = p_sConnectString;
            this.clientId = p_iClientId;
            this.configKeys = configJson;
            this.connectionStrings = connectionStringKeys;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TPACodeMapping"/> class.
        /// </summary>
        /// <param name="p_sConnectString">p_sConnectString.</param>
        /// <param name="p_iClientId">p_iClientId.</param>
        /// <param name="p_usermame">p_usermame.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        public TPACodeMapping(string p_sConnectString, int p_iClientId, string p_usermame, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            this.connString = p_sConnectString;
            this.clientId = p_iClientId;
            this.userName = p_usermame;
            this.configKeys = configJson;
            this.connectionStrings = connectionStringKeys;
        }

        /// <summary>
        /// GetTPASystem.
        /// </summary>
        /// <param name="p_objXmlDocument">p_objXmlDocument.</param>
        /// <returns>XmlDocument.</returns>
        public XmlDocument GetTPASystem(XmlDocument p_objXmlDocument)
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
                dbQuery = "SELECT TPA_ROW_ID,TPA_SYSTEM FROM TPA_SYSTEM_NAME ORDER BY TPA_SYSTEM";
                using (objReader = DbFactory.GetDbReader(this.connString, dbQuery))
                {
                    objDOM = new XmlDocument();
                    objElemParent = objDOM.CreateElement("TPACodeMapping");
                    objDOM.AppendChild(objElemParent);
                    objElemChild = objDOM.CreateElement("SystemName");
                    while (objReader.Read())
                    {
                        objElemTemp = objDOM.CreateElement("option");
                        value = Conversion.ConvertObjToStr(objReader.GetValue("TPA_ROW_ID"));
                        objElemTemp.SetAttribute("value", value);
                        objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TPA_SYSTEM"));
                        objElemChild.AppendChild(objElemTemp);
                    }
                }

                objDOM.FirstChild.AppendChild(objElemChild);
                return objDOM;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.GetTPASystem.Error", this.clientId), p_objEx);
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
        /// Get.
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        /// <returns></returns>
        public XmlDocument Get(XmlDocument p_objXmlDocument)
        {
            XmlDocument objDOM = null;
            XmlElement objElemParent = null;
            XmlNode objElem = null;
            XmlElement objElemChild = null;
            XmlElement objElemTemp = null;
            DbReader objReader = null;
            string dbQuery = null;
            string value = string.Empty;
            string tpaName = string.Empty;
            string processName = string.Empty;
            Dictionary<string, string> dictParams = null;
            List<int> lstTpiTableIds = null;
            int val = 0;
            try
            {
                objElem = p_objXmlDocument.SelectSingleNode("TPATypeCode");
                tpaName = p_objXmlDocument.SelectSingleNode("//TPATypeCode/SelectedTPAType").InnerText;
                if (p_objXmlDocument.SelectSingleNode("//TPATypeCode/SelectedProcessType") != null)
                {
                    processName = p_objXmlDocument.SelectSingleNode("//TPATypeCode/SelectedProcessType").InnerText;
                }

                if (!string.IsNullOrEmpty(processName))
                {
                    if (!string.IsNullOrEmpty(tpaName) && string.Compare(tpaName, "-1") != 0)
                    {
                        dbQuery = "SELECT RMX_TABLE_ID,GLOSSARY_TEXT.TABLE_NAME FROM TPI_MAP_TABLES,GLOSSARY_TEXT WHERE TPI_MAP_TABLES.RMX_TABLE_ID = GLOSSARY_TEXT.TABLE_ID AND TPI_MAP_TABLES.TPI_SYSTEM_ID = " + tpaName + " ORDER BY GLOSSARY_TEXT.TABLE_NAME";
                        using (objReader = DbFactory.GetDbReader(this.connString, dbQuery))
                        {
                            objDOM = new XmlDocument();
                            objElemParent = objDOM.CreateElement("TPACodeMapping");
                            objDOM.AppendChild(objElemParent);
                            objElemChild = objDOM.CreateElement("CodeTypes");
                            while (objReader.Read())
                            {
                                objElemTemp = objDOM.CreateElement("option");
                                value = Conversion.ConvertObjToStr(objReader.GetValue("RMX_TABLE_ID"));
                                objElemTemp.SetAttribute("value", value);
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TABLE_NAME"));
                                objElemChild.AppendChild(objElemTemp);
                            }
                        }

                        objDOM.FirstChild.AppendChild(objElemChild);
                    }
                    else
                    {
                        lstTpiTableIds = new List<int>();
                        dictParams = new Dictionary<string, string>();
                        dbQuery = "SELECT TPI_MAP_TABLES.TPI_TABLE_ID FROM TPI_MAP_TABLES INNER JOIN TPI_INTERFACE_NAME ON TPI_INTERFACE_NAME.INTERFACE_ROW_ID = TPI_MAP_TABLES.INTERFACE_ROW_ID AND TPI_INTERFACE_NAME.INTERFACE_SYSTEM = ~processname~";
                        dictParams.Add("processname", processName);
                        using (DbReader reader = DbFactory.ExecuteReader(this.connString, dbQuery, dictParams))
                        {
                            while (reader.Read())
                            {
                                val = reader.GetInt32("TPI_TABLE_ID");
                                if (!lstTpiTableIds.Contains(val))
                                {
                                    lstTpiTableIds.Add(val);
                                }
                            }
                        }

                        dbQuery = string.Empty;

                        if (lstTpiTableIds.Count > 0)
                        {
                            dbQuery = string.Format("SELECT GLOSSARY.TABLE_ID, TABLE_NAME FROM GLOSSARY,GLOSSARY_TEXT WHERE GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID AND GLOSSARY_TYPE_CODE IN (1,2,3,1064) AND GLOSSARY.TABLE_ID IN ({0}) ORDER BY TABLE_NAME ASC", string.Join(",", lstTpiTableIds));
                        }

                        objDOM = new XmlDocument();
                        objElemParent = objDOM.CreateElement("TPACodeMapping");
                        objDOM.AppendChild(objElemParent);
                        objElemChild = objDOM.CreateElement("CodeTypes");

                        if (!string.IsNullOrEmpty(dbQuery))
                        {
                            using (objReader = DbFactory.GetDbReader(this.connString, dbQuery))
                            {
                                while (objReader.Read())
                                {
                                    objElemTemp = objDOM.CreateElement("option");
                                    value = Conversion.ConvertObjToStr(objReader.GetValue("TABLE_ID"));
                                    objElemTemp.SetAttribute("value", value);
                                    objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TABLE_NAME"));
                                    objElemChild.AppendChild(objElemTemp);
                                }
                            }
                        }

                        objDOM.FirstChild.AppendChild(objElemChild);
                    }
                }
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.Get.Error", this.clientId), p_objEx);
            }
            finally
            {
                objElemParent = null;
                objElemChild = null;
                objElemTemp = null;
            }

            return objDOM;
        }

        /// <summary>
        /// GetRMCodeTypes.
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        /// <returns></returns>
        public XmlDocument GetRMCodeTypes(XmlDocument p_objXmlDocument)
        {
            XmlDocument objDOM = null;
            XmlElement objElemParent = null;
            XmlNode objElem = null;
            XmlElement objElemChild = null;
            XmlElement objElemTemp = null;
            string dbQuery = null;
            string value = string.Empty;
            string processName = string.Empty;
            Dictionary<string, string> dictParams = null;
            string codeType = string.Empty;
            try
            {
                objElem = p_objXmlDocument.SelectSingleNode("TPATypeCode");

                if (p_objXmlDocument.SelectSingleNode("//TPATypeCode/SelectedProcessType") != null)
                {
                    processName = p_objXmlDocument.SelectSingleNode("//TPATypeCode/SelectedProcessType").InnerText;
                }

                if (p_objXmlDocument.SelectSingleNode("//TPATypeCode/SelectedCodeType") != null)
                {
                    codeType = p_objXmlDocument.SelectSingleNode("//TPATypeCode/SelectedCodeType").InnerText;
                }

                if (!string.IsNullOrEmpty(processName))
                {
                    dictParams = new Dictionary<string, string>();
                    dbQuery = "SELECT GLOSSARY.TABLE_ID, GLOSSARY_TEXT.TABLE_NAME FROM GLOSSARY INNER JOIN GLOSSARY_TEXT ON GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID INNER JOIN TPI_MAP_TABLES ON GLOSSARY.TABLE_ID = TPI_MAP_TABLES.RMX_TABLE_ID WHERE TPI_MAP_TABLES.TPI_TABLE_ID = ~scodetype~ AND TPI_MAP_TABLES.INTERFACE_ROW_ID =  ~sprocessname~ ORDER BY TABLE_NAME ASC";
                    dictParams.Add("scodetype", codeType);
                    dictParams.Add("sprocessname", processName);
                    objDOM = new XmlDocument();
                    objElemParent = objDOM.CreateElement("TPACodeMapping");
                    objDOM.AppendChild(objElemParent);
                    objElemChild = objDOM.CreateElement("RMCodeTypes");
                    using (DbReader objReader = DbFactory.ExecuteReader(this.connString, dbQuery, dictParams))
                    {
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
                }
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.Get.Error", this.clientId), p_objEx);
            }
            finally
            {
                objElemParent = null;
                objElemChild = null;
                objElemTemp = null;
            }

            return objDOM;
        }

        /// <summary>
        /// GetCodeDetails.
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        /// <returns></returns>
        public XmlDocument GetCodeDetails(XmlDocument p_objXmlDocument)
        {
            XmlNode objElemParent = null;
            XmlElement objElemChild = null;
            XmlElement objElemTemp = null;
            DbReader objDbReader = null;
            string dbQuery = null;
            string availableTPA = string.Empty;
            string codeType = string.Empty;
            string psTableID = string.Empty;
            string tableNmsuffix = string.Empty, sTableNm = string.Empty;
            int multipleMapping = 0;
            bool isSuccess = false;
            LocalCache objcache = null;
            string tpaName = string.Empty;
            string processType = string.Empty;
            int rmTableId = 0;
            int iStateTableId = 0;
            string rmCodeType = string.Empty;
            Dictionary<string, string> dictParams = null;

            try
            {
                dictParams = new Dictionary<string, string>();
                objElemParent = p_objXmlDocument.SelectSingleNode("TPACodeMapping");
                codeType = p_objXmlDocument.SelectSingleNode("//TPACodeMapping/SelectedCodeType").InnerText;
                tpaName = p_objXmlDocument.SelectSingleNode("//TPACodeMapping/SelectedTPAType").InnerText;
                rmCodeType = p_objXmlDocument.SelectSingleNode("//TPACodeMapping/SelectedRMCodeType").InnerText;

                using (objcache = new LocalCache(this.connString, this.clientId, this.configKeys, this.connectionStrings))
                {
                    iStateTableId = objcache.GetTableId("STATES");
                }

                processType = p_objXmlDocument.SelectSingleNode("//TPACodeMapping/SelectedProcessType").InnerText;

                if (!string.IsNullOrEmpty(codeType) && !string.IsNullOrEmpty(tpaName))
                {

                    dbQuery = "SELECT SYSTEM_TABLE_NAME, MULTIPLE_MAPPING FROM TPI_MAP_TABLES, GLOSSARY WHERE RMX_TABLE_ID = ~codeType~ AND GLOSSARY.TABLE_ID = ~codeType~ AND TPI_MAP_TABLES.TPI_SYSTEM_ID = ~tpaName~";
                    dictParams.Add("codeType", codeType);
                    dictParams.Add("tpaName", tpaName);
                    using (objDbReader = DbFactory.ExecuteReader(this.connString, dbQuery, dictParams))
                    {
                        if (objDbReader.Read())
                        {
                            tableNmsuffix = Conversion.ConvertObjToStr(objDbReader.GetValue(0));
                            multipleMapping = Conversion.CastToType<int>(Convert.ToString(objDbReader.GetValue(1)), out isSuccess);
                        }
                    }

                    dictParams.Clear();
                    dbQuery = "SELECT TPA_SYSTEM_NAME FROM TPA_SYSTEM_NAME WHERE TPA_ROW_ID = ~tpaName~";
                    dictParams.Add("tpaName", tpaName);
                    using (objDbReader = DbFactory.ExecuteReader(this.connString, dbQuery, dictParams))
                    {
                        if (objDbReader.Read())
                        {
                            availableTPA = Conversion.ConvertObjToStr(objDbReader.GetValue(0));
                        }
                    }

                    dictParams.Clear();
                    sTableNm = availableTPA + "_" + tableNmsuffix.Trim();
                    dbQuery = "SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = ~sTableNm~";
                    dictParams.Add("sTableNm", sTableNm);
                    using (objDbReader = DbFactory.ExecuteReader(this.connString, dbQuery, dictParams))
                    {
                        if (objDbReader.Read())
                        {
                            psTableID = Conversion.ConvertObjToStr(objDbReader.GetValue(0));
                        }
                    }

                    if (psTableID == string.Empty)
                    {
                        psTableID = "0";
                    }

                    if (Convert.ToInt32(codeType) == iStateTableId)
                    {
                        dbQuery = string.Empty;
                        dbQuery = "SELECT STATE_ROW_ID,STATE_ID,STATE_NAME FROM STATES WHERE STATE_ID IS NOT NULL";
                        using (objDbReader = DbFactory.GetDbReader(this.connString, dbQuery))
                        {
                            objElemChild = p_objXmlDocument.CreateElement("RMCodes");
                            while (objDbReader.Read())
                            {
                                objElemTemp = p_objXmlDocument.CreateElement("option");
                                objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objDbReader.GetValue("STATE_ROW_ID")));
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objDbReader.GetValue("STATE_NAME")) + " -  " + Conversion.ConvertObjToStr(objDbReader.GetValue("STATE_ID"));
                                objElemChild.AppendChild(objElemTemp);
                            }
                        }
                    }
                    else
                    {
                        dictParams.Clear();
                        dbQuery = string.Empty;
                        dbQuery = "SELECT CODE_DESC,CODES_TEXT.CODE_ID,CODES_TEXT.SHORT_CODE FROM CODES,CODES_TEXT,GLOSSARY WHERE GLOSSARY.TABLE_ID = ~codeType~ AND GLOSSARY.TABLE_ID = CODES.TABLE_ID AND CODES.CODE_ID= CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG <> -1 ORDER BY CODE_DESC ";
                        dictParams.Add("codeType", codeType);
                        using (objDbReader = DbFactory.ExecuteReader(this.connString, dbQuery, dictParams))
                        {
                            objElemChild = p_objXmlDocument.CreateElement("RMCodes");
                            while (objDbReader.Read())
                            {
                                objElemTemp = p_objXmlDocument.CreateElement("option");
                                objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objDbReader.GetValue("CODE_ID")));
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objDbReader.GetValue("CODE_DESC")) + " -  " + Conversion.ConvertObjToStr(objDbReader.GetValue("SHORT_CODE"));
                                objElemChild.AppendChild(objElemTemp);
                            }
                        }
                    }

                    p_objXmlDocument.FirstChild.AppendChild(objElemChild);
                    objElemChild = null;
                    dbQuery = string.Empty;
                    if (multipleMapping == 0)
                    {
                        dictParams.Clear();
                        dbQuery = "SELECT CODE_DESC,CODES_TEXT.CODE_ID,CODES_TEXT.SHORT_CODE FROM CODES,CODES_TEXT,GLOSSARY WHERE CODES_TEXT.CODE_ID NOT IN (SELECT TPI_CODE_ID FROM TPI_CODE_MAPPING WHERE TPI_SYSTEM_ID = ~tpaName~ ) AND  GLOSSARY.TABLE_ID = ~psTableID~ AND GLOSSARY.TABLE_ID = CODES.TABLE_ID AND CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG<> -1 ORDER BY CODE_DESC";
                        dictParams.Add("tpaName", tpaName);
                        dictParams.Add("psTableID", psTableID);
                    }
                    else
                    {
                        dictParams.Clear();
                        dbQuery = "SELECT CODE_DESC,CODES_TEXT.CODE_ID,CODES_TEXT.SHORT_CODE FROM CODES,CODES_TEXT,GLOSSARY WHERE GLOSSARY.TABLE_ID = ~psTableID~ AND GLOSSARY.TABLE_ID = CODES.TABLE_ID AND CODES.CODE_ID= CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG<> -1 ORDER BY CODE_DESC";
                        dictParams.Add("psTableID", psTableID);
                    }

                    using (objDbReader = DbFactory.ExecuteReader(this.connString, dbQuery, dictParams))
                    {
                        objElemChild = p_objXmlDocument.CreateElement("TPASysCodes");
                        while (objDbReader.Read())
                        {
                            objElemTemp = p_objXmlDocument.CreateElement("option");
                            objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objDbReader.GetValue("CODE_ID")));
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objDbReader.GetValue("CODE_DESC")) + " -  " + Conversion.ConvertObjToStr(objDbReader.GetValue("SHORT_CODE"));
                            objElemChild.AppendChild(objElemTemp);
                        }

                        p_objXmlDocument.FirstChild.AppendChild(objElemChild);
                    }

                    dictParams.Clear();
                    dbQuery = string.Empty;
                    dbQuery = "SELECT TPI_CODE_MAPPING.ROW_ID,RMX_CODE_ID,TPI_CODE_ID,RM.CODE_DESC RM_CODE,TPA.CODE_DESC TPA_SYS FROM TPI_CODE_MAPPING,CODES_TEXT RM,CODES_TEXT TPA WHERE RMX_TABLE_ID = ~codeType~ ";
                    dbQuery = dbQuery + " AND TPI_SYSTEM_ID = ~tpaName~";
                    dbQuery = dbQuery + " AND RM.CODE_ID = RMX_CODE_ID AND TPA.CODE_ID = TPI_CODE_ID";
                    dictParams.Add("codeType", codeType);
                    dictParams.Add("tpaName", tpaName);
                    using (objDbReader = DbFactory.ExecuteReader(this.connString, dbQuery, dictParams))
                    {
                        string sKey = string.Empty;
                        while (objDbReader.Read())
                        {
                            objElemTemp = p_objXmlDocument.CreateElement("MappedCodes");
                            objElemTemp.SetAttribute("RMCode", Conversion.ConvertObjToStr(objDbReader.GetValue("RM_CODE")));
                            objElemTemp.SetAttribute("TPASysCode", Conversion.ConvertObjToStr(objDbReader.GetValue("TPA_SYS")));
                            objElemTemp.SetAttribute("RowId", Conversion.ConvertObjToStr(objDbReader.GetValue("ROW_ID")));
                            sKey = Conversion.ConvertObjToStr(objDbReader.GetValue("RMX_CODE_ID"));
                            objElemTemp.SetAttribute("Key", sKey);
                            p_objXmlDocument.FirstChild.AppendChild(objElemTemp);
                        }
                    }
                }
                else if (!string.IsNullOrEmpty(codeType) && !string.IsNullOrEmpty(processType))
                {
                    dictParams.Clear();
                    dbQuery = "SELECT RMX_TABLE_ID, MULTIPLE_MAPPING FROM TPI_MAP_TABLES WHERE TPI_TABLE_ID = ~codeType~ AND INTERFACE_ROW_ID = " + Convert.ToInt32(processType);
                    dictParams.Add("codeType", codeType);
                    using (objDbReader = DbFactory.ExecuteReader(this.connString, dbQuery, dictParams))
                    {
                        if (objDbReader.Read())
                        {
                            rmTableId = Conversion.ConvertObjToInt(objDbReader.GetValue(0), this.clientId);
                            multipleMapping = Conversion.CastToType<int>(Convert.ToString(objDbReader.GetValue(1)), out isSuccess);
                        }
                    }

                    if (Convert.ToInt32(rmTableId) == iStateTableId)
                    {
                        dbQuery = string.Empty;
                        dbQuery = "SELECT STATE_ROW_ID,STATE_ID,STATE_NAME FROM STATES WHERE STATE_ID IS NOT NULL";
                        using (objDbReader = DbFactory.GetDbReader(this.connString, dbQuery))
                        {
                            objElemChild = p_objXmlDocument.CreateElement("RMCodes");
                            while (objDbReader.Read())
                            {
                                objElemTemp = p_objXmlDocument.CreateElement("option");
                                objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objDbReader.GetValue("STATE_ROW_ID")));
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objDbReader.GetValue("STATE_NAME")) + " -  " + Conversion.ConvertObjToStr(objDbReader.GetValue("STATE_ID"));
                                objElemChild.AppendChild(objElemTemp);
                            }
                        }
                    }
                    else
                    {
                        dbQuery = "SELECT CODE_DESC,CODES_TEXT.CODE_ID,CODES_TEXT.SHORT_CODE FROM CODES,CODES_TEXT,GLOSSARY WHERE CODES_TEXT.CODE_ID NOT IN (SELECT RMX_CODE_ID FROM TPI_CODE_MAPPING INNER JOIN TPI_MAP_TABLES ON TPI_CODE_MAPPING.INTERFACE_ROW_ID = TPI_MAP_TABLES.INTERFACE_ROW_ID WHERE TPI_MAP_TABLES.INTERFACE_ROW_ID = " + Convert.ToInt32(processType) + " AND TPI_MAP_TABLES.RMX_TABLE_ID = " + rmCodeType + " AND TPI_MAP_TABLES.TPI_TABLE_ID = " + codeType + ") AND GLOSSARY.TABLE_ID = " + rmCodeType + " AND GLOSSARY.TABLE_ID = CODES.TABLE_ID AND CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG <> -1 ORDER BY CODE_DESC ";
                        using (objDbReader = DbFactory.GetDbReader(this.connString, dbQuery))
                        {
                            objElemChild = p_objXmlDocument.CreateElement("RMCodes");
                            while (objDbReader.Read())
                            {
                                objElemTemp = p_objXmlDocument.CreateElement("option");
                                objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objDbReader.GetValue("CODE_ID")));
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objDbReader.GetValue("CODE_DESC")) + " -  " + Conversion.ConvertObjToStr(objDbReader.GetValue("SHORT_CODE"));
                                objElemChild.AppendChild(objElemTemp);
                            }
                        }
                    }

                    p_objXmlDocument.FirstChild.AppendChild(objElemChild);
                    objElemChild = null;
                    dbQuery = string.Empty;
                    if (Convert.ToInt32(codeType) == iStateTableId)
                    {
                        dbQuery = string.Empty;
                        if (multipleMapping == 0)
                        {
                            dbQuery = "SELECT STATE_ROW_ID,STATE_ID,STATE_NAME FROM STATES WHERE STATE_ID IS NOT NULL AND STATE_ROW_ID NOT IN (SELECT TPI_CODE_ID FROM TPI_CODE_MAPPING WHERE INTERFACE_ROW_ID = " + Convert.ToInt32(processType) + ")";
                        }
                        else
                        {
                            dbQuery = "SELECT STATE_ROW_ID,STATE_ID,STATE_NAME FROM STATES WHERE STATE_ID IS NOT NULL";
                        }

                        using (objDbReader = DbFactory.GetDbReader(this.connString, dbQuery))
                        {
                            objElemChild = p_objXmlDocument.CreateElement("TPASysCodes");
                            while (objDbReader.Read())
                            {
                                objElemTemp = p_objXmlDocument.CreateElement("option");
                                objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objDbReader.GetValue("STATE_ROW_ID")));
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objDbReader.GetValue("STATE_NAME")) + " -  " + Conversion.ConvertObjToStr(objDbReader.GetValue("STATE_ID"));
                                objElemChild.AppendChild(objElemTemp);
                            }
                        }
                    }
                    else
                    {
                        dbQuery = string.Empty;
                        if (multipleMapping == 0)
                        {
                            dictParams.Clear();
                            dbQuery = "SELECT CODE_DESC,CODES_TEXT.CODE_ID,CODES_TEXT.SHORT_CODE FROM CODES,CODES_TEXT,GLOSSARY WHERE CODES_TEXT.CODE_ID NOT IN (SELECT TPI_CODE_ID FROM TPI_CODE_MAPPING INNER JOIN TPI_MAP_TABLES ON TPI_CODE_MAPPING.INTERFACE_ROW_ID = TPI_MAP_TABLES.INTERFACE_ROW_ID WHERE TPI_MAP_TABLES.INTERFACE_ROW_ID = " + Convert.ToInt32(processType) + " AND TPI_MAP_TABLES.RMX_TABLE_ID = ~rmCodeType~ AND TPI_MAP_TABLES.TPI_TABLE_ID = ~codeType~ AND TPI_MAP_TABLES.TPI_MAP_ROW_ID = TPI_CODE_MAPPING.TPI_MAP_ROW_ID) " + " AND GLOSSARY.TABLE_ID = ~codeType~ AND GLOSSARY.TABLE_ID = CODES.TABLE_ID AND CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG <> -1 ORDER BY CODE_DESC ";
                            dictParams.Add("rmCodeType", rmCodeType);
                            dictParams.Add("codeType", codeType);
                        }
                        else
                        {
                            dbQuery = "SELECT CODE_DESC,CODES_TEXT.CODE_ID,CODES_TEXT.SHORT_CODE FROM CODES,CODES_TEXT,GLOSSARY WHERE GLOSSARY.TABLE_ID = " + codeType + " AND GLOSSARY.TABLE_ID = CODES.TABLE_ID AND CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG <> -1 ORDER BY CODE_DESC ";
                        }

                        using (objDbReader = DbFactory.ExecuteReader(this.connString, dbQuery, dictParams))
                        {
                            objElemChild = p_objXmlDocument.CreateElement("TPASysCodes");
                            while (objDbReader.Read())
                            {
                                objElemTemp = p_objXmlDocument.CreateElement("option");
                                objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objDbReader.GetValue("CODE_ID")));
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objDbReader.GetValue("CODE_DESC")) + " -  " + Conversion.ConvertObjToStr(objDbReader.GetValue("SHORT_CODE"));
                                objElemChild.AppendChild(objElemTemp);
                            }
                        }
                    }

                    p_objXmlDocument.FirstChild.AppendChild(objElemChild);
                    objElemChild = null;
                    dbQuery = string.Empty;
                    if (Convert.ToInt32(codeType) == iStateTableId)
                    {
                        if (rmTableId == iStateTableId)
                        {
                            if (DbFactory.GetDatabaseType(this.connString) == eDatabaseType.DBMS_IS_ORACLE)
                            {
                                dictParams.Clear();
                                dbQuery = "SELECT TPI_CODE_MAPPING.ROW_ID,RMX_CODE_ID,TPI_CODE_ID,RM.STATE_ID || ' ' || RM.STATE_NAME RM_CODE,TPA.STATE_ID || ' ' || TPA.STATE_NAME TPA_SYS FROM TPI_CODE_MAPPING,STATES RM,STATES TPA WHERE RMX_TABLE_ID = ~codeType~ ";
                                dbQuery = dbQuery + " AND TPI_SYSTEM_ID = 0 AND INTERFACE_ROW_ID = " + Convert.ToInt32(processType);
                                dbQuery = dbQuery + " AND RM.STATE_ROW_ID = RMX_CODE_ID AND TPA.STATE_ROW_ID = TPI_CODE_ID";
                                dictParams.Add("codeType", codeType);
                            }
                            else
                            {
                                dictParams.Clear();
                                dbQuery = "SELECT TPI_CODE_MAPPING.ROW_ID,RMX_CODE_ID,TPI_CODE_ID,RM.STATE_ID + ' ' + RM.STATE_NAME RM_CODE,TPA.STATE_ID + ' ' + TPA.STATE_NAME TPA_SYS FROM TPI_CODE_MAPPING,STATES RM,STATES TPA WHERE RMX_TABLE_ID = ~codeType~ ";
                                dbQuery = dbQuery + " AND TPI_SYSTEM_ID = 0 AND INTERFACE_ROW_ID = " + Convert.ToInt32(processType);
                                dbQuery = dbQuery + " AND RM.STATE_ROW_ID = RMX_CODE_ID AND TPA.STATE_ROW_ID = TPI_CODE_ID";
                                dictParams.Add("codeType", codeType);
                            }
                        }
                        else
                        {
                            if (DbFactory.GetDatabaseType(this.connString) == eDatabaseType.DBMS_IS_ORACLE)
                            {
                                dictParams.Clear();
                                dbQuery = "SELECT TPI_CODE_MAPPING.ROW_ID,RMX_CODE_ID,TPI_CODE_ID,RM.SHORT_CODE || ' ' || RM.CODE_DESC RM_CODE,TPA.STATE_ID || ' ' || TPA.STATE_NAME TPA_SYS FROM TPI_CODE_MAPPING,CODES_TEXT RM,STATES TPA WHERE RMX_TABLE_ID = ~codeType~ ";
                                dbQuery = dbQuery + " AND TPI_SYSTEM_ID = 0 AND INTERFACE_ROW_ID = " + Convert.ToInt32(processType);
                                dbQuery = dbQuery + " AND RM.CODE_ID = RMX_CODE_ID AND TPA.STATE_ROW_ID = TPI_CODE_ID";
                                dictParams.Add("codeType", codeType);
                            }
                            else
                            {
                                dictParams.Clear();
                                dbQuery = "SELECT TPI_CODE_MAPPING.ROW_ID,RMX_CODE_ID,TPI_CODE_ID,RM.SHORT_CODE + ' ' + RM.CODE_DESC RM_CODE,TPA.STATE_ID + ' ' + TPA.STATE_NAME TPA_SYS FROM TPI_CODE_MAPPING,CODES_TEXT RM,STATES TPA WHERE RMX_TABLE_ID = ~codeType~ ";
                                dbQuery = dbQuery + " AND TPI_SYSTEM_ID = 0 AND INTERFACE_ROW_ID = " + Convert.ToInt32(processType);
                                dbQuery = dbQuery + " AND RM.CODE_ID = RMX_CODE_ID AND TPA.STATE_ROW_ID = TPI_CODE_ID";
                                dictParams.Add("codeType", codeType);
                            }
                        }
                    }
                    else if (rmTableId == iStateTableId)
                    {
                        if (DbFactory.GetDatabaseType(this.connString) == eDatabaseType.DBMS_IS_ORACLE)
                        {
                            dictParams.Clear();
                            dbQuery = "SELECT TC.ROW_ID,TC.RMX_CODE_ID,TC.TPI_CODE_ID,C.SHORT_CODE || ' ' || CT.CODE_DESC RM_CODE, RM.STATE_ID || ' ' || RM.STATE_NAME TPA_SYS FROM TPI_CODE_MAPPING TC, CODES C,CODES_TEXT CT,STATES RM WHERE TC.RMX_TABLE_ID = ~codeType~ ";
                            dbQuery = dbQuery + " AND TPI_SYSTEM_ID = 0 AND INTERFACE_ROW_ID = " + Convert.ToInt32(processType);
                            dbQuery = dbQuery + " AND C.CODE_ID = TPI_CODE_ID AND CT.CODE_ID = C.CODE_ID AND RM.STATE_ROW_ID = RMX_CODE_ID";
                            dictParams.Add("codeType", codeType);
                        }
                        else
                        {
                            dictParams.Clear();
                            dbQuery = "SELECT TC.ROW_ID,TC.RMX_CODE_ID,TC.TPI_CODE_ID,C.SHORT_CODE + ' ' + CT.CODE_DESC RM_CODE, RM.STATE_ID + ' '+ RM.STATE_NAME TPA_SYS FROM TPI_CODE_MAPPING TC, CODES C,CODES_TEXT CT,STATES RM WHERE TC.RMX_TABLE_ID = ~codeType~ ";
                            dbQuery = dbQuery + " AND TPI_SYSTEM_ID = 0 AND INTERFACE_ROW_ID = " + Convert.ToInt32(processType);
                            dbQuery = dbQuery + " AND C.CODE_ID = TPI_CODE_ID AND CT.CODE_ID = C.CODE_ID AND RM.STATE_ROW_ID = RMX_CODE_ID";
                            dictParams.Add("codeType", codeType);
                        }
                    }
                    else
                    {
                        if (DbFactory.GetDatabaseType(this.connString) == eDatabaseType.DBMS_IS_ORACLE)
                        {
                            dbQuery = "SELECT TPI_CODE_MAPPING.ROW_ID,RMX_CODE_ID,TPI_CODE_ID,RM.SHORT_CODE || ' ' || RM.CODE_DESC RM_CODE,TPA.SHORT_CODE || ' ' || TPA.CODE_DESC TPA_SYS FROM TPI_CODE_MAPPING,CODES_TEXT RM,CODES_TEXT TPA, TPI_MAP_TABLES TM WHERE TPI_CODE_MAPPING.RMX_TABLE_ID = " + codeType;
                            dbQuery = dbQuery + " AND TPI_CODE_MAPPING.TPI_SYSTEM_ID = 0 AND TPI_CODE_MAPPING.INTERFACE_ROW_ID = " + Convert.ToInt32(processType);
                            dbQuery = dbQuery + " AND RM.CODE_ID = RMX_CODE_ID AND TPA.CODE_ID = TPI_CODE_ID";
                            dbQuery = dbQuery + " AND TM.RMX_TABLE_ID = " + rmCodeType + " AND TM.TPI_TABLE_ID = " + codeType + " AND TM.TPI_MAP_ROW_ID = TPI_CODE_MAPPING.TPI_MAP_ROW_ID AND TPI_CODE_MAPPING.INTERFACE_ROW_ID = TM.INTERFACE_ROW_ID ";
                        }
                        else
                        {
                            dbQuery = "SELECT TPI_CODE_MAPPING.ROW_ID,RMX_CODE_ID,TPI_CODE_ID,RM.SHORT_CODE + ' ' + RM.CODE_DESC RM_CODE,TPA.SHORT_CODE + ' ' + TPA.CODE_DESC TPA_SYS FROM TPI_CODE_MAPPING,CODES_TEXT RM,CODES_TEXT TPA, TPI_MAP_TABLES TM WHERE TPI_CODE_MAPPING.RMX_TABLE_ID = " + codeType;
                            dbQuery = dbQuery + " AND TPI_CODE_MAPPING.TPI_SYSTEM_ID = 0 AND TPI_CODE_MAPPING.INTERFACE_ROW_ID = " + Convert.ToInt32(processType);
                            dbQuery = dbQuery + " AND RM.CODE_ID = RMX_CODE_ID AND TPA.CODE_ID = TPI_CODE_ID ";
                            dbQuery = dbQuery + " AND TM.RMX_TABLE_ID = " + rmCodeType + " AND TM.TPI_TABLE_ID = " + codeType + " AND TM.TPI_MAP_ROW_ID = TPI_CODE_MAPPING.TPI_MAP_ROW_ID AND TPI_CODE_MAPPING.INTERFACE_ROW_ID = TM.INTERFACE_ROW_ID ";
                        }
                    }

                    using (objDbReader = DbFactory.ExecuteReader(this.connString, dbQuery, dictParams))
                    {
                        string sKey = string.Empty;
                        while (objDbReader.Read())
                        {
                            objElemTemp = p_objXmlDocument.CreateElement("MappedCodes");
                            objElemTemp.SetAttribute("RMCode", Conversion.ConvertObjToStr(objDbReader.GetValue("RM_CODE")));
                            objElemTemp.SetAttribute("TPASysCode", Conversion.ConvertObjToStr(objDbReader.GetValue("TPA_SYS")));
                            objElemTemp.SetAttribute("RowId", Conversion.ConvertObjToStr(objDbReader.GetValue("ROW_ID")));
                            sKey = Conversion.ConvertObjToStr(objDbReader.GetValue("RMX_CODE_ID"));
                            objElemTemp.SetAttribute("Key", sKey);
                            p_objXmlDocument.FirstChild.AppendChild(objElemTemp);
                        }
                    }
                }
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.Get.Error", this.clientId), p_objEx);
            }
            finally
            {
                objElemParent = null;
                objElemChild = null;
                objElemTemp = null;
            }

            return p_objXmlDocument;
        }

        /// <summary>
        /// SaveTPACodeInfo.
        /// </summary>
        /// <param name="p_objInputXMLDoc"></param>
        /// <param name="sError"></param>
        /// <returns></returns>
        public bool SaveTPACodeInfo(XmlDocument p_objInputXMLDoc, out string sError)
        {
            string dbQuery = "";
            DbConnection objCon = null;
            XmlElement objTPASysXMLEle = null;
            string tpaSystemId = string.Empty;
            string rmCodeId = string.Empty;
            string tpaSysCodeId = string.Empty;
            string codeType = string.Empty;
            string processId = string.Empty;
            int mappingCount = 0;
            int tpiMapRowId = 0;
            string rmCodeType = string.Empty;
            try
            {
                objTPASysXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//TPACodeMapping/AddCode");
                tpaSystemId = objTPASysXMLEle.GetElementsByTagName("TPASystemName").Item(0).InnerText;
                rmCodeId = objTPASysXMLEle.GetElementsByTagName("RMCode").Item(0).InnerText;
                tpaSysCodeId = objTPASysXMLEle.GetElementsByTagName("TPASysCode").Item(0).InnerText;
                rmCodeType = objTPASysXMLEle.GetElementsByTagName("RMCodeType").Item(0).InnerText;
                if (string.IsNullOrEmpty(tpaSystemId))
                {
                    tpaSystemId = "0";
                }

                codeType = objTPASysXMLEle.GetElementsByTagName("CodeType").Item(0).InnerText;
                processId = objTPASysXMLEle.GetElementsByTagName("ProcessType").Item(0).InnerText;
                if (string.IsNullOrEmpty(processId))
                {
                    processId = "0";
                }

                dbQuery = "SELECT COUNT(*) FROM TPI_CODE_MAPPING WHERE RMX_CODE_ID = " + rmCodeId + " AND TPI_CODE_ID = " + tpaSysCodeId + " AND RMX_TABLE_ID = " +
                    codeType + " AND TPI_SYSTEM_ID = " + tpaSystemId + " AND INTERFACE_ROW_ID = " + processId;
                using (objCon = DbFactory.GetDbConnection(this.connString))
                {
                    objCon.Open();
                    mappingCount = Conversion.ConvertObjToInt(objCon.ExecuteScalar(dbQuery), this.clientId);
                }

                if (mappingCount > 0)
                {
                    sError = "Code Mapping already exists.";
                }
                else
                {
                    tpiMapRowId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.connString, string.Format("SELECT TPI_MAP_ROW_ID FROM TPI_MAP_TABLES WHERE TPI_TABLE_ID = {0} AND RMX_TABLE_ID = {1} AND INTERFACE_ROW_ID={2}", codeType, rmCodeType, processId)), this.clientId);

                    dbQuery = string.Empty;
                    dbQuery = "INSERT INTO TPI_CODE_MAPPING(ROW_ID,RMX_CODE_ID,TPI_CODE_ID,RMX_TABLE_ID,TPI_SYSTEM_ID,INTERFACE_ROW_ID,TPI_MAP_ROW_ID)" +
                                "VALUES(" + Claims.Common.Utilities.GetNextUID(this.connString, "TPI_CODE_MAPPING", this.clientId) + "," + rmCodeId + "," + tpaSysCodeId + "," +
                                codeType + "," + tpaSystemId + "," + processId + "," + tpiMapRowId + ")";

                    using (objCon = DbFactory.GetDbConnection(this.connString))
                    {
                        objCon.Open();
                        objCon.ExecuteNonQuery(dbQuery);
                    }

                    sError = string.Empty;
                }

                return true;
            }
            catch (RMAppException p_objRMExp)
            {
                throw p_objRMExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.Save.Error", this.clientId), p_objExp);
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
        /// DeleteTPACodeMapping.
        /// </summary>
        /// <param name="p_objXmlDocument">p_objXmlDocument.</param>
        /// <returns>XmlDocument.</returns>
        public XmlDocument DeleteTPACodeMapping(XmlDocument p_objXmlDocument)
        {
            string rowId = string.Empty;
            XmlElement objElm = null;
            DbConnection objConn = null;
            string dbQuery = string.Empty;
            string processId = string.Empty;
            try
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//DeletedCode");
                if (objElm != null)
                {
                    rowId = objElm.InnerText;
                }

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//ProcessType");
                if (objElm != null)
                {
                    processId = objElm.InnerText;
                }

                if (string.IsNullOrEmpty(processId))
                {
                    processId = "0";
                }

                using (objConn = DbFactory.GetDbConnection(this.connString))
                {
                    objConn.Open();

                    if (!string.IsNullOrEmpty(rowId))
                    {
                        dbQuery = "DELETE FROM TPI_CODE_MAPPING  WHERE ROW_ID IN (" + rowId + ") AND INTERFACE_ROW_ID = " + processId;
                    }

                    objConn.ExecuteNonQuery(dbQuery);
                }

                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.Delete.Error", this.clientId), p_objEx);
            }
            finally
            {
                objElm = null;
            }
        }

        /// <summary>
        /// AddNewMapping.
        /// </summary>
        /// <param name="p_objInputXMLDoc"></param>
        /// <param name="sError"></param>
        /// <returns></returns>
        public bool AddNewMapping(XmlDocument p_objInputXMLDoc, out string sError)
        {
            string dbQuery = string.Empty;
            string dbQueryTPA = string.Empty;
            DbConnection objCon = null;
            DbConnection objConn = null;
            XmlElement objTPASysXMLEle = null;
            string sTPASystemName = string.Empty;
            string sTPAName = string.Empty;
            string sLossCode = string.Empty;
            string sReserveType = string.Empty;
            string sReserveAmount = string.Empty;
            string sCoverageLossLOBID = string.Empty;
            int iTPACount = 0;
            int iTPAId = 0;
            try
            {
                objTPASysXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//TPACodeMappingAdaptor/AddCode");
                sTPASystemName = objTPASysXMLEle.GetElementsByTagName("TPASystemName").Item(0).InnerText;
                sTPAName = objTPASysXMLEle.GetElementsByTagName("TPAName").Item(0).InnerText;
                dbQueryTPA = "SELECT COUNT(*) FROM TPA_SYSTEM_NAME WHERE TPA_SYSTEM_NAME = '" + sTPASystemName + "'";
                using (objConn = DbFactory.GetDbConnection(this.connString))
                {
                    objConn.Open();
                    iTPACount = Conversion.ConvertObjToInt(objConn.ExecuteScalar(dbQueryTPA), this.clientId);
                    iTPAId = Claims.Common.Utilities.GetNextUID(this.connString, "TPA_SYSTEM_NAME", this.clientId);
                }

                if (iTPACount != 0)
                {
                    sError = "TPA Already Exist";
                }
                else
                {
                    ThirdPartySetupHelper thirdPartySetupHelper = new ThirdPartySetupHelper(this.connString, this.clientId, this.configKeys, this.connectionStrings);
                    thirdPartySetupHelper.InsertTPAMapTablesIntoGlossary(sTPASystemName, iTPAId);
                    dbQuery = "INSERT INTO TPA_SYSTEM_NAME(TPA_ROW_ID,TPA_SYSTEM_NAME,TPA_SYSTEM)" +
                           "VALUES(" + iTPAId + ",'" + sTPASystemName + "','" + sTPAName + "')";
                    using (objCon = DbFactory.GetDbConnection(this.connString))
                    {
                        objCon.Open();
                        objCon.ExecuteNonQuery(dbQuery);
                    }

                    sError = string.Empty;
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
        /// GetTPAMapping.
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        /// <returns></returns>
        public XmlDocument GetTPAMapping(XmlDocument p_objXmlDocument)
        {
            string dbQuery = string.Empty;
            XmlElement objElm = null;
            XmlElement objTPANode = null;
            XmlElement objElemTemp = null;
            DbReader objDbReader = null;
            try
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//TPACodeMappingAdaptor/AddCode");
                objTPANode = (XmlElement)p_objXmlDocument.CreateNode(XmlNodeType.Element, "AvailableTPAList", "");
                dbQuery = "SELECT TPA_ROW_ID,TPA_SYSTEM_NAME,TPA_SYSTEM FROM TPA_SYSTEM_NAME";
                using (objDbReader = DbFactory.GetDbReader(this.connString, dbQuery))
                {
                    while (objDbReader.Read())
                    {
                        objElemTemp = p_objXmlDocument.CreateElement("TPA");
                        objElemTemp.SetAttribute("TPARowID", Conversion.ConvertObjToStr(objDbReader.GetValue("TPA_ROW_ID")));
                        objElemTemp.SetAttribute("TPASystemName", Conversion.ConvertObjToStr(objDbReader.GetValue("TPA_SYSTEM_NAME")));
                        objElemTemp.SetAttribute("TPAName", Conversion.ConvertObjToStr(objDbReader.GetValue("TPA_SYSTEM")));
                        objTPANode.AppendChild(objElemTemp);
                    }
                }

                p_objXmlDocument.FirstChild.AppendChild(objTPANode);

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
        /// DeleteTPAMapping.
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        /// <returns></returns>
        public XmlDocument DeleteTPAMapping(XmlDocument p_objXmlDocument)
        {
            string rowId = string.Empty;
            XmlElement objElm = null;
            string dbQuery = string.Empty;
            string dbQueryTPA = string.Empty;
            DbReader objReader = null;
            Dictionary<string, string> dictParams = null;
            int iTPATableId = 0;
            try
            {
                dictParams = new Dictionary<string, string>();
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//DeletedCode");
                if (objElm != null)
                {
                    rowId = objElm.InnerText;
                }

                if (!string.IsNullOrEmpty(rowId))
                {
                    dbQuery = "SELECT TPI_TABLE_ID FROM TPI_MAP_TABLES WHERE TPI_SYSTEM_ID IN(" + rowId + ")";
                }

                using (objReader = DbFactory.GetDbReader(this.connString, dbQuery))
                {
                    while (objReader.Read())
                    {
                        dictParams.Clear();
                        iTPATableId = objReader.GetInt(0);
                        dictParams.Add("iTPATableId", Convert.ToString(iTPATableId));
                        dbQueryTPA = "DELETE FROM GLOSSARY WHERE TABLE_ID = ~iTPATableId~ ";
                        DbFactory.ExecuteNonQuery(this.connString, dbQueryTPA, dictParams);
                        dbQueryTPA = "DELETE FROM GLOSSARY_TEXT WHERE TABLE_ID = ~iTPATableId~ ";
                        DbFactory.ExecuteNonQuery(this.connString, dbQueryTPA, dictParams);
                    }
                }

                if (!string.IsNullOrEmpty(rowId))
                {
                    dbQuery = "DELETE FROM TPI_MAP_TABLES WHERE TPI_SYSTEM_ID IN(" + rowId + ")";
                }

                DbFactory.ExecuteNonQuery(this.connString, dbQuery);

                if (!string.IsNullOrEmpty(rowId))
                {
                    dbQuery = "DELETE FROM TPA_SYSTEM_NAME WHERE TPA_ROW_ID IN(" + rowId + ")";
                }

                DbFactory.ExecuteNonQuery(this.connString, dbQuery);
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.DeleteTPA.Error", this.clientId), p_objEx);
            }
            finally
            {
                objElm = null;
            }
        }

        /// <summary>
        /// RefershNewMapping.
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        /// <returns></returns>
        public XmlDocument RefershNewMapping(XmlDocument p_objXmlDocument)
        {
            string dbQueryTPA = string.Empty;
            DbReader objDbReader = null;
            LocalCache objCache = null;

            try
            {
                dbQueryTPA = "SELECT TPA_ROW_ID,TPA_SYSTEM_NAME FROM TPA_SYSTEM_NAME";
                using (objDbReader = DbFactory.GetDbReader(this.connString, dbQueryTPA))
                {
                    ThirdPartySetupHelper thirdPartySetupHelper = new ThirdPartySetupHelper(this.connString, this.clientId, this.configKeys, this.connectionStrings);
                    while (objDbReader.Read())
                    {
                        string tpaName = string.Empty;
                        int tpaId = 0;
                        tpaName = Conversion.ConvertObjToStr(objDbReader.GetValue("TPA_SYSTEM_NAME"));
                        tpaId = Conversion.ConvertObjToInt(objDbReader.GetValue("TPA_ROW_ID"), this.clientId);
                        thirdPartySetupHelper.InsertTPAMapTablesIntoGlossary(tpaName, tpaId);
                    }
                }

                return p_objXmlDocument;
            }
            catch (RMAppException p_objRMExp)
            {
                throw p_objRMExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.SaveTPA.Error", this.clientId), p_objExp);
            }
        }

        /// <summary>
        /// GetProcessTypes.
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        /// <returns></returns>
        public XmlDocument GetProcessTypes(XmlDocument p_objXmlDocument)
        {
            XmlDocument objDOM = null;
            XmlElement objElemParent = null;
            XmlElement objElemChild = null;
            XmlElement objElemTemp = null;
            DbReader objReader = null;
            DbConnection objCon = null;
            string dbQuery = null;
            string value = string.Empty;
            bool isMarkTPA = false;
            bool isAvailProcess = false;
            int nextUID = 0;
            string processId = string.Empty;
            string processName = string.Empty;
            try
            {
                objDOM = new XmlDocument();
                objElemParent = objDOM.CreateElement("AvailableProcess");
                objDOM.AppendChild(objElemParent);
                objElemChild = objDOM.CreateElement("SystemName");
                dbQuery = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = 'USE_DCI_FIELDS'";
                using (objReader = DbFactory.GetDbReader(this.connString, dbQuery))
                {
                    if (objReader.Read())
                    {
                        isAvailProcess = objReader.GetBoolean(0);
                        if (isAvailProcess)
                        {
                            dbQuery = string.Empty;
                            dbQuery = "SELECT INTERFACE_ROW_ID,INTERFACE_SYSTEM FROM TPI_INTERFACE_NAME WHERE INTERFACE_SYSTEM = 'DCI'";
                            using (objReader = DbFactory.GetDbReader(this.connString, dbQuery))
                            {
                                if (objReader.Read())
                                {
                                    processId = Conversion.ConvertObjToStr(objReader.GetValue("INTERFACE_ROW_ID"));
                                    processName = Conversion.ConvertObjToStr(objReader.GetValue("INTERFACE_SYSTEM"));
                                }
                                else
                                {
                                    dbQuery = string.Empty;
                                    nextUID = Claims.Common.Utilities.GetNextUID(this.connString, "TPI_INTERFACE_NAME", this.clientId);
                                    processId = Conversion.ConvertObjToStr(nextUID);
                                    processName = "DCI";
                                    dbQuery = "INSERT INTO TPI_INTERFACE_NAME VALUES (" + nextUID + ", 'DCI')";
                                    objCon = DbFactory.GetDbConnection(this.connString);
                                    objCon.Open();
                                    objCon.ExecuteNonQuery(dbQuery);
                                }
                            }

                            objElemTemp = objDOM.CreateElement("option");
                            value = processId;
                            objElemTemp.SetAttribute("value", value);
                            objElemTemp.InnerText = processName;
                            objElemChild.AppendChild(objElemTemp);
                        }
                    }
                }

                isAvailProcess = false;
                dbQuery = string.Empty;
                dbQuery = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = 'USE_CLUE_FIELDS'";
                using (objReader = DbFactory.GetDbReader(this.connString, dbQuery))
                {
                    if (objReader.Read())
                    {
                        isAvailProcess = objReader.GetBoolean(0);
                        if (isAvailProcess)
                        {
                            dbQuery = string.Empty;
                            dbQuery = "SELECT INTERFACE_ROW_ID,INTERFACE_SYSTEM FROM TPI_INTERFACE_NAME WHERE INTERFACE_SYSTEM = 'CLUE'";
                            objReader = DbFactory.GetDbReader(this.connString, dbQuery);
                            if (objReader.Read())
                            {
                                processId = Conversion.ConvertObjToStr(objReader.GetValue("INTERFACE_ROW_ID"));
                                processName = Conversion.ConvertObjToStr(objReader.GetValue("INTERFACE_SYSTEM"));
                            }
                            else
                            {
                                dbQuery = string.Empty;
                                nextUID = Claims.Common.Utilities.GetNextUID(this.connString, "TPI_INTERFACE_NAME", this.clientId);
                                processId = Conversion.ConvertObjToStr(nextUID);
                                processName = "CLUE";
                                dbQuery = "INSERT INTO TPI_INTERFACE_NAME VALUES (" + nextUID + ", 'CLUE')";
                                objCon = DbFactory.GetDbConnection(this.connString);
                                objCon.Open();
                                objCon.ExecuteNonQuery(dbQuery);
                            }

                            objElemTemp = objDOM.CreateElement("option");
                            value = processId;
                            objElemTemp.SetAttribute("value", value);
                            objElemTemp.InnerText = processName;
                            objElemChild.AppendChild(objElemTemp);
                        }
                    }
                }

                dbQuery = string.Empty;
                dbQuery = "SELECT INTERFACE_ROW_ID,INTERFACE_SYSTEM FROM TPI_INTERFACE_NAME WHERE INTERFACE_SYSTEM NOT IN ('CLUE','DCI','TPA' )";
                using (objReader = DbFactory.GetDbReader(this.connString, dbQuery))
                {
                    while (objReader.Read())
                    {
                        processId = Conversion.ConvertObjToStr(objReader.GetValue("INTERFACE_ROW_ID"));
                        processName = Conversion.ConvertObjToStr(objReader.GetValue("INTERFACE_SYSTEM"));
                        objElemTemp = objDOM.CreateElement("option");
                        value = processId;
                        objElemTemp.SetAttribute("value", value);
                        objElemTemp.InnerText = processName;
                        objElemChild.AppendChild(objElemTemp);
                    }
                }

                dbQuery = string.Empty;
                dbQuery = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = 'USE_TPA'";
                using (objReader = DbFactory.GetDbReader(this.connString, dbQuery))
                {
                    if (objReader.Read())
                    {
                        isMarkTPA = objReader.GetBoolean(0);
                        if (isMarkTPA)
                        {
                            objElemTemp = objDOM.CreateElement("option");
                            value = "0";
                            objElemTemp.SetAttribute("value", value);
                            objElemTemp.InnerText = "TPA";
                            objElemChild.AppendChild(objElemTemp);
                        }
                    }

                    objDOM.FirstChild.AppendChild(objElemChild);
                }

                return objDOM;
            }
            catch (RMAppException p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.GetAvailableProcess.Error", this.clientId), p_objEx);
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
        /// GetAvailableProcess.
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        /// <returns></returns>
        public XmlDocument GetAvailableProcess(XmlDocument p_objXmlDocument)
        {
            string dbQuery = string.Empty;
            XmlElement objElm = null;
            XmlElement objProcessNode = null;
            XmlElement objElemTemp = null;
            DbReader objDbReader = null;
            bool isMarkTPA = false;
            try
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//TPACodeMappingAdaptor/AddCode");
                objProcessNode = (XmlElement)p_objXmlDocument.CreateNode(XmlNodeType.Element, "AvailableProcessList", "");

                dbQuery = "SELECT INTERFACE_ROW_ID,INTERFACE_SYSTEM FROM TPI_INTERFACE_NAME";
                using (objDbReader = DbFactory.GetDbReader(this.connString, dbQuery))
                {
                    while (objDbReader.Read())
                    {
                        objElemTemp = p_objXmlDocument.CreateElement("ProcessType");
                        objElemTemp.SetAttribute("ProcessRowID", Conversion.ConvertObjToStr(objDbReader.GetValue("INTERFACE_ROW_ID")));
                        objElemTemp.SetAttribute("ProcessName", Conversion.ConvertObjToStr(objDbReader.GetValue("INTERFACE_SYSTEM")));
                        objProcessNode.AppendChild(objElemTemp);
                    }
                }
                dbQuery = string.Empty;
                dbQuery = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = 'USE_TPA'";
                using (objDbReader = DbFactory.GetDbReader(this.connString, dbQuery))
                {
                    if (objDbReader.Read())
                    {
                        isMarkTPA = objDbReader.GetBoolean(0);
                        if (isMarkTPA)
                        {
                            objElemTemp = p_objXmlDocument.CreateElement("ProcessType");
                            objElemTemp.SetAttribute("ProcessRowID", "0");
                            objElemTemp.SetAttribute("ProcessName", "TPA");
                            objProcessNode.AppendChild(objElemTemp);
                        }
                    }
                }

                p_objXmlDocument.FirstChild.AppendChild(objProcessNode);
                return p_objXmlDocument;
            }
            catch (RMAppException p_objRMExp)
            {
                throw p_objRMExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.GetProcessMapping.Error", this.clientId), p_objExp);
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
        /// AddNewProcess.
        /// </summary>
        /// <param name="p_objInputXMLDoc"></param>
        /// <param name="sError"></param>
        /// <returns></returns>
        public bool AddNewProcess(XmlDocument p_objInputXMLDoc, out string sError)
        {
            string dbQuery = string.Empty;
            string sqlProcess = string.Empty;
            XmlElement objProcessSysXMLEle = null;
            string processName = string.Empty;
            int processCount = 0;
            int processId = 0;
            try
            {
                objProcessSysXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//TPACodeMappingAdaptor/AddCode");

                if (objProcessSysXMLEle.GetElementsByTagName("ProcessName") != null)
                {
                    processName = objProcessSysXMLEle.GetElementsByTagName("ProcessName").Item(0).InnerText;
                }

                sqlProcess = "SELECT COUNT(*) FROM TPI_INTERFACE_NAME WHERE INTERFACE_SYSTEM = '" + processName + "'";
                processCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.connString, sqlProcess), this.clientId);
                processId = Claims.Common.Utilities.GetNextUID(this.connString, "TPI_INTERFACE_NAME", this.clientId);
                if (processCount != 0)
                {
                    sError = Globalization.GetString("TPACodeMapping.SaveProcess.Validation", this.clientId);
                }
                else
                {
                    dbQuery = "INSERT INTO TPI_INTERFACE_NAME(INTERFACE_ROW_ID,INTERFACE_SYSTEM)" +
                           "VALUES(" + processId + ", '" + processName + "')";
                    DbFactory.ExecuteNonQuery(this.connString, dbQuery);
                    sError = string.Empty;
                }

                return true;
            }
            catch (RMAppException p_objRMExp)
            {
                throw p_objRMExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.SaveProcess.Error", this.clientId), p_objExp);
            }
            finally
            {
                if (objProcessSysXMLEle != null)
                {
                    objProcessSysXMLEle = null;
                }
            }
        }

        /// <summary>
        /// DeleteProcessMapping.
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        /// <returns></returns>
        public XmlDocument DeleteProcessMapping(XmlDocument p_objXmlDocument)
        {
            string rowId = string.Empty;
            XmlElement objElm = null;
            string dbQuery = string.Empty;
            string sSQLProcess = string.Empty;
            try
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//DeletedCode");
                if (objElm != null)
                {
                    rowId = objElm.InnerText;
                }

                if (!string.IsNullOrEmpty(rowId))
                {
                    dbQuery = "DELETE FROM TPI_INTERFACE_NAME WHERE INTERFACE_ROW_ID IN(" + rowId + ")";
                }

                DbFactory.ExecuteNonQuery(this.connString, dbQuery);
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.DeleteTPA.Error", this.clientId), p_objEx);
            }
            finally
            {
                objElm = null;
            }
        }
    }
}
