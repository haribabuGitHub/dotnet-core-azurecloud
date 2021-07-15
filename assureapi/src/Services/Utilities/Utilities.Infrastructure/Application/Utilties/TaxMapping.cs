using Claims.Common;
using Conversion = Claims.Common.Conversion;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Settings;
using System;
using Microsoft.Extensions.Configuration;
using System.Collections;
using System.Data;
using System.Text;
using System.Xml;
using Claims.Models;
using Claims.Cache;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   This class Creates, Edits, Fetches tax mapping information.
    /// </summary>
    public class TaxMapping
    {
        #region XML Format
        /*
		<TaxMapping>
			<TaxMapValues>
				<FederalTaxes value="" stateId="" payee="" transTypeid="" payeeid="" transType="" taxPercent="" />
				<StateTax value="" payee="" payeeid="" transTypeid="" transType="" taxPercent="" stateId=""></StateTax>
			</TaxMapValues>
			<Transactions>
				<Transaction value=""></Transaction> 
				<Transaction value=""></Transaction>
			</Transactions>
			<States>
				<State value=""></State>
				<State value=""></State>
			</States>
		</TaxMapping>
		*/
        #endregion
        #region Private variables
        /// <summary>
        /// Connection string
        /// </summary>
        private string m_sDSN;
        private readonly int m_iClientId = 0;
        private readonly int m_iLangCode = 0;

        /// <summary>
        /// IConfiguration Service
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        #endregion

        #region Properties
        /// <summary>
        /// Connection string
        /// </summary>
        public string DSN
        {

            set
            {
                m_sDSN = value;
            }
            get { return m_sDSN; }

        }
        #endregion

        #region Constructor

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_sUserName">Current Login User Name</param>
        /// <param name="p_sConnectString">Connection string</param>        
        public TaxMapping(string p_sConnectString, int p_iClientId, int iLangCode, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_sDSN = p_sConnectString;
            m_iClientId = p_iClientId;
            m_iLangCode = iLangCode;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }

        public TaxMapping(string p_sUserName, string p_sConnectString, string p_sDsnName, string p_sPassword, int p_iClientId, int iLangCode, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_sDSN = p_sConnectString;
            m_iClientId = p_iClientId;
            m_iLangCode = iLangCode;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }

        #endregion

        #region Private Functions
        /// <summary>
        /// Create DOM element for Tax mapping data
        /// </summary>
        /// <returns>Xml containing Tax mapping data</returns>
        private void CreateElementTaxInfo(DbReader objReader, ref XmlElement objElemTemp, ref XmlDocument objDOM, ref XmlElement objElemChild)
        {
            string sFname = string.Empty;
            string sLname = string.Empty;
            string sEname = string.Empty;
            string sStateId = string.Empty;
            string sTaxName = string.Empty;
            string sShortCode = string.Empty;
            string sShortDesc = string.Empty;
            LocalCache objCache = null;

            objCache = new LocalCache(m_sDSN, m_iClientId, configKeys, connectionStrings);

            while (objReader.Read())
            {
                objCache.GetEntityInfo(Conversion.ConvertObjToInt64(objReader.GetValue("TAX_EID"), m_iClientId), ref sFname, ref sLname);
                sEname = sLname;
                if (!sFname.Trim().Equals(""))
                {
                    sEname += ", " + sFname;
                }
                sStateId = Conversion.ConvertObjToStr(objReader.GetValue("STATE_ID"));
                if (sStateId == "-1")
                {
                    sTaxName = Conversion.ConvertObjToStr(objReader.GetValue("TAX_NAME")).Trim().ToUpper();
                    if (sTaxName.Equals("FEDERAL")
                        || sTaxName.Equals("SOCIAL_SECURITY")
                        || sTaxName.Equals("MEDICARE") ||
                        sTaxName.Equals("PAYGWITHHOLD")
                        || sTaxName.Equals("SFSSWITHHOLD")
                        || sTaxName.Equals("TSLWITHHOLD")
                        )
                    {
                        objElemTemp = objDOM.CreateElement("FederalTaxes");
                        objElemTemp.SetAttribute("value", sTaxName);
                        objElemTemp.SetAttribute("stateId", "");
                        objElemTemp.SetAttribute("payee", sEname);
                        objElemTemp.SetAttribute("transTypeid", "");
                        objElemTemp.SetAttribute("payeeid", Conversion.ConvertObjToStr(objReader.GetValue("TAX_EID")));
                        objElemTemp.SetAttribute("transType", Conversion.ConvertObjToStr(objReader.GetValue("TRANS_TYPE_CODE_ID")));
                        objElemTemp.SetAttribute("taxPercent", Conversion.ConvertObjToStr(objReader.GetValue("TAX_PERCENTAGE")));
                        objElemChild.AppendChild(objElemTemp);
                    }
                }
                else
                {
                    objElemTemp = objDOM.CreateElement("StateTax");
                    objElemTemp.SetAttribute("value", "STATE");
                    objElemTemp.SetAttribute("payee", sEname);
                    objElemTemp.SetAttribute("payeeid", Conversion.ConvertObjToStr(objReader.GetValue("TAX_EID")));
                    objElemTemp.SetAttribute("transTypeid", Conversion.ConvertObjToStr(objReader.GetValue("TRANS_TYPE_CODE_ID")));
                    objElemTemp.SetAttribute("transType", objCache.GetCodeDesc(Conversion.ConvertObjToInt(objReader.GetValue("TRANS_TYPE_CODE_ID"), m_iClientId)));
                    objElemTemp.SetAttribute("taxPercent", Conversion.ConvertObjToStr(objReader.GetValue("TAX_PERCENTAGE")));
                    objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("STATE_ID"))
                        + "-" + Conversion.ConvertObjToStr(objReader.GetValue("TAX_EID"))
                        + "-" + Conversion.ConvertObjToStr(objReader.GetValue("TRANS_TYPE_CODE_ID"));
                    objCache.GetStateInfo(Conversion.ConvertStrToInteger(Conversion.ConvertObjToStr(objReader.GetValue("STATE_ID"))), ref sShortCode, ref sShortDesc);
                    objElemTemp.SetAttribute("stateId", sShortDesc);
                    objElemChild.AppendChild(objElemTemp);
                }

            }




        }
        #endregion

        #region Public Functions

        /// <summary>
        /// Retrieves Tax mapping data
        /// </summary>
        /// <returns>Xml containing Tax mapping data</returns>
        public XmlDocument Get(int iCountryCode)
        {
            XmlDocument objDOM = null;
            XmlNode objNode = null;
            XmlElement objElemParent = null;
            XmlElement objElemChild = null;
            XmlElement objElemTemp = null;
            XmlDocument objDocTemp = null;
            StringBuilder objSql = null;
            objSql = new StringBuilder();
            DbReader objReader = null;
            LocalCache objCache = null;
            SysSettings sysSettings = null;
            try
            {
                if (iCountryCode == 0)
                {
                    sysSettings = new SysSettings(m_sDSN, m_iClientId, configKeys, connectionStrings);
                    iCountryCode = sysSettings.DefaultCountry;
                }
                objSql.Append(" SELECT * FROM TAX_MAPPING WHERE COUNTRY_CODE=" + iCountryCode);

                objDOM = new XmlDocument();
                objElemParent = objDOM.CreateElement("TaxMapping");
                objDOM.AppendChild(objElemParent);
                objCache = new LocalCache(m_sDSN, m_iClientId, configKeys, connectionStrings);
                objElemChild = objDOM.CreateElement("CountryList");
                objElemParent.AppendChild(objElemChild);

                objElemTemp = objDOM.CreateElement("Country");
                objElemTemp.SetAttribute("value", "-- Select --");
                objElemTemp.SetAttribute("countryid", "DEFAULT_0");
                if (iCountryCode != objCache.GetCodeId("USA", "COUNTRY") && iCountryCode != objCache.GetCodeId("AUS", "COUNTRY"))
                {
                    objElemTemp.SetAttribute("selected", "true");
                }
                objDOM.FirstChild.FirstChild.AppendChild(objElemTemp);

                objElemTemp = objDOM.CreateElement("Country");
                objElemTemp.SetAttribute("value", "USA" + " " + objCache.GetCodeDesc(objCache.GetCodeId("USA", "COUNTRY"), m_iLangCode));
                objElemTemp.SetAttribute("countryid", "USA_" + objCache.GetCodeId("USA", "COUNTRY"));
                if (iCountryCode == objCache.GetCodeId("USA", "COUNTRY"))
                {
                    objElemTemp.SetAttribute("selected", "true");

                }
                objDOM.FirstChild.FirstChild.AppendChild(objElemTemp);
                objElemTemp = objDOM.CreateElement("Country");
                objElemTemp.SetAttribute("value", "AUS" + " " + objCache.GetCodeDesc(objCache.GetCodeId("AUS", "COUNTRY"), m_iLangCode));
                objElemTemp.SetAttribute("countryid", "AUS_" + objCache.GetCodeId("AUS", "COUNTRY"));
                if (iCountryCode == objCache.GetCodeId("AUS", "COUNTRY"))
                {
                    objElemTemp.SetAttribute("selected", "true");

                }
                objDOM.FirstChild.FirstChild.AppendChild(objElemTemp);

                objElemChild = objDOM.CreateElement("TaxMapValues");
                using (objReader = DbFactory.GetDbReader(m_sDSN, objSql.ToString()))
                {
                    CreateElementTaxInfo(objReader, ref objElemTemp, ref objDOM, ref objElemChild);
                }



                objDOM.FirstChild.AppendChild(objElemChild);
                objDocTemp = GetTransTypes();
                objNode = objDOM.ImportNode(objDocTemp.DocumentElement, true);
                objDOM.FirstChild.AppendChild(objNode);
                objDocTemp = GetStates(objCache.GetShortCode(iCountryCode));
                objNode = objDOM.ImportNode(objDocTemp.DocumentElement, true);
                objDOM.FirstChild.AppendChild(objNode);

                objElemParent = (XmlElement)objDOM.SelectSingleNode("//TaxMapping");
                objElemChild = objDOM.CreateElement("Offsets");
                objElemParent.AppendChild(objElemChild);
                objElemParent = (XmlElement)objDOM.SelectSingleNode("//Offsets");
                string sSQL = "SELECT * FROM OFFSET_MAPPING WHERE COUNTRY_CODE=" + iCountryCode;
                using (objReader = DbFactory.GetDbReader(m_sDSN, sSQL.ToString()))
                {

                    while (objReader.Read())
                    {
                        objElemChild = objDOM.CreateElement("Offset");
                        objElemChild.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TRANS_TYPE_CODE_ID"));
                        objElemChild.SetAttribute("name", Conversion.ConvertObjToStr(objReader.GetValue("OFFSET_NAME")));
                        objElemParent.AppendChild(objElemChild);
                    }

                }


                return objDOM;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TaxMapping.Get.Error", m_iClientId), p_objEx);//sonali
            }
            finally
            {
                objDOM = null;
                objNode = null;
                objElemParent = null;
                objElemChild = null;
                objElemTemp = null;
                objDocTemp = null;
                objSql = null;
                if (objCache != null)
                    objCache.Dispose();
            }

        }


        /// <summary>
        /// Delete State Tax information
        /// </summary>
        /// <param name="p_sXml">Xml containing data</param>
        /// <returns>boolean</returns>
        public bool DeleteStateTaxInfo(XmlDocument p_objDOC)
        {
            string sSql = null;
            ArrayList arrlstSql = null;
            DbConnection objConn = null;
            DbTransaction objTran = null;
            DbCommand objCommand = null;
            XmlNode objNode = null;
            XmlDocument objDOM = null;
            string[] arrValues = null;
            try
            {
                arrlstSql = new ArrayList();
                objDOM = p_objDOC;
                objNode = objDOM.SelectSingleNode("//DeleteMapping");
                if (objNode.InnerText != null)
                {
                    arrValues = objNode.InnerText.Split(" ".ToCharArray());
                }
                arrlstSql = new ArrayList();
                if (arrValues != null)
                {
                    for (int i = 0; i < arrValues.Length; i++)
                    {
                        if (!arrValues[i].Trim().Equals(""))
                        {
                            sSql = "DELETE FROM TAX_MAPPING WHERE TAX_NAME='STATE' AND TAX_EID='" + arrValues[i].Split("-".ToCharArray())[1]
                                + "' AND TRANS_TYPE_CODE_ID='" + arrValues[i].Split("-".ToCharArray())[2] +
                                "' AND STATE_ID='" + arrValues[i].Split("-".ToCharArray())[0] + "'";
                            arrlstSql.Add(sSql);
                        }
                    }
                }
                if (arrlstSql.Count > 0)
                {
                    objConn = DbFactory.GetDbConnection(m_sDSN);
                    objConn.Open();
                    objCommand = objConn.CreateCommand();
                    objTran = objConn.BeginTransaction();
                    objCommand.Transaction = objTran;
                    objCommand.CommandType = CommandType.Text;
                    for (int i = 0; i < arrlstSql.Count; i++)
                    {
                        objCommand.CommandText = arrlstSql[i].ToString();
                        objCommand.ExecuteNonQuery();
                    }
                    objTran.Commit();

                    objCommand = null;

                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TaxMapping.DeleteStateTaxInfo.Error", m_iClientId), p_objEx);//sonali
            }
            finally
            {
                arrlstSql = null;
                if (objConn != null)
                    objConn.Dispose();
                if (objTran != null)
                    objTran.Dispose();
                objCommand = null;
                objNode = null;
                objDOM = null;
                arrValues = null;
            }
            return true;
        }

        /// <summary>
        /// Saves State tax information
        /// </summary>
        /// <param name="p_sXml">Xml containing state tax data to save</param>
        /// <returns>bool</returns>
        public bool SaveStateTaxInfo(XmlDocument p_objDOC)
        {
            string sSql = null;
            ArrayList arrlstSql = null;
            DbConnection objConn = null;
            DbTransaction objTran = null;
            DbCommand objCommand = null;
            XmlNodeList objNodeList = null;
            DbReader objDBReader = null;
            XmlDocument objDOM = null;

            string sPayeeId = string.Empty;
            LocalCache objCache = null;
            int iCountryCode = 0;

            try
            {

                objCache = new LocalCache(m_sDSN, m_iClientId, configKeys, connectionStrings);
                arrlstSql = new ArrayList();
                objDOM = p_objDOC;
                iCountryCode = Conversion.ConvertStrToInteger(objDOM.SelectSingleNode("//TaxMapping/Country").InnerText);
                objNodeList = objDOM.SelectNodes("//TaxMapping/TaxMapValues/StateTax");
                foreach (XmlNode objTmpNode in objNodeList)
                {
                    sSql = "SELECT TAX_NAME FROM TAX_MAPPING WHERE TAX_NAME = 'STATE' AND COUNTRY_CODE=" + iCountryCode + " AND TAX_EID ='" + objTmpNode.Attributes["payeeid"].Value + "' AND TRANS_TYPE_CODE_ID='" +
                        objTmpNode.Attributes["transTypeid"].Value + "'";
                    objDBReader = DbFactory.GetDbReader(m_sDSN, sSql);
                    if (objDBReader.Read())
                    {
                        throw new RMAppException(Globalization.GetString("TaxMapping.SaveStateTaxInfo.AlreadyExists", m_iClientId));
                    }
                    objDBReader.Close();

                    sPayeeId = objTmpNode.Attributes["payeeid"].Value;
                    if (!sPayeeId.Trim().Equals(""))

                    {
                        sSql = " INSERT INTO TAX_MAPPING (TAX_NAME, TAX_EID, TRANS_TYPE_CODE_ID, TAX_PERCENTAGE, STATE_ID,COUNTRY_CODE) VALUES ('"
                            + objTmpNode.Attributes["value"].Value + "','" + objTmpNode.Attributes["payeeid"].Value + "','"
                            + objTmpNode.Attributes["transTypeid"].Value + "','" + objTmpNode.Attributes["taxPercent"].Value + "','" + objTmpNode.Attributes["stateId"].Value + "'," + iCountryCode + ")";
                        arrlstSql.Add(sSql);
                    }
                }
                if (arrlstSql.Count > 0)
                {
                    objConn = DbFactory.GetDbConnection(m_sDSN);
                    objConn.Open();
                    objCommand = objConn.CreateCommand();
                    objTran = objConn.BeginTransaction();
                    objCommand.Transaction = objTran;
                    objCommand.CommandType = CommandType.Text;
                    for (int i = 0; i < arrlstSql.Count; i++)
                    {
                        objCommand.CommandText = arrlstSql[i].ToString();
                        objCommand.ExecuteNonQuery();

                    }
                    objTran.Commit();

                    objCommand = null;

                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TaxMapping.SaveStateTaxInfo.Error", m_iClientId), p_objEx);
            }
            finally
            {
                arrlstSql = null;
                if (objConn != null)
                    objConn.Dispose();
                if (objTran != null)
                    objTran.Dispose();
                objCommand = null;
                objNodeList = null;
                objDOM = null;
                if (objDBReader != null)
                {
                    objDBReader.Close();
                    objDBReader.Dispose();
                }
            }
            return true;
        }

        /// <summary>
        /// Saves Federal tax information
        /// </summary>
        /// <param name="p_sXml">Xml containing state tax data to save</param>
        /// <returns></returns>
        public bool SaveFederalTaxInfo(XmlDocument p_objDOC)
        {
            string sSql = null;
            ArrayList arrlstSql = null;
            XmlNodeList objNodeList = null;
            XmlDocument objDOM = null;

            string sPayeeId = string.Empty;
            LocalCache objCache = null;
            int iCountryCode = 0;

            string spercent = string.Empty;
            ArrayList taxarray = null;
            try
            {

                objCache = new LocalCache(m_sDSN, m_iClientId, configKeys, connectionStrings);
                arrlstSql = new ArrayList();
                objDOM = p_objDOC;
                iCountryCode = Conversion.ConvertStrToInteger(objDOM.SelectSingleNode("//TaxMapping/Country").InnerText);
                sSql = " DELETE FROM TAX_MAPPING WHERE STATE_ID =-1 AND COUNTRY_CODE=" + iCountryCode;
                arrlstSql.Add(sSql);
                taxarray = new ArrayList();
                switch (objCache.GetShortCode(iCountryCode))
                {
                    case "AUS":
                        taxarray.Add("PAYGWITHHOLD");
                        taxarray.Add("SFSSWITHHOLD");
                        taxarray.Add("TSLWITHHOLD");
                        break;
                    default:
                        taxarray.Add("FEDERAL");
                        taxarray.Add("SOCIAL_SECURITY");
                        taxarray.Add("MEDICARE");
                        break;
                }

                objNodeList = objDOM.SelectNodes("//FederalTaxes");
                foreach (XmlNode objTmpNode in objNodeList)
                {
                    if ((objTmpNode.Attributes["value"] != null) && taxarray.Contains(objTmpNode.Attributes["value"].Value))
                    {
                        sPayeeId = objTmpNode.Attributes["payeeid"].Value;
                        if (!sPayeeId.Trim().Equals(""))
                        {
                            spercent = string.Empty;
                            spercent = (objTmpNode.Attributes["taxPercent"] != null) ? objTmpNode.Attributes["taxPercent"].Value : "0";


                            sSql = " INSERT INTO TAX_MAPPING (TAX_NAME, TAX_EID, TRANS_TYPE_CODE_ID, TAX_PERCENTAGE, STATE_ID,COUNTRY_CODE) VALUES ('"
                                + objTmpNode.Attributes["value"].Value + "','" + objTmpNode.Attributes["payeeid"].Value + "','"
                                + objTmpNode.Attributes["transTypeid"].Value + "','" + spercent + "','-1'," + iCountryCode + ")";
                            arrlstSql.Add(sSql);
                        }
                    }
                }
                ConnectionTransaction(arrlstSql);
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TaxMapping.SaveFederalTaxInfo.Error", m_iClientId), p_objEx);//sonali
            }
            finally
            {
                arrlstSql = null;

                objNodeList = null;
                objDOM = null;
            }
            return true;
        }
        private void ConnectionTransaction(ArrayList arrlstSql)
        {
            DbConnection objConn = null;
            DbTransaction objTran = null;
            DbCommand objCommand = null;
            try
            {



                if (arrlstSql.Count > 0)
                {
                    objConn = DbFactory.GetDbConnection(m_sDSN);
                    objConn.Open();
                    objCommand = objConn.CreateCommand();
                    objTran = objConn.BeginTransaction();
                    objCommand.Transaction = objTran;
                    objCommand.CommandType = CommandType.Text;
                    for (int i = 0; i < arrlstSql.Count; i++)
                    {
                        objCommand.CommandText = arrlstSql[i].ToString();
                        objCommand.ExecuteNonQuery();
                    }
                    objTran.Commit();



                }
            }



            finally
            {
                if (objConn != null)
                {
                    objConn.Dispose();
                }
                if (objTran != null)
                {
                    objTran.Dispose();
                }


            }

        }
        /// <summary>
        /// Saves Offsets Mapping
        /// </summary>
        /// <param name="p_sXml">Xml containing state tax data to save</param>
        /// <returns></returns>
        public bool SaveOffsets(XmlDocument p_objDOC)
        {
            string sSql = null;
            ArrayList arrlstSql = null;
            DbConnection objConn = null;
            DbTransaction objTran = null;
            DbCommand objCommand = null;
            XmlNodeList objNodeList = null;
            XmlDocument objDOM = null;
            int iCountrycode = 0;
            try
            {
                arrlstSql = new ArrayList();
                objDOM = p_objDOC;
                iCountrycode = Conversion.ConvertStrToInteger(objDOM.SelectSingleNode("//TaxMapping/Country").InnerText);
                sSql = " DELETE FROM OFFSET_MAPPING WHERE COUNTRY_CODE=" + iCountrycode;
                arrlstSql.Add(sSql);

                objNodeList = objDOM.SelectNodes("//TaxMapping/Offsets/Offset");
                foreach (XmlNode objTmpNode in objNodeList)
                {
                    sSql = " INSERT INTO OFFSET_MAPPING (OFFSET_NAME, TRANS_TYPE_CODE_ID,COUNTRY_CODE) VALUES ('"
                            + objTmpNode.Attributes["name"].Value + "','" + objTmpNode.InnerText + "'," + iCountrycode + " )";
                    arrlstSql.Add(sSql);

                }
                if (arrlstSql.Count > 0)
                {
                    objConn = DbFactory.GetDbConnection(m_sDSN);
                    objConn.Open();
                    objCommand = objConn.CreateCommand();
                    objTran = objConn.BeginTransaction();
                    objCommand.Transaction = objTran;
                    objCommand.CommandType = CommandType.Text;
                    for (int i = 0; i < arrlstSql.Count; i++)
                    {
                        objCommand.CommandText = arrlstSql[i].ToString();
                        objCommand.ExecuteNonQuery();
                    }
                    objTran.Commit();

                    objCommand = null;

                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TaxMapping.SaveFederalTaxInfo.Error", m_iClientId), p_objEx);
            }
            finally
            {
                arrlstSql = null;
                if (objConn != null)
                    objConn.Dispose();
                if (objTran != null)
                    objTran.Dispose();
                objCommand = null;
                objNodeList = null;
                objDOM = null;
            }
            return true;
        }
        #endregion

        #region Private Functions
        private XmlDocument GetStates(string sCountryCode)
        {
            XmlDocument objDOM = null;
            XmlElement objElemParent = null;
            XmlElement objElemTemp = null;
            string sSQL = "";
            DbReader objReader = null;

            try
            {
                objDOM = new XmlDocument();
                objElemParent = objDOM.CreateElement("States");
                objDOM.AppendChild(objElemParent);
                sSQL = "SELECT STATE_ROW_ID,STATE_ID,STATE_NAME FROM STATES WHERE STATE_ROW_ID > 0 AND STATE_ROW_ID NOT IN(SELECT STATE_ID FROM TAX_MAPPING WHERE STATE_ID > 0) AND COUNTRY_ID='" + sCountryCode + "' AND (DELETED_FLAG=0 OR DELETED_FLAG IS NULL) ORDER BY STATE_ID ASC";
                objReader = DbFactory.GetDbReader(m_sDSN, sSQL);
                while (objReader.Read())
                {
                    objElemTemp = objDOM.CreateElement("State");
                    objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue(0)));
                    objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue(1)) + " - " + Conversion.ConvertObjToStr(objReader.GetValue(2));
                    objDOM.FirstChild.AppendChild(objElemTemp);
                }
                if (!objReader.IsClosed)
                {
                    objReader.Close();
                }
                return objDOM;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TaxMapping.GetStates.Error", m_iClientId), p_objEx);
            }
            finally
            {
                objDOM = null;
                objElemParent = null;
                objElemTemp = null;
                if (objReader != null)
                {
                    objReader.Close();
                    objReader.Dispose();
                }

            }

        }

        private XmlDocument GetTransTypes()
        {
            DataSet objDs = null;
            XmlDocument objDOM = null;
            XmlElement objElemParent = null;
            XmlElement objElemTemp = null;
            string sTransType = "";
            LocalCache objCache = null;
            try
            {
                objCache = new LocalCache(m_sDSN, m_iClientId, configKeys, connectionStrings);
                sTransType = Conversion.ConvertObjToStr(objCache.GetTableId("TRANS_TYPES"));
                objCache.Dispose();
                objDs = UTILITY.GetCodeList(sTransType, m_sDSN, m_iClientId, true);

                if (objDs.Tables[0] != null)
                {
                    objDOM = new XmlDocument();
                    objElemParent = objDOM.CreateElement("Transactions");
                    objDOM.AppendChild(objElemParent);
                    foreach (DataRow dr in objDs.Tables[0].Rows)
                    {
                        objElemTemp = objDOM.CreateElement("Transaction");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                        objElemTemp.InnerText = Conversion.ConvertObjToStr(dr["SHORT_CODE"] + " - " + Conversion.ConvertObjToStr(dr["CODE_DESC"]));
                        objDOM.FirstChild.AppendChild(objElemTemp);
                    }

                }
                return objDOM;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TaxMapping.GetTransTypes.Error", m_iClientId), p_objEx);
            }
            finally
            {
                if (objDs != null)
                    objDs.Dispose();
                objDOM = null;
                objElemParent = null;
                objElemTemp = null;
                objCache = null;
            }

        }
        #endregion

    }
}
