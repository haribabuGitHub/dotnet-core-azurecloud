using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using System;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Xml;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    public class AutoDiscTransReserveMapping
    {
        /// <summary>
        /// User name
        /// </summary>
        private readonly string m_sUserName = "";

        /// <summary>
        /// Connection string
        /// </summary>       
        private readonly string m_sConnectionString = string.Empty;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;
        private readonly int m_iClientId = 0;

        #region Constructor
        /// <summary>
        /// Default constructor
        /// </summary>
        public AutoDiscTransReserveMapping(IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            localConfig = configJson;
            connectionStrings = ConnectionStringKeys;
        }
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_sConnString">Connection string</param>
        public AutoDiscTransReserveMapping(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)

        {
            try
            {
                localConfig = configJson;
                connectionStrings = ConnectionStringKeys;
                m_sConnectionString = p_sConnString;
                m_iClientId = p_iClientId;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("IAIABCFundsTransMapping.Constructor.Error", p_iClientId), p_objEx);
            }

        }
        /// <summary>
        /// Overloaded constructor
        /// </summary>
        /// <param name="p_sLoginName">Login Name</param>
        /// <param name="p_sConnectionString">Connection String</param>
        public AutoDiscTransReserveMapping(string p_sLoginName, string p_sConnectionString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            try
            {
                m_sUserName = p_sLoginName;
                m_sConnectionString = p_sConnectionString;
                m_iClientId = p_iClientId;
                localConfig = configJson;
                connectionStrings = ConnectionStringKeys;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("IAIABCFundsTransMapping.Constructor.Error", p_iClientId), p_objEx);
            }

        }
        #endregion
        #region Properties
        public int LanguageCode { get; set; } = 0;
        #endregion

        public XmlDocument GetReserveTransList()
        {
            string sTransType = "";
            string sMastReserType = "";
            XmlDocument p_objXmlDocument = new XmlDocument();
            try
            {

                XmlElement objRoot = p_objXmlDocument.CreateElement("ReserveTransSetup");
                p_objXmlDocument.AppendChild(objRoot);


                using (LocalCache objCache = new LocalCache(m_sConnectionString, m_iClientId, localConfig, connectionStrings))
                {
                    sTransType = objCache.GetTableId("TRANS_TYPES").ToString();
                    sMastReserType = objCache.GetTableId("RESERVE_TYPE").ToString();
                }

                StringBuilder sbSql = new StringBuilder();
                XmlNode objNode = p_objXmlDocument.CreateElement("TransactionTypes");
                sbSql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE,CODES_TEXT.CODE_DESC");
                sbSql.Append(" FROM CODES,CODES_TEXT WHERE CODES.TABLE_ID = " + sTransType);
                sbSql.Append(" AND CODES.CODE_ID = CODES_TEXT.CODE_ID AND ");
                sbSql.Append(" CODES.DELETED_FLAG = 0");
                sbSql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033");
                sbSql.Append(" ORDER BY CODES.SHORT_CODE");

                sbSql = CommonFunctions.PrepareMultilingualQuery(sbSql.ToString(), "TRANS_TYPES", this.LanguageCode, localConfig);
                XmlElement objElement;
                using (DbReader objRead = DbFactory.GetDbReader(m_sConnectionString, sbSql.ToString()))
                {
                    while (objRead.Read())
                    {
                        objElement = p_objXmlDocument.CreateElement("option");
                        objElement.SetAttribute("value", Conversion.ConvertObjToStr(objRead.GetValue(0)));
                        objElement.InnerText = Conversion.ConvertObjToStr(objRead.GetValue(1)).Trim() + " "
                            + Conversion.ConvertObjToStr(objRead.GetValue(2)).Trim();
                        objNode.AppendChild(objElement);
                    }
                }

                objRoot.AppendChild(objNode);
                sbSql = new StringBuilder();
                objNode = p_objXmlDocument.CreateElement("ReserveTypes");
                sbSql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE,CODES_TEXT.CODE_DESC");
                sbSql.Append(" FROM CODES,CODES_TEXT WHERE CODES.TABLE_ID = " + sMastReserType);
                sbSql.Append(" AND CODES.CODE_ID = CODES_TEXT.CODE_ID AND ");
                sbSql.Append(" CODES.DELETED_FLAG = 0");
                sbSql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033");
                sbSql.Append(" ORDER BY CODES.SHORT_CODE");
                sbSql = CommonFunctions.PrepareMultilingualQuery(sbSql.ToString(), "RESERVE_TYPE", this.LanguageCode, localConfig);
                using (DbReader objRead = DbFactory.GetDbReader(m_sConnectionString, sbSql.ToString()))
                {
                    while (objRead.Read())
                    {
                        objElement = p_objXmlDocument.CreateElement("option");
                        objElement.SetAttribute("value", Conversion.ConvertObjToStr(objRead.GetValue(0)));
                        objElement.InnerText = Conversion.ConvertObjToStr(objRead.GetValue(1)).Trim() + " "
                            + Conversion.ConvertObjToStr(objRead.GetValue(2)).Trim();
                        objNode.AppendChild(objElement);
                    }
                }

                objRoot.AppendChild(objNode);
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("AutoDiscTransReserveMapping.Get.Error", m_iClientId), p_objEx);
            }

            return p_objXmlDocument;

        }

        public XmlDocument Get()
        {
            XmlDocument p_objXmlDocument = new XmlDocument();
            try
            {

                XmlElement objRoot = p_objXmlDocument.CreateElement("ReserveTransSetup");
                p_objXmlDocument.AppendChild(objRoot);
                XmlElement objXMLElem = p_objXmlDocument.CreateElement("Mapping");
                XmlElement objListHead = null;
                XmlElement objListOption = null;
                objListHead = p_objXmlDocument.CreateElement("listhead");
                string sNode = "<MapRowId>RowId</MapRowId>";
                sNode += "<TransCodeId>TransCodeId</TransCodeId>";
                sNode += "<TransType>Transaction Type</TransType>";
                sNode += "<ReserveCodeid>ReserveCodeid</ReserveCodeid>";
                sNode += "<ReserveType>Reserve Type</ReserveType>";

                objListHead.InnerXml = sNode;
                objXMLElem.AppendChild(objListHead);


                StringBuilder sbSql = new StringBuilder();
                sbSql.Append("SELECT MAP_ROW_ID , TRANS_CODE_ID, RESERVE_CODE_ID FROM DISCOUNT_TRANS_RESERVE_MAPPI");

                using (DbReader objRead = DbFactory.GetDbReader(m_sConnectionString, sbSql.ToString()))
                {
                    while (objRead.Read())
                    {
                        objListOption = p_objXmlDocument.CreateElement("option");
                        XmlElement objListValues = p_objXmlDocument.CreateElement("MapRowId");
                        objListValues.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("MAP_ROW_ID"));
                        objListOption.AppendChild(objListValues);

                        objListValues = p_objXmlDocument.CreateElement("TransCodeId");
                        objListValues.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("TRANS_CODE_ID"));
                        objListOption.AppendChild(objListValues);

                        objListValues = p_objXmlDocument.CreateElement("TransType");
                        objListValues.InnerText = GetCodeInfo(Conversion.ConvertObjToStr(objRead.GetValue("TRANS_CODE_ID")));
                        objListOption.AppendChild(objListValues);

                        objListValues = p_objXmlDocument.CreateElement("ReserveCodeid");
                        objListValues.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("RESERVE_CODE_ID"));
                        objListOption.AppendChild(objListValues);

                        objListValues = p_objXmlDocument.CreateElement("ReserveType");
                        objListValues.InnerText = GetCodeInfo(Conversion.ConvertObjToStr(objRead.GetValue("RESERVE_CODE_ID")));
                        objListOption.AppendChild(objListValues);

                        objXMLElem.AppendChild(objListOption);

                    }
                }
                objRoot.AppendChild(objXMLElem);


            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("IAIABCFundsTransMapping.Get.Error", m_iClientId), p_objEx);
            }

            return p_objXmlDocument;
        }

        public bool DeleteMapping(XmlDocument p_objXmlDocument)
        {
            int iMapRowId;
            bool bReturnValue;
            try
            {
                XmlNode objXmlNode = p_objXmlDocument.SelectSingleNode("/ReserveTransSetup/DeleteRowId");
                string[] strDeleteRowId = objXmlNode.InnerText.Split(',');

                using (DbConnection objDbConnection = DbFactory.GetDbConnection(m_sConnectionString))
                {
                    foreach (string sRowId in strDeleteRowId)
                    {
                        iMapRowId = Conversion.ConvertStrToInteger(sRowId);

                        string sSQL = "DELETE FROM DISCOUNT_TRANS_RESERVE_MAPPI WHERE MAP_ROW_ID= "
              + iMapRowId.ToString();

                        objDbConnection.Open();
                        objDbConnection.ExecuteNonQuery(sSQL);
                        objDbConnection.Close();
                    }
                }

                bReturnValue = true;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("IAIABCFundsTransMapping.Save.Error", m_iClientId), p_objEx);
            }

            return bReturnValue;
        }
        public bool SaveMapping(XmlDocument p_objXmlDocument)
        {
            int iTransCode;
            int iReseverCode;
            string sUser = m_sUserName;
            bool bReturnValue;
            try
            {
                XmlNodeList objNodeCollection = p_objXmlDocument.SelectNodes("/ReserveTransSetup/option");
                XmlNode objXnode = null;

                using (DbConnection objDbConnection = DbFactory.GetDbConnection(m_sConnectionString))
                {
                    foreach (XmlNode objXmlNode in objNodeCollection)
                    {
                        objXnode = objXmlNode.SelectSingleNode("TransCodeId");
                        iTransCode = Conversion.ConvertStrToInteger(objXnode.InnerText);

                        objXnode = objXmlNode.SelectSingleNode("ReserveCodeid");
                        iReseverCode = Conversion.ConvertStrToInteger(objXnode.InnerText);


                        int iNextId = Claims.Common.Utilities.GetNextUID(m_sConnectionString, "DISCOUNT_TRANS_RESERVE_MAPPI", m_iClientId);


                        string sDate = "'" + Conversion.ToDbDateTime(DateTime.Now) + "'";
                        string sSQL = "INSERT INTO DISCOUNT_TRANS_RESERVE_MAPPI (MAP_ROW_ID, TRANS_CODE_ID, RESERVE_CODE_ID, DTTM_RCD_ADDED, ADDED_BY_USER, DTTM_RCD_LAST_UPD, UPDATED_BY_USER) VALUES ("
              + iNextId.ToString() + ", " + iTransCode.ToString() + ", " + iReseverCode.ToString() + "," + sDate + ",'" + sUser + "'," + sDate + ",'" + sUser + "'" + ")";

                        objDbConnection.Open();
                        objDbConnection.ExecuteNonQuery(sSQL);
                        objDbConnection.Close();
                    }
                }


                bReturnValue = true;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("IAIABCFundsTransMapping.Save.Error", m_iClientId), p_objEx);
            }

            return bReturnValue;
        }

        private string GetCodeInfo(string p_sCode)
        {
            string sShortCode = "";
            string sCodeDesc = "";
            int icode = Conversion.ConvertStrToInteger(p_sCode);
            LocalCache m_objLocalCache = new LocalCache(m_sConnectionString, m_iClientId, localConfig, connectionStrings);
            m_objLocalCache.GetCodeInfo(icode, ref sShortCode, ref sCodeDesc, this.LanguageCode); //Aman MITS 31745
            return sShortCode + " " + sCodeDesc;


        }
    }
}