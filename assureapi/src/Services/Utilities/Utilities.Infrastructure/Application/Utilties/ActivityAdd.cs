using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Common;
using Claims.Models;
using System;
using Claims.Cache;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Purpose :   This class Fetches Activities List.
	/// </summary>
	public class ActivityAdd
	{
		/// <summary>
		/// Connection String
		/// </summary>
		string m_sConnStr = "";

        int m_iClientId = 0;

		/// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration localConfig;

		/// <summary>
		/// Connection String List property
		/// </summary>
		private ConnectionStrings connectionStrings;

		/// <summary>
		/// Default Constructor
		/// </summary>
		/// <param name="p_sConnStr">Connection String</param>
		public ActivityAdd(string p_sConnStr, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
            m_iClientId = p_iClientId;
			m_sConnStr = p_sConnStr;
			localConfig = configJson;
			connectionStrings = ConnectionStringKeys;
		}

		/// <summary>
		/// Get method returns the data for Avail Activities
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml structure document</param>
		/// <returns>Xml Document with Data</returns>
		public XmlDocument Get(XmlDocument p_objXmlDocument)
		{
			LocalCache objCache=null;
			
			try
			{
				using (objCache = new LocalCache(m_sConnStr, m_iClientId, localConfig, connectionStrings))
					UTILITY.LoadListWithCodes(m_sConnStr, p_objXmlDocument, "ActAvail", objCache.GetTableId("WPA_ACTIVITIES"), m_iClientId, localConfig, connectionStrings);  

				return p_objXmlDocument;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
	}
}
