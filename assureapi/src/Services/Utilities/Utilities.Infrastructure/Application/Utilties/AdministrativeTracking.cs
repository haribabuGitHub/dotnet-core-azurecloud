using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Common;
using Conversion = Claims.Common.Conversion;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Security;
using Claims.Cache;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Purpose :   Implements Admin Tracking List form
	/// </summary>
	public class AdministrativeTracking:UtilitiesUIListBase 
	{
		/// <summary>
		/// Database table fields mapping
		/// </summary>
		private string[,] arrFields = {
			{"UserTableName","TABLE_NAME"},
			{"SysTableName","SYSTEM_TABLE_NAME"}
									  };
        private int m_iClientId = 0;

		/// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration localConfig;

		/// <summary>
		/// Connection String List property
		/// </summary>
		private ConnectionStrings connectionStrings;

		
		/// <summary>
		/// Default constructor with connection string parameter
		/// </summary>
		/// <param name="p_sConnString">Connection String</param>
		public AdministrativeTracking(string p_sConnString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) :base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
		{
			ConnectString = p_sConnString;
			localConfig = configJson;
			connectionStrings = ConnectionStringKeys;
			this.Initialize();
            m_iClientId = p_iClientId; 
		}

		
		/// <summary>
		/// Initializing the variables
		/// </summary>
		new private void Initialize()
		{
			base.TableName = "GLOSSARY, GLOSSARY_TEXT ";
			base.KeyField = "GLOSSARY.TABLE_ID";
			base.RadioName = "AdminTrackingList";
			LocalCache objCache = new LocalCache(ConnectString,m_iClientId, localConfig, connectionStrings);			
			base.WhereClause = "GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID AND  GLOSSARY.GLOSSARY_TYPE_CODE = " +
				objCache.GetCodeId("8", "GLOSSARY_TYPES")  + 
				" AND GLOSSARY_TEXT.LANGUAGE_CODE = 1033";
			base.OrderByClause ="GLOSSARY_TEXT.TABLE_NAME";
			objCache.Dispose();
			base.InitFields(arrFields);
			base.Initialize();
		}

		
		/// <summary>
		/// Public Get method gets the data in xml format
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document with xml structure</param>
		/// <returns>Xml data for Admin Tracking tables</returns>
		public XmlDocument Get(XmlDocument p_objXmlDocument)
		{
			XmlNodeList objNodLst=null;
            LocalCache objCache =null;
            try
			{
				XMLDoc = p_objXmlDocument;
                if((p_objXmlDocument.SelectSingleNode("//IsSystemTable") !=null) && Conversion.ConvertStrToBool(p_objXmlDocument.SelectSingleNode("//IsSystemTable").InnerText))
                {
                    objCache = new LocalCache(ConnectString, m_iClientId, localConfig, connectionStrings);
                    base.WhereClause = "GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID AND  GLOSSARY.GLOSSARY_TYPE_CODE = " +
                objCache.GetCodeId("12", "GLOSSARY_TYPES") + " AND GLOSSARY_TEXT.LANGUAGE_CODE = 1033";
                }
                if (XMLDoc.SelectSingleNode("//AdminTrackingList//listhead//PageNo") != null)
                {
                    base.pageSize = Conversion.ConvertObjToInt(XMLDoc.SelectSingleNode("//AdminTrackingList//listhead//PageSize").InnerText, m_iClientId);
                    base.start = Conversion.ConvertObjToInt(XMLDoc.SelectSingleNode("//AdminTrackingList//listhead//PageNo").InnerText, m_iClientId);
                    base.viewType = Conversion.ConvertObjToStr(XMLDoc.SelectSingleNode("//AdminTrackingList//listhead//ViewType").InnerText);
                }

                base.Get();
				objNodLst = p_objXmlDocument.SelectNodes("//listrow//RowId");
				foreach(XmlNode objNod in objNodLst)
				{
                    objNod.InnerText = objNod.PreviousSibling.PreviousSibling.InnerText + "|" + objNod.PreviousSibling.InnerText;
				
                }
				return XMLDoc; 
			}
			catch(Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("AdministrativeTracking.Get.Err",m_iClientId),p_objEx);
			}
			finally
			{
				objNodLst=null;
			}
		}
	}
}