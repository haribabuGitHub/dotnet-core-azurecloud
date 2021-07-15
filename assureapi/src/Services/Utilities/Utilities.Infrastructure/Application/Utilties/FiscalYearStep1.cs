
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Security;
using System;
using Microsoft.Extensions.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   This class Creates, Edits, Fetches Fiscal Year information.
    /// </summary>
    public class FiscalYearWizard
	{
		#region Input Xml
		/*
		 <FiscalYearWizard>
			<LineOfBusiness>0</LineOfBusiness>
			<Organization>0</Organization>
			<NoOfPeriods>5</NoOfPeriods>
			<FiscalYear>2006</FiscalYear>
			<FiscalWeekDay>4</FiscalWeekDay>
			<FiscalYearStart>4/22/2006</FiscalYearStart>
			<FiscalYearEnd>6/21/2006</FiscalYearEnd>
			<FiscalQ1Start>4/22/2006</FiscalQ1Start>
			<FiscalQ1End>7/21/2006</FiscalQ1End>
			<FiscalQ2Start>7/22/2006</FiscalQ2Start>
			<FiscalQ2End>10/21/2006</FiscalQ2End>
			<FiscalQ3Start>10/22/2006</FiscalQ3Start>
			<FiscalQ3End>1/21/2007</FiscalQ3End>
			<FiscalQ4Start>1/22/2007</FiscalQ4Start>
			<FiscalQ4End>4/21/2007</FiscalQ4End>
			<FiscalPeriods>
				<Period>
				<StartDate>4/22/2006</StartDate>
				<EndDate>
				</EndDate>
				</Period>
				<Period>
				<StartDate>
				</StartDate>
				<EndDate>
				</EndDate>
				</Period>
				<Period>
				<StartDate>
				</StartDate>
				<EndDate>
				</EndDate>
				</Period>
				<Period>
				<StartDate>
				</StartDate>
				<EndDate>
				</EndDate>
				</Period>
				<Period>
				<StartDate>
				</StartDate>
				<EndDate>6/21/2006</EndDate>
				</Period>
			</FiscalPeriods>
		</FiscalYearWizard>
		*/
		#endregion

		#region private variables
		private string m_sDSN;
        private int iLangCode= 1033;
		private const string sTab="                        ";
        private readonly int m_iClientId = 0;
        readonly UserLogin m_objUserLogin = null;

		/// <summary>
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration localConfig;

		/// <summary>
		/// Connection String List property
		/// </summary>
		private readonly ConnectionStrings connectionStrings;

        #endregion
        
        #region Properties
        public void SetDSN(string value)
        {
            m_sDSN = value;
        }

        public void SetLanguageCode(int value)
        {
            iLangCode = value;
        }
        #endregion

        #region Constructor
        public FiscalYearWizard(string p_sConnectString, int p_iClientId, UserLogin p_objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			m_sDSN=p_sConnectString;
            m_iClientId = p_iClientId;
            m_objUserLogin = p_objUserLogin;
			localConfig = configJson;
			connectionStrings = ConnectionStringKeys;
		}
        #endregion

		#region Private Functions
		private string GetAttributeValue(XmlDocument p_objXmlDocument,string p_sValue,string p_sAttName)
		{
			XmlNode objNode =p_objXmlDocument.SelectSingleNode("//"+p_sValue);
			if (objNode!=null)
			{
				if (objNode.Attributes[p_sAttName]!=null)
				{
					return objNode.Attributes[p_sAttName].Value;
				}
				else
				{
					return "";
				}
			}
			else
			{
				return "";
			}
		}
		private string GetValue(XmlDocument p_objXmlDocument,string p_sValue)
		{
			XmlNode objNode =p_objXmlDocument.SelectSingleNode("//"+p_sValue);
			if (objNode!=null)
			{
				if (objNode.InnerText!=null)
				{
					return objNode.InnerText;
				}
				else
				{
					return "";
				}
			}
			else
			{
				return "";
			}
		}
		#endregion

		#region Public Functions
		/// <summary>
		/// Builds Quaters data
		/// </summary>
		/// <param name="p_objDOC">Xml containg information to build Quaters data</param>
		/// <returns>Xml containg Quaters data</returns>
		public XmlDocument BuildQuaters(XmlDocument p_objDOC)
		{
			XmlNode objNode;
            XmlNode objFiscalYear; 
			XmlDocument objDOM;
			XmlElement objElemParent;
			XmlElement objElemChild;
			string sFYStart="";
            bool bOverlapFlag = false;
            DbReader objReader = null;
            string sSqlAnd = string.Empty;
            StringBuilder strSQL = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();           
			try
			{               
				objDOM =new XmlDocument();
				objElemParent = objDOM.CreateElement("FiscalYearWizard");
				objDOM.AppendChild(objElemParent);
				objElemChild=objDOM.CreateElement("FiscalYearStart");
				objNode=p_objDOC.SelectSingleNode("//FiscalYearStart");

				if (objNode != null && objNode.InnerText != null)
				{
					sFYStart = objNode.InnerText;

					objElemChild.InnerText = sFYStart;
					objDOM.FirstChild.AppendChild(objElemChild);
					objElemChild = objDOM.CreateElement("FiscalYearEnd");
					string sFYEnd = Conversion.GetUIDate(GetDateInDBFormat(sFYStart, m_objUserLogin.objUser.NlsCode.ToString(), 1, 0, -1, m_iClientId), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
					objElemChild.InnerText = sFYEnd;
					string sTempDate = sFYStart;
					objDOM.FirstChild.AppendChild(objElemChild);

					objElemChild = objDOM.CreateElement("FiscalQ1Start");
					objElemChild.InnerText = sTempDate;
					objDOM.FirstChild.AppendChild(objElemChild);

					objElemChild = objDOM.CreateElement("FiscalQ1End");
					sTempDate = Conversion.GetUIDate(GetDateInDBFormat(sTempDate, m_objUserLogin.objUser.NlsCode.ToString(), 0, 3, -1, m_iClientId), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
					objElemChild.InnerText = sTempDate;
					objDOM.FirstChild.AppendChild(objElemChild);

					objElemChild = objDOM.CreateElement("FiscalQ2Start");
					sTempDate = Conversion.GetUIDate(GetDateInDBFormat(sTempDate, m_objUserLogin.objUser.NlsCode.ToString(), 0, 0, 1, m_iClientId), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
					objElemChild.InnerText = sTempDate;
					objDOM.FirstChild.AppendChild(objElemChild);

					objElemChild = objDOM.CreateElement("FiscalQ2End");
					sTempDate = Conversion.GetUIDate(GetDateInDBFormat(sTempDate, m_objUserLogin.objUser.NlsCode.ToString(), 0, 3, -1, m_iClientId), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
					objElemChild.InnerText = sTempDate;
					objDOM.FirstChild.AppendChild(objElemChild);

					objElemChild = objDOM.CreateElement("FiscalQ3Start");
					sTempDate = Conversion.GetUIDate(GetDateInDBFormat(sTempDate, m_objUserLogin.objUser.NlsCode.ToString(), 0, 0, 1, m_iClientId), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
					objElemChild.InnerText = sTempDate;
					objDOM.FirstChild.AppendChild(objElemChild);

					objElemChild = objDOM.CreateElement("FiscalQ3End");

					sTempDate = Conversion.GetUIDate(GetDateInDBFormat(sTempDate, m_objUserLogin.objUser.NlsCode.ToString(), 0, 3, -1, m_iClientId), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
					objElemChild.InnerText = sTempDate;
					objDOM.FirstChild.AppendChild(objElemChild);

					objElemChild = objDOM.CreateElement("FiscalQ4Start");

					sTempDate = Conversion.GetUIDate(GetDateInDBFormat(sTempDate, m_objUserLogin.objUser.NlsCode.ToString(), 0, 0, 1, m_iClientId), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
					objElemChild.InnerText = sTempDate;
					objDOM.FirstChild.AppendChild(objElemChild);

					objElemChild = objDOM.CreateElement("FiscalQ4End");

					sTempDate = Conversion.GetUIDate(GetDateInDBFormat(sTempDate, m_objUserLogin.objUser.NlsCode.ToString(), 0, 3, -1, m_iClientId), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
					objElemChild.InnerText = sTempDate;
					objDOM.FirstChild.AppendChild(objElemChild);
				}


                strSQL.Append(string.Format(" SELECT * FROM FISCAL_YEAR WHERE (( FY_START_DATE  <= {0} AND {1} <= FY_END_DATE )", "~FY_START_DATE~", "~FY_START_DATE1~"));
                dictParams.Add("FY_START_DATE", Conversion.GetDate(Conversion.GetDateInServerFormat(sFYStart, m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings)));
                dictParams.Add("FY_START_DATE1", Conversion.GetDate(Conversion.GetDateInServerFormat(sFYStart, m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings)));
                strSQL.Append(string.Format(" OR ( FY_START_DATE  <= {0} AND {1} <= FY_END_DATE ))", "~OR_FY_START_DATE~", "~OR_FY_START_DATE1~"));
                dictParams.Add("OR_FY_START_DATE", GetDateInDBFormat(sFYStart, m_objUserLogin.objUser.NlsCode.ToString(), 1, 0, -1, m_iClientId));
                dictParams.Add("OR_FY_START_DATE1", GetDateInDBFormat(sFYStart, m_objUserLogin.objUser.NlsCode.ToString(), 1, 0, -1, m_iClientId));

                objNode = p_objDOC.SelectSingleNode("//LineOfBusinessCode");
                string sLob = objNode.InnerText;
                if (!sLob.Equals("0"))
                {
                    
                    strSQL.Append(string.Format(" AND LINE_OF_BUS_CODE = {0}", "~LINE_OF_BUS_CODE~"));
                    dictParams.Add("LINE_OF_BUS_CODE", sLob);
                    
                }
                else
                {
                    sSqlAnd = "  AND (LINE_OF_BUS_CODE = 0 OR LINE_OF_BUS_CODE IS NULL)";
                }
                string sCountryCode = GetValue(p_objDOC, "CountryCode");

                strSQL.Append(" AND COUNTRY_CODE = " + sCountryCode);

                objNode = p_objDOC.SelectSingleNode("//OrganizationCode");
                string sOrgId = objNode.InnerText;
                if (!sOrgId.Equals("0"))
                {
                    
                    strSQL.Append(string.Format("  AND ORG_EID = {0}", "~ORG_EID~"));
                    dictParams.Add("ORG_EID", sOrgId);
                    
                }
                else
                {
                    sSqlAnd = string.Join("  AND (ORG_EID = 0 OR ORG_EID IS NULL)", sSqlAnd);
                }
                objNode = p_objDOC.SelectSingleNode("//Call");               
                if (objNode != null && objNode.InnerText == "0")
                {
                    objFiscalYear = p_objDOC.SelectSingleNode("//FiscalYear");
                    if (objFiscalYear != null)
                    {
                        string sFiscalYear = objFiscalYear.InnerText;
                        strSQL.Append(string.Format(" AND FISCAL_YEAR <> {0}", "~FISCAL_YEAR~"));
                        dictParams.Add("FISCAL_YEAR", sFiscalYear);
                    }
                }
                objReader = DbFactory.ExecuteReader(m_sDSN, strSQL.ToString(), dictParams);
                if(objReader.Read())
                {                   
                        bOverlapFlag = true;
                }

                objNode = p_objDOC.SelectSingleNode("//OverlapFlag");
                if (objNode != null)
                {
                    objElemChild = objDOM.CreateElement("OverlapFlag");
                    objElemChild.InnerText = bOverlapFlag.ToString();
                    objDOM.FirstChild.AppendChild(objElemChild);
                }

				return objDOM;

			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("FiscalYearWizard.BuildQuaters.Error",m_iClientId),p_objEx);
			}
			finally
			{
                if (objReader != null)
                {
                    objReader.Dispose();
                }
			}
		}

		/// <summary>
		/// Gets the Data to populate screen
		/// </summary>
		/// <param name="p_objDOC"></param>
		/// <returns>Xml Containing data to populate screen</returns>
		public XmlDocument Get(XmlDocument p_objDOC)
		{
			XmlDocument objDOM;
			LocalCache objCache=null;
			StringBuilder sbSQL=null;
			string sSQL;
			string sFiscalYear=null;
			string sWeekDay;
			string sOrgId="";
			string sLobId="";
			bool bIsNew=false;
			DbReader objReader=null;           
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
			try
            {
                objDOM = new XmlDocument();
                XmlNode objNode = p_objDOC.SelectSingleNode("//Call");
                if (objNode != null && objNode.InnerText != null && objNode.InnerText.Equals("1"))
                {
                    bIsNew = true;
                }
                XmlElement objElemParent = objDOM.CreateElement("FiscalYearWizard");
                objDOM.AppendChild(objElemParent);
                XmlElement objElemChild = objDOM.CreateElement("LineOfBusiness");
                objNode = p_objDOC.SelectSingleNode("//LineOfBusiness");
                GetLOBDetails(p_objDOC, ref sLobId, objNode, objElemChild);

                objDOM.FirstChild.AppendChild(objElemChild);
                objElemChild = objDOM.CreateElement("Organization");
                objNode = p_objDOC.SelectSingleNode("//Organization");
                if (objNode != null)
                {
                    sOrgId = GetValue(p_objDOC, "Organization");
                    objElemChild.SetAttribute("value", sOrgId);
                    objElemChild.InnerText = (!sOrgId.Trim().Equals("0") && !string.IsNullOrEmpty(sOrgId)) ? UTILITY.GetOrg(sOrgId, m_sDSN, m_iClientId, localConfig, connectionStrings).Split(new char[] { ' ' })[1] : CommonFunctions.FilterBusinessMessage(Globalization.GetString("FiscalYearsList.Get.AllORG", m_iClientId), this.iLangCode.ToString(), localConfig);
                }
                objDOM.FirstChild.AppendChild(objElemChild);
                objElemChild = objDOM.CreateElement("FiscalYear");
                objNode = p_objDOC.SelectSingleNode("//FiscalYear");
                if (objNode != null)
                {
                    sFiscalYear = GetValue(p_objDOC, "FiscalYear");
                    objElemChild.InnerText = sFiscalYear;
                }
                objDOM.FirstChild.AppendChild(objElemChild);
                if (!bIsNew)
                {
                    sbSQL = new StringBuilder();
                    sSQL = BuildQueryDetails(sbSQL, sFiscalYear, sOrgId, sLobId, dictParams);

                    objReader = DbFactory.ExecuteReader(m_sDSN, sSQL, dictParams);

                    BindFiscalYearDetails(objDOM, out sWeekDay, objReader, out objElemChild);
                }
                else
                {
                    ClearFiscalYearData(objDOM, out sWeekDay, out objElemChild);
                }
                SortedList objList = new SortedList
                {
                    { "0", "Sunday" },
                    { "1", "Monday" },
                    { "2", "Tuesday" },
                    { "3", "Wednesday" },
                    { "4", "Thursday" },
                    { "5", "Friday" },
                    { "6", "Saturday" }
                };
                objElemParent = objDOM.CreateElement("option");
                IDictionaryEnumerator objEnum = objList.GetEnumerator();
                while (objEnum.MoveNext())
                {
                    objElemChild = objDOM.CreateElement("option");
                    objElemChild.SetAttribute("value", objEnum.Key.ToString());
                    objElemChild.InnerText = objEnum.Value.ToString();
                    if (sWeekDay.Trim().Equals(objEnum.Key.ToString()))
                    {
                        objElemChild.SetAttribute("selected", "1");
                    }
                    objElemParent.AppendChild(objElemChild);
                }
                objDOM.FirstChild.AppendChild(objElemParent);
                objElemParent = objDOM.CreateElement("FiscalPeriods");
                BindPeriodDetails(objDOM, sbSQL, bIsNew, ref objReader, dictParams, objElemParent, ref objElemChild);
                objDOM.FirstChild.AppendChild(objElemParent);
                return objDOM;
            }
            catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("FiscalYearWizard.Get.Error",m_iClientId),p_objEx);
			}
			finally
			{
				if (objReader!=null)
				{
					objReader.Dispose();
				}
                if (objCache != null)
                {
                    objCache.Dispose();
                }
             }
		}

        private void GetLOBDetails(XmlDocument p_objDOC, ref string sLobId, XmlNode objNode, XmlElement objElemChild)
        {
            LocalCache objCache;

            if (objNode != null)
            {
                sLobId = GetValue(p_objDOC, "LineOfBusiness");
                objElemChild.SetAttribute("value", sLobId);
                if (!sLobId.Trim().Equals("0") && !string.IsNullOrEmpty(sLobId))
                {
                    objCache = new LocalCache(m_sDSN, m_iClientId, localConfig, connectionStrings);
                    objElemChild.InnerText = objCache.GetCodeDesc(Conversion.ConvertObjToInt(sLobId, m_iClientId));
                    objCache.Dispose();
                }
                else
                {
                    objElemChild.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetString("FiscalYearsList.Get.AllLOB", m_iClientId), this.iLangCode.ToString(), localConfig);
                }
            }
        }

        private string BuildQueryDetails(StringBuilder sbSQL, string sFiscalYear, string sOrgId, string sLobId, Dictionary<string, object> dictParams)
        {
            string sSQL;
            if (!sLobId.Equals("0") && !string.IsNullOrEmpty(sLobId))
            {
                sbSQL.Append(string.Format("  WHERE LINE_OF_BUS_CODE = {0}", "~LINE_OF_BUS_CODE~"));
                dictParams.Add("LINE_OF_BUS_CODE", sLobId);
            }
            else
            {
                sbSQL.Append("  WHERE (LINE_OF_BUS_CODE = 0 OR LINE_OF_BUS_CODE IS NULL)");
            }
            if (!sOrgId.Equals("0") && !string.IsNullOrEmpty(sOrgId))
            {

                sbSQL.Append(string.Format(" AND ORG_EID = {0}", "~ORG_EID~"));
                dictParams.Add("ORG_EID", sOrgId);
            }
            else
            {
                sbSQL.Append("  AND (ORG_EID = 0 OR ORG_EID IS NULL)");
            }
            if (!string.IsNullOrEmpty(sFiscalYear))
            {

                sbSQL.Append(string.Format(" AND FISCAL_YEAR = {0}", "~FISCAL_YEAR~"));
                dictParams.Add("FISCAL_YEAR", sFiscalYear);
            }

            sSQL = " SELECT * FROM FISCAL_YEAR " + sbSQL.ToString();
            return sSQL;
        }

        private void BindPeriodDetails(XmlDocument objDOM, StringBuilder sbSQL, bool bIsNew, ref DbReader objReader, Dictionary<string, object> dictParams, XmlElement objElemParent, ref XmlElement objElemChild)
        {
            string sSQL;
            if (!bIsNew)
            {
                sSQL = "SELECT * FROM FISCAL_YEAR_PERIOD " + sbSQL.ToString();

                objReader = DbFactory.ExecuteReader(m_sDSN, sSQL, dictParams);

                while (objReader.Read())
                {
                    string sTempPeriod;
                    string sTempStart;
                    string sTempEnd;
                    objElemChild = objDOM.CreateElement("Period");
                    XmlElement objTemp = objDOM.CreateElement("PeriodNumber");
                    sTempPeriod = Conversion.ConvertObjToStr(objReader.GetValue("PERIOD_NUMBER"));
                    objTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("PERIOD_NUMBER"));
                    objElemChild.AppendChild(objTemp);
                    objTemp = objDOM.CreateElement("StartDate");
                    sTempStart = Conversion.GetUIDate(Conversion.ConvertObjToStr(objReader.GetValue("PERIOD_START_DATE")), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                    objTemp.InnerText = Conversion.GetUIDate(Conversion.ConvertObjToStr(objReader.GetValue("PERIOD_START_DATE")), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                    objElemChild.AppendChild(objTemp);
                    objTemp = objDOM.CreateElement("EndDate");
                    sTempEnd = Conversion.GetUIDate(Conversion.ConvertObjToStr(objReader.GetValue("PERIOD_END_DATE")), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                    objTemp.InnerText = Conversion.GetUIDate(Conversion.ConvertObjToStr(objReader.GetValue("PERIOD_END_DATE")), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                    objElemChild.AppendChild(objTemp);
                    objTemp = objDOM.CreateElement("Summary");
                    objTemp.SetAttribute("value", sTempPeriod + "**" + sTempStart + "**" + sTempEnd);
                    objTemp.InnerText = "Period #" + sTempPeriod + sTab + sTempStart + sTab + sTempEnd;
                    objElemChild.AppendChild(objTemp);
                    objElemParent.AppendChild(objElemChild);
                }
                if (!objReader.IsClosed)
                {
                    objReader.Close();
                }
            }
        }

        private void BindFiscalYearDetails(XmlDocument objDOM, out string sWeekDay, DbReader objReader, out XmlElement objElemChild)
        {
            if (objReader.Read())
            {
                objElemChild = objDOM.CreateElement("FiscalYearStart");

                objElemChild.InnerText = Conversion.GetUIDate(Conversion.ConvertObjToStr(objReader.GetValue("FY_START_DATE")), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                objDOM.FirstChild.AppendChild(objElemChild);
                objElemChild = objDOM.CreateElement("FiscalYearEnd");
                objElemChild.InnerText = Conversion.GetUIDate(Conversion.ConvertObjToStr(objReader.GetValue("FY_END_DATE")), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                objDOM.FirstChild.AppendChild(objElemChild);
                objElemChild = objDOM.CreateElement("FiscalQ1Start");
                objElemChild.InnerText = Conversion.GetUIDate(Conversion.ConvertObjToStr(objReader.GetValue("QTR1_START_DATE")), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                objDOM.FirstChild.AppendChild(objElemChild);
                objElemChild = objDOM.CreateElement("FiscalQ1End");
                objElemChild.InnerText = Conversion.GetUIDate(Conversion.ConvertObjToStr(objReader.GetValue("QTR1_END_DATE")), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                objDOM.FirstChild.AppendChild(objElemChild);
                objElemChild = objDOM.CreateElement("FiscalQ2Start");
                objElemChild.InnerText = Conversion.GetUIDate(Conversion.ConvertObjToStr(objReader.GetValue("QTR2_START_DATE")), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                objDOM.FirstChild.AppendChild(objElemChild);
                objElemChild = objDOM.CreateElement("FiscalQ2End");
                objElemChild.InnerText = Conversion.GetUIDate(Conversion.ConvertObjToStr(objReader.GetValue("QTR2_END_DATE")), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                objDOM.FirstChild.AppendChild(objElemChild);
                objElemChild = objDOM.CreateElement("FiscalQ3Start");
                objElemChild.InnerText = Conversion.GetUIDate(Conversion.ConvertObjToStr(objReader.GetValue("QTR3_START_DATE")), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                objDOM.FirstChild.AppendChild(objElemChild);
                objElemChild = objDOM.CreateElement("FiscalQ3End");
                objElemChild.InnerText = Conversion.GetUIDate(Conversion.ConvertObjToStr(objReader.GetValue("QTR3_END_DATE")), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                objDOM.FirstChild.AppendChild(objElemChild);
                objElemChild = objDOM.CreateElement("FiscalQ4Start");
                objElemChild.InnerText = Conversion.GetUIDate(Conversion.ConvertObjToStr(objReader.GetValue("QTR4_START_DATE")), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                objDOM.FirstChild.AppendChild(objElemChild);
                objElemChild = objDOM.CreateElement("FiscalQ4End");
                objElemChild.InnerText = Conversion.GetUIDate(Conversion.ConvertObjToStr(objReader.GetValue("QTR4_END_DATE")), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                objDOM.FirstChild.AppendChild(objElemChild);
                objElemChild = objDOM.CreateElement("NoOfPeriods");
                objElemChild.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("NUM_PERIODS"));
                objDOM.FirstChild.AppendChild(objElemChild);
                objElemChild = objDOM.CreateElement("FiscalWeekDay");
                objElemChild.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("WEEK_END_DAY"));
                sWeekDay = objElemChild.InnerText;
                objDOM.FirstChild.AppendChild(objElemChild);
            }
            else
            {
                ClearFiscalYearData(objDOM, out sWeekDay, out objElemChild);
            }
            if (!objReader.IsClosed)
            {
                objReader.Close();
            }
        }

        private static void ClearFiscalYearData(XmlDocument objDOM, out string sWeekDay, out XmlElement objElemChild)
        {
            objElemChild = objDOM.CreateElement("FiscalYear");
            objElemChild.InnerText = "";
            objDOM.FirstChild.AppendChild(objElemChild);
            objElemChild = objDOM.CreateElement("FiscalYearStart");
            objElemChild.InnerText = "";
            objDOM.FirstChild.AppendChild(objElemChild);
            objElemChild = objDOM.CreateElement("FiscalYearEnd");
            objElemChild.InnerText = "";
            objDOM.FirstChild.AppendChild(objElemChild);
            objElemChild = objDOM.CreateElement("FiscalQ1Start");
            objElemChild.InnerText = "";
            objDOM.FirstChild.AppendChild(objElemChild);
            objElemChild = objDOM.CreateElement("FiscalQ1End");
            objElemChild.InnerText = "";
            objDOM.FirstChild.AppendChild(objElemChild);
            objElemChild = objDOM.CreateElement("FiscalQ2Start");
            objElemChild.InnerText = "";
            objDOM.FirstChild.AppendChild(objElemChild);
            objElemChild = objDOM.CreateElement("FiscalQ2End");
            objElemChild.InnerText = "";
            objDOM.FirstChild.AppendChild(objElemChild);
            objElemChild = objDOM.CreateElement("FiscalQ3Start");
            objElemChild.InnerText = "";
            objDOM.FirstChild.AppendChild(objElemChild);
            objElemChild = objDOM.CreateElement("FiscalQ3End");
            objElemChild.InnerText = "";
            objDOM.FirstChild.AppendChild(objElemChild);
            objElemChild = objDOM.CreateElement("FiscalQ4Start");
            objElemChild.InnerText = "";
            objDOM.FirstChild.AppendChild(objElemChild);
            objElemChild = objDOM.CreateElement("FiscalQ4End");
            objElemChild.InnerText = "";
            objDOM.FirstChild.AppendChild(objElemChild);
            objElemChild = objDOM.CreateElement("NoOfPeriods");
            objElemChild.InnerText = "0";
            objDOM.FirstChild.AppendChild(objElemChild);
            objElemChild = objDOM.CreateElement("FiscalWeekDay");
            objElemChild.InnerText = "";
            sWeekDay = objElemChild.InnerText;
            objDOM.FirstChild.AppendChild(objElemChild);
        }

        /// <summary>
        /// Builds FiscalPeriods data
        /// </summary>
        /// <param name="p_objDOC">Xml containg information to build FiscalPeriods data</param>
        /// <returns>Xml containg FiscalPeriods data</returns>
        public XmlDocument BuildPeriods(XmlDocument p_objDOC)
		{
			XmlDocument objDOM;
			int iPeriods=0;			
			string sFYStart="";
			string sFYEnd="";
			try
            {
                XmlNode objNode = p_objDOC.SelectSingleNode(".//NoOfPeriods");
                if (objNode != null && objNode.InnerText != null)
                {
                    string sPeriods = objNode.InnerText;
                    if (sPeriods.Trim() != "")
                    {
                        iPeriods = Conversion.ConvertStrToInteger(sPeriods);
                    }
                }
                objNode = p_objDOC.SelectSingleNode(".//FiscalYearStart");
                if (objNode != null && objNode.InnerText != null)
                {
                    sFYStart = objNode.InnerText;
                }
                objNode = p_objDOC.SelectSingleNode(".//FiscalYearEnd");
                if (objNode != null && objNode.InnerText != null)
                {
                    sFYEnd = objNode.InnerText;
                }
                objDOM = new XmlDocument();
                XmlElement objElemParent = objDOM.CreateElement("FiscalYearWizard");
                objDOM.AppendChild(objElemParent);
                XmlElement objElemChild = objDOM.CreateElement("FiscalPeriods");
                objDOM.FirstChild.AppendChild(objElemChild);
                GetPeriodDetails(objDOM, iPeriods, sFYStart, sFYEnd, ref objElemParent);
                objElemChild = objDOM.CreateElement("FiscalYearEnd");
                objElemChild.InnerText = Conversion.GetUIDate(GetDateInDBFormat(sFYStart, m_objUserLogin.objUser.NlsCode.ToString(), 1, 0, -1, m_iClientId), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                objDOM.FirstChild.AppendChild(objElemChild);
                return objDOM;
            }
            catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("FiscalYearWizard.BuildPeriods.Error",m_iClientId),p_objEx);
			}
		}

        private void GetPeriodDetails(XmlDocument objDOM, int iPeriods, string sFYStart, string sFYEnd, ref XmlElement objElemParent)
        {
			string sTmpPrev = "";
			for (int i = 1; i <= iPeriods; i++)
            {
                switch (iPeriods)
                {
                    case 1:
                    case 2:
                    case 3:
                    case 4:
                    case 6:
                    case 12:
                        string sTmpDate = (i == 1) ? sFYStart : Conversion.GetUIDate(GetDateInDBFormat(sTmpPrev, m_objUserLogin.objUser.NlsCode.ToString(), 0, (12 / iPeriods), 0, m_iClientId), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                        sTmpPrev = sTmpDate;
                        objElemParent = objDOM.CreateElement("Period");
                        XmlElement objElemTemp = objDOM.CreateElement("PeriodNumber");
                        objElemTemp.InnerText = i.ToString();
                        objElemParent.AppendChild(objElemTemp);
                        objElemTemp = objDOM.CreateElement("StartDate");
                        objElemTemp.InnerText = sTmpDate;
                        objElemParent.AppendChild(objElemTemp);
                        objElemTemp = objDOM.CreateElement("EndDate");
                        objElemTemp.InnerText = Conversion.GetUIDate(GetDateInDBFormat(sTmpPrev, m_objUserLogin.objUser.NlsCode.ToString(), 0, (12 / iPeriods), -1, m_iClientId), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                        objElemParent.AppendChild(objElemTemp);
                        objElemTemp = objDOM.CreateElement("Summary");
                        objElemTemp.SetAttribute("value", i.ToString() + "**" + sTmpDate + "**" + Conversion.GetUIDate(GetDateInDBFormat(sTmpPrev, m_objUserLogin.objUser.NlsCode.ToString(), 0, (12 / iPeriods), -1, m_iClientId), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings));
                        objElemTemp.InnerText = "Period #" + i.ToString() + sTab + sTmpDate + sTab + Conversion.GetUIDate(GetDateInDBFormat(sTmpPrev, m_objUserLogin.objUser.NlsCode.ToString(), 0, (12 / iPeriods), -1, m_iClientId), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                        objElemParent.AppendChild(objElemTemp);
                        objDOM.FirstChild.FirstChild.AppendChild(objElemParent);
                        break;
                    default:
                        sTmpDate = (i == 1) ? sFYStart : "";
                        string sTmpEnd = (i == iPeriods) ? sFYEnd : "";
                        objElemParent = objDOM.CreateElement("Period");
                        objElemTemp = objDOM.CreateElement("PeriodNumber");
                        objElemTemp.InnerText = i.ToString();
                        objElemParent.AppendChild(objElemTemp);
                        objElemTemp = objDOM.CreateElement("StartDate");
                        objElemTemp.InnerText = sTmpDate;
                        objElemParent.AppendChild(objElemTemp);
                        objElemTemp = objDOM.CreateElement("EndDate");
                        objElemTemp.InnerText = sTmpEnd;
                        objElemParent.AppendChild(objElemTemp);
                        objElemTemp = objDOM.CreateElement("Summary");
                        objElemTemp.SetAttribute("value", i.ToString() + "**" + sTmpDate + "**" + sTmpEnd);
                        objElemTemp.InnerText = "Period #" + i.ToString() + sTab + sTmpDate + sTab + sTmpEnd;
                        objElemParent.AppendChild(objElemTemp);
                        objDOM.FirstChild.FirstChild.AppendChild(objElemParent);
                        break;
                }
            }
        }

        /// <summary>
        /// Save the Fiscal data
        /// </summary>
        /// <param name="p_objDOC">Fiscal Data to be Saved</param>
        /// <param name="p_sError">Error while updating data</param>
        /// <returns>True/False</returns>
        public bool Save(XmlDocument p_objDOC)
		{
			StringBuilder sbSQL; 
			string sdtQ1Start=""; 
			string sdtQ1End=""; 
			string sdtQ2Start=""; 
			string sdtQ2End=""; 
			string sdtQ3Start=""; 
			string sdtQ3End=""; 
			string sdtQ4Start=""; 
			string sdtQ4End=""; 
			DbReader objReader=null;
			XmlNode objNode;
			XmlNodeList objNodeList;
			bool bReturnValue;                       
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            DbCommand objCmd;
            DbConnection objCon = null;
            DbTransaction objTrans = null;            
			try
            {
                sbSQL = new StringBuilder();
                string sLobCode = GetAttributeValue(p_objDOC, "LineOfBusiness", "value");
                string sOrgId = GetAttributeValue(p_objDOC, "Organization", "value");
                string sCountryCode = GetAttributeValue(p_objDOC, "Country", "value");
                string sFiscalYear = GetValue(p_objDOC, "FiscalYear");
                string sPreviousFiscalYear = GetValue(p_objDOC, "PreviousFiscalYear");
                string sdtFYStart = Conversion.GetDate(Conversion.GetDateInServerFormat(GetValue(p_objDOC, "FiscalYearStart"), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings));
                string sdtFYEnd = Conversion.GetDate(Conversion.GetDateInServerFormat(GetValue(p_objDOC, "FiscalYearEnd"), m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings));
                objNode = p_objDOC.SelectSingleNode(".//FiscalQ1Start");
                sdtQ1Start = BindQuarter(sdtQ1Start, objNode);
                objNode = p_objDOC.SelectSingleNode(".//FiscalQ2Start");
                sdtQ2Start = BindQuarter(sdtQ2Start, objNode);
                objNode = p_objDOC.SelectSingleNode(".//FiscalQ3Start");
				sdtQ3Start = BindQuarter(sdtQ3Start, objNode);
				objNode = p_objDOC.SelectSingleNode(".//FiscalQ4Start");
				sdtQ4Start = BindQuarter(sdtQ4Start, objNode);
				objNode = p_objDOC.SelectSingleNode(".//FiscalQ1End");
				sdtQ1End = BindQuarter(sdtQ1End, objNode);
				objNode = p_objDOC.SelectSingleNode(".//FiscalQ2End");
				sdtQ2End = BindQuarter(sdtQ2End, objNode);
				objNode = p_objDOC.SelectSingleNode(".//FiscalQ3End");
				sdtQ3End = BindQuarter(sdtQ3End, objNode);
				objNode = p_objDOC.SelectSingleNode(".//FiscalQ4End");
				sdtQ4End = BindQuarter(sdtQ4End, objNode);
				string sPeriods = GetValue(p_objDOC, "NoOfPeriods");
                string sWeekDay = GetValue(p_objDOC, "FiscalWeekDay");

                objCon = DbFactory.GetDbConnection(m_sDSN);
                objCon.Open();
                objTrans = objCon.BeginTransaction();
                objCmd = objCon.CreateCommand();
                objCmd.Transaction = objTrans;

                sbSQL = new StringBuilder();

                sbSQL.Append(string.Format("DELETE FROM FISCAL_YEAR WHERE FISCAL_YEAR = {0}", "~FISCAL_YEAR~"));
                sbSQL.Append(string.Format(" AND LINE_OF_BUS_CODE = {0}", "~LINE_OF_BUS_CODE~"));
                sbSQL.Append(string.Format(" AND ORG_EID = {0}", "~ORG_EID~"));
                sbSQL.Append(string.Format(" AND COUNTRY_CODE = {0}", "~COUNTRY_CODE~"));
                dictParams.Add("FISCAL_YEAR", !string.IsNullOrEmpty(sPreviousFiscalYear) ? sPreviousFiscalYear : sFiscalYear);
                dictParams.Add("LINE_OF_BUS_CODE", sLobCode);
                dictParams.Add("ORG_EID", sOrgId);
                dictParams.Add("COUNTRY_CODE", sCountryCode);

                objCmd.CommandText = sbSQL.ToString();
                DbFactory.ExecuteNonQuery(objCmd, dictParams);
                objCmd.Parameters.Clear();
                sbSQL = new StringBuilder();
                sbSQL.Append(string.Format("DELETE FROM FISCAL_YEAR_PERIOD WHERE FISCAL_YEAR = {0}", "~FISCAL_YEAR_PERIOD~"));
                sbSQL.Append(string.Format(" AND LINE_OF_BUS_CODE = {0}", "~LINE_OF_BUS_CODE_PERIOD~"));
                sbSQL.Append(string.Format(" AND ORG_EID = {0}", "~ORG_EID_PERIOD~"));
                sbSQL.Append(string.Format(" AND COUNTRY_CODE = {0}", "~COUNTRY_CODE~"));
                dictParams.Clear();
                dictParams.Add("FISCAL_YEAR_PERIOD", !string.IsNullOrEmpty(sPreviousFiscalYear) ? sPreviousFiscalYear : sFiscalYear);
                dictParams.Add("LINE_OF_BUS_CODE_PERIOD", sLobCode);
                dictParams.Add("ORG_EID_PERIOD", sOrgId);
                dictParams.Add("COUNTRY_CODE", sCountryCode);

                objCmd.CommandText = sbSQL.ToString();
                DbFactory.ExecuteNonQuery(objCmd, dictParams);
                objCmd.Parameters.Clear();
                sbSQL = new StringBuilder();
                sbSQL.Append("INSERT INTO FISCAL_YEAR (FISCAL_YEAR, FY_START_DATE, FY_END_DATE,");
                sbSQL.Append(" QTR1_START_DATE, QTR1_END_DATE, QTR2_START_DATE, QTR2_END_DATE,");
                sbSQL.Append(" QTR3_START_DATE, QTR3_END_DATE, QTR4_START_DATE, QTR4_END_DATE,");
                sbSQL.Append("  NUM_PERIODS, WEEK_END_DAY, LINE_OF_BUS_CODE, ORG_EID,COUNTRY_CODE)");
                sbSQL.Append(string.Format(" VALUES ( {0}, {1}, {2},", "~FISCAL_YEAR_INSERT~", "~FY_START_DATE~", "~FY_END_DATE~"));
                sbSQL.Append(string.Format(" {0}, {1}, {2}, {3},", "~QTR1_START_DATE~", "~QTR1_END_DATE~", "~QTR2_START_DATE~", "~QTR2_END_DATE~"));
                sbSQL.Append(string.Format(" {0}, {1}, {2}, {3},", "~QTR3_START_DATE~", "~QTR3_END_DATE~", "~QTR4_START_DATE~", "~QTR4_END_DATE~"));
                sbSQL.Append(string.Format(" {0}, {1}, {2}, {3} ,{4})", "~NUM_PERIODS~", "~WEEK_END_DAY~", "~LINE_OF_BUS_CODE_INSERT~", "~ORG_EID_INSERT~", "~COUNTRY_INSERT~"));
                dictParams.Clear();
                dictParams.Add("FISCAL_YEAR_INSERT", sFiscalYear);
                dictParams.Add("FY_START_DATE", sdtFYStart);
                dictParams.Add("FY_END_DATE", sdtFYEnd);
                dictParams.Add("QTR1_START_DATE", sdtQ1Start);
                dictParams.Add("QTR1_END_DATE", sdtQ1End);
                dictParams.Add("QTR2_START_DATE", sdtQ2Start);
                dictParams.Add("QTR2_END_DATE", sdtQ2End);
                dictParams.Add("QTR3_START_DATE", sdtQ3Start);
                dictParams.Add("QTR3_END_DATE", sdtQ3End);
                dictParams.Add("QTR4_START_DATE", sdtQ4Start);
                dictParams.Add("QTR4_END_DATE", sdtQ4End);
                dictParams.Add("NUM_PERIODS", sPeriods);
                dictParams.Add("WEEK_END_DAY", sWeekDay);
                dictParams.Add("LINE_OF_BUS_CODE_INSERT", sLobCode);
                dictParams.Add("ORG_EID_INSERT", sOrgId);
                dictParams.Add("COUNTRY_INSERT", sCountryCode);

                objCmd.CommandText = sbSQL.ToString();
                DbFactory.ExecuteNonQuery(objCmd, dictParams);
                objCmd.Parameters.Clear();
                objNodeList = p_objDOC.SelectNodes("//FiscalPeriods/Period");
                int iCnt = 1;
                foreach (XmlNode objTempNode in objNodeList)
                {
                    string sdtPerStart = "";
                    string sdtPerEnd = "";
                    sbSQL = new StringBuilder();
                    objNode = objTempNode.SelectSingleNode(".//StartDate");
                    sdtPerStart = BindPeriod(sdtPerStart, objNode);
                    objNode = objTempNode.SelectSingleNode(".//EndDate");
					sdtPerEnd = BindPeriod(sdtPerEnd, objNode);

					sbSQL = new StringBuilder();
                    sbSQL.Append("INSERT INTO FISCAL_YEAR_PERIOD(FISCAL_YEAR, PERIOD_NUMBER, PERIOD_START_DATE,");
                    sbSQL.Append(" PERIOD_END_DATE, LINE_OF_BUS_CODE, ORG_EID,COUNTRY_CODE)");
                    sbSQL.Append(string.Format(" VALUES ( {0}, {1}, {2}, ", "~FISCAL_YEAR_" + iCnt.ToString() + "~", "~PERIOD_NUMBER_" + iCnt.ToString() + "~", "~PERIOD_START_DATE_" + iCnt.ToString() + "~"));
                    sbSQL.Append(string.Format(" {0}, {1}, {2} ,{3}) ", "~PERIOD_END_DATE_" + iCnt.ToString() + "~", "~LINE_OF_BUS_CODE_" + iCnt.ToString() + "~", "~ORG_EID_" + iCnt.ToString() + "~", "~COUNTRY_" + iCnt.ToString() + "~"));
                    dictParams.Clear();
                    dictParams.Add("FISCAL_YEAR_" + iCnt.ToString(), sFiscalYear);
                    dictParams.Add("PERIOD_NUMBER_" + iCnt.ToString(), iCnt.ToString());
                    dictParams.Add("PERIOD_START_DATE_" + iCnt.ToString(), sdtPerStart);
                    dictParams.Add("PERIOD_END_DATE_" + iCnt.ToString(), sdtPerEnd);
                    dictParams.Add("LINE_OF_BUS_CODE_" + iCnt.ToString(), sLobCode);
                    dictParams.Add("ORG_EID_" + iCnt.ToString(), sOrgId);
                    dictParams.Add("COUNTRY_" + iCnt.ToString(), sCountryCode);

                    objCmd.CommandText = sbSQL.ToString();
                    DbFactory.ExecuteNonQuery(objCmd, dictParams);
                    objCmd.Parameters.Clear();
                    iCnt++;
                }

                objCmd.Transaction.Commit();
                bReturnValue = true;
                return bReturnValue;
            }
            catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("FiscalYearWizard.Save.Error",m_iClientId),p_objEx);
			}
			finally
			{
                if (objCon != null)
                {
                    objCon.Dispose();
                }
                if (objTrans != null)
                {
                    objTrans.Dispose();
                }
				if (objReader!=null)
				{
					objReader.Dispose();
				}
			}
		}

        private string BindPeriod(string sdtPer, XmlNode objNode)
        {
            if (objNode != null && objNode.InnerText != null)
            {
				sdtPer = objNode.InnerText;
                if (!sdtPer.Trim().Equals(""))
                {
					sdtPer = Conversion.GetDate(Conversion.GetDateInServerFormat(sdtPer, m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings));
                }
                else
                {
					sdtPer = "null";
                }
            }

            return sdtPer;
        }

        private string BindQuarter(string sdtQStart, XmlNode objNode)
        {
            if (objNode != null)
            {
                if (objNode.InnerText != null)
                {
                    sdtQStart = Conversion.GetDate(Conversion.GetDateInServerFormat(objNode.InnerText, m_objUserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings));
                }
                else
                {
                    sdtQStart = "null";
                }
            }
            return sdtQStart;
        }

        /// <summary>
        /// Get DB Date in yyyyMMdd format from UI Date.
        /// </summary>
        /// <param name="dateString in UI Format"></param>
        /// <param name="langCode"></param>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <param name="days"></param>
        /// <param name="clientId"></param>
        /// <returns></returns>
        private string GetDateInDBFormat(string dateString,string langCode,int year,int month,int days,int clientId)
        {            
            DateTime date;
			string newdate;

			if (string.IsNullOrEmpty(dateString))
            {
                return string.Empty;
            }
            try
            {
                string date1 = Conversion.GetDateInServerFormat(dateString, langCode, clientId, localConfig, connectionStrings);
                date = DateTime.Parse(date1);
                string date2 = date.AddYears(year).AddMonths(month).AddDays(days).ToString(); 
                newdate = Conversion.GetDate(date2);                
            }
            catch(Exception p_objEx)
            {
				throw new RMAppException(Globalization.GetString("FiscalYearWizard.GetDateInDBFormat.Error", m_iClientId), p_objEx);
			}
            return newdate;            
        }
        #endregion

	}
}
