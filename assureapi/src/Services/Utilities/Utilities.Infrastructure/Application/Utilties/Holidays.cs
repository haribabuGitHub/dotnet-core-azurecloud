using System;
using Microsoft.Extensions.Configuration;
using System.Xml; 
using Claims.Common; 
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Security;
using Claims.Cache;
using System.Text;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Purpose :   Holidays List Form 
	/// </summary>
	public class Holidays:UtilitiesUIListBase 
	{
		/// <summary>
		/// Private database field mapping string array
		/// </summary>
		private readonly string[,] arrFields = {
			{"Date","HOL_DATE"},
			{"Desc","DESCRIPTION"},
			{"OrgId","ORG_EID"}                                          
									  };
        private readonly int m_iClientId = 0; 

		/// <summary>
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration localConfig;

		/// <summary>
		/// Connection String List property
		/// </summary>
		private readonly ConnectionStrings connectionStrings;

		
		/// <summary>
		/// Default Constructor with Connection String
		/// </summary>
		/// <param name="p_sConnString">Input Connection String parameter</param>
		public Holidays(string p_sConnString,int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
		{
			ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
			localConfig = configJson;
			connectionStrings = ConnectionStringKeys;
			this.Initialize(); 
		}

		/// Name		: Initialize
		/// Author		: Pankaj Chowdhury
		/// Date Created: 04/28/2005		
		///************************************************************
		/// Amendment History
		///************************************************************
		/// Date Amended   *   Amendment   *    Author
		///************************************************************
		/// <summary>
		/// Initialize the variables and properties
		/// </summary>
		new private void Initialize()
		{
			base.TableName = "SYS_HOLIDAYS, ENTITY";
			base.KeyField = "HOL_DATE";
			base.RadioName = "HolidaysList";			
			base.WhereClause = "SYS_HOLIDAYS.ORG_EID = ENTITY.ENTITY_ID ";
			base.OrderByClause = " HOL_DATE,ORG_EID";
			base.InitFields(arrFields);
			base.Initialize();
		}

		
		/// <summary>
		/// Get the data for the holidays list
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document with data and structure</param>
		/// <returns>xml structure and data</returns>
		public XmlDocument Get(XmlDocument p_objXmlDocument)
		{
			LocalCache objCache=null;
			XmlNodeList objNodLst ;
			XmlElement objElement;
			StringBuilder sOrgID = new StringBuilder();

			try
			{
				XMLDoc = p_objXmlDocument;
				base.Get();
				objNodLst = p_objXmlDocument.SelectNodes("//listrow");
                objCache = new LocalCache(base.ConnectString, m_iClientId, localConfig, connectionStrings);
				foreach(XmlElement objElm in objNodLst)
				{
					foreach(XmlElement objChildElement in objElm.ChildNodes)
					{
						if (objChildElement.Name=="OrgId")
						{	
							sOrgID = new StringBuilder(objChildElement.InnerText);
                            objChildElement.InnerText = UTILITY.GetOrg(objChildElement.InnerText, base.ConnectString, m_iClientId, localConfig, connectionStrings);
						}
						else if (objChildElement.Name=="RowId")
						{
							objElement=objChildElement;
							objElement.InnerText = objChildElement.InnerText + "|" + sOrgID;
						}
					}
				}
				return p_objXmlDocument;
			}
			catch(Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("Holidays.Get.Err",m_iClientId),p_objEx); 
			}
			finally
			{
				if(objCache!=null)
				{
					objCache.Dispose();
				}
			}
		}
	}
}