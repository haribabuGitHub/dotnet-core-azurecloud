using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Db;
using System.Text;
using Claims.Security;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   Implements the Transaction Type Change Utility Form
    /// </summary>
    public class TransTypeChange
    {
        /// <summary>
        /// Connection String variable
        /// </summary>
      readonly  private string m_sConnStr = "";
        /// <summary>
        /// Language Code of the user
        /// </summary>
        private int m_iLangCode = 0;

        readonly private int m_iClientId = 0;

        readonly UserLogin m_oUserLogin = null;

        /// <summary>
        /// IConfiguration Service
        /// </summary>
        readonly private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;


        /// <summary>
        /// Default Constructor
        /// </summary>
        /// <param name="p_sConnStr">Connection String</param>
        public TransTypeChange(string p_sConnStr, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_sConnStr = p_sConnStr;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }

        public TransTypeChange(UserLogin p_oUserLogin, string p_sConnStr, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_oUserLogin = p_oUserLogin;
            m_sConnStr = p_sConnStr;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }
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



        private void GetSQLData(StringBuilder sbSQL,bool isBaseLangCode,int iTransId,int iUserLangCode,XmlElement objElm, ref XmlDocument p_objXmlDoc)
        {
            int iResType = 0;
            XmlElement objNewTransDtl = null;
            XmlElement objNewCod = null;
            LocalCache objCache = null;
            objCache = new LocalCache(m_sConnStr, m_iClientId, configKeys, connectionStrings);
            try
            {
                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sbSQL.ToString()))
                {
                    while (objRdr.Read())
                    {
                        
                        sbSQL = new StringBuilder();
                        iResType = objCache.GetRelatedCodeId(Conversion.ConvertObjToInt(objRdr.GetValue("TRANS_TYPE_CODE"), m_iClientId));
                        objNewTransDtl = p_objXmlDoc.CreateElement("TransDetail");
                        objNewTransDtl.SetAttribute("id", objRdr.GetInt32("SPLIT_ROW_ID").ToString());
                        objNewTransDtl.SetAttribute("transcode", objRdr.GetInt32(1).ToString());
                        objNewTransDtl.SetAttribute("reservecode", iResType.ToString());
                        var currencyValue = CommonFunctions.ConvertByCurrencyCode(CommonFunctions.GetBaseCurrencyCode(m_sConnStr), objRdr.GetDouble(2), m_sConnStr, m_iClientId, configKeys);
                        if (!isBaseLangCode)
                        {
                            objNewTransDtl.SetAttribute("reservedesc", "Reserve: " + objCache.GetShortCode(iResType) + " - " +
                                    objCache.GetCodeDesc(iResType, iUserLangCode) + ";     Amount: " +
                                    Conversion.ConvertObjToStr(string.Format(currencyValue)));
                        }
                        else
                        {
                            objNewTransDtl.SetAttribute("reservedesc", "Reserve: " + objCache.GetShortCode(iResType) + " - " +
                                 objCache.GetCodeDesc(iResType) + ";     Amount: " +
                                 Conversion.ConvertObjToStr(string.Format(currencyValue)));
                        }

                        objNewTransDtl.SetAttribute("fromdt", Conversion.GetUIDate(Conversion.ConvertObjToStr(objRdr.GetValue("FROM_DATE")), m_oUserLogin.objUser.NlsCode.ToString(), m_iClientId, configKeys, connectionStrings));
                        objNewTransDtl.SetAttribute("todt", Conversion.GetUIDate(Conversion.ConvertObjToStr(objRdr.GetValue("TO_DATE")), m_oUserLogin.objUser.NlsCode.ToString(), m_iClientId, configKeys, connectionStrings));
                        if (string.IsNullOrEmpty(Convert.ToString((objRdr.GetValue("USER1_CODE_DESC")))))
                        {
                            objNewTransDtl.SetAttribute("title", objRdr.GetString(5) + " - " + objRdr.GetString(7));
                        }
                        else
                        {
                            objNewTransDtl.SetAttribute("title", objRdr.GetString(5) + " - " + objRdr.GetString("USER1_CODE_DESC"));
                        }

                        objElm.AppendChild(objNewTransDtl);

                        sbSQL.Append("SELECT CODES.CODE_ID,CODES.SHORT_CODE,CODES_TEXT.CODE_DESC FROM CODES,CODES_TEXT WHERE ");
                        sbSQL.Append("CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES.TABLE_ID = 1075 AND ");
                        sbSQL.Append("CODES_TEXT.LANGUAGE_CODE = 1033 AND ");
                        sbSQL.Append("CODES.RELATED_CODE_ID = " + iResType);
                        sbSQL.Append(" AND CODES.CODE_ID <> " + iTransId);
                        sbSQL.Append(" AND CODES.DELETED_FLAG <> -1");
                        sbSQL = CommonFunctions.PrepareMultilingualQuery(sbSQL.ToString(), "TRANS_TYPES", this.LanguageCode, configKeys);
                        using (DbReader objRdrCds = DbFactory.GetDbReader(m_sConnStr, sbSQL.ToString()))
                        {
                            while (objRdrCds.Read())
                            {
                                objNewCod = p_objXmlDoc.CreateElement("Code");
                                objNewCod.SetAttribute("title", objRdrCds.GetString("SHORT_CODE") + " - " +
                                    objRdrCds.GetString("CODE_DESC"));
                                objNewCod.SetAttribute("id", objRdrCds.GetInt32("CODE_ID").ToString());
                                objNewTransDtl.AppendChild(objNewCod);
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
                objNewTransDtl = null;
                objNewCod = null;
            }
           
        }

        /// <summary>
        /// Gets the data for a particular Control Number
        /// </summary>
        /// <param name="p_objXmlDoc">Input xml structure document</param>
        /// <param name="p_objErrs">Errors Collection</param>
        /// <returns>Xml document containing the data</returns>
        public XmlDocument Get(XmlDocument p_objXmlDoc)
        {
            string sControlNo = "";
            string sSQL = "";
            string sPayee = "";
            int iTransId = 0;
         
            XmlElement objElm = null;
           
            StringBuilder sbSQL = null;

            int iUserLangCode = 0;
            int iBaseLangCode = 0;
            bool isBaseLangCode = false;
           
            try
            {

                iUserLangCode = this.LanguageCode;
                iBaseLangCode = Convert.ToInt32(configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0]);

                if (int.Equals(iUserLangCode, 0) || int.Equals(iBaseLangCode, iUserLangCode))
                    isBaseLangCode = true;

               
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//PaymentCtlNum");
                if (objElm != null)
                    sControlNo = objElm.InnerText.Trim();
                if (string.IsNullOrEmpty(sControlNo))
                    return p_objXmlDoc;
                sSQL = "SELECT * FROM FUNDS WHERE CTL_NUMBER='" + sControlNo.Replace("'", "''") + "'";
                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL))
                {

                    if (objRdr.Read())
                    {
                        sPayee = objRdr.GetString("FIRST_NAME") + " " + objRdr.GetString("LAST_NAME");
                        iTransId = objRdr.GetInt32("TRANS_ID");
                    }
                    else
                    {
                        return p_objXmlDoc;
                    }
                }


                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//FundsTransSplit");
                objElm.SetAttribute("payee", sPayee);

                sbSQL = new StringBuilder();

                sbSQL.Append("SELECT FTS.SPLIT_ROW_ID,FTS.TRANS_TYPE_CODE,FTS.AMOUNT,FTS.FROM_DATE,FTS.TO_DATE, ");
                sbSQL.Append("C1.SHORT_CODE, C1.RELATED_CODE_ID, CT1.CODE_DESC, ");

                if (!isBaseLangCode)
                    sbSQL.Append("U_CT1.CODE_DESC USER1_CODE_DESC ");
                else
                    sbSQL.Append(" '' USER1_CODE_DESC  ");


                sbSQL.Append("FROM FUNDS_TRANS_SPLIT FTS ");
                sbSQL.Append("INNER JOIN CODES C1 ON  C1.CODE_ID = FTS.TRANS_TYPE_CODE ");
                sbSQL.Append("INNER JOIN CODES_TEXT CT1 ON CT1.CODE_ID = C1.CODE_ID AND CT1.LANGUAGE_CODE = " + iBaseLangCode);
                if (!isBaseLangCode)
                    sbSQL.Append(" LEFT OUTER JOIN CODES_TEXT U_CT1 ON U_CT1.CODE_ID = C1.CODE_ID AND U_CT1.LANGUAGE_CODE = " + iUserLangCode);
                sbSQL.Append(" WHERE TRANS_ID = " + iTransId + " ");
                 GetSQLData(sbSQL, isBaseLangCode, iTransId, iUserLangCode, objElm, ref p_objXmlDoc);
                return p_objXmlDoc;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TransTypeChange.Get.GetErr", m_iClientId), p_objEx);
            }
            finally
            {
                objElm = null;               
            }
        }


        /// <summary>
        /// Saves the changed data for a particular payment control number
        /// </summary>
        /// <param name="p_objXmlDoc">Input xml document with data</param>
        /// <returns>Saved xml document</returns>
        public XmlDocument Save(XmlDocument p_objXmlDoc)
        {
            int iSplitRowId = 0;
            int iTransTypeCode = 0;
            string sFromDt = "";
            string sToDt = "";
            string sSQL = "";
            DbConnection objConn = null;
            XmlNodeList objNodLst = null;
            try
            {
                objConn = DbFactory.GetDbConnection(m_sConnStr);
                objConn.Open();
                objNodLst = p_objXmlDoc.GetElementsByTagName("TransDetail");
                foreach (XmlElement objNod in objNodLst)
                {
                    iSplitRowId = Conversion.ConvertStrToInteger(objNod.GetAttribute("id").ToString());
                    sFromDt = objNod.GetAttribute("fromdt");
                    sToDt = objNod.GetAttribute("todt");
                    iTransTypeCode = Conversion.ConvertStrToInteger(objNod.GetAttribute("transcode").ToString());
                    if ((iSplitRowId != 0) && (iTransTypeCode != 0))
                    {
                        if (!sFromDt.Trim().Equals(""))
                        {
                            sFromDt = Conversion.GetDate(sFromDt);
                        }
                        if (!sToDt.Trim().Equals(""))
                        {
                            sToDt = Conversion.GetDate(sToDt);
                        }
                        sSQL = "UPDATE FUNDS_TRANS_SPLIT SET TRANS_TYPE_CODE = " + iTransTypeCode.ToString()
                            + ", FROM_DATE='" + sFromDt + "', TO_DATE='" + sToDt + "'  WHERE SPLIT_ROW_ID = " + iSplitRowId;
                        objConn.ExecuteNonQuery(sSQL);
                    }
                }
                return p_objXmlDoc;
            }
            catch (RMAppException )
            {
                throw ;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TransTypeChange.Save.SaveErr", m_iClientId), p_objEx);
            }
            finally
            {
                if (objConn != null)
                {
                    objConn.Dispose();
                    objConn = null;
                }
                objNodLst = null;
            }
        }
    }
}