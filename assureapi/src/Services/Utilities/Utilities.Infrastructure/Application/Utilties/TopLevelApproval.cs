using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.ExceptionTypes;
using Claims.Common;
using Claims.Settings;
using System.Text;
using Claims.Models;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Purpose :   This class Fetches TopLevelApproval Data.
	/// </summary>
	public class TopLevelApproval:UtilitiesMultiBase 
	{	
		/// <summary>
		/// User ID
		/// </summary>
		private readonly int m_iUserId = 0;
		public int MIUserId { get { return m_iUserId; } }

		/// <summary>
		/// DSN ID
		/// </summary>
		private readonly int m_iDSNId = 0;
		public int MIDSNId { get { return m_iDSNId; } }




		private int m_iClientId = 0;

		/// <summary>
		/// String array for Base Class field mapping
		/// </summary>
		private string[,] arrFields = {										 
			{"GCLOB", "LOB_CODE"},
			{"GCUserName","USER_ID"},
			{"GCReserveMax","RESERVE_MAX"},
			{"GCPaymentMax","PAYMENT_MAX"},
            {"GCClaimIncurredMax","CLAIM_INCURRED_MAX"},
			{"VALOB", "LOB_CODE"},
			{"VAUserName","USER_ID"},
			{"VAReserveMax","RESERVE_MAX"},
			{"VAPaymentMax","PAYMENT_MAX"},
            {"VAClaimIncurredMax","CLAIM_INCURRED_MAX"},
			{"WCLOB", "LOB_CODE"},
			{"WCUserName","USER_ID"},
			{"WCReserveMax","RESERVE_MAX"},
			{"WCPaymentMax","PAYMENT_MAX"},
            {"WCClaimIncurredMax","CLAIM_INCURRED_MAX"},
			{"STDLOB", "LOB_CODE"},
			{"STDUserName","USER_ID"},
			{"STDReserveMax","RESERVE_MAX"},
			{"STDPaymentMax","PAYMENT_MAX"},
            {"STDClaimIncurredMax","CLAIM_INCURRED_MAX"},
            
            {"PCLOB", "LOB_CODE"},
			{"PCUserName","USER_ID"},
			{"PCReserveMax","RESERVE_MAX"},
			{"PCPaymentMax","PAYMENT_MAX"},
            
            {"HCLOB", "LOB_CODE"},
			{"HCUserName","USER_ID"},
			{"HCReserveMax","RESERVE_MAX"},
			{"HCPaymentMax","PAYMENT_MAX"},
			{"PCClaimIncurredMax","CLAIM_INCURRED_MAX"},
            {"HCClaimIncurredMax","CLAIM_INCURRED_MAX"},
			{"TLLOB", "LOB_CODE"},
			{"TLUserName","USER_ID"}
									  };

		/// <summary>
		/// String array for Base Class Key fields field mapping
		/// </summary>
		private string[,] arrKeyFields = {										 
			{"241", "GCUserName,GCLOB,GCPaymentMax,GCReserveMax,GCClaimIncurredMax"},
			{"242", "VAUserName,VALOB,VAPaymentMax,VAReserveMax,VAClaimIncurredMax" },
			{"243", "WCUserName,WCLOB,WCPaymentMax,WCReserveMax,WCClaimIncurredMax"},
			{"844", "STDUserName,STDLOB,STDPaymentMax,STDReserveMax,STDClaimIncurredMax"},
             
			{"847", "HCUserName,HCLOB,HCPaymentMax,HCReserveMax,HCClaimIncurredMax"},
            {"845", "PCUserName,PCLOB,PCPaymentMax,PCReserveMax,PCClaimIncurredMax"},
			{"-1", "TLLOB,TLUserName"}
			};

		
		/// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

		/// <summary>
		/// Connection String List property
		/// </summary>
		private ConnectionStrings connectionStrings;

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="p_sConnString"></param>
		public TopLevelApproval(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
		{
            m_iClientId = p_iClientId;
			ConnectString = p_sConnString;
			configKeys = configJson;
			connectionStrings = ConnectionStringKeys;
			this.Initialize(); 
		}

		/// <summary>
		/// Overloaded constructor
		/// </summary>
		/// <param name="p_sUserId">UserId</param>
		/// <param name="p_sDSNId">DsnId</param>
		/// <param name="p_sConnectionString">Connection String</param>
        public TopLevelApproval(int p_iUserId, int p_iDSNId, string p_sConnectionString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnectionString, p_iClientId, configJson, ConnectionStringKeys) 
		{
			try
			{
                m_iClientId = p_iClientId;
				m_iUserId = p_iUserId;
				m_iDSNId = p_iDSNId; 
				this.DsnId=p_iDSNId;
				ConnectString = p_sConnectionString;
				configKeys = configJson;
				connectionStrings = ConnectionStringKeys;
				this.Initialize(); 
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch(Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("TopLevelApproval.Constructor.Err", m_iClientId),p_objEx); 
			}
		}

        public TopLevelApproval(int p_iUserId, int p_iDSNId, string p_sConnectionString, string p_sUserName, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnectionString, p_sUserName, p_iClientId, configJson, ConnectionStringKeys)
        {
            try
            {
                m_iClientId = p_iClientId;
                m_iUserId = p_iUserId;
                m_iDSNId = p_iDSNId;
                this.DsnId = p_iDSNId;
                ConnectString = p_sConnectionString;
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
                throw new RMAppException(Globalization.GetString("TopLevelApproval.Constructor.Err", m_iClientId), p_objEx);
            }
        }

		/// <summary>
		/// Initialize
		/// </summary>
		new private void Initialize()
		{
			TableName = "LOB_SUP_APPROVAL";
			base.m_sKeyField = "LOB_CODE";
			base.InitFields(arrFields);
			base.InitKeyFields( arrKeyFields);
			base.Initialize();
		}

		/// <summary>
		/// Get the data for the TopLevelApproval form
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document with data structure</param>
		/// <returns>Xml document with data and the form structure</returns>
		public XmlDocument Get(XmlDocument p_objXmlDocument)
		{
            SysSettings objSettings = null;
            StringBuilder sbLOBSelection = null;
            StringBuilder sbLOBSelection2 = null; 
            XmlNode objXmlNode = null;
            try
            {
                XMLDoc = p_objXmlDocument;
                base.Get();

                objSettings = new SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);
                sbLOBSelection = new StringBuilder();
				GetFirst(objSettings, sbLOBSelection);
                if (!objSettings.UseVALOB)
                {
                    sbLOBSelection.Append("*VA");
                }
                if (!objSettings.UseWCLOB)
                {
                    sbLOBSelection.Append("*WC");
                }
                if (!objSettings.UseDILOB)
                {
                    sbLOBSelection.Append("*DI");
                }
                if (!objSettings.UsePCLOB)
                {
                    sbLOBSelection.Append("*PC");
                }

                if (!objSettings.UseHCLOB)
                {
                    sbLOBSelection.Append("*HC");
                }
                if (!objSettings.UseLCLOB)
                {
                    sbLOBSelection.Append("*LC");
                }

                objXmlNode = p_objXmlDocument.SelectSingleNode("//LOBsDeselectedInGenSysParms");
                LOBSelection(sbLOBSelection, objXmlNode);

                sbLOBSelection2 = new StringBuilder();
                if (objSettings.UseGCLOB)
                {
                    sbLOBSelection2.Append("GC");
                }
                if (objSettings.UseVALOB)
                {
                    sbLOBSelection2.Append("*VA");
                }
                if (objSettings.UseWCLOB)
                {
                    sbLOBSelection2.Append("*WC");
                }
                if (objSettings.UseDILOB)
                {
                    sbLOBSelection2.Append("*DI");
                }
                if (objSettings.UsePCLOB)
                {
                    sbLOBSelection2.Append("*PC");
                }

                if (objSettings.UseHCLOB)
                {
                    sbLOBSelection2.Append("*HC");
                }
                if (objSettings.UseLCLOB)
                {
                    sbLOBSelection2.Append("*LC");
                }

                objXmlNode = p_objXmlDocument.SelectSingleNode("//LOBselectedInGenSysParms");
                LOBSelection(sbLOBSelection2, objXmlNode);

                return p_objXmlDocument;
            }
            catch (RMAppException p_objRMExp)
			{
				throw p_objRMExp;
			}
			catch(Exception p_objExp)
			{
				throw new RMAppException(Globalization.GetString("TopLevelApproval.Get.Error", m_iClientId), p_objExp);   
			}
		}

        private static void GetFirst(SysSettings objSettings, StringBuilder sbLOBSelection)
        {
            if (!objSettings.UseGCLOB)
            {
                sbLOBSelection.Append("GC");
            }
        }

        private static void LOBSelection(StringBuilder Selection, XmlNode objXmlNode)
        {
            if (objXmlNode != null)
            {
                objXmlNode.InnerText = Selection.ToString();
            }
        }

        /// <summary>
        /// Saves the data in the Database
        /// </summary>
        /// <param name="p_objXmlDocument">XML Doc with Data</param>
        /// <returns>XMl Doc</returns>
        public XmlDocument Save(XmlDocument p_objXmlDocument)
		{
			try
			{
				XMLDoc = p_objXmlDocument;
				base.Save(true); 
				return XMLDoc;
			}
			catch(RMAppException p_objRMExp)
			{
				throw p_objRMExp;
			}
			catch(Exception p_objExp)
			{
				throw new RMAppException(Globalization.GetString("TopLevelApproval.Save.Error", m_iClientId), p_objExp);   
			}
		}
	}
}
