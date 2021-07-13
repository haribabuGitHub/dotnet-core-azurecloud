
using System;
using Microsoft.Extensions.Configuration;
using System.Collections;
using System.Xml;
using System.Text;
using Claims.Common; 
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Purpose :   This class Creates, Edits, Fetches Fiscal information.
	/// </summary>
	public class FiscalCopy
	{
		#region Input/Output Xml
		/*
		 <FiscalCopy>
			<FromLineOfBusiness text="General Claims" value="241">General Claims</FromLineOfBusiness>
			<FromOrganization text="" value="2484">department2</FromOrganization>
			<ToLineOfBusiness text="" value="241">GC General Claims</ToLineOfBusiness>
			<ToOrganization text="Entire Organization" value="0" />
			<FiscalYear>2009</FiscalYear>
			<ToFiscalYear>2010</FiscalYear>
			<OptionsYears>
			<OptOnlyFiscalYear>All Years</OptOnlyFiscalYear>
			<OptOnlyFiscalYear>Only 2009</OptOnlyFiscalYear>
			</OptionsYears>
		</FiscalCopy>
		*/
		#endregion

		#region Private variables
		/// <summary>
		/// Connection string
		/// </summary>
		private readonly int m_iClientId = 0;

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
        /// <summary>
        /// Connection string
        /// </summary>
        public string DSN { get; set; }
        public int LanguageCode { get; set; } = 1033;
		#endregion

		#region Constructor
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="p_sConnectString">Connection string</param>
		public FiscalCopy(string p_sConnectString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			DSN=p_sConnectString;
            m_iClientId = p_iClientId;
			localConfig = configJson;
			connectionStrings = ConnectionStringKeys;
		}
		#endregion

		#region Public Functions
		/// <summary>
		/// Gets the Data to populate screen
		/// </summary>
		/// <param name="p_objDOC"></param>
		/// <returns>Xml Containing data to populate screen</returns>
		public XmlDocument Get(XmlDocument p_objDOC)
		{
			XmlNode objNode;
			XmlDocument objDOM;
			XmlElement objElemParent;
			XmlElement objElemChild;
			LocalCache objCache=null;
			string sOrgId;
			string sLobId="";
			try
			{
				objDOM = new XmlDocument();
				objElemParent = objDOM.CreateElement("FiscalCopy");
				objDOM.AppendChild(objElemParent);
				objElemChild = objDOM.CreateElement("FromLineOfBusiness");
				objNode = p_objDOC.SelectSingleNode("//FromLineOfBusiness");
				if (objNode != null)
				{
					objElemChild.SetAttribute("text", GetNodeAttributetext(objNode));
					objElemChild.SetAttribute("value", GetNodeAttributeValue(objNode));
					sLobId = GetNodeAttributeValue(objNode);
					objElemChild.InnerText = GetCodesValue(sLobId, "sLobId");
				}
				objDOM.FirstChild.AppendChild(objElemChild);
				objElemChild = objDOM.CreateElement("FromOrganization");
				objNode = p_objDOC.SelectSingleNode("//FromOrganization");
				if (objNode != null)
				{
					objElemChild.SetAttribute("text", GetNodeAttributetext(objNode));
					objElemChild.SetAttribute("value", GetNodeAttributeValue(objNode));
					sOrgId = GetNodeAttributeValue(objNode);
					objElemChild.InnerText = GetCodesValue(sLobId, "sOrgId");
				}

				objDOM.FirstChild.AppendChild(objElemChild);
				objElemChild = objDOM.CreateElement("ToLineOfBusiness");
				objNode = p_objDOC.SelectSingleNode("//ToLineOfBusiness");
				if (objNode != null)
				{
					objElemChild.SetAttribute("text", GetNodeAttributetext(objNode));
					objElemChild.SetAttribute("value", GetNodeAttributeValue(objNode));
					sLobId = GetNodeAttributeValue(objNode);

					if (!sLobId.Trim().Equals("0") && !sLobId.Trim().Equals(""))
					{
						objElemChild.InnerText = UTILITY.GetCode(sLobId, DSN, m_iClientId, localConfig, connectionStrings);
					}
					else
					{
						objElemChild.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetString("FiscalYearsList.Get.AllLOB", m_iClientId), this.LanguageCode.ToString(), localConfig);
					}
				}
				objDOM.FirstChild.AppendChild(objElemChild);
				objElemChild = objDOM.CreateElement("ToOrganization");
				objNode = p_objDOC.SelectSingleNode("//ToOrganization");
				if (objNode != null)
				{
					objElemChild.SetAttribute("text", GetNodeAttributetext(objNode));
					objElemChild.SetAttribute("value", GetNodeAttributeValue(objNode));
					sOrgId = GetNodeAttributeValue(objNode);
					if (!sOrgId.Trim().Equals("0") && !sOrgId.Trim().Equals(""))
					{
						objElemChild.InnerText = UTILITY.GetOrg(sOrgId, DSN, m_iClientId, localConfig, connectionStrings);
					}
					else
					{
						objElemChild.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetString("FiscalYearsList.Get.AllORG", m_iClientId), this.LanguageCode.ToString(), localConfig);
					}
				}
				objDOM.FirstChild.AppendChild(objElemChild);
				objDOM= GetFiscalYear(objDOM, p_objDOC);
				return objDOM;
			}
			catch (RMAppException p_objEx)
			{
				RMAppException p_objEx1 = p_objEx;
				throw p_objEx1;
			}
			catch (Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("FiscalCopy.Get.Error", m_iClientId), p_objEx);
			}
			finally
			{
                if (objCache != null)
                    objCache.Dispose();
			}
			

			
		}

		private XmlDocument GetFiscalYear( XmlDocument objDOM , XmlDocument p_objDOC)
		{
			string sFiscalYear=string.Empty;
			int iFiscalYear=0;
			XmlNode objNode;

			XmlElement objElemChild = objDOM.CreateElement("FiscalYear");
			objNode = p_objDOC.SelectSingleNode("//FiscalYear");
			if (objNode != null && objNode.InnerText != null)
			{
				objElemChild.InnerText = objNode.InnerText;
				sFiscalYear = objNode.InnerText;
			}
			objDOM.FirstChild.AppendChild(objElemChild);
			objElemChild = objDOM.CreateElement("ToFiscalYear");
			if (sFiscalYear.Trim() != "")
			{
				iFiscalYear = Conversion.ConvertStrToInteger(sFiscalYear) + 1;
			}
			objElemChild.InnerText = iFiscalYear.ToString();
			objDOM.FirstChild.AppendChild(objElemChild);
			objElemChild = objDOM.CreateElement("OptionsYears");
			objNode = objDOM.CreateElement("OptAllYears");
			objNode.InnerText = "All Years";
			objElemChild.AppendChild(objNode);
			objNode = objDOM.CreateElement("OptOnlyFiscalYear");
			objNode.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetString("FiscalCopy.Get.Only", m_iClientId), this.LanguageCode.ToString(), localConfig) + " " + objNode.InnerText;
			objElemChild.AppendChild(objNode);
			objDOM.FirstChild.AppendChild(objElemChild);

			return objDOM;
		}

		/// <summary>
		/// Save the Fiscal Copy data
		/// </summary>
		/// <param name="p_objDOC">Fiscal Data to be Saved</param>
		/// <param name="p_sError">Error while updating data</param>
		/// <returns>True/False</returns>
		public bool Save(XmlDocument p_objDOC,ref string p_sError)
		{
			StringBuilder sbSQL;
			long lTextFY;
			ArrayList alSQL = new ArrayList();
			string sFiscalYr;
			long lFYDif = 0;
			//Periods
			long lPeriodNo;	
			string sdtPerStart;
			string sdtPerEnd;
			string sLobCode;
			string sOrgId;
			string sFiscalYear;
			string sToFiscalYear;
			string sLobCodeValue;
            string sCountry;
			string sOrgCodeValue;
			long lFiscalYear;
			DbReader objReader=null;
			bool bReturnValue;
			try
			{
				bReturnValue=ValidateOptions(p_objDOC,ref p_sError);
				if (!bReturnValue)
				{
					return bReturnValue;
				}
				sbSQL=new StringBuilder();

				sLobCode = GetNodevalue(p_objDOC, ".//ToLineOfBusiness");				
				sOrgId = GetNodevalue(p_objDOC, ".//ToOrganization");				
				sToFiscalYear =GetNodetext(p_objDOC, ".//ToFiscalYear");
				sFiscalYear = GetNodetext(p_objDOC, ".//FiscalYear"); 
				lFiscalYear = Conversion.ConvertStrToLong(sFiscalYear);
				sLobCodeValue = GetNodevalue(p_objDOC, ".//FromLineOfBusiness");	
				sOrgCodeValue = GetNodevalue(p_objDOC, ".//FromOrganization");
                sCountry = GetNodevalue(p_objDOC, ".//Country");

				//-- Fiscal Year --
				sbSQL = GetFiscalyearQuery(sLobCodeValue,sOrgCodeValue,sToFiscalYear,sCountry,sFiscalYear);
				objReader =DbFactory.GetDbReader(DSN,sbSQL.ToString());
				lTextFY = Conversion.ConvertStrToLong(sToFiscalYear);
				if (!string.IsNullOrEmpty(sToFiscalYear) && ((lTextFY != lFiscalYear) || (lTextFY != 0) || (lFiscalYear != 0)))
				{
					lFYDif = lTextFY - lFiscalYear;
				}

				SaveFiscalCopy(objReader,sToFiscalYear,sLobCode,sOrgId,sCountry);

				sbSQL =new StringBuilder();
				sbSQL = GetSubQuery(sLobCodeValue,sOrgCodeValue,sToFiscalYear,sFiscalYear,sCountry);
                objReader =DbFactory.GetDbReader(DSN,sbSQL.ToString());
					
				while(objReader.Read())
				{
                    lPeriodNo = Conversion.ConvertObjToInt64(objReader.GetValue("PERIOD_NUMBER"), m_iClientId);
					sdtPerStart=Conversion.ConvertObjToStr(objReader.GetValue("PERIOD_START_DATE"));
					sdtPerEnd=Conversion.ConvertObjToStr(objReader.GetValue("PERIOD_END_DATE"));
					if (!string.IsNullOrEmpty(sToFiscalYear))
					{
						sFiscalYr = sToFiscalYear;
						sdtPerStart=Convert.ToString(Conversion.ConvertStrToLong(sdtPerStart.Substring(0,4))+lFYDif)+sdtPerStart.Substring(4);
						sdtPerEnd=Convert.ToString(Conversion.ConvertStrToLong(sdtPerEnd.Substring(0,4))+lFYDif)+sdtPerEnd.Substring(4);
					}
					else
					{
						sFiscalYr =Conversion.ConvertObjToStr(objReader.GetValue("FISCAL_YEAR"));	
					}
					sbSQL=new StringBuilder();
					sbSQL.Append("INSERT INTO FISCAL_YEAR_PERIOD(FISCAL_YEAR, PERIOD_NUMBER, PERIOD_START_DATE,");
					sbSQL.Append(" PERIOD_END_DATE, LINE_OF_BUS_CODE, ORG_EID,COUNTRY_CODE)");
					sbSQL.Append(" VALUES ('"+sFiscalYr+ "', " + lPeriodNo + ",'" + sdtPerStart + "', '");
					sbSQL.Append(sdtPerEnd +"', " +  sLobCode + ", " + sOrgId + ","+ sCountry+")");

					alSQL.Add(sbSQL.ToString());
				}
				if (objReader!=null)
				{
					objReader.Close();
				}
                UTILITY.Save(alSQL, DSN, m_iClientId);
				bReturnValue=true;
				return bReturnValue;
			}
			catch(RMAppException p_objEx)
			{
				RMAppException p_objEx1 = p_objEx;
				throw p_objEx1;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("FiscalCopy.Save.Error", m_iClientId),p_objEx); 
			}
			finally
			{
				if (objReader!=null)
				{
					objReader.Close();
				}
			}
		}
		#endregion

		#region Private Functions
		/// <summary>
		/// Validates the Fiscal Data
		/// </summary>
		/// <param name="p_objDOC">Data to validate</param>
		/// <param name="p_sError">Error while validating data</param>
		/// <returns>True/False</returns>
		private bool ValidateOptions(XmlDocument p_objDOC,ref string p_sError)
		{
			StringBuilder sbSQL;
			string sDateAdd;
			string sDateSubtract;
			string sLobCode;
			string sOrgId;
			string sToLobCode;
			string sToOrgId;
			string sToFiscalYear;
			string sFiscalYear;
			long lToFiscalYear;
			DbReader objReader=null;
			bool bReturnValue=false;
			try
			{
				sDateAdd = Convert.ToString(DateTime.Now.Year + 100);
				sDateSubtract = Convert.ToString(DateTime.Now.Year - 100);
				sbSQL = new StringBuilder();

				sLobCode = GetNodevalue(p_objDOC, ".//FromLineOfBusiness");

				sFiscalYear = GetNodetext(p_objDOC, ".//FiscalYear");

				sOrgId = GetNodevalue(p_objDOC, ".//FromOrganization");

				sToLobCode = GetNodevalue(p_objDOC, ".//ToLineOfBusiness");

				sToOrgId = GetNodevalue(p_objDOC, ".//ToOrganization");

				sToFiscalYear = GetNodetext(p_objDOC, ".//ToFiscalYear");
				lToFiscalYear = Conversion.ConvertStrToLong(sToFiscalYear);

				sToFiscalYear = sToFiscalYear.Trim();
				if (!sToFiscalYear.Trim().Equals("") && ((lToFiscalYear < (DateTime.Now.Year - 100)) ||
						(lToFiscalYear > (DateTime.Now.Year + 100)))
)
				{
					p_sError = Globalization.GetString("FiscalCopy.ValidateOptions.YearError", m_iClientId);
					p_sError = p_sError.Replace("%%1", sDateSubtract);
					p_sError = p_sError.Replace("%%2", sDateAdd);
				}
				if (sToLobCode.Equals(sLobCode) && sToOrgId.Equals(sOrgId))
				{
					if (string.IsNullOrEmpty(sToFiscalYear))
					{
						p_sError = Globalization.GetString("FiscalCopy.ValidateOptions.SameLOBOrgError", m_iClientId);
						return false;
					}
					else if (sFiscalYear.Equals(sToFiscalYear))
					{
						p_sError = Globalization.GetString("FiscalCopy.ValidateOptions.SameYearLOBOrgError", m_iClientId);
						return false;
					}

				}
				sbSQL = GetQuery(sToLobCode, sToOrgId, sToFiscalYear);
				objReader = DbFactory.GetDbReader(DSN, sbSQL.ToString());
				if (objReader.Read())
				{
					p_sError = Globalization.GetString("FiscalCopy.ValidateOptions.ExistsFiscalYearError", m_iClientId);
					return false;
				}
				if (objReader != null)
				{
					objReader.Close();
				}
				sbSQL = new StringBuilder();
				sbSQL= NewQuery(sToLobCode, sToOrgId, sToFiscalYear);
				objReader = DbFactory.GetDbReader(DSN, sbSQL.ToString());
				if (objReader.Read())
				{
					p_sError = Globalization.GetString("FiscalCopy.ValidateOptions.ExistsFiscalYearError", m_iClientId);
					return false;
				}
				if (objReader != null)
				{
					objReader.Close();
				}

				bReturnValue = true;
			}
			catch (RMAppException p_objEx)
			{
				RMAppException p_objEx1 = p_objEx;
				throw p_objEx1;
			}
			catch (Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("FiscalCopy.ValidateOptions.Error", m_iClientId), p_objEx);
			}
			finally
			{
				if (objReader!=null)
				{
					objReader.Close();
				}
			}
			return bReturnValue;
		}
		private StringBuilder NewQuery(string sToLobCode, string sToOrgId, string sToFiscalYear)
		{
			StringBuilder sbSQL = new StringBuilder();
			sbSQL.Append(" SELECT FISCAL_YEAR FROM FISCAL_YEAR_PERIOD");
			if (!sToLobCode.Equals("0") && !string.IsNullOrEmpty(sToLobCode))
			{
				sbSQL.Append(" WHERE LINE_OF_BUS_CODE=" + sToLobCode);
			}
			else
			{
				sbSQL.Append(" WHERE (LINE_OF_BUS_CODE = 0 OR LINE_OF_BUS_CODE IS NULL)");
			}
			if (!sToOrgId.Equals("0") && !string.IsNullOrEmpty(sToOrgId))
			{
				sbSQL.Append(" AND ORG_EID =" + sToOrgId);
			}
			else
			{
				sbSQL.Append(" AND (ORG_EID = 0 OR ORG_EID IS NULL)");
			}
			if (!string.IsNullOrEmpty(sToFiscalYear))
			{
				sbSQL.Append("  AND FISCAL_YEAR = '" + sToFiscalYear + "'");
			}
			return sbSQL;
		}
		private StringBuilder GetQuery(string sToLobCode, string sToOrgId, string sToFiscalYear)
		{
			StringBuilder sbSQL = new StringBuilder();
			sbSQL.Append("SELECT FISCAL_YEAR FROM FISCAL_YEAR");
			if (!sToLobCode.Equals("0") && !string.IsNullOrEmpty(sToLobCode))
			{
				sbSQL.Append(" WHERE LINE_OF_BUS_CODE=" + sToLobCode);
			}
			else
			{
				sbSQL.Append(" WHERE (LINE_OF_BUS_CODE = 0 OR LINE_OF_BUS_CODE IS NULL)");
			}
			if (!sToOrgId.Equals("0") && !string.IsNullOrEmpty(sToOrgId))
			{
				sbSQL.Append(" AND ORG_EID =" + sToOrgId);
			}
			else
			{
				sbSQL.Append(" AND (ORG_EID = 0 OR ORG_EID IS NULL)");
			}
			if (!string.IsNullOrEmpty(sToFiscalYear))
			{
				sbSQL.Append("  AND FISCAL_YEAR = '" + sToFiscalYear + "'");
			}
			return sbSQL;
		}
		private string GetNodevalue(XmlDocument p_objDOC , string key)
		{
			XmlNode objNode = p_objDOC.SelectSingleNode(key);
			string sValue = string.Empty;
			if (objNode != null && objNode.Attributes["value"] != null)
			{
				sValue = objNode.Attributes["value"].Value;
			}
			sValue = sValue.Trim();
			return sValue;
		}
		private string GetNodetext(XmlDocument p_objDOC, string key)
		{
			string sText = string.Empty;
			XmlNode objNode = p_objDOC.SelectSingleNode(key);
			if (objNode != null && objNode.InnerText != null)
			{
				sText = objNode.InnerText;
			}
			return sText.Trim();
		}
		private string GetNodeAttributetext(XmlNode objNode)
		{
			string sText = string.Empty;	
			if (objNode.Attributes["text"] != null)
			{
				sText= objNode.Attributes["text"].Value;
			}
			return sText;
		}
		private string GetNodeAttributeValue(XmlNode objNode)
		{
			string sValue = string.Empty;
			if (objNode.Attributes["value"] != null)
			{
				sValue = objNode.Attributes["value"].Value;
			}
			return sValue;
		}
		private string GetCodesValue(string code , string key)
		{
			LocalCache objCache;
			string InnerText;
			if (!code.Trim().Equals("0") && !code.Trim().Equals(""))
			{
				objCache = new LocalCache(DSN, m_iClientId, localConfig, connectionStrings);
				InnerText = key.Equals("Islob") ? objCache.GetCodeDesc(Conversion.ConvertObjToInt(code, m_iClientId)) : UTILITY.GetOrg(code, DSN, m_iClientId, localConfig, connectionStrings).Split(new char[] { ' ' })[1];
			}
			else
			{
				InnerText = key.Equals("Islob") ? CommonFunctions.FilterBusinessMessage(Globalization.GetString("FiscalCopy.Get.ParentAllLOB", m_iClientId), this.LanguageCode.ToString(), localConfig) : CommonFunctions.FilterBusinessMessage(Globalization.GetString("FiscalCopy.Get.ParentOrg", m_iClientId), this.LanguageCode.ToString(), localConfig);
			}
			
			return InnerText;
			
		}
		private StringBuilder GetFiscalyearQuery(string sLobCodeValue, string sOrgCodeValue, string sToFiscalYear,string sCountry,string sFiscalYear)
		{
			StringBuilder sbSQL = new StringBuilder();

			sbSQL.Append("SELECT FISCAL_YEAR, FY_START_DATE, FY_END_DATE,");
			sbSQL.Append(" QTR1_START_DATE, QTR1_END_DATE, QTR2_START_DATE, QTR2_END_DATE,");
			sbSQL.Append(" QTR3_START_DATE, QTR3_END_DATE, QTR4_START_DATE, QTR4_END_DATE,");
			sbSQL.Append("  NUM_PERIODS, WEEK_END_DAY");
			sbSQL.Append(" FROM FISCAL_YEAR");
			if (!sLobCodeValue.Equals("0") && !string.IsNullOrEmpty(sLobCodeValue))
			{
				sbSQL.Append("  WHERE LINE_OF_BUS_CODE=" + sLobCodeValue);
			}
			else
			{
				sbSQL.Append("  WHERE (LINE_OF_BUS_CODE = 0 OR LINE_OF_BUS_CODE IS NULL)");
			}
			if (!sOrgCodeValue.Equals("0") && !string.IsNullOrEmpty(sOrgCodeValue))
			{
				sbSQL.Append("  AND ORG_EID =" + sOrgCodeValue);
			}
			else
			{
				sbSQL.Append("  AND (ORG_EID = 0 OR ORG_EID IS NULL)");
			}
			sbSQL.Append("  AND COUNTRY_CODE =" + sCountry);
			if (!string.IsNullOrEmpty(sToFiscalYear))
			{
				sbSQL.Append("   AND FISCAL_YEAR = '" + sFiscalYear + "'");
			}
			return sbSQL;
		}
		private void SaveFiscalCopy(DbReader objReader, string sToFiscalYear, string sLobCode,string sOrgId, string sCountry)
		{
			int iCnt = 0;
			StringBuilder sbSQL;
			string sFiscalYr;
			string sdtFYStart;
			string sdtFYEnd;
			ArrayList alSQL= new ArrayList();
			string sdtQ1Start;
			string sdtQ1End;
			string sdtQ2Start;
			string sdtQ2End;
			string sdtQ3Start;
			string sdtQ3End;
			string sdtQ4Start;
			string sdtQ4End ;
			long lPeriods;
			long lWeekDay;
			long lFYDif = 0;
			
			while (objReader.Read())
			{
				iCnt++;
				sdtFYStart = Conversion.ConvertObjToStr(objReader.GetValue("FY_START_DATE"));
				sdtFYEnd = Conversion.ConvertObjToStr(objReader.GetValue("FY_END_DATE"));
				sdtQ1Start = Conversion.ConvertObjToStr(objReader.GetValue("QTR1_START_DATE"));
				sdtQ1End = Conversion.ConvertObjToStr(objReader.GetValue("QTR1_END_DATE"));
				sdtQ2Start = Conversion.ConvertObjToStr(objReader.GetValue("QTR2_START_DATE"));
				sdtQ2End = Conversion.ConvertObjToStr(objReader.GetValue("QTR2_END_DATE"));
				sdtQ3Start = Conversion.ConvertObjToStr(objReader.GetValue("QTR3_START_DATE"));
				sdtQ3End = Conversion.ConvertObjToStr(objReader.GetValue("QTR3_END_DATE"));
				sdtQ4Start = Conversion.ConvertObjToStr(objReader.GetValue("QTR4_START_DATE"));
				sdtQ4End = Conversion.ConvertObjToStr(objReader.GetValue("QTR4_END_DATE"));
				lPeriods = Conversion.ConvertObjToInt64(objReader.GetValue("NUM_PERIODS"), m_iClientId);
				lWeekDay = Conversion.ConvertObjToInt64(objReader.GetValue("WEEK_END_DAY"), m_iClientId);
				if (!string.IsNullOrEmpty(sToFiscalYear))
				{
					sFiscalYr = sToFiscalYear;
					sdtFYStart = Getvalues(sdtFYStart, lFYDif);					
					sdtFYEnd = Getvalues(sdtFYEnd, lFYDif);					
					sdtQ1Start = Getvalues(sdtQ1Start, lFYDif);					
					sdtQ1End = Getvalues(sdtQ1End, lFYDif);					
					sdtQ2Start = Getvalues(sdtQ2Start, lFYDif);					
					sdtQ2End = Getvalues(sdtQ2End, lFYDif);					
					sdtQ3Start = Getvalues(sdtQ3Start, lFYDif);					
					sdtQ3End = Getvalues(sdtQ3End, lFYDif);					
					sdtQ4Start = Getvalues(sdtQ4Start, lFYDif);					
					sdtQ4End = Getvalues(sdtQ4End, lFYDif);
					//rsharma220 MITS 32551 End
				}
				else
				{
					sFiscalYr = Conversion.ConvertObjToStr(objReader.GetValue("FISCAL_YEAR"));
				}
				sbSQL = new StringBuilder();
				sbSQL.Append("INSERT INTO FISCAL_YEAR (FISCAL_YEAR, FY_START_DATE, FY_END_DATE,");
				sbSQL.Append(" QTR1_START_DATE, QTR1_END_DATE, QTR2_START_DATE, QTR2_END_DATE,");
				sbSQL.Append(" QTR3_START_DATE, QTR3_END_DATE, QTR4_START_DATE, QTR4_END_DATE,");
				sbSQL.Append("  NUM_PERIODS, WEEK_END_DAY, LINE_OF_BUS_CODE, ORG_EID,COUNTRY_CODE)");

				sbSQL.Append(" VALUES ('" + sFiscalYr + "', '" + sdtFYStart + "', '" + sdtFYEnd + "', '");
				sbSQL.Append(sdtQ1Start + "', '" + sdtQ1End + "', '" + sdtQ2Start + "', '" + sdtQ2End + "', '");
				sbSQL.Append(sdtQ3Start + "', '" + sdtQ3End + "', '" + sdtQ4Start + "', '" + sdtQ4End + "',");
				sbSQL.Append(lPeriods.ToString() + "," + lWeekDay.ToString() + ", " + sLobCode + ", " + sOrgId + "," + sCountry + " )");


				alSQL.Add(sbSQL.ToString());
			}
			objReader.Dispose();
			if (iCnt < 1)
			{
				UTILITY.Save(alSQL, DSN, m_iClientId);
			}
			
		}
		private string Getvalues(string value , long lFYDif)
		{
			string sValue = string.Empty;
			if (!string.IsNullOrEmpty(value))
			{
				sValue = Convert.ToString(Conversion.ConvertStrToLong(value.Substring(0, 4)) + lFYDif) + value.Substring(4);
			}
			return sValue;
		}
		private StringBuilder GetSubQuery(string sLobCodeValue,string sOrgCodeValue, string sToFiscalYear, string sFiscalYear, string sCountry)
		{
			StringBuilder sbSQL = new StringBuilder();
			sbSQL.Append("SELECT FISCAL_YEAR, PERIOD_NUMBER, PERIOD_START_DATE, PERIOD_END_DATE,");
			sbSQL.Append(" LINE_OF_BUS_CODE, ORG_EID");
			sbSQL.Append(" FROM FISCAL_YEAR_PERIOD");
			if (!sLobCodeValue.Equals("0") && !string.IsNullOrEmpty(sLobCodeValue))
			{
				sbSQL.Append("  WHERE LINE_OF_BUS_CODE=" + sLobCodeValue);
			}
			else
			{
				sbSQL.Append("  WHERE (LINE_OF_BUS_CODE = 0 OR LINE_OF_BUS_CODE IS NULL)");
			}
			if (!sOrgCodeValue.Equals("0") && !string.IsNullOrEmpty(sOrgCodeValue))
			{
				sbSQL.Append("  AND ORG_EID =" + sOrgCodeValue);
			}
			else
			{
				sbSQL.Append("  AND (ORG_EID = 0 OR ORG_EID IS NULL)");
			}
			if (!string.IsNullOrEmpty(sToFiscalYear))
			{
				sbSQL.Append("   AND FISCAL_YEAR = '" + sFiscalYear + "'");
			}
			sbSQL.Append("   AND COUNTRY_CODE = '" + sCountry + "'");

			return sbSQL;
		}
		#endregion

	}
}
