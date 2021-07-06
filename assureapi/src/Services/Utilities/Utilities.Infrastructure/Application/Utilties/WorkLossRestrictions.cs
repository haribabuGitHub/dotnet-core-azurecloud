using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Settings;
using Claims.Models;
using Claims.Security;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   Safeway - Implements the WorkLossRestrictions form
    /// </summary>
    public class WorkLossRestrictions : UtilitiesUIListBase
    {

        /// <summary>
        /// Database field array
        /// </summary>
        private readonly string[,] arrFields = {
			{"RecordType","WRKLOS_RSTRCT_CODE"},
			{"TransTypeCode","TRANS_TYPE_CODE"},
			{"LOBId","LINE_OF_BUS_CODE"}		
									  };

        private readonly int  m_iClientId = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        
        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="p_sConnString">Input connection string</param>
        public WorkLossRestrictions(string p_sConnString,int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
        {
            m_iClientId = p_iClientId;
            ConnectString = p_sConnString;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }

        /// <summary>
        /// Initialize the variables
        /// </summary>
        new private void Initialize()
        {
            base.TableName = "LT_RST_DAYS_MAP";
            base.KeyField = "WRKLOS_ROWID";
            base.RadioName = "WorkLossRestrictionList";
            base.WhereClause = "1=1";
            base.OrderByClause = "WRKLOS_ROWID";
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
            XmlNodeList objNodList = null;
            XmlNode objNode = null;
            SysSettings objSettings = null;
            XmlElement objLstRow = null;
            XmlElement objRowTxt = null;
            try
            {
                objSettings = new SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);
          
                XMLDoc = p_objXmlDocument;
                base.Get();
                objNode = p_objXmlDocument.SelectSingleNode("//WorkLossRestrictionList");
                if(objNode.ChildNodes.Item(1) != null) 
                    objNodList = objNode.ChildNodes.Item(1).ChildNodes;
                objLstRow = p_objXmlDocument.CreateElement("Settingrow");     
                 if (objNodList != null)
                 {
                     objRowTxt = p_objXmlDocument.CreateElement(objNodList[0].Name);
                     objLstRow.AppendChild(objRowTxt);
                 }
                objNode.AppendChild((XmlNode)objLstRow);
              
                objNodLst = p_objXmlDocument.GetElementsByTagName("rowtext");
                foreach (XmlElement objElm in objNodLst)
                {
                    objElm.SetAttribute("title", UTILITY.GetCode(objElm.GetAttribute("title"), base.ConnectString, m_iClientId, configKeys, connectionStrings));
                }
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("WorkLossRestrictions.Get.Err",m_iClientId), p_objEx);
            }
            finally
            {
                objNodLst = null;
            }
        }
    }
}