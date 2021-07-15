using System;
using System.Data; 
using System.Xml;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Common;
using System.Text;
using System.Collections.Generic;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	/// Summary description for FROIPreparerInfo.
	/// </summary>
	public class FroiPreparerInfo
	{
		public FroiPreparerInfo(string userId,string connectionString, int p_iClientId)
		{
			m_userId=userId;
			m_connectionString=connectionString;
            m_iClientId = p_iClientId;
			
		}
	    private enum FroiOptions
		{
			iNoFieldData,iNoFROIOptions,iFROIOptions,iNoRecord
		}
		private readonly string m_userId;
		private readonly string m_connectionString;
        private readonly int m_iClientId = 0;

		public int ISkipPrompt
		{
			get;
			set;
		}

		public XmlDocument Get(XmlDocument p_objXmlDocument)
		{
			try
			{
				XmlDocument xml = GetUserPref();
				XmlNode node = xml.SelectSingleNode("//FROIOptions");
				if ( node != null )
				{
					p_objXmlDocument.SelectSingleNode("//FROIPreparer/preparerPhone").InnerText	=	node.Attributes.GetNamedItem("phone").InnerText;
					p_objXmlDocument.SelectSingleNode("//FROIPreparer/preparerName").InnerText	=	node.Attributes.GetNamedItem("name").InnerText;
					p_objXmlDocument.SelectSingleNode("//FROIPreparer/preparerTitle").InnerText	=	node.Attributes.GetNamedItem("title").InnerText;
					p_objXmlDocument.SelectSingleNode("//FROIPreparer/rememberInfo").InnerText	=	node.Attributes.GetNamedItem("skipprompt").InnerText;
				}
				return p_objXmlDocument;
			}
			catch (RMAppException)
            {
                throw;
            }
			catch (Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("FROIPreparerInfo.Get.Error", m_iClientId), p_objEx);
			}

		}

		private XmlDocument GetUserPref()
		{
			XmlDocument xml  = new XmlDocument();
            try
            {
				string sTemp;
				ISkipPrompt = 0;
				string sXMLText = string.Empty;
				switch (XMLExists(ref sXMLText))
				{
					case FroiOptions.iNoFieldData:
					{
						break;
					}
					case FroiOptions.iFROIOptions:
					{
						xml = new XmlDocument();
						xml.LoadXml( sXMLText );
                            XmlNode node = xml.SelectSingleNode("//FROIOptions");
                            if ( node != null )
						{
							sTemp =	node.Attributes.GetNamedItem("skipprompt").InnerText.Trim();
							if( sTemp == "")
							{
								ISkipPrompt = -2;
							}
							else
							{
								ISkipPrompt = Conversion.ConvertStrToInteger( node.Attributes.GetNamedItem("skipprompt").InnerText);
							}
						}
						break;
					}
					case FroiOptions.iNoFROIOptions:
					{
						break;
					}
					default:
					{
						break;
					}	
				}
				return xml;
			
			}
			catch (RMAppException)
            {
                throw;
            }
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("FROIPreparerInfo.Get.Error", m_iClientId),p_objEx);
			}
		}

		private FroiPreparerInfo.FroiOptions XMLExists(ref string sXMLText)
		{
			StringBuilder strSQL = new StringBuilder();
			Dictionary<string, object> dictParams = new Dictionary<string, object>();
			try
			{
				bool bRecords = false;
				strSQL.Append("SELECT PREF_XML FROM USER_PREF_XML WHERE USER_ID = ~USER_ID~");
				dictParams.Add("USER_ID", m_userId);
				using (DbReader objReader = DbFactory.ExecuteReader(m_connectionString, strSQL.ToString(), dictParams))
				{
					if (objReader != null && objReader.Read())
					{
						bRecords = true;
						sXMLText += objReader.GetValue(0).ToString();
					}
				}
				if (!bRecords) return FroiOptions.iNoRecord;

                if (sXMLText == "")
				{
					return FroiOptions.iNoFieldData;
				}
							
				if ( sXMLText.ToUpper().IndexOf("FroiOptions".ToUpper())!=-1)
				{
					return FroiOptions.iFROIOptions;
				}
				else
					return FroiOptions.iNoFROIOptions;
			}
			catch (RMAppException)
            {
                throw;
            }
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("JurisPreparerInfo.XMLExists.Error", m_iClientId), p_objEx);
			}
		}
	
		public bool Save(XmlDocument p_objXmlDocument)
		{
			string sName = string.Empty;
			string sTitle = string.Empty;
			string sPhone = string.Empty;
			string sRememberInfo = string.Empty;
            string sSQL ="";
			DbConnection objConn = null;																				
			try
			{
				XmlNode objNode = p_objXmlDocument.SelectSingleNode("//FROIPreparer/preparerName");
                if (objNode != null && objNode.InnerText != null)
                    sName = objNode.InnerText;

                objNode =p_objXmlDocument.SelectSingleNode("//FROIPreparer/preparerTitle");
                if (objNode != null && objNode.InnerText != null)
                    sTitle = objNode.InnerText;

                objNode = p_objXmlDocument.SelectSingleNode("//FROIPreparer/preparerPhone");
                if (objNode != null && objNode.InnerText != null)
                    sPhone = objNode.InnerText;

                objNode = p_objXmlDocument.SelectSingleNode("//FROIPreparer/rememberInfo");  
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
						sRememberInfo=objNode.InnerText;
					if (sRememberInfo == "")
						sRememberInfo = "0";
				}
				string sXml=string.Empty;
				XmlDocument xml = new XmlDocument();
				
                objConn = DbFactory.GetDbConnection(m_connectionString);
                objConn.Open();
				DbCommand objCommand = objConn.CreateCommand();
				DbParameter objParam = objCommand.CreateParameter();
                objParam.Direction = ParameterDirection.Input;
                objParam.ParameterName = "XML";
                objParam.SourceColumn = "PREF_XML";
				switch ( XMLExists(ref sXml))
				{
					case FroiOptions.iNoFROIOptions:
					{
						xml.LoadXml(sXml);						
						XmlElement objElem=xml.CreateElement("FROIOptions");							
						objElem.Attributes.Append(xml.CreateAttribute("phone"));
						objElem.Attributes.Append(xml.CreateAttribute("name"));
						objElem.Attributes.Append(xml.CreateAttribute("title"));
						objElem.Attributes.Append(xml.CreateAttribute("skipprompt"));
						objElem.Attributes.GetNamedItem("phone").InnerText=	sPhone;
						objElem.Attributes.GetNamedItem("name").InnerText=	sName;
						objElem.Attributes.GetNamedItem("title").InnerText=	sTitle;
						objElem.Attributes.GetNamedItem("skipprompt").InnerText = sRememberInfo;
						xml.SelectSingleNode("//setting").AppendChild(objElem);							
                        objParam.Value = xml.InnerXml;
                        sSQL = "UPDATE USER_PREF_XML SET PREF_XML=~XML~ WHERE USER_ID = " + m_userId;
						break;
					}
					case FroiOptions.iFROIOptions:
					{
						
						xml.LoadXml(sXml);						
						XmlElement objElem = (XmlElement) xml.SelectSingleNode("//FROIOptions");
						objElem.Attributes.GetNamedItem("phone").InnerText=	sPhone;
						objElem.Attributes.GetNamedItem("name").InnerText=	sName;
						objElem.Attributes.GetNamedItem("title").InnerText=	sTitle;
						objElem.Attributes.GetNamedItem("skipprompt").InnerText = sRememberInfo;
                        objParam.Value = xml.OuterXml;
                        sSQL = "UPDATE USER_PREF_XML SET PREF_XML=~XML~ WHERE USER_ID = " + m_userId;
						break;						
					}
					case FroiOptions.iNoFieldData:
					{
						sXml = CreateUserPrefXmlFroiPreparer(sPhone,sRememberInfo,sTitle,sName).OuterXml;
                        objParam.Value = sXml;
                        sSQL = "UPDATE USER_PREF_XML SET PREF_XML=~XML~  WHERE USER_ID = " + m_userId;
						break;
					}
					case FroiOptions.iNoRecord:
					{
						sXml = CreateUserPrefXmlFroiPreparer(sPhone,sRememberInfo,sTitle,sName).OuterXml;
                        objParam.Value = sXml;
						sSQL = "INSERT INTO USER_PREF_XML(PREF_XML,USER_ID) VALUES( ~XML~,"+ m_userId +")";
						break;
					}
				}
			                
                objCommand.Parameters.Add(objParam);
				objCommand.CommandText=sSQL;
				objCommand.ExecuteNonQuery();
			}
			catch (RMAppException)
            {
                throw;
            }
			catch (Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("FROIPreparerInfo.Save.Error", m_iClientId), p_objEx);
			}
			finally
			{
                if(objConn != null)
				    objConn.Dispose();      
			}
			return true;
		}

		/// <summary>
		/// Used to create the user pref xml for froi preparer
		/// </summary>
		/// <param name="sPhone">phone num of preparer</param>
		/// <param name="sRememberInfo">Checkbox on UI for prompt</param>
		/// <param name="sTitle">title of preparer</param>
		/// <param name="sName">name of preparer</param>
		/// <returns>Xmldocument containing the structure for preparer</returns>
		private XmlDocument CreateUserPrefXmlFroiPreparer(string sPhone,string sRememberInfo,string sTitle,string sName)
		{
			XmlDocument xml = new XmlDocument();
			XmlNode rootNode = xml.CreateElement("setting");
			XmlNode childNode = xml.CreateElement("FROIOptions");
			childNode.Attributes.Append(xml.CreateAttribute("phone"));
			childNode.Attributes.Append(xml.CreateAttribute("name"));
			childNode.Attributes.Append(xml.CreateAttribute("title"));
			childNode.Attributes.Append(xml.CreateAttribute("skipprompt"));						
			childNode.Attributes.GetNamedItem("phone").InnerText=	sPhone;
			childNode.Attributes.GetNamedItem("name").InnerText=	sName;
			childNode.Attributes.GetNamedItem("title").InnerText=	sTitle;
			childNode.Attributes.GetNamedItem("skipprompt").InnerText = sRememberInfo;
			rootNode.AppendChild(childNode);
			xml.InnerXml = rootNode.OuterXml;
			return xml;
		}

	}
}
