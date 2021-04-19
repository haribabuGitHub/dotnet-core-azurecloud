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
    /// Purpose     :   Implements the CheckStubTexts form
    /// </summary>
    public class CheckStubTexts : UtilitiesUIListBase
    {
        int m_iClientId = 0;
        /// <summary>
        /// Database field array
        /// </summary>
        private string[,] arrFields = {
			{"StateId","STATE_ID"},
			{"TransTypeCode","TRANS_TYPE_CODE"},
			{"CheckStubText","CHECK_STUB_TEXT"}		
									  };

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="p_sConnString">Input connection string</param>
        public CheckStubTexts(string p_sConnString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
        {
            localConfig = configJson;
            ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }

        /// <summary>
        /// Initialize the variables
        /// </summary>
        new private void Initialize()
        {
            base.TableName = "CHK_STUB_TEXT_MAP ";
            base.KeyField = "CHKSTBTXT_ROW_ID";
            base.RadioName = "CheckStubTextMappingList";
            base.WhereClause = "";
            base.OrderByClause = "CHKSTBTXT_ROW_ID";
            base.InitFields(arrFields);
            base.Initialize();
        }

        /// <summary>
        /// Default get method.Returns the data for the form
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document with structure</param>
        /// <returns>Xml structure and output data</returns>
        public XmlDocument Get(XmlDocument p_objXmlDocument)
        {
            XmlNodeList objNodLst = null;
            LocalCache objCache = null;
            int iStateID = 0;
            XmlElement XmlStateId = null;
            
            try
            {
                XMLDoc = p_objXmlDocument;
                base.Get();
                objCache = new LocalCache(base.ConnectString,m_iClientId, localConfig, connectionStrings);
                objNodLst = p_objXmlDocument.GetElementsByTagName("listrow");
                foreach (XmlElement objElm in objNodLst)
                {
                    XmlStateId = (XmlElement)objElm.GetElementsByTagName("StateId")[0];
                   if (XmlStateId.InnerText != "")
                   {
                       iStateID = Convert.ToInt32(XmlStateId.InnerText);
                       XmlStateId.SetAttribute("codeid", XmlStateId.InnerText);
                       string p_SAbb = string.Empty;
                       string p_SAbb2 = string.Empty;
                       objCache.GetStateInfo(iStateID, ref p_SAbb, ref p_SAbb2);
                       XmlStateId.InnerText = p_SAbb + " " + p_SAbb2;
                   }
               }
               
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CheckStubTexts.Get.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNodLst = null;
            }
        }
    }
}