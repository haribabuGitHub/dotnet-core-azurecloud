using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Common; 
using Claims.ExceptionTypes;
using Claims.Db;
using Claims.Models;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Purpose :   This class Creates, Edits, Fetches Claim Type information.
	/// </summary>
	public class ClaimTypeChangeOption:UtilitiesUIBase
	{
		#region Private variables
		/// <summary>
		/// Fields mapping with database fields
		/// </summary>
		private readonly string[,] arrFields = {
			{"RowId", "CLCHGOPT_ROW_ID"},
			{"Lob","LOB"},
			{"CurClaimType","SOURCE_CLAIM_TYPE"},
			{"NewClaimType","DEST_CLAIM_TYPE"},
			{"TrigType","TRIG_TRANS_TYPE"},
            {"IncSchChecks","INC_SCHEDULED_CHECKS"}
									  };
        readonly int m_iClientId = 0;
		#endregion

		#region Constructor
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="p_sConnString">Connection string</param>
        public ClaimTypeChangeOption(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys) 
		{
			try
			{
				ConnectString = p_sConnString;
				this.Initialize();
                m_iClientId = p_iClientId;
			}
			catch (RMAppException)
            {
                throw;
            }
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("ClaimTypeChangeOption.Constructor.Error", m_iClientId),p_objEx);
			}
		}
		#endregion

		#region Private Functions
		new private void Initialize()
		{
			try
			{
				TableName = "CL_CHG_OPTIONS";
				KeyField = "CLCHGOPT_ROW_ID";
				base.InitFields(arrFields);
				base.Initialize();
			}
			catch(RMAppException)
			{
				throw;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("ClaimTypeChangeOption.Initialize.Error", m_iClientId),p_objEx);
			}
		}
		#endregion
		
		#region Public Functions
		/// <summary>
		/// Gets the xml structure for the form
		/// </summary>
		/// <param name="p_objXMLDocument">Input xml document</param>
		/// <returns>xml structure</returns>
		public XmlDocument New(XmlDocument p_objXMLDocument)
		{
			try
			{
				return p_objXMLDocument; 
			}
			catch(RMAppException) { throw; }
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("ClaimTypeChangeOption.New.Error", m_iClientId),p_objEx);
			}
		}
		
		/// <summary>
		/// Function Gets data to populate Screen
		/// </summary>
		/// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
		/// <returns>Xml containing the data to be populated on screen</returns>
		public XmlDocument Get(XmlDocument p_objXmlDocument)
		{
            try
            {
				XMLDoc = p_objXmlDocument;

                XmlNode objNode = p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                if (objNode.InnerText!=null && !objNode.InnerText.Equals(""))
					base.Get();
				return p_objXmlDocument;
			}
			catch(Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("ClaimTypeChangeOptions.Get.Err", m_iClientId),p_objEx);
			}
		}

		/// <summary>
		/// Saves the data to the database
		/// </summary>
		/// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
		/// <returns>True/False</returns>
		public bool Save(XmlDocument p_objXmlDocument)
		{
            int iLobCode = 0;
            int iSourceClaimCode = 0;
            int iTrigTypeCode = 0;
			int rowId = 0;
            try
            {
				XMLDoc = p_objXmlDocument;
                XmlNode objXmlNode = p_objXmlDocument.SelectSingleNode("//control[@name='Lob']");
                if (objXmlNode != null && objXmlNode.Attributes["codeid"] != null)
                {
                    iLobCode = Convert.ToInt32(objXmlNode.Attributes["codeid"].Value);
                }
                objXmlNode = p_objXmlDocument.SelectSingleNode("//control[@name='CurClaimType']");
                if (objXmlNode != null && objXmlNode.Attributes["codeid"] != null)
                {
                    iSourceClaimCode = Convert.ToInt32(objXmlNode.Attributes["codeid"].Value);
                }
				objXmlNode = p_objXmlDocument.SelectSingleNode("//control[@name='TrigType']");
                if (objXmlNode != null && objXmlNode.Attributes["codeid"]!=null)
                {
                    iTrigTypeCode = Convert.ToInt32(objXmlNode.Attributes["codeid"].Value);
                }
                objXmlNode = p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                if (objXmlNode != null && objXmlNode.InnerText != string.Empty)
                {
                    rowId = Convert.ToInt32(objXmlNode.InnerText);
                }
                string sSql = "SELECT COUNT(*) FROM CL_CHG_OPTIONS WHERE LOB=" + iLobCode + "AND SOURCE_CLAIM_TYPE=" + iSourceClaimCode + "AND TRIG_TRANS_TYPE=" + iTrigTypeCode + "AND CLCHGOPT_ROW_ID!=" + rowId;
                DbConnection objConn = DbFactory.GetDbConnection(ConnectString);
                objConn.Open();
                int iRecord = Convert.ToInt32(objConn.ExecuteScalar(sSql));
                if (iRecord > 0)
                {
                    throw new RMAppException(Globalization.GetString("ClaimTypeChangeOption.Duplicate.Error", m_iClientId));
                }
				base.Save();
                bool bReturnValue = true;
                return bReturnValue;
			}
			catch(RMAppException) { throw; }
			catch (Exception p_objEx)
			{
               
                throw new RMAppException(Globalization.GetString("ClaimTypeChangeOption.Save.Error", m_iClientId), p_objEx);
               
			}
			
		} 
		
		/// <summary>
		/// Deletes the Claim type information
		/// </summary>
		/// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
		/// <returns>True/False</returns>
		public bool Delete(XmlDocument p_objXmlDocument)
		{
            XMLDoc = p_objXmlDocument;
			try
			{
				base.Delete();
                bool bReturnValue = true;
                return bReturnValue;
			}
			catch(RMAppException) 
			{ 
				throw;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("ClaimTypeChangeOption.Delete.Error", m_iClientId),p_objEx);
			}
		}
		#endregion
	
	}
}
