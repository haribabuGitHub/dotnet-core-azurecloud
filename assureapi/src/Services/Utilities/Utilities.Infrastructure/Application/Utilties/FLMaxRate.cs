using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Models;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    ///<summary>
    ///Purpose :   This class Creates, Edits Max Rate information.
    /// </summary>
    public class FLMaxRate : UtilitiesUIBase
    {

        #region Private Variables
        /// <summary>
        /// <summary>
        ///  Fields mapping with Database fields
        /// </summary>
        private readonly string[,] arrFields = {
		{"Year", "MAX_YEAR_TEXT"},
		{"MaxRate", "MAX_RATE_AMT"},
        {"MaxRateId","MAX_WC_RATE_ID"}
									  };

        /// <summary>
        /// Connection string
        /// </summary>
        private readonly string m_sConnectionString;
        /// <summary>
        /// Xml document object
        /// </summary>
        private XmlDocument m_objXMLDocument = null;

        private readonly int m_iClientId = 0;

        /// <summary>
        /// Key field value
        /// </summary>
        public new string KeyFieldValue
        {
            get
            {
                return Conversion.ConvertObjToStr(base.KeyFieldValue);
            }
        }
        #endregion

        #region Constructor
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_sConnString">Connection string</param>
        public FLMaxRate(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
        {
            try
            {
                ConnectString = p_sConnString;
                m_iClientId = p_iClientId;
                m_sConnectionString = p_sConnString;
                this.Initialize();
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FLMaxRate.Constructor.Error", m_iClientId), p_objEx);
            }

        }
        /// <summary>
        /// Overloaded constructor
        /// </summary>
        /// <param name="p_sLoginName">Login Name</param>
        /// <param name="p_sConnectionString">Connection String</param>
        public FLMaxRate(string p_sLoginName, string p_sConnectionString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnectionString, p_iClientId, configJson, ConnectionStringKeys)
        {
            try
            {
                ConnectString = p_sConnectionString;
                m_iClientId = p_iClientId;
                m_sConnectionString = p_sConnectionString;
                this.Initialize();
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FLMaxRate.Constructor.Error", m_iClientId), p_objEx);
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
            try
            {
                XMLDoc = p_objXmlDocument;
                base.Get();
                XmlNode objNode = p_objXmlDocument.SelectSingleNode("//control[@name='Year']");
                string sValue;
                if (objNode != null && objNode.InnerText != null)
                {
                    sValue = objNode.InnerText;
                    ((XmlElement)objNode).SetAttribute("value", sValue);
                }
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='MaxRate']");
                if (objNode != null && objNode.InnerText != null)
                {
                    sValue = objNode.InnerText;
                    ((XmlElement)objNode).SetAttribute("value", sValue);
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FLMaxRate.Get.Error", m_iClientId), p_objEx);
            }
            return XMLDoc;
        }

        /// <summary>
        /// Saves the data to the database
        /// </summary>
        /// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
        /// <returns>True/False</returns>
        public bool Save(XmlDocument p_objXmlDocument)
        {
            System.Collections.Generic.Dictionary<string, string> dictParams = new System.Collections.Generic.Dictionary<string, string>();
            try
            {
                System.Text.StringBuilder sbSQL = new System.Text.StringBuilder();
                XMLDoc = p_objXmlDocument;
                m_objXMLDocument = p_objXmlDocument;
                DbReader objReader;
                if (m_objXMLDocument.SelectSingleNode("//control[@name='MaxRateId']").InnerText.Trim() == "-1")
                {
                    sbSQL.Append(string.Format("SELECT * FROM WC_MAX_RATE_CALC WHERE MAX_YEAR_TEXT ={0} ", "~MAX_YEAR_TEXT~"));
                    dictParams.Add("MAX_YEAR_TEXT", m_objXMLDocument.SelectSingleNode("//control[@name='Year']").InnerText.Trim());
                    objReader = DbFactory.ExecuteReader(m_sConnectionString, sbSQL.ToString(), dictParams);
                    if (objReader.Read())
                    {
                        throw new RMAppException(Globalization.GetString("FLMaxRate.Same.Year.Error", m_iClientId));
                    }
                }
                else
                {
                    sbSQL.Append(string.Format("SELECT * FROM WC_MAX_RATE_CALC WHERE MAX_YEAR_TEXT ={0}  AND MAX_WC_RATE_ID <> {1}", "~MAX_YEAR_TEXT~", "~MAX_WC_RATE_ID~"));
                    dictParams.Add("MAX_YEAR_TEXT", m_objXMLDocument.SelectSingleNode("//control[@name='Year']").InnerText.Trim());
                    dictParams.Add("MAX_WC_RATE_ID", m_objXMLDocument.SelectSingleNode("//control[@name='MaxRateId']").InnerText.Trim());
                    objReader = DbFactory.ExecuteReader(m_sConnectionString, sbSQL.ToString(), dictParams);
                    if (objReader.Read())
                    {
                        throw new RMAppException(Globalization.GetString("FLMaxRate.Same.Year.Error", m_iClientId));
                    }
                }
                base.Save();
                bool bReturnValue = true;
                return bReturnValue;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FLMaxRate.Save.Error", m_iClientId), p_objEx);
            }

        }
        #endregion

        #region Private Functions
        new private void Initialize()
        {
            try
            {
                TableName = "WC_MAX_RATE_CALC";
                KeyField = "MAX_WC_RATE_ID";
                base.InitFields(arrFields);
                base.Initialize();
            }

            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FLMaxRate.Initialize.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Deletes the MaxRate information
        /// </summary>
        /// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
        /// <returns>True/False</returns>
        public bool Delete(XmlDocument p_objXmlDocument)
        {
            try
            {
                XMLDoc = p_objXmlDocument;
                base.Delete();
                bool bReturnValue = true;
                return bReturnValue;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FLMaxRate.Delete.Error", m_iClientId), p_objEx);
            }
        }
        #endregion
    }
}
