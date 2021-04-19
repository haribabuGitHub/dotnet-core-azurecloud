namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
	using Microsoft.Extensions.Configuration;
    using System.Collections.Specialized;
    using System.Xml;
    using Claims.Common;
    using Claims.Models;
    
    /// <summary>    
    //Import Schedule Form Implementation
    /// </summary>
    public class BRSImportSchedule:IDisposable 
	{
		/// <summary>
		/// Connection String variable
		/// </summary>
		private string m_sConnStr="";

		/// <summary>
		/// String file input path
		/// </summary>
		string m_sInpPath="";

		/// <summary>
		/// File output path
		/// </summary>
		string m_strBRSSourcePath = string.Empty, m_strBRSTargetPath = string.Empty;

		/// <summary>
		/// Xml document input
		/// </summary>
		XmlDocument m_objXmlDoc=null;

        int m_iClientId = 0;

        NameValueCollection m_RMUtilSettings = null;
        NameValueCollection m_BRSSettings = null;

		/// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration localConfig;

		/// <summary>
		/// Connection String List property
		/// </summary>
		private ConnectionStrings connectionStrings;

		///<summary>
		///Static Variable to handle exception in fee import thread.
		///</summary>
		private static string m_objEx = string.Empty;
       
        private static string m_filename = string.Empty;
        private static string m_source = string.Empty;
        bool bCloudDeployed = false;
        bool bIsSucess = false;
        string sUpdatedFilePath = string.Empty, sExt = string.Empty;
        string m_sUserName = string.Empty;
        string m_sDataSource = string.Empty;

        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="p_sConnStr">Connection String</param>
        /// <param name="p_objXmlDoc">xml document</param>
        public BRSImportSchedule(string p_sConnStr, XmlDocument p_objXmlDoc, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
			localConfig = configJson;
			connectionStrings = ConnectionStringKeys;
			bCloudDeployed = Conversion.CastToType<bool>(RMConfigurationManager.GetAppSetting(configJson, "CloudDeployed"), out bIsSucess);
            m_sConnStr = p_sConnStr;
            m_objXmlDoc = p_objXmlDoc;
			RMConfigurator objRMConfig = new RMConfigurator(configJson);
			m_strBRSSourcePath = RMConfigurator.CombineFilePath(objRMConfig.UserDataPath, "BRSSourceFolder");
            m_strBRSTargetPath = RMConfigurator.CombineFilePath(objRMConfig.UserDataPath, "BRSTargetFolder");
            m_iClientId = p_iClientId;
            m_RMUtilSettings = RMConfigurationManager.GetNameValueSectionSettings("RMUtilities", m_sConnStr, m_iClientId, configJson);
            m_BRSSettings = RMConfigurationManager.GetNameValueSectionSettings("BillingReviewSystem", m_sConnStr, m_iClientId, configJson);
            m_sInpPath = m_BRSSettings["ImportFeeSchedulePath"];
		}

        public BRSImportSchedule(string p_sConnStr, XmlDocument p_objXmlDoc, int p_iClientId, string p_sUserName, string p_sDataSource, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
			localConfig = configJson;
			bCloudDeployed = Conversion.CastToType<bool>(RMConfigurationManager.GetAppSetting(configJson, "CloudDeployed"), out bIsSucess);
            m_sConnStr = p_sConnStr;
			connectionStrings = ConnectionStringKeys;
            m_objXmlDoc = p_objXmlDoc;
			RMConfigurator objRMConfig = new RMConfigurator(configJson);
			m_strBRSSourcePath = RMConfigurator.CombineFilePath(objRMConfig.UserDataPath, "BRSSourceFolder");
            m_strBRSTargetPath = RMConfigurator.CombineFilePath(objRMConfig.UserDataPath, "BRSTargetFolder");
            m_iClientId = p_iClientId;
            m_RMUtilSettings = RMConfigurationManager.GetNameValueSectionSettings("RMUtilities", m_sConnStr, m_iClientId, configJson);
            m_BRSSettings = RMConfigurationManager.GetNameValueSectionSettings("BillingReviewSystem", m_sConnStr, m_iClientId, configJson);
            m_sInpPath = m_BRSSettings["ImportFeeSchedulePath"];
            m_sUserName = p_sUserName;
            m_sDataSource = p_sDataSource;
        }
                
		/// <summary>
		/// Main method for the Import of the schedule. Starts a new thread
		/// </summary>
		/// <returns>xml document with data</returns>
		[Obsolete("To Do : .Net Core Implementation")]
		public XmlDocument ImportSchedule()
		{
			XmlDocument objXmlDocument = null;
			return objXmlDocument;
		}

		[Obsolete("To Do : .Net Core Implementation")]
		public XmlDocument FileTranfer(string p_sXml, string sExt)
		{
			XmlDocument objXmlDocument = null;
			return objXmlDocument;
		}

		[Obsolete("To Do : .Net Core Implementation")]
		public void DeleteFiles()
		{ 
		
		}

		/// <summary>
		/// Public Dispose
		/// </summary>
		public void Dispose()
		{

		}
	}
}
