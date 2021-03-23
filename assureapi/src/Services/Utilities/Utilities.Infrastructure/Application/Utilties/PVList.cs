using System;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Collections;
using System.Xml;
using System.Text;
using Claims.Common; 
using Claims.Db;
using Claims.Security;
using Claims.ExceptionTypes;
using Claims.Models;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Purpose :   This class is responsible for showing the View listing
	/// </summary>
	public class PVList
	{
		#region Private variables
        private string m_netViewFormsConnString = "";
        private string s_DataSourceId = "";
		private string m_sConnectionString="";
        private int m_iClientId = 0; 
		#endregion

		#region Properties
		public string ConnectionString
		{
			set
			{
				m_sConnectionString=value;
			}	

		}

        
        public int ClientId
        {
            get
            {
                return m_iClientId;
            }
            set
            {
                m_iClientId = value;
            }
        }
        
		#endregion

		#region Constructor
		/// <summary>
		/// Constructor, initializes the variables to the default value
		/// </summary>
		/// <param name="p_sConnectionString">Connection string</param>
        public PVList(string p_sConnectionString, string p_sDSNId, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) 
		{
			m_sConnectionString = p_sConnectionString;
            m_iClientId = p_iClientId; 
			m_netViewFormsConnString = ConnectionStringKeys.ViewDataSource;

			s_DataSourceId = p_sDSNId;
            
		}
		#endregion

		#region Public Functions
		
		/// <summary>
		/// Retrieves data to load on to the screen
		/// </summary>
		/// <returns>XmlDocument containing data to be shown on screen</returns>
		public XmlDocument Get(XmlDocument p_objXMLDocument)
		{
			DbReader objReader=null;
			StringBuilder sbSql=null;
			XmlElement objSelectElement=null;
			XmlElement objRowTxt=null;
			XmlElement objLstRow = null;

			try
			{
				sbSql=new StringBuilder();
				sbSql.Append("SELECT * FROM NET_VIEWS WHERE DATA_SOURCE_ID='"+ s_DataSourceId +"'");
                objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString());

				objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//control[@name='ViewList']"); 
				objLstRow = p_objXMLDocument.CreateElement("listrow");
				
				while (objReader.Read())
				{	
					objRowTxt = p_objXMLDocument.CreateElement("rowtext");
					objRowTxt.SetAttribute("type" , "radio");
					objRowTxt.SetAttribute("value",Conversion.ConvertObjToStr(objReader.GetValue("VIEW_ID")));
					objRowTxt.SetAttribute("title",Conversion.ConvertObjToStr(objReader.GetValue("VIEW_NAME")));
					objRowTxt.SetAttribute("desc",Conversion.ConvertObjToStr(objReader.GetValue("VIEW_DESC")));
					objRowTxt.SetAttribute("name","radiolist");
					objLstRow.AppendChild(objRowTxt);
				}
				objSelectElement.AppendChild((XmlNode)objLstRow); 

				if (!objReader.IsClosed)
				{
					objReader.Close();
				}
				return p_objXMLDocument;
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("PVList.Get.Error", m_iClientId), p_objEx);
			}
			finally
			{				
                if (objReader != null)
                {
                    if (!objReader.IsClosed)
                    {
                        objReader.Close();
                    }
                    objReader.Dispose();
                }
				p_objXMLDocument=null;
				sbSql=null;
				objSelectElement=null;
				objRowTxt=null;
				objLstRow = null;
			}
		}
		#endregion
	}
}
