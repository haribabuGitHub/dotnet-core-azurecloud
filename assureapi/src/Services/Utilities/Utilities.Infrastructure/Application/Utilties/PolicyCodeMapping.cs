using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;
using Utilities = Claims.Common.Utilities;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    public class PolicyCodeMapping
    {
        string m_sConnString = string.Empty;
        private int m_iClientId = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        public PolicyCodeMapping(string p_sConnectString, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			m_sConnString=p_sConnectString;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }

        public XmlDocument Get(XmlDocument p_objXmlDocument)
        {
            XmlDocument objDOM = null;
            XmlElement objElemParent = null;
            XmlElement objElemChild = null;
            XmlElement objElemTemp = null;
            DbReader objReader = null;
            String sSql = null;
            string sPolicysystemTypeCode = string.Empty;
            string sValue = string.Empty;
            try
            {            
                sPolicysystemTypeCode = p_objXmlDocument.SelectSingleNode("PolicySystemTypeCode").InnerText;
                sSql = " SELECT RMX_TABLE_ID,GLOSSARY_TEXT.TABLE_NAME, INCLUDE_CLAIM_TYPE FROM PS_MAP_TABLES,GLOSSARY_TEXT WHERE PS_MAP_TABLES.RMX_TABLE_ID=GLOSSARY_TEXT.TABLE_ID AND POLICY_SYSTEM_TYPE_ID = " + sPolicysystemTypeCode;
                objReader = DbFactory.GetDbReader(m_sConnString, sSql);
                objDOM = new XmlDocument();
                objElemParent = objDOM.CreateElement("PolicyCodeMapping");
                objDOM.AppendChild(objElemParent);
                objElemChild = objDOM.CreateElement("CodeTypes");
                while (objReader.Read())
                {
                    objElemTemp = objDOM.CreateElement("option");
                    sValue = Conversion.ConvertObjToStr(objReader.GetValue("RMX_TABLE_ID")) + "|" + Conversion.ConvertObjToStr(objReader.GetValue("INCLUDE_CLAIM_TYPE"));
                    objElemTemp.SetAttribute("value", sValue);                    
                    objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TABLE_NAME"));
                    objElemChild.AppendChild(objElemTemp);

                }

                objDOM.FirstChild.AppendChild(objElemChild);
                objReader.Close();

                return objDOM;
            }
            catch (RMAppException p_objEx)
            {
                
                throw new RMAppException(Globalization.GetString("PolicyCodeMapping.Get.Error",m_iClientId), p_objEx);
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
                if (!objReader.IsClosed)
                {
                    objReader.Close();
                    objReader.Dispose();
                }
                objReader = null;
            }

        }
        public XmlDocument GetCodeDetails(XmlDocument p_objXmlDocument)
        {
            XmlNode objElemParent = null;
            XmlElement objElemChild = null;
            XmlElement objElemTemp = null;
            DbReader objDbReader = null;
            String sSql = null;
            string sTableName = string.Empty;
            string sCodeType = string.Empty;
            string sMultipleRelationship = string.Empty;
            string sPolicySystemTypeId = string.Empty;
            string sPSTableID = string.Empty;
            string sTableNmsuffix =string.Empty, sTableNm = string.Empty, sPolicySystemID = string.Empty;  
            string sMappingTablePrefix = string.Empty; 
            string sIncludeClaimType = string.Empty;
            LocalCache objcache = null;
            try
            {
                objElemParent = p_objXmlDocument.SelectSingleNode("PolicyCodeMapping");
                sCodeType= p_objXmlDocument.SelectSingleNode("//PolicyCodeMapping/SelectedCodeType").InnerText;

                sPolicySystemTypeId = p_objXmlDocument.SelectSingleNode("//PolicyCodeMapping/PolicySystemTypeCode").InnerText;
                sPolicySystemID = p_objXmlDocument.SelectSingleNode("//PolicyCodeMapping/PolicySystemID").InnerText;

                sSql = "SELECT MULTIPLE_RELATIONSHIP, SYSTEM_TABLE_NAME, INCLUDE_CLAIM_TYPE FROM PS_MAP_TABLES, GLOSSARY WHERE POLICY_SYSTEM_TYPE_ID= " + sPolicySystemTypeId + " AND RMX_TABLE_ID = " + sCodeType + " AND GLOSSARY.TABLE_ID = " + sCodeType;
                objDbReader = DbFactory.GetDbReader(m_sConnString, sSql);
                if (objDbReader.Read())
                {
                    sMultipleRelationship = Conversion.ConvertObjToStr(objDbReader.GetValue(0));
                    sTableNmsuffix = Conversion.ConvertObjToStr(objDbReader.GetValue(1));
                    sIncludeClaimType = Conversion.ConvertObjToStr(objDbReader.GetValue(2));
                }
                objDbReader.Close();

                sSql = "SELECT TABLE_PREFIX FROM POLICY_X_WEB WHERE POLICY_SYSTEM_ID =" + sPolicySystemID;
                objDbReader = DbFactory.GetDbReader(m_sConnString, sSql);
                if (objDbReader.Read())
                {
                   
                    sMappingTablePrefix = Conversion.ConvertObjToStr(objDbReader.GetValue(0));
                }

                if (Conversion.ConvertStrToInteger(sMultipleRelationship) == 1)
                {
                    
                    
                    sTableNm = sMappingTablePrefix.Trim() + "_" + sTableNmsuffix.Trim() + "(M)";
                }
                else
                {
                    
                    
                    sTableNm = sMappingTablePrefix.Trim() + "_" + sTableNmsuffix.Trim();
                }
                sSql = "SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME ='" + sTableNm + "'";
                objDbReader = DbFactory.GetDbReader(m_sConnString, sSql);
                if (objDbReader.Read())
                {
                    sPSTableID = Conversion.ConvertObjToStr(objDbReader.GetValue(0));
                }
                if (sPSTableID == string.Empty)
                    sPSTableID = "0";
                objcache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings);
                int iStateTableId = objcache.GetTableId("STATES");
                int iPolicyStatusTableId = objcache.GetTableId("POLICY_STATUS");          
                if (sCodeType == iStateTableId.ToString())
                {
                    if (DbFactory.IsOracleDatabase(m_sConnString))
                    {
                        sSql = "SELECT STATE_NAME ||' (' || STATE_ID ||')' CODE_DESC, STATE_ROW_ID CODE_ID,STATE_ID SHORT_CODE FROM STATES WHERE STATE_ROW_ID NOT IN (SELECT RMX_CODE_ID FROM POLICY_CODE_MAPPING WHERE POLICY_SYSTEM_ID = " + sPolicySystemID + " AND RMX_TABLE_ID=" + iStateTableId + ") AND STATE_NAME IS NOT NULL AND DELETED_FLAG <> -1 ORDER BY STATE_NAME";
                        if (sIncludeClaimType == "1")
                        {
                            sSql = "SELECT STATE_NAME ||' (' || STATE_ID ||')' CODE_DESC, STATE_ROW_ID CODE_ID,STATE_ID SHORT_CODE FROM STATES WHERE STATE_NAME IS NOT NULL AND DELETED_FLAG <> -1 ORDER BY STATE_NAME";
                        }

                    }
                    else
                    {
                        sSql = "SELECT STATE_NAME +' (' + STATE_ID +')' CODE_DESC, STATE_ROW_ID CODE_ID,STATE_ID  SHORT_CODE FROM STATES WHERE STATE_ROW_ID NOT IN (SELECT RMX_CODE_ID FROM POLICY_CODE_MAPPING WHERE POLICY_SYSTEM_ID = " + sPolicySystemID + " AND RMX_TABLE_ID=" + iStateTableId + ") AND STATE_NAME IS NOT NULL AND DELETED_FLAG <> -1 ORDER BY STATE_NAME";
                        if (sIncludeClaimType == "1")
                        {
                            sSql = "SELECT STATE_NAME +' (' + STATE_ID +')' CODE_DESC, STATE_ROW_ID CODE_ID,STATE_ID SHORT_CODE FROM STATES WHERE STATE_NAME IS NOT NULL AND DELETED_FLAG <> -1 ORDER BY STATE_NAME";
                        }
                        
                    }
                }
                else if (sCodeType == iPolicyStatusTableId.ToString())
                {
                    sSql = "SELECT CODE_DESC,CODES_TEXT.CODE_ID,CODES_TEXT.SHORT_CODE FROM CODES,CODES_TEXT,GLOSSARY WHERE  GLOSSARY.TABLE_ID = " + sCodeType + " AND GLOSSARY.TABLE_ID = CODES.TABLE_ID AND CODES.CODE_ID= CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG <> -1 ";
                }
                else
                {
                    if (sCodeType == objcache.GetTableId("ROLE_CODES").ToString())
                    {
                        sSql = "SELECT TABLE_NAME AS CODE_DESC,GL.TABLE_ID as CODE_ID, TABLE_NAME AS SHORT_CODE  FROM GLOSSARY_TEXT GLT,GLOSSARY GL WHERE GLT.TABLE_ID=GL.TABLE_ID AND GL.GLOSSARY_TYPE_CODE IN (4,7) AND ";
                        sSql = sSql + "GL.TABLE_ID IN (SELECT GT.TABLE_ID tableId FROM CODE_X_CODE CXC INNER JOIN GLOSSARY G ON G.TABLE_ID = CXC.CODE1 ";
                        sSql = sSql + "INNER JOIN GLOSSARY GT ON GT.TABLE_ID = CXC.CODE2 INNER JOIN CODES C ON C.CODE_ID = CXC.REL_TYPE_CODE WHERE C.SHORT_CODE = 'RCCRT' ";
                        sSql = sSql + " AND GT.SYSTEM_TABLE_NAME NOT IN ('EMPLOYEES', 'DRIVERS', 'MEDICAL_STAFF', 'PHYSICIANS', 'PATIENTS', 'WITNESS') ";
                        sSql = sSql + "AND CXC.DELETED_FLAG = 0 AND UPPER(G.SYSTEM_TABLE_NAME) = 'POLICY')  ORDER BY SYSTEM_TABLE_NAME";
                    }
                    else
                    {
                        if (sIncludeClaimType == "0")
                        {
                           
                            sSql = "SELECT CODE_DESC,CODES_TEXT.CODE_ID,CODES_TEXT.SHORT_CODE FROM CODES,CODES_TEXT,GLOSSARY WHERE CODES_TEXT.CODE_ID NOT IN (SELECT RMX_CODE_ID FROM POLICY_CODE_MAPPING WHERE POLICY_SYSTEM_ID = " + sPolicySystemID + ") AND GLOSSARY.TABLE_ID = " + sCodeType + " AND GLOSSARY.TABLE_ID = CODES.TABLE_ID AND CODES.CODE_ID= CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG <> -1 ORDER BY CODE_DESC ";
                        }
                        else if (sIncludeClaimType == "1")
                        {
                            sSql = "SELECT CODE_DESC,CODES_TEXT.CODE_ID,CODES_TEXT.SHORT_CODE FROM CODES,CODES_TEXT,GLOSSARY WHERE GLOSSARY.TABLE_ID = " + sCodeType + " AND GLOSSARY.TABLE_ID = CODES.TABLE_ID AND CODES.CODE_ID= CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG <> -1 ORDER BY CODE_DESC ";
                        }
                    }
                }
                objDbReader = DbFactory.GetDbReader(m_sConnString, sSql);
                objElemChild = p_objXmlDocument.CreateElement("RMCodes");
                while (objDbReader.Read())
                {
                    objElemTemp = p_objXmlDocument.CreateElement("option");
                    objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objDbReader.GetValue("CODE_ID")));
                    objElemTemp.InnerText = Conversion.ConvertObjToStr(objDbReader.GetValue("CODE_DESC")) + " -  " + Conversion.ConvertObjToStr(objDbReader.GetValue("SHORT_CODE"));
                    objElemChild.AppendChild(objElemTemp);
                    

                }
               p_objXmlDocument.FirstChild.AppendChild(objElemChild);

               objElemChild = null;
                objDbReader.Close();
                sSql = string.Empty;
                if (sMultipleRelationship == "0")
                {
                    if (sCodeType == iStateTableId.ToString())
                    {
                        if (DbFactory.IsOracleDatabase(m_sConnString))
                        {
                            sSql = "SELECT CODE_DESC ||' (' || CODES_TEXT.SHORT_CODE || ')' CODE_DESC ,CODES_TEXT.CODE_ID,CODES_TEXT.SHORT_CODE FROM CODES,CODES_TEXT,GLOSSARY WHERE CODES_TEXT.CODE_ID NOT IN (SELECT PS_CODE_ID FROM POLICY_CODE_MAPPING) AND  GLOSSARY.TABLE_ID = " + sPSTableID + " AND GLOSSARY.TABLE_ID = CODES.TABLE_ID AND CODES.CODE_ID= CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG<> -1 ORDER BY CODE_DESC ";
                            if (sIncludeClaimType == "1") 
                            {
                                sSql = "SELECT CODE_DESC ||' (' || CODES_TEXT.SHORT_CODE || ')' CODE_DESC ,CODES_TEXT.CODE_ID,CODES_TEXT.SHORT_CODE FROM CODES,CODES_TEXT,GLOSSARY WHERE GLOSSARY.TABLE_ID = " + sPSTableID + " AND GLOSSARY.TABLE_ID = CODES.TABLE_ID AND CODES.CODE_ID= CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG<> -1 ORDER BY CODE_DESC ";
                            }
                        }
                        else
                        {
                            sSql = "SELECT CODE_DESC +' (' + CODES_TEXT.SHORT_CODE + ')' CODE_DESC ,CODES_TEXT.CODE_ID,CODES_TEXT.SHORT_CODE FROM CODES,CODES_TEXT,GLOSSARY WHERE CODES_TEXT.CODE_ID NOT IN (SELECT PS_CODE_ID FROM POLICY_CODE_MAPPING) AND  GLOSSARY.TABLE_ID = " + sPSTableID + " AND GLOSSARY.TABLE_ID = CODES.TABLE_ID AND CODES.CODE_ID= CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG<> -1 ORDER BY CODE_DESC ";
                            if (sIncludeClaimType == "1") 
                            {
                                sSql = "SELECT CODE_DESC +' (' + CODES_TEXT.SHORT_CODE + ')' CODE_DESC ,CODES_TEXT.CODE_ID,CODES_TEXT.SHORT_CODE FROM CODES,CODES_TEXT,GLOSSARY WHERE GLOSSARY.TABLE_ID = " + sPSTableID + " AND GLOSSARY.TABLE_ID = CODES.TABLE_ID AND CODES.CODE_ID= CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG<> -1 ORDER BY CODE_DESC ";
                            }
                        }
                    }
                    else
                    {
                        sSql = "SELECT CODE_DESC,CODES_TEXT.CODE_ID,CODES_TEXT.SHORT_CODE FROM CODES,CODES_TEXT,GLOSSARY WHERE CODES_TEXT.CODE_ID NOT IN (SELECT PS_CODE_ID FROM POLICY_CODE_MAPPING) AND  GLOSSARY.TABLE_ID = " + sPSTableID + " AND GLOSSARY.TABLE_ID = CODES.TABLE_ID AND CODES.CODE_ID= CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG<> -1 ORDER BY CODE_DESC";
                        if (sIncludeClaimType == "1") 
                        {
                            sSql = "SELECT CODE_DESC,CODES_TEXT.CODE_ID,CODES_TEXT.SHORT_CODE FROM CODES,CODES_TEXT,GLOSSARY WHERE GLOSSARY.TABLE_ID= " + sPSTableID + " AND GLOSSARY.TABLE_ID = CODES.TABLE_ID AND CODES.CODE_ID= CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG<> -1 ORDER BY CODE_DESC";
                        }
                    }
                }
                else
                {
                    if (sCodeType == iStateTableId.ToString())
                    {
                        if (DbFactory.IsOracleDatabase(m_sConnString))
                        {
                            sSql = "SELECT CODE_DESC ||' (' || CODES_TEXT.SHORT_CODE || ')' CODE_DESC ,CODES_TEXT.CODE_ID,CODES_TEXT.SHORT_CODE FROM CODES,CODES_TEXT,GLOSSARY WHERE GLOSSARY.TABLE_ID = " + sPSTableID + " AND GLOSSARY.TABLE_ID = CODES.TABLE_ID AND CODES.CODE_ID= CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG<> -1 ORDER BY CODE_DESC ";
                        }
                        else
                        {
                            sSql = "SELECT CODE_DESC +' (' + CODES_TEXT.SHORT_CODE + ')' CODE_DESC ,CODES_TEXT.CODE_ID,CODES_TEXT.SHORT_CODE FROM CODES,CODES_TEXT,GLOSSARY WHERE GLOSSARY.TABLE_ID = " + sPSTableID + " AND GLOSSARY.TABLE_ID = CODES.TABLE_ID AND CODES.CODE_ID= CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG<> -1 ORDER BY CODE_DESC";
                        }
                    }
                    else
                    {
                        sSql = "SELECT CODE_DESC,CODES_TEXT.CODE_ID,CODES_TEXT.SHORT_CODE FROM CODES,CODES_TEXT,GLOSSARY WHERE GLOSSARY.TABLE_ID= " + sPSTableID + " AND GLOSSARY.TABLE_ID = CODES.TABLE_ID AND CODES.CODE_ID= CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG<> -1 ORDER BY CODE_DESC";
                    }
                }
                
                objDbReader = DbFactory.GetDbReader(m_sConnString, sSql);
               objElemChild = p_objXmlDocument.CreateElement("PolSysCodes");
                while (objDbReader.Read())
                {
                    objElemTemp = p_objXmlDocument.CreateElement("option");
                    objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objDbReader.GetValue("CODE_ID")));
                    objElemTemp.InnerText = Conversion.ConvertObjToStr(objDbReader.GetValue("CODE_DESC")) + " -  " + Conversion.ConvertObjToStr(objDbReader.GetValue("SHORT_CODE"));
                    objElemChild.AppendChild(objElemTemp);
                }

                p_objXmlDocument.FirstChild.AppendChild(objElemChild);


                objDbReader.Close();
                if (sCodeType == iStateTableId.ToString())
                {
                    if (DbFactory.IsOracleDatabase(m_sConnString))
                    {
                        sSql = "SELECT POLICY_CODE_MAPPING.ROW_ID,RMX_CODE_ID,PS_CODE_ID,STATES.STATE_NAME || ' (' || STATE_ID || ')' RM_CODE, PS.CODE_DESC || ' (' || PS.SHORT_CODE || ')' POL_SYS, CL.CODE_DESC CL_DESC, CLAIM_TYPE_CODE FROM POLICY_CODE_MAPPING,STATES,CODES_TEXT PS,CODES_TEXT CL WHERE RMX_TABLE_ID = " + sCodeType;
                        sSql = sSql + " AND STATES.STATE_ROW_ID = RMX_CODE_ID AND PS.CODE_ID=PS_CODE_ID AND CL.CODE_ID = CLAIM_TYPE_CODE";
                        sSql = sSql + " AND POLICY_CODE_MAPPING.POLICY_SYSTEM_ID =" + sPolicySystemID;         
                    }
                    else
                    {
                        sSql = "SELECT POLICY_CODE_MAPPING.ROW_ID,RMX_CODE_ID,PS_CODE_ID,STATES.STATE_NAME + ' (' + STATE_ID + ')' RM_CODE,PS.CODE_DESC + ' (' + PS.SHORT_CODE + ')' POL_SYS, CL.CODE_DESC CL_DESC, CLAIM_TYPE_CODE FROM POLICY_CODE_MAPPING,STATES,CODES_TEXT PS, CODES_TEXT CL WHERE RMX_TABLE_ID = " + sCodeType;
                        sSql = sSql + " AND STATES.STATE_ROW_ID = RMX_CODE_ID AND PS.CODE_ID=PS_CODE_ID AND CL.CODE_ID = CLAIM_TYPE_CODE";
                        sSql = sSql + " AND POLICY_CODE_MAPPING.POLICY_SYSTEM_ID =" + sPolicySystemID;         
                    }
                }
                else
                {
                    if (sCodeType == objcache.GetTableId("ROLE_CODES").ToString())
                    {
                        sSql = "SELECT POLICY_CODE_MAPPING.ROW_ID,RMX_CODE_ID,PS_CODE_ID,RM.TABLE_NAME RM_CODE,PS.CODE_DESC POL_SYS, CL.CODE_DESC CL_DESC, CLAIM_TYPE_CODE,RM.TABLE_NAME RM_SHORT_CODE,PS.SHORT_CODE PS_SHORT_CODE FROM POLICY_CODE_MAPPING,GLOSSARY_TEXT RM,CODES_TEXT PS, CODES_TEXT CL WHERE RMX_TABLE_ID = " + sCodeType;
                        sSql = sSql + " AND RM.TABLE_ID = RMX_CODE_ID AND PS.CODE_ID=PS_CODE_ID AND CL.CODE_ID = CLAIM_TYPE_CODE";
                        sSql = sSql + " AND POLICY_CODE_MAPPING.POLICY_SYSTEM_ID =" + sPolicySystemID;
                    }
                    else
                    {
                        sSql = "SELECT POLICY_CODE_MAPPING.ROW_ID,RMX_CODE_ID,PS_CODE_ID,RM.CODE_DESC RM_CODE,PS.CODE_DESC POL_SYS, CL.CODE_DESC CL_DESC, CLAIM_TYPE_CODE,RM.SHORT_CODE RM_SHORT_CODE,PS.SHORT_CODE PS_SHORT_CODE FROM POLICY_CODE_MAPPING,CODES_TEXT RM,CODES_TEXT PS, CODES_TEXT CL WHERE RMX_TABLE_ID = " + sCodeType;
                        sSql = sSql + " AND RM.CODE_ID = RMX_CODE_ID AND PS.CODE_ID=PS_CODE_ID AND CL.CODE_ID = CLAIM_TYPE_CODE";
                        sSql = sSql + " AND POLICY_CODE_MAPPING.POLICY_SYSTEM_ID =" + sPolicySystemID;         
                    }
                }
                
                objDbReader = DbFactory.GetDbReader(m_sConnString, sSql);
                string sKey = string.Empty;
                while (objDbReader.Read())
                {
                    objElemTemp = p_objXmlDocument.CreateElement("MappedCodes");
                    if (sCodeType == iStateTableId.ToString())
                    {
                        objElemTemp.SetAttribute("RMCode", Conversion.ConvertObjToStr(objDbReader.GetValue("RM_CODE")));
                        objElemTemp.SetAttribute("PolSysCode", Conversion.ConvertObjToStr(objDbReader.GetValue("POL_SYS")));
                    }
                    else
                    {
                        objElemTemp.SetAttribute("RMCode", Conversion.ConvertObjToStr(objDbReader.GetValue("RM_SHORT_CODE")) + " - " + Conversion.ConvertObjToStr(objDbReader.GetValue("RM_CODE")));
                        objElemTemp.SetAttribute("PolSysCode", Conversion.ConvertObjToStr(objDbReader.GetValue("PS_SHORT_CODE")) + " - " + Conversion.ConvertObjToStr(objDbReader.GetValue("POL_SYS")));
                    }
                       
                    objElemTemp.SetAttribute("RowId", Conversion.ConvertObjToStr(objDbReader.GetValue("ROW_ID")));
                    objElemTemp.SetAttribute("ClaimCd", Conversion.ConvertObjToStr(objDbReader.GetValue("CL_DESC")));
                    sKey = Conversion.ConvertObjToStr(objDbReader.GetValue("RMX_CODE_ID")) + Conversion.ConvertObjToStr(objDbReader.GetValue("CLAIM_TYPE_CODE"));
                    objElemTemp.SetAttribute("Key", sKey);
                    p_objXmlDocument.FirstChild.AppendChild(objElemTemp);
                }


                return p_objXmlDocument;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PolicyCodeMapping.Get.Error",m_iClientId), p_objEx);
            }
            finally
            {
                objElemParent = null;
                objElemChild = null;
                objElemTemp = null;
                if(objDbReader!=null)
                {
                    objDbReader.Close();
                    objDbReader.Dispose();
                }
                if (objcache != null)
                    objcache.Dispose();
            }

        }


        public bool SavePolicyCodeInfo(XmlDocument p_objInputXMLDoc)
        {
            string sSQL = "";
            DbConnection objCon = null;
            XmlElement objPolicySysXMLEle = null;
            string sRMCodeId = string.Empty;
            string sPolSysCodeId = string.Empty;
            string sCodeType = string.Empty;
            string sPolicySystemId = string.Empty;
            string sClaimType = string.Empty;
            try
            {
                objPolicySysXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//PolicyCodeMapping/AddCode");
                sRMCodeId = objPolicySysXMLEle.GetElementsByTagName("RMCode").Item(0).InnerText;
                sPolSysCodeId = objPolicySysXMLEle.GetElementsByTagName("PolSysCode").Item(0).InnerText;
                sPolicySystemId = objPolicySysXMLEle.GetElementsByTagName("PolicySystemId").Item(0).InnerText;
                sCodeType = objPolicySysXMLEle.GetElementsByTagName("CodeType").Item(0).InnerText;
                sPolicySystemId = objPolicySysXMLEle.GetElementsByTagName("PolicySystemId").Item(0).InnerText;
                sClaimType = objPolicySysXMLEle.GetElementsByTagName("ClaimTypeCd").Item(0).InnerText;
                sSQL = "INSERT INTO POLICY_CODE_MAPPING(ROW_ID,RMX_CODE_ID,PS_CODE_ID,POLICY_SYSTEM_ID,RMX_TABLE_ID, CLAIM_TYPE_CODE)" +
                            "VALUES(" + Claims.Common.Utilities.GetNextUID(m_sConnString, "POLICY_CODE_MAPPING", m_iClientId) + "," + sRMCodeId + "," + sPolSysCodeId + "," + sPolicySystemId + "," +
                            sCodeType + ","+sClaimType+")";


                
                objCon = DbFactory.GetDbConnection(m_sConnString);
                objCon.Open();
                objCon.ExecuteNonQuery(sSQL);
                return true;
            }
            catch (RMAppException p_objRMExp)
            {
                throw new RMAppException(Globalization.GetString("PolicyCodeMapping.Save.Error",m_iClientId), p_objRMExp);
                
            }
            catch (Exception p_objExp)
            {
                throw p_objExp;
            }
            finally
            {
                if (objCon != null)
                    objCon.Dispose();

                if (objPolicySysXMLEle != null)
                    objPolicySysXMLEle = null;

            }
        }
        public XmlDocument DeleteCodeMapping(XmlDocument p_objXmlDocument)
        {
            string sRowId = string.Empty;
            XmlElement objElm = null;
            DbConnection objConn = null;
            string sSQL = string.Empty;
            try
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//DeletedCode");
                if (objElm != null)
                    sRowId = objElm.InnerText;

                objConn = DbFactory.GetDbConnection(m_sConnString);
                objConn.Open();

                if (sRowId != "")
                {
                    sSQL = "DELETE FROM POLICY_CODE_MAPPING  WHERE ROW_ID IN(" + sRowId+")";
                }
                objConn.ExecuteNonQuery(sSQL);
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PolicyCodeMapping.Delete.Error",m_iClientId), p_objEx);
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

        public XmlDocument GetClaimTypes(XmlDocument p_objInputXmlDoc)
        {
            string sTableId = string.Empty;
            LocalCache objCache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings);
            string sSql;
            DbReader objDbReader = null;
            XmlDocument objDOM;
            XmlNode objElemParent, objElemChild ;
            XmlElement objElemTemp;
            string sPolicysystemTypeCode =string.Empty;

            try
            {
                if (p_objInputXmlDoc.SelectSingleNode("//PolicySystemTypeCode") != null)
                {
                    sPolicysystemTypeCode = p_objInputXmlDoc.SelectSingleNode("//PolicySystemTypeCode").InnerText;
                }

                sTableId = objCache.GetTableId("CLAIM_TYPE").ToString();

                sSql = "SELECT CODE_DESC,CODES_TEXT.CODE_ID FROM CODES,CODES_TEXT,GLOSSARY WHERE GLOSSARY.TABLE_ID = " + sTableId + " AND GLOSSARY.TABLE_ID = CODES.TABLE_ID AND CODES.CODE_ID= CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG <> -1 ORDER BY CODE_DESC ";
                objDbReader = DbFactory.GetDbReader(m_sConnString, sSql);
                objDOM = new XmlDocument();
                objElemParent = objDOM.CreateElement("PolicyCodeMapping");
                objDOM.AppendChild(objElemParent);
                objElemChild = objDOM.CreateElement("RMClaimTypes");
                while (objDbReader.Read())
                {
                    objElemTemp = objDOM.CreateElement("option");
                    objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objDbReader.GetValue("CODE_ID")));
                    objElemTemp.InnerText = Conversion.ConvertObjToStr(objDbReader.GetValue("CODE_DESC"));
                    objElemChild.AppendChild(objElemTemp);
                }
                objDOM.FirstChild.AppendChild(objElemChild);
                objDbReader.Close();
                return objDOM;
            }
            catch (Exception p_objExp)
            {
                throw p_objExp;
            }
            finally
            {
                if (objCache != null)
                {
                    objCache = null;
                }
                if (objDbReader != null)
                {
                    objDbReader.Dispose();
                    objDbReader = null;
                }
            }
        }

    }
}
