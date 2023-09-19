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
    using Claims.Cache;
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

        public DataObject Data
        {
            set { m_objData = value; }
            get { return m_objData as DataObject; }
        }

        public INavigation Nav
        {
            get { return m_objData as INavigation; }
        }

        public IPersistence Persistence
        {
            get { return m_objData as IPersistence; }
        }

        internal bool IsNew
        { get { return Data.IsNew; } }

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
        { }

        public virtual void AfterApplyLookupData(XmlDocument objPropertyStore)
        { }

        public virtual void AfterDelete()
        { }

        public virtual void AfterMoveFirst()
        { }

        public virtual void AfterMoveLast()
        { }

        public virtual void AfterMoveNext()
        { }

        public virtual void AfterMovePrevious()
        { }

        public virtual void AfterMoveTo()
        { }

        public virtual void AfterSave()
        { }

        public virtual void AfterShowJurisdictional()
        { }

        /// <summary>
        /// 1.This method can be used to perform any activity after validate() function and just before saving the record.
        /// 2.This method is different from BeforeSave() method as AfterValidate() can be called after all the validations
        /// have successfully validated and then perform some before save activities as well as validations for these before save activities in AfterValidate()
        /// </summary>
        /// <returns></returns>
        public virtual bool AfterValidate()
        { return true; }

        public virtual void BeforeAddNew(ref bool Cancel)
        { }

        public virtual void BeforeApplyLookupData(ref bool Cancel, ArrayList arrToSaveFields)
        { }

        public virtual void BeforeDelete(ref bool Cancel)
        { }

        public virtual void BeforeMoveFirst(ref bool Cancel)
        { }

        public virtual void BeforeMoveLast(ref bool Cancel)
        { }

        public virtual void BeforeMoveNext(ref bool Cancel)
        { }

        public virtual void BeforeMovePrevious(ref bool Cancel)
        { }

        public virtual void BeforeMoveTo(ref bool Cancel, int[] keyValue)
        { }

        public virtual void BeforeSave(ref bool Cancel)
        { }

        public virtual void BeforeShowJurisdictional(ref bool Cancel)
        { }
        protected LocalCache Cache => Data.Context.LocalCache;

        public bool UpdateFormCalledOnValidationFailureFunds { get; set; } = false;
        public string ClassName { get; set; } = "";

        public bool Delete()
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
                if (this.Data != null)
                {
                    this.Data.FiringScriptFlag = 6;
                }

                AdmTable objADMTable = this.m_objData as AdmTable;

                if (objADMTable is not null)
                {
                    objADMTable.FiringScriptFlag = 6;
                }
                Persistence.Delete();
                InitNew();
                AfterDelete();
                AfterAction(CurrentAction);

                if (objADMTable is not null)
                {
                    foreach (DictionaryEntry objError in objADMTable.Context.ScriptWarningErrors)
                    {
                        Errors.Add("WarningScriptError", objError.Value.ToString(), BusinessAdaptorErrorType.Warning);
                    }
                }
                else
                {
                    foreach (DictionaryEntry objError in this.Data.Context.ScriptWarningErrors)
                    {
                        Errors.Add("WarningScriptError", objError.Value.ToString(), BusinessAdaptorErrorType.Warning);
                    }
                }
            }
            catch (Exception e)
            {
                ProcessDeleteException(e);
                return false;
            }
            CurrentAction = EnumFormActionType.None;
            return true;
        }

        /// <summary>
        /// Set parent for the processing child.
        /// </summary>
        internal virtual void SetParent()
        {
        }

        private void ProcessDeleteException(Exception e)
        {
            if (this.m_objData is AdmTable)
            {
                if ((this.m_objData as AdmTable).Context.ScriptValidationErrors.Count < 1)
                    Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.Delete.Exception", base.ClientId), BusinessAdaptorErrorType.Error);

                foreach (DictionaryEntry objError in (this.m_objData as AdmTable).Context.ScriptValidationErrors)
                    Errors.Add("ValidationScriptError", objError.Value.ToString(), BusinessAdaptorErrorType.Error);
            }
            else
            {
                if (this.Data.Context.ScriptValidationErrors.Count < 1)
                    Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.Delete.Exception", base.ClientId), BusinessAdaptorErrorType.Error);

                foreach (System.Collections.DictionaryEntry objError in this.Data.Context.ScriptValidationErrors)
                    Errors.Add("ValidationScriptError", objError.Value.ToString(), BusinessAdaptorErrorType.Error);
            }

            CurrentAction = EnumFormActionType.None;
        }

        public string PolicyValidate()
        {
            int iLastPolicyCurrencyCode = 0;
            StringBuilder sFailedPolicies = new();
            Policy oPolicy = (Policy)m_fda.Factory.GetDataModelObject("Policy", false);
            int iRuleEngineType = default;
            int iRuleEngineId = default;
            int iFunctionalityId = default;
            try
            {
                SysSettings oSettings = new(m_fda.UserLogin.objRiskmasterDatabase.ConnectionString, base.ClientId, Configuration, ConnectionStrings);
                RuleEngineHelper ruleEngineHelper = new(m_fda.UserLogin.LoginName, m_fda.UserLogin.objRiskmasterDatabase.DataSourceName, base.ClientId, Configuration, ConnectionStrings);
                ruleEngineHelper.RuleEngineforFunctionality("POLICYVALIDATE", ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);
                foreach (ClaimXPolicy claimxpol in (m_objData as Claim).ClaimPolicyList)
                {
                    PolicyValidate(ref iLastPolicyCurrencyCode, sFailedPolicies, oPolicy, iRuleEngineId, oSettings, claimxpol);
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("Validation.PolicyFailed", ClientId), p_objException);
            }

            return sFailedPolicies.ToString();
        }

        private void PolicyValidate(ref int iLastPolicyCurrencyCode, StringBuilder sFailedPolicies, Policy oPolicy, int iRuleEngineId, SysSettings oSettings, ClaimXPolicy claimxpol)
        {
            int policySystemTypeId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(base.Adaptor.UserLogin.objRiskmasterDatabase.ConnectionString, $"SELECT PXW.POLICY_SYSTEM_CODE FROM POLICY P JOIN POLICY_X_WEB PXW ON P.POLICY_SYSTEM_ID = PXW.POLICY_SYSTEM_ID WHERE P.POLICY_ID={claimxpol.PolicyId}"), Adaptor.ClientId);
            if (policySystemTypeId == default)
            {
                return;
            }

            ValidatePolicy objPolicyValidate = new(base.Adaptor.UserLogin);
            if (oSettings.UseRuleEngine && iRuleEngineId > 0 && (Convert.ToInt32(policySystemTypeId) == this.m_fda.Factory.Context.LocalCache.GetCodeId("POINT", "POLICY_SYSTEM_TYPE") || (Convert.ToInt32(policySystemTypeId) == this.m_fda.Factory.Context.LocalCache.GetCodeId("STAGING", "POLICY_SYSTEM_TYPE"))))
            {
                oPolicy.MoveTo(claimxpol.PolicyId);
                if (Conversion.ConvertStrToBool(this.m_fda.Factory.Context.InternalSettings.SysSettings.UseMultiCurrency.ToString()))
                {
                    iLastPolicyCurrencyCode = PolicyValidate(iLastPolicyCurrencyCode, oPolicy);
                }
                string policyName = string.Empty;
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
                PolicyValidate(sFailedPolicies, claimxpol, objPolicyValidate);
            }
        }

        private int PolicyValidate(int iLastPolicyCurrencyCode, Policy oPolicy)
        {
            int iCurrcode = oPolicy.CurrencyCode;
            if (iCurrcode == 0)
            {
                iCurrcode = this.m_fda.Factory.Context.InternalSettings.SysSettings.BaseCurrencyType;
            }
            if (iLastPolicyCurrencyCode > 0 && iLastPolicyCurrencyCode != iCurrcode)
            {
                throw new RMAppException(Globalization.GetString("Validation.PolicyFailed", ClientId));
            }

            iLastPolicyCurrencyCode = iCurrcode;
            return iLastPolicyCurrencyCode;
        }

        private void PolicyValidate(StringBuilder sFailedPolicies, ClaimXPolicy claimxpol, ValidatePolicy objPolicyValidate)
        {
            using DbReader objReader = objPolicyValidate.PolicyValidation(claimxpol.PolicyId.ToString(), ((m_objData as Claim).Parent as Event).DateOfEvent, (m_objData as Claim).DateOfClaim, (m_objData as Claim).CurrencyType.ToString(), (m_objData as Claim).PolicyLOBCode.ToString());
            if (!objReader.Read())
            {
                if (sFailedPolicies.Length > 0)
                {
                    sFailedPolicies.Append(',');
                }
                sFailedPolicies.Append(Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(this.m_fda.Factory.Context.DbConn.ConnectionString, "SELECT POLICY_NAME FROM POLICY WHERE POLICY_ID= " + claimxpol.PolicyId)));
            }
        }

        public virtual string GetCaption(IDataModel ObjParentData = null)
        {
            string caption = string.Empty;
            string sTmp = string.Empty;
            Claim objClaim = LoadParent(ObjParentData);

            if (objClaim == null || objClaim.IsNew && objClaim.PrimaryClaimant.ClaimantRowId == 0)
            {
                return caption;
            }

            LobSettings objLobSettings = objClaim.Context.InternalSettings.ColLobSettings[objClaim.LineOfBusCode];
            Event objEvent = (Event)objClaim.Parent;
            int captionLevel = objLobSettings.CaptionLevel != 0 ? objLobSettings.CaptionLevel : 1006;
            if (captionLevel < 1005 || captionLevel > 1012)
            {
                captionLevel = 0;
            }
            if (captionLevel != 1012)
            {
                caption = objClaim.Context.InternalSettings.CacheFunctions.GetOrgParent(objEvent.DeptEid, captionLevel, 0, ref captionLevel);//captionLevel discarded
            }
            else
            {
                objClaim.Context.InternalSettings.CacheFunctions.GetOrgInfo(objEvent.DeptEid, ref caption, ref sTmp);
                caption += sTmp;
            }

            caption = caption[..Math.Min(caption.Length, 25)];

            if (objClaim.EventId != 0)
            {
                Claimant objClaimant = LoadClaimant(objClaim);

                if (objClaimant?.ClaimantEntity != null)
                {
                    int oldCid = objClaimant.ClaimantEid;
                    if (!string.IsNullOrEmpty(base.GetSysExDataNodeText("ClaimantEIdPassedIn")))
                    {
                        objClaimant.ClaimantEid = Convert.ToInt32(base.GetSysExDataNodeText("ClaimantEIdPassedIn"));
                    }

                    caption = $" [{objClaim.ClaimNumber} * {caption} * {objClaimant.ClaimantEntity.GetLastFirstName()}]";
                    objClaimant.ClaimantEid = oldCid;
                }
                else
                {
                    caption = $" [{objClaim.ClaimNumber} * {caption} * - ]";
                }
            }

            return caption;
        }

        private Claimant LoadClaimant(Claim objClaim)
        {
            Claimant claimant = Data as Claimant;
            if (claimant is not null)
            {
                return claimant;
            }
            else if (objClaim.PrimaryClaimant != null)
            {
                return objClaim.PrimaryClaimant;
            }
            else if (objClaim.ClaimantList != null && objClaim.ClaimantList.Count > 0 && objClaim.ClaimantList[objClaim.ClaimantList.Count - 1] != null)
            {
                return objClaim.ClaimantList[0];
            }
            return null;
        }

        private Claim LoadParent(IDataModel ObjParentData)
        {
            Claim objClaim = null;
            if (ObjParentData == null)
            {
                objClaim = LoadParent();
            }
            else
            {
                if (ObjParentData is Claim claim)
                {
                    objClaim = claim;
                }
            }

            return objClaim;
        }

        private Claim LoadParent()
        {
            Claim objClaim = null;
            Data.LoadParent();
            if (Data.Parent is Claim claim)
            {
                objClaim = claim;
            }
            else if (Data.Parent is ClaimAdjuster objAdjuster)
            {
                objAdjuster.LoadParent();
                objClaim = (Claim)objAdjuster.Parent;
            }
            else if (Data.Parent is ClaimXLitigation objLitigation)
            {
                objLitigation.LoadParent();
                objClaim = (Claim)objLitigation.Parent;
            }

            return objClaim;
        }

        public int GetEventDeptId(int iEventID)
        {
            return Conversion.ConvertObjToInt(this.m_fda.Factory.Context.DbConn.ExecuteScalar("SELECT DEPT_EID FROM EVENT WHERE EVENT_ID=" + iEventID), base.ClientId);
        }

        public void GetFraudScoreRangeType(int FraudScore)
        {
            base.ResetSysExData("UseFAS", Conversion.ConvertStrToBool(this.m_fda.Factory.Context.InternalSettings.SysSettings.EnableFAS.ToString()));
            if (!Conversion.ConvertStrToBool(this.m_fda.Factory.Context.InternalSettings.SysSettings.EnableFAS.ToString()))
            {
                return;
            }

            Dictionary<string, string> parms = new()
                {
                    { "maxrange", FraudScore.ToString() }
                };

            string sql = "SELECT RANGE_TYPE_CODE FROM FRAUD_SCORE_SETUP WHERE (~maxrange~ >= MIN_RANGE OR MIN_RANGE = 0) AND (~maxrange~ <= MAX_RANGE OR MAX_RANGE = 0) ORDER BY FRAUD_SCORE_ROW_ID ASC";
            int codeId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.m_fda.Factory.Context.DbConn.ConnectionString, sql, parms), this.ClientId);

            if (codeId == 0 && FraudScore == 0)
            {
                base.ResetSysExData("UseFAS", false);
                return;
            }

            string RangeType = this.m_fda.Factory.Context.LocalCache.GetShortCode(codeId);
            base.ResetSysExData("FraudRangeType", RangeType);
        }

        /// <summary>
        /// Get the Manager Id
        /// </summary>
        /// <param name="iRMId">User Id</param>
        /// <returns>Manager Id</returns>
        public int GetManagerID(int iRMId)
        {
            int iManagerID = 0;
            try
            {
                StringBuilder sbSQL = new();
                Dictionary<string, object> sqlParameters = new()
                {
                    { "DsnId", m_fda.DsnId },
                    { "UserId", iRMId }
                };
                sbSQL.Append("SELECT USER_DETAILS_TABLE.USER_ID,USER_TABLE.MANAGER_ID FROM USER_DETAILS_TABLE,USER_TABLE ")
                .Append("WHERE USER_DETAILS_TABLE.DSNID = ~DsnId~ AND USER_DETAILS_TABLE.USER_ID = USER_TABLE.USER_ID AND USER_TABLE.USER_ID = ~UserId~ ");

                using DbReader objReader = DbFactory.ExecuteReader(m_fda.SecurityConnectionString, sbSQL.ToString(), sqlParameters);
                if (objReader.Read())
                {
                    iManagerID = Conversion.ConvertObjToInt(objReader.GetValue("MANAGER_ID"), base.ClientId);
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
            string sManagerLogin = string.Empty;
            iManagerID = 0;
            try
            {
                string sSQL = "SELECT USER_ID,LOGIN_NAME FROM USER_DETAILS_TABLE WHERE DSNID=" + m_fda.DsnId;
                sSQL = sSQL + " AND USER_ID = " + iRecipiantID;
                using DbReader objrd = DbFactory.GetDbReader(m_fda.SecurityConnectionString, sSQL);
                if (objrd != null)
                {
                    while (objrd.Read())
                    {
                        sManagerLogin = objrd.GetString("LOGIN_NAME");
                        iManagerID = Conversion.ConvertObjToInt(objrd.GetValue("USER_ID"), base.ClientId);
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
            using DbReader objReader = this.m_fda.Factory.Context.DbConn.ExecuteReader(sSQL);
            if (objReader != null)
            {
                while (objReader.Read())
                {
                    iPlanBankId = objReader.GetInt("BANK_ACC_ID");
                    iPlanSubAccRowId = objReader.GetInt("SUB_ACC_ROW_ID");
                }
            }
        }

        public void GetPolicyAccountID(int iPolicyId, bool bUseEnhPolicy, ref int iPolicyBankId, ref int iPolicySubAccId)
        {
            if (bUseEnhPolicy)
            {
                using DbReader objRdr = this.m_fda.Factory.Context.DbConn.ExecuteReader("SELECT BANK_ACC_ID,SUB_ACC_ROW_ID FROM  POLICY_ENH WHERE POLICY_ID=" + iPolicyId);
                if (objRdr.Read())
                {
                    iPolicyBankId = Conversion.ConvertObjToInt(objRdr.GetValue("BANK_ACC_ID"), base.ClientId);
                    iPolicySubAccId = Conversion.ConvertObjToInt(objRdr.GetValue("SUB_ACC_ROW_ID"), base.ClientId);
                }
            }
            else
            {
                using DbReader objRdr = this.m_fda.Factory.Context.DbConn.ExecuteReader("SELECT BANK_ACC_ID,SUB_ACC_ROW_ID FROM  POLICY WHERE POLICY_ID=" + iPolicyId);
                if (objRdr.Read())
                {
                    iPolicyBankId = Conversion.ConvertObjToInt(objRdr.GetValue("BANK_ACC_ID"), base.ClientId);
                    iPolicySubAccId = Conversion.ConvertObjToInt(objRdr.GetValue("SUB_ACC_ROW_ID"), base.ClientId);
                }
            }
        }

        public void GetPolicyList()
        {
            using Policy objDBPolicy = (Policy)base.Adaptor.Factory.GetDataModelObject("Policy", false);
            ArrayList objList = new();
            ArrayList objUnitList = new();
            try
            {
                int iClaimId = base.GetSysExDataNodeInt("ClaimId");
                string sSql = "SELECT DISTINCT(POLICY_X_UNIT.POLICY_ID) FROM RESERVE_CURRENT,POLICY_X_CVG_TYPE,POLICY_X_UNIT,COVERAGE_X_LOSS WHERE  RESERVE_CURRENT.POLCVG_LOSS_ROW_ID= COVERAGE_X_LOSS.CVG_LOSS_ROW_ID AND  COVERAGE_X_LOSS.POLCVG_ROW_ID = POLICY_X_CVG_TYPE.POLCVG_ROW_ID AND POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID = POLICY_X_UNIT.POLICY_UNIT_ROW_ID AND RESERVE_CURRENT.CLAIM_ID =" + iClaimId.ToString();
                using (DbReader objReader = DbFactory.GetDbReader(m_fda.Factory.Context.DbConn.ConnectionString, sSql))
                {
                    if (objReader != null)
                    {
                        while (objReader.Read())
                        {
                            int iPolicyId = Conversion.ConvertObjToInt(objReader.GetValue("POLICY_ID").ToString(), base.ClientId);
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
        }

        public void GetPolicyNameandSystemDetails(int iPolicyID, ref string sPolicyName, ref int iPolicySystemId)
        {
            using DbReader objRdr = this.m_fda.Factory.Context.DbConn.ExecuteReader($"SELECT POLICY_SYSTEM_ID,POLICY_NAME FROM POLICY WHERE POLICY_ID={iPolicyID}");
            if (objRdr.Read())
            {
                sPolicyName = Conversion.ConvertObjToStr(objRdr.GetValue("POLICY_NAME"));
                iPolicySystemId = Conversion.ConvertObjToInt(objRdr.GetValue("POLICY_SYSTEM_ID"), base.ClientId);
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
            StringBuilder sbSQL;
            try
            {
                sbSQL = new StringBuilder();
                string sDBType = base.Adaptor.Factory.Context.DbConn.DatabaseType.ToString();
                if (sDBType == Constants.DB_SQLSRVR)
                {
                    sbSQL.Append("SELECT DISTINCT POLICY_X_UNIT.POLICY_UNIT_ROW_ID POLICY_UNIT_ROW_ID, ISNULL(VEHICLE.VEH_DESC,VEHICLE.VIN) Unit");
                }
                else if (sDBType == Constants.DB_ORACLE)
                {
                    sbSQL.Append("SELECT DISTINCT POLICY_X_UNIT.POLICY_UNIT_ROW_ID POLICY_UNIT_ROW_ID, nvl(VEHICLE.VEH_DESC,VEHICLE.VIN) Unit");
                }

                sbSQL.Append(" FROM POLICY_X_UNIT");
                if (iPolicySystemId > 0)
                {
                    sbSQL.Append(string.Format(" INNER JOIN UNIT_X_CLAIM ON UNIT_X_CLAIM.UNIT_ID=POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='V' AND POLICY_X_UNIT.POLICY_ID = {0} AND UNIT_X_CLAIM.CLAIM_ID={1} ", lPolicyId.ToString(), iClaimId.ToString()));
                }

                sbSQL.Append(" INNER JOIN VEHICLE ON VEHICLE.UNIT_ID = POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE = 'V' AND POLICY_X_UNIT.POLICY_ID= " + lPolicyId.ToString());
                sbSQL.Append(" UNION");
                sbSQL.Append(" SELECT POLICY_X_UNIT.POLICY_UNIT_ROW_ID POLICY_UNIT_ROW_ID, PROPERTY_UNIT.PIN Unit"
                    );
                sbSQL.Append(" FROM POLICY_X_UNIT");
                if (iPolicySystemId > 0)
                {
                    sbSQL.Append(string.Format(" INNER JOIN CLAIM_X_PROPERTYLOSS ON CLAIM_X_PROPERTYLOSS.PROPERTY_ID=POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='P' AND POLICY_X_UNIT.POLICY_ID={0} AND CLAIM_X_PROPERTYLOSS.CLAIM_ID={1} ", lPolicyId.ToString(), iClaimId.ToString()));
                }

                sbSQL.Append(" INNER JOIN PROPERTY_UNIT ON PROPERTY_UNIT.PROPERTY_ID = POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='P' AND POLICY_X_UNIT.POLICY_ID= " + lPolicyId.ToString());
                if (iPolicySystemId > 0)
                {
                    sbSQL.Append(" UNION");
                    sbSQL.Append(" SELECT POLICY_X_UNIT.POLICY_UNIT_ROW_ID POLICY_UNIT_ROW_ID, SITE_UNIT.NAME Unit");
                    sbSQL.Append(" FROM POLICY_X_UNIT ");
                    sbSQL.Append(string.Format(" INNER JOIN CLAIM_X_SITELOSS ON CLAIM_X_SITELOSS.SITE_ID=POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='S' AND POLICY_X_UNIT.POLICY_ID = {0} AND CLAIM_X_SITELOSS.CLAIM_ID={1} ", lPolicyId.ToString(), iClaimId.ToString()));
                    sbSQL.Append(" INNER JOIN SITE_UNIT ON SITE_UNIT.SITE_ID=POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='S' AND POLICY_X_UNIT.POLICY_ID= " + lPolicyId.ToString());
                    sbSQL.Append(" UNION");
                    if (sDBType == Constants.DB_SQLSRVR)
                    {
                        sbSQL.Append(" SELECT POLICY_X_UNIT.POLICY_UNIT_ROW_ID PolUnitRowId,POINT_UNIT_DATA.STAT_UNIT_NUMBER + ' - ' + ISNULL(ENTITY.REFERENCE_NUMBER,LTRIM(RTRIM((ISNULL(ENTITY.FIRST_NAME,'') + ' '+ ISNULL(ENTITY.MIDDLE_NAME,'') +' '+ ISNULL(ENTITY.LAST_NAME,''))))) Unit");
                    }
                    else if (sDBType == Constants.DB_ORACLE)
                    {
                        sbSQL.Append(" SELECT POLICY_X_UNIT.POLICY_UNIT_ROW_ID PolUnitRowId,POINT_UNIT_DATA.STAT_UNIT_NUMBER || ' - ' || nvl(ENTITY.REFERENCE_NUMBER,LTRIM(RTRIM((nvl(ENTITY.FIRST_NAME,'') || ' '|| nvl(ENTITY.MIDDLE_NAME,'') ||' '|| nvl(ENTITY.LAST_NAME,''))))) Unit");
                    }

                    sbSQL.Append(" FROM POLICY_X_UNIT ");
                    sbSQL.Append(string.Format(" INNER JOIN CLAIM_X_OTHERUNIT ON CLAIM_X_OTHERUNIT.OTHER_UNIT_ID=POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='SU' AND POLICY_X_UNIT.POLICY_ID = {0} AND CLAIM_X_OTHERUNIT.CLAIM_ID={1} ", lPolicyId.ToString(), iClaimId.ToString()));
                    sbSQL.Append(" INNER JOIN OTHER_UNIT ON CLAIM_X_OTHERUNIT.OTHER_UNIT_ID=OTHER_UNIT.OTHER_UNIT_ID");
                    sbSQL.Append(" INNER JOIN ENTITY ON ENTITY.ENTITY_ID=OTHER_UNIT.ENTITY_ID AND OTHER_UNIT.UNIT_TYPE='SU'");
                    sbSQL.Append(" INNER JOIN POINT_UNIT_DATA ON OTHER_UNIT.OTHER_UNIT_ID = POINT_UNIT_DATA.UNIT_ID and POINT_UNIT_DATA.UNIT_TYPE = OTHER_UNIT.UNIT_TYPE ");
                    sbSQL.Append(" UNION ");
                    if (sDBType == Constants.DB_SQLSRVR)
                    {
                        sbSQL.Append(" SELECT POLICY_X_UNIT.POLICY_UNIT_ROW_ID PolUnitRowId,LTRIM(RTRIM((ISNULL(ENTITY.FIRST_NAME,'') + ' '+ ISNULL(ENTITY.MIDDLE_NAME,'') +' '+ ISNULL(ENTITY.LAST_NAME,'')))) Unit ");
                    }
                    else if (sDBType == Constants.DB_ORACLE)
                    {
                        sbSQL.Append(" SELECT POLICY_X_UNIT.POLICY_UNIT_ROW_ID PolUnitRowId,LTRIM(RTRIM((nvl(ENTITY.FIRST_NAME,'') || ' '|| nvl(ENTITY.MIDDLE_NAME,'') ||' '|| nvl(ENTITY.LAST_NAME,'')))) Unit");
                    }

                    sbSQL.Append(" FROM POLICY_X_UNIT ");
                    sbSQL.Append(string.Format(" INNER JOIN CLAIM_X_INSUREDUNIT ON CLAIM_X_INSUREDUNIT.INSURED_UNIT_ID=POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='I' AND POLICY_X_UNIT.POLICY_ID = {0} AND CLAIM_X_INSUREDUNIT.CLAIM_ID={1} ", lPolicyId.ToString(), iClaimId.ToString()));
                    sbSQL.Append(" INNER JOIN INSURED_UNIT ON CLAIM_X_INSUREDUNIT.INSURED_UNIT_ID=INSURED_UNIT.INSURED_UNIT_ID");
                    sbSQL.Append(" INNER JOIN ENTITY ON ENTITY.ENTITY_ID=INSURED_UNIT.ENTITY_ID");
                }
                using DbReader objReader = DbFactory.GetDbReader(m_fda.Factory.Context.DbConn.ConnectionString, sbSQL.ToString());
                if (objReader != null)
                {
                    while (objReader.Read())
                    {
                        dynamic objUnitList = new ExpandoObject();
                        long lPolicyUnitRowId = Conversion.ConvertStrToLong(objReader.GetValue("POLICY_UNIT_ROW_ID").ToString());
                        string sUnit = objReader.GetString("Unit");
                        objUnitList.name = sUnit;
                        objUnitList.value = lPolicyUnitRowId;
                        objList.Add(objUnitList);
                    }
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FundManager.CheckUtility.Error", base.ClientId), p_objEx);
            }
        }

        public override void Init()
        { InitNew(); }

        public virtual void InitNew()
        {
            string sTypeName = Data != null && ClassName == "" ? Data.GetType().Name : ClassName;
            Data = m_PreInitHandler != null
                ? this.m_fda.Factory.GetDataModelObject(sTypeName, false, m_PreInitHandler) as DataObject
                : this.m_fda.Factory.GetDataModelObject(sTypeName, false) as DataObject;

            Data.FiringScriptFlag = 2;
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
                Nav.MoveFirst();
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
                Nav.MoveLast();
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
                Nav.MoveNext();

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
                Nav.MovePrevious();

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
            Nav.MoveTo(paramValue[0]);
            UpdateForm();
            return true;
        }

        public virtual void OnParentFormChanged()
        { }

        public virtual void OnUpdateObject()
        { }

        public void RenderEntityCategoryList(Entity objEntity)
        {
            int iTableId = 0;
            List<Codes> objList = new();
            SortedList objSortedList = new();
            foreach (EntityXCategory objEntityXCategory in objEntity.EntityXCategoryList)
            {
                objSortedList.Add(objEntity.Context.LocalCache.GetShortCode(objEntityXCategory.CodeId), objEntityXCategory);
            }

            for (int j = 0; j < objSortedList.Count; j++)
            {
                EntityXCategory objCategory = (EntityXCategory)objSortedList.GetByIndex(j);
                if (objCategory.CodeId > 0)
                {
                    Codes objCodes = new()
                    {
                        Id = objCategory.CodeId,
                        ShortCode = objEntity.Context.LocalCache.GetShortCode(objCategory.CodeId),
                        Desc = objEntity.Context.LocalCache.GetCodeDesc(objCategory.CodeId),
                    };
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

        public bool Save()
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
                {
                    if (m_DataChanged && Persistence != null)
                    {
                        Persistence.Save();
                        m_DataChanged = false;
                    }

                    ClearViewNodeChanges();
                    AfterSave();
                    AfterAction(CurrentAction);
                    UpdateForm();
                    m_DataChanged = false;
                    UpdateRecentRecords();
                }
                else
                {
                    switch (ClassName.ToUpper().Trim())
                    {
                        case "FUNDSAUTOBATCH":
                        case "FUNDS":
                        case "POLICYENH":
                            UpdateFormCalledOnValidationFailureFunds = true;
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
                ProcessSaveException(e);
                return false;
            }
            CurrentAction = EnumFormActionType.None;
            return true;
        }

        private void ProcessSaveException(Exception e)
        {
            if (((DataRoot)(this.m_objData)).Context.ScriptValidationErrors.Count == 0) //Mits id : 27990 - Govind
                Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.Save.Exception", base.ClientId), BusinessAdaptorErrorType.Error);
            if (string.Compare(ClassName, "ADMTable", true) == 0)
            {
                foreach (System.Collections.DictionaryEntry objError in ((DataRoot)(this.m_objData)).Context.ScriptValidationErrors)
                    Errors.Add("ValidationScriptError", objError.Value.ToString(), BusinessAdaptorErrorType.Error);
            }
            else
            {
                foreach (System.Collections.DictionaryEntry objError in this.Data.Context.ScriptValidationErrors)
                    Errors.Add("ValidationScriptError", objError.Value.ToString(), BusinessAdaptorErrorType.Error);
            }
            CurrentAction = EnumFormActionType.None;
        }

        internal virtual void UpdateRequestData()
        {

        }


        /// <summary>
        /// Updates the form.
        /// </summary>
        public override void UpdateForm()
        {
            bool bIsJurisViewAllowed = Adaptor.UserLogin.IsAllowedEx(m_SecurityId + JUR_OFFSET, RMO_VIEW);
            if (Data is Claim objClaim)
            {
                if (objClaim.LineOfBusCode != 243 && objClaim.LineOfBusCode != 844)
                    bIsJurisViewAllowed = false;
                if (string.Equals(this.RequestData.SysFormName, "nonocc", StringComparison.InvariantCultureIgnoreCase))
                {
                    bIsJurisViewAllowed = false;
                }
            }

            if (Data.GetType().GetProperty("Jurisdictionals") != null && bIsJurisViewAllowed)
            {
                ProcessJuris();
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

            foreach (System.Collections.DictionaryEntry objError in this.Data.Context.ScriptWarningErrors)
            {
                Errors.Add("WarningScriptError", objError.Value.ToString(), BusinessAdaptorErrorType.Warning);
            }

            AlwaysValidateAddress();
        }

        private void ProcessJuris()
        {
            Jurisdictionals objJur = (Data.GetProperty("Jurisdictionals", Array.Empty<object>()) as Jurisdictionals);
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

        private void AlwaysValidateAddress()
        {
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
                    bool alwaysValidateAddress = this.Adaptor.Factory.Context.LocalCache.AlwaysValidateAddress();
                    base.ResetSysExData("validateAddress", alwaysValidateAddress);
                    break;

                case "claimgc":
                case "claimwc":
                case "claimhc":
                case "claimva":
                case "claimlc":
                case "claimpc":
                case "claimdi":
                    if (!Data.Context.InternalSettings.SysSettings.UseAdjusterTrackingHistory)
                    {
                        base.AddKillNode("adjusterHistory");
                    }
                    break;

                case "adjuster":
                    if (!Data.Context.InternalSettings.SysSettings.UseAdjusterTrackingHistory)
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
            m_DataChanged = m_DataChanged || Data.AnyDataChanged;
            Data.DataChanged = m_DataChanged;
        }

        public override bool Validate()
        {
            bool bCancel = false;
            bool bRet = true;
            try
            {
                if (m_DataChanged)
                {
                    OnValidate(ref bCancel);
                    bRet = !bCancel;

                    if (Data.GetType().GetProperty("Supplementals") != null)
                        bRet &= ValidateSupplementals();

                    if (this.Data.ByPassScriptEditor && Persistence != null)
                    {
                        bRet &= Persistence.Validate();
                        foreach (System.Collections.DictionaryEntry objError in this.Data.Context.ScriptValidationErrors)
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
        /// <param name="iOwnEditSecurityID">security Id</param>
        protected void AdjusterPermissionChecksEntityEdit(int iOwnEditSecurityID)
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
                string SQL = $"SELECT * FROM ENTITY WHERE ENTITY_ID = {objEvent.DeptEid}";
                using DbReader objReader = objEvent.Context.DbConnLookup.ExecuteReader(SQL);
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

        /// <summary>
        /// Function checks the security permission to Entry/Edit of entity fields.
        /// If no permssion than entity fields are diabled for editing
        /// </summary>
        /// <param name="iOwnEditSecurityID">security. Id</param>
        protected void QuotationPermissionChecksEntityEdit(int iOwnEditSecurityID)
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

        protected bool ValidateSupplementals()
        {
            bool ret = true;
            try
            {
                SupplementalFieldTypes fieldType;
                Supplementals objSupps = null;
                if (m_objData.GetType().GetProperty("Supplementals") != null)
                    objSupps = (Data.GetProperty("Supplementals") as Supplementals);

                if (objSupps == null)
                {
                    return true;
                }

                if (objSupps.IsAnyRequired)
                {
                    foreach (SupplementalField objSuppField in objSupps as IEnumerable)
                    {
                        fieldType = objSuppField.FieldType;
                        if (!objSuppField.Required ||
                            fieldType == SupplementalFieldTypes.SuppTypePrimaryKey ||
                            fieldType == SupplementalFieldTypes.SuppTypeSecondaryKey || !objSuppField.Visible)
                        {
                            continue;
                        }

                        bool isError = CheckSuppType(fieldType, objSuppField);
                        if (isError)
                        {
                            this.Adaptor.m_err.Add("Validation Error", String.Format(Globalization.GetString("FormDataAdaptor.ScreenBase.ValidateSupplementals.RequiredSupplementalField", base.ClientId), objSuppField.Caption), BusinessAdaptorErrorType.Error);
                            ret = false;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.ValidateSupplementals.Exception", base.ClientId), BusinessAdaptorErrorType.Error);
            }
            return ret;
        }

        private static bool CheckSuppType(SupplementalFieldTypes fieldType, SupplementalField objSuppField)
        {
            bool isError = false;
            switch (fieldType)// JP 12/1/2003   Didn't handle entity supps
            {
                case SupplementalFieldTypes.SuppTypeClaimLookup:
                case SupplementalFieldTypes.SuppTypeCode:
                case SupplementalFieldTypes.SuppTypeEntity:
                case SupplementalFieldTypes.SuppTypeEventLookup:
                case SupplementalFieldTypes.SuppTypeVehicleLookup:
                case SupplementalFieldTypes.SuppTypeCurrency:
                    isError = ($"{objSuppField.Value}" == "" || $"{objSuppField.Value}" == "0");
                    break;
                case SupplementalFieldTypes.SuppTypeProgressNoteIC:
                case SupplementalFieldTypes.SuppTypeMultiEntityIC:
                case SupplementalFieldTypes.SuppTypeAttachmentIC:
                    isError = false;
                    break;
                default:
                    if (objSuppField.IsMultiValue || objSuppField.IsUserLookup)
                        isError = (objSuppField.Values.Count == 0);
                    else if ($"{objSuppField.Value}" == "")
                        isError = true;
                    break;
            }

            return isError;
        }

        /// <summary>
        /// Gets the type of the filtered list for claim.
        /// </summary>
        /// <param name="codeId">The code identifier.</param>
        /// <returns></returns>
        protected bool GetFilteredListForClaimType(int codeId)
        {
            try
            {
                string sQuery = string.Format("SELECT ROW_ID FROM CODE_X_CODE WHERE  CODE1 = {0} AND CODE2 = {1} AND DELETED_FLAG = 0", (Data as Claim).ClaimTypeCode, codeId);
                using DbReader objRdr = DbFactory.GetDbReader(this.Data.Context.RMDatabase.ConnectionString, sQuery);
                if (objRdr.Read())
                {
                    return true;
                }

                return false;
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
                this.RequestData.SysExData.TryGetMember("EntityXCategoryList", out object tempobj);
                string sEntityCategoryList = "";
                var dbCategoryIds = objEntity.EntityXCategoryList.Cast<EntityXCategory>().Select(x => x.CodeId).ToList();
                if (tempobj is JArray)
                {
                    var uiCategoryList = (tempobj as JArray).Select(x => (int)x["id"]).ToList();
                    var removedlist = dbCategoryIds.FindAll(x => !uiCategoryList.Contains(x));
                    removedlist.ForEach(x => { objEntity.EntityXCategoryList.Remove(x); });
                    sEntityCategoryList = string.Join(" ", uiCategoryList.ToList());
                }
                objEntity.UpdateEntityCategory((objEntity as IDataModel), sEntityCategoryList.Trim());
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
            try
            {
                StringBuilder sbSQL = new();
                string sDBType = base.Adaptor.Factory.Context.DbConn.DatabaseType.ToString();
                if (sDBType == Constants.DB_SQLSRVR)
                {
                    sbSQL.Append("SELECT ISNULL(VEHICLE.VEH_DESC, VEHICLE.VIN) Unit");
                }
                else if (sDBType == Constants.DB_ORACLE)
                {
                    sbSQL.Append("SELECT nvl(VEHICLE.VEH_DESC,VEHICLE.VIN) Unit");
                }
                sbSQL.Append(" FROM POLICY_X_UNIT");
                sbSQL.Append(" INNER JOIN VEHICLE ON VEHICLE.UNIT_ID = POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE = 'V' AND POLICY_X_UNIT.POLICY_ID= " + lPolicyId.ToString() + " AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString());
                sbSQL.Append(" INNER JOIN POLICY_X_CVG_TYPE ON POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID = POLICY_X_UNIT.POLICY_UNIT_ROW_ID AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString());
                sbSQL.Append("   INNER JOIN COVERAGE_X_LOSS ON COVERAGE_X_LOSS.POLCVG_ROW_ID = POLICY_X_CVG_TYPE.POLCVG_ROW_ID  AND COVERAGE_X_LOSS.POLCVG_ROW_ID =" + lUnitCvgRowId.ToString());
                sbSQL.Append(" INNER JOIN RESERVE_CURRENT ON RESERVE_CURRENT.POLCVG_LOSS_ROW_ID = COVERAGE_X_LOSS.CVG_LOSS_ROW_ID ");
                sbSQL.Append(" UNION");
                sbSQL.Append(" SELECT PROPERTY_UNIT.PIN Unit");
                sbSQL.Append(" FROM POLICY_X_UNIT");
                sbSQL.Append(" INNER JOIN PROPERTY_UNIT ON PROPERTY_UNIT.PROPERTY_ID = POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='P' AND POLICY_X_UNIT.POLICY_ID= " + lPolicyId.ToString() + " AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString());
                sbSQL.Append(" INNER JOIN POLICY_X_CVG_TYPE ON POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID = POLICY_X_UNIT.POLICY_UNIT_ROW_ID AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString());
                sbSQL.Append("   INNER JOIN COVERAGE_X_LOSS ON COVERAGE_X_LOSS.POLCVG_ROW_ID = POLICY_X_CVG_TYPE.POLCVG_ROW_ID  AND COVERAGE_X_LOSS.POLCVG_ROW_ID =" + lUnitCvgRowId.ToString());
                sbSQL.Append(" INNER JOIN RESERVE_CURRENT ON RESERVE_CURRENT.POLCVG_LOSS_ROW_ID = COVERAGE_X_LOSS.CVG_LOSS_ROW_ID ");
                sbSQL.Append(" UNION");
                sbSQL.Append(" SELECT  SITE_UNIT.NAME Unit");
                sbSQL.Append(" FROM POLICY_X_UNIT ");
                sbSQL.Append(" INNER JOIN SITE_UNIT ON SITE_UNIT.SITE_ID=POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='S' AND POLICY_X_UNIT.POLICY_ID= " + lPolicyId.ToString() + " AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString());
                sbSQL.Append(" INNER JOIN POLICY_X_CVG_TYPE ON POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID = POLICY_X_UNIT.POLICY_UNIT_ROW_ID AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString());
                sbSQL.Append("   INNER JOIN COVERAGE_X_LOSS ON COVERAGE_X_LOSS.POLCVG_ROW_ID = POLICY_X_CVG_TYPE.POLCVG_ROW_ID  AND COVERAGE_X_LOSS.POLCVG_ROW_ID =" + lUnitCvgRowId.ToString());
                sbSQL.Append(" INNER JOIN RESERVE_CURRENT ON RESERVE_CURRENT.POLCVG_LOSS_ROW_ID = COVERAGE_X_LOSS.CVG_LOSS_ROW_ID ");
                sbSQL.Append(" UNION");
                if (sDBType == Constants.DB_SQLSRVR)
                    sbSQL.Append(" SELECT POINT_UNIT_DATA.STAT_UNIT_NUMBER + ' - ' + ISNULL(ENTITY.REFERENCE_NUMBER,LTRIM(RTRIM((ISNULL(ENTITY.FIRST_NAME,'') + ' '+ ISNULL(ENTITY.MIDDLE_NAME,'') +' '+ ISNULL(ENTITY.LAST_NAME,''))))) Unit");
                else if (sDBType == Constants.DB_ORACLE)
                    sbSQL.Append(" SELECT POINT_UNIT_DATA.STAT_UNIT_NUMBER || ' - ' || nvl(ENTITY.REFERENCE_NUMBER,LTRIM(RTRIM((nvl(ENTITY.FIRST_NAME,'') || ' '|| nvl(ENTITY.MIDDLE_NAME,'') ||' '|| nvl(ENTITY.LAST_NAME,''))))) Unit");
                sbSQL.Append(" FROM POLICY_X_UNIT ");
                sbSQL.Append(" INNER JOIN OTHER_UNIT ON OTHER_UNIT.OTHER_UNIT_ID=POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='SU' AND POLICY_X_UNIT.POLICY_ID= " + lPolicyId.ToString() + " AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString());
                sbSQL.Append(" INNER JOIN ENTITY ON ENTITY.ENTITY_ID=OTHER_UNIT.ENTITY_ID AND OTHER_UNIT.UNIT_TYPE='SU'");
                sbSQL.Append(" LEFT OUTER JOIN POINT_UNIT_DATA ON OTHER_UNIT.OTHER_UNIT_ID = POINT_UNIT_DATA.UNIT_ID AND OTHER_UNIT.UNIT_TYPE = 'SU'");
                sbSQL.Append(" INNER JOIN POLICY_X_CVG_TYPE ON POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID = POLICY_X_UNIT.POLICY_UNIT_ROW_ID AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString());
                sbSQL.Append(" INNER JOIN COVERAGE_X_LOSS ON COVERAGE_X_LOSS.POLCVG_ROW_ID = POLICY_X_CVG_TYPE.POLCVG_ROW_ID  AND COVERAGE_X_LOSS.POLCVG_ROW_ID =" + lUnitCvgRowId.ToString());
                sbSQL.Append(" INNER JOIN RESERVE_CURRENT ON RESERVE_CURRENT.POLCVG_LOSS_ROW_ID = COVERAGE_X_LOSS.CVG_LOSS_ROW_ID ");
                sbSQL.Append(" UNION");
                if (sDBType == Constants.DB_SQLSRVR)
                    sbSQL.Append(" SELECT LTRIM(RTRIM((ISNULL(ENTITY.FIRST_NAME,'') + ' '+ ISNULL(ENTITY.MIDDLE_NAME,'') +' '+ ISNULL(ENTITY.LAST_NAME,'')))) Unit");
                else if (sDBType == Constants.DB_ORACLE)
                    sbSQL.Append(" SELECT LTRIM(RTRIM((nvl(ENTITY.FIRST_NAME,'') || ' '|| nvl(ENTITY.MIDDLE_NAME,'') ||' '|| nvl(ENTITY.LAST_NAME,'')))) Unit");
                sbSQL.Append(" FROM POLICY_X_UNIT ");
                sbSQL.Append(" INNER JOIN INSURED_UNIT ON INSURED_UNIT.INSURED_UNIT_ID=POLICY_X_UNIT.UNIT_ID AND POLICY_X_UNIT.UNIT_TYPE='I' AND POLICY_X_UNIT.POLICY_ID= " + lPolicyId.ToString() + " AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString());
                sbSQL.Append(" INNER JOIN ENTITY ON ENTITY.ENTITY_ID=INSURED_UNIT.ENTITY_ID");
                sbSQL.Append(" INNER JOIN POLICY_X_CVG_TYPE ON POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID = POLICY_X_UNIT.POLICY_UNIT_ROW_ID AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + lPolicyUnitRowId.ToString() + " AND POLICY_X_CVG_TYPE.POLCVG_ROW_ID=" + lUnitCvgRowId.ToString());
                using DbReader objReader = DbFactory.GetDbReader(m_sConnectionString, sbSQL.ToString());
                if (objReader != null)
                {
                    while (objReader.Read())
                    {
                        sUnit = Conversion.ConvertObjToStr(objReader.GetValue("Unit"));
                    }
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FundManager.CheckUtility.Error", ClientId), p_objEx);
            }
            return sUnit;
        }
    }
}