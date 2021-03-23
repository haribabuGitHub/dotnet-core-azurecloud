using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Security;
using System;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;
using System.Xml;
using Claims.Models;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose      : This class Creates, Edits, Fetches Claim Type information.
    /// </summary>
    public class CheckStubText : UtilitiesUIBase
    {
        #region Private variables
        /// <summary>
        /// Fields mapping with database fields
        /// </summary>
        private string[,] arrFields = {
			{"RowId", "CHKSTBTXT_ROW_ID"},
			{"StateId","STATE_ID"},
			{"TransTypeCode","TRANS_TYPE_CODE"},
			{"CheckStubText","CHECK_STUB_TEXT"}	
									  };
       
        #endregion

        private int m_iClientId = 0;
        private UserLogin m_UserLogin;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        #region Constructor
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_sConnString">Connection string</param>
        public CheckStubText(string p_sConnString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
        {
            try
            {
                ConnectString = p_sConnString;
                m_iClientId = p_iClientId;
                m_UserLogin = p_UserLogin;
                configKeys = configJson;
                connectionStrings = ConnectionStringKeys;
                this.Initialize();
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CheckStubText.Constructor.Error", m_iClientId), p_objEx);
            }
        }
        #endregion

        #region Private Functions
        new private void Initialize()
        {
            try
            {
                TableName = "CHK_STUB_TEXT_MAP";
                KeyField = "CHKSTBTXT_ROW_ID";
                base.InitFields(arrFields);
                base.Initialize();
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CheckStubText.Initialize.Error", m_iClientId), p_objEx);
            }
        }
        #endregion

        #region Public Functions
        
        /// <summary>
        /// Function Gets data to populate Screen
        /// </summary>
        /// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
        /// <returns>Xml containing the data to be populated on screen</returns>
        public XmlDocument Get(XmlDocument p_objXmlDocument)
        {
            XmlNode objNode = null;
            try
            {
                XMLDoc = p_objXmlDocument;

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                if (objNode.InnerText != null && !objNode.InnerText.Equals(""))
                    base.Get();
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CheckStubText.Get.Err", m_iClientId), p_objEx);
            }
            finally
            {
               			objNode = null;
            }
        }

        /// <summary>
        /// Saves the data to the database
        /// </summary>
        /// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
        /// <returns>True/False</returns>
        public XmlDocument Save(XmlDocument p_objXmlDocument)
        {
            XmlNodeList objXmlNodeList;
            DbConnection objConn = null;
            XmlDocument p_objXmlOut;
            int iNextRowId = 0;
             DbTransaction objTran = null;
            DbCommand objCommand = null;
            StringBuilder sbSQL = new StringBuilder();
            DbWriter writer = null;
            try
            {
                objXmlNodeList = p_objXmlDocument.GetElementsByTagName("control");
                XmlNode objStateNode = p_objXmlDocument.SelectSingleNode("//control[@name='States']");
                string s_State = objStateNode.Attributes["codeid"].Value;
                string[] s_StateList = s_State.Split(' ');

                XmlNode objTransTypeNode = p_objXmlDocument.SelectSingleNode("//control[@name='TransTypeCode']");
                string s_TransTypeCode = objTransTypeNode.Attributes["codeid"].Value;
                string[] s_TransTypeCodeList = s_TransTypeCode.Split(' ');

                XmlNode objCheckStubNode = p_objXmlDocument.SelectSingleNode("//control[@name='CheckStubText']");
                string s_CheckStubText = objCheckStubNode.InnerText;

                XmlNode objRowIdNode = p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                string sRowId = objRowIdNode.InnerText;

                foreach (string State in s_StateList)
                {
                    foreach (string TransType in s_TransTypeCodeList)
                    {
                        if (!String.IsNullOrEmpty(sRowId))
                        {
                            objConn = DbFactory.GetDbConnection(this.ConnectString);
                            objConn.Open();
                            objCommand = objConn.CreateCommand();
                            objTran = objConn.BeginTransaction();
                            objCommand.Transaction = objTran;
                            objCommand.CommandType = CommandType.Text;
                            objCommand.CommandText = " Delete from CHK_STUB_TEXT_MAP where CHKSTBTXT_ROW_ID =" + sRowId;
                            objCommand.ExecuteNonQuery();
                            objTran.Commit();
                            objConn.Dispose();

                        }
                        iNextRowId = Claims.Common.Utilities.GetNextUID(this.ConnectString, "CHK_STUB_TEXT_MAP", m_iClientId);
                        
                        writer = DbFactory.GetDbWriter(this.ConnectString);
                        writer.Tables.Add("CHK_STUB_TEXT_MAP");
                        writer.Fields.Add("CHKSTBTXT_ROW_ID", iNextRowId);
                        writer.Fields.Add("STATE_ID", (!string.IsNullOrEmpty(State) ? Conversion.ConvertStrToInteger(State) : 0));
                        writer.Fields.Add("TRANS_TYPE_CODE", (!string.IsNullOrEmpty(TransType) ? Conversion.ConvertStrToInteger(TransType) : 0));
                        writer.Fields.Add("CHECK_STUB_TEXT", s_CheckStubText);

                        writer.Execute();
                    }
                }
                CheckStubTexts objCheckStubtext = null;
                XmlDocument p_objXmlIn = GetXmlTemplate();
                objCheckStubtext = new CheckStubTexts(base.ConnectString, m_iClientId, m_UserLogin, configKeys, connectionStrings);
                p_objXmlOut = objCheckStubtext.Get(p_objXmlIn);
                return p_objXmlOut;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CheckStubText.Save.Error", m_iClientId), p_objEx);
            }

        }
        
        /// <summary>
        /// Deletes the Claim type inaanaation
        /// </summary>
        /// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
        /// <returns>True/False</returns>
        public XmlDocument Delete(XmlDocument p_objXmlDocument)
        {
            XMLDoc = p_objXmlDocument;
            XmlDocument p_objXmlOut;
            try
            {
                base.Delete();
                CheckStubTexts objCheckStubtext = null; 	
                XmlDocument p_objXmlIn = GetXmlTemplate();
                objCheckStubtext = new CheckStubTexts(base.ConnectString, m_iClientId, m_UserLogin, configKeys, connectionStrings);
                p_objXmlOut = objCheckStubtext.Get(p_objXmlIn);

                return p_objXmlOut;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CheckStubText.Delete.Error", m_iClientId), p_objEx);
            }
        }
        #endregion
        /// <summary>
        /// Generate the default template to get Check stub Text
        /// </summary>
        /// <param name="selectedRowId"></param>
        /// <returns></returns>
        private XmlDocument GetXmlTemplate()
        {
            StringBuilder sXml = new StringBuilder("<CheckStubTextMappingList><listhead>");
            sXml = sXml.Append("<StateId>State Id</StateId><TransTypeCode type='code'>Transaction Type</TransTypeCode><CheckStubText>Check Stub Text</CheckStubText><RowId>RowId");
            sXml = sXml.Append("</RowId>");
            sXml = sXml.Append("</listhead></CheckStubTextMappingList>");
            XmlDocument document = new XmlDocument();
            document.LoadXml(sXml.ToString());
            return document;
        }

    }
}

