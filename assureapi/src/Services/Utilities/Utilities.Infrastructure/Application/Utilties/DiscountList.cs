using System;
using Microsoft.Extensions.Configuration;
using System.Xml; 
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Security;
using Claims.Models;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Purpose :   Discount List implementation form
	/// </summary>
	public class DiscountList:UtilitiesUIListBase
	{
        private int m_iClientId = 0;

		/// <summary>
		/// String array for Discount List field mapping
		/// </summary>
		private string[,] arrFields = {
			{"DiscountName","DISCOUNT_NAME"},
			{"State","STATE_ID"},
			{"EffectiveDate","EFFECTIVE_DATE"},
			{"ExpirationDate","EXPIRATION_DATE"},
            {"UseVolumeDiscount","USE_VOLUME_DISCOUNT"}
									  };

        /// <summary>
        /// userLogin
        /// </summary>
        UserLogin m_oUserLogin = null;

		/// <summary>
		/// Default Constructor for Discount List
		/// </summary>
		/// <param name="p_sConnString"></param>
        public DiscountList(string p_sConnString, int p_iClientId, UserLogin p_oUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, p_oUserLogin, configJson, ConnectionStringKeys)//mgarg31:RMA-50991
		{
            m_oUserLogin = p_oUserLogin;
			ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
			this.Initialize(); 
		}

		/// <summary>
		/// Initialize private variables and properties
		/// </summary>
		new private void Initialize()
		{
            base.TableName = "SYS_POL_DISCOUNTS LEFT OUTER JOIN STATES ON SYS_POL_DISCOUNTS.STATE = STATES.STATE_ROW_ID";
			base.KeyField = "DISCOUNT_ROWID";
			base.RadioName = "DiscountList";
			base.InitFields(arrFields);
			base.Initialize();
		}

		/// <summary>
		/// Get the data for the Discount List form
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document with data structure</param>
		/// <returns>Xml document with data and the form structure</returns>
		public XmlDocument Get(XmlDocument p_objXmlDocument)
		{
			string sLOB = string.Empty;
			string sState = string.Empty;

			try
			{
				sLOB = p_objXmlDocument.SelectSingleNode("//LOBCode").InnerText; 
				sState = p_objXmlDocument.SelectSingleNode("//StateCode").InnerText;
                if (!dictParams.ContainsKey("StateCode"))
                    dictParams.Add("StateCode", sState);
                base.WhereClause = " (LINE_OF_BUSINESS =" + sLOB + " OR LINE_OF_BUSINESS = 0) AND STATE = ~StateCode~ AND DISCOUNT_ROWID NOT IN (SELECT DISTINCT DISCOUNT_ROWID FROM SYS_POL_SEL_DISC WHERE IS_RATE_SETUP = 0)";
                XMLDoc = p_objXmlDocument;
				base.Get();
				return XMLDoc; 
			}
			catch(Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("DiscountList.Get.Err", m_iClientId), p_objEx);
			}
		}

		/// <summary>
		/// Deletes the record for the Discount List form
		/// </summary>
		/// <param name="p_iDiscountRowId">Discount Row Id</param>
		/// <returns>true / false</returns>
		internal bool Delete(int p_iDiscountRowId)
		{
			try
			{
                base.TableName = "SYS_POL_DISCOUNTS";
				base.KeyFieldValue = p_iDiscountRowId.ToString();
				base.WhereClause = "";
				base.Delete(); 
				return true; 
			}
			catch(Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("DiscountList.Delete.Error", m_iClientId), p_objEx);
			}
		}
	}
}