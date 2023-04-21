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
using Claims.Security;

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
        private readonly string m_sDSN;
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

        /// <summary>
        /// Get LocalCache.
        /// </summary>
        private readonly LocalCache objCache;

        #endregion

        #region Properties
        /// <summary>
        /// Connection string
        /// </summary>
        public string DSN
        {
            get; set;
        }
        #endregion

        #region Constructor

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_sUserName">Current Login User Name</param>
        /// <param name="p_sConnectString">Connection string</param>        
        public TaxMapping(UserLogin userLogin)
        {
            m_sDSN = userLogin.objRiskmasterDatabase.ConnectionString;
            m_iClientId = userLogin.ClientId;
            m_iLangCode = userLogin.objUser.NlsCode;
            configKeys = userLogin.Configuration;
            connectionStrings = userLogin.ConnectionStrings;
            objCache = new LocalCache(m_sDSN, m_iClientId, configKeys, connectionStrings);
        }

        #endregion

        #region Private Functions
        /// <summary>
        /// Create DOM element for Tax mapping data
        /// </summary>
        /// <returns>Xml containing Tax mapping data</returns>
        private void CreateElementTaxInfo(ref XmlElement objElemTemp, ref XmlDocument objDOM, ref XmlElement objElemChild, StringBuilder objSql)
        {
            string sFname = string.Empty;
            string sLname = string.Empty;
            StringBuilder sEname;
            string sStateId;
            string sTaxName;
            string sShortCode = string.Empty;
            string sShortDesc = string.Empty;
            DbReader objReader;

            using (objReader = DbFactory.GetDbReader(m_sDSN, objSql.ToString()))
            {

                while (objReader.Read())
                {
                    objCache.GetEntityInfo(Conversion.ConvertObjToInt64(objReader.GetValue("TAX_EID"), m_iClientId), ref sFname, ref sLname);
                    sEname = new StringBuilder(sLname);
                    if (!sFname.Trim().Equals(""))
                    {
                        sEname.Append(sFname);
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
                            objElemTemp.SetAttribute("payee", sEname.ToString());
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
                        objElemTemp.SetAttribute("payee", sEname.ToString());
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

        }
        #endregion

        #region Public Functions

        /// <summary>
        /// Retrieves Tax mapping data
        /// </summary>
        /// <returns>Xml containing Tax mapping data</returns>
        public XmlDocument Get(int iCountryCode)
        {
            XmlDocument objDOM;
            XmlNode objNode;
            XmlElement objElemParent;
            XmlElement objElemChild;
            XmlElement objElemTemp;
            XmlDocument objDocTemp;
            StringBuilder objSql;
            objSql = new StringBuilder();
            DbReader objReader;
            SysSettings sysSettings;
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


                CreateElementTaxInfo(ref objElemTemp, ref objDOM, ref objElemChild, objSql);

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

        }


        /// <summary>
        /// Delete State Tax information
        /// </summary>
        /// <param name="p_sXml">Xml containing data</param>
        /// <returns>boolean</returns>
        public bool DeleteStateTaxInfo(XmlDocument p_objDOC)
        {
            string sSql;
            ArrayList arrlstSql;
            DbCommand objCommand;
            XmlNode objNode;
            XmlDocument objDOM;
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
                    using (DbConnection objConn = DbFactory.GetDbConnection(m_sDSN))
                    {
                        objConn.Open();
                        objCommand = objConn.CreateCommand();
                        using (DbTransaction objTran = objConn.BeginTransaction())
                        {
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
            
            return true;
        }

        /// <summary>
        /// Saves State tax information
        /// </summary>
        /// <param name="p_sXml">Xml containing state tax data to save</param>
        /// <returns>bool</returns>
        public bool SaveStateTaxInfo(XmlDocument p_objDOC)
        {
            string sSql;
            ArrayList arrlstSql;
            DbCommand objCommand;
            XmlNodeList objNodeList;
            XmlDocument objDOM;

            string sPayeeId;
            int iCountryCode;

            try
            {
                arrlstSql = new ArrayList();
                objDOM = p_objDOC;
                iCountryCode = Conversion.ConvertStrToInteger(objDOM.SelectSingleNode("//TaxMapping/Country").InnerText);
                objNodeList = objDOM.SelectNodes("//TaxMapping/TaxMapValues/StateTax");
                foreach (XmlNode objTmpNode in objNodeList)
                {
                    sSql = "SELECT TAX_NAME FROM TAX_MAPPING WHERE TAX_NAME = 'STATE' AND COUNTRY_CODE=" + iCountryCode + " AND TAX_EID ='" + objTmpNode.Attributes["payeeid"].Value + "' AND TRANS_TYPE_CODE_ID='" +
                        objTmpNode.Attributes["transTypeid"].Value + "'";
                    using (DbReader objDBReader = DbFactory.GetDbReader(m_sDSN, sSql))
                    {
                        if (objDBReader.Read())
                        {
                            throw new RMAppException(Globalization.GetString("TaxMapping.SaveStateTaxInfo.AlreadyExists", m_iClientId));
                        }
                    }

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
                    using (DbConnection objConn = DbFactory.GetDbConnection(m_sDSN))
                    {
                        objConn.Open();
                        objCommand = objConn.CreateCommand();
                        using (DbTransaction objTran = objConn.BeginTransaction())
                        {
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

            return true;
        }

        /// <summary>
        /// Saves Federal tax information
        /// </summary>
        /// <param name="p_sXml">Xml containing state tax data to save</param>
        /// <returns></returns>
        public bool SaveFederalTaxInfo(XmlDocument p_objDOC)
        {
            string sSql;
            ArrayList arrlstSql;
            XmlNodeList objNodeList;
            XmlDocument objDOM;

            string sPayeeId;
            int iCountryCode;

            string spercent;
            ArrayList taxarray;
            try
            {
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

            return true;
        }
        private void ConnectionTransaction(ArrayList arrlstSql)
        {
            DbCommand objCommand;
            try
            {
                if (arrlstSql.Count > 0)
                {
                    using (DbConnection objConn = DbFactory.GetDbConnection(m_sDSN))
                    {
                        objConn.Open();
                        objCommand = objConn.CreateCommand();
                        using (DbTransaction objTran = objConn.BeginTransaction())
                        {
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
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(p_objEx.Message);
            }

        }
        /// <summary>
        /// Saves Offsets Mapping
        /// </summary>
        /// <param name="p_sXml">Xml containing state tax data to save</param>
        /// <returns></returns>
        public bool SaveOffsets(XmlDocument p_objDOC)
        {
            string sSql;
            ArrayList arrlstSql;
            DbCommand objCommand;
            XmlNodeList objNodeList;
            XmlDocument objDOM;
            int iCountrycode;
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
                    using (DbConnection objConn = DbFactory.GetDbConnection(m_sDSN))
                    {
                        objConn.Open();
                        objCommand = objConn.CreateCommand();
                        using (DbTransaction objTran = objConn.BeginTransaction())
                        {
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
            
            return true;
        }
        #endregion

        #region Private Functions
        private XmlDocument GetStates(string sCountryCode)
        {
            XmlDocument objDOM;
            XmlElement objElemParent;
            XmlElement objElemTemp;
            string sSQL;

            try
            {
                objDOM = new XmlDocument();
                objElemParent = objDOM.CreateElement("States");
                objDOM.AppendChild(objElemParent);
                sSQL = "SELECT STATE_ROW_ID,STATE_ID,STATE_NAME FROM STATES WHERE STATE_ROW_ID > 0 AND STATE_ROW_ID NOT IN(SELECT STATE_ID FROM TAX_MAPPING WHERE STATE_ID > 0) AND COUNTRY_ID='" + sCountryCode + "' AND (DELETED_FLAG=0 OR DELETED_FLAG IS NULL) ORDER BY STATE_ID ASC";
                using (DbReader objReader = DbFactory.GetDbReader(m_sDSN, sSQL))
                {
                    while (objReader.Read())
                    {
                        objElemTemp = objDOM.CreateElement("State");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue(0)));
                        objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue(1)) + " - " + Conversion.ConvertObjToStr(objReader.GetValue(2));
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
                throw new RMAppException(Globalization.GetString("TaxMapping.GetStates.Error", m_iClientId), p_objEx);
            }
           
        }

        private XmlDocument GetTransTypes()
        {
            XmlDocument objDOM = null;
            XmlElement objElemParent;
            XmlElement objElemTemp;
            string sTransType;
            try
            {
                sTransType = Conversion.ConvertObjToStr(objCache.GetTableId("TRANS_TYPES"));

                using (DataSet objDs = UTILITY.GetCodeList(sTransType, m_sDSN, m_iClientId, true))
                {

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
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TaxMapping.GetTransTypes.Error", m_iClientId), p_objEx);
            }
        }
        #endregion

    }
}