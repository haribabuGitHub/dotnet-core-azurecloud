namespace Claims.Infrastructure
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Linq;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Common.RuleEngineHelper;
    using Claims.DataModel;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Settings;
    using Claims.Shared.PolicyInterface;
    using Newtonsoft.Json.Linq;

    public class DataEntryFormBase : FormBase
    {
#pragma warning disable S1104 // Fields should not have public accessibility
        public bool b_UpdateFormCalledOnValidationFailure_Funds = false;
#pragma warning restore S1104 // Fields should not have public accessibility

#pragma warning disable S1104 // Fields should not have public accessibility
        public string m_ClassName = "";
#pragma warning restore S1104 // Fields should not have public accessibility

        //        //Deb ML Changes
        internal object m_objData;

        protected int m_ParentId;

        protected PreInitHandler m_PreInitHandler = null;

        public DataEntryFormBase(FormDataAdaptor fda)
            : base(fda)
        {
            m_fda = fda;
        }

        public bool IsRecordSummary
        {
            get
            {
                return this.GetSysExDataNodeText("source") == "recordsummary";
            }
        }

        public bool IsChildren { get; set; }

        public string LanguageCode
        {
            get
            {
                return Convert.ToString(m_fda.UserLogin.objUser.NlsCode);
            }
        }

        protected virtual void UpdateRecentRecords() { }

        public DataObject objData
        {
            set { m_objData = value; }
            get { return m_objData as DataObject; }
        }

        public INavigation pINav
        {
            get { return m_objData as INavigation; }
        }

        public IPersistence pIPer
        {
            get { return m_objData as IPersistence; }
        }

        internal bool IsNew
        { get { return objData.IsNew; } }

        public virtual bool AddNew()
        {
            bool bCancel = false;
            try
            {
                CurrentAction = EnumFormActionType.AddNew;

                BeforeAddNew(ref bCancel);
                if (!bCancel)
                    BeforeAction(CurrentAction, ref bCancel);

                if (bCancel)
                {
                    this.Cancelled = true;
                    CurrentAction = EnumFormActionType.None;
                    return false;
                }

                ((DataRoot)m_objData).InitializeScriptData();
                AfterAddNew();
                AfterAction(CurrentAction);
                UpdateForm();
            }
            catch (Exception e)
            {
                Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.AddNew.Exception", base.ClientId), BusinessAdaptorErrorType.Error);
                CurrentAction = EnumFormActionType.None;
                return false;
            }

            CurrentAction = EnumFormActionType.None;
            return true;
        }

        public virtual void AfterAddNew()
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

        public virtual void AfterApplyLookupData(XmlDocument objPropertyStore)
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

        public virtual void AfterDelete()
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

        public virtual void AfterMoveFirst()
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

        public virtual void AfterMoveLast()
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

        public virtual void AfterMoveNext()
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

        public virtual void AfterMovePrevious()
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

        public virtual void AfterMoveTo()
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

        public virtual void AfterSave()
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

        public virtual void AfterShowJurisdictional()
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

        /// <summary>
        /// 1.This method can be used to perform any activity after validate() function and just before saving the record.
        /// 2.This method is different from BeforeSave() method as AfterValidate() can be called after all the validations
        /// have successfully validated and then perform some before save activities as well as validations for these before save activities in AfterValidate()
        /// </summary>
        /// <returns></returns>
        public virtual bool AfterValidate()
        { return true; }

        public virtual void BeforeAddNew(ref bool Cancel)
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

        public virtual void BeforeApplyLookupData(ref bool Cancel, ArrayList arrToSaveFields)
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

        public virtual void BeforeDelete(ref bool Cancel)
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

        public virtual void BeforeMoveFirst(ref bool Cancel)
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

        public virtual void BeforeMoveLast(ref bool Cancel)
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

        public virtual void BeforeMoveNext(ref bool Cancel)
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

        public virtual void BeforeMovePrevious(ref bool Cancel)
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

        public virtual void BeforeMoveTo(ref bool Cancel, int[] keyValue)
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

        public virtual void BeforeSave(ref bool Cancel)
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

        public virtual void BeforeShowJurisdictional(ref bool Cancel)
#pragma warning disable S1116 // Empty statements should be removed
        {; }
#pragma warning restore S1116 // Empty statements should be removed

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public bool Delete()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            bool bCancel = false;
            try
            {
                CurrentAction = EnumFormActionType.Delete;
                BeforeDelete(ref bCancel);
                if (!bCancel)
                    BeforeAction(CurrentAction, ref bCancel);

                if (bCancel)
                {
                    this.Cancelled = true;
                    CurrentAction = EnumFormActionType.None;
                    return false;
                }
                ClearViewNodeChanges();
                if (this.objData != null)
                {
                    this.objData.FiringScriptFlag = 6;
                }

                AdmTable objADMTable = this.m_objData as AdmTable;

                if (!object.ReferenceEquals(objADMTable, null))
                {
                    objADMTable.FiringScriptFlag = 6;
                }
                pIPer.Delete();
                InitNew();
                AfterDelete();
                AfterAction(CurrentAction);

                if (!object.ReferenceEquals(objADMTable, null))
                {
                    foreach (DictionaryEntry objError in objADMTable.Context.ScriptWarningErrors)
                    {
                        Errors.Add("WarningScriptError", objError.Value.ToString(), BusinessAdaptorErrorType.Warning);
                    }
                }
                else
                {
                    foreach (System.Collections.DictionaryEntry objError in this.objData.Context.ScriptWarningErrors)
                    {
                        Errors.Add("WarningScriptError", objError.Value.ToString(), BusinessAdaptorErrorType.Warning);
                    }
                }
            }
            catch (Exception e)
            {
                if (!object.ReferenceEquals(this.m_objData as AdmTable, null))
                {
                    if ((this.m_objData as AdmTable).Context.ScriptValidationErrors.Count < 1)
                        Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.Delete.Exception", base.ClientId), BusinessAdaptorErrorType.Error);

                    foreach (DictionaryEntry objError in (this.m_objData as AdmTable).Context.ScriptValidationErrors)
                        Errors.Add("ValidationScriptError", objError.Value.ToString(), BusinessAdaptorErrorType.Error);
                }
                else
                {
                    if (this.objData.Context.ScriptValidationErrors.Count < 1)
                        Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.Delete.Exception", base.ClientId), BusinessAdaptorErrorType.Error);

                    foreach (System.Collections.DictionaryEntry objError in this.objData.Context.ScriptValidationErrors)
                        Errors.Add("ValidationScriptError", objError.Value.ToString(), BusinessAdaptorErrorType.Error);
                }

                CurrentAction = EnumFormActionType.None;

                return false;
            }
            CurrentAction = EnumFormActionType.None;
            return true;
        }

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        protected void CheckExtraSecurity()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {

#pragma warning disable S125 // Sections of code should not be commented out
            //bool isClaimGC = this is ClaimGCForm;
            //bool isClaimWC = this is ClaimWCForm;
            //bool isClaimVA = this is ClaimVAForm;
            bool isClaimWC = false;
#pragma warning restore S125 // Sections of code should not be commented out
            bool isClaimVA = false;
            bool isClaimGC = false;

            if (!Conversion.ConvertStrToBool(objData.Context.InternalSettings.SysSettings.EnableVSS.ToString()))
            {
                base.AddKillChildNode("vssassignment");
            }
#pragma warning disable S2583
            if (isClaimGC)
            {
                if (!GetFilteredListForClaimType(objData.Context.LocalCache.GetCodeId("PL", "LOSS_COMPONENT")))
                {
                    this.AddKillChildNode("propertyloss");
                }
            }
            else
            {
                this.AddKillChildNode("propertyloss");
            }
#pragma warning restore S2583
#pragma warning disable S2589
            if (isClaimGC || isClaimWC)
            {
                if (!GetFilteredListForClaimType(this.objData.Context.LocalCache.GetCodeId("LL", "LOSS_COMPONENT")))
                {
                    this.AddKillChildNode("liabilityloss");
                }
            }
            else
            {
                this.AddKillChildNode("liabilityloss");
            }

            if (isClaimGC || isClaimVA)
            {
                if (isClaimGC && !GetFilteredListForClaimType(this.objData.Context.LocalCache.GetCodeId("VL", "LOSS_COMPONENT")))
                {
                    this.AddKillChildNode("unit");
                }
            }
            else
            {
                this.AddKillChildNode("unit");
            }

            this.AddKillChildNode("insuredloss");
#pragma warning restore S2589
#pragma warning disable S2589 // Boolean expressions should not be gratuitous
            if (isClaimGC || isClaimWC)
            {
                if (!GetFilteredListForClaimType(this.objData.Context.LocalCache.GetCodeId("SUL", "LOSS_COMPONENT")))
                {
                    this.AddKillChildNode("otherunitloss");
                }
            }
            else
            {
                this.AddKillChildNode("otherunitloss");
            }
#pragma warning restore S2589
#pragma warning disable S2583 // Conditionally executed code should be reachable
            if (isClaimWC)
            {
                if (!GetFilteredListForClaimType(this.objData.Context.LocalCache.GetCodeId("SL", "LOSS_COMPONENT")))
                {
                    this.AddKillChildNode("siteloss");
                }
            }
            else
            {
                this.AddKillChildNode("siteloss");
            }
#pragma warning restore S2583 // Conditionally executed code should be reachable
        }
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public string PolicyValidate()//nagarwal42 for Policy Download
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            string policyName = string.Empty;
            int iLastPolicyCurrencyCode = 0;
            string policySystemTypeId = string.Empty;
            StringBuilder sFailedPolicies = new StringBuilder();
            Policy oPolicy = (Policy)m_fda.Factory.GetDataModelObject("Policy", false);
            RuleEngineHelper ruleEngineHelper = null;
            int iRuleEngineType = default(int);
            int iRuleEngineId = default(int);
            int iFunctionalityId = default(int);
            try
            {
                SysSettings oSettings = new SysSettings(m_fda.UserLogin.objRiskmasterDatabase.ConnectionString, base.ClientId, Configuration, ConnectionStrings);
                ruleEngineHelper = new RuleEngineHelper(m_fda.UserLogin.LoginName, m_fda.UserLogin.objRiskmasterDatabase.DataSourceName, base.ClientId, Configuration, ConnectionStrings);
                ruleEngineHelper.RuleEngineforFunctionality("POLICYVALIDATE", ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);
                foreach (ClaimXPolicy claimxpol in (m_objData as Claim).ClaimPolicyList)
                {
                    policySystemTypeId = Convert.ToString(DbFactory.ExecuteScalar(base.Adaptor.UserLogin.objRiskmasterDatabase.ConnectionString, "SELECT PXW.POLICY_SYSTEM_CODE FROM POLICY P JOIN POLICY_X_WEB PXW ON P.POLICY_SYSTEM_ID = PXW.POLICY_SYSTEM_ID WHERE P.POLICY_ID=" + claimxpol.PolicyId));
                    if (!string.IsNullOrEmpty(policySystemTypeId))
                    {
                        ValidatePolicy objPolicyValidate = new ValidatePolicy(base.Adaptor.UserLogin);
                        if (oSettings.UseRuleEngine && iRuleEngineId > 0 && (Convert.ToInt32(policySystemTypeId) == this.m_fda.Factory.Context.LocalCache.GetCodeId("POINT", "POLICY_SYSTEM_TYPE") || (Convert.ToInt32(policySystemTypeId) == this.m_fda.Factory.Context.LocalCache.GetCodeId("STAGING", "POLICY_SYSTEM_TYPE"))))//pmadan2 for 85798
                        {
                            oPolicy.MoveTo(claimxpol.PolicyId);
                            if (Conversion.ConvertStrToBool(this.m_fda.Factory.Context.InternalSettings.SysSettings.UseMultiCurrency.ToString()))
                            {
                                int iCurrcode = oPolicy.CurrencyCode;
                                if (iCurrcode == 0)
                                {
                                    iCurrcode = this.m_fda.Factory.Context.InternalSettings.SysSettings.BaseCurrencyType;
                                }
                                if ((iLastPolicyCurrencyCode > 0) && (iLastPolicyCurrencyCode != iCurrcode))
                                {
                                    throw new RMAppException(Globalization.GetString("Validation.PolicyFailed", ClientId));
                                }
                                iLastPolicyCurrencyCode = iCurrcode;
                            }
                            bool polStatus = objPolicyValidate.PolicyValidationForScript(oPolicy.PolicyId, ((m_objData as Claim).Parent as Event).DateOfEvent, (m_objData as Claim).DateOfClaim, (m_objData as Claim).CurrencyType.ToString(), (m_objData as Claim).PolicyLOBCode, ref policyName);

                            if (!polStatus)
                            {
                                if (sFailedPolicies.Length > 0)
                                {
                                    sFailedPolicies.Append(',');
                                }
                                sFailedPolicies.Append(oPolicy.PolicyNumber);
                            }
                        }
                        else
                        {
                            using (DbReader objReader = objPolicyValidate.PolicyValidation(claimxpol.PolicyId.ToString(), ((m_objData as Claim).Parent as Event).DateOfEvent, (m_objData as Claim).DateOfClaim, (m_objData as Claim).CurrencyType.ToString(), (m_objData as Claim).PolicyLOBCode.ToString()))
                            {
                                if (!objReader.Read())
                                {
                                    if (sFailedPolicies.Length > 0)
                                    {
                                        sFailedPolicies.Append(',');
                                    }
                                    sFailedPolicies.Append(Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(this.m_fda.Factory.Context.DbConn.ConnectionString, "SELECT POLICY_NAME FROM POLICY WHERE POLICY_ID= " + claimxpol.PolicyId)));
                                }
                            }

                        }
                    }
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("Validation.PolicyFailed", ClientId), p_objException);
            }

            return sFailedPolicies.ToString();
        }


        //public void InitializeForBrs()

#pragma warning disable S125 // Sections of code should not be commented out
        //{
        //    m_objCommon = new Common(base.ClientId);
        //    m_objCommon.g_sDsnName = m_fda.userLogin.objRiskmasterDatabase.DataSourceName;
        //    m_objCommon.g_sUserName = m_fda.userLogin.LoginName;
        //    m_objCommon.g_sPassword = m_fda.userLogin.Password;
        //    m_objCommon.g_objDataModelFactory = new DataModelFactory(m_objCommon.g_sDsnName, m_objCommon.g_sUserName, m_objCommon.g_sPassword, base.ClientId);
        //    m_objCommon.g_sConnectionString = m_objCommon.g_objDataModelFactory.Context.DbConn.ConnectionString;
        //    m_objCommon.Errors = new BusinessAdaptorErrors(base.ClientId);
        //    m_objFunds = (Riskmaster.DataModel.Funds)m_objCommon.g_objDataModelFactory.GetDataModelObject("Funds", false);
        //}
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public virtual string GetCaption(IDataModel ObjParentData = null)
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
#pragma warning restore S125 // Sections of code should not be commented out
        {
            string sCaption = "";
            int captionLevel = 0;
            string sTmp = "";
            LobSettings objLobSettings = null;
            Event objEvent = null;
            Claim objClaim = null;
            Claimant objClaimant = null;
            ClaimAdjuster objAdjuster = null;
            ClaimXLitigation objLitigation = null;

            if (ObjParentData == null)
            {
                objData.LoadParent();
#pragma warning disable S3247 // Duplicate casts should not be made
#pragma warning disable IDE0038 // Use pattern matching
                if (objData.Parent is Claim)
                {
                    objClaim = (Claim)objData.Parent;
                }
                else if (objData.Parent is ClaimAdjuster)
                {
                    objAdjuster = (ClaimAdjuster)objData.Parent;
                    objAdjuster.LoadParent();
                    objClaim = (Claim)objAdjuster.Parent;
                }
                else if (objData.Parent is ClaimXLitigation)
                {
                    objLitigation = (ClaimXLitigation)objData.Parent;
                    objLitigation.LoadParent();
                    objClaim = (Claim)objLitigation.Parent;
                }
#pragma warning restore IDE0038 // Use pattern matching
#pragma warning restore S3247 // Duplicate casts should not be made
            }
            else
            {
#pragma warning disable S3247 // Duplicate casts should not be made
                if (ObjParentData is Claim)
                {
                    objClaim = (Claim)ObjParentData;
                }
#pragma warning restore S3247 // Duplicate casts should not be made
            }

            if (objClaim != null && (!objClaim.IsNew || objClaim.PrimaryClaimant.ClaimantRowId != 0))
            {
                objLobSettings = objClaim.Context.InternalSettings.ColLobSettings[objClaim.LineOfBusCode];
                objEvent = (Event)objClaim.Parent;
                if (objLobSettings.CaptionLevel != 0)
                    captionLevel = objLobSettings.CaptionLevel;
                else
                    captionLevel = 1006;

                if (captionLevel < 1005 || captionLevel > 1012)
                    captionLevel = 0;

                if (captionLevel != 1012)
                    sCaption = objClaim.Context.InternalSettings.CacheFunctions.GetOrgParent(objEvent.DeptEid, captionLevel, 0, ref captionLevel);//captionLevel discarded
                else
                {
                    objClaim.Context.InternalSettings.CacheFunctions.GetOrgInfo(objEvent.DeptEid, ref sCaption, ref sTmp);
                    sCaption += sTmp;
                }
                sCaption = sCaption.Substring(0, Math.Min(sCaption.Length, 25));

                if (objClaim.EventId != 0)
                {
#pragma warning disable S3247 // Duplicate casts should not be made
                    if (objData is Claimant)
                    {
                        objClaimant = (Claimant)objData;
                    }
                    else if (objClaim.PrimaryClaimant != null)
                    {
                        objClaimant = objClaim.PrimaryClaimant;
                    }
                    else if (objClaim.ClaimantList != null && objClaim.ClaimantList.Count > 0 && objClaim.ClaimantList[objClaim.ClaimantList.Count - 1] != null)
                    {
                        objClaimant = objClaim.ClaimantList[0];
                    }
#pragma warning restore S3247 // Duplicate casts should not be made

                    if (objClaimant != null && objClaimant.ClaimantEntity != null)
                    {
                        int OldCid = objClaimant.ClaimantEid;
                        if (!string.IsNullOrEmpty(base.GetSysExDataNodeText("ClaimantEIdPassedIn")))
                        {
                            objClaimant.ClaimantEid = Convert.ToInt32(base.GetSysExDataNodeText("ClaimantEIdPassedIn"));
                        }
                        sCaption = " [" + objClaim.ClaimNumber + " * " + sCaption + " * " +
                        objClaimant.ClaimantEntity.GetLastFirstName() + "]";
                        objClaimant.ClaimantEid = OldCid;
                    }
                    else
                    {
                        sCaption = " [" + objClaim.ClaimNumber + " * " + sCaption + " * - ]";
                    }
                }
            }
            return sCaption;
        }

        public int GetEventDeptId(int iEventID)
        {
            return Conversion.ConvertObjToInt(this.m_fda.Factory.Context.DbConn.ExecuteScalar("SELECT DEPT_EID FROM EVENT WHERE EVENT_ID=" + iEventID), base.ClientId);
        }

        //akaur35 Starts
        public void GetFraudScoreRangeType(int FraudScore)
        {
            Dictionary<string, string> parms = null;
            int CodeID = 0;
#pragma warning disable S2737 // "catch" clauses should do more than rethrow
            try
            {
                base.ResetSysExData("UseFAS", Conversion.ConvertStrToBool(this.m_fda.Factory.Context.InternalSettings.SysSettings.EnableFAS.ToString()));
                if (!Conversion.ConvertStrToBool(this.m_fda.Factory.Context.InternalSettings.SysSettings.EnableFAS.ToString()))
                {
                    return;
                }
                parms = new Dictionary<string, string>();
                parms.Add("maxrange", FraudScore.ToString());

                string sql = "SELECT RANGE_TYPE_CODE FROM FRAUD_SCORE_SETUP WHERE (~maxrange~ >= MIN_RANGE OR MIN_RANGE = 0) AND (~maxrange~ <= MAX_RANGE OR MAX_RANGE = 0) ORDER BY FRAUD_SCORE_ROW_ID ASC";

                CodeID = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.m_fda.Factory.Context.DbConn.ConnectionString, sql, parms), this.ClientId);

                if (CodeID == 0 && FraudScore == 0)
                {
                    base.ResetSysExData("UseFAS", false);
                    return;
                }

                string RangeType = this.m_fda.Factory.Context.LocalCache.GetShortCode(CodeID);
                base.ResetSysExData("FraudRangeType", RangeType);
            }
            catch (Exception)
            {
                throw;
            }
