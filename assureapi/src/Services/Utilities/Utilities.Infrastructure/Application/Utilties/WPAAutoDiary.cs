using System;
using Microsoft.Extensions.Configuration;
using Claims.Db; 
using System.Xml; 
using Claims.ExceptionTypes; 
using Claims.Common;
using Claims.Models;
using Claims.Security;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Purpose :   WPA Auto Diary Setup List Form 
	/// </summary>
	public class WpaAutoDiary : UtilitiesUIListBase 
	{
		/// <summary>
		/// String array for database field mapping
		/// </summary>
		private readonly string[,] arrFields = {
			{"AutoName","AUTO_NAME"}
			};
        private readonly int m_iClientId = 0;
		/// <summary>
		/// Default constructor with connection string
		/// </summary>
		/// <param name="p_sConnString">Connection String</param>
        public WpaAutoDiary(string p_sConnString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
		{
            m_iClientId = p_iClientId;
			ConnectString = p_sConnString;
			this.Initialize(); 
		}

		/// <summary>
		/// Initialize private variables and properties
		/// </summary>
		new private void Initialize()
		{
			TableName = "WPA_AUTO_SET";
			KeyField = "AUTO_ROW_ID";
			RadioName = "WPAAutoDiariesList";
			WhereClause = "1=1";
			base.InitFields(arrFields);
			base.Initialize();
		}

		/// <summary>
		/// Retrieves the data for the WPA Auto Diary Setup
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document</param>
		/// <returns>Output xml document with data</returns>
		public XmlDocument Get(XmlDocument p_objXmlDocument)
		{
			try
			{
				XMLDoc = p_objXmlDocument;
                if (XMLDoc.SelectSingleNode("//WPAAutoDiariesList//listhead//PageNo") != null)
                {
                    base.pageSize = Conversion.ConvertObjToInt(XMLDoc.SelectSingleNode("//WPAAutoDiariesList//listhead//PageSize").InnerText, m_iClientId);
                    base.start = Conversion.ConvertObjToInt(XMLDoc.SelectSingleNode("//WPAAutoDiariesList//listhead//PageNo").InnerText, m_iClientId);
                    base.viewType = Conversion.ConvertObjToStr(XMLDoc.SelectSingleNode("//WPAAutoDiariesList//listhead//ViewType").InnerText);
                }
                base.Get();
				return XMLDoc; 
			}
			catch(Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("WPAAutoDiary.Get.Err", m_iClientId), p_objEx);
			}
		}

		/// <summary>
		/// Deletes a particular Auto Diary Definition
		/// </summary>
		/// <returns>Returns the list</returns>
		public void Delete(int AutoDiaryId)
		{
			int iAutoId=0;
			DbConnection objConn = null;
			DbTransaction objTran=null;
			DbCommand objCommand;
			try
			{
				iAutoId = AutoDiaryId;
					if(iAutoId>0)
					{						
						objConn = DbFactory.GetDbConnection(base.ConnectString);
						objConn.Open();
						objCommand=objConn.CreateCommand();
						objTran=objConn.BeginTransaction();
						objCommand.Transaction=objTran;

						objCommand.CommandText = "DELETE FROM WPA_AUTO_FILTER WHERE AUTO_ID = " + iAutoId;
						objCommand.ExecuteNonQuery();

						objCommand.CommandText = "DELETE FROM WPA_AUTO_ACT WHERE AUTO_ID = " + iAutoId; 
						objCommand.ExecuteNonQuery();

						objCommand.CommandText = "DELETE FROM WPA_AUTO_USER WHERE AUTO_ID = " + iAutoId; 
						objCommand.ExecuteNonQuery();

						objCommand.CommandText = "DELETE FROM WPA_AUTO_SET WHERE AUTO_ROW_ID = " + iAutoId;
						objCommand.ExecuteNonQuery();
				
						objTran.Commit();
					}

			}
			catch(Exception p_objEx)
			{
				if(objTran!=null)
					objTran.Rollback();
                throw new RMAppException(Globalization.GetString("WPAAutoDiary.Delete.Err", m_iClientId), p_objEx);
			}
			finally
			{
				if(objConn != null)
				{
					objConn.Dispose();
				}
				if (objTran!=null)
				{
					objTran.Dispose();
				}
			}
		}
	}
}