using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Settings;
using System;
using Microsoft.Extensions.Configuration;
using System.Collections;
using System.IO;
using System.Text;
using System.Xml;
using Claims.Models;
using Claims.Cache;
using RMConfigurationSettings = Claims.Common.RMConfigurationSettings;
using Conversion = Claims.Common.Conversion;
using RMConfigurator = Claims.Common.RMConfigurator;
using Claims.Security;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   This class Creates, Edits, Fetches Fiscal Years List information.
    /// </summary>
    public class FiscalYearsList:UtilityFormBase
	{
		#region XML Format
		/*
	<form name=" FiscalYearsList" title="Fiscal Years List" topbuttons="1" supp="">
	<toolbar>
		<button type="new" title="New" />
		<button type="save" title="Save" />
		<button type="delete" title="Delete Record" />
		<button type="recordsummary" title="Record Summary" />
	</toolbar>
	<group name="FiscalYears" title="Fiscal Years List">
		<displaycolumn>
		<control name="RowId" type="id">
		</control>
		<control name="LineOfBusiness" type="code" firstfield="1" codetable="LINE_OF_BUSINESS" title="Line Of Business" maxlength="50">
		</control>
		<control name="AllLOB" type="button" title="All LOB">
		</control>
		</displaycolumn>
		<displaycolumn>
		<control name="Organization" type="code" firstfield="1" codetable="LINE_OF_BUSINESS" title="Organization" maxlength="50">
		</control>
		<control name="AllOrg" type="button" title="All Org">
		</control>
		</displaycolumn>
		<displaycolumn>
		<control name="TableName" type="radiolist">
			<listhead>
			<rowhead colname="FYear">
			</rowhead>
			<rowhead colname="FiscalYear">Fiscal Year</rowhead>
			<rowhead colname="StartDate">Start Date</rowhead>
			<rowhead colname="EndDate">End Date</rowhead>
			<rowhead colname="Periods">Periods</rowhead>
			<rowhead colname="LOB">Line of Business</rowhead>
			<rowhead colname="Organization">Organization</rowhead>
			</listhead>
			<listrow>
			<rowtext type="radio" name="radiolist0" value="2009" title="" />
			<rowtext type="label" name="WCBenefitType" title="2009" />
			<rowtext type="label" name="StartDate" title="4/1/2009" />
			<rowtext type="label" name="EndDate" title="3/31/2010" />
			<rowtext type="label" name="Periods" title="12" />
			<rowtext type="label" name="LOB" title="All Lines" />
			<rowtext type="label" name="Organization" title="Entire Organization" />
			</listrow>
		</control>
		</displaycolumn>
	</group>
	</form>
		*/
		#endregion

		#region Private Variables

        private readonly Hashtable m_MessageSettings = null;
	
		/// <summary>
		/// Connection string
		/// </summary>
		private readonly string m_sDSN;
        private int iLangCode = 1033;
		/// <summary>
		/// Security DSN
		/// </summary>
		public string SSecurityDSN
        {
			get;
			set;
        }

        /// <summary>
        /// ClientID for multi-tenant environment, cloud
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

		#region Protected Variables
		protected System.Collections.Generic.Dictionary<string, string> dictParams = new System.Collections.Generic.Dictionary<string, string>();

        #endregion

        public void SetLanguageCode(int value)
        {
            iLangCode = value;
        }

        #region Constructor

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_sConnString">Connection string</param>
        public FiscalYearsList(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys, UserLogin userLogin)
            : base(p_sConnString, p_iClientId)
		{
			try
			{
				ConnectString = p_sConnString;	
				m_sDSN=ConnectString;
                m_iClientId = p_iClientId;
				localConfig = configJson;
				connectionStrings = ConnectionStringKeys;
				SSecurityDSN = ConnectionStringKeys.RMXSecurity;
                m_MessageSettings = RMConfigurationSettings.GetRMMessages(ConnectString, m_iClientId, configJson, userLogin.objUser.NlsCode, userLogin.AuthToken);
				this.Initialize(); 
			}
            catch(RMAppException)
            {
                throw;
            }
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("FiscalYearsList.Constructor.Error",m_iClientId),p_objEx);
			}
		}
		#endregion

		#region Private Functions

        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        /// <param name="p_sValue"></param>
        /// <returns></returns>
		private string GetValue(XmlDocument p_objXmlDocument,string p_sValue)
		{
			XmlNode objNode = p_objXmlDocument.SelectSingleNode("//control[@name='"+p_sValue+"']");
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

		/// <summary>
		/// Initialize the properties
		/// </summary>
		new private void Initialize()
		{
			try
			{
				base.Initialize();
			}
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("FiscalYearsList.Initialize.Error", m_iClientId), p_objEx);//sonali
			}
		}

		#endregion

		#region Public Functions

		/// <summary>
		/// Deletes fiscal year
		/// </summary>
		/// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
		/// <returns>True/False</returns>
		public bool DeleteFiscalYear(XmlDocument p_objXmlDocument)
		{
            ArrayList arrlstSql;
            bool bReturnValue;
            try
            {
                string sRecord = GetValue(p_objXmlDocument, "RowId");
                string sLOBValue = GetValue(p_objXmlDocument, "LineOfBusiness");
                string sOrgValue = GetValue(p_objXmlDocument, "Organization");
                string sCountryCode = GetValue(p_objXmlDocument, "Country");
                StringBuilder sbSQL = new StringBuilder();
                if (sLOBValue.Trim().Equals(""))
                {
                    sLOBValue = "0";
                }
                if (sOrgValue.Trim().Equals(""))
                {
                    sOrgValue = "0";
                }
                sbSQL.Append(string.Format("DELETE FROM FISCAL_YEAR WHERE FISCAL_YEAR = {0}", "~sRecord~"));
                sbSQL.Append(string.Format(" AND LINE_OF_BUS_CODE = {0}", "~sLOBValue~"));
                sbSQL.Append(string.Format(" AND ORG_EID = {0}", "~sOrgValue~"));
                sbSQL.Append(string.Format(" AND COUNTRY_CODE = {0}", "~sCountryCode~"));

                this.dictParams.Add("sRecord", sRecord);
                this.dictParams.Add("sLOBValue", sLOBValue);
                this.dictParams.Add("sOrgValue", sOrgValue);
                this.dictParams.Add("sCountryCode", sCountryCode);
                arrlstSql = new ArrayList
                {
                    sbSQL.ToString()
                };
                UTILITY.Save(arrlstSql, m_sDSN.ToString(), dictParams, m_iClientId);
                this.dictParams.Clear();
                arrlstSql.Clear();
                sbSQL = new StringBuilder();
                sbSQL.Append(string.Format("DELETE FROM FISCAL_YEAR_PERIOD WHERE FISCAL_YEAR = {0}", "~sRecord1~"));
                sbSQL.Append(string.Format(" AND LINE_OF_BUS_CODE = {0}", "~sLOBValue1~"));
                sbSQL.Append(string.Format(" AND ORG_EID = {0}", "~sOrgValue1~"));
                sbSQL.Append(string.Format(" AND COUNTRY_CODE = {0}", "~sCountryCode1~"));
                this.dictParams.Add("sRecord1", sRecord);
                this.dictParams.Add("sLOBValue1", sLOBValue);
                this.dictParams.Add("sOrgValue1", sOrgValue);
                this.dictParams.Add("sCountryCode1", sCountryCode);

                arrlstSql.Add(sbSQL.ToString());
                UTILITY.Save(arrlstSql, m_sDSN.ToString(), dictParams, m_iClientId);
                bReturnValue = true;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FiscalYearsList.DeleteFiscalYear.Error", m_iClientId), p_objEx);
            }
            return bReturnValue;
		}
		
		/// <summary>
		/// Function Gets data to populate Screen
		/// </summary>
		/// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
		/// <returns>Xml containing the data to be populated on screen</returns>
		public XmlDocument Get(XmlDocument p_objXmlDocument)
		{			
			LocalCache objCache=null;
			try
            {
                XMLDoc = p_objXmlDocument;
                objCache = new LocalCache(base.ConnectString, m_iClientId, localConfig, connectionStrings);
                string sCountryCode = GetValue(p_objXmlDocument, "Country");

                if (string.IsNullOrEmpty(sCountryCode) || sCountryCode == "0")
                {
                    SysSettings objSetting = new SysSettings(base.ConnectString, m_iClientId, localConfig, connectionStrings);
                    sCountryCode = objSetting.DefaultCountry.ToString();
                    if (p_objXmlDocument.SelectSingleNode("//control[@name='Country']") != null)
                    {
                        p_objXmlDocument.SelectSingleNode("//control[@name='Country']").Attributes["desc"].Value = objCache.GetShortCode(objSetting.DefaultCountry) + " " + objCache.GetCodeDesc(objSetting.DefaultCountry);
                        p_objXmlDocument.SelectSingleNode("//control[@name='Country']").InnerText = objSetting.DefaultCountry.ToString();
                    }
                }

                GetFiscalYearDeatil(p_objXmlDocument, out string sLOBValue, out StringBuilder sbSql, out string sOrgValue);

                sbSql.Append(" AND COUNTRY_CODE = " + sCountryCode);
                sbSql.Append("  ORDER BY LINE_OF_BUS_CODE, ORG_EID, FISCAL_YEAR DESC ");

                XmlElement objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='CurrentYear']");
                objElement.InnerText = DateTime.Now.Year.ToString();

                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='FiscalYearList']");


                XmlElement objLstRow = p_objXmlDocument.CreateElement("listhead");

                XmlElement objRowTxt = p_objXmlDocument.CreateElement("rowhead");
                objRowTxt.SetAttribute("colname", "FYear");
                objRowTxt.InnerText = "";
                objLstRow.AppendChild(objRowTxt);

                objRowTxt = p_objXmlDocument.CreateElement("rowhead");
                objRowTxt.SetAttribute("colname", "FiscalYear");
                objRowTxt.InnerText = "Fiscal Year";
                objLstRow.AppendChild(objRowTxt);

                objRowTxt = p_objXmlDocument.CreateElement("rowhead");
                objRowTxt.SetAttribute("colname", "StartDate");
                objRowTxt.InnerText = "Start Date";
                objLstRow.AppendChild(objRowTxt);

                objRowTxt = p_objXmlDocument.CreateElement("rowhead");
                objRowTxt.SetAttribute("colname", "EndDate");
                objRowTxt.InnerText = "End Date";
                objLstRow.AppendChild(objRowTxt);

                objRowTxt = p_objXmlDocument.CreateElement("rowhead");
                objRowTxt.SetAttribute("colname", "Periods");
                objRowTxt.InnerText = "Periods";
                objLstRow.AppendChild(objRowTxt);

                objRowTxt = p_objXmlDocument.CreateElement("rowhead");
                objRowTxt.SetAttribute("colname", "LOB");
                objRowTxt.InnerText = "Line of Business";
                objLstRow.AppendChild(objRowTxt);


                objRowTxt = p_objXmlDocument.CreateElement("rowhead");
                objRowTxt.SetAttribute("colname", "Organization");
                objRowTxt.InnerText = "Organization";
                objLstRow.AppendChild(objRowTxt);
                objRowTxt = p_objXmlDocument.CreateElement("rowhead");
                objRowTxt.SetAttribute("colname", "SGCRate");
                objRowTxt.InnerText = "SGCRate";
                objLstRow.AppendChild(objRowTxt);
                objElement.AppendChild(objLstRow);

				GetLOBAndOrgValue(ref sLOBValue, ref sOrgValue);

                DbReader objRead = DbFactory.ExecuteReader(base.ConnectString, sbSql.ToString(), dictParams);
                dictParams.Clear();
                while (objRead.Read())
                {

                    objLstRow = p_objXmlDocument.CreateElement("listrow");

                    objRowTxt = p_objXmlDocument.CreateElement("rowtext");
                    objRowTxt.SetAttribute("type", "radio");
                    objRowTxt.SetAttribute("name", "radiolist0");
                    objRowTxt.SetAttribute("value", Conversion.ConvertObjToStr(objRead.GetValue("FISCAL_YEAR")));
                    objRowTxt.SetAttribute("title", "");
                    objLstRow.AppendChild(objRowTxt);

                    objRowTxt = p_objXmlDocument.CreateElement("rowtext");
                    objRowTxt.SetAttribute("type", "label");
                    objRowTxt.SetAttribute("name", "FiscalYear");
                    objRowTxt.SetAttribute("title", Conversion.ConvertObjToStr(objRead.GetValue("FISCAL_YEAR")));
                    objLstRow.AppendChild(objRowTxt);

                    objRowTxt = p_objXmlDocument.CreateElement("rowtext");
                    objRowTxt.SetAttribute("type", "label");
                    objRowTxt.SetAttribute("name", "StartDate");
                    objRowTxt.SetAttribute("title", Conversion.GetUIDate(Conversion.ConvertObjToStr(objRead.GetValue("FY_START_DATE")), iLangCode.ToString(), m_iClientId, localConfig, connectionStrings));
                    objLstRow.AppendChild(objRowTxt);

                    objRowTxt = p_objXmlDocument.CreateElement("rowtext");
                    objRowTxt.SetAttribute("type", "label");
                    objRowTxt.SetAttribute("name", "EndDate");
                    objRowTxt.SetAttribute("title", Conversion.GetUIDate(Conversion.ConvertObjToStr(objRead.GetValue("FY_END_DATE")), iLangCode.ToString(), m_iClientId, localConfig, connectionStrings));
                    objLstRow.AppendChild(objRowTxt);

                    objRowTxt = p_objXmlDocument.CreateElement("rowtext");
                    objRowTxt.SetAttribute("type", "label");
                    objRowTxt.SetAttribute("name", "Periods");
                    objRowTxt.SetAttribute("title", Conversion.ConvertObjToStr(objRead.GetValue("NUM_PERIODS")));
                    objLstRow.AppendChild(objRowTxt);

                    objRowTxt = p_objXmlDocument.CreateElement("rowtext");
                    objRowTxt.SetAttribute("type", "label");
                    objRowTxt.SetAttribute("name", "LOB");
                    objRowTxt.SetAttribute("title", sLOBValue);
                    objLstRow.AppendChild(objRowTxt);

                    objRowTxt = p_objXmlDocument.CreateElement("rowtext");
                    objRowTxt.SetAttribute("type", "label");
                    objRowTxt.SetAttribute("name", "Organization");
                    objRowTxt.SetAttribute("title", sOrgValue);
                    objLstRow.AppendChild(objRowTxt);
                    objRowTxt = p_objXmlDocument.CreateElement("rowtext");
                    objRowTxt.SetAttribute("type", "label");
                    objRowTxt.SetAttribute("name", "SGCRate");
                    objRowTxt.SetAttribute("title", Conversion.ConvertObjToStr(objRead.GetValue("SGC_RATE")));
                    objLstRow.AppendChild(objRowTxt);
                    objElement.AppendChild(objLstRow);
                }
                objCache.Dispose();
                if (!objRead.IsClosed)
                {
                    objRead.Close();
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("FiscalYearsList.Get.Error", m_iClientId), p_objEx);				
			}
			finally
			{
				if (objCache!=null)
					objCache.Dispose();
			}
			return XMLDoc;
		}

        private void GetLOBAndOrgValue(ref string sLOBValue, ref string sOrgValue)
        {
			LocalCache objCache;
			string sAbbr = "";
			string sName = "";
			if (sLOBValue != "" && sLOBValue != "0")
            {
                objCache = new LocalCache(m_sDSN, m_iClientId, localConfig, connectionStrings);
                sLOBValue = objCache.GetCodeDesc(Conversion.ConvertObjToInt(sLOBValue, m_iClientId));
                objCache.Dispose();
            }
            else
            {
                sLOBValue = "All Lines";
            }
            if (sOrgValue != "" && sOrgValue != "0")
            {
                objCache = new LocalCache(m_sDSN, m_iClientId, localConfig, connectionStrings);
                objCache.GetOrgInfo(Conversion.ConvertObjToInt(sOrgValue, m_iClientId), ref sAbbr, ref sName);
                sOrgValue = sName;
                objCache.Dispose();
            }
            else
            {
                sOrgValue = "Entire Organization";
            }
        }

        /// <summary>
        /// Function Gets data to populate Screen
        /// </summary>
        /// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
        /// <returns>Xml containing the data to be populated on screen</returns>
        public XmlDocument GetLobOrg(XmlDocument p_objXmlDocument)
        {
            DbReader objRead=null;
            DbConnection objConn =null;
            LocalCache objCache =null;
			long lRow=1;
            try
			{
				XMLDoc = p_objXmlDocument;
                objCache = new LocalCache(base.ConnectString, m_iClientId, localConfig, connectionStrings);
				string sLOBValue = GetValue(p_objXmlDocument,"LineOfBusiness");

                StringBuilder sbSql = new StringBuilder();
                sbSql.Append(" SELECT DISTINCT MIN(FISCAL_YEAR) | MIN_FY, MAX(FISCAL_YEAR) | MAX_FY, ");
				sbSql.Append(" COUNT(FISCAL_YEAR) | CNT_FY, LINE_OF_BUS_CODE, ORG_EID ");
				sbSql.Append(" FROM FISCAL_YEAR ");
				sbSql.Append(" GROUP BY LINE_OF_BUS_CODE, ORG_EID");
				sbSql.Append(" ORDER BY ORG_EID, LINE_OF_BUS_CODE");
				objConn=DbFactory.GetDbConnection(base.ConnectString);
				objConn.Open();
                long lDbMake = (int)objConn.DatabaseType;
                objConn.Close();
                string sSQL = sbSql.ToString();
				sSQL = (lDbMake == 0) ? sSQL.Replace("|", "AS") : sSQL.Replace("|", "");
				
				if (sLOBValue!="" && sLOBValue!="0")
				{
					sbSql.Append(" WHERE LINE_OF_BUS_CODE ="+sLOBValue);
				}
				else
				{
					sbSql.Append(" WHERE (LINE_OF_BUS_CODE = 0 OR LINE_OF_BUS_CODE IS NULL)");
				}

				string sOrgValue = GetValue(p_objXmlDocument,"Organization");
				if (sOrgValue!=""  && sOrgValue!="0")
				{
					sbSql.Append(" AND ORG_EID IN("+sOrgValue+")");
				}
				else
				{
					sbSql.Append(" AND (ORG_EID = 0 OR ORG_EID IS NULL)");
				}
				sbSql.Append("  ORDER BY LINE_OF_BUS_CODE, ORG_EID, FISCAL_YEAR DESC ");

				XmlElement objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='FiscalYearList']");


				XmlElement objLstRow = p_objXmlDocument.CreateElement("listhead");


				XmlElement objRowTxt = p_objXmlDocument.CreateElement("rowhead");
				objRowTxt.SetAttribute("colname" , "Row");
				objRowTxt.InnerText="       ";
				objLstRow.AppendChild(objRowTxt);

				objRowTxt = p_objXmlDocument.CreateElement("rowhead");
				objRowTxt.SetAttribute("colname" , "1Year");
				objRowTxt.InnerText="1st Year    ";
				objLstRow.AppendChild(objRowTxt);

				objRowTxt = p_objXmlDocument.CreateElement("rowhead");
				objRowTxt.SetAttribute("colname" , "2Year");
				objRowTxt.InnerText="2nd Year     ";
				objLstRow.AppendChild(objRowTxt);

				objRowTxt = p_objXmlDocument.CreateElement("rowhead");
				objRowTxt.SetAttribute("colname" , "Years");
				objRowTxt.InnerText="Years     ";
				objLstRow.AppendChild(objRowTxt);

				objRowTxt = p_objXmlDocument.CreateElement("rowhead");
				objRowTxt.SetAttribute("colname" , "LOB");
				objRowTxt.InnerText="Line of Business          ";
				objLstRow.AppendChild(objRowTxt);


				objRowTxt = p_objXmlDocument.CreateElement("rowhead");
				objRowTxt.SetAttribute("colname" , "Organization       ");
				objRowTxt.InnerText="Organization";
				objLstRow.AppendChild(objRowTxt);
				objElement.AppendChild(objLstRow);
				
				objRead=DbFactory.GetDbReader(base.ConnectString,sSQL);
				while (objRead.Read())
				{
					objLstRow = p_objXmlDocument.CreateElement("listrow");

					objRowTxt = p_objXmlDocument.CreateElement("rowtext");
					objRowTxt.SetAttribute("type" , "label");
					objRowTxt.SetAttribute("name" , "Row");
					objRowTxt.SetAttribute("title", lRow.ToString()+") ");
					objLstRow.AppendChild(objRowTxt);

					objRowTxt = p_objXmlDocument.CreateElement("rowtext");
					objRowTxt.SetAttribute("type" , "label");
					objRowTxt.SetAttribute("name" , "1Year");
					objRowTxt.SetAttribute("title", Conversion.ConvertObjToStr(objRead.GetValue("MIN_FY")));
					objLstRow.AppendChild(objRowTxt);

					objRowTxt = p_objXmlDocument.CreateElement("rowtext");
					objRowTxt.SetAttribute("type" , "label");
					objRowTxt.SetAttribute("name" , "2Year");
					objRowTxt.SetAttribute("title", Conversion.ConvertObjToStr(objRead.GetValue("MAX_FY")));
					objLstRow.AppendChild(objRowTxt);

					objRowTxt = p_objXmlDocument.CreateElement("rowtext");
					objRowTxt.SetAttribute("type" , "label");
					objRowTxt.SetAttribute("name" , "Years");
					objRowTxt.SetAttribute("title", Conversion.ConvertObjToStr(objRead.GetValue("CNT_FY")));
					objLstRow.AppendChild(objRowTxt);
	
					sLOBValue=Conversion.ConvertObjToStr(objRead.GetValue("LINE_OF_BUS_CODE"));

					GetLOBAndOrgValue(ref sLOBValue, ref sOrgValue);

					objRowTxt = p_objXmlDocument.CreateElement("rowtext");
					objRowTxt.SetAttribute("type" , "label");
					objRowTxt.SetAttribute("name" , "LOB");
					objRowTxt.SetAttribute("title", sLOBValue);
					objLstRow.AppendChild(objRowTxt);

					objRowTxt = p_objXmlDocument.CreateElement("rowtext");
					objRowTxt.SetAttribute("type" , "label");
					objRowTxt.SetAttribute("name" , "Organization");
					objRowTxt.SetAttribute("title", sOrgValue);
					objLstRow.AppendChild(objRowTxt);
					objElement.AppendChild(objLstRow);
					lRow++;

				}
				if (!objRead.IsClosed)
				{
					objRead.Close();
				}
			}
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("FiscalYearsList.GetLobOrg.Error", m_iClientId), p_objEx);				
			}
			finally
			{
                if (objCache != null)
                {
                    objCache.Dispose();
                }
                if (objConn != null)
                {
                    objConn.Dispose();
                }
                if (objRead != null)
                    objRead.Dispose();
             }
			return XMLDoc;
		}
		
		/// <summary>
		/// Prints the Fiscal Year List
		/// </summary>
		/// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param> 
		/// <returns>Stream containing the FiscalYearList report</returns>
		public MemoryStream PrintFiscalYearList(XmlDocument p_objXmlDocument)
        {
			DbReader objDbReader = null;
			LocalCache objCache = null;
			MemoryStream objMemoryStream = new MemoryStream();

			try
			{
				RMConfigurator objRMConfig = new RMConfigurator(localConfig);
				string sPath = RMConfigurator.CombineFilePath(objRMConfig.TempPath, "FiscalYearList");
				if (!Directory.Exists(sPath))
				{
					Directory.CreateDirectory(sPath);
				}
				sPath = sPath + @"\" + Path.GetFileName(Path.GetRandomFileName()).Replace(".tmp", ".pdf");

				using (FileStream objFileStream = new FileStream(sPath, FileMode.Create))
                {
                    PrintWrapper objPrintWrapper = new PrintWrapper(m_iClientId, objRMConfig.UserDataPath);
                    objPrintWrapper.StartDoc(false);

                    CreateHeader(ref objPrintWrapper);

                    GetFiscalYearDeatil(p_objXmlDocument, out string sLOBValue, out StringBuilder sbSql, out string sOrgValue);

                    sbSql.Append("  ORDER BY LINE_OF_BUS_CODE, ORG_EID, FISCAL_YEAR DESC ");
					objDbReader = DbFactory.GetDbReader(base.ConnectString, sbSql.ToString());

                    objPrintWrapper.CurrentY += objPrintWrapper.GetTextHeight();
                    objPrintWrapper.CurrentX = 10;
                    objPrintWrapper.SetFontBold(false);
                    objPrintWrapper.PrintTextNew(CommonFunctions.FilterBusinessMessage(Globalization.GetString("FiscalYearsList.PrintFiscalYearList.Header1", m_iClientId), this.iLangCode.ToString(), localConfig), true);

                    objPrintWrapper.CurrentX = 90;
                    objPrintWrapper.SetFontBold(false);
                    objPrintWrapper.PrintTextNew(CommonFunctions.FilterBusinessMessage(Globalization.GetString("FiscalYearsList.PrintFiscalYearList.Header2", m_iClientId), this.iLangCode.ToString(), localConfig), true);

                    objPrintWrapper.CurrentX = 180;
                    objPrintWrapper.SetFontBold(false);
                    objPrintWrapper.PrintTextNew(CommonFunctions.FilterBusinessMessage(Globalization.GetString("FiscalYearsList.PrintFiscalYearList.Header3", m_iClientId), this.iLangCode.ToString(), localConfig), true);

                    objPrintWrapper.CurrentX = 280;
                    objPrintWrapper.SetFontBold(false);
                    objPrintWrapper.PrintTextNew(CommonFunctions.FilterBusinessMessage(Globalization.GetString("FiscalYearsList.PrintFiscalYearList.Header4", m_iClientId), this.iLangCode.ToString(), localConfig), true);

                    objPrintWrapper.CurrentX = 360;
                    objPrintWrapper.SetFontBold(false);
                    objPrintWrapper.PrintTextNew(CommonFunctions.FilterBusinessMessage(Globalization.GetString("FiscalYearsList.PrintFiscalYearList.Header5", m_iClientId), this.iLangCode.ToString(), localConfig), true);

                    objPrintWrapper.CurrentX = 470;
                    objPrintWrapper.SetFontBold(false);
                    objPrintWrapper.PrintTextNew(CommonFunctions.FilterBusinessMessage(Globalization.GetString("FiscalYearsList.PrintFiscalYearList.Header6", m_iClientId), this.iLangCode.ToString(), localConfig), true);

                    GetLOBAndOrgValue(ref sLOBValue, ref sOrgValue);

                    objPrintWrapper.CurrentY += objPrintWrapper.GetTextHeight();

                    if (objDbReader != null)
                    {
                        while (objDbReader.Read())
                        {
                            if (objPrintWrapper.CurrentY > objPrintWrapper.PageHeight - 80)
                            {
                                objPrintWrapper.NewPage();
                                CreateHeader(ref objPrintWrapper);
                            }
                            objPrintWrapper.CurrentY += objPrintWrapper.GetTextHeight();

                            objPrintWrapper.CurrentX = 10;
                            objPrintWrapper.SetFontBold(false);
                            objPrintWrapper.PrintTextNew(Conversion.ConvertObjToStr(objDbReader.GetValue("FISCAL_YEAR")), true);

                            objPrintWrapper.CurrentX = 90;
                            objPrintWrapper.SetFontBold(false);
                            objPrintWrapper.PrintTextNew(Conversion.GetDBDateFormat(Conversion.ConvertObjToStr(objDbReader.GetValue("FY_START_DATE")), "d"), true);

                            objPrintWrapper.CurrentX = 180;
                            objPrintWrapper.SetFontBold(false);
                            objPrintWrapper.PrintTextNew(Conversion.GetDBDateFormat(Conversion.ConvertObjToStr(objDbReader.GetValue("FY_END_DATE")), "d"), true);

                            objPrintWrapper.CurrentX = 280;
                            objPrintWrapper.SetFontBold(false);
                            objPrintWrapper.PrintTextNew(Conversion.ConvertObjToStr(objDbReader.GetValue("NUM_PERIODS")), true);

                            objPrintWrapper.CurrentX = 360;
                            objPrintWrapper.SetFontBold(false);
                            objPrintWrapper.PrintTextNew(sLOBValue, true);

                            objPrintWrapper.CurrentX = 470;
                            objPrintWrapper.SetFontBold(false);
                            objPrintWrapper.PrintTextNew(sOrgValue, true);
                        }
                        if (objDbReader != null)
                            objDbReader.Close();
                        if (((objPrintWrapper.CurrentY) + (objPrintWrapper.GetTextHeight() * 8)) > objPrintWrapper.PageHeight - 80)
                        {
                            objPrintWrapper.NewPage();
                            CreateHeader(ref objPrintWrapper);
                        }
                        CreateFooter(objPrintWrapper, 15, objPrintWrapper.GetTextHeight());
                    }

                    PrintWrapper.EndDoc();
                    objPrintWrapper.Save(objFileStream);

                    objMemoryStream.SetLength(objFileStream.Length);
                    objFileStream.Read(objMemoryStream.GetBuffer(), 0, (int)objFileStream.Length);
                }

                File.Delete(sPath);
				return objMemoryStream;
			}
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objExp)
			{
                throw new RMAppException(Globalization.GetString("FiscalYearsList.PrintFiscalYearList.Error", m_iClientId), p_objExp);   
			}
			finally
			{
				if(objDbReader != null)
					objDbReader.Dispose();
				if (objCache!=null)
					objCache.Dispose();
            }
		}

        private void GetFiscalYearDeatil(XmlDocument p_objXmlDocument, out string sLOBValue, out StringBuilder sbSql, out string sOrgValue)
        {
            sLOBValue = GetValue(p_objXmlDocument, "LineOfBusiness");
            sbSql = new StringBuilder();
            sbSql.Append(" SELECT FISCAL_YEAR, FY_START_DATE, FY_END_DATE, NUM_PERIODS, ORG_EID,LINE_OF_BUS_CODE,SGC_RATE FROM FISCAL_YEAR ");
            if (sLOBValue != "" && sLOBValue != "0")
            {
                sbSql.Append(string.Format(" WHERE LINE_OF_BUS_CODE = {0}", "~sLOBValue~"));
                dictParams.Add("sLOBValue", sLOBValue);
            }
            else
            {
                sbSql.Append(" WHERE (LINE_OF_BUS_CODE = 0 OR LINE_OF_BUS_CODE IS NULL)");
            }

            sOrgValue = GetValue(p_objXmlDocument, "Organization");
            if (sOrgValue != "" && sOrgValue != "0")
            {
                sbSql.Append(string.Format(" AND ORG_EID IN({0})", "~sOrgValue~"));
                dictParams.Add("sOrgValue", sOrgValue);
            }
            else
            {
                sbSql.Append(" AND (ORG_EID = 0 OR ORG_EID IS NULL)");
            }       
        }

        #region Save Sgc Rate
        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        /// <returns></returns>
        public bool SaveAdditionalDetails(XmlDocument p_objXmlDocument)
        {
            ArrayList arrlstSql;
            StringBuilder sbSQL;
            bool bReturnValue;
            try
            {
                string sFiscalYear = GetValue(p_objXmlDocument, "FisicalYear");
                string sSgcRate = GetValue(p_objXmlDocument, "SGCRate");
                sbSQL = new StringBuilder();
                sbSQL.Append(string.Format(" UPDATE  FISCAL_YEAR SET SGC_RATE =" + sSgcRate + "  WHERE FISCAL_YEAR = " + sFiscalYear));
                arrlstSql = new ArrayList
                {
                    sbSQL.ToString()
                };
                UTILITY.Save(arrlstSql, m_sDSN.ToString(), dictParams, m_iClientId);
                this.dictParams.Clear();
                arrlstSql.Clear();
                bReturnValue = true;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FiscalYearsList.DeleteFiscalYear.Error", m_iClientId), p_objEx);			
            }
            return bReturnValue;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        /// <returns></returns>
        public XmlDocument GetAdditionalDetails(XmlDocument p_objXmlDocument)
        {
            DbReader objRead;
            StringBuilder sbSql;
            try
            {
                XMLDoc = p_objXmlDocument;
                string hdnFiscalYear = p_objXmlDocument.SelectSingleNode("//SGCRateWizard/FiscalYear").InnerText;
                sbSql = new StringBuilder();
                sbSql.Append(" SELECT SGC_RATE FROM FISCAL_YEAR WHERE FISCAL_YEAR = " + hdnFiscalYear);
                XmlElement objLstRow = p_objXmlDocument.CreateElement("listhead");
                XmlElement objRowTxt = p_objXmlDocument.CreateElement("rowhead");
                objRowTxt.SetAttribute("colname", "SGCRate");
                objRowTxt.InnerText = "SGCRate";
                objLstRow.AppendChild(objRowTxt);


                objRead = DbFactory.ExecuteReader(base.ConnectString, sbSql.ToString(), dictParams);
                dictParams.Clear();


                if (objRead.Read())
                {
                    objRowTxt = p_objXmlDocument.CreateElement("SGCRate");
                    objRowTxt.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("SGC_RATE"));
                    p_objXmlDocument.FirstChild.AppendChild(objRowTxt);
                }

                if (!objRead.IsClosed)
                {
                    objRead.Close();
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FiscalYearsList.Get.Error", m_iClientId), p_objEx);				
            }
            return XMLDoc;
        }

        #endregion
		#endregion

		#region Report Private Functions

        /// <summary>
        /// 
        /// </summary>
        /// <param name="objPrintWrapper"></param>
		private void CreateHeader(ref PrintWrapper objPrintWrapper)
        {
            #region local variables
            float dBorderWidth;
			float dMarginWidth;
			float dPageWidth;
			float dPageHeight;
			float dClientWidth;
			float dClientHeight;
			float dBodyHeight;
            SysParms objSysSetting;
            #endregion

            try
			{
				string sDate = DateTime.Now.ToShortDateString();
   
				//PrintBorder
				dBorderWidth = 0;
				dMarginWidth = 4;
				dPageWidth = objPrintWrapper.PageWidth - 2 * (dBorderWidth + dMarginWidth);
				dPageHeight = objPrintWrapper.PageHeight - 2 * (dBorderWidth + dMarginWidth);
				dClientWidth = objPrintWrapper.PageWidth - 2 * dMarginWidth;
				dClientHeight = objPrintWrapper.PageHeight - 2 * (dMarginWidth + 50);
                objSysSetting = new SysParms( base.ConnectString, m_iClientId, localConfig, connectionStrings);
				string sCompanyName=objSysSetting.SysSettings.ClientName;
				objSysSetting=null;
  
				objPrintWrapper.SetFont("Arial",10);
				objPrintWrapper.SetFontBold(true);
                PrintWrapper.DrawRectangle(dMarginWidth, dMarginWidth, dPageWidth, dPageHeight); //Draws Border

				//print header
				objPrintWrapper.PrintLine(dMarginWidth, dMarginWidth + 25, dPageWidth + dMarginWidth, dMarginWidth + 25);
				objPrintWrapper.FillRect(dMarginWidth + 0.5, dMarginWidth + 0.5, dPageWidth - 1, 25 - 1);

				if (sCompanyName.Length < 50)
				{
					objPrintWrapper.CurrentX = dMarginWidth + objPrintWrapper.GetTextWidth(" ");
					objPrintWrapper.CurrentY = (25 - objPrintWrapper.GetTextHeight()) / 2 + dMarginWidth;
					objPrintWrapper.PrintTextNew(sCompanyName,true);

					objPrintWrapper.CurrentX = dClientWidth - objPrintWrapper.GetTextWidth(sDate + "W");
					objPrintWrapper.CurrentY = (25 - objPrintWrapper.GetTextHeight()) / 2 + dMarginWidth;
					objPrintWrapper.PrintTextNew(sDate,true);
				}
				else
				{
					objPrintWrapper.CurrentX = (dClientWidth - objPrintWrapper.GetTextWidth(sCompanyName + " " + sDate + " ")) / 2;
					objPrintWrapper.CurrentY = (25 - objPrintWrapper.GetTextHeight()) / 2 + dMarginWidth;
					objPrintWrapper.PrintTextNew(sCompanyName + " " + sDate,true);
				}

				//print footer
				objPrintWrapper.PrintLine(dMarginWidth, dPageHeight - dMarginWidth - 25, dPageWidth + dMarginWidth, dPageHeight - dMarginWidth - 25);
				objPrintWrapper.FillRect(dMarginWidth + 0.5, dPageHeight - dMarginWidth - 25 + 0.5, dPageWidth - 1, 25 + (dMarginWidth * 2) - 2);
				string sFooterText = String.Format("{0} - {1}  ", CommonFunctions.FilterBusinessMessage(Globalization.GetString("ORGSEC.PrintOrgSec.ConfidentialData", m_iClientId), this.iLangCode.ToString(), localConfig), m_MessageSettings["DEF_RMCAPTION"]);
				objPrintWrapper.CurrentX = dClientWidth - objPrintWrapper.GetTextWidth(sFooterText) - 1;
				objPrintWrapper.CurrentY = (dPageHeight - 25) + objPrintWrapper.GetTextWidth("W");
				objPrintWrapper.SetFontItalic(true);  
				objPrintWrapper.PrintTextNew(sFooterText,true);
				objPrintWrapper.SetFontItalic(false);
                sFooterText = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ORGSEC.PrintOrgSec.PageX", m_iClientId), this.iLangCode.ToString(), localConfig) + " [@@PageNo@@]";
				objPrintWrapper.CurrentX = (dPageWidth - objPrintWrapper.GetTextWidth(sFooterText)) / 2;
				objPrintWrapper.CurrentY = (dPageHeight - 25) + objPrintWrapper.GetTextWidth("W");
				objPrintWrapper.SetFontBold(true);  
				objPrintWrapper.PrintTextNew(sFooterText,true);
				objPrintWrapper.SetFontBold(false);

				dBodyHeight = dClientHeight - 2 * 25;
				objPrintWrapper.PageLimit = dBodyHeight;
				objPrintWrapper.CurrentY=40;
			}
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objExp)
			{
                throw new RMAppException(Globalization.GetString("FiscalYearsList.CreateHeader.Error", m_iClientId), p_objExp);   
			}

		}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_objPrintWrapper"></param>
        /// <param name="p_dCurrentX"></param>
        /// <param name="p_dHeight"></param>
		private void CreateFooter(PrintWrapper p_objPrintWrapper, float p_dCurrentX, float p_dHeight)
		{
			try
			{
				p_objPrintWrapper.CurrentY+= (p_objPrintWrapper.GetTextHeight()*3);
				p_objPrintWrapper.CurrentX=p_dCurrentX;
				p_objPrintWrapper.SetFont("Arial",7.5f);
				p_objPrintWrapper.SetFontBold(true);
				p_objPrintWrapper.SetFontUnderline(true);
                p_objPrintWrapper.PrintTextNew(m_MessageSettings["DEF_NOTE"].ToString(), true);
				
				p_objPrintWrapper.CurrentX=p_dCurrentX;
				p_objPrintWrapper.CurrentY +=p_dHeight;
				p_objPrintWrapper.SetFont("Arial",7.5f);
				p_objPrintWrapper.SetFontBold(true);
                p_objPrintWrapper.PrintTextNew(m_MessageSettings["DEF_RMPROPRIETARY"].ToString(), true);
				
				p_objPrintWrapper.CurrentX=p_dCurrentX;
				p_objPrintWrapper.CurrentY +=p_dHeight;
				p_objPrintWrapper.SetFont("Arial",7.5f);
				p_objPrintWrapper.SetFontBold(true);
                p_objPrintWrapper.PrintTextNew(m_MessageSettings["DEF_NAME"].ToString(), true);

				p_objPrintWrapper.CurrentX=p_dCurrentX;
				p_objPrintWrapper.CurrentY +=p_dHeight;
				p_objPrintWrapper.SetFont("Arial",7.5f);
				p_objPrintWrapper.SetFontBold(true);
                p_objPrintWrapper.PrintTextNew(m_MessageSettings["DEF_RMCOPYRIGHT"].ToString(), true);
	
				p_objPrintWrapper.CurrentX=p_dCurrentX;
				p_objPrintWrapper.CurrentY +=p_dHeight;
				p_objPrintWrapper.SetFont("Arial",7.5f);
				p_objPrintWrapper.SetFontBold(true);
                p_objPrintWrapper.PrintTextNew(m_MessageSettings["DEF_RMRIGHTSRESERVED"].ToString(), true);
				
			}
			catch( Exception p_objEx )
			{
                throw new RMAppException(Globalization.GetString("FiscalYearsList.CreateFooter.Error", m_iClientId), p_objEx);
			}
		}

		#endregion
	}
}