#pragma warning restore S2737 // "catch" clauses should do more than rethrow
        }

        /// <summary>
        /// Get the Manager Id
        /// </summary>
        /// <param name="iRMId">User Id</param>
        /// <returns>Manager Id</returns>
        public int GetManagerID(int iRMId)
        {
            int iManagerID = 0;
            StringBuilder sbSQL = null;
            Dictionary<string, object> sqlParameters = null;

            try
            {
                sbSQL = new StringBuilder();
                sqlParameters = new Dictionary<string, object>();

                sqlParameters.Add("DsnId", m_fda.DSNID);
                sqlParameters.Add("UserId", iRMId);
                sbSQL.Append("SELECT USER_DETAILS_TABLE.USER_ID,USER_TABLE.MANAGER_ID FROM USER_DETAILS_TABLE,USER_TABLE ")
                .Append("WHERE USER_DETAILS_TABLE.DSNID = ~DsnId~ AND USER_DETAILS_TABLE.USER_ID = USER_TABLE.USER_ID AND USER_TABLE.USER_ID = ~UserId~ ");

                using (DbReader objReader = DbFactory.ExecuteReader(m_fda.SecurityConnectionString, sbSQL.ToString(), sqlParameters))
                {
                    if (objReader.Read())
                    {
                        iManagerID = Conversion.ConvertObjToInt(objReader.GetValue("MANAGER_ID"), base.ClientId);
                    }
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("FundsForm.GetManagerID.Error", ClientId), p_objException);
            }
            return iManagerID;
        }

        /// <summary>
        /// Get the Manager Name
        /// </summary>
        /// <returns></returns>
        public string GetManagerLogin(ref int iManagerID, int iRecipiantID)
        {
            string sSQL = string.Empty;
            string sManagerLogin = string.Empty;
            iManagerID = 0;
            try
            {
                sSQL = "SELECT USER_ID,LOGIN_NAME FROM USER_DETAILS_TABLE WHERE DSNID=" + m_fda.DSNID;
                sSQL = sSQL + " AND USER_ID = " + iRecipiantID;

                using (DbReader objrd = DbFactory.GetDbReader(m_fda.SecurityConnectionString, sSQL))
                {
                    if (objrd != null)
                    {
                        while (objrd.Read())
                        {
                            sManagerLogin = objrd.GetString("LOGIN_NAME");
                            iManagerID = Conversion.ConvertObjToInt(objrd.GetValue("USER_ID"), base.ClientId);
                        }
                    }
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("FundsForm.GetManagerName.Error", ClientId), p_objException);
            }

            return sManagerLogin;
        }

        public void GetPlanDeptId(int iPlanId, ref int iPlanBankId, ref int iPlanSubAccRowId)
        {
            string sSQL = "SELECT BANK_ACC_ID,SUB_ACC_ROW_ID FROM DISABILITY_PLAN WHERE PLAN_ID = " + iPlanId;
            using (DbReader objReader = this.m_fda.Factory.Context.DbConn.ExecuteReader(sSQL))
            {
                if (objReader != null)
                {
                    while (objReader.Read())
                    {
                        iPlanBankId = objReader.GetInt("BANK_ACC_ID");
                        iPlanSubAccRowId = objReader.GetInt("SUB_ACC_ROW_ID");
                    }
                }
            }
        }

        public void GetPolicyAccountID(int iPolicyId, bool bUseEnhPolicy, ref int iPolicyBankId, ref int iPolicySubAccId)
        {
            if (bUseEnhPolicy)
            {
                using (DbReader objRdr = this.m_fda.Factory.Context.DbConn.ExecuteReader("SELECT BANK_ACC_ID,SUB_ACC_ROW_ID FROM  POLICY_ENH WHERE POLICY_ID=" + iPolicyId))
                {
                    if (objRdr.Read())
                    {
                        iPolicyBankId = Conversion.ConvertObjToInt(objRdr.GetValue("BANK_ACC_ID"), base.ClientId);
                        iPolicySubAccId = Conversion.ConvertObjToInt(objRdr.GetValue("SUB_ACC_ROW_ID"), base.ClientId);
                    }
                }
            }
            else
            {
                using (DbReader objRdr = this.m_fda.Factory.Context.DbConn.ExecuteReader("SELECT BANK_ACC_ID,SUB_ACC_ROW_ID FROM  POLICY WHERE POLICY_ID=" + iPolicyId))
                {
                    if (objRdr.Read())
                    {
                        iPolicyBankId = Conversion.ConvertObjToInt(objRdr.GetValue("BANK_ACC_ID"), base.ClientId);
                        iPolicySubAccId = Conversion.ConvertObjToInt(objRdr.GetValue("SUB_ACC_ROW_ID"), base.ClientId);
                    }
                }
            }
        }

        public void GetPolicyList()
        {
            int iClaimId = 0;
            string sSql = string.Empty;
            Policy objDBPolicy = (Policy)base.Adaptor.Factory.GetDataModelObject("Policy", false);
            int iPolicyId = 0;
            ArrayList objList = new ArrayList();
            ArrayList objUnitList = new ArrayList();
            try
            {
                iClaimId = base.GetSysExDataNodeInt("ClaimId");
                sSql = "SELECT DISTINCT(POLICY_X_UNIT.POLICY_ID) FROM RESERVE_CURRENT,POLICY_X_CVG_TYPE,POLICY_X_UNIT,COVERAGE_X_LOSS WHERE  RESERVE_CURRENT.POLCVG_LOSS_ROW_ID= COVERAGE_X_LOSS.CVG_LOSS_ROW_ID AND  COVERAGE_X_LOSS.POLCVG_ROW_ID = POLICY_X_CVG_TYPE.POLCVG_ROW_ID AND POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID = POLICY_X_UNIT.POLICY_UNIT_ROW_ID AND RESERVE_CURRENT.CLAIM_ID =" + iClaimId.ToString();
                using (DbReader objReader = DbFactory.GetDbReader(m_fda.Factory.Context.DbConn.ConnectionString, sSql))
                {
                    if (objReader != null)
                    {
                        while (objReader.Read())
                        {
                            iPolicyId = Conversion.ConvertObjToInt(objReader.GetValue("POLICY_ID").ToString(), base.ClientId);
                            objDBPolicy.MoveTo(iPolicyId);
                            dynamic objPolicyList = new ExpandoObject();
                            objPolicyList.value = iPolicyId;
                            objPolicyList.name = objDBPolicy.PolicyName;
                            GetUnitList(iPolicyId, objDBPolicy.PolicySystemId, iClaimId, objUnitList);
                            objList.Add(objPolicyList);
                        }
                    }
                }

                base.ResetSysExData("PolicyList", objList);
                base.ResetSysExData("UnitList", objUnitList);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FundManager.CheckUtility.Error", base.ClientId), p_objEx);
            }
            finally
            {
                if (objDBPolicy != null)
                {
                    objDBPolicy.Dispose();
                }
            }
        }

        public void GetPolicyNameandSystemDetails(int iPolicyID, ref string sPolicyName, ref int iPolicySystemId)
        {
            using (DbReader objRdr = this.m_fda.Factory.Context.DbConn.ExecuteReader("SELECT POLICY_SYSTEM_ID,POLICY_NAME FROM POLICY WHERE POLICY_ID=" + iPolicyID))
            {
                if (objRdr.Read())
                {
                    sPolicyName = Conversion.ConvertObjToStr(objRdr.GetValue("POLICY_NAME"));
                    iPolicySystemId = Conversion.ConvertObjToInt(objRdr.GetValue("POLICY_SYSTEM_ID"), base.ClientId);
                }
            }
        }

        /// <summary>
        /// Gets the trim hash table.
        /// </summary>
        /// <returns></returns>
        public virtual Hashtable GetTrimHashTable()
        {
            return new Hashtable();
        }

        public void GetUnitList(long lPolicyId, int iPolicySystemId, int iClaimId, ArrayList objList)
        {
            long lPolicyUnitRowId = 0;
            string sUnit = "";
            StringBuilder sbSQL;
            string sDBType = string.Empty;
            dynamic objUnitList = null;
            try
            {
                sbSQL = new StringBuilder();
                sDBType = base.Adaptor.Factory.Context.DbConn.DatabaseType.ToString();
                if (sDBType == Constants.DB_SQLSRVR)
                {
                    sbSQL = sbSQL.Append("SELECT DISTINCT POLICY_X_UNIT.POLICY_UNIT_ROW_ID POLICY_UNIT_ROW_ID, ISNULL(VEHICLE.VEH_DESC,VEHICLE.VIN) Unit");
                }
                else if (sDBType == Constants.DB_ORACLE)
                {
                    sbSQL = sbSQL.Append("SELECT DISTINCT POLICY_X_UNIT.POLICY_UNIT_ROW_ID POLICY_UNIT_ROW_ID, nvl(VEHICLE.VEH_DESC,VEHICLE.VIN) Unit");
                }

                sbSQL = sbSQL.Append(" FROM POLICY_X_UNIT");
                if (iPolicySystemId > 0)
                {
                    sbSQL = sbSQL.Append(string.Format(" INNER JOIN UNIT_X_CLAIM ON UNIT_X_CLAIM.UNIT_ID=POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='V' AND POLICY_X_UNIT.POLICY_ID = {0} AND UNIT_X_CLAIM.CLAIM_ID={1} ", lPolicyId.ToString(), iClaimId.ToString()));
                }

                sbSQL = sbSQL.Append(" INNER JOIN VEHICLE ON VEHICLE.UNIT_ID = POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE = 'V' AND POLICY_X_UNIT.POLICY_ID= " + lPolicyId.ToString());
                sbSQL = sbSQL.Append(" UNION");
                sbSQL = sbSQL.Append(" SELECT POLICY_X_UNIT.POLICY_UNIT_ROW_ID POLICY_UNIT_ROW_ID, PROPERTY_UNIT.PIN Unit"
                    );
                sbSQL = sbSQL.Append(" FROM POLICY_X_UNIT");
                if (iPolicySystemId > 0)
                {
                    sbSQL = sbSQL.Append(string.Format(" INNER JOIN CLAIM_X_PROPERTYLOSS ON CLAIM_X_PROPERTYLOSS.PROPERTY_ID=POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='P' AND POLICY_X_UNIT.POLICY_ID={0} AND CLAIM_X_PROPERTYLOSS.CLAIM_ID={1} ", lPolicyId.ToString(), iClaimId.ToString()));
                }

                sbSQL = sbSQL.Append(" INNER JOIN PROPERTY_UNIT ON PROPERTY_UNIT.PROPERTY_ID = POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='P' AND POLICY_X_UNIT.POLICY_ID= " + lPolicyId.ToString());
                if (iPolicySystemId > 0)
                {
                    sbSQL = sbSQL.Append(" UNION");
                    sbSQL = sbSQL.Append(" SELECT POLICY_X_UNIT.POLICY_UNIT_ROW_ID POLICY_UNIT_ROW_ID, SITE_UNIT.NAME Unit");
                    sbSQL = sbSQL.Append(" FROM POLICY_X_UNIT ");
                    sbSQL = sbSQL.Append(string.Format(" INNER JOIN CLAIM_X_SITELOSS ON CLAIM_X_SITELOSS.SITE_ID=POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='S' AND POLICY_X_UNIT.POLICY_ID = {0} AND CLAIM_X_SITELOSS.CLAIM_ID={1} ", lPolicyId.ToString(), iClaimId.ToString()));
                    sbSQL = sbSQL.Append(" INNER JOIN SITE_UNIT ON SITE_UNIT.SITE_ID=POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='S' AND POLICY_X_UNIT.POLICY_ID= " + lPolicyId.ToString());
                    sbSQL = sbSQL.Append(" UNION");
                    if (sDBType == Constants.DB_SQLSRVR)
                    {
                        sbSQL = sbSQL.Append(" SELECT POLICY_X_UNIT.POLICY_UNIT_ROW_ID PolUnitRowId,POINT_UNIT_DATA.STAT_UNIT_NUMBER + ' - ' + ISNULL(ENTITY.REFERENCE_NUMBER,LTRIM(RTRIM((ISNULL(ENTITY.FIRST_NAME,'') + ' '+ ISNULL(ENTITY.MIDDLE_NAME,'') +' '+ ISNULL(ENTITY.LAST_NAME,''))))) Unit");
                    }
                    else if (sDBType == Constants.DB_ORACLE)
                    {
                        sbSQL = sbSQL.Append(" SELECT POLICY_X_UNIT.POLICY_UNIT_ROW_ID PolUnitRowId,POINT_UNIT_DATA.STAT_UNIT_NUMBER || ' - ' || nvl(ENTITY.REFERENCE_NUMBER,LTRIM(RTRIM((nvl(ENTITY.FIRST_NAME,'') || ' '|| nvl(ENTITY.MIDDLE_NAME,'') ||' '|| nvl(ENTITY.LAST_NAME,''))))) Unit");
                    }

                    sbSQL = sbSQL.Append(" FROM POLICY_X_UNIT ");
                    sbSQL = sbSQL.Append(string.Format(" INNER JOIN CLAIM_X_OTHERUNIT ON CLAIM_X_OTHERUNIT.OTHER_UNIT_ID=POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='SU' AND POLICY_X_UNIT.POLICY_ID = {0} AND CLAIM_X_OTHERUNIT.CLAIM_ID={1} ", lPolicyId.ToString(), iClaimId.ToString()));
                    sbSQL = sbSQL.Append(" INNER JOIN OTHER_UNIT ON CLAIM_X_OTHERUNIT.OTHER_UNIT_ID=OTHER_UNIT.OTHER_UNIT_ID");
                    sbSQL = sbSQL.Append(" INNER JOIN ENTITY ON ENTITY.ENTITY_ID=OTHER_UNIT.ENTITY_ID AND OTHER_UNIT.UNIT_TYPE='SU'");
                    sbSQL = sbSQL.Append(" INNER JOIN POINT_UNIT_DATA ON OTHER_UNIT.OTHER_UNIT_ID = POINT_UNIT_DATA.UNIT_ID and POINT_UNIT_DATA.UNIT_TYPE = OTHER_UNIT.UNIT_TYPE ");
                    sbSQL = sbSQL.Append(" UNION ");
                    if (sDBType == Constants.DB_SQLSRVR)
                    {
                        sbSQL = sbSQL.Append(" SELECT POLICY_X_UNIT.POLICY_UNIT_ROW_ID PolUnitRowId,LTRIM(RTRIM((ISNULL(ENTITY.FIRST_NAME,'') + ' '+ ISNULL(ENTITY.MIDDLE_NAME,'') +' '+ ISNULL(ENTITY.LAST_NAME,'')))) Unit ");
                    }
                    else if (sDBType == Constants.DB_ORACLE)
                    {
                        sbSQL = sbSQL.Append(" SELECT POLICY_X_UNIT.POLICY_UNIT_ROW_ID PolUnitRowId,LTRIM(RTRIM((nvl(ENTITY.FIRST_NAME,'') || ' '|| nvl(ENTITY.MIDDLE_NAME,'') ||' '|| nvl(ENTITY.LAST_NAME,'')))) Unit");
                    }

                    sbSQL = sbSQL.Append(" FROM POLICY_X_UNIT ");
                    sbSQL = sbSQL.Append(string.Format(" INNER JOIN CLAIM_X_INSUREDUNIT ON CLAIM_X_INSUREDUNIT.INSURED_UNIT_ID=POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='I' AND POLICY_X_UNIT.POLICY_ID = {0} AND CLAIM_X_INSUREDUNIT.CLAIM_ID={1} ", lPolicyId.ToString(), iClaimId.ToString()));
                    sbSQL = sbSQL.Append(" INNER JOIN INSURED_UNIT ON CLAIM_X_INSUREDUNIT.INSURED_UNIT_ID=INSURED_UNIT.INSURED_UNIT_ID");
                    sbSQL = sbSQL.Append(" INNER JOIN ENTITY ON ENTITY.ENTITY_ID=INSURED_UNIT.ENTITY_ID");
                }
                using (DbReader objReader = DbFactory.GetDbReader(m_fda.Factory.Context.DbConn.ConnectionString, sbSQL.ToString()))
                {
                    if (objReader != null)
                    {
                        while (objReader.Read())
                        {
                            objUnitList = new ExpandoObject();
                            lPolicyUnitRowId = Conversion.ConvertStrToLong(objReader.GetValue("POLICY_UNIT_ROW_ID").ToString());
                            sUnit = objReader.GetString("Unit");
                            objUnitList.name = sUnit;
                            objUnitList.value = lPolicyUnitRowId;
                            objList.Add(objUnitList);
                        }
                    }
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FundManager.CheckUtility.Error", base.ClientId), p_objEx);
            }
        }

        //smishra25:Changing the access modifier to public
        public override void Init()
        { InitNew(); }

        public virtual void InitNew()
        {
            string sTypeName;

            if (objData != null && m_ClassName == "")
                sTypeName = objData.GetType().Name;
            else
                sTypeName = m_ClassName;
            //Allows DataModel to throw the exception if ClassName is invalid.
            if (m_PreInitHandler != null)
                objData = this.m_fda.Factory.GetDataModelObject(sTypeName, false, m_PreInitHandler) as DataObject;
            else
                objData = this.m_fda.Factory.GetDataModelObject(sTypeName, false) as DataObject;

            //Enable this object to call custom script
            objData.FiringScriptFlag = 2;
        }
        public bool MoveFirst()
        {
            bool bCancel = false;
            try
            {
                CurrentAction = EnumFormActionType.MoveFirst;
                BeforeMoveFirst(ref bCancel);
                if (!bCancel)
                    BeforeAction(CurrentAction, ref bCancel);

                if (bCancel)
                {
                    this.Cancelled = true;
                    CurrentAction = EnumFormActionType.None;
                    return false;
                }
                ClearViewNodeChanges();
                pINav.MoveFirst();
                AfterMoveFirst();
                AfterAction(CurrentAction);
                UpdateForm();
                m_DataChanged = false;
            }
            catch (Exception e)
            {
                Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.MoveFirst.Exception", base.ClientId), BusinessAdaptorErrorType.Error);
                CurrentAction = EnumFormActionType.None;
                return false;
            }
            CurrentAction = EnumFormActionType.None;
            return true;
        }

        public bool MoveLast()
        {
            bool bCancel = false;
            try
            {
                CurrentAction = EnumFormActionType.MoveLast;
                BeforeMoveLast(ref bCancel);
                if (!bCancel)
                    BeforeAction(CurrentAction, ref bCancel);

                if (bCancel)
                {
                    this.Cancelled = true;
                    CurrentAction = EnumFormActionType.None;
                    return false;
                }
                ClearViewNodeChanges();
                pINav.MoveLast();
                AfterMoveLast();
                AfterAction(CurrentAction);
                UpdateForm();
                m_DataChanged = false;
            }
            catch (Exception e)
            {
                Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.MoveLast.Exception", base.ClientId), BusinessAdaptorErrorType.Error);
                CurrentAction = EnumFormActionType.None;
                return false;
            }
            CurrentAction = EnumFormActionType.None;
            return true;
        }

        public bool MoveNext()
        {
            bool bCancel = false;
            try
            {
                CurrentAction = EnumFormActionType.MoveNext;
                if (!Adaptor.UserLogin.IsAllowedEx(m_SecurityId, RMO_VIEW))
                {
                    CurrentAction = EnumFormActionType.None;
                    return false;
                }

                BeforeMoveNext(ref bCancel);
                if (!bCancel)
                    BeforeAction(CurrentAction, ref bCancel);

                if (bCancel)
                {
                    this.Cancelled = true;
                    CurrentAction = EnumFormActionType.None;
                    return false;
                }
                ClearViewNodeChanges();
                pINav.MoveNext();

                AfterMoveNext();
                AfterAction(CurrentAction);
                UpdateForm();
                m_DataChanged = false;
            }
            catch (Exception e)
            {
                Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.MoveNext.Exception", base.ClientId), BusinessAdaptorErrorType.Error);
                CurrentAction = EnumFormActionType.None;
                return false;
            }
            CurrentAction = EnumFormActionType.None;
            return true;
        }

        public bool MovePrevious()
        {
            bool bCancel = false;
            try
            {
                CurrentAction = EnumFormActionType.MovePrevious;
                if (!Adaptor.UserLogin.IsAllowedEx(m_SecurityId, RMO_VIEW))
                {
                    CurrentAction = EnumFormActionType.None;
                    return false;
                }

                BeforeMovePrevious(ref bCancel);
                if (!bCancel)
                    BeforeAction(CurrentAction, ref bCancel);

                if (bCancel)
                {
                    this.Cancelled = true;
                    CurrentAction = EnumFormActionType.None;
                    return false;
                }
                ClearViewNodeChanges();
                pINav.MovePrevious();

                AfterMovePrevious();
                AfterAction(CurrentAction);
                UpdateForm();
                m_DataChanged = false;
            }
            catch (Exception e)
            {
                Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.MovePrevious.Exception", base.ClientId), BusinessAdaptorErrorType.Error);
                CurrentAction = EnumFormActionType.None;
                return false;
            }
            CurrentAction = EnumFormActionType.None;
            return true;
        }

        public override bool MoveTo(params int[] paramValue) //MITS 12151
        {
            if (paramValue[0] == 0)
            {
                return false;
            }

            base.CurrentAction = EnumFormActionType.MoveTo;
            pINav.MoveTo(paramValue[0]);
            UpdateForm();
            return true;
        }

        public virtual void OnParentFormChanged()
        { }

        public virtual void OnUpdateObject()
        { }

        public void RenderEntityCategoryList(Entity objEntity)
        {
            Codes objCodes = null;
            int iTableId = 0;
            System.Collections.SortedList objSortedList = null;
            List<Codes> objList = new List<Codes>();
            EntityXCategory objCategory = null;
            objSortedList = new System.Collections.SortedList();
            foreach (EntityXCategory objEntityXCategory in objEntity.EntityXCategoryList)
            {
                objSortedList.Add(objEntity.Context.LocalCache.GetShortCode(objEntityXCategory.CodeId), objEntityXCategory);
            }

            for (int j = 0; j < objSortedList.Count; j++)
            {
                objCategory = (EntityXCategory)objSortedList.GetByIndex(j);
                if (objCategory.CodeId > 0)
                {
                    objCodes = new Codes();
                    objCodes.Id = objCategory.CodeId;
                    objCodes.ShortCode = objEntity.Context.LocalCache.GetShortCode(objCategory.CodeId);
                    objCodes.Desc = objEntity.Context.LocalCache.GetCodeDesc(objCategory.CodeId);
                    if (iTableId == 0)
                    {
                        iTableId = objEntity.Context.LocalCache.GetCodeTableId(objCategory.CodeId);
                    }
                    objCodes.CodeTable = objEntity.Context.LocalCache.GetTableName(iTableId);

                    objList.Add(objCodes);
                }
            }
            base.ResetSysExData("EntityXCategoryList", objList);
        }

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public bool Save()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            bool bCancel = false;
            try
            {
                CurrentAction = EnumFormActionType.Save;

                if (this.m_DataChanged)
                {
                    BeforeSave(ref bCancel);
                    if (!bCancel)
                        base.BeforeAction(CurrentAction, ref bCancel);

                    if (bCancel)
                    {
                        this.Cancelled = true;
                        CurrentAction = EnumFormActionType.None;
                        return false;
                    }
                }

                if (this.Validate() && this.AfterValidate())
#pragma warning disable S125 // Sections of code should not be commented out
                {
                    if (m_DataChanged && pIPer != null)
                    {
                        pIPer.Save();
                        m_DataChanged = false;
                    }

                    ClearViewNodeChanges();
                    AfterSave();
                    AfterAction(CurrentAction);
                    UpdateForm();
                    m_DataChanged = false;
                    UpdateRecentRecords();

                    //if (m_ClassName == "Claim")
                    //{
                    //    recordId = ((Claim)(objData)).ClaimId.ToString();
                    //    recordNumber = ((Claim)(objData)).ClaimNumber;
                    //    recordType = "claim";

                    //    CommonFunctions.UpdateRecentRecords(this.Adaptor.connectionString
                    //        , this.Adaptor.UserLogin.UserId.ToString()
                    //        , recordType
                    //        , recordId
                    //        , recordNumber, base.ClientId);
                    //}
                    //else if (m_ClassName == "EventXDatedText")
                    //{
                    //    EventXDatedText objEventXDatedText = objData as EventXDatedText;

                    //    if (objEventXDatedText != null)
                    //    {
                    //        recordId = objEventXDatedText.EventId.ToString();
                    //        recordType = "event";
                    //        CommonFunctions.UpdateRecentRecords(this.Adaptor.connectionString
                    //            , this.Adaptor.UserLogin.UserId.ToString()
                    //            , recordType
                    //            , recordId, base.ClientId);
                    //    }
                    //}
                    //else if (m_ClassName == "EventXOsha")
                    //{
                    //    EventXOsha objEventXOsha = objData as EventXOsha;

                    //    if (objEventXOsha != null)
                    //    {
                    //        recordId = objEventXOsha.EventId.ToString();
                    //        recordType = "event";
                    //        CommonFunctions.UpdateRecentRecords(this.Adaptor.connectionString
                    //            , this.Adaptor.UserLogin.UserId.ToString()
                    //            , recordType
                    //            , recordId, base.ClientId);
                    //    }
                    //}
                    //else
                    //{
                    //    if (objData != null)
                    //    {
                    //        Object objParent = (DataRoot)(objData).Parent;
                    //        if (objParent != null)
                    //        {
                    //            Type objectType = objParent.GetType();
                    //            if (objectType.FullName == "Riskmaster.DataModel.Claim")
                    //            {
                    //                recordId = ((Claim)(objParent)).ClaimId.ToString();
                    //                recordNumber = ((Claim)(objParent)).ClaimNumber;
                    //                recordType = "claim";
                    //                CommonFunctions.UpdateRecentRecords(this.Adaptor.connectionString
                    //                    , this.Adaptor.UserLogin.UserId.ToString()
                    //                    , recordType
                    //                    , recordId
                    //                    , recordNumber, base.ClientId);
                    //            }
                    //            else if (objectType.FullName == "Riskmaster.DataModel.Event")
                    //            {
                    //                recordId = ((Event)(objParent)).EventId.ToString();
                    //                recordNumber = ((Event)(objParent)).EventNumber;
                    //                recordType = "event";

                    //                CommonFunctions.UpdateRecentRecords(this.Adaptor.connectionString
                    //                    , this.Adaptor.UserLogin.UserId.ToString()
                    //                    , recordType
                    //                    , recordId
                    //                    , recordNumber, base.ClientId);
                    //            }
                    //        }
                    //    }
                    //}

                }
#pragma warning restore S125 // Sections of code should not be commented out
                else
                {
                    switch (m_ClassName.ToUpper().Trim())
                    {
                        case "FUNDSAUTOBATCH":
                        case "FUNDS":
                        case "POLICYENH":
                            b_UpdateFormCalledOnValidationFailure_Funds = true;
                            UpdateForm();//Calling update form for MITS 18937.
                            m_DataChanged = false;
                            break;

                        case "CLAIMXPOLDED":
                            UpdateForm();
                            break;

                        default:
                            break;
                    }
                }
            }
            catch (Exception e)
            {
#pragma warning disable S1110 // Redundant pairs of parentheses should be removed
                if ((((DataRoot)(this.m_objData))).Context.ScriptValidationErrors.Count == 0) //Mits id : 27990 - Govind
                    Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.Save.Exception", base.ClientId), BusinessAdaptorErrorType.Error);
#pragma warning restore S1110 // Redundant pairs of parentheses should be removed
                if (string.Compare(m_ClassName, "ADMTable", true) == 0)
                {
                    foreach (System.Collections.DictionaryEntry objError in ((DataRoot)(this.m_objData)).Context.ScriptValidationErrors)
                        Errors.Add("ValidationScriptError", objError.Value.ToString(), BusinessAdaptorErrorType.Error);
                }
                else
                {
                    foreach (System.Collections.DictionaryEntry objError in this.objData.Context.ScriptValidationErrors)
                        Errors.Add("ValidationScriptError", objError.Value.ToString(), BusinessAdaptorErrorType.Error);
                }
                CurrentAction = EnumFormActionType.None;
                return false;
            }
            CurrentAction = EnumFormActionType.None;
            return true;
        }

        internal virtual void UpdateRequestData()
        {

        }


#pragma warning disable S125 // Sections of code should not be commented out
        //    return base.m_fda.GetCachedObject(SESSION_OBJ_USERLIMITS) as UserLoginLimits;
        //}
        /// <summary>
        /// Updates the form.
        /// </summary>
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public override void UpdateForm()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
#pragma warning restore S125 // Sections of code should not be commented out
        {
            Claim objClaim = objData as Claim;
            bool bIsJurisViewAllowed = Adaptor.UserLogin.IsAllowedEx(m_SecurityId + JUR_OFFSET, RMO_VIEW);
            if (objClaim != null)
            {
                if (objClaim.LineOfBusCode != 243 && objClaim.LineOfBusCode != 844) bIsJurisViewAllowed = false;
                if (string.Equals(this.RequestData.SysFormName, "nonocc", StringComparison.InvariantCultureIgnoreCase))
                {
                    bIsJurisViewAllowed = false;
                }
            }
            if (objData.GetType().GetProperty("Jurisdictionals") != null && bIsJurisViewAllowed)
            {
#pragma warning disable S3878 // Arrays should not be created for params parameters
                Jurisdictionals objJur = (objData.GetProperty("Jurisdictionals", Array.Empty<object>()) as Jurisdictionals);
#pragma warning restore S3878 // Arrays should not be created for params parameters
                if (objJur != null)
                {
                    XDocument objJurisDoc = XDocument.Parse(objJur.ViewXml.OuterXml);
                    if (!Adaptor.UserLogin.IsAllowedEx(m_SecurityId + JUR_OFFSET, RMO_UPDATE))
                    {
                        objJurisDoc.Descendants("control").Attributes("readonly").Remove();
                        var elementlist = objJurisDoc.Descendants("control").ToList();
                        elementlist.ForEach(x => x.Add(new XAttribute("readonly", "true")));
                    }

                    this.RequestData.SysViewSection = objJurisDoc.ToString();
                }
            }

            OnUpdateForm();
            bool bIsSuppViewAllowed = Adaptor.UserLogin.IsAllowedSuppEx(m_SecurityId + RMO_SUPP, RMO_ACCESS);

            if (!bIsSuppViewAllowed)
            {
                if (!KillNodes.Contains("suppdata"))
                {
                    KillNodes.Add("suppdata");
                }

                if (!KillNodes.Contains("suppgroup"))
                {
                    KillNodes.Add("suppgroup");
                }
            }

            KillNodes.Add("lookup");

            foreach (System.Collections.DictionaryEntry objError in this.objData.Context.ScriptWarningErrors)
            {
                Errors.Add("WarningScriptError", objError.Value.ToString(), BusinessAdaptorErrorType.Warning);
            }
            bool alwaysValidateAddress = false;
            switch (this.RequestData.SysFormName.ToLower())
            {
                case "entityxaddresses":
                case "entitymaint":
                case "claimant":
                case "people":
                case "patient":
                case "physician":
                case "employee":
                case "orghierarchymaint":
                case "defendant":
                case "driver":
                case "staff":
                    base.ResetSysExData("useMultipleAddress", this.Adaptor.Factory.Context.InternalSettings.SysSettings.UseMultipleAddresses);
                    alwaysValidateAddress = this.Adaptor.Factory.Context.LocalCache.AlwaysValidateAddress();
                    base.ResetSysExData("validateAddress", alwaysValidateAddress);
                    break;

                case "claimgc":
                case "claimwc":
                case "claimhc":
                case "claimva":
                case "claimlc":
                case "claimpc":
                case "claimdi":
                    if (!objData.Context.InternalSettings.SysSettings.UseAdjusterTrackingHistory)
                    {
                        base.AddKillNode("adjusterHistory");
                    }
                    break;

                case "adjuster":
                    if (!objData.Context.InternalSettings.SysSettings.UseAdjusterTrackingHistory)
                    {
                        base.AddKillNode("adjusterHistory");
                        base.AddKillNode("adjusterstatuscode");
                    }
                    break;

                default:
                    break;
            }
        }
        public override void UpdateObject()
        {
            OnUpdateObject();
            m_DataChanged = m_DataChanged || objData.AnyDataChanged;
            objData.DataChanged = m_DataChanged;
        }

        public override bool Validate()
        {
            bool bCancel = false;
            bool bRet = true;
            try
            {
                if (m_DataChanged)
                {
                    // Do Any Custom Validation Stuff
                    OnValidate(ref bCancel);
                    bRet = !bCancel;

                    // Doing this validation after Custom allows
                    // custom logic to set Supp Values prior to attempting supp validation.
                    if (objData.GetType().GetProperty("Supplementals") != null)
                        bRet &= ValidateSupplementals();

                    // Run Validation from DataModel
                    if (this.objData.ByPassScriptEditor && pIPer != null)
                    {
                        bRet &= pIPer.Validate();
                        foreach (System.Collections.DictionaryEntry objError in this.objData.Context.ScriptValidationErrors)
                            Errors.Add("ValidationScriptError", objError.Value.ToString(), BusinessAdaptorErrorType.Error);
                    }
                }
            }
            catch (Exception e)
            {
                Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.Validate.Exception", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

            return bRet;
        }

        /// <summary>
        /// Function checks the security permission to Entry/Edit of entity fields.
        /// If no permssion than entity fields are diabled for editing
        /// </summary>
        /// <param name="sFormName">form name</param>
        /// <param name="iOwnEditSecurityID">security Id</param>
        protected void AdjusterPermissionChecksEntityEdit(string sFormName, int iOwnEditSecurityID)
        {
            if (!base.ModuleSecurityEnabled)
                return;

            if (Adaptor.UserLogin.IsAllowedEx(iOwnEditSecurityID))
                return;
            base.AddReadOnlyNode("adjfirstname");
            base.AddReadOnlyNode("adjtitle");
            base.AddReadOnlyNode("adjmiddlename");
            base.AddReadOnlyNode("adjaddr1");
            base.AddReadOnlyNode("adjphone1");
            base.AddReadOnlyNode("adjaddr2");
            base.AddReadOnlyNode("adjaddr3");
            base.AddReadOnlyNode("adjaddr4");
            base.AddReadOnlyNode("adjphone2");
            base.AddReadOnlyNode("adjcity");
            base.AddReadOnlyNode("adjfaxnumber");
            base.AddReadOnlyNode("adjstateid");
            base.AddReadOnlyNode("adjzipcode");
            base.AddReadOnlyNode("adjcountrycode");
            base.AddReadOnlyNode("adjlastname");
            base.AddLookUpFieldsReadOnlyNode("adjlastname", false, true);
        }

        /// <summary>
        /// Fill Event Detail location information from
        /// the Department IF all 4 criteria are met:
        ///1.  non-save postback (SysCmd of 7, see form.js, FillEventLocationDetails()) AND
        ///2.  a dept is selected AND
        ///3.  On Premises checkbox selected AND
        ///4.  ALL event location fields are empty
        /// </summary>
        /// <param name="objEvent">Event object</param>
        protected void PopulateEventDetailLocation(Event objEvent)
        {
            if (this.RequestData.SysCmd.Equals(7) && objEvent.OnPremiseFlag && objEvent.DeptEid != 0)
            {
                string SQL = String.Format(@"SELECT * FROM ENTITY WHERE ENTITY_ID = {0}", objEvent.DeptEid);
                using (DbReader objReader = objEvent.Context.DbConnLookup.ExecuteReader(SQL))
                {
                    while (objReader.Read())
                    {
                        objEvent.Addr1 = Convert.ToString(objReader.GetValue("ADDR1"));
                        objEvent.Addr2 = Convert.ToString(objReader.GetValue("ADDR2"));
                        objEvent.Addr3 = Convert.ToString(objReader.GetValue("ADDR3"));
                        objEvent.Addr4 = Convert.ToString(objReader.GetValue("ADDR4"));
                        objEvent.City = Convert.ToString(objReader.GetValue("CITY"));
                        objEvent.StateId = Convert.ToInt32(objReader.GetValue("STATE_ID"));
                        objEvent.ZipCode = Convert.ToString(objReader.GetValue("ZIP_CODE"));
                        objEvent.CountyOfInjury = Convert.ToString(objReader.GetValue("COUNTY"));
                        objEvent.CountryCode = Convert.ToInt32(objReader.GetValue("COUNTRY_CODE"));
                    }
                }
            }
        }

        /// <summary>
        /// Function checks the security permission to Entry/Edit of entity fields.
        /// If no permssion than entity fields are diabled for editing
        /// </summary>
        /// <param name="sFormName">form name</param>
        /// <param name="iOwnEditSecurityID">security Id</param>
        protected void QuotationPermissionChecksEntityEdit(string sFormName, int iOwnEditSecurityID)
        {
            if (!ModuleSecurityEnabled || Adaptor.UserLogin.IsAllowedEx(iOwnEditSecurityID))
                return;

            base.AddReadOnlyNode("vendorfirstname");
            base.AddReadOnlyNode("vendortitle");
            base.AddReadOnlyNode("vendormiddlename");
            base.AddReadOnlyNode("vendoraddr1");
            base.AddReadOnlyNode("vendorphone1");
            base.AddReadOnlyNode("vendoraddr2");
            base.AddReadOnlyNode("vendoraddr3");
            base.AddReadOnlyNode("vendoraddr4");
            base.AddReadOnlyNode("vendorphone2");
            base.AddReadOnlyNode("vendorcity");
            base.AddReadOnlyNode("vendorfaxnumber");
            base.AddReadOnlyNode("vendorstateid");
            base.AddReadOnlyNode("vendorzipcode");
            base.AddReadOnlyNode("vendorcountrycode");
            base.AddReadOnlyNode("vendorphone3");
            base.AddReadOnlyNode("vendoremailtypecode");
            base.AddReadOnlyNode("vendoremailaddress");
        }

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        protected bool ValidateSupplementals()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            bool ret = true;
            try
            {
                Claims.DataModel.SupplementalFieldTypes EN;
                Supplementals objSupps = null;
                bool b;

                if (m_objData.GetType().GetProperty("Supplementals") != null)  //has prop check
                    objSupps = (objData.GetProperty("Supplementals") as Supplementals); //Fetch prop value.

                if (objSupps == null)
                {
                    return true;
                }

                if (objSupps.IsAnyRequired)
                {
                    foreach (Claims.DataModel.SupplementalField objSuppField in objSupps as IEnumerable)
                    {
                        EN = objSuppField.FieldType;
                        if (objSuppField.Required &&
                            EN != SupplementalFieldTypes.SuppTypePrimaryKey &&
                            EN != SupplementalFieldTypes.SuppTypeSecondaryKey && objSuppField.Visible)
                        {
                            b = false;
                            if (EN == SupplementalFieldTypes.SuppTypeClaimLookup ||
                                EN == SupplementalFieldTypes.SuppTypeCode ||
                                EN == SupplementalFieldTypes.SuppTypeEntity ||
                                EN == SupplementalFieldTypes.SuppTypeEventLookup ||
                                EN == SupplementalFieldTypes.SuppTypeVehicleLookup ||
                                EN == SupplementalFieldTypes.SuppTypeCurrency)// JP 12/1/2003   Didn't handle entity supps
                                b = ("" + objSuppField.Value == "" || "" + objSuppField.Value == "0");
                            else if (objSuppField.IsMultiValue || objSuppField.IsUserLookup)
                                b = (objSuppField.Values.Count == 0);
                            else if (EN == SupplementalFieldTypes.SuppTypeProgressNoteIC
                                || EN == SupplementalFieldTypes.SuppTypeMultiEntityIC
                                || EN == SupplementalFieldTypes.SuppTypeAttachmentIC)
                            {
                                b = false;
                            }
                            else if ("" + objSuppField.Value == "")
                                b = true;
                            if (b)  //Set Validation Error
                            {
                                this.Adaptor.m_err.Add("Validation Error", String.Format(Globalization.GetString("FormDataAdaptor.ScreenBase.ValidateSupplementals.RequiredSupplementalField", base.ClientId), objSuppField.Caption), BusinessAdaptorErrorType.Error);
                                ret = false;
                            }
                        }//if required and visible non-key field.
                    }//for each
                }
            }
            catch (Exception e)
            {
                Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.ValidateSupplementals.Exception", base.ClientId), BusinessAdaptorErrorType.Error);
            }
            return ret;
        }
        //public void GetManualDeductibleReservesInfo(int p_iParentRcRowID, int p_iPmtCurrCode, FinancialData objFinancialData, ref double dReserveBalance, ref double dblPaidTotal)

