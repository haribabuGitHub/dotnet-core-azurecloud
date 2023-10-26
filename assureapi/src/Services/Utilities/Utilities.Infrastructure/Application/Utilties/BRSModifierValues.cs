using System;
using Microsoft.Extensions.Configuration;
using System.Xml; 
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Security;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Purpose :   Shows the Modifier Values List form
	/// </summary>
	public class BrsModifierValues:UtilitiesUIListBase 
	{
        private readonly int m_iClientId = 0;
		/// <summary>
		/// Private string variable for database field mapping
		/// </summary>
		private readonly string[,] arrFields = {
			{"RowId", "MODIFIER_ROW_ID"},
			{"ModifierCode","MODIFIER_CODE"},
			{"StartCPT","START_CPT"},
			{"EndCPT","END_CPT"},
			{"ModValue","MODIFIER_VALUE"},
			{"MaxRLV","MAX_RLV"}
			};

		/// <summary>
		/// Default constructor with connection string
		/// </summary>
		/// <param name="p_sConnString">Connection String</param>
		public BrsModifierValues(string p_sConnString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
		{
            m_iClientId = p_iClientId;
			base.ConnectString = p_sConnString;
			this.Initialize(); 
		}

		/// <summary>
		/// Initialize the variables and properties
		/// </summary>
		new private void Initialize()
		{
			base.TableName = "BRS_MOD_VALUES";
			base.KeyField = "MODIFIER_ROW_ID";
			base.RadioName = "BRSModifierValuesList";			
			base.WhereClause = "";
			base.OrderByClause = "";
			base.InitFields(arrFields);
			base.Initialize();
		}

		/// <summary>
		/// Retrieve the data for Modifier Values list
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document with xml structure</param>
		/// <returns>List data in the xml document format</returns>
		public XmlDocument Get(XmlDocument p_objXmlDocument)
		{
			XmlNode objNode;
			try
			{
				XMLDoc = p_objXmlDocument;
				objNode = p_objXmlDocument.SelectSingleNode("//tableid");
				string sTableId = objNode.InnerText;
                base.WhereClause = string.Format("FEETABLE_ID ={0}", "~sTableId~");
                base.dictParams.Add("sTableId", sTableId);
				base.Get();
                base.dictParams.Clear();
				return p_objXmlDocument;
			}
			catch(Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("BRSModifierValues.Get.Err", m_iClientId), p_objEx);
			}
		}
	}
}