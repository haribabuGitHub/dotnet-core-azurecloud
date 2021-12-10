using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Security;
using System;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;
using System.Linq;
using System.Xml;
using Claims.Models;
using System.Collections.Generic;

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
        private readonly string[,] arrFields = {
            {"RowId", "CHKSTBTXT_ROW_ID"},
            {"StateId","STATE_ID"},
            {"TransTypeCode","TRANS_TYPE_CODE"},
            {"CheckStubText","CHECK_STUB_TEXT"}
                                      };

        #endregion

        private readonly int m_iClientId = 0;
        private readonly UserLogin m_UserLogin;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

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
            catch (RMAppException)
            {
                throw;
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
            catch (RMAppException)
            {
                throw;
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
            XmlNode objNode;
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
        }

        /// <summary>
        /// Saves the data to the database
        /// </summary>
        /// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
        /// <returns>True/False</returns>
        public XmlDocument Save(XmlDocument p_objXmlDocument)
        {
            XmlNodeList objXmlNodeList;
            XmlDocument p_objXmlOut;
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
                int sRowId = Conversion.ConvertStrToInteger(objRowIdNode.InnerText);

                this.DuplicateEntryCheck(s_StateList, s_TransTypeCodeList, sRowId);

                if (sRowId > 0)
                {
                    DbConnection objConn = DbFactory.GetDbConnection(this.ConnectString);
                    objConn.Open();
                    DbCommand objCommand = objConn.CreateCommand();
                    DbTransaction objTran = objConn.BeginTransaction();
                    objCommand.Transaction = objTran;
                    objCommand.CommandType = CommandType.Text;
                    objCommand.CommandText = " Delete from CHK_STUB_TEXT_MAP where CHKSTBTXT_ROW_ID =" + sRowId;
                    objCommand.ExecuteNonQuery();
                    objTran.Commit();
                    objConn.Dispose();
                }

                foreach (string State in s_StateList)
                {
                    foreach (string TransType in s_TransTypeCodeList)
                    {
                       

                        int iNextRowId = Claims.Common.Utilities.GetNextUID(this.ConnectString, "CHK_STUB_TEXT_MAP", m_iClientId);

                        DbWriter writer = DbFactory.GetDbWriter(this.ConnectString);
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
            catch (RMAppException)
            {
                throw;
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
            catch (RMAppException)
            {
                throw;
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

        /// <summary>
        /// DuplicateEntryCheck.
        /// /// </summary>
        /// <param name="s_StateList">s_StateList.</param>
        /// <param name="s_TransTypeCodeList">s_TransTypeCodeList.</param>
        /// <param name="sRowId">sRowId.</param>
        public void DuplicateEntryCheck(string[] s_StateList, string[] s_TransTypeCodeList, int sRowId)
        {
            List<Tuple<int, string, string >> dataList = new List<Tuple<int, string, string>>();
            using (DbReader reader = DbFactory.ExecuteReader(ConnectString, "SELECT * FROM CHK_STUB_TEXT_MAP"))
            {
                while (reader.Read())
                {
                    int row = reader.GetInt("CHKSTBTXT_ROW_ID");
                    string stateid = Conversion.ConvertObjToStr(reader.GetValue("STATE_ID"));
                    string transid = Conversion.ConvertObjToStr(reader.GetValue("TRANS_TYPE_CODE"));
                    Tuple<int, string, string> tuple = Tuple.Create(row, stateid, transid);
                    dataList.Add(tuple);
                }
            }
            foreach (string State in s_StateList)
            {
                foreach (string TransType in s_TransTypeCodeList)
                {
                    if (!(string.IsNullOrEmpty(State) || string.IsNullOrEmpty(TransType)))
                    {
                        var duplicateEntry = dataList.Where(rd => rd.Item2.Equals(State) && rd.Item3.Equals(TransType) && !rd.Item1.Equals(sRowId)).ToList();
                        if (duplicateEntry.Count > 0)
                        {
                           throw new RMAppException(Globalization.GetString("Checkstub.Duplicate.Error", m_iClientId));
                        }
                    }
                }
            }
        }
    }
}