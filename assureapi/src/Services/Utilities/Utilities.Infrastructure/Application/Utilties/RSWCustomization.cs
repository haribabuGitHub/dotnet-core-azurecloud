using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using System.Text;
using System.Data;
using Claims.Db;
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{ /// <summary>
    
    
    ////// </summary>
    public class RSWCustomization
    {
        #region Variable Declaration


        private string m_sDSN = "";
        string sCurrenDate = string.Empty;
        int iMonthNow = 0;				
        int iDay = 0;						
        StringBuilder sSQL = null;

        private int m_iClientId = 0;

        /// <summary>
        /// Language code of the user logged in
        /// </summary>
        private int m_iLangCode = 0; 

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;
        #endregion
        
        #region Properties

        public int LanguageCode
        {
            get
            {
                return m_iLangCode;
            }
            set
            {
                m_iLangCode = value;
            }
        }

        #endregion
        
        #region Constructor
        public RSWCustomization(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_iClientId = p_iClientId;
            m_sDSN = p_sConnString;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;

        }
        #endregion
        private string[,] arrFields =
        {
         {"LOB_CODE","LOB_CODE"}
        };

        private XmlDocument GetReserveType(string p_sLobCode, string p_sClaimCode, bool bReserveByClaim)
        {
            XmlDocument objDOM = null;
            XmlElement objElemParent = null;
            XmlElement objElemTemp = null;
            StringBuilder sSQL = null;
            DbReader objReader = null;
            try
            {
                objDOM = new XmlDocument();
              objElemParent = objDOM.CreateElement("Reserves");
             objDOM.AppendChild(objElemParent);
             sSQL = new StringBuilder();
                if (bReserveByClaim)
                {   
                   
                    sSQL.Append("SELECT SYS_CLM_TYPE_RES.RESERVE_TYPE_CODE,CODES_TEXT.SHORT_CODE, CODES_TEXT.CODE_DESC FROM SYS_CLM_TYPE_RES, CODES_TEXT, CODES ");
                    sSQL.Append(" WHERE SYS_CLM_TYPE_RES.RESERVE_TYPE_CODE = CODES_TEXT.CODE_ID AND CODES_TEXT.LANGUAGE_CODE = 1033 AND");
                    sSQL.Append(" CODES_TEXT.CODE_ID = CODES.CODE_ID  AND CODES.DELETED_FLAG <> -1 AND SYS_CLM_TYPE_RES.LINE_OF_BUS_CODE = " + p_sLobCode + " AND SYS_CLM_TYPE_RES.CLAIM_TYPE_CODE=" + p_sClaimCode + "");
                    sSQL.Append(" ORDER BY CODES_TEXT.CODE_DESC");

                }
                else
                {   
                   
                    sSQL.Append("SELECT SYS_LOB_RESERVES.RESERVE_TYPE_CODE,CODES_TEXT.SHORT_CODE, CODES_TEXT.CODE_DESC FROM SYS_LOB_RESERVES, CODES_TEXT, CODES ");
                    sSQL.Append(" WHERE SYS_LOB_RESERVES.RESERVE_TYPE_CODE = CODES_TEXT.CODE_ID AND CODES_TEXT.LANGUAGE_CODE = 1033 AND");
                    sSQL.Append(" CODES_TEXT.CODE_ID = CODES.CODE_ID  AND CODES.DELETED_FLAG <> -1 AND SYS_LOB_RESERVES.LINE_OF_BUS_CODE = " + p_sLobCode + "");
                    sSQL.Append("  ORDER BY CODES_TEXT.CODE_DESC");
                }
                sSQL = CommonFunctions.PrepareMultilingualQuery(sSQL.ToString(), "RESERVE_TYPE", this.LanguageCode, configKeys);
                
                objReader = DbFactory.GetDbReader(m_sDSN, sSQL.ToString());
                while (objReader.Read())
                {
                    objElemTemp = objDOM.CreateElement("Types");
                    objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("RESERVE_TYPE_CODE")));
                   
                    objElemTemp.InnerText = objReader.GetString(2); 
                    objDOM.FirstChild.AppendChild(objElemTemp);
                   
                }

                return objDOM;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
           
            finally
            {
                objDOM = null;
                objElemParent = null;
                objElemTemp = null;
                if (objReader != null)
                {
                    objReader.Dispose();
                }
                sSQL = null;
                
            }
        }
        public XmlDocument GetTranstype(XmlDocument p_objXmlDocument)
        {
            XmlDocument objDOM = null;
            XmlElement objElemParent = null;
            XmlElement objElemTemp = null;
           
             XmlNode objNode = null;
            string p_iReservetypeCode = "";
            DbReader objReader = null;
            sSQL = new StringBuilder();
            sCurrenDate = DateTime.Now.Year.ToString();

            if (iMonthNow < 10)
                sCurrenDate = sCurrenDate + "0" + iMonthNow.ToString();
            else
                sCurrenDate = sCurrenDate + iMonthNow.ToString();

            if (iDay < 10)
                sCurrenDate = sCurrenDate + "0" + iDay.ToString();
            else
                sCurrenDate = sCurrenDate + iDay.ToString();
            try
            {
                objNode = p_objXmlDocument.SelectSingleNode(".//TransReserveType");
                if (objNode != null)
                {
                    if (objNode.InnerText != null)
                        p_iReservetypeCode = objNode.InnerText;
                }
                objDOM = new XmlDocument();
                objElemParent = objDOM.CreateElement("TransTypes");
                objDOM.AppendChild(objElemParent);
                sSQL.Append("SELECT CODE_DESC TransDesc,CODES.CODE_ID TransId from CODES,CODES_TEXT WHERE   CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES.RELATED_CODE_ID =" + p_iReservetypeCode + " ");
                sSQL.Append(" AND  CODES.DELETED_FLAG<>-1  AND CODES_TEXT.LANGUAGE_CODE = 1033 ");
                sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sCurrenDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sCurrenDate + "') ");
                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sCurrenDate + "' AND CODES.EFF_END_DATE>='" + sCurrenDate + "')) ");
                sSQL = CommonFunctions.PrepareMultilingualQuery(sSQL.ToString(), "TRANS_TYPES", this.LanguageCode, configKeys);
                objReader = DbFactory.GetDbReader(m_sDSN, sSQL.ToString());
                while (objReader.Read())
                {
                    objElemTemp = objDOM.CreateElement("Types");
                    objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("TransId")));
                 
                    objElemTemp.InnerText = objReader.GetString("TransDesc");
                    objDOM.FirstChild.AppendChild(objElemTemp);
             
                }
         
                return objDOM;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            
            finally
            {
                objDOM = null;
                objElemParent = null;
                objElemTemp = null;
                if (objReader != null)
                {
                    objReader.Dispose();
                }
            }
        }
        public XmlDocument GetReserveTypeCustomized(XmlDocument p_objXmlDocument, string p_sClaimCode, bool bReserveByClaim, string p_sLobCode)
        {
            XmlDocument objDOM = null;
            XmlElement objElemParent = null;
            string sReserveTypeCode = null;
        
            sCurrenDate = DateTime.Now.Year.ToString();

            if (iMonthNow < 10)
                sCurrenDate = sCurrenDate + "0" + iMonthNow.ToString();
            else
                sCurrenDate = sCurrenDate + iMonthNow.ToString();

            if (iDay < 10)
                sCurrenDate = sCurrenDate + "0" + iDay.ToString();
            else
                sCurrenDate = sCurrenDate + iDay.ToString();
            try
            {
                XmlNode objNode = p_objXmlDocument.SelectSingleNode("//Reserves");

                if (objNode != null)
                {

                    foreach (XmlElement objElement in objNode)
                    {
                        sReserveTypeCode = objElement.Attributes["value"].Value != null ? sReserveTypeCode + "," + objElement.Attributes["value"].Value : sReserveTypeCode;
                    }
                    sReserveTypeCode = sReserveTypeCode != null ? sReserveTypeCode.Remove(0, 1) : sReserveTypeCode;
                   
                }
                objDOM = new XmlDocument();
                objElemParent = objDOM.CreateElement("ReservesNew");
                objDOM.AppendChild(objElemParent);
                return GetDocReserveByClaimFlag(bReserveByClaim, objDOM, p_sLobCode, sReserveTypeCode, p_sClaimCode);
            }
            catch (RMAppException )
            {
                throw ;
            }
          
            finally
            {
                objElemParent = null;
                objDOM = null;
                sSQL = null;
            }
        }
        public bool Save(XmlDocument p_objXmlDocument)
        {
           
            XmlNode objNode = null;
            XmlNode objNode1 = null;
            bool bReturn = false;
            string sLOBCode = string.Empty;
            string sClaimCode = string.Empty;
            string sSysSetCustom = string.Empty;
            string sDesc = string.Empty;

            try
            {
                
                XmlNodeList nodes = p_objXmlDocument.SelectNodes("//ReserveCustomized");
                objNode = p_objXmlDocument.SelectSingleNode(".//LineOfBusiness");
                if (objNode != null)
                {
                    sLOBCode= GetLobCodeOnAttributeSelected(objNode);
                }
                objNode = p_objXmlDocument.SelectSingleNode(".//ClaimTypes");
                objNode1 = p_objXmlDocument.SelectSingleNode("//ResClaimType");

                if (objNode1 != null && objNode1.InnerText != null)
                {
                    sClaimCode = GetClaimCode(objNode1, objNode, sClaimCode);
                }

                if (sClaimCode=="")
                    sClaimCode = "0";

                objNode = p_objXmlDocument.SelectSingleNode("//SysSetting");

                if(objNode!=null && objNode.InnerText != null)
                { 
                   sSysSetCustom =objNode.InnerText;
                }
                if(sSysSetCustom=="")
                    objNode = p_objXmlDocument.SelectSingleNode("//SysSetCustom");
                if (objNode != null && objNode.InnerText != null)
                {
                    sSysSetCustom = objNode.InnerText;
                }

                DeleteRswCusmizationData(sClaimCode, sLOBCode);
                InserRSWCustomizationData(nodes, objNode1, sSysSetCustom, sClaimCode, sLOBCode);
                bReturn = true;

                return bReturn;
            }
            catch (Exception )
            {
                throw ;
               
            }
            finally
            {
                 objNode = null;
                 objNode1 = null;
            }
        }
        public XmlDocument GetLOB(XmlDocument p_objXmlDocument)
        {
            XmlDocument objDOM = null;
            XmlElement objElemParent = null;
            XmlElement objElemChild = null;
            XmlElement objElemTemp = null;
            StringBuilder objSql = null;
            XmlNode objNode = null;
            LocalCache objCache = null;
            int iTableId = 0;
            int iClaimId = 0;
            string sLOB = "";
            string sCLaimTypeCode = "";
            DataSet objDs = null;
            string sLOBSelect = "";
            string sLobCode = "";
            string sSysSetCustom = "";
            XmlElement objElem = null;
            try
            {
                objNode = p_objXmlDocument.SelectSingleNode(".//LineOfBusiness");
                if (objNode != null && objNode.InnerText != null && objNode.InnerText != "")
                {
                    sLobCode = objNode.InnerText;
                }

                objNode = p_objXmlDocument.SelectSingleNode(".//SysSetCustom");
                if (objNode != null && objNode.InnerText != null && objNode.InnerText != "")
                {
                    sSysSetCustom = objNode.InnerText;
                }
                objNode = p_objXmlDocument.SelectSingleNode("//LOBSelect");
                if (objNode != null && objNode.InnerText != null && objNode.InnerText != null)
                {
                    sLOBSelect = objNode.InnerText;
                }
                objNode = p_objXmlDocument.SelectSingleNode("//ClaimId");
                if (objNode != null && objNode.InnerText != null && objNode.InnerText != "")
                {
                    iClaimId = Convert.ToInt32(objNode.InnerText);
                }


                sCLaimTypeCode = GetClaimTypeCodeLobCode(iClaimId, ref sLOB, sCLaimTypeCode);
                
                objDOM = new XmlDocument();
                objElem = objDOM.CreateElement("LOB");
                objDOM.AppendChild(objElem);

                objElemParent = objDOM.CreateElement("LOBParms");
                objDOM.FirstChild.AppendChild(objElemParent);

                objElemChild = objDOM.CreateElement("Options");

                objDOM.FirstChild.FirstChild.AppendChild(objElemChild);
                objCache = new LocalCache(m_sDSN, m_iClientId, configKeys, connectionStrings);
                iTableId = objCache.GetTableId("LINE_OF_BUSINESS");
                objDs = UTILITY.GetCodeList(iTableId.ToString(), m_sDSN, m_iClientId);
                objElemTemp = objDOM.CreateElement("LineOfBusiness");
                if (objDs.Tables[0] != null)
                {
                    sLobCode = GetElementLobDataOnMatchCodeID(objDs, objDOM, objElemTemp, sLOB, sLobCode);
                }
                objDOM.FirstChild.FirstChild.AppendChild(objElemTemp);

                if (!sLobCode.Equals(""))
                {
                    objSql = new StringBuilder();
                    objSql.Append(" SELECT  * FROM RSW_RES_CUSTOMIZATION ");
                    objSql.Append(" WHERE RSW_CUTOM_ID =(Select MAX(RSW_CUTOM_ID) from RSW_RES_CUSTOMIZATION WHERE LOB_CODE=" + sLobCode + " )ORDER BY LAST_UPDATED_ON DESC");
                    using(DbReader objReader = DbFactory.GetDbReader(m_sDSN, objSql.ToString()))
                    {
                        string[] CodeArr = { sLobCode , sCLaimTypeCode };
                        if (objReader.Read())
                        {
                            CreateLobDocOnExistData(objDOM, sSysSetCustom, objReader, p_objXmlDocument, CodeArr);
                        }
                        else
                        {
                           CreateLobDocOnNotExistData(objDOM, sSysSetCustom,  p_objXmlDocument, CodeArr);
                        }
                    }
                }
                return objDOM;
            }
            catch (RMAppException )
            {
                throw ;
            }

            finally
            {
                objDOM = null;
                objElemParent = null;
                objElemChild = null;
                objElemTemp = null;
                objSql = null;
                objNode = null;
                if (objCache != null)
                    objCache.Dispose();

                objDs = null;
            }

        }
        private void DeleteRswCusmizationData(string sClaimCode, string sLOBCode)
        {
            StringBuilder sbSQL = new StringBuilder();
            DbConnection objCon = null;
            DbCommand objCmd = null;
            try
            {
                using (objCon = DbFactory.GetDbConnection(m_sDSN))
                {
                    if (sClaimCode == "0")
                    {

                        sbSQL.Append("DELETE FROM RSW_RES_CUSTOMIZATION WHERE  RESERVE_CLAIM_TYPE=-1 ");
                        sbSQL.Append("AND LOB_CODE=" + sLOBCode + " ");

                        objCon.Open();
                        using (objCmd = objCon.CreateCommand())
                        {
                            objCmd.CommandText = sbSQL.ToString();
                            sbSQL.Remove(0, sbSQL.Length);
                            objCmd.ExecuteNonQuery();
                        }

                        sbSQL.Append("DELETE FROM RSW_CUSTOM_TRANSTYPE WHERE RSW_CUTOM_ID IN (SELECT RSW_CUTOM_ID FROM RSW_RES_CUSTOMIZATION WHERE  RESERVE_CLAIM_TYPE=-1) ");
                        using (objCmd = objCon.CreateCommand())
                        {
                            objCmd.CommandText = sbSQL.ToString();
                            sbSQL.Remove(0, sbSQL.Length);
                            objCmd.ExecuteNonQuery();
                        }
                    }
                }
                using (objCon = DbFactory.GetDbConnection(m_sDSN))
                {
                    sbSQL.Append("SELECT RSW_CUTOM_ID, RESERVE_TYPE_CODE,LOB_CODE FROM RSW_RES_CUSTOMIZATION WHERE ");
                    sbSQL.Append(" LOB_CODE=" + sLOBCode + "  AND CLAIM_TYPE_CODE=" + sClaimCode + "");

                    using (DbReader objReader = DbFactory.GetDbReader(m_sDSN, sbSQL.ToString()))
                    {
                        sbSQL.Remove(0, sbSQL.Length);
                        objCon.Open();
                        while (objReader.Read())
                        {
                            sbSQL.Append("DELETE FROM RSW_RES_CUSTOMIZATION WHERE  CLAIM_TYPE_CODE=" + sClaimCode + " ");
                            sbSQL.Append("AND LOB_CODE=" + sLOBCode + " ");

                            using (objCmd = objCon.CreateCommand())
                            {
                                objCmd.CommandText = sbSQL.ToString();
                                sbSQL.Remove(0, sbSQL.Length);
                                objCmd.ExecuteNonQuery();
                            }

                            sbSQL.Append(" DELETE FROM RSW_CUSTOM_TRANSTYPE WHERE RSW_CUTOM_ID=" + Conversion.ConvertObjToInt(objReader.GetValue("RSW_CUTOM_ID"), m_iClientId) + "");

                            using (objCmd = objCon.CreateCommand())
                            {
                                objCmd.CommandText = sbSQL.ToString();
                                sbSQL.Remove(0, sbSQL.Length);
                                objCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                sbSQL = null;
            }
        }
        private void InserRSWCustomizationData(XmlNodeList nodes, XmlNode objNode1, string sSysSetCustom, string sClaimCode, string sLOBCode)
        {
            using (DbConnection objCon = DbFactory.GetDbConnection(m_sDSN))
            {
                DbCommand objCmd = null;
                int iRSWCustomId = 0;
                int iRSWTransId = 0;
                StringBuilder sbSQL = null;
                try
                {
                    objCon.Open();

                    sbSQL = new StringBuilder();

                    if (nodes.Count > 0)
                    {
                        foreach (XmlNode node in nodes)
                        {
                            iRSWCustomId = Claims.Common.Utilities.GetNextUID(m_sDSN, "RSW_RES_CUSTOMIZATION", m_iClientId);
                            sbSQL.Append(" INSERT INTO RSW_RES_CUSTOMIZATION (RSW_CUTOM_ID,SYS_CLAIM_SET, RESERVE_CLAIM_TYPE,CLAIM_TYPE_CODE,LOB_CODE,RESERVE_TYPE_CODE,LAST_UPDATED_ON )");
                            sbSQL.Append(" VALUES(" + iRSWCustomId + "," + sSysSetCustom + "," + objNode1.InnerText + "," + sClaimCode + "," + sLOBCode + "," + node.Attributes["value"].Value + "," + Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()) + ")");
                            objCon.Open();
                            using (objCmd = objCon.CreateCommand())
                            {
                                objCmd.CommandText = sbSQL.ToString();
                                sbSQL.Remove(0, sbSQL.Length);
                                objCmd.ExecuteNonQuery();
                            }

                            foreach (XmlElement XMLele in node)
                            {
                                if (XMLele.LocalName == "TransCustomTypes")
                                {
                                    iRSWTransId = Claims.Common.Utilities.GetNextUID(m_sDSN, "RSW_CUSTOM_TRANSTYPE", m_iClientId);
                                    sbSQL.Append(" INSERT INTO RSW_CUSTOM_TRANSTYPE (RSW_CUTOM_ID, RES_TRANS_ID,TRANS_TYPE_CODE,LAST_UPDATED_ON) ");
                                    sbSQL.Append(" VALUES(" + iRSWCustomId + "," + iRSWTransId + "," + Conversion.ConvertObjToInt(XMLele.Attributes["value"].Value.ToString(), m_iClientId) + "," + Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()) + ")");

                                    using (objCmd = objCon.CreateCommand())
                                    {
                                        objCmd.CommandText = sbSQL.ToString();
                                        sbSQL.Remove(0, sbSQL.Length);
                                        objCmd.ExecuteNonQuery();
                                    }
                                }

                            }

                        }
                    }
                    else
                    {
                        sbSQL = new StringBuilder();
                        iRSWCustomId = Claims.Common.Utilities.GetNextUID(m_sDSN, "RSW_RES_CUSTOMIZATION", m_iClientId);
                        sbSQL.Append(" INSERT INTO RSW_RES_CUSTOMIZATION (RSW_CUTOM_ID,SYS_CLAIM_SET, RESERVE_CLAIM_TYPE,CLAIM_TYPE_CODE,LOB_CODE,RESERVE_TYPE_CODE,LAST_UPDATED_ON )");
                        sbSQL.Append(" VALUES(" + iRSWCustomId + "," + sSysSetCustom + "," + objNode1.InnerText + "," + sClaimCode + "," + sLOBCode + "," + 0 + "," + Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()) + ")");

                        using (objCmd = objCon.CreateCommand())
                        {
                            objCmd.CommandText = sbSQL.ToString();
                            sbSQL.Remove(0, sbSQL.Length);
                            objCmd.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    sbSQL = null;
                }
            }

        }

        private string GetClaimCode(XmlNode objNode1, XmlNode objNode, string sClaimCode)
        {
            try
            {
                switch (objNode1.InnerText)
                {
                    case "-1":
                        if (objNode != null)
                        {
                            foreach (XmlElement objElement in objNode)
                            {
                                if (objElement.Attributes["selected"] != null && objElement.Attributes["selected"].Value == "1")
                                {
                                    sClaimCode = objElement.Attributes["value"].Value;
                                }
                            }
                        }
                        break;
                    case "0":
                        sClaimCode = "0";
                        break;

                }
                return sClaimCode;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private string GetLobCodeOnAttributeSelected(XmlNode objNode)
        {
            try
            {
                string sLOBCode = string.Empty;
                foreach (XmlElement objElement in objNode)
                {
                    if (objElement.Attributes["selected"] != null && objElement.Attributes["selected"].Value == "1")
                    {
                        sLOBCode = objElement.Attributes["value"].Value;
                    }
                }
                return sLOBCode;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private XmlDocument GetDocReserveByClaimFlag(bool bReserveByClaim, XmlDocument objDOM, string p_sLobCode, string sReserveTypeCode, string p_sClaimCode)
        {
            try
            {
                switch (bReserveByClaim)
                {
                    case true:
                        if (sReserveTypeCode != null)
                            objDOM = GetDocReserveByClaimOnTrue(objDOM, p_sLobCode, sReserveTypeCode, p_sClaimCode);
                        break;
                    default:
                        if (sReserveTypeCode != null)
                            objDOM = GetDocReserveByClaimOnFalse(objDOM, p_sLobCode, sReserveTypeCode);
                        break;
                }
                return objDOM;
            }
            catch (RMAppException)
            {
                throw;
            }
        }


        private XmlDocument GetDocReserveByClaimOnTrue(XmlDocument objDOM, string p_sLobCode, string sReserveTypeCode, string p_sClaimCode)
        {
            XmlElement objElemTemp1 = null;
            XmlElement objElemTemp = null;
            DbReader objReader = null;
            XmlElement objElemTemp2 = null;
            try
            {
                sSQL = new StringBuilder();
                sSQL.Append("SELECT RSW_RES_CUSTOMIZATION.RSW_CUTOM_ID,RSW_RES_CUSTOMIZATION.CLAIM_TYPE_CODE,RSW_RES_CUSTOMIZATION.RESERVE_TYPE_CODE,CODES_TEXT.SHORT_CODE, CODES_TEXT.CODE_DESC FROM RSW_RES_CUSTOMIZATION, CODES_TEXT, CODES ");
                sSQL.Append(" WHERE RSW_RES_CUSTOMIZATION.RESERVE_TYPE_CODE = CODES_TEXT.CODE_ID AND CODES_TEXT.LANGUAGE_CODE = 1033 AND ");
                sSQL.Append(" CODES_TEXT.CODE_ID = CODES.CODE_ID  AND CODES.DELETED_FLAG <> -1 AND RSW_RES_CUSTOMIZATION.LOB_CODE = " + p_sLobCode + "");
                sSQL.Append(" AND  RSW_RES_CUSTOMIZATION.RESERVE_TYPE_CODE IN ( " + sReserveTypeCode + ") AND RSW_RES_CUSTOMIZATION.CLAIM_TYPE_CODE= " + p_sClaimCode + "  ORDER BY CODES_TEXT.CODE_DESC");

                sSQL = CommonFunctions.PrepareMultilingualQuery(sSQL.ToString(), "RESERVE_TYPE", this.LanguageCode, configKeys);
                using (DbReader objReader1 = DbFactory.GetDbReader(m_sDSN, sSQL.ToString()))
                {
                    while (objReader1.Read())
                    {
                        objElemTemp1 = objDOM.CreateElement("ReserveCustomized");

                        objElemTemp1.SetAttribute("value", Conversion.ConvertObjToStr(objReader1.GetValue(2)));
                        objElemTemp1.SetAttribute("Name", Conversion.ConvertObjToStr(objReader1.GetValue(4)));

                        objDOM.FirstChild.AppendChild(objElemTemp1);

                        sSQL = new StringBuilder();
                        sSQL.Append("SELECT distinct CODE_DESC TransDesc,RSW_CUSTOM_TRANSTYPE.TRANS_TYPE_CODE TransId ,RSW_RES_CUSTOMIZATION.LOB_CODE LOBCODE from CODES,CODES_TEXT ,RSW_RES_CUSTOMIZATION,RSW_CUSTOM_TRANSTYPE ");
                        sSQL.Append(" WHERE CODES_TEXT.CODE_ID = CODES.CODE_ID AND  RSW_CUSTOM_TRANSTYPE.TRANS_TYPE_CODE = CODES_TEXT.CODE_ID AND CODES_TEXT.LANGUAGE_CODE = 1033 AND CODES.RELATED_CODE_ID =RSW_RES_CUSTOMIZATION.RESERVE_TYPE_CODE AND");
                        sSQL.Append(" RSW_RES_CUSTOMIZATION.RSW_CUTOM_ID=RSW_CUSTOM_TRANSTYPE.RSW_CUTOM_ID AND RSW_RES_CUSTOMIZATION.RSW_CUTOM_ID =" + Conversion.ConvertObjToInt(objReader1.GetValue("RSW_CUTOM_ID"), m_iClientId) + " AND CODES.DELETED_FLAG<>-1");
                        sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                        sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                        sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sCurrenDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                        sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sCurrenDate + "') ");
                        sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sCurrenDate + "' AND CODES.EFF_END_DATE>='" + sCurrenDate + "')) ");
                        sSQL = CommonFunctions.PrepareMultilingualQuery(sSQL.ToString(), "TRANS_TYPES", this.LanguageCode, configKeys);
                        using (objReader = DbFactory.GetDbReader(m_sDSN, sSQL.ToString()))
                        {
                            while (objReader.Read())
                            {

                                objElemTemp = objDOM.CreateElement("TransCustomTypes");
                                objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("TransId")));

                                objElemTemp.InnerText = objReader.GetString("TransDesc");
                                objElemTemp1.AppendChild(objElemTemp);
                            }
                        }
                        sSQL = new StringBuilder();
                        sSQL.Append("SELECT CODE_DESC TransDesc,CODES.CODE_ID TransId from CODES,CODES_TEXT WHERE   CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES.RELATED_CODE_ID =" + Conversion.ConvertObjToInt(objReader1.GetValue("RESERVE_TYPE_CODE"), m_iClientId) + " AND ");
                        sSQL.Append("  CODES.CODE_ID NOT IN (SELECT TRANS_TYPE_CODE FROM  RSW_CUSTOM_TRANSTYPE WHERE RSW_CUTOM_ID=" + Conversion.ConvertObjToInt(objReader1.GetValue("RSW_CUTOM_ID"), m_iClientId) + " ) AND  CODES.DELETED_FLAG<>-1 AND CODES_TEXT.LANGUAGE_CODE = 1033 ");
                        sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                        sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                        sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sCurrenDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                        sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sCurrenDate + "') ");
                        sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sCurrenDate + "' AND CODES.EFF_END_DATE>='" + sCurrenDate + "')) ");

                        sSQL = CommonFunctions.PrepareMultilingualQuery(sSQL.ToString(), "TRANS_TYPES", this.LanguageCode, configKeys);
                        using (objReader = DbFactory.GetDbReader(m_sDSN, sSQL.ToString()))
                        {
                            while (objReader.Read())
                            {

                                objElemTemp2 = objDOM.CreateElement("TransactionTypes");
                                objElemTemp2.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("TransId")));

                                objElemTemp2.InnerText = objReader.GetString("TransDesc");
                                objElemTemp1.AppendChild(objElemTemp2);

                            }
                        }
                    }
                }
                return objDOM;
            }

            catch (RMAppException)
            {
                throw;
            }

            finally
            {
                sSQL = null;
                objElemTemp1 = null;
                objElemTemp = null;
                objReader = null;
                objElemTemp2 = null;
            }

        }
        private XmlDocument GetDocReserveByClaimOnFalse(XmlDocument objDOM, string p_sLobCode, string sReserveTypeCode)
        {
            XmlElement objElemTemp1 = null;
            XmlElement objElemTemp = null;
            DbReader objReader = null;
            XmlElement objElemTemp2 = null;
            try
            {

                sSQL = new StringBuilder();
                sSQL.Append("SELECT RSW_RES_CUSTOMIZATION.RSW_CUTOM_ID,RSW_RES_CUSTOMIZATION.CLAIM_TYPE_CODE,RSW_RES_CUSTOMIZATION.RESERVE_TYPE_CODE,CODES_TEXT.SHORT_CODE, CODES_TEXT.CODE_DESC FROM RSW_RES_CUSTOMIZATION, CODES_TEXT, CODES ");
                sSQL.Append(" WHERE RSW_RES_CUSTOMIZATION.RESERVE_TYPE_CODE = CODES_TEXT.CODE_ID AND CODES_TEXT.LANGUAGE_CODE = 1033 AND ");
                sSQL.Append(" CODES_TEXT.CODE_ID = CODES.CODE_ID  AND CODES.DELETED_FLAG <> -1 AND RSW_RES_CUSTOMIZATION.LOB_CODE = " + p_sLobCode + "");
                sSQL.Append(" AND  RSW_RES_CUSTOMIZATION.RESERVE_TYPE_CODE IN ( " + sReserveTypeCode + ") AND RSW_RES_CUSTOMIZATION.CLAIM_TYPE_CODE=0  ORDER BY CODES_TEXT.CODE_DESC");

                sSQL = CommonFunctions.PrepareMultilingualQuery(sSQL.ToString(), "RESERVE_TYPE", this.LanguageCode, configKeys);
                using (DbReader objReader1 = DbFactory.GetDbReader(m_sDSN, sSQL.ToString()))
                {
                    sSQL = null;
                    while (objReader1.Read())
                    {
                        objElemTemp1 = objDOM.CreateElement("ReserveCustomized");

                        objElemTemp1.SetAttribute("value", Conversion.ConvertObjToStr(objReader1.GetValue(2)));
                        objElemTemp1.SetAttribute("Name", Conversion.ConvertObjToStr(objReader1.GetValue(4)));

                        objDOM.FirstChild.AppendChild(objElemTemp1);

                        sSQL = new StringBuilder();
                        sSQL.Append("SELECT distinct CODE_DESC TransDesc,RSW_CUSTOM_TRANSTYPE.TRANS_TYPE_CODE TransId ,RSW_RES_CUSTOMIZATION.LOB_CODE LOBCODE from CODES,CODES_TEXT ,RSW_RES_CUSTOMIZATION,RSW_CUSTOM_TRANSTYPE ");
                        sSQL.Append(" WHERE   RSW_CUSTOM_TRANSTYPE.TRANS_TYPE_CODE = CODES_TEXT.CODE_ID AND CODES.RELATED_CODE_ID =RSW_RES_CUSTOMIZATION.RESERVE_TYPE_CODE AND CODES_TEXT.LANGUAGE_CODE = 1033 AND ");
                        sSQL.Append(" RSW_RES_CUSTOMIZATION.RSW_CUTOM_ID=RSW_CUSTOM_TRANSTYPE.RSW_CUTOM_ID   AND CODES_TEXT.CODE_ID=CODES.code_id  AND RSW_RES_CUSTOMIZATION.RSW_CUTOM_ID =" + Conversion.ConvertObjToInt(objReader1.GetValue("RSW_CUTOM_ID"), m_iClientId) + " AND CODES.DELETED_FLAG<>-1");
                        sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                        sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                        sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sCurrenDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                        sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sCurrenDate + "') ");
                        sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sCurrenDate + "' AND CODES.EFF_END_DATE>='" + sCurrenDate + "')) ");
                        sSQL = CommonFunctions.PrepareMultilingualQuery(sSQL.ToString(), "TRANS_TYPES", this.LanguageCode, configKeys);
                        using (objReader = DbFactory.GetDbReader(m_sDSN, sSQL.ToString()))
                        {
                            sSQL = null;
                            while (objReader.Read())
                            {

                                objElemTemp = objDOM.CreateElement("TransCustomTypes");
                                objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("TransId")));

                                objElemTemp.InnerText = objReader.GetString("TransDesc");
                                objElemTemp1.AppendChild(objElemTemp);
                            }
                        }
                        sSQL = new StringBuilder();
                        sSQL.Append("SELECT CODE_DESC TransDesc,CODES.CODE_ID TransId from CODES,CODES_TEXT WHERE   CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES.RELATED_CODE_ID =" + Conversion.ConvertObjToInt(objReader1.GetValue("RESERVE_TYPE_CODE"), m_iClientId) + " AND ");
                        sSQL.Append(" CODES.CODE_ID NOT IN (SELECT TRANS_TYPE_CODE FROM  RSW_CUSTOM_TRANSTYPE WHERE RSW_CUTOM_ID=" + Conversion.ConvertObjToInt(objReader1.GetValue("RSW_CUTOM_ID"), m_iClientId) + " ) AND  CODES.DELETED_FLAG<>-1 AND CODES_TEXT.LANGUAGE_CODE = 1033 ");
                        sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                        sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                        sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sCurrenDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                        sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sCurrenDate + "') ");
                        sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sCurrenDate + "' AND CODES.EFF_END_DATE>='" + sCurrenDate + "')) ");

                        sSQL = CommonFunctions.PrepareMultilingualQuery(sSQL.ToString(), "TRANS_TYPES", this.LanguageCode, configKeys);
                        using (objReader = DbFactory.GetDbReader(m_sDSN, sSQL.ToString()))
                        {
                            sSQL = null;
                            while (objReader.Read())
                            {
                                objElemTemp2 = objDOM.CreateElement("TransactionTypes");
                                objElemTemp2.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("TransId")));
                                objElemTemp2.InnerText = objReader.GetString("TransDesc");
                                objElemTemp1.AppendChild(objElemTemp2);
                            }
                        }
                    }
                }
                return objDOM;
            }

            catch (RMAppException)
            {
                throw;
            }
            finally
            {
                sSQL = null;
                objElemTemp1 = null;
                objElemTemp = null;
                objElemTemp2 = null;
            }
        }


        private void CreateLobDocOnExistData( XmlDocument objDOM,string sSysSetCustom,DbReader objReader,XmlDocument p_objXmlDocument,string[] CodeArr)
        {
            XmlElement objElemParent = null;
            XmlElement objElemTemp = null;
            DataSet objDs = null;
            XmlElement objElemTempTypes = null;
            string sResByClaimType = "";
            LocalCache objCache = null;
            int iTableId = 0;
            XmlNode objNode = null;
            string sTemp = string.Empty;
            XmlDocument objDocTemp = null;
            XmlDocument objDocTrans = null;
            StringBuilder objSql = null;
            
            try
            {
                string sLobCode = CodeArr[0];
                string sCLaimTypeCode = CodeArr[1];
                objElemParent = objDOM.CreateElement("ReserveOptions");
                objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);

                string sRSWTemp = string.Empty;


                objElemTemp = objDOM.CreateElement("RSWCLaimTypes");
                objDs = DbFactory.GetDataSet(m_sDSN, "SELECT CLAIM_TYPE_CODE FROM SYS_LOB_RSW_CLAIM_TYPE WHERE LINE_OF_BUS_CODE=" + sLobCode, m_iClientId);
                if (objDs.Tables[0] != null)
                {
                    foreach (DataRow dr in objDs.Tables[0].Rows)
                    {
                        objElemTempTypes = objDOM.CreateElement("Types");
                        objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr["CLAIM_TYPE_CODE"]));
                        sRSWTemp = sRSWTemp + " " + Conversion.ConvertObjToStr(dr["CLAIM_TYPE_CODE"]);
                        objElemTempTypes.InnerText = UTILITY.GetCode(Conversion.ConvertObjToStr(dr["CLAIM_TYPE_CODE"]), m_sDSN, m_iClientId, configKeys, connectionStrings);
                        objElemTemp.AppendChild(objElemTempTypes);
                    }
                }

                objElemTemp.SetAttribute("codeid", sRSWTemp);
                objElemParent.AppendChild(objElemTemp);

                objElemTemp = objDOM.CreateElement("SysSetCustom");
                if (sSysSetCustom != "")
                    objElemTemp.InnerText = sSysSetCustom;
                else
                    objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("SYS_CLAIM_SET"));

                objElemParent.AppendChild(objElemTemp);


                objElemTemp = objDOM.CreateElement("ResClaimType");

                objSql = new StringBuilder();
                objSql.Append(string.Format(" SELECT RES_BY_CLM_TYPE FROM {0} WHERE LINE_OF_BUS_CODE = {1}", "SYS_PARMS_LOB", sLobCode));

                using (DbReader objReaderClaim = DbFactory.GetDbReader(m_sDSN, objSql.ToString()))
                {
                    if (objReaderClaim.Read())
                    {
                        objElemTemp.InnerText = Conversion.ConvertObjToStr(objReaderClaim.GetValue("RES_BY_CLM_TYPE"));
                        sResByClaimType = objElemTemp.InnerText;
                    }
                }

                objElemParent.AppendChild(objElemTemp);

                objCache = new LocalCache(m_sDSN, m_iClientId, configKeys, connectionStrings);
                iTableId = objCache.GetTableId("CLAIM_TYPE");
                objSql = new StringBuilder();
                objSql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE,CODES_TEXT.CODE_DESC,CODES.LINE_OF_BUS_CODE FROM CODES,CODES_TEXT");
                objSql.Append(" WHERE CODES.TABLE_ID =" + iTableId.ToString());
                objSql.Append(" AND CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES_TEXT.LANGUAGE_CODE = 1033 AND ");
                objSql.Append(" (CODES.LINE_OF_BUS_CODE = " + sLobCode);
                objSql.Append(" OR CODES.LINE_OF_BUS_CODE = 0 ) AND CODES.DELETED_FLAG = 0 AND CODES.CODE_ID <> 0");

                objSql.Append(" ORDER BY CODES.SHORT_CODE,CODES_TEXT.CODE_DESC");

                objSql = CommonFunctions.PrepareMultilingualQuery(objSql.ToString(), "CLAIM_TYPE", this.LanguageCode, configKeys);
                objDs = DbFactory.GetDataSet(m_sDSN, objSql.ToString(), m_iClientId);

                objNode = p_objXmlDocument.SelectSingleNode(".//ClaimTypes");
                if (objNode != null && objNode.InnerText != null && objNode.InnerText != "")
                {
                    sTemp = objNode.InnerText;
                }

                objElemTemp = GetElementTempData(sCLaimTypeCode, objDs,ref sTemp, objDOM);

                objElemParent.AppendChild(objElemTemp);
                objElemTemp = objDOM.CreateElement("ReserveTypes");

                objDocTemp = sResByClaimType.Trim().Equals("-1") ? GetReserveType(sLobCode, sTemp, true) : GetReserveType(sLobCode, sTemp, false);

                objNode = objDOM.ImportNode(objDocTemp.DocumentElement, true);

                objElemTemp.AppendChild(objNode);
                objElemParent.AppendChild(objElemTemp);
                objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);

                objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);

                objDocTrans = sResByClaimType.Trim().Equals("-1") ? GetReserveTypeCustomized(objDOM, sTemp, true, sLobCode) : GetReserveTypeCustomized(objDOM, sTemp, false, sLobCode);

                objNode = objDOM.ImportNode(objDocTrans.DocumentElement, true);

                objElemTemp.AppendChild(objNode);
                objElemParent.AppendChild(objElemTemp);
                objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);

                objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);
            }
            catch(RMAppException)
            {
                throw;
            }
            finally
            {
                 objElemParent = null;
                 objElemTemp = null;
                 objDs = null;
                 objElemTempTypes = null;
                if (objCache != null)
                {
                    objCache.Dispose();
                }
                 objNode = null;
                 objDocTemp = null;
                 objDocTrans = null;
                 objSql = null;
            }
        }

        private void CreateLobDocOnNotExistData(XmlDocument objDOM, string sSysSetCustom, XmlDocument p_objXmlDocument, string[] CodeArr)
        {
            XmlElement objElemParent = null;
            XmlElement objElemTemp = null;
            DataSet objDs = null;
            XmlElement objElemTempTypes = null;
            string sResByClaimType = "";
            LocalCache objCache = null;
            int iTableId = 0;
            XmlNode objNode = null;
            string sTemp = string.Empty;
            XmlDocument objDocTemp = null;
            StringBuilder objSql = null;
            
            try
            {
                string sLobCode = CodeArr[0];
                string sCLaimTypeCode = CodeArr[1];
                objElemParent = objDOM.CreateElement("ReserveOptions");
                objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);
                string sRSWTemp = string.Empty;

                objElemTemp = objDOM.CreateElement("RSWCLaimTypes");

                objDs = DbFactory.GetDataSet(m_sDSN, "SELECT CLAIM_TYPE_CODE FROM SYS_LOB_RSW_CLAIM_TYPE WHERE LINE_OF_BUS_CODE=" + sLobCode, m_iClientId);
                if (objDs.Tables[0] != null)
                {
                    foreach (DataRow dr in objDs.Tables[0].Rows)
                    {
                        objElemTempTypes = objDOM.CreateElement("Types");
                        objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr["CLAIM_TYPE_CODE"]));
                        sRSWTemp = sRSWTemp + " " + Conversion.ConvertObjToStr(dr["CLAIM_TYPE_CODE"]);
                        objElemTempTypes.InnerText = UTILITY.GetCode(Conversion.ConvertObjToStr(dr["CLAIM_TYPE_CODE"]), m_sDSN, m_iClientId, configKeys, connectionStrings);
                        objElemTemp.AppendChild(objElemTempTypes);
                    }
                }

                objElemTemp.SetAttribute("codeid", sRSWTemp);//123
                objElemParent.AppendChild(objElemTemp);

                objElemTemp = objDOM.CreateElement("RSWCLaimStatus");
                sRSWTemp = string.Empty;

                objDs = DbFactory.GetDataSet(m_sDSN, "SELECT CLAIM_STATUS_CODE FROM SYS_LOB_RSW_CLAIM_STATUS WHERE LINE_OF_BUS_CODE=" + sLobCode, m_iClientId);
                if (objDs.Tables[0] != null)
                {
                    foreach (DataRow dr in objDs.Tables[0].Rows)
                    {
                        objElemTempTypes = objDOM.CreateElement("Types");
                        objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr["CLAIM_STATUS_CODE"]));
                        sRSWTemp = sRSWTemp + " " + Conversion.ConvertObjToStr(dr["CLAIM_STATUS_CODE"]);
                        objElemTempTypes.InnerText = UTILITY.GetCode(Conversion.ConvertObjToStr(dr["CLAIM_STATUS_CODE"]), m_sDSN, m_iClientId, configKeys, connectionStrings);
                        objElemTemp.AppendChild(objElemTempTypes);
                    }
                }

                objElemTemp.SetAttribute("codeid", sRSWTemp);//123
                objElemParent.AppendChild(objElemTemp);

                objElemTemp = objDOM.CreateElement("SysSetCustom");
                if (sSysSetCustom != "")
                    objElemTemp.InnerText = sSysSetCustom;
                else
                    objElemTemp.InnerText = "0";

                objElemParent.AppendChild(objElemTemp);

                objElemTemp = objDOM.CreateElement("ResClaimType");

                objSql = new StringBuilder();
                objSql.Append(string.Format(" SELECT RES_BY_CLM_TYPE FROM {0} WHERE LINE_OF_BUS_CODE = {1}", "SYS_PARMS_LOB", sLobCode));

                using (DbReader objReaderClaim = DbFactory.GetDbReader(m_sDSN, objSql.ToString()))
                {
                    if (objReaderClaim.Read())
                    {
                        objElemTemp.InnerText = Conversion.ConvertObjToStr(objReaderClaim.GetValue("RES_BY_CLM_TYPE"));
                        sResByClaimType = objElemTemp.InnerText;
                    }
                }
                objElemParent.AppendChild(objElemTemp);

                objCache = new LocalCache(m_sDSN, m_iClientId, configKeys, connectionStrings);
                iTableId = objCache.GetTableId("CLAIM_TYPE");
                objCache.Dispose();
                objSql = new StringBuilder();
                objSql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE,CODES_TEXT.CODE_DESC,CODES.LINE_OF_BUS_CODE FROM CODES,CODES_TEXT");
                objSql.Append(" WHERE CODES.TABLE_ID =" + iTableId.ToString());
                objSql.Append(" AND CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES_TEXT.LANGUAGE_CODE = 1033 AND ");
                objSql.Append(" (CODES.LINE_OF_BUS_CODE = " + sLobCode);
                objSql.Append(" OR CODES.LINE_OF_BUS_CODE = 0 ) AND CODES.DELETED_FLAG = 0 AND CODES.CODE_ID <> 0");
                objSql.Append(" ORDER BY CODES.SHORT_CODE,CODES_TEXT.CODE_DESC");
                objDs = DbFactory.GetDataSet(m_sDSN, objSql.ToString(), m_iClientId);

                objSql = CommonFunctions.PrepareMultilingualQuery(objSql.ToString(), "CLAIM_TYPE", this.LanguageCode, configKeys);
                objNode = p_objXmlDocument.SelectSingleNode(".//ClaimTypes");
                if (objNode != null && objNode.InnerText != null && objNode.InnerText != "")
                {
                    sTemp = objNode.InnerText;
                }

                objElemTemp = GetElementTempData(sCLaimTypeCode, objDs,ref sTemp, objDOM);
                objElemParent.AppendChild(objElemTemp);
                objElemTemp = objDOM.CreateElement("ReserveTypes");
                if (sResByClaimType.Trim().Equals("-1"))
                {
                    objDocTemp = GetReserveType(sLobCode, sTemp, true);
                }
                else
                {
                    objDocTemp = GetReserveType(sLobCode, sTemp, false);
                }

                objNode = objDOM.ImportNode(objDocTemp.DocumentElement, true);

                objElemTemp.AppendChild(objNode);
                objElemParent.AppendChild(objElemTemp);
                objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);

                objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);
            }
            catch(RMAppException)
            {
                throw;
            }
            finally
            {
                 objElemParent = null;
                 objElemTemp = null;
                 objDs = null;
                 objElemTempTypes = null;
                 objCache.Dispose();
                 objNode = null;
                 objDocTemp = null;
                 objSql = null;
            }
           
        }

        private XmlElement GetElementTempData(string sCLaimTypeCode, DataSet objDs, ref string sTemp, XmlDocument objDOM)
        {
            
            XmlElement objElemTempTypes = null;
            XmlElement objElemTemp = objDOM.CreateElement("ClaimTypes");
            try
            {
                if (objDs.Tables[0] != null)
                {
                    for (int i = 0; i < objDs.Tables[0].Rows.Count; i++)
                    {
                        DataRow dr = objDs.Tables[0].Rows[i];
                        if ((i == 0) && (sTemp == ""))
                        {
                            sTemp = sCLaimTypeCode == "" ? Conversion.ConvertObjToStr(dr[0]) : sCLaimTypeCode;
                        }

                        objElemTempTypes = objDOM.CreateElement("Types");
                        objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr[0]));
                        if (sTemp.Trim().Equals(Conversion.ConvertObjToStr(dr[0])))
                        {
                            objElemTempTypes.SetAttribute("selected", "1");
                        }
                        objElemTempTypes.InnerText = Conversion.ConvertObjToStr(dr[2]);
                        objElemTemp.AppendChild(objElemTempTypes);
                    }

                }
                return objElemTemp;
            }
            catch(RMAppException)
            {
                throw;
            }
            finally
            {
                objElemTempTypes = null;
                objElemTemp = null;
            }

        }

        private string GetElementLobDataOnMatchCodeID(DataSet objDs, XmlDocument objDOM, XmlElement objElemTemp, string sLOB, string sLobCode)
        {
            XmlElement objElemTempTypes = null;
            try
            {
                foreach (DataRow dr in objDs.Tables[0].Rows)
                {
                    objElemTempTypes = objDOM.CreateElement("Types");
                    objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                    objElemTempTypes.InnerText = Conversion.ConvertObjToStr(dr["CODE_DESC"]);
                    objElemTemp.AppendChild(objElemTempTypes);
                    switch (sLOB)
                    {
                        case "":
                            if (sLobCode.Trim().Equals(""))
                                sLobCode = Conversion.ConvertObjToStr(dr["CODE_ID"]);
                            break;
                        default:
                            if (sLobCode.Trim().Equals(""))
                                sLobCode = sLOB;
                            break;
                    }
                    if (sLobCode.Trim().Equals(Conversion.ConvertObjToStr(dr["CODE_ID"])))
                    {
                        objElemTempTypes.SetAttribute("selected", "1");
                    }

                }
                return sLobCode;
            }
            catch(RMAppException)
            {
                throw;
            }
            finally
            {
                objElemTempTypes = null;
            }
        }

        private string GetClaimTypeCodeLobCode(int iClaimId, ref string sLOB, string sCLaimTypeCode)
        {
            
            StringBuilder objSql = new StringBuilder();
            try
            {
                if (iClaimId != 0)
                {
                    objSql.Append(" SELECT LINE_OF_BUS_CODE,CLAIM_TYPE_CODE FROM CLAIM ");
                    objSql.Append(" WHERE CLAIM_ID=" + iClaimId + " ");

                    using (DbReader objReaderLOB = DbFactory.GetDbReader(m_sDSN, objSql.ToString()))
                    {
                        if (objReaderLOB.Read())
                        {
                            sLOB = Conversion.ConvertObjToStr(objReaderLOB.GetValue("LINE_OF_BUS_CODE"));
                            sCLaimTypeCode = Conversion.ConvertObjToStr(objReaderLOB.GetValue("CLAIM_TYPE_CODE"));
                        }
                    }
                }
                return sCLaimTypeCode;
            }
            catch(RMAppException)
            {
                throw;
            }
            finally
            {
                objSql = null;
            }
        }
    }

}
