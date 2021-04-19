 
using System;using Microsoft.Extensions.Configuration;
using System.Data;
using System.Xml;
using Claims.Db;
using System.Text;
using System.Globalization;
using Claims.ExceptionTypes;
using Claims.Common;
using System.Collections.Generic;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;
using Utilities = Claims.Common.Utilities;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
  ///<summary>
  ///Purpose :   This class Creates, Edits Multi Currency information.
  /// </summary>
  public class MultiCurrency
  {
    #region Private Functions
    private string m_sUserName = string.Empty;

    /// <summary>
    /// Connection String
    /// </summary>
    private string m_sConnectString = string.Empty;
    private int m_iClientId = 0;//sonali

        /// <summary>
        /// IConfiguration Service
        /// </summary>
        private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;
        #endregion Private Functions

        #region Public Functions
        public MultiCurrency(string p_sLoginName, string p_sConnectString,int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
    {
      m_sUserName = p_sLoginName;
      m_sConnectString = p_sConnectString;
      m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }

    
    /// <summary>
    /// Function Gets data to populate Screen
    /// </summary>
    /// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
    /// <returns>Xml containing the data to be populated on screen</returns>

    public XmlDocument Get(XmlDocument p_objXmlDocument)
    {
      XmlElement objElement = null;
      string sSQL = string.Empty;
      DbReader objRead = null;
      XmlElement objLstRow = null;
      XmlElement objRowTxt = null;
      string sSourceCurrencyId = string.Empty;
      string sDestinationCurrencyId = string.Empty;
      try
      {
        sSQL = "SELECT CURR_ROW_ID,EXCHANGE_RATE,DESTINATION_CURRENCY_CODE,SOURCE_CURRENCY_CODE,DESTINATIONCURR.SHORT_CODE DESTINATION , SOURCECURR.SHORT_CODE SOURCE FROM CURRENCY_RATE,CODES_TEXT SOURCECURR,CODES_TEXT DESTINATIONCURR where DESTINATIONCURR.CODE_ID = DESTINATION_CURRENCY_CODE and SOURCECURR.CODE_ID =SOURCE_CURRENCY_CODE ORDER BY CURR_ROW_ID";
        objRead = DbFactory.GetDbReader(m_sConnectString, sSQL);

        objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//ExchangeRateList");

        while (objRead.Read())
        {
          objLstRow = p_objXmlDocument.CreateElement("listrow");

          //we will use Conversion.ConvertObjToStr insteaof Cpnversion.CastToType as want the output as string and CastToType function accepts string as input
          objRowTxt = p_objXmlDocument.CreateElement("CurrencyRowId");
          objRowTxt.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("CURR_ROW_ID"));
          objLstRow.AppendChild(objRowTxt);


          objRowTxt = p_objXmlDocument.CreateElement("SourceCurrency");
          objRowTxt.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("SOURCE"));
          objRowTxt.SetAttribute("codeid", sSourceCurrencyId);
          objLstRow.AppendChild(objRowTxt);
          

          objRowTxt = p_objXmlDocument.CreateElement("DestinationCurrency");
          objRowTxt.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("DESTINATION"));
          objRowTxt.SetAttribute("codeid", sDestinationCurrencyId);
          objLstRow.AppendChild(objRowTxt);

          objRowTxt = p_objXmlDocument.CreateElement("ExchangeRate");
          objRowTxt.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("EXCHANGE_RATE"));
          objLstRow.AppendChild(objRowTxt);

          objElement.AppendChild(objLstRow);
        }
        if (!objRead.IsClosed)
        {
          objRead.Close();
        }
        return p_objXmlDocument;
      }
      catch (Exception p_objEx)
      {
        throw new RMAppException(Globalization.GetString("MultiCurrency.Get.Error",m_iClientId), p_objEx);//sonali
      }
      finally
      {
        if (!objRead.IsClosed)
        {
          objRead.Close();
        }
        objRead = null;
      }
    }
    public XmlDocument GetCurrencyExchangeRate(XmlDocument p_objXmlDocument, bool bHasOverRidePermission)
    {
        XmlElement objElement = null;
        string sSQL = string.Empty;
        string sStateName = string.Empty;
        int iSelectedDestinationCurrencyId = 0;
        int iSelectedSourceCurrencyId = 0;
        double dblExchangeRate = 0;
        LocalCache objCache = null;

        try
        {

            objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SelectedDestinationCurrency']");
            if (objElement != null)
            {
                objCache = new LocalCache(m_sConnectString, m_iClientId, configKeys, connectionStrings);
                iSelectedDestinationCurrencyId = Conversion.ConvertStrToInteger(objElement.InnerText);

                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SelectedSourceCurrency']");
                if (objElement != null)
                {
                    iSelectedSourceCurrencyId = Conversion.ConvertStrToInteger(objElement.InnerText);
                }

                if (iSelectedSourceCurrencyId == 0)
                {
                    iSelectedSourceCurrencyId = iSelectedDestinationCurrencyId;
                }


                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DestinationCurrency']");
                objElement.InnerText = objCache.GetShortCode(iSelectedDestinationCurrencyId);



                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SourceCurrencyText']");
                objElement.InnerText = objCache.GetCodeDesc(iSelectedSourceCurrencyId);

                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SourceCurrency']");
                objElement.Attributes["codeid"].Value = iSelectedSourceCurrencyId.ToString();
                objElement.InnerText = objCache.GetShortCode(iSelectedSourceCurrencyId);


                try
                {
                    dblExchangeRate = CommonFunctions.ExchangeRateSrc2Dest(iSelectedSourceCurrencyId, iSelectedDestinationCurrencyId, m_sConnectString, m_iClientId, configKeys);

                }
                catch (Exception objExp)
                {
                    if (bHasOverRidePermission)
                        dblExchangeRate = 0;
                    else
                    {
                        throw objExp;
                    }
                }


                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ExchangeRate']");
                objElement.InnerText = dblExchangeRate.ToString();


            }
            p_objXmlDocument.SelectSingleNode("//ExchangeRateOverRide").InnerText = bHasOverRidePermission.ToString();
            return p_objXmlDocument;
        }
        catch (RMAppException p_objEx)
        {
            throw new RMAppException(Globalization.GetString("MultiCurrency.GetSelectedMultiCurrencyInfo.Error", m_iClientId), p_objEx);
        }
        catch (Exception e)
        {
            throw e;
        }
        finally
        {

        }
    }

    /// <summary>
    /// Saves the data to the database
    /// </summary>
    /// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
    /// <returns>True/False</returns>
    public XmlDocument Save(XmlDocument p_objXmlDocument)
    {
      string sRowId = string.Empty;
      string sSourceCurrencyId = string.Empty;
      string sDestinationCurrencyId = string.Empty;
      string sExchangeRate = string.Empty;
            string sExchangeRateDate = string.Empty;
      string sSQL = string.Empty;
      string sSQLHist = string.Empty;
      int iNextUIDHist = 0;
      StringBuilder sbSqlHist = new StringBuilder();
      StringBuilder sbSql = new StringBuilder();
      int iNextUID = 0;
      XmlElement objElm = null;
      DbConnection objConn = null;
      CommonFunctions.CacheTable m_Cache = null;
      string sInverseExchangeRate = string.Empty;
      StringBuilder sISql = new StringBuilder();
      string sISQL = string.Empty;
      Double dExchangeRate = 0;
      string sInverseRowId = string.Empty;
      Dictionary<string, string> strDictParams = new Dictionary<string, string>();
      try
      {
        if (ValidateXMLData(p_objXmlDocument))
        {
        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='CurrencyRowId']");
        if (objElm != null)
          sRowId = objElm.InnerText;

        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SourceCurrency']");
        if (objElm != null)
          sSourceCurrencyId = objElm.GetAttribute("codeid");

        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DestinationCurrency']");
        if (objElm != null)
          sDestinationCurrencyId = objElm.GetAttribute("codeid");


        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ExchangeRate']");
        if (objElm != null)
          sExchangeRate = objElm.InnerText;

        dExchangeRate = Conversion.ConvertStrToDouble(sExchangeRate);
        if (!dExchangeRate.Equals(0))
        {
            sExchangeRate = Conversion.FormatExchangeRate(dExchangeRate);
            sInverseExchangeRate = Conversion.FormatExchangeRate(1 / dExchangeRate);
        }
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ExchangeRateDate']");
                    if (objElm != null)
                        sExchangeRateDate = objElm.InnerText;

        objConn = DbFactory.GetDbConnection(m_sConnectString);
        objConn.Open();
        sInverseRowId = GetExistingInverseRateRowId(sSourceCurrencyId, sDestinationCurrencyId);

        if (sRowId != "")
        {
          string sLastUpdatedDttm = Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss"));
          string sLastUpdated = Conversion.GetDate(DateTime.Now.ToString("yyyyMMdd"));
                        iNextUIDHist = Claims.Common.Utilities.GetNextUID(m_sConnectString, "CURRENCY_RATE_HIST", m_iClientId);
					   
                        if (!string.IsNullOrEmpty(sInverseRowId))
                        {
                            iNextUID = Claims.Common.Utilities.GetNextUID(m_sConnectString, "CURRENCY_RATE_HIST", m_iClientId);
                         
                            sISQL = string.Format("INSERT INTO CURRENCY_RATE_HIST(ROW_ID,CR_CURR_ROW_ID,CR_DESTINATION_CURRENCY_CODE,CR_SOURCE_CURRENCY_CODE,CR_EXCHANGE_RATE,CR_EXCHANGE_RATE_DATE,CR_EFFECTIVE_DATE,CR_DTTM_RCD_ADDED,CR_ADDED_BY_USER,CR_UPDATED_BY_USER,DTTM_RCD_ADDED,ADDED_BY_USER) SELECT {0},CURR_ROW_ID,DESTINATION_CURRENCY_CODE,SOURCE_CURRENCY_CODE,{4},EXCHANGE_RATE_DATE,EFFECTIVE_DATE,DTTM_RCD_ADDED,'{2}','{2}',{1},'{2}' FROM CURRENCY_RATE where CURR_ROW_ID={3}", iNextUID, sLastUpdatedDttm, m_sUserName, sInverseRowId, sInverseExchangeRate);
                            objConn.ExecuteNonQuery(sISQL);
                        }
                       
                        if (!(strDictParams.ContainsKey("SourceCurrency") || strDictParams.ContainsKey("DestinationCurrency")))
                        {
                            strDictParams.Add("SourceCurrency", sSourceCurrencyId);
                            strDictParams.Add("DestinationCurrency", sDestinationCurrencyId);
                        }
                       
                        if (sExchangeRateDate == "") 
                        {
                            sSQL = string.Format("UPDATE CURRENCY_RATE SET SOURCE_CURRENCY_CODE = {0} , DESTINATION_CURRENCY_CODE = {1} , EXCHANGE_RATE = {2}, EFFECTIVE_DATE = {3}, DTTM_RCD_ADDED = {4}, UPDATED_BY_USER='{5}' WHERE CURR_ROW_ID = {6}", "~SourceCurrency~", "~DestinationCurrency~", sExchangeRate, sLastUpdated, sLastUpdatedDttm, m_sUserName, sRowId);
                            if (!string.IsNullOrEmpty(sInverseRowId))
                            {
                               
                                sISQL = string.Format("UPDATE CURRENCY_RATE SET DESTINATION_CURRENCY_CODE = {0} , SOURCE_CURRENCY_CODE = {1} , EXCHANGE_RATE = {2}, EFFECTIVE_DATE = {3}, DTTM_RCD_ADDED = {4}, UPDATED_BY_USER='{5}' WHERE SOURCE_CURRENCY_CODE = {1} AND DESTINATION_CURRENCY_CODE = {0}", " ~SourceCurrency~", "~DestinationCurrency~", sInverseExchangeRate, sLastUpdated, sLastUpdatedDttm, m_sUserName);
                               
                            }
                            sSQLHist = string.Format("INSERT INTO CURRENCY_RATE_HIST(ROW_ID,CR_SOURCE_CURRENCY_CODE,CR_DESTINATION_CURRENCY_CODE,CR_EXCHANGE_RATE,CR_CURR_ROW_ID,CR_EXCHANGE_RATE_DATE,CR_EFFECTIVE_DATE,CR_DTTM_RCD_ADDED,CR_ADDED_BY_USER,CR_UPDATED_BY_USER,DTTM_RCD_ADDED,ADDED_BY_USER) SELECT {0},{1},{2},'{3}',CURR_ROW_ID,EXCHANGE_RATE_DATE,'{4}','{5}','{6}','{6}','{5}','{6}' FROM CURRENCY_RATE where CURR_ROW_ID={7}", iNextUIDHist, "~SourceCurrency~", "~DestinationCurrency~", sExchangeRate, sLastUpdated, sLastUpdatedDttm, m_sUserName, sRowId);

                        }
                        else
                        {
                            sSQL = string.Format("UPDATE CURRENCY_RATE SET SOURCE_CURRENCY_CODE = {0} , DESTINATION_CURRENCY_CODE = {1} , EXCHANGE_RATE = {2}, EFFECTIVE_DATE = {3}, DTTM_RCD_ADDED = {4}, EXCHANGE_RATE_DATE={5}, UPDATED_BY_USER='{6}' WHERE CURR_ROW_ID = {7}", "~SourceCurrency~", "~DestinationCurrency~", sExchangeRate, sLastUpdated, sLastUpdatedDttm, sExchangeRateDate, m_sUserName, sRowId);
                            if (!string.IsNullOrEmpty(sInverseRowId))
                            {
                                sISQL = string.Format("UPDATE CURRENCY_RATE SET DESTINATION_CURRENCY_CODE = {0} , SOURCE_CURRENCY_CODE = {1} , EXCHANGE_RATE = {2}, EFFECTIVE_DATE = {3}, DTTM_RCD_ADDED = {4}, EXCHANGE_RATE_DATE={5}, UPDATED_BY_USER='{6}' WHERE CURR_ROW_ID = {7}", "~SourceCurrency~", "~DestinationCurrency~", sInverseExchangeRate, sLastUpdated, sLastUpdatedDttm, sExchangeRateDate, m_sUserName, sInverseRowId);
                                
                            }
                            
                            sSQLHist = string.Format("INSERT INTO CURRENCY_RATE_HIST(ROW_ID,CR_SOURCE_CURRENCY_CODE,CR_DESTINATION_CURRENCY_CODE,CR_EXCHANGE_RATE,CR_CURR_ROW_ID,CR_EXCHANGE_RATE_DATE,CR_EFFECTIVE_DATE,CR_DTTM_RCD_ADDED,CR_ADDED_BY_USER,CR_UPDATED_BY_USER,DTTM_RCD_ADDED,ADDED_BY_USER) SELECT {0},{1},{2},'{3}',CURR_ROW_ID,'{4}','{5}','{6}','{7}','{7}','{6}','{7}' FROM CURRENCY_RATE where CURR_ROW_ID={8}", iNextUIDHist, "~SourceCurrency~", "~DestinationCurrency~", sExchangeRate, sExchangeRateDate, sLastUpdated, sLastUpdatedDttm, m_sUserName, sRowId);//pkandhari 
                        }
                       
                        DbFactory.ExecuteNonQuery(m_sConnectString,sSQLHist, strDictParams);//nkalra5 RMA-49377
                    }
                    else
                    {
            iNextUID = Claims.Common.Utilities.GetNextUID(m_sConnectString, "CURRENCY_RATE", m_iClientId);
          sbSql = sbSql.Append("INSERT INTO CURRENCY_RATE");
                        
                        sbSql = sbSql.Append("(CURR_ROW_ID,SOURCE_CURRENCY_CODE,DESTINATION_CURRENCY_CODE, EXCHANGE_RATE,EXCHANGE_RATE_DATE, EFFECTIVE_DATE, DTTM_RCD_ADDED , ADDED_BY_USER, UPDATED_BY_USER)");
                        
          sbSql = sbSql.Append(" VALUES(");
          sbSql = sbSql.Append(iNextUID.ToString());
          sbSql = sbSql.Append(",");
          sbSql = sbSql.Append(sSourceCurrencyId);
          sbSql = sbSql.Append(",");
          sbSql = sbSql.Append(sDestinationCurrencyId);
          sbSql = sbSql.Append(",");
          sbSql = sbSql.Append(sExchangeRate);
                        
                        sbSql = sbSql.Append(",");
                        sbSql = sbSql.Append(sExchangeRateDate == "" ? "NULL" : sExchangeRateDate);
                        
                        sbSql = sbSql.Append(",");
          sbSql = sbSql.Append("'" + Conversion.GetDate(DateTime.Now.ToString("yyyyMMdd")) + "'");
          sbSql = sbSql.Append(",");
          sbSql = sbSql.Append("'" + Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss")) + "'");
          sbSql = sbSql.Append(",");
          sbSql = sbSql.Append("'" + m_sUserName + "'");
                        
                        sbSql = sbSql.Append(",");
                        sbSql = sbSql.Append("'" + m_sUserName + "'");
                        
          sbSql = sbSql.Append(")");
          sSQL = sbSql.ToString();
		  
		     
                  iNextUIDHist = Claims.Common.Utilities.GetNextUID(m_sConnectString, "CURRENCY_RATE_HIST", m_iClientId);
                  sbSqlHist = sbSqlHist.Append("INSERT INTO CURRENCY_RATE_HIST");
                  sbSqlHist = sbSqlHist.Append("(ROW_ID,CR_CURR_ROW_ID,CR_SOURCE_CURRENCY_CODE,CR_DESTINATION_CURRENCY_CODE, CR_EXCHANGE_RATE,CR_EXCHANGE_RATE_DATE, CR_EFFECTIVE_DATE, CR_DTTM_RCD_ADDED , CR_ADDED_BY_USER, CR_UPDATED_BY_USER,DTTM_RCD_ADDED,ADDED_BY_USER)");
                  sbSqlHist = sbSqlHist.Append(" VALUES(");
                  sbSqlHist = sbSqlHist.Append(iNextUIDHist.ToString());
                  sbSqlHist = sbSqlHist.Append(",");
                  sbSqlHist = sbSqlHist.Append(iNextUID.ToString());
                  sbSqlHist = sbSqlHist.Append(",");
                  sbSqlHist = sbSqlHist.Append(sSourceCurrencyId);
                  sbSqlHist = sbSqlHist.Append(",");
                  sbSqlHist = sbSqlHist.Append(sDestinationCurrencyId);
                  sbSqlHist = sbSqlHist.Append(",");
                  sbSqlHist = sbSqlHist.Append(sExchangeRate);
                  sbSqlHist = sbSqlHist.Append(",");
                  sbSqlHist = sbSqlHist.Append(sExchangeRateDate == "" ? "NULL" : sExchangeRateDate);
                  sbSqlHist = sbSqlHist.Append(",");
                  sbSqlHist = sbSqlHist.Append("'" + Conversion.GetDate(DateTime.Now.ToString("yyyyMMdd")) + "'");
                  sbSqlHist = sbSqlHist.Append(",");
                  sbSqlHist = sbSqlHist.Append("'" + Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss")) + "'");
                  sbSqlHist = sbSqlHist.Append(",");
                  sbSqlHist = sbSqlHist.Append("'" + m_sUserName + "'");
                  sbSqlHist = sbSqlHist.Append(",");
                  sbSqlHist = sbSqlHist.Append("'" + m_sUserName + "'");
                  sbSqlHist = sbSqlHist.Append(",");
                  sbSqlHist = sbSqlHist.Append("'" + Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss")) + "'");
                  sbSqlHist = sbSqlHist.Append(",");
                  sbSqlHist = sbSqlHist.Append("'" + m_sUserName + "'");
                  sbSqlHist = sbSqlHist.Append(")");
                  sSQLHist = sbSqlHist.ToString();
                  objConn.ExecuteNonQuery(sSQLHist);
                  
		  
        }

        DbFactory.ExecuteNonQuery(m_sConnectString, sSQL, strDictParams);
        if (string.IsNullOrEmpty(sInverseRowId) && sSourceCurrencyId != sDestinationCurrencyId)
        {
            iNextUID = Claims.Common.Utilities.GetNextUID(m_sConnectString, "CURRENCY_RATE", m_iClientId);
            sISql = sISql.Append("INSERT INTO CURRENCY_RATE");
            sISql = sISql.Append("(CURR_ROW_ID,SOURCE_CURRENCY_CODE,DESTINATION_CURRENCY_CODE, EXCHANGE_RATE,EXCHANGE_RATE_DATE, EFFECTIVE_DATE, DTTM_RCD_ADDED , ADDED_BY_USER, UPDATED_BY_USER)");
            sISql = sISql.Append(" VALUES(");
            sISql = sISql.Append(iNextUID.ToString());
            sISql = sISql.Append(",");
            sISql = sISql.Append(sDestinationCurrencyId);
            sISql = sISql.Append(",");
            sISql = sISql.Append(sSourceCurrencyId);
            sISql = sISql.Append(",");
            sISql = sISql.Append(sInverseExchangeRate);
            sISql = sISql.Append(",");
            sISql = sISql.Append(sExchangeRateDate == "" ? "NULL" : sExchangeRateDate);
            sISql = sISql.Append(",");
            sISql = sISql.Append("'" + Conversion.GetDate(DateTime.Now.ToString("yyyyMMdd")) + "'");
            sISql = sISql.Append(",");
            sISql = sISql.Append("'" + Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss")) + "'");
            sISql = sISql.Append(",");
            sISql = sISql.Append("'" + m_sUserName + "'");
            sISql = sISql.Append(",");
            sISql = sISql.Append("'" + m_sUserName + "'");
            sISql = sISql.Append(")");
            sISQL = sISql.ToString();

            sSQLHist = string.Empty;
            sbSqlHist = null;
            sbSqlHist=  new StringBuilder();
            iNextUIDHist = Claims.Common.Utilities.GetNextUID(m_sConnectString, "CURRENCY_RATE_HIST", m_iClientId);
            sbSqlHist = sbSqlHist.Append("INSERT INTO CURRENCY_RATE_HIST");
            sbSqlHist = sbSqlHist.Append("(ROW_ID,CR_CURR_ROW_ID,CR_SOURCE_CURRENCY_CODE,CR_DESTINATION_CURRENCY_CODE, CR_EXCHANGE_RATE,CR_EXCHANGE_RATE_DATE, CR_EFFECTIVE_DATE, CR_DTTM_RCD_ADDED , CR_ADDED_BY_USER, CR_UPDATED_BY_USER,DTTM_RCD_ADDED,ADDED_BY_USER)");
            sbSqlHist = sbSqlHist.Append(" VALUES(");
            sbSqlHist = sbSqlHist.Append(iNextUIDHist.ToString());
            sbSqlHist = sbSqlHist.Append(",");
            sbSqlHist = sbSqlHist.Append(iNextUID.ToString());
            sbSqlHist = sbSqlHist.Append(",");
            sbSqlHist = sbSqlHist.Append(sDestinationCurrencyId);
            sbSqlHist = sbSqlHist.Append(",");
            sbSqlHist = sbSqlHist.Append(sSourceCurrencyId);
            sbSqlHist = sbSqlHist.Append(",");
            sbSqlHist = sbSqlHist.Append(sInverseExchangeRate);
            sbSqlHist = sbSqlHist.Append(",");
            sbSqlHist = sbSqlHist.Append(sExchangeRateDate == "" ? "NULL" : sExchangeRateDate);
            sbSqlHist = sbSqlHist.Append(",");
            sbSqlHist = sbSqlHist.Append("'" + Conversion.GetDate(DateTime.Now.ToString("yyyyMMdd")) + "'");
            sbSqlHist = sbSqlHist.Append(",");
            sbSqlHist = sbSqlHist.Append("'" + Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss")) + "'");
            sbSqlHist = sbSqlHist.Append(",");
            sbSqlHist = sbSqlHist.Append("'" + m_sUserName + "'");
            sbSqlHist = sbSqlHist.Append(",");
            sbSqlHist = sbSqlHist.Append("'" + m_sUserName + "'");
            sbSqlHist = sbSqlHist.Append(",");
            sbSqlHist = sbSqlHist.Append("'" + Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss")) + "'");
            sbSqlHist = sbSqlHist.Append(",");
            sbSqlHist = sbSqlHist.Append("'" + m_sUserName + "'");
            sbSqlHist = sbSqlHist.Append(")");
            sSQLHist = sbSqlHist.ToString();
            objConn.ExecuteNonQuery(sSQLHist);
        }
        if (!string.IsNullOrEmpty(sISQL))
        {
			DbFactory.ExecuteNonQuery(m_sConnectString, sISQL, strDictParams);
        }

        m_Cache = new CommonFunctions.CacheTable(m_iClientId, configKeys); 
        m_Cache.Remove(String.Format("{0}_{1}_{2}", sSourceCurrencyId, sDestinationCurrencyId, m_sConnectString));
        }
        else
        {
          throw new RMAppException(Globalization.GetString("CurrencyInfo.ValidateXMLData.AlreadyExists",m_iClientId));
        }
        return p_objXmlDocument;
      }
      catch (RMAppException p_objEx)
      {
        throw p_objEx;
      }
      catch (Exception p_objEx)
      {
        throw new RMAppException(Globalization.GetString("MultiCurrency.Save.Error",m_iClientId), p_objEx);//sonali
      }
      finally
      {
        objElm = null;
        if (objConn != null)
        {
          objConn.Dispose();
          objConn = null;
        }
        sbSql = null;
        sISql = null; 
        if (m_Cache != null)
        {
            m_Cache = null;
        }
        strDictParams = null;
      }
    }

	private bool ValidateXMLData(XmlDocument p_objXmlDocument)
		{
      string sRowId = string.Empty;
      string sSourceCurrencyId = string.Empty;
      string sDestinationCurrencyId = string.Empty;
      string sSQL = string.Empty;
      Dictionary<string, string> strDictParams = new Dictionary<string, string>();//nkalra5 RMA-49377
			DbReader objDBReader = null;

			try
			{
				sRowId = ((XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='CurrencyRowId']")).InnerText;
				sSourceCurrencyId = ((XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SourceCurrency']")).GetAttribute("codeid");
				sDestinationCurrencyId = ((XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DestinationCurrency']")).GetAttribute("codeid");

                        if (!(strDictParams.ContainsKey("SourceCurrency") || strDictParams.ContainsKey("DestinationCurrency")))
                        {
                            strDictParams.Add("SourceCurrency", sSourceCurrencyId);
                            strDictParams.Add("DestinationCurrency", sDestinationCurrencyId);
                        }
                        sSQL = "SELECT CURR_ROW_ID FROM CURRENCY_RATE WHERE SOURCE_CURRENCY_CODE ="+ " ~SourceCurrency~ AND DESTINATION_CURRENCY_CODE =" + "~DestinationCurrency~";
				
                        objDBReader = DbFactory.ExecuteReader(m_sConnectString, sSQL, strDictParams);

				while(objDBReader.Read())
				{
          if (objDBReader["CURR_ROW_ID"].ToString() != sRowId)
            return false;
				}
				objDBReader.Close();

				return true;
			}
			finally
			{
				if(objDBReader != null)
					objDBReader.Dispose();
                strDictParams = null; 
			}
		}
    
    /// <summary>
    /// Get the data for the Selected Multi Currency
    /// </summary>
    /// <param name="p_objXmlDocument">Input xml document with data and structure</param>
    /// <returns>xml structure and data</returns>
    public XmlDocument GetSelectedMultiCurrencyInfo(XmlDocument p_objXmlDocument)
    {
      XmlElement objElement = null;
      string sSQL = string.Empty;
      DbReader objRead = null;
      string sStateName = string.Empty;
      string sSourceCurrencyId = string.Empty;
      string sDestinationCurrencyId = string.Empty;
      try
      {

        objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='CurrencyRowId']");
        if (objElement != null)
        {
          if (objElement.InnerText != null)
          {
            if (objElement.InnerText.Trim() != "")
            {
              sSQL = "SELECT CURR_ROW_ID,EXCHANGE_RATE,DESTINATION_CURRENCY_CODE,SOURCE_CURRENCY_CODE,DESTINATIONCURR.SHORT_CODE DESTINATION , SOURCECURR.SHORT_CODE SOURCE FROM CURRENCY_RATE,CODES_TEXT SOURCECURR,CODES_TEXT DESTINATIONCURR where DESTINATIONCURR.CODE_ID = DESTINATION_CURRENCY_CODE and SOURCECURR.CODE_ID =SOURCE_CURRENCY_CODE and CURRENCY_RATE.CURR_ROW_ID= " + objElement.InnerText;
              objRead = DbFactory.GetDbReader(m_sConnectString, sSQL);
              while (objRead.Read())
              {
                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SourceCurrency']");
                sSourceCurrencyId = Conversion.ConvertObjToStr(objRead.GetValue("SOURCE_CURRENCY_CODE"));
                objElement.Attributes["codeid"].Value = sSourceCurrencyId;
                objElement.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("SOURCE"));


                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DestinationCurrency']");
                sDestinationCurrencyId = Conversion.ConvertObjToStr(objRead.GetValue("DESTINATION_CURRENCY_CODE"));
                objElement.Attributes["codeid"].Value = sDestinationCurrencyId;
                objElement.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("DESTINATION"));


                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ExchangeRate']");
                objElement.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("EXCHANGE_RATE"));
                             
              }
              if (!objRead.IsClosed)
              {
                objRead.Close();
              }
            }
          }
        }
        return p_objXmlDocument;
      }
      catch (Exception p_objEx)
      {
        throw new RMAppException(Globalization.GetString("MultiCurrency.GetSelectedMultiCurrencyInfo.Error",m_iClientId), p_objEx);
      }
      finally
      {
        if (objRead != null)
        {
          if (!objRead.IsClosed)
          {
            objRead.Close();
          }
          objRead = null;
        }
      }
    }
    
    /// <summary>
    /// Deletes the MultiCurrency information
    /// </summary>
    /// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
    /// <returns>True/False</returns>
    public XmlDocument Delete(XmlDocument p_objXmlDocument)
    {
      string sRowId = string.Empty;
      XmlElement objElm = null;
      DbConnection objConn = null;
      string sSQL = string.Empty;
            string sLastUpdatedDttm = string.Empty; 
            int iNextUID = 0;
            string sIRowId = string.Empty;
      try
      {
        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='MultiCurrencySetupGrid']");
        if (objElm != null)
          sRowId = objElm.InnerText;

                if (sRowId != "")
                {
                    objConn = DbFactory.GetDbConnection(m_sConnectString);
                    objConn.Open();

                    sLastUpdatedDttm = Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss"));
                    iNextUID = Claims.Common.Utilities.GetNextUID(m_sConnectString, "CURRENCY_RATE_HIST", m_iClientId);
                    sSQL = string.Format("INSERT INTO CURRENCY_RATE_HIST(ROW_ID,CR_CURR_ROW_ID,CR_DESTINATION_CURRENCY_CODE,CR_SOURCE_CURRENCY_CODE,CR_EXCHANGE_RATE,CR_EXCHANGE_RATE_DATE,CR_EFFECTIVE_DATE,CR_DTTM_RCD_ADDED,CR_ADDED_BY_USER,CR_UPDATED_BY_USER,DTTM_RCD_ADDED,ADDED_BY_USER,DELETED_BY_USER) SELECT {0},CURR_ROW_ID,DESTINATION_CURRENCY_CODE,SOURCE_CURRENCY_CODE,EXCHANGE_RATE,EXCHANGE_RATE_DATE,EFFECTIVE_DATE,DTTM_RCD_ADDED,'{2}','{2}',{1},'{2}','{2}' FROM CURRENCY_RATE where CURR_ROW_ID={3}", iNextUID, sLastUpdatedDttm, m_sUserName, sRowId);
                    objConn.ExecuteNonQuery(sSQL);
                    sIRowId = GetExistingInverseRateRowId(sRowId);

                    if (!string.IsNullOrEmpty(sIRowId))
                    {
                        sRowId = sRowId + "," + sIRowId;

                        iNextUID = Claims.Common.Utilities.GetNextUID(m_sConnectString, "CURRENCY_RATE_HIST", m_iClientId);
                        sSQL = string.Format("INSERT INTO CURRENCY_RATE_HIST(ROW_ID,CR_CURR_ROW_ID,CR_DESTINATION_CURRENCY_CODE,CR_SOURCE_CURRENCY_CODE,CR_EXCHANGE_RATE,CR_EXCHANGE_RATE_DATE,CR_EFFECTIVE_DATE,CR_DTTM_RCD_ADDED,CR_ADDED_BY_USER,CR_UPDATED_BY_USER,DTTM_RCD_ADDED,ADDED_BY_USER,DELETED_BY_USER) SELECT {0},CURR_ROW_ID,DESTINATION_CURRENCY_CODE,SOURCE_CURRENCY_CODE,EXCHANGE_RATE,EXCHANGE_RATE_DATE,EFFECTIVE_DATE,DTTM_RCD_ADDED,'{2}','{2}',{1},'{2}','{2}' FROM CURRENCY_RATE where CURR_ROW_ID={3}", iNextUID, sLastUpdatedDttm, m_sUserName, sIRowId);
                        objConn.ExecuteNonQuery(sSQL);
                    }

                    sSQL = "DELETE FROM CURRENCY_RATE WHERE CURR_ROW_ID IN (" + sRowId + ")";

                    objConn.ExecuteNonQuery(sSQL);
                }
               
        return p_objXmlDocument;
      }
      catch (Exception p_objEx)
      {
        throw new RMAppException(Globalization.GetString("MultiCurrency.Delete.Error",m_iClientId), p_objEx);//sonali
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

    public string GetExistingInverseRateRowId(string sRowId)
    {

        string sSQL = string.Empty;
        string sIRowId = string.Empty;
        DbReader objReader = null;
        DbConnection objConn = null;
        Dictionary<string, object> DictParams = new Dictionary<string, object>();
        try
        {

            objConn = DbFactory.GetDbConnection(m_sConnectString);
            objConn.Open();
            sSQL = string.Format("SELECT CURR_ROW_ID FROM CURRENCY_RATE WHERE SOURCE_CURRENCY_CODE =(SELECT DESTINATION_CURRENCY_CODE FROM CURRENCY_RATE WHERE CURR_ROW_ID=~sRowId~) AND DESTINATION_CURRENCY_CODE=(SELECT SOURCE_CURRENCY_CODE FROM CURRENCY_RATE WHERE CURR_ROW_ID=~sRowId~)");
            DictParams.Add("sRowId", sRowId);
            objReader = DbFactory.ExecuteReader(m_sConnectString, sSQL, DictParams);
            while (objReader.Read())
            {
                sIRowId = objReader["CURR_ROW_ID"].ToString();
            }
            return sIRowId;
        }
        catch (Exception p_objEx)
        {
            throw new RMAppException(Globalization.GetString("MultiCurrency.GetExistingInverseRateRowId.Error", m_iClientId), p_objEx);
        }
        finally
        {
            if (objConn != null)
            {
                objConn.Dispose();
                objConn = null;
            }
            if (objReader != null)
            {
                objReader.Dispose();
                objReader = null;
            }
        }
    }

    public string GetExistingInverseRateRowId(string sSourceCurrencyId, string sDestinationCurrenyId)
    {

        string sSQL = string.Empty;
        string sIRowId = string.Empty;
        DbReader objReader = null;
        DbConnection objConn = null;
        Dictionary<string, object> DictParams = new Dictionary<string, object>();
        try
        {

            objConn = DbFactory.GetDbConnection(m_sConnectString);
            objConn.Open();

            sSQL = string.Format("SELECT CURR_ROW_ID FROM CURRENCY_RATE WHERE SOURCE_CURRENCY_CODE =~sDestinationCurrenyId~ AND DESTINATION_CURRENCY_CODE=~sSourceCurrencyId~");
            DictParams.Add("sDestinationCurrenyId", sDestinationCurrenyId);
            DictParams.Add("sSourceCurrencyId", sSourceCurrencyId);
            objReader = DbFactory.ExecuteReader(m_sConnectString, sSQL, DictParams);
            while (objReader.Read())
            {
                sIRowId = objReader["CURR_ROW_ID"].ToString();
            }
            return sIRowId;
        }
        catch (Exception p_objEx)
        {
            throw new RMAppException(Globalization.GetString("MultiCurrency.GetExistingInverseRateRowId.Error", m_iClientId), p_objEx);
        }
        finally
        {
            if (objConn != null)
            {
                objConn.Dispose();
                objConn = null;
            }
            if (objReader != null)
            {
                objReader.Dispose();
                objReader = null;
            }
        }
    }
      
    # endregion Public Functions
  }
}
    