#pragma warning disable S125 // Sections of code should not be commented out
        //{
        //    int iDedRsvType = 0;
        //    int iLOB = 0;
        //    ReserveCurrent objRc = null;
        //    CvgXLoss objCvgLoss = null;
        //    int iDedTransCodeId = 0;
        //    int iDedRcRowId = 0;
        //    int iReserveSubType = 0;
        //    Riskmaster.Common.CommonFunctions.CurrencyTypeSelected objCurRSelected;
        //    bool bIsPaymentCurrClaimCurrDiff = false;
        //    int iPolicyCurr = 0;
        //    int iClaimCurr = 0;
        //    try
        //    {
        //        objRc = (ReserveCurrent)base.Adaptor.Factory.GetDataModelObject("ReserveCurrent", false);
        //        objRc.MoveTo(p_iParentRcRowID);
        //        iLOB = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_fda.Factory.Context.DbConn.ConnectionString, "SELECT LINE_OF_BUS_CODE FROM CLAIM WHERE CLAIM_ID=" + objRc.ClaimId), base.ClientId);
        //        objCvgLoss = (CvgXLoss)base.Adaptor.Factory.GetDataModelObject("CvgXLoss", false);
        //        objCvgLoss.MoveTo(objRc.CoverageLossId);
        //        iPolicyCurr = CommonFunctions.GetPolicyCurrencyCode(objRc.ClaimId, m_fda.Factory.Context.DbConn.ConnectionString, base.ClientId);
        //        iClaimCurr = CommonFunctions.GetClaimCurrencyCode(objRc.ClaimId, m_fda.Factory.Context.DbConn.ConnectionString);
        //        CommonFunctions.GetDedReserveMappingValues(m_fda.Factory.Context.DbConn.ConnectionString, objRc.ReserveTypeCode, ref iDedRsvType, ref iDedTransCodeId, ref iReserveSubType, iLOB, base.ClientId);
        //        iDedRcRowId = objFinancialData.GetRcRowId(objRc.ClaimId, objRc.ClaimantEid, 0, iDedRsvType, objCvgLoss.PolCvgRowId, objCvgLoss.LossCode, objRc.ReserveCategory, Conversion.ConvertStrToBool(m_fda.Factory.Context.InternalSettings.SysSettings.FilterfinancialkeywithPolicyLOB.ToString()));
        //        if (p_iPmtCurrCode == iPolicyCurr)
        //        {
        //            objCurRSelected = CommonFunctions.CurrencyTypeSelected.PolicyCurrencyTypeSelected;
        //        }
        //        else if (p_iPmtCurrCode == this.m_fda.Factory.Context.InternalSettings.SysSettings.BaseCurrencyType)
        //        {
        //            objCurRSelected = CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected;
        //        }
        //        else
        //        {
        //            objCurRSelected = CommonFunctions.CurrencyTypeSelected.ClaimCurrencyTypeSelected;
        //            bIsPaymentCurrClaimCurrDiff = p_iPmtCurrCode != iClaimCurr;
        //        }

        //        dReserveBalance = objFinancialData.GetReserveBalanceFromDb(iDedRcRowId, objCurRSelected);
        //        dblPaidTotal = objFinancialData.GetPaidTotalFromDb(iDedRcRowId, objCurRSelected);
        //        if (bIsPaymentCurrClaimCurrDiff)
        //        {
        //            double dblExchangeRate = CommonFunctions.ExchangeRateSrc2Dest(iClaimCurr, p_iPmtCurrCode, m_fda.Factory.Context.DbConn.ConnectionString, base.ClientId);
        //            dReserveBalance = dReserveBalance * dblExchangeRate;
        //            dblPaidTotal = dblPaidTotal * dblExchangeRate;
        //        }
        //    }
        //    finally
        //    {
        //        if (objRc != null)
        //        {
        //            objRc.Dispose();
        //        }
        //        if (objCvgLoss != null)
        //        {
        //            objCvgLoss.Dispose();
        //        }
        //    }
        //}

        //public void GetReservesInfo(int iRcRowId, int p_iPmtCurrCode, FinancialData objFinancialData, ref double dReserveBalance, ref double dblPaidTotal)
        //{
        //    int iPolicyCurrCd = 0;
        //    int iClaimCurrCode = 0;
        //    bool bIsPaymentCurrClaimCurrDiff = false;
        //    Riskmaster.Common.CommonFunctions.CurrencyTypeSelected objCurRSelected;
        //    int iClaimId = 0;
        //    iClaimId = base.GetSysExDataNodeInt("ClaimId");
        //    iClaimCurrCode = CommonFunctions.GetClaimCurrencyCode(iClaimId, m_fda.Factory.Context.DbConn.ConnectionString);
        //    iPolicyCurrCd = CommonFunctions.GetPolicyCurrencyCode(iClaimId, m_fda.Factory.Context.DbConn.ConnectionString, base.ClientId);
        //    if (iPolicyCurrCd == 0)
        //    {
        //        iPolicyCurrCd = m_fda.Factory.Context.InternalSettings.SysSettings.BaseCurrencyType;
        //    }
        //    if (p_iPmtCurrCode == iPolicyCurrCd)
        //    {
        //        objCurRSelected = CommonFunctions.CurrencyTypeSelected.PolicyCurrencyTypeSelected;
        //    }
        //    else if (p_iPmtCurrCode == this.m_fda.Factory.Context.InternalSettings.SysSettings.BaseCurrencyType)
        //    {
        //        objCurRSelected = CommonFunctions.CurrencyTypeSelected.BaseCurrencyTypeSelected;
        //    }
        //    else
        //    {
        //        objCurRSelected = CommonFunctions.CurrencyTypeSelected.ClaimCurrencyTypeSelected;
        //        bIsPaymentCurrClaimCurrDiff = p_iPmtCurrCode != iClaimCurrCode;
        //    }

        //    dReserveBalance = objFinancialData.GetReserveBalanceFromDb(iRcRowId, objCurRSelected);
        //    dblPaidTotal = objFinancialData.GetPaidTotalFromDb(iRcRowId, objCurRSelected);
        //    if (bIsPaymentCurrClaimCurrDiff)
        //    {
        //        double dblExchangeRate = CommonFunctions.ExchangeRateSrc2Dest(iClaimCurrCode, p_iPmtCurrCode, m_fda.Factory.Context.DbConn.ConnectionString, base.ClientId);
        //        dReserveBalance = dReserveBalance * dblExchangeRate;
        //        dblPaidTotal = dblPaidTotal * dblExchangeRate;
        //    }
        //}

        //public void GetDeductibleData(int p_iRcRowID, ref bool bIsEligibleForDedProcessing, ref bool bOverrideDedFlagVisible, ref string sSelectedDedTypeCode, ref int deductibleType)
        //{
        //    int iReserveTypeCode = 0;
        //    string sSQL = string.Empty;
        //    string sReserveShortCode = string.Empty;
        //    string sReserveCodeDesc = string.Empty;
        //    string sReserveParentShortCd = string.Empty, sReserveParentDesc = string.Empty;
        //    FundManager objfundsManager = null;
        //    int iClaimId = 0;
        //    int iCovTypeCode = 0;
        //    int iPolicyUnitRowId = 0;
        //    string sCovgSeqNum = string.Empty;
        //    string sTransSeqNum = string.Empty;
        //    string sCovKey = string.Empty;
        //    int iLOB = 0;
        //    sSQL = "SELECT RC.RESERVE_TYPE_CODE, RC.CLAIM_ID,PCT.COVERAGE_TYPE_CODE,PCT.POLICY_UNIT_ROW_ID,CVG_SEQUENCE_NO,TRANS_SEQ_NO,COVERAGE_KEY FROM RESERVE_CURRENT RC INNER JOIN COVERAGE_X_LOSS CVG ON RC.POLCVG_LOSS_ROW_ID= CVG.CVG_LOSS_ROW_ID INNER JOIN POLICY_X_CVG_TYPE PCT ON CVG.POLCVG_ROW_ID=PCT.POLCVG_ROW_ID AND RC.RC_ROW_ID=" + p_iRcRowID;
        //    using (DbReader objRdr = DbFactory.GetDbReader(m_fda.Factory.Context.DbConn.ConnectionString, sSQL))
        //    {
        //        if (objRdr.Read())
        //        {
        //            iReserveTypeCode = Conversion.ConvertObjToInt(objRdr.GetValue("RESERVE_TYPE_CODE"), base.ClientId);
        //            iClaimId = Conversion.ConvertObjToInt(objRdr.GetValue("CLAIM_ID"), base.ClientId);
        //            iCovTypeCode = Conversion.ConvertObjToInt(objRdr.GetValue("COVERAGE_TYPE_CODE"), base.ClientId);
        //            iPolicyUnitRowId = Conversion.ConvertObjToInt(objRdr.GetValue("POLICY_UNIT_ROW_ID"), base.ClientId);
        //            sCovgSeqNum = Conversion.ConvertObjToStr(objRdr.GetValue("CVG_SEQUENCE_NO"));
        //            sTransSeqNum = Conversion.ConvertObjToStr(objRdr.GetValue("TRANS_SEQ_NO"));
        //            sCovKey = Conversion.ConvertObjToStr(objRdr.GetValue("COVERAGE_KEY"));
        //        }
        //    }

        //    objfundsManager = new FundManager(m_fda.Factory.Context.RMUser.objRiskmasterDatabase.DataSourceName, m_fda.Factory.Context.RMUser.LoginName, m_fda.Factory.Context.RMUser.Password, m_fda.Factory.Context.RMUser.UserId, m_fda.Factory.Context.RMUser.GroupId, base.ClientId);
        //    bIsEligibleForDedProcessing = objfundsManager.IsEligibleForDeductibleProcessing(iReserveTypeCode, iClaimId, iCovTypeCode, iPolicyUnitRowId, sCovgSeqNum, sTransSeqNum, sCovKey, out sSelectedDedTypeCode);
        //    bool bIsDedProcAllowed = false;
        //    iLOB = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_fda.Factory.Context.DbConn.ConnectionString, "SELECT LINE_OF_BUS_CODE FROM CLAIM WHERE CLAIM_ID=" + iClaimId), base.ClientId);
        //    if (iLOB > 0)
        //    {
        //        bIsDedProcAllowed = m_fda.Factory.Context.RMUser.IsAllowedEx(FormBase.DED_PROC_SHOW);//ddhiman 10/14/2014, SMS Settings for deductible Procesing
        //        if (m_fda.Factory.Context.InternalSettings.ColLobSettings[iLOB].ApplyDedToPaymentsFlag == -1 && m_fda.Factory.Context.InternalSettings.SysSettings.UsePolicyInterface && bIsDedProcAllowed)
        //        {
        //            bOverrideDedFlagVisible = true;
        //        }
        //        else
        //        {
        //            bOverrideDedFlagVisible = false;
        //        }
        //    }

        //    deductibleType = m_fda.Factory.Context.LocalCache.GetCodeId("ND", "DEDUCTIBLE_TYPE");

        //}
        //public void UpdateEntityCategory(Entity objEntity)
        //{
        //    if (objEntity.Context.InternalSettings.SysSettings.UseEntityRole)
        //    {
        //        object tempobj = null;
        //        this.RequestData.SysExData.TryGetMember("EntityXCategoryList", out tempobj);
        //        string sEntityCategoryList = "";

        //        var dbCategoryIds = objEntity.EntityXCategoryList.Cast<EntityXCategory>().Select(x => x.CodeId).ToList();
        //        if ((tempobj as JArray) != null)
        //        {
        //            var uiCategoryList = (tempobj as JArray).Select(x => (int)x["id"]).ToList();

        //            var removedlist = dbCategoryIds.FindAll(x => !uiCategoryList.Contains(x));
        //            removedlist.ForEach(x => { objEntity.EntityXCategoryList.Remove(x); });
        //            dbCategoryIds = objEntity.EntityXCategoryList.Cast<EntityXCategory>().Select(x => x.CodeId).ToList();
        //            sEntityCategoryList = string.Join(" ", uiCategoryList.ToList());
        //        }
        //        objEntity.UpdateEntityCategory((objEntity as IDataModel), sEntityCategoryList.Trim());
        //    }
        //}

        /// <summary>
        /// Checks the extra security.
        /// </summary>
        //protected void CheckExtraSecurity()
        //{
        //    bool isClaimGC = this is ClaimGCForm;
        //    bool isClaimWC = this is ClaimWCForm;
        //    bool isClaimVA = this is ClaimVAForm;

        //    if (!Conversion.ConvertStrToBool(objData.Context.InternalSettings.SysSettings.EnableVSS.ToString()))
        //    {
        //        base.AddKillChildNode("vssassignment");
        //    }

        //    if (isClaimGC)
        //    {
        //        if (!GetFilteredListForClaimType(objData.Context.LocalCache.GetCodeId("PL", "LOSS_COMPONENT")))
        //        {
        //            this.AddKillChildNode("propertyloss");
        //        }
        //    }
        //    else
        //    {
        //        this.AddKillChildNode("propertyloss");
        //    }

        //    if (isClaimGC || isClaimWC)
        //    {
        //        if (!GetFilteredListForClaimType(this.objData.Context.LocalCache.GetCodeId("LL", "LOSS_COMPONENT")))
        //        {
        //            this.AddKillChildNode("liabilityloss");
        //        }
        //    }
        //    else
        //    {
        //        this.AddKillChildNode("liabilityloss");
        //    }

        //    if (isClaimGC || isClaimVA)
        //    {
        //        if (isClaimGC && !GetFilteredListForClaimType(this.objData.Context.LocalCache.GetCodeId("VL", "LOSS_COMPONENT")))
        //        {
        //            this.AddKillChildNode("unit");
        //        }
        //    }
        //    else
        //    {
        //        this.AddKillChildNode("unit");
        //    }

        //    this.AddKillChildNode("insuredloss");
        //    if (isClaimGC || isClaimWC)
        //    {
        //        if (!GetFilteredListForClaimType(this.objData.Context.LocalCache.GetCodeId("SUL", "LOSS_COMPONENT")))
        //        {
        //            this.AddKillChildNode("otherunitloss");
        //        }
        //    }
        //    else
        //    {
        //        this.AddKillChildNode("otherunitloss");
        //    }

        //    if (isClaimWC)
        //    {
        //        if (!GetFilteredListForClaimType(this.objData.Context.LocalCache.GetCodeId("SL", "LOSS_COMPONENT")))
        //        {
        //            this.AddKillChildNode("siteloss");
        //        }
        //    }
        //    else
        //    {
        //        this.AddKillChildNode("siteloss");
        //    }
        //}

        /// <summary>
        /// Gets the type of the filtered list for claim.
        /// </summary>
        /// <param name="codeId">The code identifier.</param>
        /// <returns></returns>
        private bool GetFilteredListForClaimType(int codeId)
