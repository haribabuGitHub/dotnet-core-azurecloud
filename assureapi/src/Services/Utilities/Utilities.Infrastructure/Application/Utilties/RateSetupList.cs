using System;
using Microsoft.Extensions.Configuration;
using System.Xml; 
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Security;
using Claims.Models;
using Claims.Cache;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Purpose :   Rate List implementation form
	/// </summary>
	public class RateList:UtilitiesUIListBase
	{
		
        /// <summary>
        /// userLogin
        /// </summary>
        UserLogin m_oUserLogin = null;

        private int m_iClientId = 0;

		private string[,] arrFields = {
			{"CoverageName","CODE_DESC"},
            {"State","STATE_ID"},
			{"EffectiveDate","EFFECTIVE_DATE"},
			{"ExpirationDate","EXPIRATION_DATE"}};

		/// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

		/// <summary>
		/// Connection String List property
		/// </summary>
		private ConnectionStrings connectionStrings;

		/// <summary>
		/// Default Constructor for Rate List
		/// </summary>
		/// <param name="p_sConnString"></param>
		public RateList(string p_sConnString, int p_iClientId, UserLogin p_oUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, p_oUserLogin, configJson, ConnectionStringKeys)
		{
            m_oUserLogin = p_oUserLogin;
			ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
			configKeys = configJson;
			connectionStrings = ConnectionStringKeys;
			this.Initialize(); 
		}

		/// <summary>
		/// Initialize private variables and properties
		/// </summary>
		new private void Initialize()
		{
            base.TableName = "SYS_POL_EXP_RATES LEFT OUTER JOIN STATES ON SYS_POL_EXP_RATES.STATE = STATES.STATE_ROW_ID LEFT OUTER JOIN CODES_TEXT ON SYS_POL_EXP_RATES.EXPOSURE_ID = CODES_TEXT.CODE_ID ";
            base.KeyField = "EXP_RATE_ROWID";
            base.RadioName = "RateSetupList";
			base.InitFields(arrFields);
			base.Initialize();
		}

		/// <summary>
		/// Get the data for the Rate List form
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document with data structure</param>
		/// <returns>Xml document with data and the form structure</returns>
		public XmlDocument Get(XmlDocument p_objXmlDocument)
		{
			string sLOB = string.Empty;
			string sState = string.Empty;
            LocalCache objLocalCache = null;
            int iRateMaintenanceType = 0;

			try
			{
				sLOB = p_objXmlDocument.SelectSingleNode("//LOBCode").InnerText; 
				sState = p_objXmlDocument.SelectSingleNode("//StateCode").InnerText;
                objLocalCache = new LocalCache(base.ConnectString,m_iClientId, configKeys, connectionStrings);
                iRateMaintenanceType = objLocalCache.GetCodeId("C", "RATE_MAINTENANCE_TYPE");
                if (!dictParams.ContainsKey("LOBCode"))
                {
                    dictParams.Add("LOBCode", sLOB);
                }
                base.WhereClause = String.Format(" (LINE_OF_BUSINESS = {0} OR LINE_OF_BUSINESS = 0) AND STATE = {1} AND RATE_MAINTENANCE_TYPE = {2} AND  EXP_RATE_ROWID NOT IN (SELECT DISTINCT DISCOUNT_ROWID FROM SYS_POL_SEL_DISC WHERE IS_RATE_SETUP = 1)", "~LOBCode~", sState, iRateMaintenanceType);
				XMLDoc = p_objXmlDocument;
				base.Get();
				return XMLDoc; 
			}
			catch(Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("RateList.Get.Err", m_iClientId), p_objEx);
			}
            finally
            {
                if (objLocalCache != null)
                {
                    objLocalCache = null;
                }
            }
		}

	}
}