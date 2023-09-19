using System;
using Microsoft.Extensions.Configuration;
using System.Xml; 
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Security;
using Claims.Cache;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Purpose :   Jurisdictional data list Form 
	/// </summary>
	public class JurisdictionalData:UtilitiesUIListBase 
	{
        private int m_iClientId = 0;
		/// <summary>
		/// String array for database field mapping
		/// </summary>
		private string[,] arrFields = {
			{"UserTableName","TABLE_NAME"},
			{"SysTableName","SYSTEM_TABLE_NAME"}
									  };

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
		/// <param name="p_sConnString">Connection String</param>
		public JurisdictionalData(string p_sConnString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
		{
			ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
			localConfig = configJson;
			connectionStrings = ConnectionStringKeys;
			this.Initialize(); 
		}

		/// <summary>
		/// Initialized private variables and properties
		/// </summary>
		new private void Initialize()
		{
			base.TableName = "GLOSSARY, GLOSSARY_TEXT ";
			base.KeyField = "GLOSSARY.TABLE_ID";
			base.RadioName = "JurisdictionalList";
			LocalCache objCache = new LocalCache(ConnectString,m_iClientId, localConfig, connectionStrings);
			base.WhereClause = "GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID AND  GLOSSARY.GLOSSARY_TYPE_CODE = " +
						objCache.GetCodeId("9", "GLOSSARY_TYPES")  + 
						"AND GLOSSARY_TEXT.LANGUAGE_CODE = 1033";
			base.OrderByClause ="GLOSSARY_TEXT.TABLE_NAME";
			objCache.Dispose();
			base.InitFields(arrFields);
			base.Initialize();
		}

		/// <summary>
		/// Gets the xml document structure and data
		/// </summary>
		/// <param name="p_objXmlDocument">Input xmldocument structure</param>
		/// <returns>Output xml document with data</returns>
		public XmlDocument Get(XmlDocument p_objXmlDocument)
		{
			XmlNodeList objNodLst=null;
			try
			{
                XMLDoc = p_objXmlDocument;
                if (XMLDoc.SelectSingleNode("//JurisdictionalList//listhead//PageNo") != null)
                {
                    base.pageSize = Conversion.ConvertObjToInt(XMLDoc.SelectSingleNode("//JurisdictionalList//listhead//PageSize").InnerText, m_iClientId);
                    base.start = Conversion.ConvertObjToInt(XMLDoc.SelectSingleNode("//JurisdictionalList//listhead//PageNo").InnerText, m_iClientId);
                    base.viewType = Conversion.ConvertObjToStr(XMLDoc.SelectSingleNode("//JurisdictionalList//listhead//ViewType").InnerText);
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
                throw new RMAppException(Globalization.GetString("JurisdictionalData.Get.Err", m_iClientId), p_objEx);
			}
			finally
			{
				objNodLst=null;
			}
		}
	}
}