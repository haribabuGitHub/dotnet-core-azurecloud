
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
        private readonly int m_iClientId = 0;
        internal struct HeaderConfig
        {


            internal bool Priority { get; set; }
            internal bool Text { get; set; }
            internal bool WorkActivity { get; set; }
            
            internal bool NotRoutable { get; set; }
            internal bool NotRollable { get; set; }
            internal bool Department { get; set; }
            internal bool Due { get; set; }
            internal bool AttachedRecord { get; set; }
            internal bool ClaimStatus { get; set; }
            internal bool Claimant { get; set; }
            internal string PriorityHeader { get; set; }
            internal string TextHeader { get; set; }
            internal string WorkActivityHeader { get; set; }
            
            internal string NotRoutableHeader { get; set; }
            internal string NotRollableHeader { get; set; }
            internal string DepartmentHeader { get; set; }
            internal string DueHeader { get; set; }
            internal string AttachedRecordHeader { get; set; }
            internal string ClaimStatusHeader { get; set; }
            internal string ClaimantHeader { get; set; }
            internal bool AssignedUser { get; set; }
            internal bool AssigningUser { get; set; }
            internal string AssignedUserHeader { get; set; }
            internal string AssigningUserHeader { get; set; }
            
            internal bool ParentRecord { get; set; }
            internal string ParentRecordHeader { get; set; }
            internal bool Control { get; set; }
            internal bool Check { get; set; }
            internal bool TransDate { get; set; }
            internal bool Type { get; set; }
            internal bool Cleared { get; set; }
            internal bool Void { get; set; }
            internal bool StopPay { get; set; }
            internal bool Status { get; set; }
            internal bool StopPayStatus { get; set; }
            internal bool Payee { get; set; }
            internal bool CheckAmount { get; set; }
            internal bool FromDate { get; set; }
            internal bool ToDate { get; set; }
            internal bool Invoice { get; set; }
            internal bool TransactionType { get; set; }
            internal bool SplitAmount { get; set; }
            internal bool User { get; set; }
            internal bool UserName { get; set; }
            internal bool DistributionType { get; set; }
            internal bool CheckDate { get; set; }
            internal bool CombinedPay { get; set; }
            internal bool IsFirstFinal { get; set; }
            internal bool PolicyName { get; set; }
            internal bool CoverageType { get; set; }
            internal bool Unit { get; set; }
            internal bool LossType { get; set; }
            internal bool Offset { get; set; } 
            internal bool CheckTotal { get; set; }
            internal bool CurrencyConversionDate { get; set; }
            internal bool InvoiceAmount { get; set; } 
            internal bool CheckMemo { get; set; } 
            internal bool HoldReason{ get; set; }
            internal bool ReserveType { get; set; }
            internal bool ReserveSubType { get; set; }
            internal bool PayToTheOrderOf { get; set; }

            internal bool TransHistClaimant { get; set; }
            internal bool VoidReason { get; set; } 
            internal string ControlHeader { get; set; }
            internal string CheckHeader { get; set; }
            internal string TransDateHeader { get; set; }
            internal string TypeHeader { get; set; }
            internal string ClearedHeader { get; set; }
            internal string VoidHeader { get; set; }
            internal string StopPayHeader { get; set; }
            internal string StatusHeader { get; set; }
            internal string StopPayStatusHeader { get; set; }
            internal string PayeeHeader { get; set; }
            internal string CheckAmountHeader { get; set; }
            internal string FromDateHeader { get; set; }
            internal string ToDateHeader { get; set; }
            internal string InvoiceHeader { get; set; }
            internal string TransactionTypeHeader { get; set; }
            internal string SplitAmountHeader { get; set; }
            internal string UserHeader { get; set; }
            internal string UserNameHeader { get; set; }//rma 21291
            internal string CheckDateHeader { get; set; }
            internal string CombinedPayHeader { get; set; }
            internal string DistributionTypeHeader { get; set; } 
            internal string IsFirstFinalHeader { get; set; }
            internal string PolicyNameHeader { get; set; }
            internal string CoverageTypeHeader { get; set; }
            internal string UnitHeader { get; set; }
            internal string LossTypeHeader { get; set; }
            internal string CurrencyConversionDateHeader { get; set; }
            internal string OffsetHeader { get; set; } 
            internal string CheckTotalHeader { get; set; } 

            internal string InvoiceAmountHeader { get; set; } 
			internal string CheckMemoHeader { get; set; }
            internal string HoldReasonHeader { get; set; } 
            internal string ReserveTypeHeader { get; set; }
            internal string ReserveSubTypeHeader { get; set; }
            internal string PayToTheOrderOfHeader { get; set; }
            internal string TransHistClaimantHeader { get; set; }
            internal string VoidReasonHeader { get; set; }
			 internal bool OriginalPayeeName { get; set; }
			 internal string OriginalPayeeNameHeader { get; set; }
        }
        
       private readonly string m_sConnectionString ;
       private readonly int m_iUserId;

        /// <summary>
        /// IConfiguration Service
        /// </summary>
        private readonly IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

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
            string sSQL;
            string sUserPrefsXML = string.Empty;
            XmlDocument objUserPrefXML;
            LocalCache objCache;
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
                DiaryHeaderConfiguration(objUserPrefXML);

                objCache = new LocalCache(m_sConnectionString, m_iClientId, localConfig, connectionStrings);
                CreateSetElement(objRootNode, objCache, objSysSettings);
                NewMethod(objUserPrefXML);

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
                if (objReader != null)
                {
                    objReader.Dispose();
                }
            }
            return objOutDoc;
        }

        private void NewMethod(XmlDocument objUserPrefXML)
        {
            m_Headerconfig.Control= GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/Control/@selected");

            m_Headerconfig.Check = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/Check/@selected");
            
            m_Headerconfig.TransDate = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/TransDate/@selected");
            
            m_Headerconfig.Type = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/Type/@selected");
            
            m_Headerconfig.Cleared = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/Type/@selected");
            
            m_Headerconfig.Void = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/Void/@selected");
            
            m_Headerconfig.StopPay = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/StopPay/@selected");
            
            m_Headerconfig.Status = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/Status/@selected");
            
            m_Headerconfig.StopPayStatus = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/StopPayStatus/@selected");
            
            m_Headerconfig.Payee = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/Payee/@selected");
            
            m_Headerconfig.CheckAmount = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/CheckAmount/@selected");
            
            m_Headerconfig.FromDate = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/FromDate/@selected");
            
            m_Headerconfig.ToDate = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/ToDate/@selected");
            
            m_Headerconfig.Invoice = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/Invoice/@selected");
            
            m_Headerconfig.TransactionType = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/TransactionType/@selected");
            
            m_Headerconfig.SplitAmount = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/SplitAmount/@selected");
            
            m_Headerconfig.User = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/User/@selected");
            
            m_Headerconfig.UserName = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/UserName/@selected");
            
            m_Headerconfig.DistributionType = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/DistributionType/@selected");
            
            m_Headerconfig.CheckDate = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/CheckDate/@selected");
            
            m_Headerconfig.CombinedPay = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/CombinedPay/@selected");
            
            m_Headerconfig.IsFirstFinal = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/IsFirstFinal/@selected");
            
            m_Headerconfig.PolicyName = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/PolicyName/@selected");
            
            m_Headerconfig.CoverageType = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/CoverageType/@selected");
            
            m_Headerconfig.Unit = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/Unit/@selected");
            
            m_Headerconfig.LossType = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/LossType/@selected");
            
            m_Headerconfig.CurrencyConversionDate = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/CurrencyConversionDate/@selected");
            
            m_Headerconfig.Offset = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/Offset/@selected");
            
            m_Headerconfig.CheckMemo = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/CheckMemo/@selected");
            
            m_Headerconfig.HoldReason = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/HoldReason/@selected");
            
            m_Headerconfig.OriginalPayeeName = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/OriginalPayeeName/@selected");
            
            m_Headerconfig.InvoiceAmount = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/InvoiceAmount/@selected");
            
            m_Headerconfig.CheckTotal = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/CheckTotal/@selected");
            
            m_Headerconfig.ReserveType = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/ReserveType/@selected", true);
            
            m_Headerconfig.PayToTheOrderOf = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/PayToTheOrderOf/@selected");
            
            m_Headerconfig.ReserveSubType = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/ReserveSubType/@selected", true);
            
            m_Headerconfig.TransHistClaimant = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/TransHistClaimant/@selected");
            
            m_Headerconfig.VoidReason = GetBooleanNodeValue(objUserPrefXML, "//setting/PayHisConfig/VoidReason/@selected");
            
            m_Headerconfig.ControlHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/ControlHeader/@value", "Control #");
            
            m_Headerconfig.CheckHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/CheckHeader/@value", "Check #");
            
            m_Headerconfig.TransDateHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/TransDateHeader/@value", "Trans Date");
            
            m_Headerconfig.TypeHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/TypeHeader/@value", "Type");
            
            m_Headerconfig.ClearedHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/ClearedHeader/@value", "Cleared?");
            
            m_Headerconfig.VoidHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/VoidHeader/@value", "Void?");
            
            m_Headerconfig.StopPayHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/StopPayHeader/@value", "Stop Pay");
            
            m_Headerconfig.StatusHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/StatusHeader/@value", "Status");
            
            m_Headerconfig.StopPayStatusHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/StopPayStatusHeader/@value", "Stop Pay status");
            
            m_Headerconfig.PayeeHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/PayeeHeader/@value", "Payee");
            
            m_Headerconfig.CheckAmountHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/CheckAmountHeader/@value", "Check Amount");
            
            m_Headerconfig.FromDateHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/FromDateHeader/@value", "From Date");
            
            m_Headerconfig.ToDateHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/ToDateHeader/@value", "To Date");
            
            m_Headerconfig.InvoiceHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/InvoiceHeader/@value", "Invoice #");
            
            m_Headerconfig.TransactionTypeHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/TransactionTypeHeader/@value", "Transaction Type");
            
            m_Headerconfig.SplitAmountHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/SplitAmountHeader/@value", "Split Amount");
            
            m_Headerconfig.UserHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/UserHeader/@value", "User");
            
            m_Headerconfig.UserNameHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/UserNameHeader/@value", "User Name");
            
            m_Headerconfig.DistributionTypeHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/DistributionTypeHeader/@value", "Distribution Type");
            
            m_Headerconfig.CheckDateHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/CheckHeader/@value", "Check Date");
            
            m_Headerconfig.CombinedPayHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/CombinedPayHeader/@value", "Combined Payment?");
            
            m_Headerconfig.IsFirstFinalHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/IsFirstFinalHeader/@value", "IsFirstFinal?");
            
            m_Headerconfig.PolicyNameHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/PolicyNameHeader/@value", "Policy Name");
            
            m_Headerconfig.CoverageTypeHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/CoverageTypeHeader/@value", "Coverage Type");
            
            m_Headerconfig.UnitHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/UnitHeader/@value", "Unit");
            
            m_Headerconfig.LossTypeHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/CheckHeader/@value", "Loss Type");
            
            m_Headerconfig.CurrencyConversionDateHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/CurrencyConversionDateHeader/@value", "Currency Conversion Date");
            
            m_Headerconfig.OffsetHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/OffsetHeader/@value", "Offset");
            
            m_Headerconfig.CheckMemoHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/CheckMemoHeader/@value", "Check Memo");
            
            m_Headerconfig.HoldReasonHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/HoldReasonHeader/@value", "Hold Reason");
            
            m_Headerconfig.OriginalPayeeNameHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/OriginalPayeeNameHeader/@value", "Original Payee Name");
            
            m_Headerconfig.InvoiceAmountHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/InvoiceAmountHeader/@value", "Invoice Amount");
            
            m_Headerconfig.CheckTotalHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/CheckTotalHeader/@value", "Check Total");
            
            m_Headerconfig.ReserveTypeHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/ReserveTypeHeader/@value", "Reserve Type");
            
            m_Headerconfig.PayToTheOrderOfHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/PayToTheOrderOfHeader/@value", "Pay To The Order Of");
            
            m_Headerconfig.ReserveSubTypeHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/ReserveSubTypeHeader/@value", "Reserve Sub Type");
            
            m_Headerconfig.TransHistClaimantHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/TransHistClaimantHeader/@value", "Claimant");
         
            m_Headerconfig.VoidReasonHeader = GetNodeValue(objUserPrefXML, "//setting/PayHisConfig/VoidReasonHeader/@value", "Void Reason");
        }

        private void CreateSetElement(XmlElement objRootNode, LocalCache objCache, SysSettings objSysSettings)
        {
            StringBuilder sbSQL = new StringBuilder();

            sbSQL.Append("SELECT COUNT(*) FROM SYS_PARMS_LOB WHERE  ALLOW_TO_APPLY_DED = -1 AND LINE_OF_BUS_CODE IN ( ");
            sbSQL.Append(objCache.GetCodeId("GC", "LINE_OF_BUSINESS").ToString() + "," + objCache.GetCodeId("WC", "LINE_OF_BUSINESS").ToString() + ")");

            object oDedAppl = DbFactory.ExecuteScalar(m_sConnectionString, sbSQL.ToString());
            int DedApplicableCount = Conversion.CastToType<int>(Convert.ToString(oDedAppl), out _);
            if (DedApplicableCount > 0)
            {
                this.CreateAndSetElement(objRootNode, "DeductibleApplicable", Boolean.TrueString);
            }
            else
            {
                this.CreateAndSetElement(objRootNode, "DeductibleApplicable", Boolean.FalseString);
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
        }

        private string GetValue(XmlDocument p_objDocument, string p_sNodeName)
        {
            XmlElement objNode;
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
            return (sValue);
        }
        public void SetHeaderConfig(XmlDocument p_objInputDoc)
        {
            XmlDocument objUserPrefXML;
            DbReader objReader = null;
            string sUserPrefsXML = "";
            string sSQL;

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
                HeaderConfigRetriveData(p_objInputDoc);

                objUserPrefXML = CreateUserPreferXML(objUserPrefXML);

                //For Diary Configuration
                objUserPrefXML = GetUserPrefXML(p_objInputDoc, objUserPrefXML);


                //For Payment History Configuration
                objUserPrefXML= GetUserPrefXMLPaymentHistory(p_objInputDoc, objUserPrefXML);
                this.SaveUserPrefersXmlToDb(objUserPrefXML.OuterXml, Convert.ToInt32(m_iUserId));
            }
            catch (RMAppException p_objException)
            {
                RMAppException p_objException1 = p_objException;
                throw p_objException1;
            }
            catch (Exception p_objException)
            {
                
                throw new RMAppException(Globalization.GetString("HeaderConfig.SaveUserPreference.Err",m_iClientId), p_objException);
            }
            finally
            {

                if (objReader != null)
                {
                    objReader.Dispose();
                }

            }
        }

        private XmlDocument GetUserPrefXMLPaymentHistory(XmlDocument p_objInputDoc, XmlDocument objUserPrefXML)
        {
            
            if (p_objInputDoc.SelectSingleNode("//PayHisConfig/@selected").Value == "1")
            {
                objUserPrefXML = UserPrefXMLPayHisConfig(objUserPrefXML);

                return objUserPrefXML;
            }
            return objUserPrefXML;
        }

        private XmlDocument UserPrefXMLPayHisConfig(XmlDocument objUserPrefXML)
        {
            objUserPrefXML = UserPrefXMLPayHisConfigMethod1(objUserPrefXML);

            objUserPrefXML= UserPrefXMLPayHisConfigMethod2(objUserPrefXML);

            return objUserPrefXML;
        }

        private XmlDocument UserPrefXMLPayHisConfigMethod2(XmlDocument objUserPrefXML)
        {
            XmlNode objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/HoldReason/@selected");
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

            return objUserPrefXML;
        }

        private XmlDocument UserPrefXMLPayHisConfigMethod1(XmlDocument objUserPrefXML)
        {
            XmlNode objNode;
            objUserPrefXML = NewMethod1(objUserPrefXML);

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
            return objUserPrefXML;
        }

        private XmlDocument NewMethod1(XmlDocument objUserPrefXML)
        {
            XmlNode objNode = objUserPrefXML.SelectSingleNode("//setting/PayHisConfig/Control/@selected");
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
            return objUserPrefXML;
        }

        private XmlDocument GetUserPrefXML(XmlDocument p_objInputDoc, XmlDocument objUserPrefXML)
        {
            if (p_objInputDoc.SelectSingleNode("//DiaryConfig/@selected").Value == "1")
            {
                objUserPrefXML = GetUserPrefXMLDiaryConfig(objUserPrefXML);
            }

            return objUserPrefXML;
        }

        private XmlDocument GetUserPrefXMLDiaryConfig(XmlDocument objUserPrefXML)
        {
            XmlNode objNode = objUserPrefXML.SelectSingleNode("//setting/DiaryConfig/Priority/@selected");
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

            return objUserPrefXML;
        }

        private void HeaderConfigRetriveData(XmlDocument p_objInputDoc)
        {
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
        }

        private void SaveUserPrefersXmlToDb(string p_sUserPrefXml, int p_iUserId)
        {
            DbConnection objConn = null;
            DbWriter objWriter ;
            string sSQL;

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
                RMAppException p_objException1 = p_objException;
                throw p_objException1;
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
                }
            }
        }

        private XmlDocument CreateUserPreferXML(XmlDocument p_objUserPrefXML)
        {
            XmlElement objTempNode;
            XmlElement objParentNode;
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
                
                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/ShowActiveDiaryChecked", "setting/DiaryConfig", "ShowActiveDiaryChecked", "selected", "0");

                
                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/ShowNotes", "setting/DiaryConfig", "ShowNotes", "selected", "1");
                
                
                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/Priority", "setting/DiaryConfig", "Priority", "selected", "1");

                
                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/Text", "setting/DiaryConfig", "Text", "selected", "1");

                
                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/WorkActivity", "setting/DiaryConfig", "WorkActivity", "selected", "1");

                
                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/NotRoutable", "setting/DiaryConfig", "NotRoutable", "selected", "1");

                
                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/NotRollable", "setting/DiaryConfig", "NotRollable", "selected", "1");

                
                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/Due", "setting/DiaryConfig", "Due", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/Claimant", "setting/DiaryConfig", "Claimant", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/ClaimStatus", "setting/DiaryConfig", "ClaimStatus", "selected", "1");
               
                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/Department", "setting/DiaryConfig", "Department", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/AttachedRecord", "setting/DiaryConfig", "AttachedRecord", "selected", "1");

                
                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/ParentRecord", "setting/DiaryConfig", "ParentRecord", "selected", "1");

                
                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/PriorityHeader", "setting/DiaryConfig", "PriorityHeader", "value", "Priority");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/TextHeader", "setting/DiaryConfig", "TextHeader", "value", "Task Name");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/WorkActivityHeader", "setting/DiaryConfig", "WorkActivityHeader", "value", "Work Activity");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/NotRoutableHeader", "setting/DiaryConfig", "NotRoutableHeader", "value", "Not Routable");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/NotRollableHeader", "setting/DiaryConfig", "NotRollableHeader", "value", "Not Rollable");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/DueHeader", "setting/DiaryConfig", "DueHeader", "value", "Due");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/ClaimantHeader", "setting/DiaryConfig", "ClaimantHeader", "value", "Claimant");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/ClaimStatusHeader", "setting/DiaryConfig", "ClaimStatusHeader", "value", "Claim Status");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/DepartmentHeader", "setting/DiaryConfig", "DepartmentHeader", "value", "Department");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/AttachedRecordHeader", "setting/DiaryConfig", "AttachedRecordHeader", "value", "Attached Record");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/ParentRecordHeader", "setting/DiaryConfig", "ParentRecordHeader", "value", "Parent Record");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/ColspanValue", "setting/DiaryConfig", "ColspanValue", "value", "0");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/CalendarView", "setting/DiaryConfig", "CalendarView", "value", "0");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/UserSortOrder", "setting/DiaryConfig", "UserSortOrder", "value", "0");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/ShowRegarding", "setting/DiaryConfig", "ShowRegarding", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/AssignedUser", "setting/DiaryConfig", "AssignedUser", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/AssigningUser", "setting/DiaryConfig", "AssigningUser", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/AssignedUserHeader", "setting/DiaryConfig", "AssignedUserHeader", "value", "Assigned User");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/AssigningUserHeader", "setting/DiaryConfig", "AssigningUserHeader", "value", "Assigning User");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig", "setting", "PayHisConfig", "", "");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/Control", "setting/PayHisConfig", "Control", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/Check", "setting/PayHisConfig", "Check", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/TransDate", "setting/PayHisConfig", "TransDate", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/Type", "setting/PayHisConfig", "Type", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/Cleared", "setting/PayHisConfig", "Cleared", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/Void", "setting/PayHisConfig", "Void", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/StopPay", "setting/PayHisConfig", "StopPay", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/Status", "setting/PayHisConfig", "Status", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/StopPayStatus", "setting/PayHisConfig", "StopPayStatus", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/Payee", "setting/PayHisConfig", "Payee", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/CheckAmount", "setting/PayHisConfig", "CheckAmount", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/FromDate", "setting/PayHisConfig", "FromDate", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/ToDate", "setting/PayHisConfig", "ToDate", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/Invoice", "setting/PayHisConfig", "Invoice", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/TransactionType", "setting/PayHisConfig", "TransactionType", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/SplitAmount", "setting/PayHisConfig", "SplitAmount", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/User", "setting/PayHisConfig", "User", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/UserName", "setting/PayHisConfig", "UserName", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/DistributionType", "setting/PayHisConfig", "DistributionType", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/CheckDate", "setting/PayHisConfig", "CheckDate", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/CombinedPay", "setting/PayHisConfig", "CombinedPay", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/IsFirstFinal", "setting/PayHisConfig", "IsFirstFinal", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/PolicyName", "setting/PayHisConfig", "PolicyName", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/CoverageType", "setting/PayHisConfig", "CoverageType", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/Unit", "setting/PayHisConfig", "Unit", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/LossType", "setting/PayHisConfig", "LossType", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/CurrencyConversionDate", "setting/PayHisConfig", "CurrencyConversionDate", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/Offset", "setting/PayHisConfig", "Offset", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/CheckTotal", "setting/PayHisConfig", "CheckTotal", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/CheckMemo", "setting/PayHisConfig", "CheckMemo", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/HoldReason", "setting/PayHisConfig", "HoldReason", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/OriginalPayeeName", "setting/PayHisConfig", "OriginalPayeeName", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/InvoiceAmount", "setting/PayHisConfig", "InvoiceAmount", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/ReserveType", "setting/PayHisConfig", "ReserveType", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/ReserveSubType", "setting/PayHisConfig", "ReserveSubType", "selected", "1");
        
                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/PayToTheOrderOf", "setting/PayHisConfig", "PayToTheOrderOf", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/TransHistClaimant", "setting/PayHisConfig", "TransHistClaimant", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/VoidReason", "setting/PayHisConfig", "VoidReason", "selected", "1");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/ReserveTypeHeader", "setting/PayHisConfig", "ReserveTypeHeader", "value", "Reserve Type");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/ReserveSubTypeHeader", "setting/PayHisConfig", "ReserveSubTypeHeader", "value", "Reserve Sub Type");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/ControlHeader", "setting/PayHisConfig", "ControlHeader", "value", "Control #");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/CheckHeader", "setting/PayHisConfig", "CheckHeader", "value", "Check #");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/TransDateHeader", "setting/PayHisConfig", "TransDateHeader", "value", "Trans Date");
            
                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/TypeHeader", "setting/PayHisConfig", "TypeHeader", "value", "Type");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/ClearedHeader", "setting/PayHisConfig", "ClearedHeader", "value", "Cleared");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/VoidHeader", "setting/PayHisConfig", "VoidHeader", "value", "Void");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/StopPayHeader", "setting/PayHisConfig", "StopPayHeader", "value", "StopPay");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/StatusHeader", "setting/PayHisConfig", "StatusHeader", "value", "Status");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/StopPayStatusHeader", "setting/PayHisConfig", "StopPayStatusHeader", "value", "Stop Pay Status");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/PayeeHeader", "setting/PayHisConfig", "PayeeHeader", "value", "Payee");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/CheckAmountHeader", "setting/PayHisConfig", "CheckAmountHeader", "value", "Check Amount");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/FromDateHeader", "setting/PayHisConfig", "FromDateHeader", "value", "From Date");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/ToDateHeader", "setting/PayHisConfig", "ToDateHeader", "value", "To Date");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/InvoiceHeader", "setting/PayHisConfig", "InvoiceHeader", "value", "Invoice #");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/TransactionTypeHeader", "setting/PayHisConfig", "TransactionTypeHeader", "value", "Transaction Type");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/SplitAmountHeader", "setting/PayHisConfig", "SplitAmountHeader", "value", "Split Amount");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/UserHeader", "setting/PayHisConfig", "UserHeader", "value", "User");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/UserNameHeader", "setting/PayHisConfig", "UserNameHeader", "value", "User Name");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/DistributionTypeHeader", "setting/PayHisConfig", "DistributionTypeHeader", "value", "Distribution Type");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/CheckDateHeader", "setting/PayHisConfig", "CheckDateHeader", "value", "Check Date");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/CombinedPayHeader", "setting/PayHisConfig", "CombinedPayHeader", "value", "Combined Pay");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/IsFirstFinalHeader", "setting/PayHisConfig", "IsFirstFinalHeader", "value", "IsFirstFinal");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/PolicyNameHeader", "setting/PayHisConfig", "PolicyNameHeader", "value", "Policy Name");
 
                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/CoverageTypeHeader", "setting/PayHisConfig", "CoverageTypeHeader", "value", "Coverage Type");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/UnitHeader", "setting/PayHisConfig", "UnitHeader", "value", "Unit");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/LossTypeHeader", "setting/PayHisConfig", "LossTypeHeader", "value", "Loss Type");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/CurrencyConversionDateHeader", "setting/PayHisConfig", "CurrencyConversionDateHeader", "value", "Currency Conversion Date");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/OffsetHeader", "setting/PayHisConfig", "OffsetHeader", "value", "Offset");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/CheckTotalHeader", "setting/PayHisConfig", "CheckTotalHeader", "value", "CheckTotal");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/CheckMemoHeader", "setting/PayHisConfig", "CheckMemoHeader", "value", "CheckMemo");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/HoldReasonHeader", "setting/PayHisConfig", "HoldReasonHeader", "value", "HoldReason");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/OriginalPayeeNameHeader", "setting/PayHisConfig", "OriginalPayeeNameHeader", "value", "OriginalPayeeNameHeader");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/InvoiceAmountoHeader", "setting/PayHisConfig", "InvoiceAmountoHeader", "value", "InvoiceAmount");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/DiaryConfig/DiarySupplemental", "setting/DiaryConfig", "DiarySupplemental", "", "");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/PayToTheOrderOfHeader", "setting/PayHisConfig", "PayToTheOrderOfHeader", "value", "PayToTheOrderOf");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/TransHistClaimantHeader", "setting/PayHisConfig", "TransHistClaimantHeader", "value", "TransHistClaimant");

                p_objUserPrefXML = CreateparentAndApped(p_objUserPrefXML, "setting/PayHisConfig/VoidReasonHeader", "setting/PayHisConfig", "VoidReasonHeader", "value", "VoidReason");
                return p_objUserPrefXML;
            }
            catch (RMAppException p_objException)
            {
                RMAppException p_objException1 = p_objException;
                throw p_objException1;
            }
            catch (Exception p_objException)
            {
                
                throw new RMAppException(Globalization.GetString("WPA.CreateUserPreferXML.Err",m_iClientId), p_objException);
            }

        }

        private XmlDocument CreateparentAndApped(XmlDocument p_objUserPrefXML, string Key, string node,string elem , string attr, string attrvalue)
        {
            XmlElement objTempNode = (XmlElement)p_objUserPrefXML.SelectSingleNode(Key);
            if (objTempNode == null)
            {
                XmlElement objParentNode = (XmlElement)p_objUserPrefXML.SelectSingleNode(node);
                objTempNode = p_objUserPrefXML.CreateElement(elem);
                objTempNode.SetAttribute(attr, attrvalue);
                objParentNode.AppendChild(objTempNode);
            }
            return p_objUserPrefXML;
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
                RMAppException p_objEx1 = p_objEx;
                throw p_objEx1;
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
                RMAppException p_objEx1 = p_objEx;
                throw p_objEx1;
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
            StringBuilder sbSql;
            XmlElement objSelectElement;

            XmlElement objRowTxt;
            string sUserPrefsXML = string.Empty;
            XmlDocument objUserPrefXML;
            try
            {

                //Get WPA Diary Supplemental Field Option
                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//DiarySupplemental/WPADiarySuppFields");
                sbSql = new StringBuilder();
                sbSql.Append("SELECT USER_PROMPT , SYS_FIELD_NAME , FIELD_TYPE , FIELD_ID FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME = 'WPA_DIARY_ENTRY_SUPP' and FIELD_TYPE NOT IN (" + (int)SupplementalFieldTypes.SuppTypePrimaryKey + "," + (int)SupplementalFieldTypes.SuppTypeSecondaryKey + "," + (int)SupplementalFieldTypes.SuppTypeGrid + ",");
                sbSql.Append((int)SupplementalFieldTypes.SuppTypeMultiCode + "," + (int)SupplementalFieldTypes.SuppTypeMultiEntity + "," + (int)SupplementalFieldTypes.SuppTypeMultiState + "," + (int)SupplementalFieldTypes.SuppTypeUserLookup);
                sbSql.Append(") and DELETE_FLAG <> -1 ");
                using (DbReader objReader = DbFactory.GetDbReader(m_sConnectionString, sbSql.ToString()))
                {

                    while (objReader.Read())
                    {
                        objRowTxt = p_objXMLDocument.CreateElement("FormFieldOption");
                        objRowTxt.SetAttribute("value", objReader["SYS_FIELD_NAME"].ToString() + "|" + objReader["FIELD_TYPE"].ToString() + "|" + objReader["FIELD_ID"].ToString());
                        objRowTxt.InnerText = objReader["USER_PROMPT"].ToString();
                        objSelectElement.AppendChild((XmlNode)objRowTxt);
                    }
                }

                //Get WPA Diary Supplemental Caption Option
                sbSql = new StringBuilder();
                sbSql.Append("SELECT PREF_XML FROM USER_PREF_XML WHERE USER_ID = " + m_iUserId);
                using (DbReader objReader = DbFactory.GetDbReader(m_sConnectionString, sbSql.ToString()))
                {
                    if (objReader.Read())
                    {
                        sUserPrefsXML = Claims.Common.Conversion.ConvertObjToStr(objReader.GetValue("PREF_XML"));
                    }
                }
                sUserPrefsXML = sUserPrefsXML.Trim();
                objUserPrefXML = new XmlDocument();

                if (!string.IsNullOrEmpty(sUserPrefsXML))
                {
                    objUserPrefXML.LoadXml(sUserPrefsXML);
                    p_objXMLDocument = CreateFormListOption(p_objXMLDocument,objUserPrefXML);
                }

                return p_objXMLDocument;
            }
            catch (RMAppException p_objEx)
            {
                RMAppException p_objEx1 = p_objEx;
                throw p_objEx1;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("HeaderConfig.GetDiarySuppHeaderConfig.Error"), p_objEx);
            }
        }

        private void DiaryHeaderConfiguration(XmlDocument objUserPrefXML)
        {
            
            m_Headerconfig.Priority = GetBooleanNodeValue(objUserPrefXML, "//setting/DiaryConfig/Priority/@selected");
            m_Headerconfig.Text = GetBooleanNodeValue(objUserPrefXML, "//setting/DiaryConfig/Text/@selected");
            m_Headerconfig.AttachedRecord = GetBooleanNodeValue(objUserPrefXML, "//setting/DiaryConfig/AttachedRecord/@selected");
            m_Headerconfig.ParentRecord = GetBooleanNodeValue(objUserPrefXML, "//setting/DiaryConfig/ParentRecord/@selected");
            m_Headerconfig.Claimant = GetBooleanNodeValue(objUserPrefXML, "//setting/DiaryConfig/Claimant/@selected");
            m_Headerconfig.ClaimStatus = GetBooleanNodeValue(objUserPrefXML, "//setting/DiaryConfig/ClaimStatus/@selected");
            m_Headerconfig.Department = GetBooleanNodeValue(objUserPrefXML, "//setting/DiaryConfig/Department/@selected");
            m_Headerconfig.Due = GetBooleanNodeValue(objUserPrefXML, "//setting/DiaryConfig/Due/@selected");
            m_Headerconfig.WorkActivity = GetBooleanNodeValue(objUserPrefXML, "//setting/DiaryConfig/WorkActivity/@selected");
            m_Headerconfig.NotRoutable = GetBooleanNodeValue(objUserPrefXML, "//setting/DiaryConfig/NotRoutable/@selected");
            m_Headerconfig.NotRollable = GetBooleanNodeValue(objUserPrefXML, "//setting/DiaryConfig/NotRollable/@selected");
            m_Headerconfig.PriorityHeader = GetNodeValue(objUserPrefXML, "//setting/DiaryConfig/PriorityHeader/@value");         
            m_Headerconfig.TextHeader = GetNodeValue(objUserPrefXML, "//setting/DiaryConfig/TextHeader/@value");           
            m_Headerconfig.AttachedRecordHeader = GetNodeValue(objUserPrefXML, "//setting/DiaryConfig/AttachedRecordHeader/@value");
            m_Headerconfig.ParentRecordHeader = GetNodeValue(objUserPrefXML, "//setting/DiaryConfig/ParentRecordHeader/@value");
            m_Headerconfig.ClaimantHeader = GetNodeValue(objUserPrefXML, "//setting/DiaryConfig/ClaimantHeader/@value");

            m_Headerconfig.ClaimStatusHeader = GetNodeValue(objUserPrefXML, "//setting/DiaryConfig/ClaimStatusHeader/@value");
           
            m_Headerconfig.DepartmentHeader = GetNodeValue(objUserPrefXML, "//setting/DiaryConfig/DepartmentHeader/@value");

            m_Headerconfig.DueHeader = GetNodeValue(objUserPrefXML, "//setting/DiaryConfig/DueHeader/@value");

            m_Headerconfig.WorkActivityHeader = GetNodeValue(objUserPrefXML, "//setting/DiaryConfig/WorkActivityHeader/@value");

            m_Headerconfig.NotRoutableHeader = GetNodeValue(objUserPrefXML, "//setting/DiaryConfig/NotRoutableHeader/@value");

            m_Headerconfig.NotRollableHeader = GetNodeValue(objUserPrefXML, "//setting/DiaryConfig/NotRollableHeader/@value");

            m_Headerconfig.AssignedUser = GetBooleanNodeValue(objUserPrefXML, "//setting/DiaryConfig/AssignedUser/@selected");
       
            m_Headerconfig.AssigningUser = GetBooleanNodeValue(objUserPrefXML, "//setting/DiaryConfig/AssigningUser/@selected");

            m_Headerconfig.AssignedUserHeader = GetNodeValue(objUserPrefXML, "//setting/DiaryConfig/AssignedUserHeader/@value");

            m_Headerconfig.AssigningUserHeader = GetNodeValue(objUserPrefXML, "//setting/DiaryConfig/AssigningUserHeader/@value");
        }

        private bool GetBooleanNodeValue(XmlDocument objUserPrefXML , string key , bool optionalparam=false)
        {
            bool Isvalue=false;
            bool istrue = true;
            XmlNode objNode = objUserPrefXML.SelectSingleNode(key);
            if (objNode != null && objNode.Value != null)
            {
                Isvalue = objNode.Value.ToString().Equals("1") ? istrue : Isvalue;
            }
            else
            {
                Isvalue = optionalparam.Equals(true) ? optionalparam : Isvalue;
            }
            return Isvalue;
        }
        private string GetNodeValue(XmlDocument objUserPrefXML, string key,  string optionalParam="")
        {
            string value = string.Empty;
            XmlNode objNode = objUserPrefXML.SelectSingleNode(key);
            if (objNode != null && objNode.Value != null)
            {
                value = objNode.Value.ToString();
            }
            else 
            {
                value = !string.IsNullOrEmpty(optionalParam) ? optionalParam : value;
            }
            return value;
        }
        private XmlDocument CreateFormListOption(XmlDocument p_objXMLDocument, XmlDocument objUserPrefXML)
        {
            XmlElement objListElement;
            XmlElement objRowTxt;
            XmlElement objUserPrefElement;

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

            return p_objXMLDocument;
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
            StringBuilder sbSql ;
            DbReader objReader = null;
            XmlElement objListElement ;
            string sUserPrefsXML = string.Empty;
            XmlDocument objUserPrefXML ;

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

                    objUserPrefXML = CreateUserPreferXML(objUserPrefXML);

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
                RMAppException p_objEx1 = p_objEx;
                throw p_objEx1;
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
            }
        }       
    }

    public enum SupplementalFieldTypes 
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
