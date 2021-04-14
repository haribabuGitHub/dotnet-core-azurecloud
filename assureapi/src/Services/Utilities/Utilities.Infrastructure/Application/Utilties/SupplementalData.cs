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
	///Purpose :   Supplemental data list Form 
	/// </summary>
	public class SupplementalData:UtilitiesUIListBase 
	{
        int m_iClientId = 0;
		/// <summary>
		/// String array for database field mapping
		/// </summary>
		private string[,] arrFields = {
			{"UserTableName","TABLE_NAME"},
			{"SysTableName","SYSTEM_TABLE_NAME"}
									  };

        /// <summary>
        /// IConfiguration Service.
        /// </summary>
        private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property.
        /// </summary>
        private ConnectionStrings connectionStrings;

		/// <summary>
		/// Default Constructor
		/// </summary>
		/// <param name="p_sConnString">Connection String</param>
		public SupplementalData(string p_sConnString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
		{
			ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
			configKeys = configJson;
			connectionStrings = ConnectionStringKeys;
			this.Initialize(); 
		}

        // Initialized private variables and properties
        /// </summary>
        new private void Initialize()
        {
            base.TableName = "GLOSSARY, GLOSSARY_TEXT ";
            base.KeyField = "GLOSSARY.TABLE_ID";
            base.RadioName = "SupplementalList";
            LocalCache objCache = new LocalCache(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
            base.WhereClause = "GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID AND  GLOSSARY.GLOSSARY_TYPE_CODE = " +
                objCache.GetCodeId("6", "GLOSSARY_TYPES") +
                "AND GLOSSARY_TEXT.LANGUAGE_CODE = 1033";
            base.OrderByClause = "GLOSSARY_TEXT.TABLE_NAME";
            objCache.Dispose();
            base.InitFields(this.arrayFields);
            base.Initialize();
        }

        /// <summary>
        /// Gets the xml document structure and data
        /// </summary>
        /// <param name="objXmlDocument">Input xmldocument structure</param>
        /// <returns>Output xml document with data</returns>
        public XmlDocument Get(XmlDocument objXmlDocument)
        {
            XmlNodeList objNodeList = null;
            try
            {
                XMLDoc = objXmlDocument;
                base.Get();
                objNodeList = objXmlDocument.SelectNodes("//listrow//RowId");
                foreach (XmlNode objNode in objNodeList)
                {
                    objNode.InnerText = objNode.PreviousSibling.PreviousSibling.InnerText + "|" + objNode.PreviousSibling.InnerText;
                }

                return XMLDoc;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("SupplementalData.Get.Err", this.clientId), objException);
            }
        }
    }
}