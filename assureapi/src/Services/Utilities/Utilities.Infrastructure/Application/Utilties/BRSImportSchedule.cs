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
	public class BrsImportSchedule 
	{

		/// <summary>
		/// File output path
		/// </summary>
	private	readonly string m_strBRSSourcePath ;

	private	readonly string  m_strBRSTargetPath;
		public readonly int m_iClientId;

		/// <summary>
		/// Xml document input
		/// </summary>
	private	readonly XmlDocument m_objXmlDoc=null;


        private readonly NameValueCollection m_RMUtilSettings = null;

        private public readonly NameValueCollection m_BRSSettings = null;

		/// <summary>
		/// IConfiguration Service
		/// </summary>
	private	readonly IConfiguration localConfig;

		/// <summary>
		/// Connection String List property
		/// </summary>
	private	readonly ConnectionStrings connectionStrings;

		///<summary>
		///Static Variable to handle exception in fee import thread.
		///</summary>

      
        private readonly bool bCloudDeployed = false;
		public  readonly string m_sConnStr;
	private	readonly bool bIsSucess = false;

        private readonly string m_sUserName = string.Empty;

        private readonly string m_sDataSource = string.Empty;

        public string SInpPath { get; set; }

        public string StrBRSSourcePath => m_strBRSSourcePath;

		public string StrBRSTargetPath => m_strBRSTargetPath;

		public XmlDocument ObjXmlDoc => m_objXmlDoc;

		public NameValueCollection RMUtilSettings => m_RMUtilSettings;

		public IConfiguration LocalConfig => localConfig;

		public ConnectionStrings ConnectionStrings => connectionStrings;

		public bool BCloudDeployed => bCloudDeployed;

		public bool BIsSucess => bIsSucess;

		public string SUserName => m_sUserName;

		public string SDataSource => m_sDataSource;

		/// <summary>
		/// Default constructor
		/// </summary>
		/// <param name="p_sConnStr">Connection String</param>
		/// <param name="p_objXmlDoc">xml document</param>
		public BrsImportSchedule(string p_sConnStr, XmlDocument p_objXmlDoc, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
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
            SInpPath = m_BRSSettings["ImportFeeSchedulePath"];
		}

        public BrsImportSchedule(string p_sConnStr, XmlDocument p_objXmlDoc, int p_iClientId, string p_sUserName, string p_sDataSource, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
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
            SInpPath = m_BRSSettings["ImportFeeSchedulePath"];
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
	}
}
