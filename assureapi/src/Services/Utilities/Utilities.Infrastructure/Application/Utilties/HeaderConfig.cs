
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Settings;
using System;using Microsoft.Extensions.Configuration;
using System.Text;
using System.Xml;
using Claims.Models;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   This class Create the configurable header details for diary, enhanced notes and payment history page.
    /// </summary>
    public class HeaderConfiguration 
    {
        /// <summary>
        /// Object to store Diary Configurations
        /// </summary>
        private HeaderConfig m_Headerconfig;
        private int m_iClientId = 0;
        internal struct HeaderConfig
        {
            //For Diary Configuration
            private bool m_Priority;
            private bool m_Text;
            private bool m_WorkActivity;
            private bool m_NotRoutable;
            private bool m_NotRollable;
            private bool m_Department;
            private bool m_Due;
            private bool m_AttachedRecord;
            private bool m_ClaimStatus;
            private bool m_Claimant;
            private bool m_AssignedUser; 
            private bool m_AssigningUser; 
            private string m_PriorityHeader;
            private string m_TextHeader;
            private string m_WorkActivityHeader;
            
            private string m_NotRoutableHeader;
            private string m_NotRollableHeader;
            private string m_DepartmentHeader;
            private string m_DueHeader;
            private string m_AttachedRecordHeader;
            private string m_ClaimStatusHeader;
            private string m_ClaimantHeader;
            private string m_AssignedUserHeader; 
            private string m_AssigningUserHeader; 
            
            private bool m_ParentRecord;
            private string m_ParentRecordHeader;

            internal bool Priority { get { return m_Priority; } set { m_Priority = value; } }
            internal bool Text { get { return m_Text; } set { m_Text = value; } }
            internal bool WorkActivity { get { return m_WorkActivity; } set { m_WorkActivity = value; } }
            
            internal bool NotRoutable { get { return m_NotRoutable; } set { m_NotRoutable = value; } }
            internal bool NotRollable { get { return m_NotRollable; } set { m_NotRollable = value; } }
            internal bool Department { get { return m_Department; } set { m_Department = value; } }
            internal bool Due { get { return m_Due; } set { m_Due = value; } }
            internal bool AttachedRecord { get { return m_AttachedRecord; } set { m_AttachedRecord = value; } }
            internal bool ClaimStatus { get { return m_ClaimStatus; } set { m_ClaimStatus = value; } }
            internal bool Claimant { get { return m_Claimant; } set { m_Claimant = value; } }
            internal string PriorityHeader { get { return m_PriorityHeader; } set { m_PriorityHeader = value; } }
            internal string TextHeader { get { return m_TextHeader; } set { m_TextHeader = value; } }
            internal string WorkActivityHeader { get { return m_WorkActivityHeader; } set { m_WorkActivityHeader = value; } }
            
            internal string NotRoutableHeader { get { return m_NotRoutableHeader; } set { m_NotRoutableHeader = value; } }
            internal string NotRollableHeader { get { return m_NotRollableHeader; } set { m_NotRollableHeader = value; } }
            internal string DepartmentHeader { get { return m_DepartmentHeader; } set { m_DepartmentHeader = value; } }
            internal string DueHeader { get { return m_DueHeader; } set { m_DueHeader = value; } }
            internal string AttachedRecordHeader { get { return m_AttachedRecordHeader; } set { m_AttachedRecordHeader = value; } }
            internal string ClaimStatusHeader { get { return m_ClaimStatusHeader; } set { m_ClaimStatusHeader = value; } }
            internal string ClaimantHeader { get { return m_ClaimantHeader; } set { m_ClaimantHeader = value; } }
            internal bool AssignedUser { get { return m_AssignedUser; } set { m_AssignedUser = value; } }
            internal bool AssigningUser { get { return m_AssigningUser; } set { m_AssigningUser = value; } }
            internal string AssignedUserHeader { get { return m_AssignedUserHeader; } set { m_AssignedUserHeader = value; } }
            internal string AssigningUserHeader { get { return m_AssigningUserHeader; } set { m_AssigningUserHeader = value; } }
            
            internal bool ParentRecord { get { return m_ParentRecord; } set { m_ParentRecord = value; } }
            internal string ParentRecordHeader { get { return m_ParentRecordHeader; } set { m_ParentRecordHeader = value; } }
            

            private bool m_Control;
            private bool m_Check;
            private bool m_TransDate;
            private bool m_Type;
            private bool m_Cleared;
            private bool m_Void;
            private bool m_StopPay;
            private bool m_Status;
            private bool m_StopPayStatus;
            private bool m_Payee;
            private bool m_CheckAmount;
            private bool m_FromDate;
            private bool m_ToDate;
            private bool m_Invoice;
            private bool m_TransactionType;
            private bool m_SplitAmount;
            private bool m_User;
            private bool m_UserName;
            private bool m_DistributionType;
            private bool m_CheckDate;
            private bool m_CombinedPay;
            private bool m_IsFirstFinal;
            private bool m_PolicyName;
            private bool m_CoverageType;
            private bool m_Unit;
            private bool m_LossType;
            private bool m_Offset;
            private bool m_CheckTotal;
			private bool m_PayToTheOrderOf;
            private bool m_TransHistClaimant;
            private bool m_VoidReason;
            private bool m_InvoiceAmount;
            private bool m_CheckMemo;
            private bool m_HoldReason;
            private bool m_OriginalPayeeName;
            private bool m_ReserveType;
            private bool m_ReserveSubType;
            private string m_ControlHeader;
            private string m_CheckHeader;
            private string m_TransDateHeader;
            private string m_TypeHeader;
            private string m_ClearedHeader;
            private string m_VoidHeader;
            private string m_StopPayHeader; 
            private string m_StatusHeader;
            private string m_StopPayStatusHeader;
            private string m_PayeeHeader;
            private string m_CheckAmountHeader;
            private string m_FromDateHeader;
            private string m_ToDateHeader;
            private string m_InvoiceHeader;
            private string m_TransactionTypeHeader;
            private string m_SplitAmountHeader;
            private string m_UserHeader;
            private string m_UserNameHeader;
            private string m_CheckDateHeader;
            private string m_CombinedPayHeader;
            private string m_DistributionTypeHeader;
            private string m_IsFirstFinalHeader;
            private string m_PolicyNameHeader;
            private string m_CoverageTypeHeader;
            private string m_UnitHeader;
            private string m_LossTypeHeader;
            private string m_CurrencyConversionDateHeader;
            private string m_OffsetHeader;
            private string m_CheckTotalHeader;
            private string m_CheckMemoHeader;
            private string m_HoldReasonHeader;
            private string m_InvoiceAmountHeader;
			private string m_ReserveTypeHeader;
            private string m_ReserveSubTypeHeader;
			private string m_PayToTheOrderOfHeader;
            private string m_TransHistClaimantHeader; 
            private string m_VoidReasonHeader; 
            private string m_OriginalPayeeNameHeader;
            internal bool Control { get { return m_Control; } set { m_Control = value; } }
            internal bool Check { get { return m_Check; } set { m_Check = value; } }
            internal bool TransDate { get { return m_TransDate; } set { m_TransDate = value; } }
            internal bool Type { get { return m_Type; } set { m_Type = value; } }
            internal bool Cleared { get { return m_Cleared; } set { m_Cleared = value; } }
            internal bool Void { get { return m_Void; } set { m_Void = value; } }
            internal bool StopPay { get { return m_StopPay; } set { m_StopPay = value; } }
            internal bool Status { get { return m_Status; } set { m_Status = value; } }
            internal bool StopPayStatus { get { return m_StopPayStatus; } set { m_StopPayStatus = value; } }
            internal bool Payee { get { return m_Payee; } set { m_Payee = value; } }
            internal bool CheckAmount { get { return m_CheckAmount; } set { m_CheckAmount = value; } }
            internal bool FromDate { get { return m_FromDate; } set { m_FromDate = value; } }
            internal bool ToDate { get { return m_ToDate; } set { m_ToDate = value; } }
            internal bool Invoice { get { return m_Invoice; } set { m_Invoice = value; } }
            internal bool TransactionType { get { return m_TransactionType; } set { m_TransactionType = value; } }
            internal bool SplitAmount { get { return m_SplitAmount; } set { m_SplitAmount = value; } }
            internal bool User { get { return m_User; } set { m_User = value; } }
            internal bool UserName { get { return m_UserName; } set { m_UserName = value; } }
            internal bool DistributionType { get { return m_DistributionType; } set { m_DistributionType = value; } }
            internal bool CheckDate { get { return m_CheckDate; } set { m_CheckDate = value; } }
            internal bool CombinedPay { get { return m_CombinedPay; } set { m_CombinedPay = value; } }
            internal bool IsFirstFinal { get { return m_IsFirstFinal; } set { m_IsFirstFinal = value; } }
            internal bool PolicyName { get { return m_PolicyName; } set { m_PolicyName = value; } }
            internal bool CoverageType { get { return m_CoverageType; } set { m_CoverageType = value; } }
            internal bool Unit { get { return m_Unit; } set { m_Unit = value; } }
            internal bool LossType { get { return m_LossType; } set { m_LossType = value; } }
            internal bool Offset { get { return m_Offset; } set { m_Offset = value; } } 
            internal bool CheckTotal { get { return m_CheckTotal; } set { m_CheckTotal = value; } }
            internal bool CurrencyConversionDate { get { return m_CurrencyConversionDate; } set { m_CurrencyConversionDate = value; } }
            internal bool InvoiceAmount { get { return m_InvoiceAmount; } set { m_InvoiceAmount = value; } } 
            internal bool CheckMemo { get { return m_CheckMemo; } set { m_CheckMemo = value; } } 
            internal bool HoldReason{ get { return m_HoldReason; } set { m_HoldReason = value; } }
            internal bool ReserveType { get { return m_ReserveType; } set { m_ReserveType = value; } }
            internal bool ReserveSubType { get { return m_ReserveSubType; } set { m_ReserveSubType = value; } }
            internal bool PayToTheOrderOf { get { return m_PayToTheOrderOf; } set { m_PayToTheOrderOf = value; } }

            internal bool TransHistClaimant { get { return m_TransHistClaimant; } set { m_TransHistClaimant = value; } }
            internal bool VoidReason { get { return m_VoidReason; } set { m_VoidReason = value; } } 
            internal string ControlHeader { get { return m_ControlHeader; } set { m_ControlHeader = value; } }
            internal string CheckHeader { get { return m_CheckHeader; } set { m_CheckHeader = value; } }
            internal string TransDateHeader { get { return m_TransDateHeader; } set { m_TransDateHeader = value; } }
            internal string TypeHeader { get { return m_TypeHeader; } set { m_TypeHeader = value; } }
            internal string ClearedHeader { get { return m_ClearedHeader; } set { m_ClearedHeader = value; } }
            internal string VoidHeader { get { return m_VoidHeader; } set { m_VoidHeader = value; } }
            internal string StopPayHeader { get { return m_StopPayHeader; } set { m_StopPayHeader = value; } }
            internal string StatusHeader { get { return m_StatusHeader; } set { m_StatusHeader = value; } }
            internal string StopPayStatusHeader { get { return m_StopPayStatusHeader; } set { m_StopPayStatusHeader = value; } }
            internal string PayeeHeader { get { return m_PayeeHeader; } set { m_PayeeHeader = value; } }
            internal string CheckAmountHeader { get { return m_CheckAmountHeader; } set { m_CheckAmountHeader = value; } }
            internal string FromDateHeader { get { return m_FromDateHeader; } set { m_FromDateHeader = value; } }
            internal string ToDateHeader { get { return m_ToDateHeader; } set { m_ToDateHeader = value; } }
            internal string InvoiceHeader { get { return m_InvoiceHeader; } set { m_InvoiceHeader = value; } }
            internal string TransactionTypeHeader { get { return m_TransactionTypeHeader; } set { m_TransactionTypeHeader = value; } }
            internal string SplitAmountHeader { get { return m_SplitAmountHeader; } set { m_SplitAmountHeader = value; } }
            internal string UserHeader { get { return m_UserHeader; } set { m_UserHeader = value; } }
            internal string UserNameHeader { get { return m_UserNameHeader; } set { m_UserNameHeader = value; } }//rma 21291
            internal string CheckDateHeader { get { return m_CheckDateHeader; } set { m_CheckDateHeader = value; } }
            internal string CombinedPayHeader { get { return m_CombinedPayHeader; } set { m_CombinedPayHeader = value; } }
            internal string DistributionTypeHeader { get { return m_DistributionTypeHeader; } set { m_DistributionTypeHeader = value; } } 
            internal string IsFirstFinalHeader { get { return m_IsFirstFinalHeader; } set { m_IsFirstFinalHeader = value; } }
            internal string PolicyNameHeader { get { return m_PolicyNameHeader; } set { m_PolicyNameHeader = value; } }
            internal string CoverageTypeHeader { get { return m_CoverageTypeHeader; } set { m_CoverageTypeHeader = value; } }
            internal string UnitHeader { get { return m_UnitHeader; } set { m_UnitHeader = value; } }
            internal string LossTypeHeader { get { return m_LossTypeHeader; } set { m_LossTypeHeader = value; } }
            internal string CurrencyConversionDateHeader { get { return m_CurrencyConversionDateHeader; } set { m_CurrencyConversionDateHeader = value; } }
            internal string OffsetHeader { get { return m_OffsetHeader; } set { m_OffsetHeader = value; } } 
            internal string CheckTotalHeader { get { return m_CheckTotalHeader; } set { m_CheckTotalHeader = value; } } 

            internal string InvoiceAmountHeader { get { return m_InvoiceAmountHeader; } set { m_InvoiceAmountHeader = value; } } 
			internal string CheckMemoHeader { get { return m_CheckMemoHeader; } set { m_CheckMemoHeader = value; } }
            internal string HoldReasonHeader { get { return m_HoldReasonHeader; } set { m_HoldReasonHeader = value; } } 
            internal string ReserveTypeHeader { get { return m_ReserveTypeHeader; } set { m_ReserveTypeHeader = value; } }
            internal string ReserveSubTypeHeader { get { return m_ReserveSubTypeHeader; } set { m_ReserveSubTypeHeader = value; } }
            internal string PayToTheOrderOfHeader { get { return m_PayToTheOrderOfHeader; } set { m_PayToTheOrderOfHeader = value; } }
            public bool m_CurrencyConversionDate { get; set; }
            internal string TransHistClaimantHeader { get { return m_TransHistClaimantHeader; } set { m_TransHistClaimantHeader = value; } }
            internal string VoidReasonHeader { get { return m_VoidReasonHeader; } set { m_VoidReasonHeader = value; } }
			 internal bool OriginalPayeeName { get { return m_OriginalPayeeName; } set { m_OriginalPayeeName = value; } }
			 internal string OriginalPayeeNameHeader { get { return m_OriginalPayeeNameHeader; } set { m_OriginalPayeeNameHeader = value; } }
        }
        
       string m_sConnectionString = string.Empty;
       int m_iUserId = 0;

        /// <summary>
        /// IConfiguration Service
        /// </summary>
        private IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        public HeaderConfiguration(string p_sConn,int p_iUserId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
       {
           m_sConnectionString = p_sConn;
           m_iUserId = p_iUserId;
            localConfig = configJson;
            connectionStrings = ConnectionStringKeys;
        }
        public XmlDocument GetHeaderConfig(int p_iUserId)
        {
            DbReader objReader = null;
            XmlDocument objOutDoc = null;
            XmlElement objRootNode = null;
            string sSQL = string.Empty;
            string sUserPrefsXML = string.Empty;
            XmlDocument objUserPrefXML = null;
            LocalCache objCache = null;
            SysSettings objSysSettings;

            try
            {
                objOutDoc = new XmlDocument();
                objRootNode = objOutDoc.CreateElement("Config");
                objOutDoc.AppendChild(objRootNode);
                objSysSettings = new SysSettings(m_sConnectionString, m_iClientId, localConfig, connectionStrings);


                sSQL = "SELECT PREF_XML FROM USER_PREF_XML WHERE USER_ID = " + p_iUserId;
                objReader = DbFactory.GetDbReader(m_sConnectionString, sSQL);

                if (objReader.Read())
                    sUserPrefsXML = Claims.Common.Conversion.ConvertObjToStr(objReader.GetValue("PREF_XML"));
                objReader.Close();
                sUserPrefsXML = sUserPrefsXML.Trim();
                objUserPrefXML = new XmlDocument();

                if (sUserPrefsXML != "")
                {
                    objUserPrefXML.LoadXml(sUserPrefsXML);
                }

                //For Diary Header Configuration
                XmlNode objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/Priority/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.Priority = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/Text/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.Text = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/AttachedRecord/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.AttachedRecord = objNode.Value.ToString() == "1" ? true : false;
                }
                
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/ParentRecord/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.ParentRecord = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/Claimant/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.Claimant = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/ClaimStatus/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.ClaimStatus = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/Department/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.Department = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/Due/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.Due = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/WorkActivity/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.WorkActivity = objNode.Value.ToString() == "1" ? true : false;
                }
                
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/NotRoutable/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.NotRoutable = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/NotRollable/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.NotRollable = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/PriorityHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.PriorityHeader = objNode.Value.ToString();
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/TextHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.TextHeader = objNode.Value.ToString();
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/AttachedRecordHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.AttachedRecordHeader = objNode.Value.ToString();
                }
                
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/ParentRecordHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.ParentRecordHeader = objNode.Value.ToString();
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/ClaimantHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.ClaimantHeader = objNode.Value.ToString();
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/ClaimStatusHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.ClaimStatusHeader = objNode.Value.ToString();
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/DepartmentHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.DepartmentHeader = objNode.Value.ToString();
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/DueHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.DueHeader = objNode.Value.ToString();
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/WorkActivityHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.WorkActivityHeader = objNode.Value.ToString();
                }
                
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/NotRoutableHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.NotRoutableHeader = objNode.Value.ToString();
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/NotRollableHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.NotRollableHeader = objNode.Value.ToString();
                }

                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/AssignedUser/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.AssignedUser = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/AssigningUser/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.AssigningUser = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/AssignedUserHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.AssignedUserHeader = objNode.Value.ToString();
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/AssigningUserHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.AssigningUserHeader = objNode.Value.ToString();
                }               

                {
                   
                    objCache = new LocalCache(m_sConnectionString, m_iClientId, localConfig, connectionStrings);


                    StringBuilder sbSQL = new StringBuilder();

                    sbSQL.Append("SELECT COUNT(*) FROM SYS_PARMS_LOB WHERE  ALLOW_TO_APPLY_DED = -1 AND LINE_OF_BUS_CODE IN ( ");
                    sbSQL.Append(objCache.GetCodeId("GC", "LINE_OF_BUSINESS").ToString() + "," + objCache.GetCodeId("WC", "LINE_OF_BUSINESS").ToString() + ")");

                    object oDedAppl = DbFactory.ExecuteScalar(m_sConnectionString, sbSQL.ToString());
                    bool bSuccess = false;
                    int DedApplicableCount = Conversion.CastToType<int>(Convert.ToString(oDedAppl), out bSuccess);
                    if (DedApplicableCount > 0)
                    {
                        this.CreateAndSetElement(objRootNode, "DeductibleApplicable", Boolean.TrueString);
                    }
                    else
                    {
                        this.CreateAndSetElement(objRootNode, "DeductibleApplicable", Boolean.FalseString);
                    }

                   
                }
                if (objSysSettings.UseMultiCurrency != 0)
                {
                    this.CreateAndSetElement(objRootNode, "MultiCurrency", Boolean.TrueString);
                }
                else
                {
                    this.CreateAndSetElement(objRootNode, "MultiCurrency", Boolean.FalseString);
                }
                this.CreateAndSetElement(objRootNode, "Priority", m_Headerconfig.Priority.ToString());
                this.CreateAndSetElement(objRootNode, "Text", m_Headerconfig.Text.ToString());
                this.CreateAndSetElement(objRootNode, "WorkActivity", m_Headerconfig.WorkActivity.ToString());
                
                this.CreateAndSetElement(objRootNode, "NotRoutable", m_Headerconfig.NotRoutable.ToString());
                this.CreateAndSetElement(objRootNode, "NotRollable", m_Headerconfig.NotRollable.ToString());
                this.CreateAndSetElement(objRootNode, "Department", m_Headerconfig.Department.ToString());
                this.CreateAndSetElement(objRootNode, "Due", m_Headerconfig.Due.ToString());
                this.CreateAndSetElement(objRootNode, "AttachedRecord", m_Headerconfig.AttachedRecord.ToString());
                 
                this.CreateAndSetElement(objRootNode, "ParentRecord", m_Headerconfig.ParentRecord.ToString());
                this.CreateAndSetElement(objRootNode, "Claimant", m_Headerconfig.Claimant.ToString());
                this.CreateAndSetElement(objRootNode, "ClaimStatus", m_Headerconfig.ClaimStatus.ToString());
                this.CreateAndSetElement(objRootNode, "PriorityHeader", m_Headerconfig.PriorityHeader.ToString());
                this.CreateAndSetElement(objRootNode, "TextHeader", m_Headerconfig.TextHeader.ToString());
                this.CreateAndSetElement(objRootNode, "WorkActivityHeader", m_Headerconfig.WorkActivityHeader.ToString());
                
                this.CreateAndSetElement(objRootNode, "NotRoutableHeader", m_Headerconfig.NotRoutableHeader.ToString());
                this.CreateAndSetElement(objRootNode, "NotRollableHeader", m_Headerconfig.NotRollableHeader.ToString());
                this.CreateAndSetElement(objRootNode, "DepartmentHeader", m_Headerconfig.DepartmentHeader.ToString());
                this.CreateAndSetElement(objRootNode, "DueHeader", m_Headerconfig.DueHeader.ToString());
                this.CreateAndSetElement(objRootNode, "AttachedRecordHeader", m_Headerconfig.AttachedRecordHeader.ToString());
                
                this.CreateAndSetElement(objRootNode, "ParentRecordHeader", m_Headerconfig.ParentRecordHeader.ToString());
                this.CreateAndSetElement(objRootNode, "ClaimantHeader", m_Headerconfig.ClaimantHeader.ToString());
                this.CreateAndSetElement(objRootNode, "ClaimStatusHeader", m_Headerconfig.ClaimStatusHeader.ToString());
                this.CreateAndSetElement(objRootNode, "AssignedUser", m_Headerconfig.AssignedUser.ToString());
                this.CreateAndSetElement(objRootNode, "AssigningUser", m_Headerconfig.AssigningUser.ToString());
                this.CreateAndSetElement(objRootNode, "AssignedUserHeader", m_Headerconfig.AssignedUserHeader.ToString());
                this.CreateAndSetElement(objRootNode, "AssigningUserHeader", m_Headerconfig.AssigningUserHeader.ToString());

                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Control/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.Control = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Check/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.Check = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/TransDate/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.TransDate = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Type/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.Type = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Cleared/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.Cleared = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Void/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.Void = objNode.Value.ToString() == "1" ? true : false;
                }       
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/StopPay/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.StopPay = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Status/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.Status = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/StopPayStatus/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.StopPayStatus = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Payee/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.Payee = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CheckAmount/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.CheckAmount = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/FromDate/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.FromDate = objNode.Value.ToString() == "1" ? true : false;
                } 
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/ToDate/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.ToDate = objNode.Value.ToString() == "1" ? true : false;
                } 
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Invoice/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.Invoice = objNode.Value.ToString() == "1" ? true : false;
                } 
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/TransactionType/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.TransactionType = objNode.Value.ToString() == "1" ? true : false;
                } 
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/SplitAmount/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.SplitAmount = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/User/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.User = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/UserName/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.UserName = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/DistributionType/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.DistributionType = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CheckDate/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.CheckDate = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CombinedPay/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.CombinedPay = objNode.Value.ToString() == "1" ? true : false;
                }

                
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/IsFirstFinal/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.IsFirstFinal = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/PolicyName/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.PolicyName = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CoverageType/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.CoverageType = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Unit/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.Unit = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/LossType/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.LossType = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CurrencyConversionDate/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.CurrencyConversionDate = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Offset/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.Offset = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CheckMemo/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.CheckMemo = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/HoldReason/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.HoldReason = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/OriginalPayeeName/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.OriginalPayeeName = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/InvoiceAmount/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.InvoiceAmount = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CheckTotal/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.CheckTotal = objNode.Value.ToString() == "1" ? true : false;
                }


                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/ReserveType/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.ReserveType = objNode.Value.ToString() == "1" ? true : false;
                }
                else
                {
                    m_Headerconfig.ReserveType = true;
                }
				objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/PayToTheOrderOf/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.PayToTheOrderOf = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/ReserveSubType/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.ReserveSubType = objNode.Value.ToString() == "1" ? true : false;
                }
                else
                {
                    m_Headerconfig.ReserveSubType = true; 
                }
                
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/TransHistClaimant/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.TransHistClaimant = objNode.Value.ToString() == "1" ? true : false;
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/VoidReason/@selected");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.VoidReason = objNode.Value.ToString() == "1" ? true : false;
                }

                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/ControlHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.ControlHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.ControlHeader = "Control #";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CheckHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.CheckHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.CheckHeader = "Check #";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/TransDateHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.TransDateHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.TransDateHeader = "Trans Date";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/TypeHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.TypeHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.TypeHeader = "Type";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/ClearedHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.ClearedHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.ClearedHeader = "Cleared?";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/VoidHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.VoidHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.VoidHeader = "Void?";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/StopPayHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.StopPayHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.StopPayHeader = "Stop Pay";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/StatusHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.StatusHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.StatusHeader = "Status";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/StopPayStatusHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.StopPayStatusHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.StopPayStatusHeader = "Stop Pay status";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/PayeeHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.PayeeHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.PayeeHeader = "Payee";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CheckAmountHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.CheckAmountHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.CheckAmountHeader = "Check Amount";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/FromDateHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.FromDateHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.FromDateHeader = "From Date";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/ToDateHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.ToDateHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.ToDateHeader = "To Date";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/InvoiceHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.InvoiceHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.InvoiceHeader = "Invoice #";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/TransactionTypeHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.TransactionTypeHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.TransactionTypeHeader = "Transaction Type";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/SplitAmountHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.SplitAmountHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.SplitAmountHeader = "Split Amount";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/UserHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.UserHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.UserHeader = "User";
                }

                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/UserNameHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.UserNameHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.UserNameHeader = "User Name";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/DistributionTypeHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.DistributionTypeHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.DistributionTypeHeader = "Distribution Type";
                }

                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CheckDateHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.CheckDateHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.CheckDateHeader = "Check Date";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CombinedPayHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.CombinedPayHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.CombinedPayHeader = "Combined Payment?";
                }
                
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/IsFirstFinalHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.IsFirstFinalHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.IsFirstFinalHeader = "IsFirstFinal?";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/PolicyNameHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.PolicyNameHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.PolicyNameHeader = "Policy Name";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CoverageTypeHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.CoverageTypeHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.CoverageTypeHeader = "Coverage Type";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/UnitHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.UnitHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.UnitHeader = "Unit";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/LossTypeHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.LossTypeHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.LossTypeHeader = "Loss Type";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CurrencyConversionDateHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.CurrencyConversionDateHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.CurrencyConversionDateHeader = "Currency Conversion Date";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/OffsetHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.OffsetHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.OffsetHeader = "Offset";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CheckMemoHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.CheckMemoHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.CheckMemoHeader = "Check Memo";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/HoldReasonHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.HoldReasonHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.HoldReasonHeader = "Hold Reason";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/OriginalPayeeNameHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.OriginalPayeeNameHeader = objNode.Value.ToString();
                }
				else
				{
				m_Headerconfig.OriginalPayeeNameHeader = "Original Payee Name";
				}
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/InvoiceAmountHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.InvoiceAmountHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.InvoiceAmountHeader = "Invoice Amount";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CheckTotalHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.CheckTotalHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.CheckTotalHeader = "Check Total";
                }

                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/ReserveTypeHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.ReserveTypeHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.ReserveTypeHeader = "Reserve Type";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/PayToTheOrderOfHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.PayToTheOrderOfHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.PayToTheOrderOfHeader = "Pay To The Order Of";
                }
                objNode = objNode.SelectSingleNode("//setting/PayHisConfig/ReserveSubTypeHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.ReserveSubTypeHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.ReserveSubTypeHeader = "Reserve Sub Type";
                }
             
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/TransHistClaimantHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.TransHistClaimantHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.TransHistClaimantHeader = "Claimant";
                }
                objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/VoidReasonHeader/@value");
                if (objNode != null && objNode.Value != null)
                {
                    m_Headerconfig.VoidReasonHeader = objNode.Value.ToString();
                }
                else
                {
                    m_Headerconfig.VoidReasonHeader = "Void Reason";
                }
                this.CreateAndSetElement(objRootNode, "Control", m_Headerconfig.Control.ToString());
                this.CreateAndSetElement(objRootNode, "Check", m_Headerconfig.Check.ToString());
                this.CreateAndSetElement(objRootNode, "TransDate", m_Headerconfig.TransDate.ToString());
                this.CreateAndSetElement(objRootNode, "Type", m_Headerconfig.Type.ToString());
                this.CreateAndSetElement(objRootNode, "Cleared", m_Headerconfig.Cleared.ToString());
                this.CreateAndSetElement(objRootNode, "Void", m_Headerconfig.Void.ToString());
                this.CreateAndSetElement(objRootNode, "StopPay", m_Headerconfig.StopPay.ToString());
                this.CreateAndSetElement(objRootNode, "Status", m_Headerconfig.Status.ToString());
                this.CreateAndSetElement(objRootNode, "StopPayStatus", m_Headerconfig.StopPayStatus.ToString());
                this.CreateAndSetElement(objRootNode, "Payee", m_Headerconfig.Payee.ToString());
                this.CreateAndSetElement(objRootNode, "CheckAmount", m_Headerconfig.CheckAmount.ToString());
                this.CreateAndSetElement(objRootNode, "FromDate", m_Headerconfig.FromDate.ToString());
                this.CreateAndSetElement(objRootNode, "ToDate", m_Headerconfig.ToDate.ToString());
                this.CreateAndSetElement(objRootNode, "Invoice", m_Headerconfig.Invoice.ToString());
                this.CreateAndSetElement(objRootNode, "TransactionType", m_Headerconfig.TransactionType.ToString());
                this.CreateAndSetElement(objRootNode, "SplitAmount", m_Headerconfig.SplitAmount.ToString());
                this.CreateAndSetElement(objRootNode, "User", m_Headerconfig.User.ToString());
                this.CreateAndSetElement(objRootNode, "UserName", m_Headerconfig.UserName.ToString());
                this.CreateAndSetElement(objRootNode, "CheckDate", m_Headerconfig.CheckDate.ToString());
                this.CreateAndSetElement(objRootNode, "CombinedPay", m_Headerconfig.CombinedPay.ToString());
                this.CreateAndSetElement(objRootNode, "DistributionType", m_Headerconfig.DistributionType.ToString()); 
                this.CreateAndSetElement(objRootNode, "IsFirstFinal", m_Headerconfig.IsFirstFinal.ToString());
                this.CreateAndSetElement(objRootNode, "PolicyName", m_Headerconfig.PolicyName.ToString());
                this.CreateAndSetElement(objRootNode, "CoverageType", m_Headerconfig.CoverageType.ToString());
                this.CreateAndSetElement(objRootNode, "Unit", m_Headerconfig.Unit.ToString());
                this.CreateAndSetElement(objRootNode, "LossType", m_Headerconfig.LossType.ToString());
                this.CreateAndSetElement(objRootNode, "Offset", m_Headerconfig.Offset.ToString()); 
                this.CreateAndSetElement(objRootNode, "CheckTotal", m_Headerconfig.CheckTotal.ToString()); 
                this.CreateAndSetElement(objRootNode, "CheckMemo", m_Headerconfig.CheckMemo.ToString()); 
                this.CreateAndSetElement(objRootNode, "HoldReason", m_Headerconfig.HoldReason.ToString());
                this.CreateAndSetElement(objRootNode, "InvoiceAmount", m_Headerconfig.InvoiceAmount.ToString()); 
                this.CreateAndSetElement(objRootNode, "ReserveSubType", m_Headerconfig.ReserveSubType.ToString());

                this.CreateAndSetElement(objRootNode, "ReserveType", m_Headerconfig.ReserveType.ToString());
                this.CreateAndSetElement(objRootNode, "CurrencyConversionDate", m_Headerconfig.CurrencyConversionDate.ToString());
				this.CreateAndSetElement(objRootNode, "PayToTheOrderOf", m_Headerconfig.PayToTheOrderOf.ToString());

                this.CreateAndSetElement(objRootNode, "TransHistClaimant", m_Headerconfig.TransHistClaimant.ToString());
                this.CreateAndSetElement(objRootNode, "VoidReason", m_Headerconfig.VoidReason.ToString()); 
                this.CreateAndSetElement(objRootNode, "ControlHeader", m_Headerconfig.ControlHeader.ToString());
                this.CreateAndSetElement(objRootNode, "CheckHeader", m_Headerconfig.CheckHeader.ToString());
                this.CreateAndSetElement(objRootNode, "TransDateHeader", m_Headerconfig.TransDateHeader.ToString());
                this.CreateAndSetElement(objRootNode, "TypeHeader", m_Headerconfig.TypeHeader.ToString());
                this.CreateAndSetElement(objRootNode, "ClearedHeader", m_Headerconfig.ClearedHeader.ToString());
                this.CreateAndSetElement(objRootNode, "VoidHeader", m_Headerconfig.VoidHeader.ToString());
                this.CreateAndSetElement(objRootNode, "StopPayHeader", m_Headerconfig.StopPayHeader.ToString());
                this.CreateAndSetElement(objRootNode, "StatusHeader", m_Headerconfig.StatusHeader.ToString());
                this.CreateAndSetElement(objRootNode, "StopPayStatusHeader", m_Headerconfig.StopPayStatusHeader.ToString());
                this.CreateAndSetElement(objRootNode, "PayeeHeader", m_Headerconfig.PayeeHeader.ToString());
                this.CreateAndSetElement(objRootNode, "CheckAmountHeader", m_Headerconfig.CheckAmountHeader.ToString());
                this.CreateAndSetElement(objRootNode, "FromDateHeader", m_Headerconfig.FromDateHeader.ToString());
                this.CreateAndSetElement(objRootNode, "ToDateHeader", m_Headerconfig.ToDateHeader.ToString());
                this.CreateAndSetElement(objRootNode, "InvoiceHeader", m_Headerconfig.InvoiceHeader.ToString());
                this.CreateAndSetElement(objRootNode, "TransactionTypeHeader", m_Headerconfig.TransactionTypeHeader.ToString());
                this.CreateAndSetElement(objRootNode, "SplitAmountHeader", m_Headerconfig.SplitAmountHeader.ToString());
                this.CreateAndSetElement(objRootNode, "UserHeader", m_Headerconfig.UserHeader.ToString());
                this.CreateAndSetElement(objRootNode, "UserNameHeader", m_Headerconfig.UserNameHeader.ToString());
                this.CreateAndSetElement(objRootNode, "CheckDateHeader", m_Headerconfig.CheckDateHeader.ToString());
                this.CreateAndSetElement(objRootNode, "CombinedPayHeader", m_Headerconfig.CombinedPayHeader.ToString());
                this.CreateAndSetElement(objRootNode, "DistributionTypeHeader", m_Headerconfig.DistributionTypeHeader.ToString()); 
                this.CreateAndSetElement(objRootNode, "IsFirstFinalHeader", m_Headerconfig.IsFirstFinalHeader.ToString());
                this.CreateAndSetElement(objRootNode, "PolicyNameHeader", m_Headerconfig.PolicyNameHeader.ToString());
                this.CreateAndSetElement(objRootNode, "CoverageTypeHeader", m_Headerconfig.CoverageTypeHeader.ToString());
                this.CreateAndSetElement(objRootNode, "UnitHeader", m_Headerconfig.UnitHeader.ToString());
                this.CreateAndSetElement(objRootNode, "LossTypeHeader", m_Headerconfig.LossTypeHeader.ToString());
                this.CreateAndSetElement(objRootNode, "OffsetHeader", m_Headerconfig.OffsetHeader.ToString());
                this.CreateAndSetElement(objRootNode, "CheckTotalHeader", m_Headerconfig.CheckTotalHeader.ToString()); 
                this.CreateAndSetElement(objRootNode, "CheckMemoHeader", m_Headerconfig.CheckMemoHeader.ToString()); 
                this.CreateAndSetElement(objRootNode, "HoldReasonHeader", m_Headerconfig.HoldReasonHeader.ToString());
                this.CreateAndSetElement(objRootNode, "InvoiceAmountHeader", m_Headerconfig.InvoiceAmountHeader.ToString()); 
				this.CreateAndSetElement(objRootNode, "ReserveTypeHeader", m_Headerconfig.ReserveTypeHeader);
                this.CreateAndSetElement(objRootNode, "ReserveSubTypeHeader", m_Headerconfig.ReserveSubTypeHeader);
                this.CreateAndSetElement(objRootNode, "PayToTheOrderOfHeader", m_Headerconfig.PayToTheOrderOfHeader.ToString()); 
                this.CreateAndSetElement(objRootNode, "CurrencyConversionDateHeader", m_Headerconfig.CurrencyConversionDateHeader.ToString()); 
                this.CreateAndSetElement(objRootNode, "TransHistClaimantHeader", m_Headerconfig.TransHistClaimantHeader.ToString()); 
                this.CreateAndSetElement(objRootNode, "VoidReasonHeader", m_Headerconfig.VoidReasonHeader.ToString()); 
                this.CreateAndSetElement(objRootNode, "OriginalPayeeName", m_Headerconfig.OriginalPayeeName.ToString());
                this.CreateAndSetElement(objRootNode, "OriginalPayeeNameHeader", m_Headerconfig.OriginalPayeeNameHeader.ToString());
            }
            catch (Exception)
            {
                this.CreateAndSetElement(objRootNode, "ErrorStatus", Boolean.FalseString);
                return objOutDoc;
            }
            finally
            {
                objRootNode = null;
                objUserPrefXML = null;
                if (objReader != null)
                {
                    objReader.Dispose();
                    objReader = null;
                }
            }
            return objOutDoc;
        }
        private string GetValue(XmlDocument p_objDocument, string p_sNodeName)
        {
            XmlElement objNode = null;
            string sValue = "";

            try
            {
                objNode = (XmlElement)p_objDocument.SelectSingleNode("//" + p_sNodeName);

                if (objNode != null)
                    sValue = objNode.InnerText;
            }
            catch (Exception p_objEx)
            {
                
                throw new RMAppException(Globalization.GetString("HeaderConfig.GetValue.Err",m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
            return (sValue);
        }
        public void SetHeaderConfig(XmlDocument p_objInputDoc)
        {
            XmlDocument objUserPrefXML = null;
            DbReader objReader = null;
            string sUserPrefsXML = "";
            string sSQL = "";

            try
            {
                sSQL = "SELECT PREF_XML FROM USER_PREF_XML WHERE USER_ID = " + m_iUserId.ToString();
                objReader = DbFactory.GetDbReader(m_sConnectionString, sSQL);

                if (objReader.Read())
                    sUserPrefsXML = Claims.Common.Conversion.ConvertObjToStr(objReader.GetValue("PREF_XML"));
                objReader.Close();
                sUserPrefsXML = sUserPrefsXML.Trim();
                objUserPrefXML = new XmlDocument();

                if (sUserPrefsXML != "")
                {
                    objUserPrefXML.LoadXml(sUserPrefsXML);
                }

                //For Diary Configuration
                if (p_objInputDoc.SelectSingleNode("//DiaryConfig/@selected").Value == "1")
                {
                    m_Headerconfig.Priority = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "DiaryConfig/Priority"));
                    m_Headerconfig.Text = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "DiaryConfig/Text"));
                    m_Headerconfig.AttachedRecord = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "DiaryConfig/AttachedRecord"));
                    
                    m_Headerconfig.ParentRecord = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "DiaryConfig/ParentRecord"));
                    m_Headerconfig.Claimant = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "DiaryConfig/Claimant"));
                    m_Headerconfig.ClaimStatus = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "DiaryConfig/ClaimStatus"));
                    m_Headerconfig.Department = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "DiaryConfig/Department"));
                    m_Headerconfig.Due = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "DiaryConfig/Due"));
                    m_Headerconfig.WorkActivity = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "DiaryConfig/WorkActivity"));
                    
                    m_Headerconfig.NotRoutable = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "DiaryConfig/NotRoutable"));
                    m_Headerconfig.NotRollable = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "DiaryConfig/NotRollable"));

                    m_Headerconfig.PriorityHeader = this.GetValue(p_objInputDoc, "DiaryConfig/PriorityHeader").ToString();
                    m_Headerconfig.TextHeader = this.GetValue(p_objInputDoc, "DiaryConfig/TextHeader").ToString();
                    m_Headerconfig.AttachedRecordHeader = this.GetValue(p_objInputDoc, "DiaryConfig/AttachedRecordHeader").ToString();
                    
                    m_Headerconfig.ParentRecordHeader = this.GetValue(p_objInputDoc, "DiaryConfig/ParentRecordHeader").ToString();
                    m_Headerconfig.ClaimantHeader = this.GetValue(p_objInputDoc, "DiaryConfig/ClaimantHeader").ToString();
                    m_Headerconfig.ClaimStatusHeader = this.GetValue(p_objInputDoc, "DiaryConfig/ClaimStatusHeader").ToString();
                    m_Headerconfig.DepartmentHeader = this.GetValue(p_objInputDoc, "DiaryConfig/DepartmentHeader").ToString();
                    m_Headerconfig.DueHeader = this.GetValue(p_objInputDoc, "DiaryConfig/DueHeader").ToString();
                    m_Headerconfig.WorkActivityHeader = this.GetValue(p_objInputDoc, "DiaryConfig/WorkActivityHeader").ToString();
                    
                    m_Headerconfig.NotRoutableHeader = this.GetValue(p_objInputDoc, "DiaryConfig/NotRoutableHeader").ToString();
                    m_Headerconfig.NotRollableHeader = this.GetValue(p_objInputDoc, "DiaryConfig/NotRollableHeader").ToString();
                    m_Headerconfig.AssignedUser = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "DiaryConfig/AssignedUser"));
                    m_Headerconfig.AssigningUser = Claims.Common.Conversion.ConvertStrToBool((this.GetValue(p_objInputDoc, "DiaryConfig/AssigningUser").ToString()));
                    m_Headerconfig.AssigningUserHeader = this.GetValue(p_objInputDoc, "DiaryConfig/AssigningUserHeader").ToString();
                    m_Headerconfig.AssignedUserHeader = this.GetValue(p_objInputDoc, "DiaryConfig/AssignedUserHeader").ToString();
                }

                if (p_objInputDoc.SelectSingleNode("//PayHisConfig/@selected").Value == "1")
                {
                    m_Headerconfig.Control = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/Control"));
                    m_Headerconfig.Check = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/Check"));
                    m_Headerconfig.TransDate = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/TransDate"));
                    m_Headerconfig.Type = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/Type"));
                    m_Headerconfig.Cleared = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/Cleared"));
                    m_Headerconfig.Void = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/Void"));
                    
                    m_Headerconfig.StopPay = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/StopPay"));

                    m_Headerconfig.Status = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/Status"));
                    m_Headerconfig.StopPayStatus = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/StopPayStatus"));
                    m_Headerconfig.Payee = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/Payee"));
                    m_Headerconfig.CheckAmount = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/CheckAmount"));
                    m_Headerconfig.FromDate = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/FromDate"));
                    m_Headerconfig.ToDate = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/ToDate"));
                    m_Headerconfig.Invoice = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/Invoice"));
                    m_Headerconfig.TransactionType = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/TransactionType"));
                    m_Headerconfig.SplitAmount = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/SplitAmount"));
                    m_Headerconfig.User = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/User"));
                    m_Headerconfig.UserName = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/UserName"));
                    m_Headerconfig.CheckDate = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/CheckDate"));
                    m_Headerconfig.CombinedPay = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/CombinedPay"));
                    m_Headerconfig.DistributionType = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/DistributionType"));
              
                    m_Headerconfig.IsFirstFinal = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/IsFirstFinal"));
                    m_Headerconfig.PolicyName = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/PolicyName"));
                    m_Headerconfig.CoverageType = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/CoverageType"));
                    m_Headerconfig.Unit = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/Unit"));
                    m_Headerconfig.LossType = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/LossType"));
                    m_Headerconfig.Offset = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/Offset")); 
                    m_Headerconfig.CheckMemo = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/CheckMemo")); 
                    m_Headerconfig.HoldReason = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/HoldReason")); 
                    m_Headerconfig.InvoiceAmount = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/InvoiceAmount"));
                    m_Headerconfig.CheckTotal = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/CheckTotal")); 
                    m_Headerconfig.ReserveType = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/ReserveType"));
                    m_Headerconfig.CurrencyConversionDate = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/CurrencyConversionDate"));
					m_Headerconfig.PayToTheOrderOf = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/PayToTheOrderOf"));
                    m_Headerconfig.ReserveSubType = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/ReserveSubType"));

                    m_Headerconfig.TransHistClaimant = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/TransHistClaimant")); 
                    m_Headerconfig.VoidReason = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/VoidReason")); 
                    m_Headerconfig.ControlHeader = this.GetValue(p_objInputDoc, "PayHisConfig/ControlHeader").ToString();
                    m_Headerconfig.CheckHeader = this.GetValue(p_objInputDoc, "PayHisConfig/CheckHeader").ToString();
                    m_Headerconfig.TransDateHeader = this.GetValue(p_objInputDoc, "PayHisConfig/TransDateHeader").ToString();
                    m_Headerconfig.TypeHeader = this.GetValue(p_objInputDoc, "PayHisConfig/TypeHeader");
                    m_Headerconfig.ClearedHeader = this.GetValue(p_objInputDoc, "PayHisConfig/ClearedHeader").ToString();
                    m_Headerconfig.VoidHeader = this.GetValue(p_objInputDoc, "PayHisConfig/VoidHeader").ToString();
                    m_Headerconfig.StopPayHeader = this.GetValue(p_objInputDoc, "PayHisConfig/StopPayHeader").ToString();
                    m_Headerconfig.StatusHeader = this.GetValue(p_objInputDoc, "PayHisConfig/StatusHeader").ToString();
                    m_Headerconfig.StopPayStatusHeader = this.GetValue(p_objInputDoc, "PayHisConfig/StopPayStatusHeader").ToString();
                    m_Headerconfig.PayeeHeader = this.GetValue(p_objInputDoc, "PayHisConfig/PayeeHeader").ToString();
                    m_Headerconfig.CheckAmountHeader = this.GetValue(p_objInputDoc, "PayHisConfig/CheckAmountHeader").ToString();
                    m_Headerconfig.FromDateHeader = this.GetValue(p_objInputDoc, "PayHisConfig/FromDateHeader").ToString();
                    m_Headerconfig.ToDateHeader = this.GetValue(p_objInputDoc, "PayHisConfig/ToDateHeader").ToString();
                    m_Headerconfig.InvoiceHeader = this.GetValue(p_objInputDoc, "PayHisConfig/InvoiceHeader").ToString();
                    m_Headerconfig.TransactionTypeHeader = this.GetValue(p_objInputDoc, "PayHisConfig/TransactionTypeHeader").ToString();
                    m_Headerconfig.SplitAmountHeader = this.GetValue(p_objInputDoc, "PayHisConfig/SplitAmountHeader").ToString();
                    m_Headerconfig.UserHeader = this.GetValue(p_objInputDoc, "PayHisConfig/UserHeader").ToString();
                    m_Headerconfig.UserNameHeader = this.GetValue(p_objInputDoc, "PayHisConfig/UserNameHeader").ToString();
                    m_Headerconfig.CheckDateHeader = this.GetValue(p_objInputDoc, "PayHisConfig/CheckDateHeader").ToString();
                    m_Headerconfig.CombinedPayHeader = this.GetValue(p_objInputDoc, "PayHisConfig/CombinedPayHeader").ToString();
                    m_Headerconfig.DistributionTypeHeader = this.GetValue(p_objInputDoc, "PayHisConfig/DistributionTypeHeader").ToString();
                    
                    m_Headerconfig.IsFirstFinalHeader = this.GetValue(p_objInputDoc, "PayHisConfig/IsFirstFinalHeader").ToString();
                    m_Headerconfig.PolicyNameHeader = this.GetValue(p_objInputDoc, "PayHisConfig/PolicyNameHeader").ToString();
                    m_Headerconfig.UnitHeader = this.GetValue(p_objInputDoc, "PayHisConfig/UnitHeader").ToString();
                    m_Headerconfig.LossTypeHeader = this.GetValue(p_objInputDoc, "PayHisConfig/LossTypeHeader").ToString();
                    m_Headerconfig.CoverageTypeHeader = this.GetValue(p_objInputDoc, "PayHisConfig/CoverageTypeHeader").ToString();
                    m_Headerconfig.OffsetHeader = this.GetValue(p_objInputDoc, "PayHisConfig/OffsetHeader").ToString();
                    m_Headerconfig.CheckTotalHeader = this.GetValue(p_objInputDoc, "PayHisConfig/CheckTotalHeader").ToString();
                    m_Headerconfig.CheckMemoHeader = this.GetValue(p_objInputDoc, "PayHisConfig/CheckMemoHeader").ToString();
                    m_Headerconfig.HoldReasonHeader = this.GetValue(p_objInputDoc, "PayHisConfig/HoldReasonHeader").ToString();
                    m_Headerconfig.InvoiceAmountHeader = this.GetValue(p_objInputDoc, "PayHisConfig/InvoiceAmountHeader").ToString();                    
					m_Headerconfig.ReserveTypeHeader = this.GetValue(p_objInputDoc, "PayHisConfig/ReserveTypeHeader").ToString();                    
                    m_Headerconfig.ReserveSubTypeHeader = this.GetValue(p_objInputDoc, "PayHisConfig/ReserveSubTypeHeader").ToString();
					m_Headerconfig.PayToTheOrderOfHeader = this.GetValue(p_objInputDoc, "PayHisConfig/PayToTheOrderOfHeader").ToString();
                    m_Headerconfig.CurrencyConversionDateHeader = this.GetValue(p_objInputDoc, "PayHisConfig/CurrencyConversionDateHeader").ToString();
                    m_Headerconfig.TransHistClaimantHeader = this.GetValue(p_objInputDoc, "PayHisConfig/TransHistClaimantHeader").ToString();
                    m_Headerconfig.VoidReasonHeader = this.GetValue(p_objInputDoc, "PayHisConfig/VoidReasonHeader").ToString(); 
					m_Headerconfig.OriginalPayeeName = Claims.Common.Conversion.ConvertStrToBool(this.GetValue(p_objInputDoc, "PayHisConfig/OriginalPayeeName"));
                    m_Headerconfig.OriginalPayeeNameHeader = this.GetValue(p_objInputDoc, "PayHisConfig/OriginalPayeeNameHeader").ToString();
               }
                CreateUserPreferXML(objUserPrefXML);

                //For Diary Configuration
                XmlNode objNode;
                if (p_objInputDoc.SelectSingleNode("//DiaryConfig/@selected").Value == "1")
                {

                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/Priority/@selected");
                    objNode.Value = m_Headerconfig.Priority ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/Text/@selected");
                    objNode.Value = m_Headerconfig.Text ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/AttachedRecord/@selected");
                    objNode.Value = m_Headerconfig.AttachedRecord ? "1" : "0";
                    
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/ParentRecord/@selected");
                    objNode.Value = m_Headerconfig.ParentRecord ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/Claimant/@selected");
                    objNode.Value = m_Headerconfig.Claimant ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/ClaimStatus/@selected");
                    objNode.Value = m_Headerconfig.ClaimStatus ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/Department/@selected");
                    objNode.Value = m_Headerconfig.Department ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/Due/@selected");
                    objNode.Value = m_Headerconfig.Due ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/WorkActivity/@selected");
                    objNode.Value = m_Headerconfig.WorkActivity ? "1" : "0";
                    
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/NotRoutable/@selected");
                    objNode.Value = m_Headerconfig.NotRoutable ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/NotRollable/@selected");
                    objNode.Value = m_Headerconfig.NotRollable ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/PriorityHeader/@value");
                    objNode.Value = m_Headerconfig.PriorityHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/TextHeader/@value");
                    objNode.Value = m_Headerconfig.TextHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/AttachedRecordHeader/@value");
                    objNode.Value = m_Headerconfig.AttachedRecordHeader;
                    
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/ParentRecordHeader/@value");
                    objNode.Value = m_Headerconfig.ParentRecordHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/ClaimantHeader/@value");
                    objNode.Value = m_Headerconfig.ClaimantHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/ClaimStatusHeader/@value");
                    objNode.Value = m_Headerconfig.ClaimStatusHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/DepartmentHeader/@value");
                    objNode.Value = m_Headerconfig.DepartmentHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/DueHeader/@value");
                    objNode.Value = m_Headerconfig.DueHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/WorkActivityHeader/@value");
                    objNode.Value = m_Headerconfig.WorkActivityHeader;
                    
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/NotRoutableHeader/@value");
                    objNode.Value = m_Headerconfig.NotRoutableHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/NotRollableHeader/@value");
                    objNode.Value = m_Headerconfig.NotRollableHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/AssignedUser/@selected");
                    objNode.Value = m_Headerconfig.AssignedUser ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/AssigningUser/@selected");
                    objNode.Value = m_Headerconfig.AssigningUser ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/AssignedUserHeader/@value");
                    objNode.Value = m_Headerconfig.AssignedUserHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/AssigningUserHeader/@value");
                    objNode.Value = m_Headerconfig.AssigningUserHeader;
                }


                //For Payment History Configuration
                if (p_objInputDoc.SelectSingleNode("//PayHisConfig/@selected").Value == "1")
                {
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Control/@selected");
                    objNode.Value = m_Headerconfig.Control ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Check/@selected");
                    objNode.Value = m_Headerconfig.Check ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/TransDate/@selected");
                    objNode.Value = m_Headerconfig.TransDate ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Type/@selected");
                    objNode.Value = m_Headerconfig.Type ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Cleared/@selected");
                    objNode.Value = m_Headerconfig.Cleared ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Void/@selected");
                    objNode.Value = m_Headerconfig.Void ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/StopPay/@selected");
                    objNode.Value = m_Headerconfig.StopPay ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Status/@selected");
                    objNode.Value = m_Headerconfig.Status ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/StopPayStatus/@selected");
                    objNode.Value = m_Headerconfig.StopPayStatus ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Payee/@selected");
                    objNode.Value = m_Headerconfig.Payee ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CheckAmount/@selected");
                    objNode.Value = m_Headerconfig.CheckAmount ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/FromDate/@selected");
                    objNode.Value = m_Headerconfig.FromDate ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/ToDate/@selected");
                    objNode.Value = m_Headerconfig.ToDate ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Invoice/@selected");
                    objNode.Value = m_Headerconfig.Invoice ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/TransactionType/@selected");
                    objNode.Value = m_Headerconfig.TransactionType ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/SplitAmount/@selected");
                    objNode.Value = m_Headerconfig.SplitAmount ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/User/@selected");
                    objNode.Value = m_Headerconfig.User ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/UserName/@selected");
                    objNode.Value = m_Headerconfig.UserName ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/DistributionType/@selected");
                    objNode.Value = m_Headerconfig.DistributionType ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CheckDate/@selected");
                    objNode.Value = m_Headerconfig.CheckDate ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CombinedPay/@selected");
                    objNode.Value = m_Headerconfig.CombinedPay ? "1" : "0";

                    
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/IsFirstFinal/@selected");
                    objNode.Value = m_Headerconfig.IsFirstFinal ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/PolicyName/@selected");
                    objNode.Value = m_Headerconfig.PolicyName ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CoverageType/@selected");
                    objNode.Value = m_Headerconfig.CoverageType ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Unit/@selected");
                    objNode.Value = m_Headerconfig.Unit ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/LossType/@selected");
                    objNode.Value = m_Headerconfig.LossType ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CurrencyConversionDate/@selected");
                    objNode.Value = m_Headerconfig.CurrencyConversionDate ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Offset/@selected");
                    objNode.Value = m_Headerconfig.Offset ? "1" : "0";

                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CheckTotal/@selected");
                    objNode.Value = m_Headerconfig.CheckTotal ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CheckMemo/@selected");
                    objNode.Value = m_Headerconfig.CheckMemo ? "1" : "0";

                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/HoldReason/@selected");
                    objNode.Value = m_Headerconfig.HoldReason ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/OriginalPayeeName/@selected");
                    objNode.Value = m_Headerconfig.OriginalPayeeName ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/InvoiceAmount/@selected");
                    objNode.Value = m_Headerconfig.InvoiceAmount ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/ReserveType/@selected");
                    objNode.Value = m_Headerconfig.ReserveType ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/ReserveSubType/@selected");
                    objNode.Value = m_Headerconfig.ReserveSubType ? "1" : "0";
					objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/PayToTheOrderOf/@selected");
                    objNode.Value = m_Headerconfig.PayToTheOrderOf ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/TransHistClaimant/@selected");
                    objNode.Value = m_Headerconfig.TransHistClaimant ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/VoidReason/@selected");
                    objNode.Value = m_Headerconfig.VoidReason ? "1" : "0";
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/ControlHeader/@value");
                    objNode.Value = m_Headerconfig.ControlHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CheckHeader/@value");
                    objNode.Value = m_Headerconfig.CheckHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/TransDateHeader/@value");
                    objNode.Value = m_Headerconfig.TransDateHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/TypeHeader/@value");
                    objNode.Value = m_Headerconfig.TypeHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/ClearedHeader/@value");
                    objNode.Value = m_Headerconfig.ClearedHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/VoidHeader/@value");
                    objNode.Value = m_Headerconfig.VoidHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/StopPayHeader/@value");
                    objNode.Value = m_Headerconfig.StopPayHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/StatusHeader/@value");
                    objNode.Value = m_Headerconfig.StatusHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/StopPayStatusHeader/@value");
                    objNode.Value = m_Headerconfig.StopPayStatusHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/PayeeHeader/@value");
                    objNode.Value = m_Headerconfig.PayeeHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CheckAmountHeader/@value");
                    objNode.Value = m_Headerconfig.CheckAmountHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/FromDateHeader/@value");
                    objNode.Value = m_Headerconfig.FromDateHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/ToDateHeader/@value");
                    objNode.Value = m_Headerconfig.ToDateHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/InvoiceHeader/@value");
                    objNode.Value = m_Headerconfig.InvoiceHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/TransactionTypeHeader/@value");
                    objNode.Value = m_Headerconfig.TransactionTypeHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/SplitAmountHeader/@value");
                    objNode.Value = m_Headerconfig.SplitAmountHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/UserHeader/@value");
                    objNode.Value = m_Headerconfig.UserHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/UserNameHeader/@value");
                    objNode.Value = m_Headerconfig.UserNameHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CheckDateHeader/@value");
                    objNode.Value = m_Headerconfig.CheckDateHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CombinedPayHeader/@value");
                    objNode.Value = m_Headerconfig.CombinedPayHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/DistributionTypeHeader/@value");
                    objNode.Value = m_Headerconfig.DistributionTypeHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/IsFirstFinalHeader/@value");
                    objNode.Value = m_Headerconfig.IsFirstFinalHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/PolicyNameHeader/@value");
                    objNode.Value = m_Headerconfig.PolicyNameHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CoverageTypeHeader/@value");
                    objNode.Value = m_Headerconfig.CoverageTypeHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/UnitHeader/@value");
                    objNode.Value = m_Headerconfig.UnitHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/LossTypeHeader/@value");
                    objNode.Value = m_Headerconfig.LossTypeHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CurrencyConversionDateHeader/@value");
                    objNode.Value = m_Headerconfig.CurrencyConversionDateHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/OffsetHeader/@value");
                    objNode.Value = m_Headerconfig.OffsetHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CheckTotalHeader/@value");
                    objNode.Value = m_Headerconfig.CheckTotalHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/CheckMemoHeader/@value");
                    objNode.Value = m_Headerconfig.CheckMemoHeader;

                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/HoldReasonHeader/@value");
                    objNode.Value = m_Headerconfig.HoldReasonHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/OriginalPayeeNameHeader/@value");
                    objNode.Value = m_Headerconfig.OriginalPayeeNameHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/InvoiceAmountHeader/@value");
                    objNode.Value = m_Headerconfig.InvoiceAmountHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/ReserveTypeHeader/@value");
                    objNode.Value = m_Headerconfig.ReserveTypeHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/ReserveSubTypeHeader/@value");
                    objNode.Value = m_Headerconfig.ReserveSubTypeHeader;
					
					objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/PayToTheOrderOfHeader/@value");
                    objNode.Value = m_Headerconfig.PayToTheOrderOfHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/TransHistClaimantHeader/@value");
                    objNode.Value = m_Headerconfig.TransHistClaimantHeader;
                    objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/VoidReasonHeader/@value");
                    objNode.Value = m_Headerconfig.VoidReasonHeader;
                }
                this.SaveUserPrefersXmlToDb(objUserPrefXML.OuterXml, Convert.ToInt32(m_iUserId));
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                
                throw new RMAppException(Globalization.GetString("HeaderConfig.SaveUserPreference.Err",m_iClientId), p_objException);
            }
            finally
            {
                objUserPrefXML = null;
                if (objReader != null)
                {
                    objReader.Dispose();
                    objReader = null;
                }

            }
        }
        private void SaveUserPrefersXmlToDb(string p_sUserPrefXml, int p_iUserId)
        {
            DbConnection objConn = null;
            DbWriter objWriter = null;
            string sSQL = string.Empty;

            try
            {
                //Try to delete the old one.
                sSQL = "DELETE FROM USER_PREF_XML WHERE USER_ID = " + p_iUserId;
                objConn = DbFactory.GetDbConnection(m_sConnectionString);
                objConn.Open();
                objConn.ExecuteNonQuery(sSQL);
                objConn.Close();

                objWriter = DbFactory.GetDbWriter(m_sConnectionString);
                objWriter.Tables.Add("USER_PREF_XML");
                objWriter.Fields.Add("USER_ID", p_iUserId);
                objWriter.Fields.Add("PREF_XML", p_sUserPrefXml);
                objWriter.Execute();
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                
                throw new RMAppException(Globalization.GetString("ExecutiveSummary.SaveUserPrefersXmlToDb.Err",m_iClientId), p_objException);
            }
            finally
            {
                if (objConn != null)
                {
                    objConn.Dispose();
                    objConn = null;
                }
                if (objWriter != null)
                {
                    objWriter = null;
                }
            }
        }

        private void CreateUserPreferXML(XmlDocument p_objUserPrefXML)
        {
            XmlElement objTempNode = null;
            XmlElement objParentNode = null;
            try
            {
                // Create setting node if Not present.
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("/setting");
                if (objTempNode == null)
                {
                    objTempNode = p_objUserPrefXML.CreateElement("setting");
                    p_objUserPrefXML.AppendChild(objTempNode);
                }

                // Create DiaryConfig node if Not present.
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting");
                    objTempNode = p_objUserPrefXML.CreateElement("DiaryConfig");
                    objParentNode.AppendChild(objTempNode);
                }
                // Create "setting/Config/DiaryConfig/ShowActiveDiaryChecked" node if Not present.
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/ShowActiveDiaryChecked");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("ShowActiveDiaryChecked");
                    objTempNode.SetAttribute("selected", "0");
                    objParentNode.AppendChild(objTempNode);
                }

               
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/ShowNotes");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("ShowNotes");
                   
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/Priority");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("Priority");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/Text");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("Text");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/WorkActivity");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("WorkActivity");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/NotRoutable");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("NotRoutable");
                    //shownotes is true by default
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/NotRollable");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("NotRollable");
                    //shownotes is true by default
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/Due");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("Due");
                    //shownotes is true by default
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/Claimant");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("Claimant");
                    //shownotes is true by default
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/ClaimStatus");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("ClaimStatus");
                    //shownotes is true by default
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/Department");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("Department");
                    //shownotes is true by default
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/AttachedRecord");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("AttachedRecord");
                    //shownotes is true by default
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/ParentRecord");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("ParentRecord");
                    //shownotes is true by default
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/PriorityHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("PriorityHeader");
                    //shownotes is true by default
                    objTempNode.SetAttribute("value", "Priority");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/TextHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("TextHeader");
                    //shownotes is true by default
                    objTempNode.SetAttribute("value", "Task Name");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/WorkActivityHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("WorkActivityHeader");
                    //shownotes is true by default
                    objTempNode.SetAttribute("value", "Work Activity");
                    objParentNode.AppendChild(objTempNode);
                }
                
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/NotRoutableHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("NotRoutableHeader");
                    //shownotes is true by default
                    objTempNode.SetAttribute("value", "Not Routable");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/NotRollableHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("NotRollableHeader");
                    //shownotes is true by default
                    objTempNode.SetAttribute("value", "Not Rollable");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/DueHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("DueHeader");
                    //shownotes is true by default
                    objTempNode.SetAttribute("value", "Due");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/ClaimantHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("ClaimantHeader");
                    //shownotes is true by default
                    objTempNode.SetAttribute("value", "Claimant");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/ClaimStatusHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("ClaimStatusHeader");
                    //shownotes is true by default
                    objTempNode.SetAttribute("value", "Claim Status");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/DepartmentHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("DepartmentHeader");
                    //shownotes is true by default
                    objTempNode.SetAttribute("value", "Department");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/AttachedRecordHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("AttachedRecordHeader");
                    //shownotes is true by default
                    objTempNode.SetAttribute("value", "Attached Record");
                    objParentNode.AppendChild(objTempNode);
                }
                
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/ParentRecordHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("ParentRecordHeader");
                    //shownotes is true by default
                    objTempNode.SetAttribute("value", "Parent Record");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/ColspanValue");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("ColspanValue");
                    //shownotes is true by default
                    objTempNode.SetAttribute("value", "0");
                    objParentNode.AppendChild(objTempNode);
                }
                
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/CalendarView");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("CalendarView");
                    //shownotes is true by default
                    objTempNode.SetAttribute("value", "0");
                    objParentNode.AppendChild(objTempNode);
                }
                
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/UserSortOrder");

                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("UserSortOrder");
                    //shownotes is true by default
                    objTempNode.SetAttribute("value", "0");
                    objParentNode.AppendChild(objTempNode);
                }
                
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/ShowRegarding");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("ShowRegarding");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
               
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/AssigningUser");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("AssignedUser");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/AssigningUser");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("AssigningUser");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }

                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/AssignedUserHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("AssignedUserHeader");
                    objTempNode.SetAttribute("value", "Assigned User");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/AssigningUserHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("AssigningUserHeader");
                    objTempNode.SetAttribute("value", "Assigning User");
                    objParentNode.AppendChild(objTempNode);
                }
               
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting");
                    objTempNode = p_objUserPrefXML.CreateElement("PayHisConfig");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/Control");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("Control");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }

                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/Check");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("Check");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/TransDate");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("TransDate");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/Type");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("Type");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/Cleared");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("Cleared");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/Void");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("Void");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/StopPay");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("StopPay");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/Status");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("Status");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/StopPayStatus");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("StopPayStatus");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/Payee");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("Payee");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/CheckAmount");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("CheckAmount");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }

                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/FromDate");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("FromDate");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }

                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/ToDate");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("ToDate");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }

                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/Invoice");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("Invoice");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/TransactionType");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("TransactionType");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/SplitAmount");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("SplitAmount");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/User");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("User");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/UserName");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("UserName");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/DistributionType");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("DistributionType");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/CheckDate");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("CheckDate");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/CombinedPay");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("CombinedPay");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }

                
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/IsFirstFinal");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("IsFirstFinal");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/PolicyName");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("PolicyName");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/CoverageType");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("CoverageType");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/Unit");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("Unit");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/LossType");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("LossType");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/CurrencyConversionDate");
               if (objTempNode == null)
               {
                   objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                   objTempNode = p_objUserPrefXML.CreateElement("CurrencyConversionDate");
                   objTempNode.SetAttribute("selected", "1");
                   objParentNode.AppendChild(objTempNode);
               }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/Offset");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("Offset");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }

                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/CheckTotal");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("CheckTotal");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/CheckMemo");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("CheckMemo");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/HoldReason");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("HoldReason");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/OriginalPayeeName");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("OriginalPayeeName");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/InvoiceAmount");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("InvoiceAmount");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/ReserveType");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("ReserveType");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/ReserveSubType");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("ReserveSubType");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
				objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/PayToTheOrderOf");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("PayToTheOrderOf");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/TransHistClaimant");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("TransHistClaimant");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/VoidReason");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("VoidReason");
                    objTempNode.SetAttribute("selected", "1");
                    objParentNode.AppendChild(objTempNode);
                }


                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/ReserveTypeHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("ReserveTypeHeader");
                    objTempNode.SetAttribute("value", "Reserve Type");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/ReserveSubTypeHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("ReserveSubTypeHeader");
                    objTempNode.SetAttribute("value", "Reserve Sub Type");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/ControlHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("ControlHeader");
                    objTempNode.SetAttribute("value", "Control #");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/CheckHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("CheckHeader");
                    objTempNode.SetAttribute("value", "Check #");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/TransDateHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("TransDateHeader");
                    objTempNode.SetAttribute("value", "Trans Date");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/TypeHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("TypeHeader");
                    objTempNode.SetAttribute("value", "Type");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/ClearedHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("ClearedHeader");
                    objTempNode.SetAttribute("value", "Cleared");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/VoidHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("VoidHeader");
                    objTempNode.SetAttribute("value", "Void");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/StopPayHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("StopPayHeader");
                    objTempNode.SetAttribute("value", "StopPay");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/StatusHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("StatusHeader");
                    objTempNode.SetAttribute("value", "Status");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/StopPayStatusHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("StopPayStatusHeader");
                    objTempNode.SetAttribute("value", "Stop Pay Status");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/PayeeHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("PayeeHeader");
                    objTempNode.SetAttribute("value", "Payee");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/CheckAmountHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("CheckAmountHeader");
                    objTempNode.SetAttribute("value", "Check Amount");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/FromDateHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("FromDateHeader");
                    objTempNode.SetAttribute("value", "From Date");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/ToDateHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("ToDateHeader");
                    objTempNode.SetAttribute("value", "To Date");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/InvoiceHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("InvoiceHeader");
                    objTempNode.SetAttribute("value", "Invoice #");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/TransactionTypeHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("TransactionTypeHeader");
                    objTempNode.SetAttribute("value", "Transaction Type");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/SplitAmountHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("SplitAmountHeader");
                    objTempNode.SetAttribute("value", "Split Amount");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/UserHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("UserHeader");
                    objTempNode.SetAttribute("value", "User");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/UserNameHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("UserNameHeader");
                    objTempNode.SetAttribute("value", "User Name");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/DistributionTypeHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("DistributionTypeHeader");
                    objTempNode.SetAttribute("value", "Distribution Type");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/CheckDateHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("CheckDateHeader");
                    objTempNode.SetAttribute("value", "Check Date");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/CombinedPayHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("CombinedPayHeader");
                    objTempNode.SetAttribute("value", "Combined Pay");
                    objParentNode.AppendChild(objTempNode);
                }

               
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/IsFirstFinalHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("IsFirstFinalHeader");
                    objTempNode.SetAttribute("value", "IsFirstFinal");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/PolicyNameHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("PolicyNameHeader");
                    objTempNode.SetAttribute("value", "Policy Name");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/CoverageTypeHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("CoverageTypeHeader");
                    objTempNode.SetAttribute("value", "Coverage Type");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/UnitHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("UnitHeader");
                    objTempNode.SetAttribute("value", "Unit");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/LossTypeHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("LossTypeHeader");
                    objTempNode.SetAttribute("value", "Loss Type");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/CurrencyConversionDateHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("CurrencyConversionDateHeader");
                    objTempNode.SetAttribute("value", "Currency Conversion Date");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/OffsetHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("OffsetHeader");
                    objTempNode.SetAttribute("value", "Offset");
                    objParentNode.AppendChild(objTempNode);
                }

                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/CheckTotalHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("CheckTotalHeader");
                    objTempNode.SetAttribute("value", "CheckTotal");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/CheckMemoHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("CheckMemoHeader");
                    objTempNode.SetAttribute("value", "CheckMemo");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/HoldReasonHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("HoldReasonHeader");
                    objTempNode.SetAttribute("value", "HoldReason");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/OriginalPayeeNameHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("OriginalPayeeNameHeader");
                    objTempNode.SetAttribute("value", "OriginalPayeeNameHeader");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/InvoiceAmountoHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("InvoiceAmountHeader");
                    objTempNode.SetAttribute("value", "InvoiceAmount");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig/DiarySupplemental");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/DiaryConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("DiarySupplemental");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/PayToTheOrderOfHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("PayToTheOrderOfHeader");
                    objTempNode.SetAttribute("value", "PayToTheOrderOf");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/TransHistClaimantHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("TransHistClaimantHeader");
                    objTempNode.SetAttribute("value", "TransHistClaimant");
                    objParentNode.AppendChild(objTempNode);
                }
                objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig/VoidReasonHeader");
                if (objTempNode == null)
                {
                    objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode("setting/PayHisConfig");
                    objTempNode = p_objUserPrefXML.CreateElement("VoidReasonHeader");
                    objTempNode.SetAttribute("value", "VoidReason");
                    objParentNode.AppendChild(objTempNode);
                }
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            catch (Exception p_objException)
            {
                
                throw new RMAppException(Globalization.GetString("WPA.CreateUserPreferXML.Err",m_iClientId), p_objException);
            }
            finally
            {
                objTempNode = null;
                objParentNode = null;
            }
        }

        private void CreateAndSetElement(XmlElement p_objParentNode, string p_sNodeName, string p_sText)
        {
            try
            {
                XmlElement objChildNode = null;
                this.CreateAndSetElement(p_objParentNode, p_sNodeName, p_sText, ref objChildNode);
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                
                throw new RMAppException(Globalization.GetString("ExecutiveSummary.CreateAndSetElement.Err",m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Create and Set the Text of the New Node.
        /// </summary>
        /// <param name="p_objParentNode">Parent node</param>
        /// <param name="p_sNodeName">Node Name</param>
        /// <param name="p_sText">Inner Text.</param>
        /// <param name="p_objChildNode">Child Node Refrence</param>
        private void CreateAndSetElement(XmlElement p_objParentNode, string p_sNodeName, string p_sText, ref XmlElement p_objChildNode)
        {
            try
            {
                CreateElement(p_objParentNode, p_sNodeName, ref p_objChildNode);
                p_objChildNode.InnerText = p_sText;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                
                throw new RMAppException(Globalization.GetString("ExecutiveSummary.CreateAndSetElement.Err",m_iClientId), p_objEx);
            }
        }

        
        ///// <summary>
        ///// Create new Element in the Xml Document.
        ///// </summary>
        ///// <param name="p_objParentNode">Parent node</param>
        ///// <param name="p_sNodeName">Node Name</param>
        ///// <param name="p_objChildNode">Refrence to the New Node Created.</param>
        private void CreateElement(XmlElement p_objParentNode, string p_sNodeName, ref XmlElement p_objChildNode)
        {
            try
            {
                p_objChildNode = p_objParentNode.OwnerDocument.CreateElement(p_sNodeName);
                p_objParentNode.AppendChild(p_objChildNode);
            }
            catch (Exception p_objEx)
            {
                
                throw new RMAppException(Globalization.GetString("HeaderConfig.CreateElement.Err",m_iClientId), p_objEx);
            }
        }

       
        /// <summary>
        /// Getting Diary Supplemental HeaderConfig from USER_PREF_XML
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        /// <returns></returns>
        public XmlDocument GetDiarySuppHeaderConfig(XmlDocument p_objXMLDocument)
        {
            StringBuilder sbSql = null;
            DbReader objReader = null;
            XmlElement objSelectElement = null;
            XmlElement objListElement = null;
            XmlElement objRowTxt = null;
            string sUserPrefsXML = string.Empty;
            XmlDocument objUserPrefXML = null;
            XmlElement objUserPrefElement = null;
            try
            {

                //Get WPA Diary Supplemental Field Option
                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//DiarySupplemental/WPADiarySuppFields");
                sbSql = new StringBuilder();
                sbSql.Append("SELECT USER_PROMPT , SYS_FIELD_NAME , FIELD_TYPE , FIELD_ID FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME = 'WPA_DIARY_ENTRY_SUPP' and FIELD_TYPE NOT IN (" + (int)SupplementalFieldTypes.SuppTypePrimaryKey + "," + (int)SupplementalFieldTypes.SuppTypeSecondaryKey + "," + (int)SupplementalFieldTypes.SuppTypeGrid + ",");
                sbSql.Append((int)SupplementalFieldTypes.SuppTypeMultiCode + "," + (int)SupplementalFieldTypes.SuppTypeMultiEntity + "," + (int)SupplementalFieldTypes.SuppTypeMultiState + "," + (int)SupplementalFieldTypes.SuppTypeUserLookup);
                sbSql.Append(") and DELETE_FLAG <> -1 ");
                objReader = DbFactory.GetDbReader(m_sConnectionString, sbSql.ToString());
                if (objReader != null)
                {
                    while (objReader.Read())
                    {
                        objRowTxt = p_objXMLDocument.CreateElement("FormFieldOption");
                        objRowTxt.SetAttribute("value", objReader["SYS_FIELD_NAME"].ToString() + "|" + objReader["FIELD_TYPE"].ToString() + "|" + objReader["FIELD_ID"].ToString());
                        objRowTxt.InnerText = objReader["USER_PROMPT"].ToString();
                        objSelectElement.AppendChild((XmlNode)objRowTxt);
                    }
                    if (objReader != null)
                        objReader.Dispose();
                }

                //Get WPA Diary Supplemental Caption Option
                sbSql = new StringBuilder();
                sbSql.Append("SELECT PREF_XML FROM USER_PREF_XML WHERE USER_ID = " + m_iUserId);
                objReader = DbFactory.GetDbReader(m_sConnectionString, sbSql.ToString());

                if (objReader.Read())
                    sUserPrefsXML = Claims.Common.Conversion.ConvertObjToStr(objReader.GetValue("PREF_XML"));
                objReader.Close();
                sUserPrefsXML = sUserPrefsXML.Trim();
                objUserPrefXML = new XmlDocument();

                if (sUserPrefsXML != "")
                {
                    objUserPrefXML.LoadXml(sUserPrefsXML);
                    objUserPrefElement = (XmlElement)objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/DiarySupplemental");

                    objListElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//DiarySupplemental/WPADiarySuppFieldsCaption");

                    if (objUserPrefElement != null)
                    {
                        foreach (XmlNode objNode in objUserPrefElement)
                        {
                            if (objNode != null && objNode.Attributes != null)
                            {
                                objRowTxt = p_objXMLDocument.CreateElement("FormListOption");
                                objRowTxt.SetAttribute("value", objNode.Attributes["value"].Value + "|" + objNode.Attributes["type"].Value + "|" + objNode.Attributes["field_id"].Value);
                                objRowTxt.InnerText = objNode.InnerText;
                                objListElement.AppendChild((XmlNode)objRowTxt);
                            }
                        }
                    }
                }

                return p_objXMLDocument;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("HeaderConfig.GetDiarySuppHeaderConfig.Error"), p_objEx);
            }
            finally
            {
                if (objReader != null)
                {
                    objReader.Dispose();
                }
                p_objXMLDocument = null;
                objUserPrefXML = null;
                objSelectElement = null;
                objListElement = null;
                objUserPrefElement = null;
            }
        }

        /// <summary>
        /// Saving the Diary Supplemental Header Config in USER_PREF_XML table.
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        /// <returns></returns>
        public XmlDocument SaveDiarySuppHeaderConfig(XmlDocument p_objXMLDocument)
        {
            StringBuilder sbSql = null;
            DbReader objReader = null;
            XmlElement objListElement = null;
            string sUserPrefsXML = string.Empty;
            XmlDocument objUserPrefXML = null;

            try
            {
                sbSql = new StringBuilder();
                sbSql.Append("SELECT PREF_XML FROM USER_PREF_XML WHERE USER_ID = " + m_iUserId);
                objReader = DbFactory.GetDbReader(m_sConnectionString, sbSql.ToString());

                if (objReader.Read())
                    sUserPrefsXML = Claims.Common.Conversion.ConvertObjToStr(objReader.GetValue("PREF_XML"));
                objReader.Close();
                sUserPrefsXML = sUserPrefsXML.Trim();
                objUserPrefXML = new XmlDocument();

                if (sUserPrefsXML != "")
                {
                    objUserPrefXML.LoadXml(sUserPrefsXML);

                    CreateUserPreferXML(objUserPrefXML);

                    objListElement = (XmlElement)objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/DiarySupplemental");

                    if (objListElement != null)
                    {
                        objListElement.RemoveAll();

                        XmlNodeList tempNodes = p_objXMLDocument.SelectNodes("DiarySupplemental/option");
                        if (tempNodes != null && tempNodes.Count > 0)
                            foreach (XmlNode objNode in tempNodes)
                            {
                                //necessary for crossing XmlDocument contexts
                                XmlNode importNode = objUserPrefXML.ImportNode(objNode, false);
                                importNode.InnerText = objNode.InnerText;
                                objListElement.AppendChild(importNode);
                            }
                    }

                    this.SaveUserPrefersXmlToDb(objUserPrefXML.OuterXml, Convert.ToInt32(m_iUserId));
                }
                return p_objXMLDocument;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("HeaderConfig.SaveDiarySuppHeaderConfig.Error"), p_objEx);
            }
            finally
            {
                if (objReader != null)
                {
                    objReader.Dispose();
                }
                p_objXMLDocument = null;
                objUserPrefXML = null;
                objListElement = null;
            }
        }
        
    }

    public enum SupplementalFieldTypes : int
    {
        SuppTypePrimaryKey = 7,
        SuppTypeSecondaryKey = 20,
        SuppTypeGrid = 17,
        SuppTypeMultiCode = 14,
        SuppTypeMultiEntity = 16,
        SuppTypeMultiState = 15,
        SuppTypeUserLookup = 22
    }
}