#pragma warning restore S125 // Sections of code should not be commented out
        {
            try
            {
                string sQuery = string.Format("SELECT ROW_ID FROM CODE_X_CODE WHERE  CODE1 = {0} AND CODE2 = {1} AND DELETED_FLAG = 0", (objData as Claim).ClaimTypeCode, codeId);
                using (DbReader objRdr = DbFactory.GetDbReader(this.objData.Context.RMDatabase.ConnectionString, sQuery))
                {
                    if (objRdr.Read())
                    {
                        return true;
                    }

                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        public void UpdateEntityCategory(Entity objEntity)
        {
            if (objEntity.Context.InternalSettings.SysSettings.UseEntityRole)
            {
                object tempobj = null;
                this.RequestData.SysExData.TryGetMember("EntityXCategoryList", out tempobj);
                string sEntityCategoryList = "";

                var dbCategoryIds = objEntity.EntityXCategoryList.Cast<EntityXCategory>().Select(x => x.CodeId).ToList();
#pragma warning disable S2219 // Runtime type checking should be simplified
                if ((tempobj as JArray) != null)
                {
                    var uiCategoryList = (tempobj as JArray).Select(x => (int)x["id"]).ToList();

                    var removedlist = dbCategoryIds.FindAll(x => !uiCategoryList.Contains(x));
                    removedlist.ForEach(x => { objEntity.EntityXCategoryList.Remove(x); });
#pragma warning disable S1854 // Unused assignments should be removed
                    dbCategoryIds = objEntity.EntityXCategoryList.Cast<EntityXCategory>().Select(x => x.CodeId).ToList();
#pragma warning restore S1854 // Unused assignments should be removed
                    sEntityCategoryList = string.Join(" ", uiCategoryList.ToList());
                }
#pragma warning restore S2219 // Runtime type checking should be simplified
                objEntity.UpdateEntityCategory((objEntity as IDataModel), sEntityCategoryList.Trim());


            }
        }
        #region BRS Functions

        /// <summary>
        /// Fill BRS Model From Database Values unless objItem is specified - in which case, use it.
        /// </summary>
        /// <param name="objFundsTransSplit">The object funds trans split.</param>
        /// <param name="objBRSInvoiceDetail">The object BRS invoice detail.</param>
        /// <param name="p_objBillItem">The p object bill item.</param>
        /// <exception cref="RMAppException"></exception>
        //public void FillBRSDOM(ref FundsTransSplit objFundsTransSplit, ref Riskmaster.Web.Api.Models.BrsInvoiceDetail objBRSInvoiceDetail, ref BillItem p_objBillItem)

#pragma warning disable S125 // Sections of code should not be commented out
        //{
        //    //int Variables
        //    int iTransId = 0;
        //    int iSplitRowId = 0;
        //    int iProviderEid = 0;
        //    int iFeeSchedule = 0;
        //    int iFeeSchedule2 = 0;
        //    int iRcRowId = 0;
        //    int iCalcType = 0;
        //    int iTemp = 0;
        //    int iReserveTypeCode = 0;
        //    int iParentCode = 0;
        //    int iReserveSubTypeCode = 0;

        //    //Objects Variables
        //    Riskmaster.DataModel.FundsTransSplit objTransSplit = null;
        //    FeeSchedule objFeeSchedule = null;
        //    ProviderContractOverride objProviderContractOverride = null;
        //    Riskmaster.Settings.CCacheFunctions objCacheSettings = null;
        //    Riskmaster.Models.Codes objReserveType = null;
        //    Riskmaster.Models.Codes objCodes = null;
        //    List<Riskmaster.Models.Codes> objCodesList = null;
        //    string sTemp = string.Empty;
        //    string sTemp2 = string.Empty;
        //    string sShortCode = string.Empty;
        //    string sCodeDesc = string.Empty;
        //    bool bContractExists = false;
        //    bool bIsSavedSplit = false;
        //    bool bUseItem = false;
        //    try
        //    {
        //        if (p_objBillItem != null)
        //            m_objBillItem = p_objBillItem;

        //        if (m_objRequest != null && m_objRequest.GetParam("OVERRIDE") != null)
        //        {
        //            objProviderContractOverride = (ProviderContractOverride)m_objRequest.GetParam("OVERRIDE");
        //        }

        //        //Need to get values for provider
        //        if (objProviderContractOverride == null)
        //        {
        //            if (m_objBillItem.OverrideType != (int)Common.BillOverrideType.APPLY_UNKNOWN
        //                    && m_objBillItem.OverrideType != (int)Common.BillOverrideType.DO_NOT_OVERRIDE)
        //            {
        //                objProviderContractOverride = new ProviderContractOverride(m_objCommon, base.ClientId);
        //                objProviderContractOverride.m_dBilledAmt = m_objBillItem.AmountBilled;
        //                objProviderContractOverride.m_dOverrideAmount = m_objBillItem.AmountAllowed;
        //                objProviderContractOverride.OverrideOption = (Common.BillOverrideType)m_objBillItem.OverrideType;
        //                objProviderContractOverride.m_dPerDiemAmt = m_objBillItem.PerDiemAmount;
        //                objProviderContractOverride.m_dPerDiemAmtWithStopLoss = m_objBillItem.StopLossAmt;
        //                objProviderContractOverride.m_dSchedAmt = m_objBillItem.SchdAmount;
        //            }
        //        }

        //        iRcRowId = objBRSInvoiceDetail.RCRowId;
        //        iReserveSubTypeCode = GetResSubTypeInfo(iRcRowId);
        //        sShortCode = objFundsTransSplit.Context.LocalCache.GetShortCode(iReserveSubTypeCode).ToUpper();
        //        sCodeDesc = objFundsTransSplit.Context.LocalCache.GetCodeDesc(iReserveSubTypeCode);
        //        if (iRcRowId != 0 && sShortCode != "" && sCodeDesc != "")
        //        {
        //            Riskmaster.Models.Codes objReserveSubType = new Riskmaster.Models.Codes();
        //            objReserveSubType.ShortCode = sShortCode;
        //            objReserveSubType.Desc = sCodeDesc;
        //            objReserveSubType.Id = iReserveSubTypeCode;
        //            objBRSInvoiceDetail.ReserveSubType = objReserveSubType;
        //        }
        //        iTransId = objBRSInvoiceDetail.TransId;
        //        iSplitRowId = objBRSInvoiceDetail.FundsSplitRowId;
        //        iProviderEid = objBRSInvoiceDetail.ProviderEId;

        //        // There is a group of data that are "write once,  read-only" even during an edit.
        //        // This includes the date range and the fee schedule selection.
        //        // To respect this, we will only over-write these values when:
        //        // 1.) The Dom is being filled by a bill-item.
        //        //     (This BillItem will have these correct values from its creation\population.)
        //        if (objBRSInvoiceDetail.FromDate == "" || objBRSInvoiceDetail.FromDate == null || bUseItem)
        //        {
        //            objBRSInvoiceDetail.FromDate = m_objBillItem.StartDate == "" ? "" : Conversion.GetUIDate(m_objBillItem.StartDate, LanguageCode, base.ClientId);
        //            objBRSInvoiceDetail.ToDate = m_objBillItem.StartDate == "" ? "" : Conversion.GetUIDate(m_objBillItem.EndDate, LanguageCode, base.ClientId);
        //        }

        //        //Get fee table list
        //        GetFeeSchedules(ref objBRSInvoiceDetail, iProviderEid, Conversion.GetDate(objBRSInvoiceDetail.FromDate), Conversion.GetDate(objBRSInvoiceDetail.ToDate), iTransId, iSplitRowId);

        //        iFeeSchedule = objBRSInvoiceDetail.FeeSched;
        //        iFeeSchedule2 = objBRSInvoiceDetail.FeeSched2;
        //        if (string.IsNullOrEmpty(objBRSInvoiceDetail.County))
        //        {
        //            List<IDictionary<string, object>> objList = new List<IDictionary<string, object>>();
        //            GetOutPatientCounty(ref objList, objBRSInvoiceDetail.County);
        //            objBRSInvoiceDetail.CountyList = objList;
        //        }

        //        if (iSplitRowId > 0)
        //            bIsSavedSplit = true;

        //        if (m_objBillItem != null)
        //        {
        //            objTransSplit = m_objBillItem.objSplit;
        //            bUseItem = true;
        //        }
        //        else if (bIsSavedSplit)
        //        {
        //            objTransSplit = m_objFunds.TransSplitList[iSplitRowId];
        //            m_objBillItem = new BillItem(m_objCommon, base.ClientId);
        //            m_objBillItem.objSplit = objTransSplit;
        //        }
        //        else
        //        {
        //            objTransSplit = m_objFunds.TransSplitList.Add(iSplitRowId);
        //            m_objBillItem = new BillItem(m_objCommon, base.ClientId);
        //            m_objBillItem.objSplit = objTransSplit;
        //        }

        //        // Contract members of any stored Brsinvoicedetail are ignored.
        //        // fromdate/todate could have changed; this makes historic contract information irrelevent
        //        // Therefore, we find out if a new contract is applicable and stuff that boolean value
        //        // (rather than the original) back into the xml for the rest of this processing.
        //        if (m_objProviderContracts == null)
        //            m_objProviderContracts = (Riskmaster.DataModel.ProviderContracts)m_objCommon.g_objDataModelFactory.GetDataModelObject("ProviderContracts", false);
        //        if (!bUseItem)
        //        {
        //            bContractExists = FindContract(iProviderEid, Conversion.GetDate(objBRSInvoiceDetail.FromDate));
        //            objBRSInvoiceDetail.ContractExists = Conversion.ConvertBoolToInt(bContractExists, base.ClientId);
        //        }
        //        else
        //        {
        //            bContractExists = m_objBillItem.ContractExists;
        //            if (!bContractExists)
        //            {
        //                bContractExists = FindContract(iProviderEid, Conversion.GetDate(objBRSInvoiceDetail.FromDate));
        //                m_objBillItem.ContractExists = bContractExists;
        //            }
        //            if (!bContractExists)
        //                m_objProviderContracts = null;
        //        }

        //        //check for untenable situations:
        //        //if iFeeSchedule2 must be a contract
        //        if (iFeeSchedule2 > 0 && !bContractExists)
        //        {
        //            sTemp = "Error, 2nd fee schedule = " + iFeeSchedule2;
        //            sTemp = sTemp + " but no contract found for provider id=" + iProviderEid + ", from date=";
        //            sTemp = sTemp + Conversion.GetUIDate(objBRSInvoiceDetail.FromDate, LanguageCode, base.ClientId) + ", to date=";
        //            sTemp = sTemp + Conversion.GetUIDate(objBRSInvoiceDetail.FromDate, LanguageCode, base.ClientId);

        //            throw new RMAppException(sTemp);
        //        }

        //        //Get a FeeSchedule object for the feeschedule1 desc,calc type,percentile fields
        //        //calc type is determined by feeschedule1.
        //        //calc type determines free entry of billingcode and appearance/removal of dental/hospital/pharmacy fields
        //        //calc type determines appearance/removal of percentile combo box
        //        objFeeSchedule = new FeeSchedule(m_objCommon, base.ClientId);
        //        if (iFeeSchedule > 0)
        //        {
        //            objFeeSchedule.MoveToRecord(iFeeSchedule);
        //            iCalcType = (int)objFeeSchedule.ScheduleType;
        //        }
        //        else
        //        {
        //            iCalcType = -1;
        //            if (objTransSplit != null)
        //            {
        //                if (objTransSplit.BrsInvoiceDetail.TableCode > 0)
        //                {
        //                    iFeeSchedule = objTransSplit.BrsInvoiceDetail.TableCode;
        //                    objFeeSchedule.MoveToRecord(iFeeSchedule);
        //                    iCalcType = (int)objFeeSchedule.ScheduleType;
        //                }
        //                else
        //                {
        //                    iCalcType = -1;
        //                }
        //            }
        //            else
        //            {
        //                iCalcType = -1;
        //            }
        //        }

        //        objBRSInvoiceDetail.ContractExists = Conversion.ConvertBoolToInt(bContractExists, base.ClientId);
        //        objBRSInvoiceDetail.CalcType = iCalcType;
        //        if (!string.IsNullOrEmpty(m_objBillItem.FollowUpMessage))
        //            objBRSInvoiceDetail.FollUpLabel = m_objBillItem.FollowUpMessage;
        //        if (!bIsSavedSplit)
        //            objBRSInvoiceDetail.AmountToPay = 0.0;
        //        if (iFeeSchedule2 > 0)
        //            objBRSInvoiceDetail.FeeSchedDesc2 = m_objCommon.GetSingleString("USER_TABLE_NAME", "FEE_TABLES", "TABLE_ID = " + iFeeSchedule2);

        //        if (bContractExists)
        //        {
        //            objBRSInvoiceDetail.ProviderName = m_objCommon.GetSingleString("LAST_NAME", "ENTITY", "ENTITY_ID=" + iProviderEid);
        //            objBRSInvoiceDetail.ContrComments = m_objProviderContracts.Comments;

        //            if (m_objProviderContracts.StartDate != "")
        //                objBRSInvoiceDetail.ContrStartDate = Conversion.ToDate(m_objProviderContracts.StartDate, LanguageCode, base.ClientId).ToString();
        //            if (m_objProviderContracts.EndDate != "")
        //                objBRSInvoiceDetail.ContrEndDate = Conversion.ToDate(m_objProviderContracts.EndDate, LanguageCode, base.ClientId).ToString();

        //            if (m_objProviderContracts.Amount > 0)
        //                objBRSInvoiceDetail.ContrAmount = string.Format("{0:C}", m_objProviderContracts.Amount);
        //            else
        //                base.AddKillNode("contramount");
        //            if (m_objProviderContracts.FirstRate > 0)
        //                objBRSInvoiceDetail.ContrFirstRate = string.Format("{0:C}", m_objProviderContracts.FirstRate);
        //            else
        //                base.AddKillNode("contrfirstrate");
        //            if (m_objProviderContracts.RateChg > 0)
        //                objBRSInvoiceDetail.ContrFirstRateChanged = m_objProviderContracts.RateChg;
        //            else
        //                base.AddKillNode("contrfirstratechanged");
        //            if (m_objProviderContracts.SecondRate > 0)
        //                objBRSInvoiceDetail.ContrSecondRate = string.Format("{0:C}", m_objProviderContracts.SecondRate);
        //            else
        //                base.AddKillNode("contrsecondrate");
        //            if (m_objProviderContracts.RateChg2nd > 0)
        //                objBRSInvoiceDetail.ContrSecondRateChanged = m_objProviderContracts.RateChg2nd;
        //            else
        //                base.AddKillNode("contrsecondratechanged");
        //            if (m_objProviderContracts.LastRate > 0)
        //                objBRSInvoiceDetail.ContrLastRate = string.Format("{0:C}", m_objProviderContracts.LastRate);
        //            else
        //                base.AddKillNode("contrlastrate");
        //            if (m_objProviderContracts.Discount > 0)
        //                objBRSInvoiceDetail.ContrPercentage = string.Format("{0:0.00}", m_objProviderContracts.Discount);
        //            else
        //                base.AddKillNode("contrpercentage");
        //            if (m_objProviderContracts.Discount2nd > 0)
        //                objBRSInvoiceDetail.ContrPercentage2 = string.Format("{0:0.00}", m_objProviderContracts.Discount2nd);
        //            else
        //                base.AddKillNode("contrpercentage2");
        //            if (m_objProviderContracts.DiscountBill > 0)
        //                objBRSInvoiceDetail.ContrPercentageBill = string.Format("{0:0.00}", m_objProviderContracts.DiscountBill);
        //            else
        //                base.AddKillNode("contrpercentagebill");
        //        }
        //        if (iSplitRowId != 0 || bUseItem)
        //        {
        //            if (iRcRowId != 0)
        //            {
        //                iReserveTypeCode = GetResTypeCodeId(iRcRowId);
        //                sShortCode = objFundsTransSplit.Context.LocalCache.GetShortCode(iReserveTypeCode).ToUpper();
        //                sCodeDesc = objFundsTransSplit.Context.LocalCache.GetCodeDesc(iReserveTypeCode);
        //                objFundsTransSplit.Context.LocalCache.GetCodeInfo(iReserveTypeCode, ref sShortCode, ref sCodeDesc, m_fda.userLogin.objUser.NlsCode);
        //                objReserveType = new Riskmaster.Models.Codes();
        //                objReserveType.ShortCode = sShortCode;
        //                objReserveType.Desc = sCodeDesc;
        //                objReserveType.Id = iReserveTypeCode;
        //                objBRSInvoiceDetail.ReserveType = objReserveType;
        //            }
        //            else if (iRcRowId == 0)
        //            {
        //                iParentCode = objFundsTransSplit.Context.LocalCache.GetRelatedCodeId(objTransSplit.TransTypeCode);
        //                sShortCode = objFundsTransSplit.Context.LocalCache.GetShortCode(iParentCode).ToUpper();
        //                sCodeDesc = objFundsTransSplit.Context.LocalCache.GetCodeDesc(iParentCode);
        //                objFundsTransSplit.Context.LocalCache.GetCodeInfo(iParentCode, ref sShortCode, ref sCodeDesc, m_fda.userLogin.objUser.NlsCode);

        //                objReserveType = new Riskmaster.Models.Codes();
        //                objReserveType.ShortCode = sShortCode;
        //                objReserveType.Desc = sCodeDesc;
        //                objReserveType.Id = iParentCode;
        //                objBRSInvoiceDetail.ReserveType = objReserveType;
        //            }

        //            if (objTransSplit.BrsInvoiceDetail.UnitsBilledNum == 0 && m_objBillItem.UnitsBilled == 0)
        //                objBRSInvoiceDetail.UnitsBilledNum = 1;
        //            if (objTransSplit.BrsInvoiceDetail.UnitsBilledType == 1 || objTransSplit.BrsInvoiceDetail.UnitsBilledType <= 0)
        //                objBRSInvoiceDetail.UnitsBilledType = 1;
        //            if (m_objBillItem.FollowUpMessage.Length > 0)
        //                objBRSInvoiceDetail.FollUpTextLabel = m_objBillItem.FollowUpMessage;

        //            objBRSInvoiceDetail.InvoiceDate = !string.IsNullOrEmpty(objTransSplit.InvoiceDate)
        //                ? Conversion.GetUIDate(objTransSplit.InvoiceDate, LanguageCode, base.ClientId)
        //                : objTransSplit.InvoiceDate;

        //            objCodes = new Riskmaster.Models.Codes();
        //            objCodes.ShortCode = objFundsTransSplit.Context.LocalCache.GetShortCode(objTransSplit.TransTypeCode).ToUpper(); ;
        //            objCodes.Desc = objFundsTransSplit.Context.LocalCache.GetCodeDesc(objTransSplit.TransTypeCode);
        //            objCodes.CodeTable = "TRANS_TYPES";
        //            objCodes.Id = objTransSplit.TransTypeCode;
        //            objBRSInvoiceDetail.TransTypeCode = objCodes;
        //            objBRSInvoiceDetail.FeeTableStudy = m_objBillItem.FeeTableStudy;
        //            objBRSInvoiceDetail.FeeDataRevision = m_objBillItem.FeeDataRevision;
        //            objBRSInvoiceDetail.FeeTableState = m_objBillItem.FeeTableState;
        //            objBRSInvoiceDetail.StopLossFlag = m_objBillItem.StopLossFlag;
        //            objBRSInvoiceDetail.AmountAllowedInFormat = string.Format("{0:0.00}", objTransSplit.BrsInvoiceDetail.AmountAllowed);

        //            if (objProviderContractOverride != null)
        //            {
        //                objBRSInvoiceDetail.OverrideOption = Conversion.ConvertObjToInt(objProviderContractOverride.OverrideOption, base.ClientId);
        //                objBRSInvoiceDetail.OvrBilledAmount = Math.Round(objProviderContractOverride.m_dBilledAmt, 2, MidpointRounding.AwayFromZero);
        //                objBRSInvoiceDetail.OvrDiscBilledAmount = Math.Round(objProviderContractOverride.m_dBilledAmtWithDisc, 2, MidpointRounding.AwayFromZero);
        //                objBRSInvoiceDetail.OvrContractAmount = Math.Round(objProviderContractOverride.m_dContractAmt, 2, MidpointRounding.AwayFromZero);
        //                objBRSInvoiceDetail.OvrDiscContractAmount = Math.Round(objProviderContractOverride.m_dContractAmtWithDisc, 2, MidpointRounding.AwayFromZero);
        //                objBRSInvoiceDetail.OvrDiscSchedAmount = objProviderContractOverride.MinAmt(objProviderContractOverride.m_dSchedAmtWithDisc, objProviderContractOverride.m_dSched2AmtWithDisc);
        //                objBRSInvoiceDetail.OvrDiscSchedAmount = Math.Round(objBRSInvoiceDetail.OvrDiscSchedAmount, 2, MidpointRounding.AwayFromZero);
        //                objBRSInvoiceDetail.OvrPerDiemAmount = Math.Round(objProviderContractOverride.m_dPerDiemAmt, 2, MidpointRounding.AwayFromZero);
        //                objBRSInvoiceDetail.OvrPerDiemStopLossAmount = Math.Round(objProviderContractOverride.m_dPerDiemAmtWithStopLoss, 2, MidpointRounding.AwayFromZero);
        //                objBRSInvoiceDetail.OverridePerDiemAmount = Math.Round(objProviderContractOverride.m_dPerDiemAmt, 2, MidpointRounding.AwayFromZero);
        //                objBRSInvoiceDetail.OvrSchedAmount = objProviderContractOverride.MinAmt(objProviderContractOverride.m_dSchedAmt, objProviderContractOverride.m_dSched2Amt);
        //                objBRSInvoiceDetail.OvrSchedAmount = Math.Round(objBRSInvoiceDetail.OvrSchedAmount, 2, MidpointRounding.AwayFromZero);
        //                objBRSInvoiceDetail.OvrPerDiemStopLossAmount = Math.Round(objProviderContractOverride.m_dPerDiemAmtWithStopLoss, 2, MidpointRounding.AwayFromZero);
        //                objBRSInvoiceDetail.OverrideAmount = Math.Round(objProviderContractOverride.m_dOverrideAmount, 2, MidpointRounding.AwayFromZero);
        //                objBRSInvoiceDetail.OvrSchedAmount = objProviderContractOverride.MinAmt(objProviderContractOverride.m_dSchedAmt, objProviderContractOverride.m_dSched2Amt);
        //                objBRSInvoiceDetail.OvrSchedAmount = Math.Round(objBRSInvoiceDetail.OvrSchedAmount, 2, MidpointRounding.AwayFromZero);

        //                if (objProviderContractOverride.OverrideOption != Common.BillOverrideType.DO_NOT_OVERRIDE && objProviderContractOverride.OverrideOption != Common.BillOverrideType.APPLY_UNKNOWN)
        //                    objBRSInvoiceDetail.AmountAllowedInFormat = string.Format("{0:0.00}", objProviderContractOverride.m_dOverrideAmount);
        //                if (objProviderContractOverride != null && Conversion.ConvertStrToDouble(objBRSInvoiceDetail.Override1) == objProviderContractOverride.DefaultOverrideOption)
        //                    objBRSInvoiceDetail.Override = objProviderContractOverride.DefaultOverrideOption;

        //                if (objProviderContractOverride.MinAmt(objProviderContractOverride.m_dSchedAmt, objProviderContractOverride.m_dSched2Amt) == objProviderContractOverride.m_dSchedAmt)
        //                {
        //                    objBRSInvoiceDetail.OvrSchedAmountAlt = objProviderContractOverride.m_dSched2Amt;
        //                    objBRSInvoiceDetail.FeeSchedUsed = 1;
        //                }
        //                else
        //                {
        //                    objBRSInvoiceDetail.OvrSchedAmountAlt = objProviderContractOverride.m_dSchedAmt;
        //                    objBRSInvoiceDetail.FeeSchedUsed = 2;
        //                }
        //            }
        //            else if (m_objBillItem.OverrideType != (int)Common.BillOverrideType.APPLY_UNKNOWN && m_objBillItem.OverrideType != (int)Common.BillOverrideType.DO_NOT_OVERRIDE)
        //            {
        //                objBRSInvoiceDetail.OverrideAmount = m_objBillItem.AmountAllowed;
        //            }
        //            else
        //            {
        //                objBRSInvoiceDetail.OverrideOption = m_objBillItem.OverrideType;
        //                objBRSInvoiceDetail.OvrContractAmount = m_objBillItem.ContractAmount;
        //                objBRSInvoiceDetail.OverridePerDiemAmount = m_objBillItem.PerDiemAmount;
        //                objBRSInvoiceDetail.OvrPerDiemStopLossAmount = m_objBillItem.StopLossAmt;
        //                objBRSInvoiceDetail.OvrSchedAmount = m_objBillItem.EntFeeSchdAmt;
        //            }

        //            if (objTransSplit.GlAccountCode <= 0)
        //            {
        //                List<IDictionary<string, object>> objList = new List<IDictionary<string, object>>();
        //                objBRSInvoiceDetail.GlAccountCode = objTransSplit.GlAccountCode;
        //                FillComboWithCodes("GL_ACCOUNTS", ref objList, true);
        //                objBRSInvoiceDetail.GlAccountList = objList;
        //            }
        //            else
        //            {
        //                List<IDictionary<string, object>> objList = new List<IDictionary<string, object>>();
        //                objBRSInvoiceDetail.GlAccountCode = objTransSplit.GlAccountCode;
        //                FillComboWithCodes("GL_ACCOUNTS", ref objList, true, "");
        //                objBRSInvoiceDetail.GlAccountList = objList;
        //            }

        //            if (objTransSplit.BrsInvoiceDetail.InpatientType <= 0)
        //            {
        //                List<IDictionary<string, object>> objList = new List<IDictionary<string, object>>();
        //                objBRSInvoiceDetail.InpatientType = objTransSplit.BrsInvoiceDetail.InpatientType;
        //                FillComboWithCodes("INPATIENT_TYPE", ref objList, true);
        //                objBRSInvoiceDetail.InpatientTypeList = objList;
        //            }
        //            else
        //            {
        //                List<IDictionary<string, object>> objList = new List<IDictionary<string, object>>();
        //                objBRSInvoiceDetail.InpatientType = objTransSplit.BrsInvoiceDetail.InpatientType;
        //                FillComboWithCodes("INPATIENT_TYPE", ref objList, true, "");
        //                objBRSInvoiceDetail.InpatientTypeList = objList;
        //            }

        //            if (objTransSplit.BrsInvoiceDetail.OutpatientType <= 0)
        //            {
        //                List<IDictionary<string, object>> objList = new List<IDictionary<string, object>>();
        //                objBRSInvoiceDetail.OutpatientType = objTransSplit.BrsInvoiceDetail.OutpatientType;
        //                FillComboWithCodes("OUTPATIENT_TYPE", ref objList, true);
        //                objBRSInvoiceDetail.OutpatientTypeList = objList;
        //            }
        //            else
        //            {
        //                List<IDictionary<string, object>> objList = new List<IDictionary<string, object>>();
        //                objBRSInvoiceDetail.OutpatientType = objTransSplit.BrsInvoiceDetail.OutpatientType;
        //                FillComboWithCodes("OUTPATIENT_TYPE", ref objList, true, "");
        //                objBRSInvoiceDetail.OutpatientTypeList = objList;
        //            }

        //            if (m_objBillItem.BillType > 0)
        //            {
        //                objCodes = new Riskmaster.Models.Codes();
        //                objCodes.Id = m_objBillItem.BillType;
        //                objCodes.ShortCode = objFundsTransSplit.Context.LocalCache.GetShortCode(m_objBillItem.BillType).ToUpper();
        //                objCodes.Desc = objFundsTransSplit.Context.LocalCache.GetCodeDesc(m_objBillItem.BillType);
        //                objCodes.CodeTable = "BILLTYPE";
        //                objBRSInvoiceDetail.BillTypeCode = objCodes;
        //            }
        //            else if (objBRSInvoiceDetail.BillTypeCode == null)
        //            {
        //                objCodes = new Riskmaster.Models.Codes();
        //                objCodes.Id = 0;
        //                objCodes.ShortCode = string.Empty;
        //                objCodes.Desc = string.Empty;
        //                objCodes.CodeTable = "BILLTYPE";
        //                objBRSInvoiceDetail.BillTypeCode = objCodes;
        //            }

        //            objCodes = new Riskmaster.Models.Codes();
        //            objCodes.Id = objTransSplit.BrsInvoiceDetail.PlaceOfSerCode;
        //            objCodes.ShortCode = objFundsTransSplit.Context.LocalCache.GetShortCode(objTransSplit.BrsInvoiceDetail.PlaceOfSerCode).ToUpper();
        //            objCodes.Desc = objFundsTransSplit.Context.LocalCache.GetCodeDesc(objTransSplit.BrsInvoiceDetail.PlaceOfSerCode);
        //            objCodes.CodeTable = "PLACE_OF_SERVICE";
        //            objBRSInvoiceDetail.PlaceOfSerCode = objCodes;

        //            objCodes = new Riskmaster.Models.Codes();
        //            objCodes.Id = objTransSplit.BrsInvoiceDetail.TypeOfSerCode;
        //            objCodes.ShortCode = objFundsTransSplit.Context.LocalCache.GetShortCode(objTransSplit.BrsInvoiceDetail.TypeOfSerCode).ToUpper();
        //            objCodes.Desc = objFundsTransSplit.Context.LocalCache.GetCodeDesc(objTransSplit.BrsInvoiceDetail.TypeOfSerCode);
        //            objCodes.CodeTable = "TYPE_OF_SERVICE";
        //            objBRSInvoiceDetail.TypeOfSerCode = objCodes;

        //            objBRSInvoiceDetail.ZipCode = objTransSplit.BrsInvoiceDetail.ZipCode;

        //            objCodes = new Riskmaster.Models.Codes();
        //            objCodes.ShortCode = objFundsTransSplit.Context.LocalCache.GetShortCode(objTransSplit.TransTypeCode).ToUpper(); ;
        //            objCodes.Desc = objFundsTransSplit.Context.LocalCache.GetCodeDesc(objTransSplit.TransTypeCode);
        //            objCodes.CodeTable = "TRANS_TYPES";
        //            objCodes.Id = objTransSplit.TransTypeCode;
        //            objBRSInvoiceDetail.TransTypeCode = objCodes;

        //            objBRSInvoiceDetail.BillType = objTransSplit.BrsInvoiceDetail.BillType;
        //            objBRSInvoiceDetail.FlLicense = objTransSplit.BrsInvoiceDetail.FlLicense;
        //            objBRSInvoiceDetail.RevenueCode = objTransSplit.BrsInvoiceDetail.RevenueCode;
        //            objBRSInvoiceDetail.DenyLineItem = objTransSplit.BrsInvoiceDetail.DenyLineItem;
        //            objBRSInvoiceDetail.County = objTransSplit.BrsInvoiceDetail.County;

        //            objBRSInvoiceDetail.ScheduledType = objTransSplit.BrsInvoiceDetail.ScheduledType;
        //            objCodes = new Riskmaster.Models.Codes();
        //            objCodes.ShortCode = objFundsTransSplit.Context.LocalCache.GetShortCode(objBRSInvoiceDetail.ScheduledType).ToUpper(); ;
        //            objCodes.Desc = objFundsTransSplit.Context.LocalCache.GetCodeDesc(objBRSInvoiceDetail.ScheduledType);
        //            objCodes.CodeTable = "SCHEDULED_TYPE";
        //            objCodes.Id = objBRSInvoiceDetail.ScheduledType;
        //            objBRSInvoiceDetail.ScheduledTypeCode = objCodes;

        //            objBRSInvoiceDetail.PhyPharmNdc = objTransSplit.BrsInvoiceDetail.PhyPharmNdc;
        //            objBRSInvoiceDetail.PhyPharmNdcDes = objTransSplit.BrsInvoiceDetail.PhyPharmNdcDes;
        //            objBRSInvoiceDetail.PhyPharmNdcSec = objTransSplit.BrsInvoiceDetail.PhyPharmNdcSec;
        //            objBRSInvoiceDetail.PhyPharmNdcSecDes = objTransSplit.BrsInvoiceDetail.PhyPharmNdcSecDes;
        //            objBRSInvoiceDetail.PhyEid = objTransSplit.BrsInvoiceDetail.PhyEid;

        //            objCodes = new Riskmaster.Models.Codes();
        //            objCodes.Desc = objFundsTransSplit.Context.LocalCache.GetEntityLastFirstName(objTransSplit.BrsInvoiceDetail.PhyEid);
        //            objCodes.CodeTable = "PHYSICIAN";
        //            objCodes.Id = objTransSplit.BrsInvoiceDetail.PhyEid;
        //            objBRSInvoiceDetail.PhysicianLookUp = objCodes;

        //            if (objTransSplit.BrsInvoiceDetail.ModifierList.Count > 0)
        //            {
        //                objCodesList = new List<Riskmaster.Models.Codes>();
        //                foreach (DictionaryEntry objCodeList in objTransSplit.BrsInvoiceDetail.ModifierList)
        //                {
        //                    objCodes = new Riskmaster.Models.Codes();
        //                    objCodes.Id = Convert.ToInt32(objCodeList.Value);
        //                    objCodes.ShortCode = objFundsTransSplit.Context.LocalCache.GetShortCode(Convert.ToInt32(objCodeList.Value)).ToUpper();
        //                    objCodes.Desc = objFundsTransSplit.Context.LocalCache.GetCodeDesc(Convert.ToInt32(objCodeList.Value));
        //                    objCodesList.Add(objCodes);
        //                }
        //                objBRSInvoiceDetail.ModifierList = objCodesList;
        //            }
        //            if (objTransSplit.BrsInvoiceDetail.DiagnosisList.Count > 0)
        //            {
        //                objCodesList = new List<Riskmaster.Models.Codes>();
        //                foreach (DictionaryEntry objCodeList in objTransSplit.BrsInvoiceDetail.DiagnosisList)
        //                {
        //                    objCodes = new Riskmaster.Models.Codes();
        //                    objCodes.Id = Convert.ToInt32(objCodeList.Value);
        //                    objCodes.ShortCode = objFundsTransSplit.Context.LocalCache.GetShortCode(Convert.ToInt32(objCodeList.Value)).ToUpper();
        //                    objCodes.Desc = objFundsTransSplit.Context.LocalCache.GetCodeDesc(Convert.ToInt32(objCodeList.Value));
        //                    objCodesList.Add(objCodes);
        //                }
        //                objBRSInvoiceDetail.DiagnosisList = objCodesList;
        //            }
        //            if (objTransSplit.BrsInvoiceDetail.DiagnosisListicd10.Count > 0)
        //            {
        //                objCodesList = new List<Riskmaster.Models.Codes>();
        //                foreach (System.Collections.DictionaryEntry objCodeList in objTransSplit.BrsInvoiceDetail.DiagnosisListicd10)
        //                {
        //                    objCodes = new Riskmaster.Models.Codes();
        //                    objCodes.Id = Convert.ToInt32(objCodeList.Value);
        //                    objCodes.ShortCode = objFundsTransSplit.Context.LocalCache.GetShortCode(Convert.ToInt32(objCodeList.Value)).ToUpper();
        //                    objCodes.Desc = objFundsTransSplit.Context.LocalCache.GetCodeDesc(Convert.ToInt32(objCodeList.Value));
        //                    objCodesList.Add(objCodes);
        //                }
        //                objBRSInvoiceDetail.DiagnosisListicd10 = objCodesList;
        //            }
        //            if (objTransSplit.BrsInvoiceDetail.EOBList.Count > 0)
        //            {
        //                objCodesList = new List<Riskmaster.Models.Codes>();
        //                foreach (System.Collections.DictionaryEntry objCodeList in objTransSplit.BrsInvoiceDetail.EOBList)
        //                {
        //                    objCodes = new Riskmaster.Models.Codes();
        //                    objCodes.Id = Convert.ToInt32(objCodeList.Value);
        //                    objCodes.ShortCode = objFundsTransSplit.Context.LocalCache.GetShortCode(Convert.ToInt32(objCodeList.Value)).ToUpper();
        //                    objCodes.Desc = objFundsTransSplit.Context.LocalCache.GetCodeDesc(Convert.ToInt32(objCodeList.Value));
        //                    objCodesList.Add(objCodes);
        //                }
        //                objBRSInvoiceDetail.EOBList = objCodesList;
        //            }
        //            objBRSInvoiceDetail.DiagRefNo = objTransSplit.BrsInvoiceDetail.DiagRefNo;
        //            objBRSInvoiceDetail.Percentile = objTransSplit.BrsInvoiceDetail.Percentile;
        //            objBRSInvoiceDetail.UnitsBilledNum = objTransSplit.BrsInvoiceDetail.UnitsBilledNum != 1 && m_objBillItem.UnitsBilled > 0
        //                ? objTransSplit.BrsInvoiceDetail.UnitsBilledNum
        //                : 1;

        //            if (objTransSplit.BrsInvoiceDetail.UnitsBilledType != 1 && objTransSplit.BrsInvoiceDetail.UnitsBilledType > 0)
        //                objBRSInvoiceDetail.UnitsBilledType = objTransSplit.BrsInvoiceDetail.UnitsBilledType;
        //            else
        //                objBRSInvoiceDetail.UnitsBilledType = 1;
        //            objBRSInvoiceDetail.InvoicedBy = objTransSplit.InvoicedBy;
        //            objBRSInvoiceDetail.InvoiceNumber = objTransSplit.InvoiceNumber;
        //            objBRSInvoiceDetail.InvoiceDate = !string.IsNullOrEmpty(objTransSplit.InvoiceDate)
        //                ? Conversion.GetUIDate(objTransSplit.InvoiceDate, LanguageCode, base.ClientId)
        //                : objTransSplit.InvoiceDate;
        //            objBRSInvoiceDetail.IsFirstFinal = objTransSplit.IsFirstFinal;
        //            objBRSInvoiceDetail.PrescripNo = objTransSplit.BrsInvoiceDetail.PrescripNo;
        //            objBRSInvoiceDetail.DrugName = objTransSplit.BrsInvoiceDetail.DrugName;
        //            objBRSInvoiceDetail.PrescripDate = Conversion.GetUIDate(objTransSplit.BrsInvoiceDetail.PrescripDate, LanguageCode, base.ClientId); ;

        //            objBRSInvoiceDetail.Certification = objTransSplit.BrsInvoiceDetail.Certification;
        //            objCodes = new Riskmaster.Models.Codes();
        //            objCodes.ShortCode = objFundsTransSplit.Context.LocalCache.GetShortCode(objBRSInvoiceDetail.Certification).ToUpper(); ;
        //            objCodes.Desc = objFundsTransSplit.Context.LocalCache.GetCodeDesc(objBRSInvoiceDetail.Certification);
        //            objCodes.CodeTable = "FL_CERTIFICATION";
        //            objCodes.Id = objBRSInvoiceDetail.Certification;
        //            objBRSInvoiceDetail.CertificationCode = objCodes;

        //            objBRSInvoiceDetail.MedsQuantity = objTransSplit.BrsInvoiceDetail.MedsQuantity;
        //            objBRSInvoiceDetail.DaysSupplied = objTransSplit.BrsInvoiceDetail.DaysSupplied;
        //            objBRSInvoiceDetail.MedSupplyFlag = objTransSplit.BrsInvoiceDetail.MedSupplyFlag;
        //            objBRSInvoiceDetail.RxUsualCharge = objTransSplit.BrsInvoiceDetail.RxUsualCharge;

        //            objBRSInvoiceDetail.RxInd = objTransSplit.BrsInvoiceDetail.RxInd;
        //            objCodes = new Riskmaster.Models.Codes();
        //            objCodes.ShortCode = objFundsTransSplit.Context.LocalCache.GetShortCode(objBRSInvoiceDetail.RxInd).ToUpper(); ;
        //            objCodes.Desc = objFundsTransSplit.Context.LocalCache.GetCodeDesc(objBRSInvoiceDetail.RxInd);
        //            objCodes.CodeTable = "FL_RX_IND";
        //            objCodes.Id = objBRSInvoiceDetail.RxInd;
        //            objBRSInvoiceDetail.RxIndCode = objCodes;

        //            objBRSInvoiceDetail.PurchasedInd = objTransSplit.BrsInvoiceDetail.PurchasedInd;
        //            objCodes = new Riskmaster.Models.Codes();
        //            objCodes.ShortCode = objFundsTransSplit.Context.LocalCache.GetShortCode(objBRSInvoiceDetail.PurchasedInd).ToUpper(); ;
        //            objCodes.Desc = objFundsTransSplit.Context.LocalCache.GetCodeDesc(objBRSInvoiceDetail.PurchasedInd);
        //            objCodes.CodeTable = "FL_PURCHASED_IND";
        //            objCodes.Id = objBRSInvoiceDetail.PurchasedInd;
        //            objBRSInvoiceDetail.PurchasedIndCode = objCodes;

        //            objBRSInvoiceDetail.Dispensed = objTransSplit.BrsInvoiceDetail.Dispensed;
        //            objCodes = new Riskmaster.Models.Codes();
        //            objCodes.ShortCode = objFundsTransSplit.Context.LocalCache.GetShortCode(objBRSInvoiceDetail.Dispensed).ToUpper(); ;
        //            objCodes.Desc = objFundsTransSplit.Context.LocalCache.GetCodeDesc(objBRSInvoiceDetail.Dispensed);
        //            objCodes.CodeTable = "FL_DISPENSED";
        //            objCodes.Id = objBRSInvoiceDetail.Dispensed;
        //            objBRSInvoiceDetail.DispensedCode = objCodes;

        //            objBRSInvoiceDetail.HcpcsCode = objTransSplit.BrsInvoiceDetail.HcpcsCode;
        //            objBRSInvoiceDetail.ToothNumber = objTransSplit.BrsInvoiceDetail.ToothNumber;
        //            objBRSInvoiceDetail.SurfaceText = objTransSplit.BrsInvoiceDetail.SurfaceText;
        //            objBRSInvoiceDetail.AmountBilled = Convert.ToDouble(objTransSplit.BrsInvoiceDetail.AmountBilled);
        //            objBRSInvoiceDetail.AmountSaved = Convert.ToDouble(objTransSplit.BrsInvoiceDetail.AmountSaved);
        //            objBRSInvoiceDetail.AmountReduced = Convert.ToDouble(objTransSplit.BrsInvoiceDetail.AmountReduced);
        //            objBRSInvoiceDetail.AmountToPay = Convert.ToDouble(objTransSplit.BrsInvoiceDetail.AmountToPay);
        //            objBRSInvoiceDetail.Amount = string.Format("{0:0.00}", objTransSplit.BrsInvoiceDetail.AmountToPay);
        //            objBRSInvoiceDetail.ScheduledAmount = Convert.ToDouble(objTransSplit.BrsInvoiceDetail.ScheduledAmount);
        //            objBRSInvoiceDetail.AmountAllowed = Convert.ToDouble(objTransSplit.BrsInvoiceDetail.AmountAllowed);
        //            objBRSInvoiceDetail.AmountReducedPercent = objTransSplit.BrsInvoiceDetail.Percentile;

        //            if (m_objBillItem.EntFeeSchdId2 > 0 && objTransSplit.BrsInvoiceDetail.TableCode <= 0 && iFeeSchedule <= 0)
        //            {
        //                iFeeSchedule = m_objBillItem.EntFeeSchdId2;
        //                objTransSplit.BrsInvoiceDetail.TableCode = iFeeSchedule;
        //                iCalcType = Convert.ToInt16(m_objCommon.GetSingleString("CALC_TYPE", "FEE_TABLES", "TABLE_ID = " + m_objBillItem.EntFeeSchdId2));
        //            }
        //            if (iCalcType == Common.BASIC &&
        //                objTransSplit.BrsInvoiceDetail.TableCode == iFeeSchedule &&
        //                objTransSplit.BrsInvoiceDetail.BillingCodeText == "6")
        //            {
        //                sTemp = objTransSplit.BrsInvoiceDetail.BillingCodeText.Trim();
        //                objCacheSettings = new Riskmaster.Settings.CCacheFunctions(m_objCommon.g_sConnectionString, base.ClientId);
        //                iTemp = objCacheSettings.GetCodeIDWithShort(sTemp, "SPECIALTY_CODES");
        //                objCacheSettings.GetCodeInfo(iTemp, ref sTemp, ref sTemp2);
        //                objBRSInvoiceDetail.SpecialtyDesc = sTemp2;
        //            }
        //            else
        //                objBRSInvoiceDetail.SpecialtyDesc = string.Empty;

        //            if (m_objBillItem.CPT.Trim().Length > 0)
        //            {
        //                switch (iCalcType)
        //                {
        //                    case Common.FREEPHARM:
        //                    case Common.FREEHOSP:
        //                    case Common.FREEGENERIC:
        //                    case Common.FLHOSP:
        //                        objBRSInvoiceDetail.BillingCodeCid = m_objBillItem.CPT;
        //                        break;
        //                    default:
        //                        iTemp = m_objBillItem.objSplit.BrsInvoiceDetail.BillingCodeText.IndexOf(" - ");
        //                        objCodes = new Riskmaster.Models.Codes();
        //                        if (iTemp >= 0)
        //                        {
        //                            objCodes.ShortCode = m_objBillItem.objSplit.BrsInvoiceDetail.BillingCodeText.Substring(0, iTemp).Trim();
        //                            objCodes.Id = Conversion.ConvertStrToInteger(Regex.Replace(objCodes.ShortCode, @"^[A-Za-z]+", ""));
        //                            objCodes.Desc = m_objBillItem.objSplit.BrsInvoiceDetail.BillingCodeText.Substring(iTemp + 3).Trim();
        //                        }
        //                        objCodes.CodeTable = string.Empty;
        //                        objBRSInvoiceDetail.BillingCode = objCodes;
        //                        break;
        //                }
        //            }
        //            //cannot fill if user changed fee schedule, cpt no longer applies
        //            if (objTransSplit.BrsInvoiceDetail.TableCode == iFeeSchedule && iFeeSchedule != 0)
        //            {
        //                string sBillingCodeIdDesc = objTransSplit.BrsInvoiceDetail.BillingCodeText;
        //                string sBillingCodeId = string.Empty;
        //                string sBillingCodeDesc = string.Empty;
        //                switch (iCalcType)
        //                {
        //                    case Common.FREEPHARM:
        //                    case Common.FREEHOSP:
        //                    case Common.FREEGENERIC:
        //                    case Common.FLHOSP:
        //                        iTemp = sBillingCodeIdDesc.IndexOf(" - ");
        //                        if (iTemp >= 0)
        //                        {
        //                            sBillingCodeId = sBillingCodeIdDesc.Substring(0, iTemp).Trim();
        //                            sBillingCodeDesc = sBillingCodeIdDesc.Substring(iTemp + 3).Trim();
        //                        }
        //                        else
        //                        {
        //                            sBillingCodeId = sBillingCodeIdDesc.Trim();
        //                        }
        //                        objBRSInvoiceDetail.BillingCodeCid = sBillingCodeId;

        //                        objCodes = new Riskmaster.Models.Codes();
        //                        objCodes.Desc = sBillingCodeDesc;
        //                        objCodes.CodeTable = string.Empty;
        //                        objCodes.ShortCode = sBillingCodeId.Trim();
        //                        objCodes.Id = Conversion.ConvertStrToInteger(Regex.Replace(sBillingCodeId.Trim(), @"^[A-Za-z]+", ""));
        //                        objBRSInvoiceDetail.BillingCode = objCodes;
        //                        break;
        //                    default:
        //                        if (sBillingCodeIdDesc.IndexOf(" - ") > -1)
        //                        {
        //                            sBillingCodeId = sBillingCodeIdDesc.Substring(0, sBillingCodeIdDesc.IndexOf(" - "));
        //                            sBillingCodeDesc = sBillingCodeIdDesc.Substring(sBillingCodeIdDesc.IndexOf(" - ") + 3);
        //                        }
        //                        else
        //                        {
        //                            sBillingCodeId = sBillingCodeIdDesc.Trim().Length >= 5 ? sBillingCodeIdDesc.Substring(0, 5) : sBillingCodeIdDesc.Trim();
        //                        }
        //                        if (!string.IsNullOrEmpty(sBillingCodeId) && objTransSplit.SplitRowId <= 0)
        //                        {
        //                            sBillingCodeDesc = objFeeSchedule.GetBillingCodeDesc(sBillingCodeId);
        //                        }
        //                        sBillingCodeIdDesc = sBillingCodeId + " - " + sBillingCodeDesc;    //display [cpt] - [desc]
        //                        if (sBillingCodeId == "00000")
        //                            sBillingCodeIdDesc = string.Empty;
        //                        if (string.IsNullOrEmpty(sBillingCodeId.Trim()) && string.IsNullOrEmpty(sBillingCodeIdDesc))
        //                        {
        //                            break;
        //                        }

        //                        objCodes = new Riskmaster.Models.Codes();
        //                        if (sBillingCodeIdDesc.Trim() == "-")
        //                            sBillingCodeIdDesc = string.Empty;
        //                        objCodes.Desc = sBillingCodeIdDesc;
        //                        objCodes.CodeTable = string.Empty;
        //                        objCodes.ShortCode = sBillingCodeId.Trim();
        //                        objCodes.Id = Conversion.ConvertStrToInteger(Regex.Replace(sBillingCodeId.Trim(), @"^[A-Za-z]+", ""));
        //                        objBRSInvoiceDetail.BillingCode = objCodes;
        //                        break;
        //                }
        //            }
        //            objBRSInvoiceDetail.SpecialtyCodeList = p_objBillItem.SpecialtyCodeList;
        //        }

        //        FilterBRSDom(((Common.eSteps)objBRSInvoiceDetail.Step), ref objBRSInvoiceDetail);
        //    }
        //    catch (Exception p_objException)
        //    {
        //        Errors.Add(p_objException, Globalization.GetString("Manager.FillBRSDOM.GenericError", base.ClientId), BusinessAdaptorErrorType.Error);
        //    }
        //    finally
        //    {
        //        if (objTransSplit != null)
        //            objTransSplit.Dispose();
        //        objCacheSettings = null;
        //        objFeeSchedule = null;
        //        objProviderContractOverride = null;
        //        objTransSplit = null;
        //        if (m_objCommon.Errors != null && m_objCommon.Errors.Count > 0)
        //        {
        //            foreach (Riskmaster.BusinessAdaptor.Common.BusinessAdaptorError objError in m_objCommon.Errors)
        //            {
        //                if ((BusinessAdaptorErrorType)objError.ErrorType == BusinessAdaptorErrorType.Message)
        //                    Errors.Add("WarningScriptError", objError.ErrorDescription, BusinessAdaptorErrorType.Warning);
        //                else
        //                    Errors.Add("WarningScriptError", objError.ErrorDescription, (BusinessAdaptorErrorType)objError.ErrorType);
        //            }
        //        }

        //        m_objCommon.Errors.Clear();
        //    }
        //}

        /// <summary>
        /// Gets the resource type code identifier.
        /// </summary>
        /// <param name="iRcRowId">The i rc row identifier.</param>
        /// <returns></returns>
        //public int GetResTypeCodeId(int iRcRowId)
        //{
        //    int iDestReserveTypeCode = 0;
        //    string sSQL = "SELECT RESERVE_TYPE_CODE FROM RESERVE_CURRENT WHERE RC_ROW_ID =" + iRcRowId;
        //    using (DbReader objReader = DbFactory.GetDbReader(m_objCommon.g_sConnectionString, sSQL))
        //    {
        //        if (objReader.Read())
        //        {
        //            iDestReserveTypeCode = objReader.GetInt("RESERVE_TYPE_CODE");
        //        }
        //    }

        //    return iDestReserveTypeCode;
        //}

        /// <summary>
        /// Gets the resource sub type information.
        /// </summary>
        /// <param name="iRcRowId">The i rc row identifier.</param>
        /// <returns></returns>
        /// <exception cref="RMAppException"></exception>
        //public int GetResSubTypeInfo(int iRcRowId)
        //{
        //    int iResvSubTypeCode = 0;
        //    string sSQL = string.Empty;
        //    DbReader objReader = null;
        //    try
        //    {
        //        sSQL = "SELECT RESERVE_CATEGORY FROM RESERVE_CURRENT WHERE RC_ROW_ID =" + iRcRowId;
        //        objReader = DbFactory.GetDbReader(m_objCommon.g_sConnectionString, sSQL);
        //        if (objReader != null)
        //        {
        //            while (objReader.Read())
        //            {
        //                iResvSubTypeCode = objReader.GetInt("RESERVE_CATEGORY");
        //            }
        //        }
        //    }

        //    catch (Exception p_objEx)
        //    {
        //        Errors.Add(p_objEx, Globalization.GetString("FundManager.CheckUtility.Error", base.ClientId), BusinessAdaptorErrorType.Error);
        //    }

        //    return iResvSubTypeCode;
        //}

        /// <summary>
        /// Gets the out patient county.
        /// </summary>
        /// <param name="objList">The object list.</param>
        /// <param name="sCountyName">Name of the s county.</param>
        /// <exception cref="RMAppException"></exception>
        //public void GetOutPatientCounty(ref List<IDictionary<string, object>> objList, string sCountyName)
        //{
        //    string sSQL = string.Empty;
        //    DataSet objDataSet = null;
        //    Dictionary<string, object> DictParams = new Dictionary<string, object>();

        //    try
        //    {
        //        sSQL = " SELECT COUNTY FROM OUTPATIENT_COUNTY ";
        //        if (!string.IsNullOrEmpty(sCountyName))
        //        {
        //            DictParams.Add("sCountyName", sCountyName);
        //            sSQL = sSQL + "WHERE COUNTY=~sCountyName~";
        //        }
        //        objDataSet = DbFactory.ExecuteDataSet(m_objCommon.g_sConnectionString, sSQL, DictParams, base.ClientId);
        //        if (objDataSet.Tables[0] != null && objDataSet.Tables[0].Rows.Count > 0)
        //        {
        //            foreach (DataRow objRow in objDataSet.Tables[0].Rows)
        //            {
        //                dynamic objCounty = new ExpandoObject() as IDictionary<string, object>;
        //                objCounty.name = objRow["COUNTY"].ToString();
        //                objCounty.value = objRow["COUNTY"].ToString();
        //                objList.Add(objCounty);
        //            }
        //        }
        //    }
        //    catch (Exception p_objException)
        //    {
        //        Errors.Add(p_objException, Globalization.GetString("Manager.GetOutPatientCounty.GenericError", base.ClientId), BusinessAdaptorErrorType.Error);
        //    }
        //    finally
        //    {
        //        sSQL = null;
        //        if (objDataSet != null)
        //            objDataSet.Dispose();
        //    }
        //}

        /// <summary>
        /// Finds the contract.
        /// </summary>
        /// <param name="p_iEntityID">The p i entity identifier.</param>
        /// <param name="p_sFromDate">The p s from date.</param>
        /// <returns></returns>
        /// <exception cref="RMAppException"></exception>
        //public bool FindContract(int p_iEntityID, string p_sFromDate)
        //{
        //    bool bReturnValue = false;
        //    int iProviderContRowId = 0;
        //    StringBuilder sbSQL = null;
        //    DataSet objDataSet = null;

        //    try
        //    {
        //        if (p_iEntityID != 0)
        //        {
        //            sbSQL = new StringBuilder();

        //            sbSQL.Append(" SELECT PRVD_CONT_ROW_ID FROM PROVIDER_CONTRACTS ");
        //            sbSQL.Append(" WHERE PROVIDER_EID = ").Append(p_iEntityID);
        //            sbSQL.Append(" AND '").Append(p_sFromDate).Append("' > START_DATE");
        //            sbSQL.Append(" AND (END_DATE IS NULL OR END_DATE  = '')");

        //            objDataSet = DbFactory.GetDataSet(m_objCommon.g_sConnectionString, sbSQL.ToString(), base.ClientId);
        //            if (objDataSet.Tables[0].Rows.Count == 0)
        //            {
        //                sbSQL.Remove(0, sbSQL.Length);
        //                sbSQL.Append(" SELECT PRVD_CONT_ROW_ID FROM PROVIDER_CONTRACTS ");
        //                sbSQL.Append(" WHERE PROVIDER_EID = ").Append(p_iEntityID);
        //                sbSQL.Append(" AND '").Append(p_sFromDate);
        //                sbSQL.Append(" ' BETWEEN START_DATE AND END_DATE");

        //                objDataSet = DbFactory.GetDataSet(m_objCommon.g_sConnectionString, sbSQL.ToString(), base.ClientId);
        //            }

        //            if (objDataSet.Tables[0] != null && objDataSet.Tables[0].Rows.Count > 0)
        //            {
        //                iProviderContRowId = Conversion.ConvertStrToInteger(objDataSet.Tables[0].Rows[0]["PRVD_CONT_ROW_ID"].ToString());
        //                if (iProviderContRowId != 0)
        //                {
        //                    bReturnValue = true;
        //                    m_objProviderContracts = (Riskmaster.DataModel.ProviderContracts)m_objCommon.g_objDataModelFactory.GetDataModelObject("ProviderContracts", false);
        //                    m_objProviderContracts.MoveTo(iProviderContRowId);
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception p_objException)
        //    {
        //        Errors.Add(p_objException, p_objException.Message, BusinessAdaptorErrorType.Error);
        //    }
        //    finally
        //    {
        //        if (objDataSet != null)
        //        {
        //            objDataSet.Dispose();
        //            objDataSet = null;
        //        }
        //        sbSQL = null;
        //    }
        //    return bReturnValue;
        //}

        /// <summary>
        /// Fills the combo with codes.
        /// </summary>
        /// <param name="p_sCodeTable">The p s code table.</param>
        /// <param name="objList">The object list.</param>
        /// <param name="p_bBlank">if set to <c>true</c> [p b blank].</param>
        /// <returns></returns>
        //public int FillComboWithCodes(string p_sCodeTable, ref List<IDictionary<string, object>> objList, bool p_bBlank)
        //{
        //    return FillComboWithCodes(p_sCodeTable, ref objList, p_bBlank, "");
        //}

        /// <summary>
        /// Fills the combo with codes.
        /// </summary>
        /// <param name="p_sCodeTable">The p s code table.</param>
        /// <param name="objList">The object list.</param>
        /// <param name="p_bBlank">if set to <c>true</c> [p b blank].</param>
        /// <param name="p_sSQLOverride">The p s SQL override.</param>
        /// <returns></returns>
        /// <exception cref="RMAppException"></exception>
        //public int FillComboWithCodes(string p_sCodeTable, ref List<IDictionary<string, object>> objList, bool p_bBlank, string p_sSQLOverride)
        //{
        //    int iReturnValue = 0;
        //    int iCnt = 0;

        //    StringBuilder sbSQL = null;
        //    DataSet objDataSet = null;

        //    try
        //    {
        //        sbSQL = new StringBuilder();

        //        if (p_sSQLOverride != "")
        //            sbSQL.Append(p_sSQLOverride);
        //        else
        //        {
        //            switch (p_sCodeTable.ToUpper())
        //            {
        //                case "STATES":
        //                    sbSQL.Append(" SELECT STATES.STATE_ROW_ID  ID,");

        //                    if (DbFactory.IsOracleDatabase(m_objCommon.g_sConnectionString))
        //                        sbSQL.Append(" STATES.STATE_ID || ' - ' || STATES.STATE_NAME  DESCRIPTION");
        //                    else
        //                        sbSQL.Append(" STATES.STATE_ID + ' - ' + STATES.STATE_NAME  DESCRIPTION");

        //                    sbSQL.Append(" FROM STATES WHERE STATE_ROW_ID > 0 ORDER BY STATES.STATE_ID ");
        //                    break;
        //                default:
        //                    sbSQL.Append(" SELECT CODES.CODE_ID   ID,");

        //                    if (DbFactory.IsOracleDatabase(m_objCommon.g_sConnectionString))
        //                        sbSQL.Append(" CODES.SHORT_CODE  || ' - ' ||  CODES_TEXT.CODE_DESC  DESCRIPTION");
        //                    else
        //                        sbSQL.Append(" CODES.SHORT_CODE + ' - ' + CODES_TEXT.CODE_DESC  DESCRIPTION");

        //                    sbSQL.Append(" FROM CODES, CODES_TEXT, GLOSSARY ");
        //                    sbSQL.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID ");
        //                    sbSQL.Append(" AND CODES.TABLE_ID = GLOSSARY.TABLE_ID ");
        //                    sbSQL.Append(" AND GLOSSARY.SYSTEM_TABLE_NAME = '").Append(p_sCodeTable).Append("'");
        //                    sbSQL.Append(" AND (CODES.DELETED_FLAG = 0 OR CODES.DELETED_FLAG IS NULL )");
        //                    sbSQL.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033");
        //                    break;
        //            }
        //            sbSQL = CommonFunctions.PrepareMultilingualQuery(sbSQL.ToString(), p_sCodeTable.ToUpper(), m_fda.userLogin.objUser.NlsCode);
        //        }

        //        objDataSet = DbFactory.GetDataSet(m_objCommon.g_sConnectionString, sbSQL.ToString(), base.ClientId);
        //        if (objDataSet.Tables[0] != null && objDataSet.Tables[0].Rows.Count > 0)
        //        {
        //            foreach (DataRow objRow in objDataSet.Tables[0].Rows)
        //            {
        //                dynamic objDynamic = new ExpandoObject() as IDictionary<string, object>;
        //                objDynamic.name = objRow["DESCRIPTION"].ToString();
        //                objDynamic.value = Conversion.ConvertStrToInteger(objRow["ID"].ToString());
        //                objList.Add(objDynamic);
        //                iCnt++;
        //            }

        //            iReturnValue = iCnt;
        //        }
        //    }
        //    catch (Exception p_objException)
        //    {
        //        Errors.Add(p_objException, Globalization.GetString("Manager.FillComboWithCodes.GenericError", base.ClientId), BusinessAdaptorErrorType.Error);
        //    }
        //    finally
        //    {
        //        sbSQL = null;
        //        if (objDataSet != null)
        //            objDataSet.Dispose();
        //    }

        //    return iReturnValue;
        //}

        /// <summary>
        /// Gets the fee schedules.
        /// </summary>
        /// <param name="objBrsInvoiceDetail">The object BRS invoice detail.</param>
        /// <param name="p_iEntityId">The p i entity identifier.</param>
        /// <param name="p_sFromDate">The p s from date.</param>
        /// <param name="p_sToDate">The p s to date.</param>
        /// <param name="p_iTransId">The p i trans identifier.</param>
        /// <param name="p_iTransSplitRowId">The p i trans split row identifier.</param>
        /// <exception cref="RMAppException"></exception>
        //public void GetFeeSchedules(ref BrsInvoiceDetail objBrsInvoiceDetail, int p_iEntityId, string p_sFromDate,
        //    string p_sToDate, int p_iTransId, int p_iTransSplitRowId)
        //{
        //    string sSQL = string.Empty;
        //    string sSubTitle = string.Empty;
        //    string sTemp = string.Empty;
        //    bool bContractExists = false;
        //    bool bFound = false;
        //    int iPreservedFeeScheduleId = 0;
        //    int iFeeSchedule = 0;
        //    int iFeeSchedule2 = 0;
        //    int iCnt = 0;
        //    DataSet objDataSet = null;
        //    StringBuilder sbSQL = null;
        //    List<IDictionary<string, object>> objList = null;

        //    try
        //    {
        //        //If there is no from/to date, we can assume the initial adding item step
        //        if (string.IsNullOrEmpty(p_sFromDate) && string.IsNullOrEmpty(p_sToDate))
        //        {
        //            if (objBrsInvoiceDetail.FeeSchedList == null)
        //                objBrsInvoiceDetail.FeeSchedList = new List<IDictionary<string, object>>();
        //            return;
        //        }

        //        iPreservedFeeScheduleId = objBrsInvoiceDetail.FeeSched;
        //        sSubTitle = "Step 2.  Choose 'Next' to continue.";
        //        bContractExists = FindContract(p_iEntityId, p_sFromDate);
        //        if (bContractExists)
        //        {
        //            if (m_objProviderContracts != null)
        //            {
        //                iFeeSchedule = m_objProviderContracts.FeeTableId;
        //                iFeeSchedule2 = m_objProviderContracts.FeeTableId2nd;
        //            }
        //        }
        //        else
        //        {
        //            if (p_iTransId != 0 && p_iTransSplitRowId > 0)
        //            {
        //                m_objFunds.MoveTo(p_iTransId);
        //                Riskmaster.DataModel.FundsTransSplit objSplit = m_objFunds.TransSplitList[p_iTransSplitRowId];
        //                if (objSplit != null)
        //                    iFeeSchedule = objSplit.BrsInvoiceDetail.TableCode;
        //            }
        //            else
        //            {
        //                iFeeSchedule = iPreservedFeeScheduleId;
        //            }
        //        }

        //        sbSQL = new StringBuilder();

        //        // create the combo box if no contract OR if contract and lFeeSchedule is a state (<= -100)
        //        // OR if fee schedule = 0
        //        // abisht BRS Issue.Changed the condition to make it work with the RMWorld contracts as well.
        //        if (!bContractExists || (bContractExists && iFeeSchedule <= -100)
        //            || (bContractExists && iFeeSchedule == 0))
        //        {
        //            sbSQL.Append(" SELECT TABLE_ID  ID,USER_TABLE_NAME  DESCRIPTION FROM FEE_TABLES ");
        //            sbSQL.Append("WHERE (('").Append(p_sFromDate).Append("' >= START_DATE AND '");
        //            sbSQL.Append(p_sFromDate).Append("' <= END_DATE) OR ");
        //            if (p_sToDate != "")
        //            {
        //                sbSQL.Append(" ('").Append(p_sFromDate).Append("' >= START_DATE AND '");
        //                sbSQL.Append(p_sToDate).Append("' <= END_DATE) OR ");
        //            }
        //            sbSQL.Append(" ('").Append(p_sFromDate).Append("' >= START_DATE ");

        //            if (p_sToDate != "")
        //            {
        //                sbSQL.Append(" AND '").Append(p_sToDate).Append("' <= END_DATE OR ");
        //                sbSQL.Append(" ('").Append(p_sFromDate).Append("' >= START_DATE) ");
        //            }
        //            sbSQL.Append(" AND END_DATE = '00000000')) ");

        //            if (bContractExists && iFeeSchedule <= -100)
        //                sbSQL.Append(" AND STATE = ").Append(-1 * (iFeeSchedule + 100));

        //            sbSQL.Append(" ORDER BY PRIORITY, DESCRIPTION");
        //            sSQL = sbSQL.ToString();

        //            sSubTitle = "Step 2.  Select a fee table and choose 'Next' to continue.";

        //            //Try to keep the user selected fee schedue to be selected.
        //            int iSelectedFeeSchedule = iPreservedFeeScheduleId > 0 && iFeeSchedule < -100 ? iPreservedFeeScheduleId : iFeeSchedule;
        //            if (iFeeSchedule != -1)
        //            {
        //                objList = new List<IDictionary<string, object>>();
        //                objBrsInvoiceDetail.FeeSched = iSelectedFeeSchedule;
        //                iCnt = FillComboWithCodes("", ref objList, false, sbSQL.ToString());
        //                objBrsInvoiceDetail.FeeSchedList = objList;
        //            }
        //            else
        //            {
        //                objList = new List<IDictionary<string, object>>();
        //                objBrsInvoiceDetail.FeeSched = iSelectedFeeSchedule;
        //                iCnt = FillComboWithCodes("", ref objList, true, sbSQL.ToString());
        //                objBrsInvoiceDetail.FeeSchedList = objList;
        //            }

        //            if (!(bContractExists) && p_iTransId != 0 && p_iTransSplitRowId != 0
        //                && (objBrsInvoiceDetail.FeeSched != 0))
        //                bFound = true;

        //            if (iCnt == 0)
        //            {
        //                Errors.Add("WarningScriptError", Globalization.GetString("Manager.GetFeeSchedule.Alert1", base.ClientId), BusinessAdaptorErrorType.Warning);
        //            }
        //            else if (!bFound && !bContractExists && p_iTransId != 0 && p_iTransSplitRowId != 0)
        //            {
        //                Errors.Add("WarningScriptError", Globalization.GetString("Manager.GetFeeSchedule.Alert2", base.ClientId), BusinessAdaptorErrorType.Warning);
        //            }
        //        }

        //        // abisht BRS Issue.Changed the condition to make it work with the RMWorld contracts as well.
        //        if (bContractExists && iFeeSchedule > -100 && iFeeSchedule != -1)
        //        {
        //            sbSQL.Remove(0, sbSQL.Length);
        //            sbSQL.Append(" SELECT USER_TABLE_NAME FROM FEE_TABLES WHERE TABLE_ID = ").Append(iFeeSchedule);
        //            objDataSet = DbFactory.GetDataSet(m_objCommon.g_sConnectionString, sbSQL.ToString(), base.ClientId);
        //            if (objDataSet.Tables[0] != null && objDataSet.Tables[0].Rows.Count > 0)
        //            {
        //                objList = new List<IDictionary<string, object>>();
        //                objBrsInvoiceDetail.FeeSched = iFeeSchedule;

        //                dynamic objDynamic = new ExpandoObject() as IDictionary<string, object>;
        //                objDynamic.name = objDataSet.Tables[0].Rows[0][0].ToString();
        //                objDynamic.value = iFeeSchedule;
        //                objList.Add(objDynamic);
        //                objBrsInvoiceDetail.FeeSchedList = objList;
        //            }
        //            else
        //            {
        //                sSubTitle = "Step 2.  Select a fee table and choose 'Next' to continue.";

        //                objList = new List<IDictionary<string, object>>();
        //                objBrsInvoiceDetail.FeeSched = iFeeSchedule;
        //                iCnt = FillComboWithCodes("", ref objList, false, sbSQL.ToString());
        //                objBrsInvoiceDetail.FeeSchedList = objList;

        //                if (!(bContractExists) && p_iTransId != 0 && p_iTransSplitRowId != 0
        //                    && (objBrsInvoiceDetail.FeeSched != 0))
        //                    bFound = true;

        //                if (iCnt == 0)
        //                {
        //                    Errors.Add("WarningScriptError", Globalization.GetString("Manager.GetFeeSchedule.Alert1", base.ClientId), BusinessAdaptorErrorType.PopupMessage);
        //                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), Globalization.GetString("Manager.GetFeeSchedule.Alert1", base.ClientId), BusinessAdaptorErrorType.Error);
        //                }
        //                else if (!bFound && !bContractExists && p_iTransId != 0 && p_iTransSplitRowId != 0)
        //                {
        //                    Errors.Add("WarningScriptError", Globalization.GetString("Manager.GetFeeSchedule.Alert2", base.ClientId), BusinessAdaptorErrorType.PopupMessage);
        //                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), Globalization.GetString("Manager.GetFeeSchedule.Alert2", base.ClientId), BusinessAdaptorErrorType.Error);
        //                }
        //            }
        //        }

        //        // Create id node for feesched2, is always 0 if no contract,
        //        // but need existence of node for javascript functions in asp pages
        //        objBrsInvoiceDetail.FeeSched2 = iFeeSchedule2;

        //        if (bContractExists && iFeeSchedule2 > 0)
        //        {
        //            // create text label for feesched2 description
        //            sTemp = m_objCommon.GetSingleString("USER_TABLE_NAME", "FEE_TABLES", "TABLE_ID=" + iFeeSchedule2);
        //            objBrsInvoiceDetail.FeeSchedDesc2 = sTemp;
        //        }
        //    }
        //    catch (Exception p_objException)
        //    {
        //        Errors.Add(p_objException, Globalization.GetString("Manager.GetFeeSchedules.GenericError", base.ClientId), BusinessAdaptorErrorType.Error);
        //    }
        //    finally
        //    {
        //        sbSQL = null;
        //        if (objDataSet != null)
        //            objDataSet.Dispose();
        //    }
        //}

        /// <summary>
        /// Filters the BRS DOM.
        /// </summary>
        /// <param name="p_enumStepID">The p enum step identifier.</param>
        /// <param name="objBrsInvoiceDetail">The object BRS invoice detail.</param>
        /// <exception cref="RMAppException"></exception>
        //public void FilterBRSDom(Common.eSteps p_enumStepID, ref Riskmaster.Web.Api.Models.BrsInvoiceDetail objBrsInvoiceDetail)
        //{
        //    int iCalcType = 0;
        //    string sState = string.Empty;
        //    string sSQL = string.Empty;

        //    try
        //    {
        //        if (p_enumStepID != Common.eSteps.Preload)
        //        {
        //            if (!Convert.ToBoolean(objBrsInvoiceDetail.ContractExists))
        //            {
        //                base.AddKillNode("formtaboverridegroup");
        //                base.AddKillNode("formtabcontract");
        //            }
        //            else if ((Common.eSteps)objBrsInvoiceDetail.Step != Common.eSteps.Override)
        //                base.AddKillNode("formtaboverridegroup");

        //            //No Specialty Description Label
        //            if (string.IsNullOrEmpty(objBrsInvoiceDetail.SpecialtyDesc))
        //                base.AddKillNode("SpecialtyDesc");

        //            iCalcType = objBrsInvoiceDetail.FeeSched <= 0
        //                ? -1
        //                : Conversion.ConvertStrToInteger(m_objCommon.GetSingleString("CALC_TYPE", "FEE_TABLES", "TABLE_ID=" + objBrsInvoiceDetail.FeeSched));

        //            using (LocalCache objCache = new LocalCache(m_objCommon.g_sConnectionString, base.ClientId))
        //            {
        //                sSQL = "SELECT ODBC_NAME,STATE FROM FEE_TABLES WHERE TABLE_ID = " + objBrsInvoiceDetail.FeeSched;
        //                using (DbReader objReader = DbFactory.GetDbReader(m_objCommon.g_sConnectionString, sSQL))
        //                {
        //                    if (objReader.Read())
        //                    {
        //                        sState = objCache.GetStateCode(objReader.GetInt("STATE"));
        //                    }
        //                }
        //                objBrsInvoiceDetail.StateCode = sState;
        //            }
        //        }
        //    }
        //    catch (Exception p_objException)
        //    {
        //        Errors.Add(p_objException, p_objException.Message, BusinessAdaptorErrorType.Error);
        //    }
        //}

        /// <summary>
        /// Fills the BRS item new.
        /// </summary>
        /// <param name="objBRSInvoiceDetail">The object BRS invoice detail.</param>
        /// <param name="p_objItem">The p object item.</param>
        /// <exception cref="RMAppException"></exception>
        //public void FillBRSItem(ref Riskmaster.Web.Api.Models.BrsInvoiceDetail objBRSInvoiceDetail, ref BillItem p_objItem)
        //{
        //    ProviderContractOverride objProviderContractOverride = null;
        //    int iCalcType = 0;
        //    int iRedType = 0;
        //    bool bContractExists = false;
        //    string sLOBCode = "";
        //    try
        //    {
        //        if (objBRSInvoiceDetail != null)
        //        {
        //            m_objBillItem = p_objItem;
        //            if (m_objBillItem == null)
        //                m_objBillItem = new BillItem(m_objCommon, base.ClientId);

        //            m_objBillItem.PayeeId = objBRSInvoiceDetail.ProviderEId;
        //            m_objBillItem.DiagnosisCodes.ClearAll();

        //            sLOBCode = objBRSInvoiceDetail.Lob.ToString();
        //            if (Conversion.IsNumeric(sLOBCode) && Int32.Parse(sLOBCode) != 0)
        //                m_objBillItem.LineOfBusinessCode = Int32.Parse(sLOBCode);

        //            if (objBRSInvoiceDetail.DiagnosisList != null)
        //                foreach (Codes objDiagnosisCode in objBRSInvoiceDetail.DiagnosisList)
        //                    if (Conversion.IsNumeric(objDiagnosisCode.Id) && objDiagnosisCode.Id != 0)
        //                        m_objBillItem.DiagnosisCodes.Add(Conversion.IsNumeric(objDiagnosisCode.Id) ? objDiagnosisCode.Id : 0);

        //            m_objBillItem.DiagnosisCodesicd10.ClearAll();

        //            if (objBRSInvoiceDetail.DiagnosisListicd10 != null)
        //                foreach (Codes objDiagnosisicd10Code in objBRSInvoiceDetail.DiagnosisListicd10)
        //                    if (Conversion.IsNumeric(objDiagnosisicd10Code.Id) && objDiagnosisicd10Code.Id != 0)
        //                        m_objBillItem.DiagnosisCodesicd10.Add(Conversion.IsNumeric(objDiagnosisicd10Code.Id) ? objDiagnosisicd10Code.Id : 0);

        //            m_objBillItem.EOBCodes.ClearAll();

        //            if (objBRSInvoiceDetail.EOBList != null)
        //                foreach (Codes objEOBCode in objBRSInvoiceDetail.EOBList)
        //                    if (Conversion.IsNumeric(objEOBCode.Id) && objEOBCode.Id != 0)
        //                        m_objBillItem.EOBCodes.Add(Conversion.IsNumeric(objEOBCode.Id) ? objEOBCode.Id : 0);

        //            m_objBillItem.ModValues.Clear();

        //            if (objBRSInvoiceDetail.ModifierList != null)
        //                foreach (Codes objModifierCode in objBRSInvoiceDetail.ModifierList)
        //                    if (Conversion.IsNumeric(objModifierCode.Id) && objModifierCode.Id != 0)
        //                        m_objBillItem.ModValues.Add(Conversion.IsNumeric(objModifierCode.Id) ? objModifierCode.Id : 0, "");

        //            if (objBRSInvoiceDetail.ModifierCode != null)
        //                m_objBillItem.ModifierCode = objBRSInvoiceDetail.ModifierCode.Id;

        //            m_objBillItem.FeeTable = objBRSInvoiceDetail.FeeSched.ToString();
        //            m_objBillItem.ZipCode = objBRSInvoiceDetail.ZipCode;
        //            if (objBRSInvoiceDetail.StateCode != null)
        //                m_objBillItem.FeeTableState = objBRSInvoiceDetail.StateCode;
        //            m_objBillItem.EntFeeSchdId2 = objBRSInvoiceDetail.FeeSched2;
        //            //The first entity fee schedule may be user selectable even when a contract is in play.
        //            m_objBillItem.EntFeeSchdId = objBRSInvoiceDetail.FeeSched;
        //            iCalcType = objBRSInvoiceDetail.FeeSched <= 0 && objBRSInvoiceDetail.FeeSched2 != 0
        //                ? Conversion.ConvertStrToInteger(m_objCommon.GetSingleString("CALC_TYPE", "FEE_TABLES", "TABLE_ID=" + objBRSInvoiceDetail.FeeSched2))
        //                : Conversion.ConvertStrToInteger(m_objCommon.GetSingleString("CALC_TYPE", "FEE_TABLES", "TABLE_ID=" + objBRSInvoiceDetail.FeeSched));
        //            if (iCalcType == Common.FREEPHARM || iCalcType == Common.FREEGENERIC ||
        //                iCalcType == Common.FREEHOSP || iCalcType == Common.FLHOSP)
        //            {
        //                if (!string.IsNullOrEmpty(objBRSInvoiceDetail.BillingCodeCid))
        //                {
        //                    if (objBRSInvoiceDetail.BillingCode != null)
        //                    {
        //                        m_objBillItem.CPT = objBRSInvoiceDetail.BillingCodeCid + " - " + objBRSInvoiceDetail.BillingCode.Desc;
        //                        if (m_objBillItem.CPT.Trim().Equals(" - "))
        //                        {
        //                            m_objBillItem.CPT = "";
        //                        }
        //                    }
        //                    else
        //                    {
        //                        m_objBillItem.CPT = objBRSInvoiceDetail.BillingCodeCid;
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                m_objBillItem.CPT = objBRSInvoiceDetail.BillingCode != null ? objBRSInvoiceDetail.BillingCode.Desc : objBRSInvoiceDetail.BillingCodeText;
        //            }
        //            if (iCalcType == 20)
        //            {
        //                base.ModifyControlProperties("billTypeCode", "required", "yes");
        //            }
        //            if (iCalcType == 20 || iCalcType == 16)
        //            {
        //                base.ModifyControlProperties("billingcodecid", "required", "no");
        //            }
        //            m_objBillItem.TOS = objBRSInvoiceDetail.TypeOfSerCode.Id;
        //            m_objBillItem.POS = objBRSInvoiceDetail.PlaceOfSerCode.Id;
        //            m_objBillItem.TrnType = objBRSInvoiceDetail.TransTypeCode.Id;
        //            m_objBillItem.UnitsBilled = objBRSInvoiceDetail.UnitsBilledNum;
        //            m_objBillItem.UnitsBilledType = objBRSInvoiceDetail.UnitsBilledType;
        //            m_objBillItem.County = objBRSInvoiceDetail.County;
        //            m_objBillItem.ScheduledType = objBRSInvoiceDetail.ScheduledType;
        //            m_objBillItem.InpatientType = objBRSInvoiceDetail.InpatientType;
        //            m_objBillItem.OutpatientType = objBRSInvoiceDetail.OutpatientType;
        //            m_objBillItem.IsFirstFinal = objBRSInvoiceDetail.IsFirstFinal;
        //            m_objBillItem.AmountBilled = objBRSInvoiceDetail.AmountBilled;
        //            m_objBillItem.AmountAllowed = objBRSInvoiceDetail.AmountAllowed;
        //            m_objBillItem.StartDate = objBRSInvoiceDetail.FromDate;
        //            m_objBillItem.EndDate = objBRSInvoiceDetail.ToDate;

        //            double AmountReduced = objBRSInvoiceDetail.AmountReduced;
        //            double BilledAmount = objBRSInvoiceDetail.AmountBilled;
        //            double AllowedAmount = objBRSInvoiceDetail.AmountAllowed;
        //            double TotalAmount = Math.Min(BilledAmount, AllowedAmount);
        //            double percentile = 0;
        //            if (TotalAmount != 0)
        //            {
        //                percentile = (AmountReduced * 100) / TotalAmount;
        //            }
        //            m_objBillItem.Percentile = percentile.ToString();
        //            m_objBillItem.InvoiceNumber = objBRSInvoiceDetail.InvoiceNumber;
        //            m_objBillItem.InvoicedBy = objBRSInvoiceDetail.InvoicedBy;
        //            m_objBillItem.InvoiceDate = objBRSInvoiceDetail.InvoiceDate;
        //            m_objBillItem.GLAccount = objBRSInvoiceDetail.GlAccountCode;

        //            m_objBillItem.BillType = objBRSInvoiceDetail.BillType;
        //            m_objBillItem.PhyPharmNDC = objBRSInvoiceDetail.PhyPharmNdc;
        //            m_objBillItem.PhyPharmNDCDes = objBRSInvoiceDetail.PhyPharmNdcDes;
        //            m_objBillItem.PhyPharmNDCSec = objBRSInvoiceDetail.PhyPharmNdcSec;
        //            m_objBillItem.PhyPharmNDCSecDes = objBRSInvoiceDetail.PhyPharmNdcSecDes;

        //            m_objBillItem.RevenueCode = objBRSInvoiceDetail.RevenueCode;
        //            m_objBillItem.DenyLineItem = objBRSInvoiceDetail.DenyLineItem;
        //            if (objBRSInvoiceDetail.PhysicianLookUp != null)
        //                m_objBillItem.PhyEid = objBRSInvoiceDetail.PhysicianLookUp.Id;

        //            m_objBillItem.FLLicense = objBRSInvoiceDetail.PhyLookUpChanged ? GetPhysicianLicenseNum(m_objBillItem.PhyEid) : objBRSInvoiceDetail.FlLicense;
        //            objBRSInvoiceDetail.PhyLookUpChanged = false;
        //            m_objBillItem.DiagRefNo = objBRSInvoiceDetail.DiagRefNo;
        //            m_objBillItem.SplitRowId = objBRSInvoiceDetail.SplitRowId;

        //            m_objBillItem.ContractExists = objBRSInvoiceDetail.ContractExists != 0;

        //            if (m_objBillItem.ContractExists)
        //            {
        //                bContractExists = FindContract(m_objBillItem.PayeeId, m_objBillItem.StartDate);
        //                if (bContractExists)
        //                {
        //                    m_objBillItem.SchdAmount = objBRSInvoiceDetail.OvrSchedAmount;
        //                    m_objBillItem.ContractAmount = m_objProviderContracts.Amount;
        //                    m_objBillItem.ContractDesc = m_objProviderContracts.Comments;
        //                    m_objBillItem.ContractBegin = m_objProviderContracts.StartDate;
        //                    m_objBillItem.ContractEnd = m_objProviderContracts.EndDate;
        //                    m_objBillItem.Discount = m_objProviderContracts.Discount;
        //                    m_objBillItem.Discount2nd = m_objProviderContracts.Discount2nd;
        //                    m_objBillItem.DiscountBill = m_objProviderContracts.DiscountBill;
        //                    m_objBillItem.FirstRate = m_objProviderContracts.FirstRate;
        //                    m_objBillItem.SecondRate = m_objProviderContracts.SecondRate;
        //                    m_objBillItem.LastRate = m_objProviderContracts.LastRate;
        //                    m_objBillItem.RateChange = m_objProviderContracts.RateChg;
        //                    m_objBillItem.SecondRateChg = m_objProviderContracts.RateChg2nd;
        //                }
        //            }
        //            else
        //                m_objBillItem.SchdAmount = objBRSInvoiceDetail.ScheduledAmount;

        //            m_objBillItem.EntFeeSchdUsed = objBRSInvoiceDetail.FeeSchedUsed;
        //            m_objBillItem.EntFeeSchdId2 = objBRSInvoiceDetail.FeeSched2;
        //            m_objBillItem.PerDiemAmount = objBRSInvoiceDetail.OverridePerDiemAmount;
        //            m_objBillItem.StopLossAmt = objBRSInvoiceDetail.OvrPerDiemStopLossAmount;
        //            m_objBillItem.StopLossFlag = objBRSInvoiceDetail.StopLossFlag;
        //            m_objBillItem.OverrideType = objBRSInvoiceDetail.OverrideOption;
        //            m_objBillItem.AmountToPay = objBRSInvoiceDetail.AmountToPay;
        //            m_objBillItem.RedAmount = objBRSInvoiceDetail.AmountReduced;
        //            m_objBillItem.RedType = iRedType;
        //            m_objBillItem.AmountSaved = objBRSInvoiceDetail.AmountSaved;
        //            m_objBillItem.FollowUpMessage = "";
        //            m_objBillItem.ToothNo = objBRSInvoiceDetail.ToothNumber;
        //            m_objBillItem.SurfaceText = objBRSInvoiceDetail.SurfaceText;
        //            m_objBillItem.PrescriptionNo = objBRSInvoiceDetail.PrescripNo;
        //            m_objBillItem.DrugName = objBRSInvoiceDetail.DrugName;
        //            m_objBillItem.PrescriptionDate = Conversion.GetUIDate(objBRSInvoiceDetail.PrescripDate, m_fda.userLogin.objUser.NlsCode.ToString(), base.ClientId);
        //            if (objBRSInvoiceDetail.CertificationCode != null)
        //            {
        //                m_objBillItem.PrescriptionCertification = objBRSInvoiceDetail.CertificationCode.Id;
        //                objBRSInvoiceDetail.Certification = objBRSInvoiceDetail.CertificationCode.Id;
        //            }
        //            m_objBillItem.MedQuantity = objBRSInvoiceDetail.MedsQuantity;
        //            m_objBillItem.MedDaysSupply = objBRSInvoiceDetail.DaysSupplied;
        //            if (objBRSInvoiceDetail.RxIndCode != null)
        //            {
        //                m_objBillItem.PrescriptionIndicator = objBRSInvoiceDetail.RxIndCode.Id;
        //                objBRSInvoiceDetail.RxInd = objBRSInvoiceDetail.RxIndCode.Id; ;
        //            }
        //            if (objBRSInvoiceDetail.PurchasedIndCode != null)
        //            {
        //                m_objBillItem.PurchasedIndicator = objBRSInvoiceDetail.PurchasedIndCode.Id;
        //                objBRSInvoiceDetail.PurchasedInd = objBRSInvoiceDetail.PurchasedIndCode.Id;
        //            }
        //            m_objBillItem.SupplyChargeFlag = objBRSInvoiceDetail.MedSupplyFlag;
        //            m_objBillItem.UsualCharge = objBRSInvoiceDetail.RxUsualCharge;
        //            if (objBRSInvoiceDetail.DispensedCode != null)
        //            {
        //                m_objBillItem.Dispensed = objBRSInvoiceDetail.DispensedCode.Id;
        //                objBRSInvoiceDetail.Dispensed = objBRSInvoiceDetail.DispensedCode.Id;
        //            }
        //            m_objBillItem.HcpcsCode = objBRSInvoiceDetail.HcpcsCode;

        //            //Fee Table Type
        //            m_objBillItem.FeeDataSource = objBRSInvoiceDetail.CalcType;

        //            if (m_objBillItem.OverrideType != (int)Common.BillOverrideType.APPLY_UNKNOWN
        //                && m_objBillItem.OverrideType != (int)Common.BillOverrideType.DO_NOT_OVERRIDE)
        //            {
        //                m_objBillItem.AmountAllowed = objBRSInvoiceDetail.OverrideAmount;
        //                m_objBillItem.EntFeeSchdAmt = objBRSInvoiceDetail.OvrSchedAmount;
        //                if (m_objRequest != null)
        //                {
        //                    objProviderContractOverride = new ProviderContractOverride(m_objCommon, base.ClientId);
        //                    objProviderContractOverride.m_dBilledAmt = m_objBillItem.AmountBilled;
        //                    objProviderContractOverride.m_dOverrideAmount = m_objBillItem.AmountAllowed;
        //                    objProviderContractOverride.OverrideOption = (Common.BillOverrideType)m_objBillItem.OverrideType;
        //                    objProviderContractOverride.m_dPerDiemAmt = m_objBillItem.PerDiemAmount;
        //                    objProviderContractOverride.m_dPerDiemAmtWithStopLoss = m_objBillItem.StopLossAmt;
        //                    objProviderContractOverride.m_dSchedAmt = m_objBillItem.EntFeeSchdAmt;
        //                    m_objRequest.AddParam(objProviderContractOverride, "OVERRIDE");
        //                }
        //            }

        //            m_objBillItem.SpecialtyCode = objBRSInvoiceDetail.SpecialtyCode;
        //            m_objBillItem.SpecialtyCodeFactor = objBRSInvoiceDetail.SpecialtyCodeFactor;
        //            if (m_objBillItem.FeeDataSource == Common.FREEPHARM)
        //            {
        //                m_objBillItem.CPT = string.Format("{0} - {1}", m_objBillItem.PhyPharmNDC, m_objBillItem.PhyPharmNDCDes);
        //            }
        //        }
        //    }
        //    catch (Exception p_objException)
        //    {
        //        Errors.Add(p_objException, Globalization.GetString("Manager.FillBRSItem.GenericError", base.ClientId), BusinessAdaptorErrorType.Error);
        //    }
        //    finally
        //    {
        //        objProviderContractOverride = null;
        //    }
        //}

        /// <summary>
        /// Gets the physician license number.
        /// </summary>
        /// <param name="iPhyEid">The i phy eid.</param>
        /// <returns></returns>
        /// <exception cref="RMAppException"></exception>
        //public string GetPhysicianLicenseNum(int iPhyEid)
        //{
        //    string PhyLicenseNumber = "";
        //    string sSQL = "";
        //    try
        //    {
        //        sSQL = "SELECT LIC_NUM FROM PHYSICIAN WHERE PHYS_EID=" + iPhyEid;
        //        using (DbReader reader = DbFactory.GetDbReader(m_objCommon.g_sConnectionString, sSQL))
        //        {
        //            if (reader.Read())
        //                PhyLicenseNumber = reader.GetString("LIC_NUM");
        //        }
        //    }
        //    catch (Exception p_objException)
        //    {
        //        Errors.Add(p_objException, p_objException.Message, BusinessAdaptorErrorType.Error);
        //    }

        //    return PhyLicenseNumber;
        //}

        /// <summary>
        /// Webs the review bill.
        /// </summary>
        /// <param name="objBrsInvoiceDetail">The object BRS invoice detail.</param>
        /// <param name="p_iFLType">Type of the p i fl.</param>
        /// <param name="p_iCount">The p i count.</param>
        /// <param name="p_objHashtable">The p object hashtable.</param>
        /// <returns></returns>
        /// <exception cref="RMAppException"></exception>
        //public int WebReviewBill(ref FundsTransSplit objFundsTransSplit, ref Riskmaster.Web.Api.Models.BrsInvoiceDetail objBrsInvoiceDetail, int p_iFLType, int p_iCount, Hashtable p_objHashtable)
        //{
        //    int iReturnValue = 0;
        //    int iStep = 0;
        //    string sTemp = "";
        //    string sCmd = "";
        //    string sPlaceOfService = string.Empty;
        //    string outpatientcode = string.Empty;
        //    BillItem objItem = null;
        //    LocalCache objCache = null;

        //    try
        //    {
        //        if (m_objRequest == null)
        //            m_objRequest = new Request(m_objCommon, base.ClientId);
        //        m_objRequest.Errors = m_objCommon.Errors;

        //        iStep = objBrsInvoiceDetail.Step;
        //        iStep = objBrsInvoiceDetail.Step;

        //        m_objRequest.Step = iStep;
        //        m_objRequest.Command = sCmd;

        //        objCache = new LocalCache(m_objCommon.g_sConnectionString, base.ClientId);
        //        if (objBrsInvoiceDetail != null)
        //        {
        //            sPlaceOfService = objCache.GetShortCode(objBrsInvoiceDetail.PlaceOfSerCode.Id);
        //            int iCalcType = Conversion.ConvertStrToInteger(m_objCommon.GetSingleString("CALC_TYPE", "FEE_TABLES", "TABLE_ID=" + objBrsInvoiceDetail.FeeSched));
        //            if (Common.FLHOSP == iCalcType && sPlaceOfService == "22" && iStep == 3)
        //            {
        //                outpatientcode = objCache.GetShortCode(Conversion.ConvertObjToInt(objBrsInvoiceDetail.OutpatientType, base.ClientId));
        //                switch (outpatientcode)
        //                {
        //                    case "SS":
        //                        p_iFLType = 7;
        //                        break;
        //                    default:
        //                        p_iFLType = 6;
        //                        break;
        //                }
        //            }
        //        }

        //        FillBRSItem(ref objBrsInvoiceDetail, ref objItem);

        //        objItem = new BillItem(m_objCommon, base.ClientId);
        //        if (m_objBillItem != null)
        //        {
        //            m_objRequest.BillItemObject = m_objBillItem;
        //            objItem = m_objBillItem;
        //        }

        //        //Kick Off Calculation Logic
        //        ReviewBill(p_iFLType, p_iCount, p_objHashtable, ref objBrsInvoiceDetail);
        //        objItem.AmountAllowed = objItem.SchdAmount;

        //        foreach (DictionaryEntry objEntry in m_objRequest.MissingParams)
        //        {
        //            sTemp = objEntry.Value.ToString().ToUpper();
        //            switch (sTemp)
        //            {
        //                case "OVERRIDE":
        //                    objBrsInvoiceDetail.Step = (int)Common.eSteps.Override;
        //                    break;
        //            }
        //        }

        //        FillBRSDOM(ref objFundsTransSplit, ref objBrsInvoiceDetail, ref objItem);
        //    }
        //    catch (Exception p_objException)
        //    {
        //        Errors.Add(p_objException, Globalization.GetString("BRS.WebReviewBill.GenericError", base.ClientId), BusinessAdaptorErrorType.Error);
        //    }
        //    finally
        //    {
        //        objItem = null;
        //        objCache = null;
        //        if (m_objCommon.Errors != null && m_objCommon.Errors.Count > 0)
        //        {
        //            foreach (Riskmaster.BusinessAdaptor.Common.BusinessAdaptorError objError in m_objCommon.Errors)
        //            {
        //                if ((BusinessAdaptorErrorType)objError.ErrorType == BusinessAdaptorErrorType.Message)
        //                    Errors.Add("WarningScriptError", objError.ErrorDescription, BusinessAdaptorErrorType.Warning);
        //                else
        //                    Errors.Add("WarningScriptError", objError.ErrorDescription, (BusinessAdaptorErrorType)objError.ErrorType);
        //            }
        //        }
        //        m_objCommon.Errors.Clear();
        //    }

        //    return iReturnValue;
        //}

        /// <summary>
        /// Reviews the bill.
        /// </summary>
        /// <param name="p_iFLType">Type of the p i fl.</param>
        /// <param name="p_iCount">The p i count.</param>
        /// <param name="p_objHashtable">The p object hashtable.</param>
        /// <param name="objBrsInvoiceDetail">The object BRS invoice detail.</param>
        /// <returns></returns>
        /// <exception cref="RMAppException">
        /// An applicable contract exists but the override logic could not be completed.
        /// or
        /// </exception>
        //public double ReviewBill(int p_iFLType, int p_iCount, Hashtable p_objHashtable, ref Riskmaster.Web.Api.Models.BrsInvoiceDetail objBrsInvoiceDetail)
        //{
        //    double dReturnValue = 0;
        //    FeeSchedule objFeeSchedule = null;
        //    ProviderContractOverride objProviderContractOverride = null;

        //    try
        //    {
        //        objFeeSchedule = new FeeSchedule(m_objCommon, base.ClientId);
        //        //Find out if this Request involves a contract.
        //        m_objRequest.BillItemObject.ContractExists =
        //            FindContract(m_objRequest.BillItemObject.PayeeId, m_objRequest.BillItemObject.objSplit.FromDate);

        //        if (m_objRequest.BillItemObject.ContractExists)
        //        {
        //            m_objRequest.ProviderContract = this.m_objProviderContracts;
        //        }
        //        if (m_objRequest.BillItemObject.ContractExists)
        //        {
        //            // There Is a Contract - Populate a ProviderContractOverride object
        //            objProviderContractOverride = m_objCommon.ProviderContractReviewBill(ref m_objRequest);
        //            if (objProviderContractOverride == null)
        //            {
        //                throw new RMAppException("An applicable contract exists but the override logic could not be completed.");
        //            }
        //            else
        //                ApplyManualReduction(ref m_objRequest);
        //        }
        //        else //No Contract
        //        {
        //            objFeeSchedule.MoveToRecord(m_objRequest.BillItemObject.EntFeeSchdId);
        //            dReturnValue = objFeeSchedule.GetScheduledAmount(m_objRequest, p_iFLType, p_iCount, p_objHashtable);

        //            if (m_objRequest.MissingParams.Count > 0)
        //                return dReturnValue;

        //            m_objRequest.BillItemObject.SchdAmount = dReturnValue;
        //            objBrsInvoiceDetail.SpecialtyCodeFactor = string.Empty;
        //            ApplyManualReduction(ref m_objRequest);
        //        }
        //    }
        //    catch (Exception p_objException)
        //    {
        //        Errors.Add(p_objException, p_objException.Message, BusinessAdaptorErrorType.Error);
        //    }
        //    finally
        //    {
        //        objFeeSchedule = null;
        //        objProviderContractOverride = null;
        //        if (m_objCommon.Errors != null && m_objCommon.Errors.Count > 0)
        //        {
        //            foreach (Riskmaster.BusinessAdaptor.Common.BusinessAdaptorError objError in m_objCommon.Errors)
        //            {
        //                if ((BusinessAdaptorErrorType)objError.ErrorType == BusinessAdaptorErrorType.Message)
        //                    Errors.Add("WarningScriptError", objError.ErrorDescription, BusinessAdaptorErrorType.Warning);
        //                else
        //                    Errors.Add("WarningScriptError", objError.ErrorDescription, (BusinessAdaptorErrorType)objError.ErrorType);
        //            }
        //        }
        //        m_objCommon.Errors.Clear();
        //    }

        //    return dReturnValue;
        //}

        /// <summary>
        /// Applies the manual reduction.
        /// </summary>
        /// <param name="p_objRequest">The p object request.</param>
        /// <exception cref="RMAppException"></exception>
        //public void ApplyManualReduction(ref Request p_objRequest)
        //{
        //    int iCalcType = 0;
        //    ProviderContractOverride objOverride = new ProviderContractOverride(m_objCommon, base.ClientId);
        //    Settings.CCacheFunctions objCacheSettings = null;
        //    Settings.BrsSettings objBrsSettings = null;

        //    try
        //    {
        //        iCalcType = Conversion.ConvertStrToInteger(m_objCommon.GetSingleString("CALC_TYPE", "FEE_TABLES", "TABLE_ID=" + p_objRequest.BillItemObject.EntFeeSchdId));
        //        p_objRequest.BillItemObject.AmountToPay = p_objRequest.BillItemObject.DenyLineItem ? 0 : p_objRequest.BillItemObject.SchdAmount;

        //        if ((p_objRequest.BillItemObject.AmountBilled < p_objRequest.BillItemObject.SchdAmount) && iCalcType != Common.FLHOSP)
        //        {
        //            p_objRequest.BillItemObject.AmountToPay = p_objRequest.BillItemObject.DenyLineItem ? 0 : p_objRequest.BillItemObject.AmountBilled;

        //            if (p_objRequest.GetParam("OVERRIDE") != null)
        //            {
        //                objCacheSettings = new Riskmaster.Settings.CCacheFunctions(m_objCommon.g_sConnectionString, base.ClientId);
        //                objBrsSettings = new Riskmaster.Settings.BrsSettings(m_objCommon.g_sConnectionString, base.ClientId);
        //                if (objBrsSettings != null && objBrsSettings.GenEOBCodeFlag >= 1)
        //                {
        //                    DataSimpleList oEOBList = p_objRequest.BillItemObject.objSplit.BrsInvoiceDetail.EOBList;
        //                    oEOBList.Remove(objCacheSettings.GetCodeIDWithShort(objOverride.OverrideEOBCode, "EOB_CODES"));
        //                    objOverride.OverrideOption = Common.BillOverrideType.DO_NOT_OVERRIDE;
        //                    int iEOBCodeId = objCacheSettings.GetCodeIDWithShort(objOverride.OverrideEOBCode, "EOB_CODES");
        //                    oEOBList.Remove(iEOBCodeId);
        //                    oEOBList.Add(iEOBCodeId);
        //                }
        //            }
        //        }
        //        else
        //            if (p_objRequest.Step == (int)Riskmaster.Application.BRS.Common.eSteps.Calculate && p_objRequest.Command != "complete")
        //            p_objRequest.BillItemObject.AmountToPay = p_objRequest.BillItemObject.DenyLineItem ? 0 : p_objRequest.BillItemObject.SchdAmount;
        //        if (p_objRequest.Step == (int)Riskmaster.Application.BRS.Common.eSteps.Calculate && iCalcType == Common.FLHOSP)
        //            p_objRequest.BillItemObject.AmountToPay = p_objRequest.BillItemObject.DenyLineItem ? 0 : p_objRequest.BillItemObject.SchdAmount;

        //        if (p_objRequest.BillItemObject.RedAmount != 0)
        //            p_objRequest.BillItemObject.AmountToPay = p_objRequest.BillItemObject.DenyLineItem ? 0 : p_objRequest.BillItemObject.AmountToPay - p_objRequest.BillItemObject.RedAmount;
        //        if (p_objRequest.BillItemObject.AmountToPay < 0)
        //            p_objRequest.BillItemObject.AmountToPay = 0;
        //        p_objRequest.BillItemObject.AmountSaved = p_objRequest.BillItemObject.AmountBilled - Convert.ToDouble(string.Format("{0:0.00}", p_objRequest.BillItemObject.AmountToPay));
        //    }
        //    catch (Exception p_objException)
        //    {
        //        Errors.Add(p_objException, Globalization.GetString("Manager.ApplyManualReduction.GenericError", base.ClientId), BusinessAdaptorErrorType.Error);
        //    }
        //    finally
        //    {
        //        objBrsSettings = null;
        //        objCacheSettings = null;
        //        objOverride = null;
        //    }
        //}

        /// <summary>
        /// Gets the type of the transaction.
        /// </summary>
        /// <param name="FundsTransSplit">The funds trans split.</param>
        /// <param name="iRsvTypeCode">The i RSV type code.</param>
        /// <param name="claimid">The claimid.</param>
        /// <param name="buseReserveSubType">if set to <c>true</c> [buse reserve sub type].</param>
        //public void GetTransactionType(FundsTransSplit FundsTransSplit, int iRsvTypeCode, int claimid, bool buseReserveSubType, string transactiontype = "", bool bindreserve = false, bool borphantransaction = true, bool bIsAscNonRecReserve = false)
        //{
        //    List<IDictionary<string, object>> lstTransType = null;
        //    long lFacEId = 0;                   //Facility Id
        //    long lLocEId = 0;                   //Location Id
        //    long lDivEId = 0;                   //Division Id
        //    long lRegEId = 0;                   //Region Id
        //    long lOprEId = 0;                   //Operation Id
        //    long lComEId = 0;                   //Company Id
        //    long lCliEId = 0;                   //Client Id
        //    long lDeptEId = 0;
        //    StringBuilder sbSQL = null;
        //    ColLobSettings objColLobSettings = null;
        //    int iLOB = 0;
        //    int iMonthNow = 0;
        //    int iDay = 0;
        //    int iTransTypeCode = 0;
        //    Dictionary<string, object> sqlParameters = null;
        //    string sToday = string.Empty;
        //    int itranstypecode = 0;
        //    try
        //    {
        //        sToday = Conversion.GetOverRideDate(base.ClientId, this.m_fda.Factory.Context.DbConn.ConnectionString).Year.ToString();
        //        iMonthNow = Conversion.GetOverRideDate(base.ClientId, this.m_fda.Factory.Context.DbConn.ConnectionString).Month;
        //        iDay = Conversion.GetOverRideDate(base.ClientId, this.m_fda.Factory.Context.DbConn.ConnectionString).Day;
        //        sToday = iMonthNow < 10 ? $"{sToday}0{iMonthNow}" : $"{sToday}{iMonthNow}";
        //        sToday = iDay < 10 ? $"{sToday}0{iDay}" : $"{sToday}{iDay}";

        //        lstTransType = new List<IDictionary<string, object>>();
        //        if (claimid > 0)
        //        {
        //            lDeptEId = Conversion.ConvertStrToLong(Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(FundsTransSplit.Context.DbConn.ConnectionString, "SELECT DEPT_EID FROM EVENT INNER JOIN CLAIM ON EVENT.EVENT_ID=CLAIM.EVENT_ID WHERE CLAIM.CLAIM_ID=" + claimid)));
        //            GetOrgEid(lDeptEId, FundsTransSplit.Context.DbConn.ConnectionString, ref lFacEId, ref lLocEId, ref lDivEId, ref lRegEId, ref lOprEId, ref lComEId, ref lCliEId);
        //        }
        //        if (bIsAscNonRecReserve)
        //            iRsvTypeCode = 0;

        //        sbSQL = new StringBuilder();
        //        sbSQL.Append(" SELECT CODE_ID FROM CODES ");
        //        sbSQL.Append(" WHERE  CODES.DELETED_FLAG=0 AND CODES.TABLE_ID= " + FundsTransSplit.Context.LocalCache.GetTableId("TRANS_TYPES"));
        //        if (iRsvTypeCode > 0)
        //        {
        //            if (!borphantransaction)
        //            {
        //                sbSQL.Append(" AND RELATED_CODE_ID IN (" + iRsvTypeCode + ")");
        //            }
        //            else
        //            {
        //                sbSQL.Append(" AND RELATED_CODE_ID IN (0," + iRsvTypeCode + ")");
        //            }
        //        }
        //        else if (!borphantransaction)
        //        {
        //            sbSQL.Append(" AND RELATED_CODE_ID NOT IN (0)");
        //        }

        //        objColLobSettings = new ColLobSettings(FundsTransSplit.Context.DbConn.ConnectionString, this.ClientId);
        //        using (DbReader objReader = DbFactory.GetDbReader(FundsTransSplit.Context.DbConn.ConnectionString, "SELECT LINE_OF_BUS_CODE  FROM CLAIM WHERE CLAIM_ID=" + claimid))
        //        {
        //            iLOB = objReader.Read() ? Conversion.ConvertObjToInt(objReader.GetValue("LINE_OF_BUS_CODE"), FundsTransSplit.Context.ClientId) : 0;
        //        }

        //        if (iLOB == 0)
        //            sbSQL.Append(" ");
        //        else
        //        {
        //            sbSQL.Append("AND LINE_OF_BUS_CODE IN (" + iLOB + ",0)");
        //            string sTemp = string.Empty;
        //            Dictionary<string, string> dictParams = new Dictionary<string, string>();
        //            if (borphantransaction)
        //            {
        //                sTemp = "0";
        //            }
        //            if (objColLobSettings[iLOB].ResByClmType && claimid > 0)
        //            {
        //                int iClaimTypeCode = 0;
        //                iClaimTypeCode = FundsTransSplit.Context.DbConn.ExecuteInt("SELECT CLAIM_TYPE_CODE FROM CLAIM WHERE CLAIM_ID = " + claimid);
        //                dictParams.Add("ilob", iLOB.ToString());
        //                dictParams.Add("iClaimTypeCode", iClaimTypeCode.ToString());
        //                using (DbReader objRdr = DbFactory.ExecuteReader(FundsTransSplit.Context.DbConn.ConnectionString, "SELECT RESERVE_TYPE_CODE FROM SYS_CLM_TYPE_RES WHERE LINE_OF_BUS_CODE = ~ilob~  AND CLAIM_TYPE_CODE =~iClaimTypeCode~  ", dictParams))
        //                {
        //                    while (objRdr.Read())
        //                    {
        //                        if (string.IsNullOrEmpty(sTemp))
        //                        {
        //                            sTemp = Conversion.ConvertObjToStr(objRdr.GetValue("RESERVE_TYPE_CODE"));
        //                        }
        //                        else
        //                        {
        //                            sTemp = $"{sTemp},{Conversion.ConvertObjToStr(objRdr.GetValue("RESERVE_TYPE_CODE"))}";
        //                        }
        //                    }
        //                }

        //                if (!iClaimTypeCode.Equals(default(int)))
        //                {
        //                    sbSQL.AppendFormat(" AND CODES.RELATED_CODE_ID IN (" + sTemp + ")");
        //                }
        //            }
        //            else
        //            {
        //                dictParams.Add("ilob", iLOB.ToString());

        //                using (DbReader objRdr = DbFactory.ExecuteReader(FundsTransSplit.Context.DbConn.ConnectionString, "SELECT RESERVE_TYPE_CODE FROM SYS_LOB_RESERVES WHERE LINE_OF_BUS_CODE=~ilob~ ", dictParams))
        //                {
        //                    while (objRdr.Read())
        //                    {
        //                        if (string.IsNullOrEmpty(sTemp))
        //                        {
        //                            sTemp = Conversion.ConvertObjToStr(objRdr.GetValue("RESERVE_TYPE_CODE"));
        //                        }
        //                        else
        //                        {
        //                            sTemp = $"{sTemp},{Conversion.ConvertObjToStr(objRdr.GetValue("RESERVE_TYPE_CODE"))}";
        //                        }
        //                    }
        //                }

        //                sbSQL.Append(" AND CODES.RELATED_CODE_ID IN (" + sTemp + ") ");
        //            }
        //            if (string.Equals(transactiontype, "collection", StringComparison.InvariantCultureIgnoreCase))
        //            {
        //                if (objColLobSettings[iLOB].PreventCollectionAllReserve == -1)
        //                {
        //                    string sTempCodes = string.Empty;
        //                    sTempCodes = FundsTransSplit.Context.LocalCache.GetChildCodeIds(FundsTransSplit.Context.LocalCache.GetTableId("RESERVE_TYPE"), FundsTransSplit.Context.LocalCache.GetCodeId("R", "MASTER_RESERVE"));
        //                    if (!string.IsNullOrEmpty(sTempCodes))
        //                    {
        //                        sbSQL.Append(" AND CODES.RELATED_CODE_ID IN (" + sTempCodes + ") ");
        //                    }
        //                }
        //                else if (objColLobSettings[iLOB].PreventCollectionPerReserve == -1)
        //                {
        //                    sbSQL.Append(" AND CODES.RELATED_CODE_ID NOT IN (SELECT RES_TYPE_CODE FROM SYS_RES_COLL_NOT_ALLOWED WHERE LINE_OF_BUS_CODE = " + iLOB + ")");
        //                }
        //            }
        //            else
        //            {
        //                string sTempCodes = string.Empty;
        //                sTempCodes = FundsTransSplit.Context.LocalCache.GetChildCodeIds(FundsTransSplit.Context.LocalCache.GetTableId("RESERVE_TYPE"), FundsTransSplit.Context.LocalCache.GetCodeId("R", "MASTER_RESERVE"));
        //                if (!string.IsNullOrEmpty(sTempCodes))
        //                {
        //                    sbSQL.Append(" AND CODES.RELATED_CODE_ID NOT IN (" + sTempCodes + ")");
        //                }
        //            }
        //            if (bIsAscNonRecReserve)
        //            {
        //                sbSQL.Append(" AND CODES.RELATED_CODE_ID NOT IN (SELECT RESERVE_TYPE_CODE FROM RESERVE_CURRENT WHERE CLAIM_ID = " + claimid + ")");
        //                sbSQL.Append(" AND CODES.RELATED_CODE_ID IN (SELECT CODE_ID FROM CODES WHERE CODES.RELATED_CODE_ID IN(SELECT CODE_ID FROM CODES_TEXT WHERE SHORT_CODE = 'R'))");
        //            }
        //        }

        //        sbSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
        //        sbSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
        //        sbSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
        //        sbSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
        //        sbSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "')) ");

        //        if (lDeptEId > 0)
        //        {
        //            sbSQL.AppendFormat(" AND (CODES.ORG_GROUP_EID=" + lDeptEId);
        //            sbSQL.Append("	OR CODES.ORG_GROUP_EID=" + lFacEId);
        //            sbSQL.Append("	OR CODES.ORG_GROUP_EID=" + lLocEId);
        //            sbSQL.Append("	OR CODES.ORG_GROUP_EID=" + lDivEId);
        //            sbSQL.Append("	OR CODES.ORG_GROUP_EID=" + lRegEId);
        //            sbSQL.Append("	OR CODES.ORG_GROUP_EID=" + lOprEId);
        //            sbSQL.Append("	OR CODES.ORG_GROUP_EID=" + lComEId);
        //            sbSQL.Append("	OR CODES.ORG_GROUP_EID=" + lCliEId);
        //            sbSQL.Append("	OR CODES.ORG_GROUP_EID IS NULL ");
        //            sbSQL.Append("	OR CODES.ORG_GROUP_EID=0) ");
        //        }
        //        if (base.GetSysExDataNodeInt("splitrowid") > 0)
        //        {
        //            using (DbReader objReader = DbFactory.GetDbReader(FundsTransSplit.Context.DbConn.ConnectionString, "SELECT RC_ROW_ID, TRANS_TYPE_CODE FROM FUNDS_TRANS_SPLIT WHERE SPLIT_ROW_ID=" + base.GetSysExDataNodeInt("splitrowid")))
        //            {
        //                if (objReader.Read())
        //                {
        //                    itranstypecode = Conversion.ConvertObjToInt(objReader.GetValue("TRANS_TYPE_CODE"), base.ClientId);
        //                    base.ResetSysExData("TransTypeCode", itranstypecode);
        //                }
        //            }
        //        }

        //        if (base.GetSysExDataNodeInt("TransTypeCode") > 0)
        //        {
        //            dynamic transtypeselected = new ExpandoObject() as IDictionary<string, object>;
        //            transtypeselected.name = FundsTransSplit.Context.LocalCache.GetShortCode(itranstypecode) + " " + FundsTransSplit.Context.LocalCache.GetCodeDesc(itranstypecode, Convert.ToInt32(Convert.ToInt32(this.LanguageCode)));
        //            transtypeselected.value = itranstypecode;
        //            lstTransType.Add(transtypeselected);

        //        }

        //        if (iLOB == 846)
        //        {
        //            sqlParameters = new Dictionary<string, object>();
        //            sbSQL.Clear();

        //            sqlParameters.Add("CoverageTypeCode", base.GetSysExDataNodeInt("cvgTypeCode"));
        //            sqlParameters.Add("CodeRelation", FundsTransSplit.Context.LocalCache.GetCodeId("CTTOTT", "CODE_REL_TYPE"));

        //            sbSQL.Append("SELECT CODE2 FROM CODE_X_CODE WHERE CODE1 = ~CoverageTypeCode~ AND REL_TYPE_CODE = ~CodeRelation~ AND DELETED_FLAG = 0");
        //            iTransTypeCode = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(FundsTransSplit.Context.DbConn.ConnectionString, sbSQL.ToString(), sqlParameters), ClientId);

        //            dynamic transType = new ExpandoObject() as IDictionary<string, object>;
        //            transType.name = FundsTransSplit.Context.LocalCache.GetShortCode(iTransTypeCode) + " " + FundsTransSplit.Context.LocalCache.GetCodeDesc(iTransTypeCode, Convert.ToInt32(Convert.ToInt32(this.LanguageCode)));
        //            transType.value = iTransTypeCode;
        //            lstTransType.Add(transType);
        //            this.RequestData.SysExData.TrySetMember("TransTypeList", lstTransType);
        //        }
        //        else
        //        {
        //            using (DbReader objRdr = DbFactory.GetDbReader(FundsTransSplit.Context.DbConn.ConnectionString, sbSQL.ToString()))
        //            {
        //                while (objRdr.Read())
        //                {
        //                    int iCodeId = Conversion.ConvertObjToInt(objRdr.GetValue("CODE_ID"), base.ClientId);
        //                    dynamic transtype = new ExpandoObject() as IDictionary<string, object>;
        //                    transtype.name = FundsTransSplit.Context.LocalCache.GetShortCode(iCodeId) + " " + FundsTransSplit.Context.LocalCache.GetCodeDesc(iCodeId, Convert.ToInt32(Convert.ToInt32(this.LanguageCode)));
        //                    transtype.value = iCodeId;
        //                    List<VM.Link> objLink = new List<VM.Link>();
        //                    VM.Link link = new VM.Link();
        //                    if (bindreserve || (iRsvTypeCode == 0))
        //                    {
        //                        link = new VM.Link();
        //                        link.Method = HttpMethod.Get.Method;
        //                        link.Rel = "cmbReserveTypeList";
        //                        link.Href = "/riskmasterapi/ReserveTypeFromTransactionType/" + Conversion.ConvertObjToInt(objRdr.GetValue("CODE_ID"), base.ClientId);
        //                        objLink.Add(link);

        //                        if (buseReserveSubType)
        //                        {
        //                            link = new VM.Link();
        //                            link.Method = HttpMethod.Get.Method;
        //                            link.Rel = "cmbReserveSubTypeList";
        //                            link.Href = "/riskmasterapi/reservesubtypeforcorporate/" + FundsTransSplit.Context.LocalCache.GetRelatedCodeId(Conversion.ConvertObjToInt(objRdr.GetValue("CODE_ID"), base.ClientId));
        //                            objLink.Add(link);
        //                        }
        //                    }
        //                    transtype.link = objLink;

        //                    bool exists = false;
        //                    lstTransType.ForEach(t =>
        //                    {
        //                        foreach (KeyValuePair<string, object> item in t)
        //                        {
        //                            if (item.Key == "name" && item.Value.ToString() == transtype.name)
        //                            {
        //                                exists = true;
        //                            }
        //                        }
        //                    });
        //                    if (!exists)
        //                    {
        //                        lstTransType.Add(transtype);
        //                    }

        //                }
        //            }
        //        }
        //        base.ResetSysExData("transTypeList", lstTransType);
        //    }
        //    catch (Exception e)
        //    {
        //        throw e;
        //    }
        //    finally
        //    {
        //        objColLobSettings = null;
        //    }
        //}

        /// <summary>
        /// Gets the org eid.
        /// </summary>
        /// <param name="p_lDeptEId">The p l dept e identifier.</param>
        /// <param name="m_sConnectionString">The m s connection string.</param>
        /// <param name="p_lFacEId">The p l fac e identifier.</param>
        /// <param name="p_lLocEId">The p l loc e identifier.</param>
        /// <param name="p_lDivEId">The p l div e identifier.</param>
        /// <param name="p_lRegEId">The p l reg e identifier.</param>
        /// <param name="p_lOprEId">The p l opr e identifier.</param>
        /// <param name="p_lComEId">The p l COM e identifier.</param>
        /// <param name="p_lCliEId">The p l cli e identifier.</param>
#pragma warning disable S107 // Methods should not have too many parameters
        public void GetOrgEid(long p_lDeptEId, string m_sConnectionString, ref long p_lFacEId, ref long p_lLocEId, ref long p_lDivEId, ref long p_lRegEId, ref long p_lOprEId, ref long p_lComEId, ref long p_lCliEId)
#pragma warning restore S125 // Sections of code should not be commented out
#pragma warning restore S107 // Methods should not have too many parameters
        {
            string sSQL; //sql string
            sSQL = "SELECT FACILITY_EID, LOCATION_EID, DIVISION_EID, REGION_EID, OPERATION_EID, COMPANY_EID, CLIENT_EID FROM ORG_HIERARCHY WHERE DEPARTMENT_EID=" + p_lDeptEId;

            try
            {
                using (DbReader objReader = DbFactory.GetDbReader(m_sConnectionString, sSQL))
                {
                    if (objReader.Read())
                    {
                        p_lFacEId = Conversion.ConvertObjToInt64(objReader.GetValue("FACILITY_EID"), base.ClientId);
                        p_lLocEId = Conversion.ConvertObjToInt64(objReader.GetValue("LOCATION_EID"), base.ClientId);
                        p_lDivEId = Conversion.ConvertObjToInt64(objReader.GetValue("DIVISION_EID"), base.ClientId);
                        p_lRegEId = Conversion.ConvertObjToInt64(objReader.GetValue("REGION_EID"), base.ClientId);
                        p_lOprEId = Conversion.ConvertObjToInt64(objReader.GetValue("OPERATION_EID"), base.ClientId);
                        p_lComEId = Conversion.ConvertObjToInt64(objReader.GetValue("COMPANY_EID"), base.ClientId);
                        p_lCliEId = Conversion.ConvertObjToInt64(objReader.GetValue("CLIENT_EID"), base.ClientId);
                    }
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("CodesListManager.GetOrgEid.Error", base.ClientId), p_objExp);
            }
        }

        /// <summary>
        /// Gets the policy details.
        /// </summary>
        /// <param name="iCoverageId">The i coverage identifier.</param>
        /// <param name="m_sConnectionString">The m s connection string.</param>
        /// <param name="iPolicyID">The i policy identifier.</param>
        /// <param name="lPolUnitRowId">The l pol unit row identifier.</param>
        /// <param name="iCoveTypeCode">The i cove type code.</param>
        /// <param name="sCovgSeqNum">The s covg seq number.</param>
        /// <param name="sTransSeqNum">The s trans seq number.</param>
        /// <param name="sCoverageKey">The s coverage key.</param>
        /// <returns></returns>
#pragma warning disable S107 // Methods should not have too many parameters
        public int GetPolicyDetails(int iCoverageId, string m_sConnectionString, out int iPolicyID, out long lPolUnitRowId, out int iCoveTypeCode, out string sCovgSeqNum, out string sTransSeqNum, out string sCoverageKey)       //Ankit Start : Worked on MITS - 34297
#pragma warning restore S107 // Methods should not have too many parameters
        {
            int iResult = 0;
            string sSql = string.Empty;
            iCoveTypeCode = 0;
            iPolicyID = 0;
            lPolUnitRowId = 0;
            sCovgSeqNum = string.Empty;
            sTransSeqNum = string.Empty;
            sCoverageKey = string.Empty;
            try
            {
                sSql = string.Format("SELECT POLICY_X_UNIT.POLICY_UNIT_ROW_ID,COVERAGE_TYPE_CODE , POLICY_X_UNIT.POLICY_ID,POLICY_X_CVG_TYPE.CVG_SEQUENCE_NO, POLICY_X_CVG_TYPE.TRANS_SEQ_NO, POLICY_X_CVG_TYPE.COVERAGE_KEY FROM POLICY_X_CVG_TYPE , POLICY_X_UNIT WHERE POLCVG_ROW_ID = {0} AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID = POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID", iCoverageId);
                if (iCoverageId != 0)
                {
                    using (DbReader objReader = DbFactory.GetDbReader(m_sConnectionString, sSql))
                    {
                        if (objReader.Read())
                        {
                            lPolUnitRowId = objReader.GetInt32(0);
                            iCoveTypeCode = objReader.GetInt32(1);
                            iPolicyID = objReader.GetInt32(2);
                            sCovgSeqNum = Conversion.ConvertObjToStr(objReader.GetValue(3));
                            sTransSeqNum = Conversion.ConvertObjToStr(objReader.GetValue(4));
                            sCoverageKey = Conversion.ConvertObjToStr(objReader.GetValue(5));       //Ankit Start : Worked on MITS - 34297
                        }
                    }
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("FundForm.CheckClaimTypeChangeOption.Error", ClientId), p_objException);
            }

            return iResult;
        }

        /// <summary>
        /// Gets the reserve financial key details.
        /// </summary>
        /// <param name="iReserveCurrentId">The i reserve current identifier.</param>
        /// <param name="m_sConnectionString">The m s connection string.</param>
        /// <param name="iCoverageId">The i coverage identifier.</param>
        /// <param name="sPolicyCvgShortCode">The s policy CVG short code.</param>
        /// <param name="sPolicyCoverageDescription">The s policy coverage description.</param>
        /// <param name="iReserveTypeCode">The i reserve type code.</param>
        /// <param name="iReserveSubTypeCode">The i reserve sub type code.</param>
#pragma warning disable CA1822 // Mark members as static
        public void GetReserveFinancialKeyDetails(int iReserveCurrentId, string m_sConnectionString, out int iCoverageId, out string sPolicyCvgShortCode, out string sPolicyCoverageDescription, out int iReserveTypeCode, out int iReserveSubTypeCode)
#pragma warning restore CA1822 // Mark members as static
        {
            StringBuilder sbSQL;
            iCoverageId = 0;
            sPolicyCvgShortCode = string.Empty;
            sPolicyCoverageDescription = string.Empty;
            iReserveTypeCode = 0;
            iReserveSubTypeCode = 0;

            try
            {
                sbSQL = new StringBuilder();
                sbSQL = sbSQL.Append(" SELECT RC.RC_ROW_ID,RC.RESERVE_TYPE_CODE,RC.RESERVE_CATEGORY,PCVG.POLCVG_ROW_ID,PCVG.COVERAGE_TYPE_CODE, CT.*  FROM RESERVE_CURRENT RC  ");
                sbSQL = sbSQL.Append(" LEFT OUTER JOIN COVERAGE_X_LOSS CXL ON RC.POLCVG_LOSS_ROW_ID = CXL.CVG_LOSS_ROW_ID ");
                sbSQL = sbSQL.Append(" LEFT OUTER JOIN POLICY_X_CVG_TYPE PCVG ON CXL.POLCVG_ROW_ID = PCVG.POLCVG_ROW_ID ");
                sbSQL = sbSQL.Append(" LEFT OUTER JOIN CODES_TEXT CT ON PCVG.COVERAGE_TYPE_CODE = CT.CODE_ID AND CT.LANGUAGE_CODE = 1033 where RC.RC_ROW_ID =  " + iReserveCurrentId.ToString());
                using (DbReader objReader = DbFactory.GetDbReader(m_sConnectionString, sbSQL.ToString()))
                {
                    if (objReader != null)
                    {
                        while (objReader.Read())
                        {
                            iCoverageId = objReader.GetInt32("POLCVG_ROW_ID");
                            sPolicyCvgShortCode = objReader.GetString("SHORT_CODE");
                            sPolicyCoverageDescription = objReader.GetString("CODE_DESC");
                            iReserveTypeCode = objReader.GetInt32("RESERVE_TYPE_CODE");
                            iReserveSubTypeCode = objReader.GetInt32("RESERVE_CATEGORY");
                        }
                    }
                }
            }
            catch (RMAppException ex)
            {
#pragma warning disable S3445 // Exceptions should not be explicitly rethrown
                throw ex;
#pragma warning restore S3445 // Exceptions should not be explicitly rethrown
            }
        }

        /// <summary>
        /// Gets the selected unit.
        /// </summary>
        /// <param name="lPolicyId">The l policy identifier.</param>
        /// <param name="lUnitCvgRowId">The l unit CVG row identifier.</param>
        /// <param name="lPolicyUnitRowId">The l policy unit row identifier.</param>
        /// <param name="m_sConnectionString">The m s connection string.</param>
        /// <returns></returns>
        public string GetSelectedUnit(long lPolicyId, long lUnitCvgRowId, long lPolicyUnitRowId, string m_sConnectionString)
        {
            string sUnit = string.Empty;
            StringBuilder sbSQL;
            try
            {
                sbSQL = new StringBuilder();
                string sDBType = base.Adaptor.Factory.Context.DbConn.DatabaseType.ToString();
                if (sDBType == Constants.DB_SQLSRVR)
                {
                    sbSQL = sbSQL.Append("SELECT ISNULL(VEHICLE.VEH_DESC, VEHICLE.VIN) Unit");
                }
                else if (sDBType == Constants.DB_ORACLE)
                {
                    sbSQL = sbSQL.Append("SELECT nvl(VEHICLE.VEH_DESC,VEHICLE.VIN) Unit");
                }
                sbSQL = sbSQL.Append(" FROM POLICY_X_UNIT");
                sbSQL = sbSQL.Append(" INNER JOIN VEHICLE ON VEHICLE.UNIT_ID = POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE = 'V' AND POLICY_X_UNIT.POLICY_ID= " + lPolicyId.ToString() + " AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString());
                sbSQL = sbSQL.Append(" INNER JOIN POLICY_X_CVG_TYPE ON POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID = POLICY_X_UNIT.POLICY_UNIT_ROW_ID AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString());
                sbSQL = sbSQL.Append("   INNER JOIN COVERAGE_X_LOSS ON COVERAGE_X_LOSS.POLCVG_ROW_ID = POLICY_X_CVG_TYPE.POLCVG_ROW_ID  AND COVERAGE_X_LOSS.POLCVG_ROW_ID =" + lUnitCvgRowId.ToString());
                sbSQL = sbSQL.Append(" INNER JOIN RESERVE_CURRENT ON RESERVE_CURRENT.POLCVG_LOSS_ROW_ID = COVERAGE_X_LOSS.CVG_LOSS_ROW_ID ");
                sbSQL = sbSQL.Append(" UNION");
                sbSQL = sbSQL.Append(" SELECT PROPERTY_UNIT.PIN Unit");
                sbSQL = sbSQL.Append(" FROM POLICY_X_UNIT");
                sbSQL = sbSQL.Append(" INNER JOIN PROPERTY_UNIT ON PROPERTY_UNIT.PROPERTY_ID = POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='P' AND POLICY_X_UNIT.POLICY_ID= " + lPolicyId.ToString() + " AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString());
                sbSQL = sbSQL.Append(" INNER JOIN POLICY_X_CVG_TYPE ON POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID = POLICY_X_UNIT.POLICY_UNIT_ROW_ID AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString());
                sbSQL = sbSQL.Append("   INNER JOIN COVERAGE_X_LOSS ON COVERAGE_X_LOSS.POLCVG_ROW_ID = POLICY_X_CVG_TYPE.POLCVG_ROW_ID  AND COVERAGE_X_LOSS.POLCVG_ROW_ID =" + lUnitCvgRowId.ToString());
                sbSQL = sbSQL.Append(" INNER JOIN RESERVE_CURRENT ON RESERVE_CURRENT.POLCVG_LOSS_ROW_ID = COVERAGE_X_LOSS.CVG_LOSS_ROW_ID ");
                sbSQL = sbSQL.Append(" UNION");
                sbSQL = sbSQL.Append(" SELECT  SITE_UNIT.NAME Unit");
                sbSQL = sbSQL.Append(" FROM POLICY_X_UNIT ");
                sbSQL = sbSQL.Append(" INNER JOIN SITE_UNIT ON SITE_UNIT.SITE_ID=POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='S' AND POLICY_X_UNIT.POLICY_ID= " + lPolicyId.ToString() + " AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString());
                sbSQL = sbSQL.Append(" INNER JOIN POLICY_X_CVG_TYPE ON POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID = POLICY_X_UNIT.POLICY_UNIT_ROW_ID AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString());
                sbSQL = sbSQL.Append("   INNER JOIN COVERAGE_X_LOSS ON COVERAGE_X_LOSS.POLCVG_ROW_ID = POLICY_X_CVG_TYPE.POLCVG_ROW_ID  AND COVERAGE_X_LOSS.POLCVG_ROW_ID =" + lUnitCvgRowId.ToString());
                sbSQL = sbSQL.Append(" INNER JOIN RESERVE_CURRENT ON RESERVE_CURRENT.POLCVG_LOSS_ROW_ID = COVERAGE_X_LOSS.CVG_LOSS_ROW_ID ");
                sbSQL = sbSQL.Append(" UNION");
                if (sDBType == Constants.DB_SQLSRVR)
                    sbSQL = sbSQL.Append(" SELECT POINT_UNIT_DATA.STAT_UNIT_NUMBER + ' - ' + ISNULL(ENTITY.REFERENCE_NUMBER,LTRIM(RTRIM((ISNULL(ENTITY.FIRST_NAME,'') + ' '+ ISNULL(ENTITY.MIDDLE_NAME,'') +' '+ ISNULL(ENTITY.LAST_NAME,''))))) Unit");
                else if (sDBType == Constants.DB_ORACLE)
                    sbSQL = sbSQL.Append(" SELECT POINT_UNIT_DATA.STAT_UNIT_NUMBER || ' - ' || nvl(ENTITY.REFERENCE_NUMBER,LTRIM(RTRIM((nvl(ENTITY.FIRST_NAME,'') || ' '|| nvl(ENTITY.MIDDLE_NAME,'') ||' '|| nvl(ENTITY.LAST_NAME,''))))) Unit");
                sbSQL = sbSQL.Append(" FROM POLICY_X_UNIT ");
                sbSQL = sbSQL.Append(" INNER JOIN OTHER_UNIT ON OTHER_UNIT.OTHER_UNIT_ID=POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='SU' AND POLICY_X_UNIT.POLICY_ID= " + lPolicyId.ToString() + " AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString());
                sbSQL = sbSQL.Append(" INNER JOIN ENTITY ON ENTITY.ENTITY_ID=OTHER_UNIT.ENTITY_ID AND OTHER_UNIT.UNIT_TYPE='SU'");
#pragma warning disable S2479 // Whitespace and control characters in string literals should be explicit
                sbSQL = sbSQL.Append(" LEFT OUTER JOIN POINT_UNIT_DATA ON	OTHER_UNIT.OTHER_UNIT_ID = POINT_UNIT_DATA.UNIT_ID AND	OTHER_UNIT.UNIT_TYPE = 'SU'");
#pragma warning restore S2479 // Whitespace and control characters in string literals should be explicit
                sbSQL = sbSQL.Append(" INNER JOIN POLICY_X_CVG_TYPE ON POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID = POLICY_X_UNIT.POLICY_UNIT_ROW_ID AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString());
                sbSQL = sbSQL.Append("   INNER JOIN COVERAGE_X_LOSS ON COVERAGE_X_LOSS.POLCVG_ROW_ID = POLICY_X_CVG_TYPE.POLCVG_ROW_ID  AND COVERAGE_X_LOSS.POLCVG_ROW_ID =" + lUnitCvgRowId.ToString());
                sbSQL = sbSQL.Append(" INNER JOIN RESERVE_CURRENT ON RESERVE_CURRENT.POLCVG_LOSS_ROW_ID = COVERAGE_X_LOSS.CVG_LOSS_ROW_ID ");
                //Insured Unit -I - RMA-19596
                sbSQL = sbSQL.Append(" UNION");
                if (sDBType == Constants.DB_SQLSRVR)
                    sbSQL = sbSQL.Append(" SELECT LTRIM(RTRIM((ISNULL(ENTITY.FIRST_NAME,'') + ' '+ ISNULL(ENTITY.MIDDLE_NAME,'') +' '+ ISNULL(ENTITY.LAST_NAME,'')))) Unit");
                else if (sDBType == Constants.DB_ORACLE)
                    sbSQL = sbSQL.Append(" SELECT LTRIM(RTRIM((nvl(ENTITY.FIRST_NAME,'') || ' '|| nvl(ENTITY.MIDDLE_NAME,'') ||' '|| nvl(ENTITY.LAST_NAME,'')))) Unit");
                sbSQL = sbSQL.Append(" FROM POLICY_X_UNIT ");
                sbSQL = sbSQL.Append(" INNER JOIN INSURED_UNIT ON INSURED_UNIT.INSURED_UNIT_ID=POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='I' AND POLICY_X_UNIT.POLICY_ID= " + lPolicyId.ToString() + " AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString());
                sbSQL = sbSQL.Append(" INNER JOIN ENTITY ON ENTITY.ENTITY_ID=INSURED_UNIT.ENTITY_ID");
                sbSQL = sbSQL.Append(" INNER JOIN POLICY_X_CVG_TYPE ON POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID = POLICY_X_UNIT.POLICY_UNIT_ROW_ID AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString() + " AND POLICY_X_CVG_TYPE.POLCVG_ROW_ID=" + lUnitCvgRowId.ToString());
                //Insured Unit -I-End- RMA-19596
                using (DbReader objReader = DbFactory.GetDbReader(m_sConnectionString, sbSQL.ToString()))
                {
                    if (objReader != null)
                    {
                        while (objReader.Read())
                        {
                            sUnit = Conversion.ConvertObjToStr(objReader.GetValue("Unit"));
                        }
                    }
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FundManager.CheckUtility.Error", ClientId), p_objEx);
            }
            return sUnit;
        }
        #endregion BRS Functions
        #region Save Diary For Insufficient Resereve

        /// <summary>
        /// save data in Wpa Diary in case of insufficient reserves.
        /// </summary>
        /// <param name="sEntryName">sEntryName</param>
        /// <param name="sEntryNotes">sEntryNotes</param>
        /// <param name="sAttachTable">sAttachTable</param>
        /// <param name="iAttachRecordID">iAttachRecordID</param>
        /// <param name="sRegarding">sRegarding</param>
        /// <param name="sManagerLogin">sManagerLogin</param>
        //public void SaveWpaDiary(string sEntryName, string sEntryNotes, string sAttachTable, int iAttachRecordID, string sRegarding, string sManagerLogin)

#pragma warning disable S125 // Sections of code should not be commented out
        //{
        //    WpaDiaryEntry wPADiaryEntry = null;

        //    try
        //    {
        //        wPADiaryEntry = (WpaDiaryEntry)this.m_fda.Factory.GetDataModelObject("WpaDiaryEntry", false);
        //        wPADiaryEntry.EntryId = Utilities.GetNextUID(m_fda.Factory.Context.DbConn.ConnectionString, "WPA_DIARY_ENTRY", base.ClientId);
        //        wPADiaryEntry.EntryName = sEntryName;
        //        wPADiaryEntry.EntryNotes = Utilities.FormatSqlFieldValue(sEntryNotes);
        //        wPADiaryEntry.CreateDate = Conversion.ToDbDateTime(Conversion.GetOverRideDate(base.ClientId, this.m_fda.Factory.Context.DbConn.ConnectionString));
        //        wPADiaryEntry.Priority = 1;
        //        wPADiaryEntry.StatusOpen = true;
        //        wPADiaryEntry.AutoConfirm = false;
        //        wPADiaryEntry.AssignedUser = sManagerLogin;
        //        wPADiaryEntry.AssigningUser = m_fda.userLogin.LoginName;
        //        wPADiaryEntry.AssignedGroup = string.Empty;
        //        wPADiaryEntry.IsAttached = true;
        //        wPADiaryEntry.AttachTable = sAttachTable;
        //        wPADiaryEntry.AttFormCode = 3192;
        //        wPADiaryEntry.AttachRecordid = iAttachRecordID;
        //        wPADiaryEntry.Regarding = sRegarding;
        //        wPADiaryEntry.AttSecRecId = 0;
        //        wPADiaryEntry.CompleteTime = "235959";
        //        wPADiaryEntry.CompleteDate = Conversion.ToDbDate(Conversion.GetOverRideDate(base.ClientId, this.m_fda.Factory.Context.DbConn.ConnectionString).Date);
        //        wPADiaryEntry.DiaryVoid = false;
        //        wPADiaryEntry.DiaryDeleted = false;
        //        wPADiaryEntry.NotifyFlag = false;
        //        wPADiaryEntry.RouteFlag = false;
        //        wPADiaryEntry.EstimateTime = 0;
        //        wPADiaryEntry.AutoId = 0;

        //        wPADiaryEntry.Save();
        //    }
        //    catch (RMAppException)
        //    {
        //        throw;
        //    }
        //    catch (Exception p_objException)
        //    {
        //        throw new RMAppException(Globalization.GetString("FundForm.CreateHoldDiary.Error", ClientId), p_objException);
        //    }
        //}

        #endregion Save Diary For Insufficient Resereve
        //public string PolicyValidate()//nagarwal42 for Policy Download
        //{
        //    string policyName = string.Empty;
        //    int iLastPolicyCurrencyCode = 0;
        //    string policySystemTypeId = string.Empty;
        //    StringBuilder sFailedPolicies = new StringBuilder();
        //    Policy oPolicy = (Policy)m_fda.Factory.GetDataModelObject("Policy", false);
        //    ValidatePolicy objPolicyValidate = new ValidatePolicy(base.Adaptor.userLogin, base.ClientId);
        //    RuleEngineHelper ruleEngineHelper = null;
        //    int iRuleEngineType = default(int);
        //    int iRuleEngineId = default(int);
        //    int iFunctionalityId = default(int);
        //    try
        //    {
        //        SysSettings oSettings = new SysSettings(m_fda.userLogin.objRiskmasterDatabase.ConnectionString, base.ClientId);
        //        ruleEngineHelper = new RuleEngineHelper(m_fda.userLogin.LoginName, m_fda.userLogin.objRiskmasterDatabase.DataSourceName, base.ClientId);
        //        ruleEngineHelper.RuleEngineforFunctionality("POLICYVALIDATE", ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);
        //        foreach (ClaimXPolicy claimxpol in (m_objData as Claim).ClaimPolicyList)
        //        {
        //            policySystemTypeId = Convert.ToString(DbFactory.ExecuteScalar(base.Adaptor.userLogin.objRiskmasterDatabase.ConnectionString, "SELECT PXW.POLICY_SYSTEM_CODE FROM POLICY P JOIN POLICY_X_WEB PXW ON P.POLICY_SYSTEM_ID = PXW.POLICY_SYSTEM_ID WHERE P.POLICY_ID=" + claimxpol.PolicyId));
        //            if (!string.IsNullOrEmpty(policySystemTypeId))
        //            {
        //                //if (oSettings.UseRuleEngine && iRuleEngineId > 0 && Convert.ToInt32(policySystemTypeId) == this.m_fda.Factory.Context.LocalCache.GetCodeId("POINT", "POLICY_SYSTEM_TYPE"))
        //                if (oSettings.UseRuleEngine && iRuleEngineId > 0 && (Convert.ToInt32(policySystemTypeId) == this.m_fda.Factory.Context.LocalCache.GetCodeId("POINT", "POLICY_SYSTEM_TYPE") || (Convert.ToInt32(policySystemTypeId) == this.m_fda.Factory.Context.LocalCache.GetCodeId("STAGING", "POLICY_SYSTEM_TYPE"))))//pmadan2 for 85798
        //                {
        //                    oPolicy.MoveTo(claimxpol.PolicyId);
        //                    if (Conversion.ConvertStrToBool(this.m_fda.Factory.Context.InternalSettings.SysSettings.UseMultiCurrency.ToString()))
        //                    {
        //                        int iCurrcode = oPolicy.CurrencyCode;
        //                        if (iCurrcode == 0)
        //                        {
        //                            iCurrcode = this.m_fda.Factory.Context.InternalSettings.SysSettings.BaseCurrencyType;
        //                        }
        //                        if ((iLastPolicyCurrencyCode > 0) && (iLastPolicyCurrencyCode != iCurrcode))
        //                        {
        //                            throw new RMAppException(Globalization.GetString("Validation.PolicyFailed", ClientId));
        //                        }
        //                        iLastPolicyCurrencyCode = iCurrcode;
        //                    }
        //                    bool polStatus = objPolicyValidate.PolicyValidationForScript(oPolicy.PolicyId, ((m_objData as Claim).Parent as Event).DateOfEvent, (m_objData as Claim).DateOfClaim, (m_objData as Claim).CurrencyType.ToString(), (m_objData as Claim).PolicyLOBCode, ref policyName);

        //                    if (!polStatus)
        //                    {
        //                        if (sFailedPolicies.Length > 0)
        //                        {
        //                            sFailedPolicies.Append(",");
        //                        }
        //                        sFailedPolicies.Append(oPolicy.PolicyNumber);
        //                    }
        //                }
        //                else
        //                {
        //                    using (DbReader objReader = objPolicyValidate.PolicyValidation(claimxpol.PolicyId.ToString(), ((m_objData as Claim).Parent as Event).DateOfEvent, (m_objData as Claim).DateOfClaim, (m_objData as Claim).CurrencyType.ToString(), (m_objData as Claim).PolicyLOBCode.ToString()))
        //                    {
        //                        if (!objReader.Read())
        //                        {
        //                            if (sFailedPolicies.Length > 0)
        //                            {
        //                                sFailedPolicies.Append(",");
        //                            }
        //                            sFailedPolicies.Append(Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(this.m_fda.Factory.Context.DbConn.ConnectionString, "SELECT POLICY_NAME FROM POLICY WHERE POLICY_ID= " + claimxpol.PolicyId)));
        //                        }
        //                    }

        //                }
        //            }
        //        }
        //    }
        //    catch (Exception p_objException)
        //    {
        //        throw new RMAppException(Globalization.GetString("Validation.PolicyFailed", ClientId), p_objException);
        //    }
        //    return sFailedPolicies.ToString();
        //}
    }
#pragma warning restore S125 // Sections of code should not be commented out
}