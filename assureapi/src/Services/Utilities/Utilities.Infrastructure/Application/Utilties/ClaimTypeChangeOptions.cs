using System;
using Microsoft.Extensions.Configuration;
using System.Xml; 
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Security;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Purpose :   Implements the Claim Type Change Options form
	/// </summary>
	public class ClaimTypeChangeOptions:UtilitiesUIListBase 
	{

		/// <summary>
		/// Database field array
		/// </summary>
		private string[,] arrFields = {
			{"Lob","LOB"},
			{"CurClaimType","SOURCE_CLAIM_TYPE"},
			{"NewClaimType","DEST_CLAIM_TYPE"},
			{"TrigType","TRIG_TRANS_TYPE"},
            {"IncSchChecks","INC_SCHEDULED_CHECKS"}
									  };

        private int m_iClientId = 0; 

		/// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

		/// <summary>
		/// Connection String List property
		/// </summary>
		private ConnectionStrings connectionStrings;

		/// <summary>
		/// Default constructor
		/// </summary>
		/// <param name="p_sConnString">Input connection string</param>
		public ClaimTypeChangeOptions(string p_sConnString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
		{
			ConnectString = p_sConnString;
			configKeys = configJson;
			connectionStrings = ConnectionStringKeys;
			this.Initialize();
            m_iClientId = p_iClientId;
        }

		/// <summary>
		/// Initialize the variables
		/// </summary>
		new private void Initialize()
		{
			base.TableName = "CL_CHG_OPTIONS";
			base.KeyField = "CLCHGOPT_ROW_ID";
			base.RadioName = "ClaimList";
			base.WhereClause = "1=1";
			base.OrderByClause = " CLCHGOPT_ROW_ID";
			base.InitFields(arrFields);
			base.Initialize();
		}

		/// <summary>
		/// Default get method.Returns the data for the form
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document with structure</param>
		/// <returns>Xml structure and output data</returns>
		public XmlDocument Get(XmlDocument p_objXmlDocument)
		{
			XmlNodeList objNodLst = null;
			try
			{
				XMLDoc = p_objXmlDocument;
				base.Get();
				objNodLst = p_objXmlDocument.GetElementsByTagName("rowtext");
				foreach(XmlElement objElm in objNodLst)
				{
					objElm.SetAttribute("title", UTILITY.GetCode(objElm.GetAttribute("title"),base.ConnectString,m_iClientId, configKeys, connectionStrings)); 
				}
				return p_objXmlDocument;
			}
			catch(Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("ClaimTypeChangeOptions.Get.Err", m_iClientId),p_objEx);
			}
			finally
			{
				objNodLst = null;
			}
		}
	}
}