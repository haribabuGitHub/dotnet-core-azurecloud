using Claims.Cache;
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections;
using System.Xml;
using Conversion = Claims.Common.Conversion;

namespace Utilities.Infrastructure.AdminTracking
{
    public class ADMForms
    {        
        /// <summary>
        /// Private variable for Dsn
        /// </summary>
        private string m_sDsn = "";

        /// <summary>
        /// Private variable for User
        /// </summary>
        private string m_sUser = "";

        /// <summary>
        /// Private variable for Password
        /// </summary>
        private string m_sPwd = "";

        /// <summary>
		/// Parameters collection to hold key/value
		/// </summary>
		private Hashtable m_objParms = null;

        private int m_iClientId = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        public ADMForms(string p_sDsn, string p_sUser, string p_sPwd, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_sDsn = p_sDsn;
            m_sUser = p_sUser;
            m_sPwd = p_sPwd;
            m_iClientId = p_iClientId;
            m_objParms = new Hashtable();
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;

        }

        public XmlDocument GetADMTables()
        {
			string sTableId = string.Empty;
			string sSysTableName = string.Empty;
			string sTableName = string.Empty;
			IEnumerator objEnum = null;
			XmlDocument objXmlDoc = null;
			Array arrObj = null;
			XmlElement objElm = null;
			XmlElement objTblIdElm = null;
			XmlElement objSysNamedElm = null;
			XmlElement objTblNameElm = null;
			XmlElement objRoot = null;
			try
			{
				objXmlDoc = new XmlDocument();
				objRoot = objXmlDoc.CreateElement("AdmTracking");
				objEnum = ADMLstTableUserNames().GetEnumerator();
				objXmlDoc.AppendChild(objRoot);
				while (objEnum.MoveNext())
				{
					arrObj = (System.Array)objEnum.Current;
					sTableId = Conversion.ConvertObjToStr(arrObj.GetValue(2));
					sSysTableName = Conversion.ConvertObjToStr(arrObj.GetValue(0));
					sTableName = Conversion.ConvertObjToStr(arrObj.GetValue(1));
					objElm = objXmlDoc.CreateElement("AdmTrackingTable");

					objTblIdElm = objXmlDoc.CreateElement("TableId");
					objTblIdElm.InnerText = sTableId;
					objElm.AppendChild(objTblIdElm);

					objSysNamedElm = objXmlDoc.CreateElement("SysTableName");
					objSysNamedElm.InnerText = sSysTableName;
					objElm.AppendChild(objSysNamedElm);

					objTblNameElm = objXmlDoc.CreateElement("TableName");
					objTblNameElm.InnerText = sTableName;
					objElm.AppendChild(objTblNameElm);

					objXmlDoc.FirstChild.AppendChild(objElm);
				}
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("ADMForms.GetADMTables.Err", m_iClientId), p_objEx);//dvatsa-cloud
			}
			finally
			{
				objRoot = null;
				objEnum = null;
				arrObj = null;
				objElm = null;
				objTblIdElm = null;
				objSysNamedElm = null;
				objTblNameElm = null;
			}
			return objXmlDoc;
		}

		private ArrayList ADMLstTableUserNames() // Extracted from AdminTracking Datamodel for .NET Core implementation
		{
			int m_LangId = 1033;
			int ADM_TYPE = 468;
			ArrayList ret = new ArrayList();
			string[] retItem = new string[3];
			DbReader objReader = null;

			UserLogin objUserLogin = new UserLogin(m_sUser, m_sDsn, m_iClientId, configKeys, connectionStrings);
			string p_sConnString = objUserLogin.objRiskmasterDatabase.ConnectionString;
			using (LocalCache objCache = new LocalCache(p_sConnString, m_iClientId, configKeys, connectionStrings))
			{
				if (objUserLogin.objRiskmasterDatabase.Status)
				{
					string SQL = @"SELECT GLOSSARY.TABLE_ID,GLOSSARY.SYSTEM_TABLE_NAME, GLOSSARY_TEXT.TABLE_NAME 
										FROM GLOSSARY, GLOSSARY_TEXT WHERE 
										GLOSSARY.GLOSSARY_TYPE_CODE IN ({0}," + objCache.GetCodeId("12", "GLOSSARY_TYPES") + @")  AND 
										GLOSSARY_TEXT.TABLE_ID=GLOSSARY.TABLE_ID AND 
										GLOSSARY_TEXT.LANGUAGE_CODE={1}";
					objReader = DbFactory.GetDbReader(p_sConnString, String.Format(SQL, ADM_TYPE, m_LangId));
				}
				else
				{
					string SQL = @"SELECT GLOSSARY.TABLE_ID,GLOSSARY.SYSTEM_TABLE_NAME, GLOSSARY_TEXT.TABLE_NAME 
										FROM GLOSSARY, GLOSSARY_TEXT WHERE 
										GLOSSARY.GLOSSARY_TYPE_CODE IN ({0}," + objCache.GetCodeId("12", "GLOSSARY_TYPES") + @")  AND 
										GLOSSARY_TEXT.TABLE_ID=GLOSSARY.TABLE_ID AND 
										GLOSSARY_TEXT.LANGUAGE_CODE={1}
                                        AND (SELECT COUNT(*)
                                        FROM USER_MEMBERSHIP, GROUP_PERMISSIONS  WHERE USER_MEMBERSHIP.USER_ID ={2} 
                                        AND USER_MEMBERSHIP.GROUP_ID = GROUP_PERMISSIONS.GROUP_ID
                                        AND FUNC_ID = (5000000+GLOSSARY.TABLE_ID*20)
                                        ) > 0";
					objReader = DbFactory.GetDbReader(p_sConnString, String.Format(SQL, ADM_TYPE, m_LangId, objUserLogin.UserId));
				}

				using (objReader)
					while (objReader.Read())
					{
						retItem = new string[3];
						retItem[0] = objReader.GetString("SYSTEM_TABLE_NAME");
						retItem[1] = objReader.GetString("TABLE_NAME");
						retItem[2] = objReader.GetInt("TABLE_ID").ToString();
						ret.Add(retItem);
					}
				objReader.Close();
			}
			
			return ret;
		}
	}
}
