namespace Claims.Infrastructure
{
    using Claims.Db;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Common.Financials;
    using Claims.DataModel;
    using Claims.ExceptionTypes;
    using Claims.Security.RMApp;
    using Claims.Settings;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml;
    using System.Collections.Specialized;
    using Claims.Shared.Business.PolicyInterface;
    using System.Xml.Linq;
    using System.Xml.XPath;
    using System.Data;
    using Claims.Security;
    using System.Linq;
    using Microsoft.Practices.EnterpriseLibrary.Common.Utility;

    public class ClaimGCForm : DataEntryFormBase
    {
        /// <summary>
        /// The clas s_ name
        /// </summary>
        const string CLASS_NAME = "Claim";

        /// <summary>
        /// The RMB_ClaimActLog_GC
        /// </summary>
        private const int RMB_ClaimActLog_GC = 189;

        /// <summary>
        /// The arr policies deleted
        /// </summary>
        private readonly ArrayList arrPoliciesDeleted = new();

        /// <summary>
        /// The object limits
        /// </summary>
        private readonly UserLoginLimits objLimits;

        /// <summary>
        /// The b close diaries
        /// </summary>
        private bool bCloseDiaries = false;

        /// <summary>
        /// The b is new
        /// </summary>
        private bool bIsNew = false;

        /// <summary>
        /// The b trigger letter
        /// </summary>
        private bool bTriggerLetter = false;

        /// <summary>
        /// The h set policies added
        /// </summary>
        HashSet<int> hSetPoliciesAdded = null;

        /// <summary>
        /// The i claim identifier
        /// </summary>
        int iClaimId = 0;

        /// <summary>
        /// The m_ claim limit filter
        /// </summary>
        string m_ClaimLimitFilter = string.Empty;

        /// <summary>
        /// The m_ lob
        /// </summary>
        private int m_LOB;
        /// <summary>
        /// The m_obj financial data
        /// </summary>
        private FinancialData m_objFinancialData = null;
        /// <summary>
        /// The object lob settings
        /// </summary>
        private LobSettings objLobSettings = null;

        /// <summary>
        /// The object system settings
        /// </summary>
        private SysSettings objSysSettings = null;
        /// <summary>
        /// The s user close diary
        /// </summary>
        string sUserCloseDiary = "false";
        /// <summary>
        /// Initializes a new instance of the <see cref="ClaimGCForm"/> class.
        /// </summary>
        /// <param name="fda">The fda.</param>
        public ClaimGCForm(FormDataAdaptor fda)
            : base(fda)
        {
            base.ClassName = CLASS_NAME;
            m_LOB = fda.Factory.Context.LocalCache.GetCodeId("GC", "LINE_OF_BUSINESS");
            objLimits = new UserLoginLimits(Adaptor.UserLogin);
        }

        /// <summary>
        /// Gets the object claim.
        /// </summary>
        /// <value>
        /// The object claim.
        /// </value>
        private Claim ClaimData
        {
            get
            {
                return Data as Claim;
            }
        }
        /// <summary>
        /// Gets a value indicating whether this instance has open diaries.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance has open diaries; otherwise, <c>false</c>.
        /// </value>
        private bool HasOpenDiaries
        {
            get
            {
                return CheckOpenDiaries();
            }
        }

        /// <summary>Adds the new.</summary>
        /// <returns>
        ///   <br />
        /// </returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException"></exception>
        public override bool AddNew()
        {
            try
            {
                bool bIsClaimGCEnabled = ClaimData.Context.InternalSettings.SysSettings.UseGCLOB;
                if (bIsClaimGCEnabled)
                {
                    base.AddNew();
                }
                else
                {
                    //base.LogSecurityError(FormBase.RMO_ACCESS); - May use this if decided in future.
                    Errors.Add(Globalization.GetString("PermissionFailure", base.ClientId), Globalization.GetString("Claim.AccessPermission.error", base.ClientId), BusinessAdaptorErrorType.Error);
                    return false;
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("Claim.GetUtilitySetting.error", base.ClientId), p_objException);
            }
            return true;
        }

        /// <summary>
        /// Afters the delete.
        /// </summary>
        public override void AfterDelete()
        {
            base.AfterDelete();
            if (iClaimId != 0)
            {
                ClaimData.Context.DbConnLookup.ExecuteNonQuery(string.Format(@"DELETE FROM COMMENTS_TEXT WHERE ATTACH_RECORDID = {0} AND ATTACH_TABLE = 'CLAIM'", iClaimId));
                DeleteClaimDeductiblesForDeletedClaim(iClaimId);
            }

            base.ResetSysExData("EventId", "0");
            ClaimData.EventId = 0;
        }

        /// <summary>
        /// Afters the save.
        /// </summary>
        public override void AfterSave()
        {
            string sAdjNotInList = string.Empty;
            string sTypeNotInList = string.Empty;
            base.AfterSave();
            ExecuteClaimLetters(ref sAdjNotInList, ref sTypeNotInList);
            CloseAllDiaries();
            CreateNotesForPolicy();
            string sDeletedPolicyIds = string.Empty;
            for (int i = 0; i < arrPoliciesDeleted.Count; i++)
            {
                sDeletedPolicyIds = string.Concat(sDeletedPolicyIds, string.IsNullOrEmpty(sDeletedPolicyIds) ? arrPoliciesDeleted[i] : string.Concat(",", arrPoliciesDeleted[i]));
            }

            if (!string.IsNullOrEmpty(sDeletedPolicyIds))
            {
                UpdateClaimUnitsForRemovedPolicy(ClaimData.ClaimId, sDeletedPolicyIds);
                UpdateClaimDeductiblesForRemovedPolicy(ClaimData.ClaimId, sDeletedPolicyIds);
            }

            if (hSetPoliciesAdded != null && hSetPoliciesAdded.Count > 0)
            {
                UpdateClaimDeductiblesForAddedPolicy(ClaimData.ClaimId);
            }
        }

        /// <summary>
        /// Befores the delete.
        /// </summary>
        /// <param name="Cancel">if set to <c>true</c> [cancel].</param>
        public override void BeforeDelete(ref bool Cancel)
        {
            iClaimId = ClaimData.ClaimId;
        }

        /// <summary>
        /// Befores the save.
        /// </summary>
        /// <param name="Cancel">if set to <c>true</c> [cancel].</param>
        public override void BeforeSave(ref bool Cancel)
        {
            Event objEvent = (ClaimData.Parent as Event);
            base.BeforeSave(ref Cancel);
            int iNumPolicy = 0;
            bool bFlag = false;
            Dictionary<string, object> sqlParameters = new()
        {
            { "ClaimId", ClaimData.ClaimId },
            { "EventId", objEvent.EventId },
        };
            if ((ClaimData.IsNew) && (objEvent.EventId == 0) && (!ClaimData.Context.RMUser.IsAllowedEx(Security.UserPermissions.RMB_EV, FormBase.RMO_CREATE)))
            {
                Errors.Add(Globalization.GetString("SaveError", base.ClientId), String.Format(Globalization.GetString("Claim.EventNoCreatePermission", base.ClientId)), BusinessAdaptorErrorType.Warning);
                Cancel = true;
                return;
            }

            SetClaimCloseDate();
            bFlag = CheckClaimPolicyCount(bFlag);

            if (IsDuplicate())
            {
                Errors.Add(Globalization.GetString("SaveError", base.ClientId), String.Format(Globalization.GetString("Save.Claim.UserLimitFailed", base.ClientId), Cache.GetCodeDesc(ClaimData.ClaimTypeCode, base.Adaptor.UserLogin.objUser.NlsCode), Cache.GetCodeDesc(ClaimData.ClaimStatusCode, base.Adaptor.UserLogin.objUser.NlsCode)), BusinessAdaptorErrorType.Error);
                Cancel = true;
                return;
            }

            Cancel = CheckModuleSecurity(Cancel, objEvent, sqlParameters);
            if (Cancel)
            {
                return;
            }

            //Default the Time of Event & Time Reported
            SetDefaultTime(objEvent);
            int bClosedCodeId = ClaimData.Context.LocalCache.GetCodeId("C", "Status");
            bCloseDiaries = (ClaimData.Context.LocalCache.GetRelatedCodeId(ClaimData.ClaimStatusCode) == bClosedCodeId);
            ShouldTriggerLetters(objEvent, sqlParameters);

            //Duplicate Claim Check
            if ((ClaimData.IsNew || (!ClaimData.IsNew && bFlag && objLobSettings.DupPayCriteria == 4)) && IsDupeClaim())
            {
                Errors.Add(Globalization.GetString("SaveError", base.ClientId), String.Format(Globalization.GetString("Save.DuplicateClaimNumberWarning", base.ClientId)), BusinessAdaptorErrorType.IgnoreErrorMessage);
                Cancel = true;
                return;
            }

            base.ResetSysExData("dupeoverride", string.Empty);
            int iPolicyId = 0;
            ValidatePolicy();
            SetPolicyId(ref iNumPolicy, ref iPolicyId);
            base.ResetSysExData("CheckPolicyValidation", "false");
            base.CreateSysExData("NumOfPolicy", string.Empty);
            base.CreateSysExData("ShowPolicyPopUp", string.Empty);
            base.ResetSysExData("NumOfPolicy", iNumPolicy.ToString());
            sUserCloseDiary = base.GetSysExDataNodeText("CloseDiary");
            string sShowPolPopUp = string.IsNullOrEmpty(base.GetSysExDataNodeText("ShowPolicyPopUp")) ? "true" : string.Empty;
            base.ResetSysExData("ShowPolicyPopUp", sShowPolPopUp);
            if (!string.IsNullOrEmpty(base.GetSysExDataNodeText("DeleteAutoCheck")))
            {
                ClaimData.DeleteAutoChecks = Conversion.ConvertStrToBool(base.GetSysExDataNodeText("DeleteAutoCheck"));
            }

            if (ClaimData.ClaimNumber.Trim() != string.Empty)
            {
                Dictionary<string, string> dictParams = new();
                string sSQL = string.Format("SELECT CLAIM_ID FROM CLAIM WHERE CLAIM_NUMBER={0} AND CLAIM_ID <> {1}", "~CLAIMNUMBER~", "~CLAIMID~");
                dictParams.Add("CLAIMNUMBER", ClaimData.ClaimNumber);
                dictParams.Add("CLAIMID", ClaimData.ClaimId.ToString());
                using DbReader objReader = DbFactory.ExecuteReader(ClaimData.Context.DbConn.ConnectionString, sSQL, dictParams);
                if (objReader.Read())
                {
                    Errors.Add(Globalization.GetString("SaveError", base.ClientId), String.Format(Globalization.GetString("Save.DuplicateClaimNumberWarning", base.ClientId)), BusinessAdaptorErrorType.Error);
                    Cancel = true;
                    return;
                }
            }

            if (Adaptor.UserLogin.objRiskmasterDatabase.OrgSecFlag && Adaptor.UserLogin.objRiskmasterDatabase.ConfClaimFlag == -2 && ClaimData.Context.RMUser.IsAllowedEx(27000) && base.GetSysExDataNodeText("hidden_DataChanged") == "true")
            {
                ClaimData.ConfRecUsers(ClaimData, GetSysExDataNodeText("hdnselectedpermsusers"));
            }
        }

        public override void Init()
        {
            InitializeLOBAndSettings();
            InitializeParentId();
            InitializeClaimLimitFilter();
            base.CreateSysExData("openCatestrophy", "0");
            InitNew();
        }

        public override void InitNew()
        {
            base.InitNew();
            InitializeClaimData();
            InitializeFinancialData();
            CompareFinancialKeys();
        }

        /// <summary>
        /// Called when [update form].
        /// </summary>
        public override void OnUpdateForm()
        {
            base.OnUpdateForm();
            objSysSettings = ClaimData.Context.InternalSettings.SysSettings;
            base.AddKillNode("btnFinancials");
            base.CreateSysExData("ClaimLetterTmplId", "0");
            base.ResetSysExData("EventId", ClaimData.EventId.ToString());
            base.ResetSysExData("DownloadedEntitiesIds", "0");
            base.ResetSysExData("DownloadedVehicleIds", "0");
            base.ResetSysExData("DownloadedPropertyIds", "0");
            base.CreateSysExData("CheckPolicyValidation", string.Empty);
            base.ResetSysExData("hdnEditClaimEvtDate", ClaimData.Context.InternalSettings.SysSettings.EditclaimEvtDate.ToString());
            base.CreateSysExData("hdnselectedpermsusers");
            base.ResetSysExData("hdnselectedpermsusers", "0");
            base.CreateSysExData("hidden_DataChanged");
            base.ResetSysExData("hidden_DataChanged", "false");
            base.ResetSysExData("ReviewReason", "");
            base.ResetSysExData("ReviewDateChg", "");
            base.ResetSysExData("TypeReason", "");
            base.ResetSysExData("TypeDateChg", "");
            ModifyControls();
            base.ResetSysExData("LitigationListCount", ClaimData.LitigationList.Count);
            base.ResetSysExData("AllCodes", m_fda.Factory.Context.LocalCache.GetAllParentCodesForClosedClaims(241, m_fda.Factory.Context.RMDatabase.DataSourceId));
            SetSysExForCurrentAdjuster();
            Event objEvent = ClaimData.Parent as Event;
            object eventObj = new Application.Event();
            SetParent(objEvent);
            ProcessEventOnPremise(objEvent);

            string sNewClaim = base.GetSysExDataNodeText("NewClaim");
            if (CheckUserLimit(sNewClaim))
            {
                int iDirection = (int)this.CurrentAction;
                if (sNewClaim == "0" && iDirection != 9 && iDirection != 6)
                {
                    SetDirection(iDirection);
                }
                else
                {
                    base.ResetSysExData("NewClaim", "0");
                    Errors.Add(Globalization.GetString("LimitError", base.ClientId), string.Format(Globalization.GetString("Access.Claim.UserLimitFailed", base.ClientId), Cache.GetCodeDesc(ClaimData.ClaimTypeCode, base.Adaptor.UserLogin.objUser.NlsCode), Cache.GetCodeDesc(ClaimData.ClaimStatusCode, base.Adaptor.UserLogin.objUser.NlsCode)), BusinessAdaptorErrorType.SystemError);  //Aman ML Change
                    return;
                }
            }
            ProcessPolicyControls();
            KillClaimNodes();
            ResetSysExPolicyData();

            if (CheckClaimNumberEditPermission())
            {
                AddReadOnlyNode("claimnumber");
            }

            ProcessCueControls();
            CheckEventCreatePermission(objEvent);
            ProcessNewClaimsNodes(objEvent);
            ModifyClosedClaimNodes();
            ApplyFormTitle();

            if (base.m_CurrentAction != EnumFormActionType.Save)
            {
                base.ResetSysExData("dupeoverride", string.Empty);
            }

            base.CreateSysExData("StatusApprovedBy");
            base.CreateSysExData("StatusDateChg");
            base.CreateSysExData("StatusReason");
            base.CreateSysExData("ReviewDateChg");
            base.CreateSysExData("ReviewReason");
            base.CreateSysExData("systemcurdate", OverRideDate.ToString("yyyyMMdd"));
            base.CreateSysExData("BackdtClaimSetting", "1");
            if (!m_fda.UserLogin.IsAllowedEx(this.SecurityId, FormBase.RMO_GC_BKDATE_CLAIM_STATUS_HISTORY))
            {
                base.ResetSysExData("BackdtClaimSetting", "0");
            }

            base.ResetSysExData("DisplayBackButton", "true");
            base.ResetSysExData("CloseDiary", "false");
            base.CreateSysExData("TypeDateChg");
            base.CreateSysExData("TypeReason");
            base.ResetSysExData("ContainsOpenDiaries", HasOpenDiaries ? "true" : "false");
            base.ResetSysExData("DeleteAutoCheck", "false");
            base.ResetSysExData("ClaimStatusCode", ClaimData.ClaimStatusCode.ToString());
            string sSQL = "SELECT CLAIM_ID FROM FUNDS_AUTO WHERE CLAIM_ID = ~ClaimId~";
            Dictionary<string, object> sqlParameters = new()
        {
            { "ClaimId", ClaimData.ClaimId }
        };
            using (DbReader objReaderAutoChecks = DbFactory.ExecuteReader(ClaimData.Context.DbConn.ConnectionString, sSQL, sqlParameters))
            {
                base.ResetSysExData("ContainsAutoChecks", objReaderAutoChecks.Read().ToString().ToLower());
            }

            ProcessDiaryNodes();
            ProcessLSSNodes();

            if (ClaimData.Context.InternalSettings.SysSettings.UseInsuredClaimDept != -1)
            {
                base.AddKillNode("clm_insdepteid");
            }

            base.ResetSysExData("InsuredClaimDeptFlag", ClaimData.Context.InternalSettings.SysSettings.UseInsuredClaimDept.ToString());
            CreateSysExData("EventOnPremiseChecked", "false");
            bool isOhSet = false;

            StringBuilder strB = null;
            int iResCount = 0;
            int iResCurrCount = 0;
            if (ClaimData.Context.InternalSettings.SysSettings.UseMultiCurrency != 0)
            {
                iResCount = Convert.ToInt32(DbFactory.ExecuteScalar(ClaimData.Context.DbConn.ConnectionString, "SELECT COUNT(1) FROM FUNDS_AUTO WHERE CLAIM_ID=~ClaimId~", sqlParameters));
                iResCurrCount = Convert.ToInt32(DbFactory.ExecuteScalar(ClaimData.Context.DbConn.ConnectionString, "SELECT COUNT(1) FROM RESERVE_CURRENT WHERE CLAIM_ID=~ClaimId~", sqlParameters));
            }

            GetDepartmentHierarchy(objEvent, ref isOhSet, ref strB, iResCount);
            CreateSysExData("UseLegacyComments", Convert.ToString(ClaimData.Context.InternalSettings.SysSettings.UseLegacyComments));
            CreateSysExData("ClaimRptDateType", Convert.ToString(ClaimData.Context.InternalSettings.SysSettings.ClaimDateRptType));
            base.ResetSysExData("isAutoPopulateDpt", ClaimData.Context.InternalSettings.SysSettings.AutoPopulateDpt.ToString());
            ProcessPolicyRecordSummary();
            ProcessPointClaimEventSetting();
            GetFilteredListForClaimType();
            SetCurrencyType(iResCount, iResCurrCount);
            ResetSysExData("policybtn", (ClaimData.Context.InternalSettings.SysSettings.UsePolicyInterface && m_fda.UserLogin.IsAllowedEx(RMB_POLICY_SYSTEM_DOWNLOAD)).ToString().ToLower());
            ResetSysExData("noreqfieldsforpolsearch", (!ClaimData.Context.InternalSettings.SysSettings.NoReqFieldsForPolicySearch).ToString().ToLower());

            if (!ClaimData.Context.InternalSettings.SysSettings.UsePolicyInterface)
            {
                base.AddKillNode("btnOtherunitloss");
            }

            base.ModifyControlProperties("multipolicyid", "internalpolicysearch", (Conversion.ConvertStrToBool(ClaimData.Context.InternalSettings.SysSettings.FilterfinancialkeywithPolicyLOB.ToString()) && (!ClaimData.Context.InternalSettings.SysSettings.UsePolicyInterface || ClaimData.Context.InternalSettings.SysSettings.AllowPolicySearch)).ToString().ToLower());

            ReserveExistOnPolicy();
            IsPolicyFromStaging();
            SetNodeIfTransactionExists(sqlParameters);
            SetPolicyLobCodeRequired();
            SetCdtNode();
            SetCatastropheNodes();
            base.CreateSysExData("AddPolicyInsuredAsClaimant", string.Empty);
            base.ResetSysExData("AddNotesForExcludedDriver", string.Empty);
            SetImageRightNodes();
            base.ResetSysExData("updateflag", (ClaimData.Context.RMUser.IsAllowedEx(this.SecurityId, FormBase.RMO_UPDATE)).ToString().ToLower());
            ProcessNodes(objEvent);
            base.ResetSysExData("InternalCarrierPolicySystemId", CommonFunctions.GetInternalCarrierPolicySystem(ClaimData.Context.LocalCache.GetCodeId(CommonFunctions.GetPolicySystemTypeIndicatorText(Db.Constants.POLICY_SYSTEM_TYPE.RMA), "POLICY_SYSTEM_TYPE"), ClaimData.Context.DbConn.ConnectionString, base.ClientId).ToString());
            base.ResetSysExData("FilterfinancialkeywithPolicyLOB", Conversion.ConvertStrToBool(ClaimData.Context.InternalSettings.SysSettings.FilterPolicyBasedOnLOB.ToString()).ToString());
            SetGlobal360Nodes(sqlParameters);
            SetScopeNodes();
            SetDataForDownloadedPolicy(objEvent);
            SetDateReported();
            base.AddKillNode("eventexplorer");
            this.CheckExtraSecurity();
            base.AddKillChildNode("reservelisting");
            base.ResetSysExData("hdn_ClaimDate", ClaimData.DateOfClaim);
            base.ResetSysExData("hdn_EventDate", objEvent.DateOfEvent);
            MapDataModelToDto.PopulateModelObject(objEvent, ref eventObj, base.Adaptor.Factory, base.ClassName, this.HostEnvironment);
            base.ResetSysExData("Event", eventObj);

            base.ResetSysExData("OpenPremonitionInNewWindow", ClaimData.Context.InternalSettings.SysSettings.OpenPremonitionInNewWindow);
            base.ResetSysExData("Open360GlobalNetWin", ClaimData.Context.InternalSettings.SysSettings.Open360GlobalNetInSepWindow);
        }

        /// <summary>
        /// Called when [update object].
        /// </summary>
        public override void OnUpdateObject()
        {
            Event objEvent = (ClaimData.Parent as Event);
            if (!this.IsChildren)
            {
                Application.Event ojEvent1 = base.RequestData.SysExData.GetMember<Application.Event>("event") as Application.Event;
                if (ojEvent1 is not null)
                {
                    MapDtoToDataModel.PopulateDataModelObject(ojEvent1, objEvent, m_fda.Factory, HostEnvironment);
                }
            }

            base.OnUpdateObject();

            if (ClaimData.EventId != objEvent.EventId)
            {
                ClaimData.Parent = null;
                objEvent = (ClaimData.Parent as Event);
            }

            ProcessPolicies();

            ClaimData.StatusApprovedBy = base.GetSysExDataNodeText("StatusApprovedBy");
            ClaimData.StatusDateChg = base.GetSysExDataNodeText("StatusDateChg");
            ClaimData.StatusReason = base.GetSysExDataNodeText("StatusReason");
            ClaimData.ReviewReason = base.GetSysExDataNodeText("ReviewReason");
            ClaimData.ReviewDateChg = base.GetSysExDataNodeText("ReviewDateChg");
            ClaimData.TypeReason = base.GetSysExDataNodeText("TypeReason");
            ClaimData.TypeDateChg = base.GetSysExDataNodeText("TypeDateChg");
            if (base.GetSysExDataNodeText("EventOnPremiseChecked") == "true")
            {
                PopulateEventDetailLocation(objEvent);
                base.ResetSysExData("EventOnPremiseChecked", "false");
            }
            base.ResetSysExData("openCatestrophy", "1");
            this.bIsNew = ClaimData.IsNew;
        }

        /// <summary>
        /// Called when [validate].
        /// </summary>
        /// <param name="Cancel">if set to <c>true</c> [cancel].</param>
        public override void OnValidate(ref bool Cancel)
        {
            Event objEvent = (ClaimData.Parent as Event);
            if (!m_objFinancialData.FinancialKeyDefined)
            {
                Errors.Add(new RMAppException(Globalization.GetString("OnValidate.FinancialKeyNotSet", base.ClientId)), BusinessAdaptorErrorType.Error);
                Cancel = true;
                return;
            }
            if (ClaimData.FinancialData.FinancialKey.PolicyCvgRowId && ClaimData.PolicyLOBCode == 0)
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId),
                                       String.Format(Globalization.GetString("Validation.PolicyLOBMissing", base.ClientId)),
                                        BusinessAdaptorErrorType.Error);
            }
            ValidateClaimPolicies(objEvent);
            ValidateFinancialKey();
            CheckDuplicateEvent(objEvent);

            if (objEvent.DeptEid <= 0 && objEvent.Context.InternalSettings.SysSettings.AutoPopulateDpt == -1)
            {
                objEvent.DeptEid = objEvent.Context.InternalSettings.SysSettings.AutoFillDpteid;
            }

            GetTimeZoneTrackingDetails(objEvent, out int OrgTimeZoneLevel, out string sOrgLevelToday, out DateTime dtOrgLevelCurrentDateTime, out string sOrgLevelCurrentTime, out int iTimeZoneTracking, out string sTimeZone);
            ValidatePolicies();

            ValidateDates(objEvent, OrgTimeZoneLevel, sOrgLevelToday, dtOrgLevelCurrentDateTime, sOrgLevelCurrentTime, iTimeZoneTracking, sTimeZone);
            ValidateDepartment(objEvent);

            if ((ClaimData.ClaimPolicyList != null) && m_objFinancialData.FinancialKey.PolicyCvgRowId)
            {
                string sFailedPolicyNames = base.PolicyValidate();
                if (!string.IsNullOrEmpty(sFailedPolicyNames))
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), GetValidationFailedMessage(sFailedPolicyNames), BusinessAdaptorErrorType.Error);
                }
            }

            if (!ClaimData.FinancialData.FinancialKey.PolicyCvgRowId && ClaimData.PrimaryPolicy != null && ClaimData.PrimaryPolicy.ClientProgramID > 0 && ClaimData.ClientProgramID > 0 && ClaimData.ClientProgramID != ClaimData.PrimaryPolicy.ClientProgramID)
            {
                Errors.Add(Globalization.GetString("SaveError", base.ClientId), String.Format(Globalization.GetString("Save.ClaimClientProgramCheck", base.ClientId)), BusinessAdaptorErrorType.Error);
                Cancel = true;
                return;
            }

            if (bCloseDiaries)
            {
                string sContainsOpenDiariesOnFormOpen = GetSysExDataNodeText("ContainsOpenDiaries");
                if (sContainsOpenDiariesOnFormOpen == "false" && HasOpenDiaries)
                {
                    this.ResetSysExData("ContainsOpenDiaries", "true");
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), Globalization.GetString("Validation.DiariesWereOpening", base.ClientId), BusinessAdaptorErrorType.Error);
                }
            }

            Cancel = Errors.Count > 0;
        }

        protected override void UpdateRecentRecords()
        {
            CommonHelper.UpdateRecentRecords(this.Adaptor.ConnectionString
                , this.Adaptor.UserLogin.UserId.ToString()
                , "claim"
                , this.ClaimData.ClaimId
                , this.ClaimData.ClaimNumber, base.ClientId);
        }

        /// <summary>
        /// This method is used to check Add Claimant as Person Involved setting
        /// </summary>
        /// <param name="ClaimData">The object claim.</param>
        /// <returns></returns>
        private static bool AddClaimantasPersonInvolved(Claim ClaimData)
        {
            string sSql = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='ADD_CLAIMANT_PI'";
            using DbReader objReaderPISetting = ClaimData.Context.DbConn.ExecuteReader(sSql);
            return objReaderPISetting.Read() && objReaderPISetting.GetString(0).Equals("-1");
        }

        private static string BuildClaimLimitFilter(string[,] arr)
        {
            List<string> filters = new();

            for (int i = 0; i < arr.GetLength(0); i++)
            {
                string claimTypeCode = arr[i, 0];
                string claimStatusCode = arr[i, 1];

                if (claimTypeCode != "0" && claimStatusCode != "0")
                {
                    filters.Add($"NOT(CLAIM_TYPE_CODE = {claimTypeCode} AND CLAIM_STATUS_CODE = {claimStatusCode})");
                }
                else if (claimTypeCode != "0")
                {
                    filters.Add(claimTypeCode);
                }
                else if (claimStatusCode != "0")
                {
                    filters.Add($"CLAIM_STATUS_CODE NOT IN ({claimStatusCode})");
                }
            }

            return string.Join(" AND ", filters);
        }

        private static string GetPolicyFormat(Policy objPolicy, string sPolicies)
        {
            if (objPolicy.PolicyName != string.Empty)
            {
                sPolicies = string.IsNullOrEmpty(sPolicies) ? objPolicy.PolicyName : $"{sPolicies}~~{objPolicy.PolicyName}";
            }
            else
            {
                sPolicies = string.IsNullOrEmpty(sPolicies) ? $"{objPolicy.PolicySymbol}|{objPolicy.PolicyNumber}|{objPolicy.Module}" : $"{sPolicies} {objPolicy.PolicySymbol}|{objPolicy.PolicyNumber}|{objPolicy.Module}";
            }

            return sPolicies;
        }

        /// <summary>
        /// This method is to check whather the Claimant should be added or not
        /// </summary>
        /// <param name="sPolicySystemType">Type of the s policy system.</param>
        /// <param name="bAddAsClaimant">if set to <c>true</c> [b add as claimant].</param>
        /// <param name="sPolicyInsuredasClaimant">The s policy insuredas claimant.</param>
        /// <param name="ClaimDataXPol">The object claim x pol.</param>
        /// <returns></returns>
        private static bool IsClaimantAdd(string sPolicySystemType, bool bAddAsClaimant, string[] sPolicyInsuredasClaimant, ClaimXPolicy ClaimDataXPol)
        {
            if (bAddAsClaimant)
            {
                return bAddAsClaimant;
            }

            return (CommonFunctions.GetPolicySystemTypeIndicator(sPolicySystemType) == Constants.POLICY_SYSTEM_TYPE.POINT || CommonFunctions.GetPolicySystemTypeIndicator(sPolicySystemType) == Constants.POLICY_SYSTEM_TYPE.INTEGRAL) && sPolicyInsuredasClaimant != null && sPolicyInsuredasClaimant.Length > 0 && Array.IndexOf(sPolicyInsuredasClaimant, ClaimDataXPol.PolicyId.ToString()) > -1;
        }

        /// <summary>
        /// This method is used to check the Is person involved already exist or not.
        /// </summary>
        /// <param name="ClaimData">The object claim.</param>
        /// <param name="claimantEid">The claimant eid.</param>
        /// <returns></returns>
        private static bool IsPersonInvolvedExist(Claim ClaimData, string claimantEid)
        {
            string sSql = $"SELECT PI_ROW_ID FROM PERSON_INVOLVED WHERE PI_EID = {claimantEid} AND PARENT_TABLE_NAME= 'EVENT' AND PARENT_ROW_ID = {ClaimData.EventId}";
            using DbReader objReaderPI = ClaimData.Context.DbConn.ExecuteReader(sSql);
            return objReaderPI.Read();
        }

        private void AddAdjusterDiaryDetails(List<Tuple<int, string>> diarylist)
        {
            foreach (ClaimAdjuster objAdjuster in ClaimData.AdjusterList)
            {
                Tuple<int, string> diaryPair = Tuple.Create(objAdjuster.AdjRowId, "ADJUSTER");
                diarylist.Add(diaryPair);
            }
        }

        private void AddClaimantDiaryDetails(List<Tuple<int, string>> diarylist)
        {
            foreach (Claimant ClaimDataant in ClaimData.ClaimantList)
            {
                Tuple<int, string> diaryPair = Tuple.Create(ClaimDataant.ClaimantRowId, "CLAIMANT");
                diarylist.Add(diaryPair);
            }
        }

        private void AddClaimXLitigationDiaryDetails(List<Tuple<int, string>> diarylist)
        {
            foreach (ClaimXLitigation objLitigation in ClaimData.LitigationList)
            {
                Tuple<int, string> diaryPair = Tuple.Create(objLitigation.LitigationRowId, "LITIGATION");
                diarylist.Add(diaryPair);
            }
        }

        private void AddDefendantDiaryDetails(List<Tuple<int, string>> diarylist)
        {
            foreach (Defendant objDefendant in ClaimData.DefendantList)
            {
                Tuple<int, string> diaryPair = Tuple.Create(objDefendant.DefendantRowId, "DEFENDANT");
                diarylist.Add(diaryPair);
            }
        }

        /// <summary>
        /// Adds the external policy entities.
        /// </summary>
        private void AddExternalPolicyEntities()
        {
            PolicySystemInterface objpolicyInterface;
            objpolicyInterface = new PolicySystemInterface(ClaimData.Context.DbConnLookup.ConnectionString, ClientId, Configuration, ConnectionStrings);
            foreach (ClaimXPolicy ClaimDataXPolicy in ClaimData.ClaimPolicyList)
            {
                using Policy objPolicy = (Policy)ClaimData.Context.Factory.GetDataModelObject("Policy", false);
                objPolicy.MoveTo(ClaimDataXPolicy.PolicyId);
                int sPolicySystemCode = Conversion.CastToType<Int32>(objpolicyInterface.GetPolicySystemParamteres("POLICY_SYSTEM_CODE", objPolicy.PolicySystemId), out bool _);
                string sPolicySystemType = ClaimData.Context.LocalCache.GetShortCode(sPolicySystemCode);
                foreach (PolicyXUnit objPolicXUnit in objPolicy.PolicyXUnitList)
                {
                    if (string.Equals(objPolicXUnit.UnitType, "V", StringComparison.InvariantCultureIgnoreCase))
                    {
                        SaveVehicle(objPolicXUnit);
                    }
                    else if (string.Equals(objPolicXUnit.UnitType, "P", StringComparison.InvariantCultureIgnoreCase))
                    {
                        SavePropertyLoss(objPolicXUnit);
                    }
                    else if (string.Equals(objPolicXUnit.UnitType, "SU", StringComparison.InvariantCultureIgnoreCase))
                    {
                        SaveOtherUnit(objPolicXUnit);
                    }
                }

                foreach (PolicyXEntity objPolicyEntity in objPolicy.PolicyXEntityList)
                {
                    SaveClaimants(sPolicySystemType, ClaimData, objPolicyEntity.EntityId, objPolicyEntity.AddAsClaimant, null, null);
                    if (CommonFunctions.CheckPIRoleIncluded(objPolicy.Context.DbConn.ConnectionString, Globalization.PIParentComponent.POLICY.ToString(), objPolicyEntity.TypeCode))
                    {
                        bool ClaimantAdd = IsClaimantAdd(sPolicySystemType, objPolicyEntity.AddAsClaimant, null, null);
                        CreateSubTypeEntity(objPolicyEntity.EntityId.ToString(), objPolicyEntity.PolicyUnitRowid, objPolicyEntity.TypeCode, objPolicyEntity.PolicyId, ClaimantAdd);
                    }
                }
            }

            UpdateInsuredFlagForDuplicateClaimUnits(ClaimData.ClaimId.ToString());
        }

        /// <summary>
        /// Adds the external policy insureds.
        /// </summary>
        private void AddExternalPolicyInsureds()
        {
            string[] sPolicyInsuredasClaimant = base.GetSysExDataNodeText("AddPolicyInsuredAsClaimant").Split(',');
            string sPolicySystemType = string.Empty;
            PolicySystemInterface objpolicyInterface = new(ClaimData.Context.DbConnLookup.ConnectionString, ClientId, Configuration, ConnectionStrings);
            foreach (ClaimXPolicy ClaimDataXPol in ClaimData.ClaimPolicyList)
            {
                using Policy objPolicy = (Policy)ClaimData.Context.Factory.GetDataModelObject("Policy", false);
                objPolicy.MoveTo(ClaimDataXPol.PolicyId);
                int sPolicySystemCode = Conversion.CastToType<Int32>(objpolicyInterface.GetPolicySystemParamteres("POLICY_SYSTEM_CODE", objPolicy.PolicySystemId), out bool bSuccess);
                sPolicySystemType = ClaimData.Context.LocalCache.GetShortCode(sPolicySystemCode);
                if (objPolicy.PolicySystemId <= 0)
                {
                    continue;
                }

                string sSQL = "SELECT INSURED_EID,ADD_AS_CLAIMANT FROM POLICY_X_INSURED WHERE POLICY_ID= " + objPolicy.PolicyId;
                using DbReader oReader = DbFactory.GetDbReader(ClaimData.Context.DbConn.ConnectionString, sSQL);
                while (oReader.Read())
                {
                    int iInsuredId = Convert.ToInt32(oReader.GetValue("INSURED_EID"));
                    bool bAddAsClaimant = Conversion.CastToType<bool>(oReader.GetValue("ADD_AS_CLAIMANT").ToString(), out bSuccess);//using the generic overload to cast to bool
                    SaveClaimants(sPolicySystemType, ClaimData, iInsuredId, bAddAsClaimant, sPolicyInsuredasClaimant, ClaimDataXPol); //vsharma203; RMA-20754
                    if (CommonFunctions.CheckPIRoleIncluded(ClaimData.Context.DbConn.ConnectionString, Globalization.PIParentComponent.POLICY.ToString(), ClaimData.Context.LocalCache.GetTableId("POLICY_INSURED")))        //avipinsrivas start : Worked on JIRA - 13001 (Code_X_Code - Component to Role)
                    {
                        CreatePersonInvolvedEntities(iInsuredId, "O", 0, ClaimData.Context.LocalCache.GetTableId("POLICY_INSURED"), objPolicy.PolicyId); //Added iEntityRoleId for RMA:7909 by Payal-- Pgupta215 JIRA 11736  added policy
                        bool ClaimantAdd = IsClaimantAdd(sPolicySystemType, bAddAsClaimant, sPolicyInsuredasClaimant, ClaimDataXPol); //RMA-26771
                        if (ClaimantAdd && AddClaimantasPersonInvolved(ClaimData) && !IsPersonInvolvedExist(ClaimData, iInsuredId.ToString()))
                        {
                            CreatePersonInvolvedEntities(iInsuredId, "O", 0, ClaimData.Context.LocalCache.GetTableId("POLICY_INSURED"), objPolicy.PolicyId, "EVENT"); // Attached With Event Also
                        }
                    }
                }
            }
        }

        private void AddFundsDiaryDetails(List<Tuple<int, string>> diarylist)
        {
            string query = "SELECT TRANS_ID FROM FUNDS WHERE CLAIM_ID=" + ClaimData.ClaimId;
            using DbReader objReader = DbFactory.GetDbReader(ClaimData.Context.DbConn.ConnectionString, query);
            while (objReader.Read())
            {
                Tuple<int, string> diaryPair = Tuple.Create(objReader.GetInt("TRANS_ID"), "FUNDS");
                diarylist.Add(diaryPair);
            }
        }

        /// <summary>
        /// Applies the form title.
        /// </summary>
        private void ApplyFormTitle()
        {
            string sCaption = string.Empty;
            string sTmp = string.Empty;
            string sDiaryMessage = string.Empty;
            Event objEvent = (ClaimData.Parent as Event);
            if (!ClaimData.IsNew || ClaimData.PrimaryClaimant.ClaimantRowId != 0)
            {
                int captionLevel = objLobSettings.CaptionLevel != 0 ? objLobSettings.CaptionLevel : 1006;

                if (captionLevel < 1005 || captionLevel > 1012)
                {
                    captionLevel = 0;
                }

                if (captionLevel != 1012)
                {
                    sCaption = ClaimData.Context.InternalSettings.CacheFunctions.GetOrgParent(objEvent.DeptEid, captionLevel, 0, ref captionLevel);//captionLevel discarded
                }
                else
                {
                    ClaimData.Context.InternalSettings.CacheFunctions.GetOrgInfo(objEvent.DeptEid, ref sCaption, ref sTmp);
                    sCaption += " - " + sTmp;
                }

                sCaption = sCaption[..Math.Min(sCaption.Length, 25)];

                if (ClaimData.EventId != 0 && ClaimData.PrimaryClaimant != null && ClaimData.PrimaryClaimant.ClaimantEntity != null)
                {
                    sCaption = $"[{ClaimData.ClaimNumber} * {sCaption} * {ClaimData.PrimaryClaimant.ClaimantEntity.GetLastFirstName()}]";
                    sDiaryMessage = ClaimData.PrimaryClaimant.ClaimantEntity.GetLastFirstName();
                }
                else
                {
                    sCaption = $"[{ClaimData.ClaimNumber} * {sCaption} * - ]";
                    sDiaryMessage = string.Empty;
                }
            }

            if (ClaimData.IsNew)
            {
                sCaption = string.Empty;
            }

            base.ResetSysExData("SubTitle", sCaption);
            base.ModifyControlProperties("formsubtitle", "title", sCaption);
            base.ResetSysExData("DiaryMessage", sDiaryMessage);
            base.ResetSysExData("ClaimNumber", ClaimData.ClaimNumber);
        }

        /// <summary>
        /// Automatics the fill policy.
        /// </summary>
        /// <param name="p_iPolicyId">The p_i policy identifier.</param>
        /// <param name="p_iNumPolicy">The p_i number policy.</param>
        private void AutoFillPolicy(ref int p_iPolicyId, ref int p_iNumPolicy)
        {
            string sSQL = CreateSqlForSelectingPolicy(p_iPolicyId, false);
            using DataSet objDataSet = DbFactory.GetDataSet(ClaimData.Context.DbConn.ConnectionString, sSQL, base.ClientId);
            DataRow[] objRow = objDataSet.Tables[0].Select();
            p_iNumPolicy = objDataSet.Tables[0].Rows.Count;
            if (p_iNumPolicy != 0)
            {
                p_iPolicyId = Convert.ToInt32(objRow[0]["POLICY_ID"]);
            }
        }

        private bool CheckClaimNumberEditPermission()
        {
            return (ClaimData.IsNew && !ClaimData.Context.RMUser.IsAllowedEx(this.SecurityId, RMO_CLAIM_NUMBER_ALLOW_ENTRY)) || (!ClaimData.IsNew && !ClaimData.Context.RMUser.IsAllowedEx(this.SecurityId, RMO_CLAIM_NUMBER_ALLOW_EDIT));
        }

        private bool CheckClaimPolicyCount(bool bFlag)
        {
            Dictionary<string, object> sqlParametersPolicy = new();
            foreach (ClaimXPolicy ClaimDataXPolicy in ClaimData.ClaimPolicyList)
            {
                if (ClaimDataXPolicy.PolicyId == 0)
                {
                    break;
                }

                sqlParametersPolicy.Add("PolicyId", ClaimDataXPolicy.PolicyId);
                sqlParametersPolicy.Add("ClaimId", ClaimData.ClaimId);
                int iprevClaimPolicyCount = Convert.ToInt32(DbFactory.ExecuteScalar(ClaimData.Context.DbConnLookup.ConnectionString, "SELECT COUNT(CLAIM_X_POLICY.ROW_ID) FROM CLAIM , CLAIM_X_POLICY WHERE CLAIM_X_POLICY.CLAIM_ID = CLAIM.CLAIM_ID AND CLAIM.CLAIM_ID=~ClaimId~ AND CLAIM_X_POLICY.POLICY_ID = ~PolicyId~", sqlParametersPolicy));
                sqlParametersPolicy.Clear();
                if (iprevClaimPolicyCount == 0)
                {
                    bFlag = true;
                    break;
                }
            }

            return bFlag;
        }

        private void CheckDuplicateEvent(Event objEvent)
        {
            if (!objEvent.EventNumber.Equals(string.Empty))
            {
                string query;
                Dictionary<string, string> dictParams = new();
                if (objEvent.EventId == 0)
                {
                    query = String.Format("SELECT EVENT_ID FROM EVENT WHERE EVENT_NUMBER = {0}", "~EVENTNUMBER~");
                    dictParams.Add("EVENTNUMBER", objEvent.EventNumber);
                }
                else
                {
                    query = String.Format("SELECT EVENT_ID FROM EVENT WHERE EVENT_NUMBER = {0} and EVENT_ID <> {1} ", "~EVENTNUMBER~", "~EVENTID~");
                    dictParams.Add("EVENTNUMBER", objEvent.EventNumber);
                    dictParams.Add("EVENTID", objEvent.EventId.ToString());
                }

                object oEvent = DbFactory.ExecuteScalar(objEvent.Context.DbConn.ConnectionString, query, dictParams);
                if (oEvent != null)
                {
                    int iEventId = Conversion.CastToType<int>(oEvent.ToString(), out bool _);
                    if (iEventId != 0)
                    {
                        Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Validation.EventAlreadyExists", base.ClientId), Configuration), objEvent.EventNumber.ToString()), BusinessAdaptorErrorType.Error);
                    }
                }
            }
        }

        private void CheckEventCreatePermission(Event objEvent)
        {
            if ((ClaimData.IsNew) && (objEvent.EventId == 0) && (!ClaimData.Context.RMUser.IsAllowedEx(Security.UserPermissions.RMB_EV, RMO_CREATE)))
            {
                base.AddReadOnlyNode("readOnlyPageExceptSupp");
                Errors.Add(Globalization.GetString("SaveError", base.ClientId), string.Format(Globalization.GetString("Claim.EventNoCreatePermission", base.ClientId)), BusinessAdaptorErrorType.Warning);
            }
        }

        private void CheckExtraSecurity()
        {
            if (!Conversion.ConvertStrToBool(Data.Context.InternalSettings.SysSettings.EnableVSS.ToString()))
            {
                base.AddKillChildNode("vssassignment");
            }
            if (!GetFilteredListForClaimType(Data.Context.LocalCache.GetCodeId("PL", "LOSS_COMPONENT")))
            {
                this.AddKillChildNode("propertyloss");
            }
            if (!GetFilteredListForClaimType(this.Data.Context.LocalCache.GetCodeId("LL", "LOSS_COMPONENT")))
            {
                this.AddKillChildNode("liabilityloss");
            }
            if (!GetFilteredListForClaimType(this.Data.Context.LocalCache.GetCodeId("VL", "LOSS_COMPONENT")))
            {
                this.AddKillChildNode("unit");
            }
            this.AddKillChildNode("insuredloss");
            if (!GetFilteredListForClaimType(this.Data.Context.LocalCache.GetCodeId("SUL", "LOSS_COMPONENT")))
            {
                this.AddKillChildNode("otherunitloss");
            }
            this.AddKillChildNode("siteloss");
        }

        private bool CheckModuleSecurity(bool cancel, Event objEvent, Dictionary<string, object> sqlParameters)
        {
            if (!base.ModuleSecurityEnabled)
            {
                return cancel;
            }
            SetEventNumber(objEvent, sqlParameters);
            SetClaimNumber(objEvent, sqlParameters);
            if (objEvent.EventId != 0 && objEvent.DeptEid != Convert.ToInt32(DbFactory.ExecuteScalar(objEvent.Context.DbConnLookup.ConnectionString, "SELECT DEPT_EID FROM EVENT WHERE EVENT_ID=~EventId~", sqlParameters)) && !m_fda.UserLogin.IsAllowedEx(this.SecurityId, FormBase.RMO_CLAIM_CHANGE_DEPARTMENT))
            {
                Errors.Add(Globalization.GetString("SaveError", base.ClientId), String.Format(Globalization.GetString("Save.DeptChangeFailed", base.ClientId)), BusinessAdaptorErrorType.Error);
                cancel = true;
            }

            if (!ClaimData.IsNew)
            {
                int prevCode = Convert.ToInt32(DbFactory.ExecuteScalar(objEvent.Context.DbConnLookup.ConnectionString, "SELECT CLAIM_STATUS_CODE FROM CLAIM WHERE CLAIM_ID=~ClaimId~", sqlParameters));
                int prevParent = ClaimData.Context.LocalCache.GetRelatedCodeId(prevCode);
                int curParent = ClaimData.Context.LocalCache.GetRelatedCodeId(ClaimData.ClaimStatusCode);

                if (prevParent != curParent)
                {
                    if (curParent == 8 && !m_fda.UserLogin.IsAllowedEx(this.SecurityId, FormBase.RMO_CLAIM_ALLOW_CLOSE))
                    {
                        Errors.Add(Globalization.GetString("SaveError", base.ClientId), String.Format(Globalization.GetString("Save.ClaimClosePermissionFailed", base.ClientId)), BusinessAdaptorErrorType.Error);
                        cancel = true;
                    }
                    else if (curParent == 9 && !m_fda.UserLogin.IsAllowedEx(this.SecurityId, FormBase.RMO_CLAIM_ALLOW_REOPEN))
                    {
                        Errors.Add(Globalization.GetString("SaveError", base.ClientId), String.Format(Globalization.GetString("Save.ClaimReOpenPermissionFailed", base.ClientId)), BusinessAdaptorErrorType.Error);
                        cancel = true;
                    }
                    else if (curParent == 8 && !m_fda.UserLogin.IsAllowedEx(this.SecurityId, FormBase.RMO_CLAIM_UPDATE_CLOSED))
                    {
                        Errors.Add(Globalization.GetString("SaveError", base.ClientId), String.Format(Globalization.GetString("Save.ClaimCloseUpdatePermissionFailed", base.ClientId)), BusinessAdaptorErrorType.Error);
                        cancel = true;
                    }
                }
            }

            return cancel;
        }

        private bool CheckOpenDiaries()
        {
            List<Tuple<int, string>> diarylist = new();
            bool _result = false;
            Dictionary<string, string> sqlParameters = new()
        {
            { "ClaimId", ClaimData.ClaimId.ToString() }
        };
            string sSQL = "SELECT COUNT(*) FROM WPA_DIARY_ENTRY WHERE STATUS_OPEN <> 0 AND ATTACH_RECORDID = ~ClaimId~ AND ATTACH_TABLE = 'CLAIM'";
            if (Convert.ToInt32(DbFactory.ExecuteScalar(ClaimData.Context.DbConn.ConnectionString, sSQL, sqlParameters)) > 0)
            {
                _result = true;
            }
            else if (objSysSettings.DeleteAllClaimDiaries != 0)
            {

                Tuple<int, string> diaryPair;
                AddAdjusterDiaryDetails(diarylist);
                AddClaimantDiaryDetails(diarylist);
                AddDefendantDiaryDetails(diarylist);
                AddClaimXLitigationDiaryDetails(diarylist);
                Event objEvent = (ClaimData.Parent as Event);
                foreach (PersonInvolved objPersons in objEvent.PiList)
                {
                    int piTypeCode = objPersons.PiTypeCode;
                    string sTable = string.Empty;
                    switch (ClaimData.Context.LocalCache.GetShortCode(piTypeCode))
                    {
                        case "E":
                            sTable = "PiEmployee";
                            break;
                        case "MED":
                            sTable = "PiMedicalStaff";
                            break;
                        case "O":
                            sTable = "PiOther";
                            break;
                        case "P":
                            sTable = "PiPatient";
                            break;
                        case "PHYS":
                            sTable = "PiPhysician";
                            break;
                        case "W":
                            sTable = "PiWitness";
                            break;
                    }

                    diaryPair = Tuple.Create(objPersons.PiRowId, sTable.ToUpper());
                    diarylist.Add(diaryPair);
                }

                AddFundsDiaryDetails(diarylist);
                sSQL = "SELECT AUTO_BATCH_ID FROM FUNDS_AUTO WHERE CLAIM_ID=" + ClaimData.ClaimId;
                using (DbReader objReader = DbFactory.GetDbReader(ClaimData.Context.DbConn.ConnectionString, sSQL))
                {
                    while (objReader.Read())
                    {
                        diaryPair = Tuple.Create(objReader.GetInt("AUTO_BATCH_ID"), "FUNDS_AUTO_BATCH");
                        diarylist.Add(diaryPair);
                    }
                }

                foreach (var pair in diarylist)
                {
                    int count = Convert.ToInt32(ClaimData.Context.DbConnLookup.ExecuteScalar(string.Format(@"SELECT COUNT(1) FROM WPA_DIARY_ENTRY  WHERE ATTACH_RECORDID = {0} AND ATTACH_TABLE = '{1}'  AND STATUS_OPEN != 0  ", pair.Item1, pair.Item2)));
                    if (count > 0)
                    {
                        _result = true;
                        break;
                    }
                }
            }

            return _result;
        }
        private bool CheckUserLimit(string sNewClaim)
        {
            return ClaimData.Context.InternalSettings.ColLobSettings[m_LOB].ClmAccLmtFlag && objLimits != null && (!ClaimData.IsNew && !objLimits.ClaimAccessAllowed(ClaimData.LineOfBusCode, ClaimData.ClaimTypeCode, ClaimData.ClaimStatusCode, ClaimData.Context.InternalSettings.ColLobSettings[m_LOB].ClmAccLmtUsrFlag) && sNewClaim != "1");
        }

        /// <summary>
        /// Closes all diaries.
        /// </summary>
        private void CloseAllDiaries()
        {
            List<Tuple<int, string>> diarylist = new();
            Tuple<int, string> diaryPair = null;
            if (bCloseDiaries && sUserCloseDiary == "true")
            {
                ClaimData.Context.DbConnLookup.ExecuteNonQuery(string.Format(@"UPDATE WPA_DIARY_ENTRY SET STATUS_OPEN = 0 , COMPLETE_DATE = {0} WHERE ATTACH_RECORDID = {1} AND ATTACH_TABLE = 'CLAIM' AND DIARY_STATUS = {2} ", Conversion.GetDate(this.OverRideDate.Date.ToShortDateString()), ClaimData.ClaimId, ClaimData.Context.LocalCache.GetCodeId("O", "DIARY_STATUS")));
                if (objSysSettings.DeleteAllClaimDiaries != 0)
                {
                    AddAdjusterDiaryDetails(diarylist);
                    AddClaimantDiaryDetails(diarylist);
                    AddDefendantDiaryDetails(diarylist);
                    AddClaimXLitigationDiaryDetails(diarylist);

                    Event objEvent = (ClaimData.Parent as Event);
                    foreach (PersonInvolved objPersons in objEvent.PiList)
                    {
                        int piTypeCode = objPersons.PiTypeCode;
                        string sTable = string.Empty;
                        switch (ClaimData.Context.LocalCache.GetShortCode(piTypeCode))
                        {
                            case "E":
                                sTable = "PiEmployee";
                                break;
                            case "MED":
                                sTable = "PiMedicalStaff";
                                break;
                            case "O":
                                sTable = "PiOther";
                                break;
                            case "P":
                                sTable = "PiPatient";
                                break;
                            case "PHYS":
                                sTable = "PiPhysician";
                                break;
                            case "W":
                                sTable = "PiWitness";
                                break;
                        }

                        diaryPair = Tuple.Create(objPersons.PiRowId, sTable.ToUpper());
                        diarylist.Add(diaryPair);
                    }

                    AddFundsDiaryDetails(diarylist);
                    string sSQL = "SELECT AUTO_BATCH_ID FROM FUNDS_AUTO WHERE CLAIM_ID=" + ClaimData.ClaimId;
                    using (DbReader objReader = DbFactory.GetDbReader(ClaimData.Context.DbConn.ConnectionString, sSQL))
                    {
                        while (objReader.Read())
                        {
                            diaryPair = Tuple.Create(objReader.GetInt("AUTO_BATCH_ID"), "FUNDS_AUTO_BATCH");
                            diarylist.Add(diaryPair);
                        }
                    }

                    diarylist.ForEach(pair =>
                    {
                        ClaimData.Context.DbConnLookup.ExecuteNonQuery(string.Format(@"UPDATE WPA_DIARY_ENTRY SET STATUS_OPEN = 0 , COMPLETE_DATE = {0} WHERE ATTACH_RECORDID = {1} AND ATTACH_TABLE = '{2}'  AND DIARY_STATUS = {3} ", Conversion.GetDate(OverRideDate.Date.ToShortDateString()), pair.Item1, pair.Item2, ClaimData.Context.LocalCache.GetCodeId("O", "DIARY_STATUS")));
                    });
                }
            }

            bCloseDiaries = false;
        }

        private void CompareFinancialKeys()
        {
            if ((this.RequestData.ViewModel as Application.Claim).ClaimId > 0)
            {
                FinancialData objFinancial = new(base.ClientId, base.Adaptor.ConnectionString);
                bool isFinancialKeyOnPolicy = Conversion.ConvertStrToBool(ClaimData.Context.InternalSettings.SysSettings.FilterfinancialkeywithPolicyLOB.ToString());
                string sSQL = "SELECT " + (isFinancialKeyOnPolicy ? "POLICY_LOB_CODE" : "CLAIM_TYPE_CODE") +
                              " FROM CLAIM WHERE CLAIM_ID=" + (this.RequestData.ViewModel as Application.Claim).ClaimId;
                int code = Conversion.ConvertObjToInt(ClaimData.Context.DbConn.ExecuteScalar(sSQL), this.ClientId);
                if ((isFinancialKeyOnPolicy ? ((Application.Claim)(this.RequestData.ViewModel)).PolicyLOBCode.Id : ((Application.Claim)(this.RequestData.ViewModel)).ClaimTypeCode.Id) != code)
                {
                    objFinancial.GetFinancialKeyFromPolicyLOB(code, ClaimData.Context.LocalCache.GetCodeId("GC", "LINE_OF_BUSINESS"));
                    bool bResult = m_objFinancialData.CompareReserveKeys(objFinancial.FinancialKey);
                    if (!bResult)
                    {
                        string errorMessage = isFinancialKeyOnPolicy
                            ? string.Format(Globalization.GetString("Validation.DifferentPolicyLOB", base.ClientId))
                            : Globalization.GetString("Validation.DifferentClaimType", base.ClientId);
                        throw new RMAppException(errorMessage);
                    }
                }
            }
        }

        /// <summary>
        /// Creates the claim notes for excluded driver.
        /// </summary>
        private void CreateClaimNotesForExcludedDriver()
        {
            string[] sPolicyIds = base.GetSysExDataNodeText("AddNotesForExcludedDriver").Split(',');
            PolicySystemInterface objPolicySysInterface = new(ClaimData.Context.DbConn.ConnectionString, base.ClientId, Configuration, ConnectionStrings);
            foreach (ClaimXPolicy ClaimDataXPolicy in ClaimData.ClaimPolicyList)
            {
                Policy objPolicy = (Policy)ClaimData.Context.Factory.GetDataModelObject("Policy", false);
                objPolicy.MoveTo(ClaimDataXPolicy.PolicyId);
                if (sPolicyIds.Length == 0 || Array.IndexOf(sPolicyIds, ClaimDataXPolicy.PolicyId.ToString()) <= -1)
                {
                    continue;
                }

                StringBuilder sDriverList = GetDriverList(objPolicySysInterface, objPolicy);

                if (sDriverList != null)
                {
                    ClaimProgressNote objNote = ClaimData.ProgressNoteList.AddNew();
                    objNote.Subject = "Excluded driver(s) on policy : " + objPolicy.PolicyName;
                    objNote.ClaimId = ClaimData.ClaimId;
                    objNote.EventId = ClaimData.EventId;
                    objNote.PolicyId = objPolicy.PolicyId;
                    string sClaimCommentCode = RMConfigurationManager.GetNameValueSectionSettings("PolicyInterface", ClaimData.Context.DbConn.ConnectionString, base.ClientId, this.Configuration)["NoteTypeCode"];
                    objNote.NoteTypeCode = Cache.GetCodeId(sClaimCommentCode, "NOTE_TYPE_CODE");
                    objNote.NoteMemo = "Excluded driver(s) : " + sDriverList.ToString();
                    objNote.NoteMemoCareTech = "Excluded driver(s) : " + sDriverList.ToString();
                    objNote.EnteredByName = "System";
                    objNote.DateCreated = Conversion.ToDbDate(this.OverRideDate);
                    objNote.DateEntered = Conversion.ToDbDate(this.OverRideDate);
                    objNote.TimeCreated = Conversion.GetTime(System.DateTime.Now.ToShortTimeString());
                    objNote.Save();
                }
            }
        }

        private void CreateNotesForPolicy()
        {
            if (m_objFinancialData.FinancialKey.PolicyCvgRowId)
            {
                AddExternalPolicyEntities();
                if (ClaimData.Context.InternalSettings.SysSettings.UsePolicyInterface)
                {
                    AddExternalPolicyInsureds();
                }

                NameValueCollection oCollection = RMConfigurationManager.GetNameValueSectionSettings("PolicyInterface", ClaimData.Context.DbConn.ConnectionString, base.ClientId, this.Configuration);
                if (oCollection != null)
                {
                    foreach (string key in oCollection)
                    {
                        if (key == "AddEnhNotesForExcludedDriver" && oCollection["AddEnhNotesForExcludedDriver"] != null && oCollection["AddEnhNotesForExcludedDriver"] == "Y")
                        {
                            CreateClaimNotesForExcludedDriver();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Creates the person involved entities.
        /// </summary>
        /// <param name="iEntityId">The i entity identifier.</param>
        /// <param name="sPiType">Type of the s pi.</param>
        /// <param name="iPolicyUnitRowId">The i policy unit row identifier.</param>
        /// <param name="iEntityRoleId">The i entity role identifier.</param>
        /// <param name="iPolicyId">The i policy identifier.</param>
        /// <param name="AttachedType">Type of the attached.</param>
        private void CreatePersonInvolvedEntities(int iEntityId, string sPiType, int iPolicyUnitRowId, int iEntityRoleId, int iPolicyId, string AttachedType = "POLICY")
        {
            PersonInvolved objPersonInvloved;
            int iPiRowId = 0;
            if (AttachedType == "EVENT")
            {
                iPolicyId = this.ClaimData.EventId;
            }

            string sSQL = this.ClaimData.Context.InternalSettings.SysSettings.UseEntityRole
                ? $"SELECT PI_ROW_ID FROM PERSON_INVOLVED WHERE PARENT_TABLE_NAME= '{AttachedType}' AND PARENT_ROW_ID = {iPolicyId} AND PI_EID = {iEntityId} AND ROLE_TABLE_ID = {iEntityRoleId} AND PI_TYPE_CODE= {Cache.GetCodeId(sPiType, "PERSON_INV_TYPE")} "
                : $"SELECT PI_ROW_ID FROM PERSON_INVOLVED WHERE PARENT_TABLE_NAME= '{AttachedType}' AND PARENT_ROW_ID = {iPolicyId} AND PI_EID = {iEntityId}  AND PI_TYPE_CODE= {Cache.GetCodeId(sPiType, "PERSON_INV_TYPE")}";
            using (DbReader objReader = DbFactory.GetDbReader(ClaimData.Context.DbConn.ConnectionString, sSQL))
            {
                if (objReader.Read())
                {
                    iPiRowId = Convert.ToInt32(objReader.GetValue(0));
                }
            }

            objPersonInvloved = (PersonInvolved)ClaimData.Context.Factory.GetDataModelObject("PersonInvolved", false);
            if (iPiRowId > 0)
            {
                objPersonInvloved.MoveTo(iPiRowId);
            }

            objPersonInvloved.PiEid = iEntityId;
            SetPiDriverDetails(iEntityId, sPiType, iEntityRoleId, objPersonInvloved, iPiRowId);

            objPersonInvloved.EventId = ClaimData.EventId;
            objPersonInvloved.PiTypeCode = Cache.GetCodeId(sPiType, "PERSON_INV_TYPE");
            objPersonInvloved.PolicyUnitRowId = iPolicyUnitRowId;
            objPersonInvloved.FiringScriptFlag = 2;
            SetPiRoleTableId(sPiType, iEntityRoleId, objPersonInvloved);
            if (AttachedType == "EVENT")
            {
                objPersonInvloved.ParentTableName = "EVENT";
                objPersonInvloved.ParentRowId = this.ClaimData.EventId;
            }
            else
            {
                objPersonInvloved.ParentTableName = "POLICY";
                objPersonInvloved.ParentRowId = iPolicyId;
            }

            objPersonInvloved.Save();
            objPersonInvloved.Dispose();
        }

        /// <summary>
        /// Creates the SQL for selecting policy.
        /// </summary>
        /// <param name="policyId">The policy identifier.</param>
        /// <param name="isPolicyIdIncluded">if set to <c>true</c> [is policy identifier included].</param>
        /// <returns></returns>
        private string CreateSqlForSelectingPolicy(int policyId, bool isPolicyIdIncluded)
        {
            string sSQLSelect;
            string sSQLFrom;
            string sSQLWhere;
            const string SC_POLICY_IN_EFFECT = "I";
            const string SC_POLICY_EXPIRED = "E";
            const string SC_POLICY_CANCELED = "C";
            int iCN_POLICY_IN_EFFECT = Cache.GetCodeId(SC_POLICY_IN_EFFECT, "POLICY_STATUS");
            int iCN_POLICY_EXPIRED = Cache.GetCodeId(SC_POLICY_EXPIRED, "POLICY_STATUS");
            int iCN_POLICY_CANCELED = Cache.GetCodeId(SC_POLICY_CANCELED, "POLICY_STATUS");
            int iClaimTypeCode = ClaimData.ClaimTypeCode;
            int iCoverageTypeCode = Cache.GetRelatedCodeId(iClaimTypeCode);
            Event objEvent = (ClaimData.Parent as Event);
            int iPolicyDepartment = ClaimData.Context.InternalSettings.SysSettings.UseInsuredClaimDept == -1 ? ClaimData.InsuredClaimDeptEid : objEvent.DeptEid;
            string sGetOrgForDept = iPolicyDepartment == 0 || iPolicyDepartment == -1 ? "0" : GetOrgListForDept(iPolicyDepartment);

            if (objLobSettings.UseEnhPolFlag == -1)
            {
                return GetEnhPolicyQuery(policyId, isPolicyIdIncluded, iClaimTypeCode, iCoverageTypeCode, objEvent, sGetOrgForDept);
            }
            else if (ClaimData.Context.InternalSettings.SysSettings.ShowJurisdiction != 0 && ClaimData.Context.InternalSettings.SysSettings.StateEval == 0)
            {
                return GetPolicyWithStateQuery(policyId, isPolicyIdIncluded, iCoverageTypeCode, objEvent, sGetOrgForDept);
            }
            else if (ClaimData.Context.InternalSettings.SysSettings.ShowJurisdiction != 0 && ClaimData.Context.InternalSettings.SysSettings.StateEval == 1)
            {
                sSQLSelect = "SELECT DISTINCT(POLICY.POLICY_ID) ";
                sSQLFrom = " FROM POLICY, POLICY_X_CVG_TYPE, POLICY_X_INSURED, ENTITY,POLICY_X_STATE";
                sSQLWhere = " WHERE (POLICY.POLICY_ID = POLICY_X_INSURED.POLICY_ID";
                sSQLWhere += " AND POLICY.POLICY_ID = POLICY_X_CVG_TYPE.POLICY_ID AND POLICY.INSURER_EID = ENTITY.ENTITY_ID)";
                sSQLWhere += " AND (POLICY_X_CVG_TYPE.COVERAGE_TYPE_CODE = " + iCoverageTypeCode;
                sSQLWhere += "      AND POLICY_X_INSURED.INSURED_EID IN (" + sGetOrgForDept + "))";
                sSQLWhere += " AND ((POLICY.POLICY_STATUS_CODE IN (" + iCN_POLICY_IN_EFFECT + "," + iCN_POLICY_EXPIRED + "))";
                sSQLWhere += "      OR (POLICY.POLICY_STATUS_CODE = " + iCN_POLICY_CANCELED + " ";
                sSQLWhere += "          AND POLICY.CANCEL_DATE > '" + ClaimData.DateOfClaim + "'";
                sSQLWhere += "          AND POLICY.TRIGGER_CLAIM_FLAG <> 0)";
                sSQLWhere += "      OR (POLICY.POLICY_STATUS_CODE = " + iCN_POLICY_CANCELED;
                sSQLWhere += "          AND POLICY.CANCEL_DATE > '" + objEvent.DateOfEvent + "'";
                sSQLWhere += "          AND POLICY.TRIGGER_CLAIM_FLAG = 0))";
                sSQLWhere += " AND ((POLICY.EFFECTIVE_DATE <= '" + objEvent.DateOfEvent + "'";
                sSQLWhere += "       AND POLICY.EXPIRATION_DATE >= '" + objEvent.DateOfEvent + "'";
                sSQLWhere += "       AND POLICY.TRIGGER_CLAIM_FLAG = 0)";
                sSQLWhere += "      OR (POLICY.EFFECTIVE_DATE <= '" + ClaimData.DateOfClaim + "'";
                sSQLWhere += "          AND POLICY.EXPIRATION_DATE >= '" + ClaimData.DateOfClaim + "'";
                sSQLWhere += "          AND POLICY.TRIGGER_CLAIM_FLAG <> 0))";
                sSQLWhere += " AND PRIMARY_POLICY_FLG <> 0 ";
                sSQLWhere += " AND POLICY.POLICY_ID = POLICY_X_STATE.POLICY_ID ";
                sSQLWhere += ClaimData.FilingStateId != 0 ? " AND POLICY_X_STATE.STATE_ID =" + ClaimData.FilingStateId : string.Empty;
                sSQLWhere += isPolicyIdIncluded ? " AND POLICY.POLICY_ID =" + policyId : string.Empty;
            }
            else
            {
                sSQLSelect = "SELECT DISTINCT POLICY.POLICY_ID ";
                sSQLFrom = " FROM POLICY, POLICY_X_CVG_TYPE, POLICY_X_INSURED, ENTITY ";
                sSQLWhere = " WHERE (POLICY.POLICY_ID = POLICY_X_INSURED.POLICY_ID";
                sSQLWhere += " AND POLICY.POLICY_ID = POLICY_X_CVG_TYPE.POLICY_ID AND POLICY.INSURER_EID = ENTITY.ENTITY_ID)";
                sSQLWhere += $" AND (POLICY_X_CVG_TYPE.COVERAGE_TYPE_CODE = {iCoverageTypeCode}";
                sSQLWhere += $" AND POLICY_X_INSURED.INSURED_EID IN ({sGetOrgForDept}))";
                sSQLWhere += $" AND ((POLICY.POLICY_STATUS_CODE IN ({iCN_POLICY_IN_EFFECT},{iCN_POLICY_EXPIRED}))";
                sSQLWhere += $" OR (POLICY.POLICY_STATUS_CODE = {iCN_POLICY_CANCELED}";
                sSQLWhere += $" AND POLICY.CANCEL_DATE > '{ClaimData.DateOfClaim}'";
                sSQLWhere += " AND POLICY.TRIGGER_CLAIM_FLAG <> 0)";
                sSQLWhere += " OR (POLICY.POLICY_STATUS_CODE = " + iCN_POLICY_CANCELED;
                sSQLWhere += " AND POLICY.CANCEL_DATE > '" + objEvent.DateOfEvent + "'";
                sSQLWhere += " AND POLICY.TRIGGER_CLAIM_FLAG = 0))";
                sSQLWhere += " AND ((POLICY.EFFECTIVE_DATE <= '" + objEvent.DateOfEvent + "'";
                sSQLWhere += " AND POLICY.EXPIRATION_DATE >= '" + objEvent.DateOfEvent + "'";
                sSQLWhere += " AND POLICY.TRIGGER_CLAIM_FLAG = 0)";
                sSQLWhere += " OR (POLICY.EFFECTIVE_DATE <= '" + ClaimData.DateOfClaim + "'";
                sSQLWhere += " AND POLICY.EXPIRATION_DATE >= '" + ClaimData.DateOfClaim + "'";
                sSQLWhere += " AND POLICY.TRIGGER_CLAIM_FLAG <> 0))";
                sSQLWhere += " AND PRIMARY_POLICY_FLG <> 0 ";
                sSQLWhere += isPolicyIdIncluded ? $" AND POLICY.POLICY_ID = {policyId}" : string.Empty;
            }

            string sql = sSQLSelect + sSQLFrom + sSQLWhere;
            return sql;
        }

        private void CreateSubStpePatients(int iPolicyUnitRowId, int iEntityTableId, int iPolicyId, string sPolicyTable, int iEntityId)
        {
            int iPatientId = 0;
            string sSQL = string.Format("SELECT PATIENT_ID FROM PATIENT WHERE PATIENT_EID = {0} ", iEntityId);
            using (DbReader objReader = DbFactory.GetDbReader(ClaimData.Context.DbConn.ConnectionString, sSQL))
            {
                if (objReader.Read())
                {
                    iPatientId = Convert.ToInt32(objReader.GetValue(0));
                }

            }
            sSQL = this.ClaimData.Context.InternalSettings.SysSettings.UseEntityRole
                ? $"SELECT PI_ROW_ID FROM PERSON_INVOLVED WHERE PARENT_TABLE_NAME='POLICY'  AND PARENT_ROW_ID = {iPolicyId} AND PI_EID = {iEntityId} AND ROLE_TABLE_ID = {iEntityTableId} AND PI_TYPE_CODE= {Cache.GetCodeId("P", "PERSON_INV_TYPE")}"
                : $"SELECT PI_ROW_ID FROM PERSON_INVOLVED WHERE PARENT_TABLE_NAME='POLICY'  AND PARENT_ROW_ID = {iPolicyId} AND PI_EID = {iEntityId} AND  PI_TYPE_CODE= {Cache.GetCodeId("P", "PERSON_INV_TYPE")}";

            using (DbReader objReader = DbFactory.GetDbReader(ClaimData.Context.DbConn.ConnectionString, sSQL))
            {
                using PiPatient objPiPatient = (PiPatient)ClaimData.Context.Factory.GetDataModelObject("PiPatient", false);
                if (objReader.Read())
                {
                    objPiPatient.MoveTo(Convert.ToInt32(objReader.GetValue(0)));
                }
                else
                {
                    objPiPatient.EventId = ClaimData.EventId;
                    objPiPatient.PiEid = iEntityId;
                }
                objPiPatient.PatientId = iPatientId;
                objPiPatient.PiTypeCode = Cache.GetCodeId("P", "PERSON_INV_TYPE");
                objPiPatient.PolicyUnitRowId = iPolicyUnitRowId;
                objPiPatient.RoleTableId = (iEntityTableId == 0) ? Cache.GetTableId(Globalization.IndividualGlossaryTableNames.PATIENTS.ToString()) : iEntityTableId;
                objPiPatient.ParentTableName = sPolicyTable;
                objPiPatient.ParentRowId = iPolicyId;
                objPiPatient.Save();
            }
        }

        private void CreateSubTypeEmployee(int iPolicyUnitRowId, int iEntityTableId, int iPolicyId, string sPolicyTable, int iEntityId)
        {
            string sEmpNumber = string.Empty;
            string sSQL = $"SELECT EMPLOYEE_NUMBER FROM EMPLOYEE WHERE EMPLOYEE_EID = {iEntityId}";
            using (DbReader objReader = DbFactory.GetDbReader(ClaimData.Context.DbConn.ConnectionString, sSQL))
            {
                if (objReader.Read())
                {
                    sEmpNumber = objReader.GetString("EMPLOYEE_NUMBER");
                }
            }

            sSQL = this.ClaimData.Context.InternalSettings.SysSettings.UseEntityRole
                ? $"SELECT PI_ROW_ID FROM PERSON_INVOLVED WHERE PARENT_TABLE_NAME='POLICY'  AND PARENT_ROW_ID ={iPolicyId}  AND PI_EID = {iEntityId} AND ROLE_TABLE_ID = {iEntityTableId} AND PI_TYPE_CODE  ={Cache.GetCodeId("E", "PERSON_INV_TYPE")}"
                : $"SELECT PI_ROW_ID FROM PERSON_INVOLVED WHERE PARENT_TABLE_NAME='POLICY'  AND PARENT_ROW_ID ={iPolicyId}  AND PI_EID = {iEntityId} AND  PI_TYPE_CODE  ={Cache.GetCodeId("E", "PERSON_INV_TYPE")}";
            using (DbReader objReader = DbFactory.GetDbReader(ClaimData.Context.DbConn.ConnectionString, sSQL))
            {
                using PiEmployee objPiEmployee = (PiEmployee)ClaimData.Context.Factory.GetDataModelObject("PiEmployee", false);
                if (objReader.Read())
                {
                    objPiEmployee.MoveTo(Convert.ToInt32(objReader.GetValue("PI_ROW_ID")));
                }
                else
                {
                    objPiEmployee.EventId = ClaimData.EventId;
                    objPiEmployee.PiEid = iEntityId;
                }

                if (!string.IsNullOrEmpty(sEmpNumber))
                {
                    objPiEmployee.EmployeeNumber = sEmpNumber;
                }

                objPiEmployee.PiTypeCode = Cache.GetCodeId("E", "PERSON_INV_TYPE");
                objPiEmployee.PolicyUnitRowId = iPolicyUnitRowId;
                objPiEmployee.RoleTableId = (iEntityTableId == 0) ? Cache.GetTableId(Globalization.IndividualGlossaryTableNames.EMPLOYEES.ToString()) : iEntityTableId;
                objPiEmployee.ParentTableName = sPolicyTable;
                objPiEmployee.ParentRowId = iPolicyId;
                objPiEmployee.Save();
            }
        }

        /// <summary>
        /// Creates the sub type entity.
        /// </summary>
        /// <param name="sEntityId">The s entity identifier.</param>
        /// <param name="iPolicyUnitRowId">The i policy unit row identifier.</param>
        /// <param name="iEntityTableId">The i entity table identifier.</param>
        /// <param name="iPolicyId">The i policy identifier.</param>
        /// <param name="bisAddedasClaimant">if set to <c>true</c> [bis addedas claimant].</param>
        private void CreateSubTypeEntity(string sEntityId, int iPolicyUnitRowId, int iEntityTableId, int iPolicyId, bool bisAddedasClaimant = false)
        {
            Entity objEntity = null;
            Employee objEmployee = null;
            Patient objPatient = null;
            MedicalStaff objMedicalStaff = null;
            Physician objPhysician = null;
            string sPolicyTable = "POLICY";

            try
            {
                int iEntityId = Conversion.CastToType<Int32>(sEntityId, out bool blnSuccess);
                objEntity = (Entity)ClaimData.Context.Factory.GetDataModelObject("Entity", false);
                objEntity.MoveTo(iEntityId);
                string entityTableName = Cache.GetTableName(objEntity.EntityTableId);
                switch (entityTableName.ToUpper())
                {
                    case "EMPLOYEES":
                        CreateSubTypeEmployee(iPolicyUnitRowId, iEntityTableId, iPolicyId, sPolicyTable, iEntityId);
                        break;
                    case "PATIENTS":
                        CreateSubStpePatients(iPolicyUnitRowId, iEntityTableId, iPolicyId, sPolicyTable, iEntityId);
                        break;
                    case "MEDICAL_STAFF":
                        CreateSubTypeMedStaff(iPolicyUnitRowId, iEntityTableId, iPolicyId, bisAddedasClaimant, iEntityId);
                        break;
                    case "PHYSICIANS":
                        CreatePersonInvolvedEntities(iEntityId, "PHYS", iPolicyUnitRowId, iEntityTableId, iPolicyId); //Added iEntityRoleId for RMA:7909 by Payal
                        if (bisAddedasClaimant && AddClaimantasPersonInvolved(ClaimData) && !IsPersonInvolvedExist(ClaimData, iEntityId.ToString())) // Rkaushik20-- RMA-26771
                        {
                            CreatePersonInvolvedEntities(iEntityId, "PHYS", iPolicyUnitRowId, iEntityTableId, iPolicyId, "EVENT");
                        }
                        break;
                    case "WITNESS":
                        CreatePersonInvolvedEntities(iEntityId, "W", iPolicyUnitRowId, iEntityTableId, iPolicyId); //Added iEntityRoleId for RMA:7909 by Payal
                        if (bisAddedasClaimant && AddClaimantasPersonInvolved(ClaimData) && !IsPersonInvolvedExist(ClaimData, iEntityId.ToString())) // Rkaushik20-- RMA-26771
                        {
                            CreatePersonInvolvedEntities(iEntityId, "W", iPolicyUnitRowId, iEntityTableId, iPolicyId, "EVENT");
                        }
                        break;
                    case "DRIVERS":
                        CreatePersonInvolvedEntities(iEntityId, "D", iPolicyUnitRowId, iEntityTableId, iPolicyId); //Added iEntityRoleId for RMA:7909 by Payal
                        if (bisAddedasClaimant && AddClaimantasPersonInvolved(ClaimData) && !IsPersonInvolvedExist(ClaimData, iEntityId.ToString())) // Rkaushik20-- RMA-26771
                        {
                            CreatePersonInvolvedEntities(iEntityId, "D", iPolicyUnitRowId, iEntityTableId, iPolicyId, "EVENT");
                        }
                        break;
                    default:
                        CreatePersonInvolvedEntities(iEntityId, "O", iPolicyUnitRowId, iEntityTableId, iPolicyId); //Added iEntityRoleId for RMA:7909 by Payal
                        if (bisAddedasClaimant && AddClaimantasPersonInvolved(ClaimData) && !IsPersonInvolvedExist(ClaimData, iEntityId.ToString())) // Rkaushik20-- RMA-26771
                        {
                            CreatePersonInvolvedEntities(iEntityId, "O", iPolicyUnitRowId, iEntityTableId, iPolicyId, "EVENT");
                        }
                        break;
                }
            }
            finally
            {
                objEntity?.Dispose();
                objEmployee?.Dispose();
                objPatient?.Dispose();
                objMedicalStaff?.Dispose();
                objPhysician?.Dispose();
            }
        }

        private void CreateSubTypeMedStaff(int iPolicyUnitRowId, int iEntityTableId, int iPolicyId, bool bisAddedasClaimant, int iEntityId)
        {
            CreatePersonInvolvedEntities(iEntityId, "MED", iPolicyUnitRowId, iEntityTableId, iPolicyId); //Added iEntityRoleId for RMA:7909 by Payal // add policy ID
            if (bisAddedasClaimant && AddClaimantasPersonInvolved(ClaimData) && !IsPersonInvolvedExist(ClaimData, iEntityId.ToString())) // Rkaushik20-- RMA-26771
            {
                CreatePersonInvolvedEntities(iEntityId, "MED", iPolicyUnitRowId, iEntityTableId, iPolicyId, "EVENT");
            }
        }

        /// <summary>
        /// Deletes the claim deductibles for deleted claim.
        /// </summary>
        /// <param name="ClaimId">The claim identifier.</param>
        private void DeleteClaimDeductiblesForDeletedClaim(int ClaimId)
        {
            //To Delete the history of deductibles
            DbFactory.ExecuteNonQuery(ClaimData.Context.DbConnLookup.ConnectionString, string.Format("DELETE FROM CLAIM_X_POL_DED_HIST WHERE CLM_X_POL_DED_ID IN (SELECT CLM_X_POL_DED_ID FROM CLAIM_X_POL_DED WHERE CLAIM_ID={0})", ClaimId));
            DbFactory.ExecuteNonQuery(ClaimData.Context.DbConnLookup.ConnectionString, string.Format("DELETE FROM CLAIM_X_POL_DED WHERE CLAIM_ID={0}", ClaimId));
        }

        private void ExecuteClaimLetters(ref string sAdjNotInList, ref string sTypeNotInList)
        {
            base.ResetSysExData("ClaimLetterTmplId", string.Empty);

            if (!Data.Context.InternalSettings.SysSettings.ClaimLetterFlag)
            {
                bTriggerLetter = false;
                return;
            }

            int iTempId = Convert.ToInt32(ClaimData.Context.DbConn.ExecuteScalar("SELECT CLLTR_TMPL_ID FROM SYS_PARMS_CLM_LTR"));
            if (!bTriggerLetter || ClaimData.CurrentAdjuster.AdjusterEid.ToString() == string.Empty || iTempId == 0)
            {
                bTriggerLetter = false;
                return;
            }

            Dictionary<string, object> sqlParametrs = new()
        {
            { "ClaimId", ClaimData.ClaimId },
            { "ClaimTypeCode", ClaimData.ClaimTypeCode },
            { "AdjusterEid", ClaimData.CurrentAdjuster.AdjusterEid },
            { "EventId", ClaimData.EventId }
        };
            int iLtrGenerated = Convert.ToInt32(DbFactory.ExecuteScalar(ClaimData.Context.DbConn.ConnectionString, "SELECT LTR_FLAG FROM CLM_LTR_LOG WHERE LTR_FLAG = 1 AND CLAIM_ID = ~ClaimId~", sqlParametrs));
            if (iLtrGenerated != 0)
            {
                bTriggerLetter = false;
                return;
            }

            sTypeNotInList = Convert.ToString(DbFactory.ExecuteScalar(ClaimData.Context.DbConn.ConnectionString, "SELECT COLUMN_DESC FROM SYS_UTIL_CLM_LTR WHERE ROW_ID = 2 AND CODE_EID IN (~ClaimTypeCode~)", sqlParametrs));
            if (!string.IsNullOrEmpty(sTypeNotInList))
            {
                bTriggerLetter = false;
                return;
            }

            sAdjNotInList = Convert.ToString((DbFactory.ExecuteScalar(ClaimData.Context.DbConn.ConnectionString, "SELECT COLUMN_DESC FROM SYS_UTIL_CLM_LTR WHERE ROW_ID = 1 AND CODE_EID IN (~AdjusterEid~)", sqlParametrs)));
            if (!string.IsNullOrEmpty(sAdjNotInList))
            {
                StringBuilder sbSql = new();
                sbSql.Append("SELECT * FROM ORG_HIERARCHY WHERE DEPARTMENT_EID =~DeptEid~");
                sqlParametrs.Clear();
                int deptEid = Convert.ToInt32(DbFactory.ExecuteScalar(ClaimData.Context.DbConn.ConnectionString, "SELECT * from EVENT where EVENT_ID =  ~EventId~", sqlParametrs));
                sqlParametrs.Add("DeptEid", deptEid);
                int iDepartmentEid = 0;
                int iFacilityEid = 0;
                int iLocationEid = 0;
                int iDivisionEid = 0;
                int iRegionEid = 0;
                int iOperationEid = 0;
                int iCompanyEid = 0;
                int iClientEid = 0;
                using (DbReader objReader = DbFactory.ExecuteReader(ClaimData.Context.DbConn.ConnectionString, sbSql.ToString(), sqlParametrs))
                {
                    if (objReader.Read())
                    {
                        iDepartmentEid = objReader.GetInt("DEPARTMENT_EID");
                        iFacilityEid = objReader.GetInt("FACILITY_EID");
                        iLocationEid = objReader.GetInt("LOCATION_EID");
                        iDivisionEid = objReader.GetInt("DIVISION_EID");
                        iRegionEid = objReader.GetInt("REGION_EID");
                        iOperationEid = objReader.GetInt("OPERATION_EID");
                        iCompanyEid = objReader.GetInt("COMPANY_EID");
                        iClientEid = objReader.GetInt("CLIENT_EID");
                    }
                }
                sqlParametrs.Clear();
                sqlParametrs.Add("DEPARTMENT_EID", iDepartmentEid);
                sqlParametrs.Add("FACILITY_EID", iFacilityEid);
                sqlParametrs.Add("LOCATION_EID", iLocationEid);
                sqlParametrs.Add("DIVISION_EID", iDivisionEid);
                sqlParametrs.Add("REGION_EID", iRegionEid);
                sqlParametrs.Add("OPERATION_EID", iOperationEid);
                sqlParametrs.Add("COMPANY_EID", iCompanyEid);
                sqlParametrs.Add("CLIENT_EID", iClientEid);
                sqlParametrs.Add("LineOfBusCode", ClaimData.LineOfBusCode);
                int iEmailAck = Convert.ToInt32(DbFactory.ExecuteScalar(ClaimData.Context.DbConn.ConnectionString, "SELECT COUNT(EMAIL_ACK) FROM ENT_X_CONTACTINFO EXC,CONTACT_LOB  WHERE EXC.EMAIL_ACK = -1 AND EXC.ENTITY_ID IN (~DEPARTMENT_EID~ ,~FACILITY_EID~, ~LOCATION_EID~,~DIVISION_EID~,~REGION_EID~,~OPERATION_EID~,~COMPANY_EID~,~CLIENT_EID~) AND EXC.CONTACT_ID = CONTACT_LOB.CONTACT_ID AND CONTACT_LOB.LINE_OF_BUS_CODE = ~LineOfBusCode~", sqlParametrs));
                if (iEmailAck > 0)
                {
                    base.ResetSysExData("ClaimLetterTmplId", "CL");
                }
            }

            bTriggerLetter = false;
        }

        /// <summary>
        /// Gets the catastrophe number.
        /// </summary>
        /// <returns></returns>
        private string GetCatastropheNumber()
        {
            string sSQL = $"SELECT CAT_NUMBER,CATASTROPHE.DESCRIPTION FROM CATASTROPHE WHERE CATASTROPHE_ROW_ID = {ClaimData.CatastropheRowId}";
            string sReturnValue = string.Empty;
            try
            {
                using DbReader objRdr = ClaimData.Context.DbConn.ExecuteReader(sSQL);
                if (objRdr.Read())
                {
                    string sCatNumber = Convert.ToString(objRdr.GetValue(0));
                    string sCatDesc = Convert.ToString(objRdr.GetValue(1));

                    if (string.IsNullOrEmpty(sCatDesc))
                    {
                        sReturnValue = sCatNumber;
                    }
                    else
                    {
                        sReturnValue = sCatNumber + "^*^*^" + sCatDesc;
                    }
                }
            }
            catch (Exception)
            {
                sReturnValue = string.Empty;
            }

            return sReturnValue;
        }

        private void GetDepartmentHierarchy(Event objEvent, ref bool isOhSet, ref StringBuilder strB, int iResCount)
        {
            if (objEvent.DeptEid > 0)
            {
                using (DbReader rdr = ClaimData.Context.DbConnLookup.ExecuteReader("SELECT * FROM ORG_HIERARCHY WHERE DEPARTMENT_EID = " + objEvent.DeptEid.ToString()))
                {
                    while (rdr.Read())
                    {
                        isOhSet = true;
                        base.ResetSysExData("OH_FACILITY_EID", rdr.GetInt("FACILITY_EID").ToString());
                        base.ResetSysExData("OH_LOCATION_EID", rdr.GetInt("LOCATION_EID").ToString());
                        base.ResetSysExData("OH_DIVISION_EID", rdr.GetInt("DIVISION_EID").ToString());
                        base.ResetSysExData("OH_REGION_EID", rdr.GetInt("REGION_EID").ToString());
                        base.ResetSysExData("OH_OPERATION_EID", rdr.GetInt("OPERATION_EID").ToString());
                        base.ResetSysExData("OH_COMPANY_EID", rdr.GetInt("COMPANY_EID").ToString());
                        base.ResetSysExData("OH_CLIENT_EID", rdr.GetInt("CLIENT_EID").ToString());
                        if (ClaimData.Context.InternalSettings.SysSettings.UseMultiCurrency != 0)
                        {
                            strB = new StringBuilder(objEvent.DeptEid.ToString());
                            if (strB.ToString() != string.Empty)
                            {
                                strB.Append(',');
                            }

                            strB.Append(rdr.GetInt("FACILITY_EID").ToString() + ",");
                            strB.Append(rdr.GetInt("LOCATION_EID").ToString() + ",");
                            strB.Append(rdr.GetInt("DIVISION_EID").ToString() + ",");
                            strB.Append(rdr.GetInt("REGION_EID").ToString() + ",");
                            strB.Append(rdr.GetInt("OPERATION_EID").ToString() + ",");
                            strB.Append(rdr.GetInt("COMPANY_EID").ToString() + ",");
                            strB.Append(rdr.GetInt("CLIENT_EID"));
                        }
                    }
                }

                SetOrgCurrCode(strB, iResCount);
            }

            if (!isOhSet)
            {
                base.ResetSysExData("OH_FACILITY_EID", "0");
                base.ResetSysExData("OH_LOCATION_EID", "0");
                base.ResetSysExData("OH_DIVISION_EID", "0");
                base.ResetSysExData("OH_REGION_EID", "0");
                base.ResetSysExData("OH_OPERATION_EID", "0");
                base.ResetSysExData("OH_COMPANY_EID", "0");
                base.ResetSysExData("OH_CLIENT_EID", "0");
            }
        }

        private StringBuilder GetDriverList(PolicySystemInterface objPolicySysInterface, Policy objPolicy)
        {
            StringBuilder sDriverList = null;
            foreach (int entityId in objPolicy.PolicyXEntityList.Cast<PolicyXEntity>().Where(x => x.TypeCode == Cache.GetTableId("DRIVERS")).Select(objPolicyXEntity => objPolicyXEntity.EntityId))
            {

                string sDownloadXML = objPolicySysInterface.GetDownLoadXMLData("POLICY_X_ENTITY", entityId);
                XElement oEle = null;
                if (sDownloadXML.Trim() != string.Empty)
                {
                    oEle = XElement.Parse(sDownloadXML);
                }

                if (oEle != null && oEle.XPathSelectElement("//com_csc_ExcludedDriverInd") != null && oEle.XPathSelectElement("//com_csc_ExcludedDriverInd").Value.Trim().ToUpper() == "Y")
                {
                    Entity objEntity = (Entity)ClaimData.Context.Factory.GetDataModelObject("Entity", false);
                    objEntity.MoveTo(entityId);
                    string sName = $"{objEntity.LastName} {objEntity.FirstName}";
                    if (sDriverList == null)
                    {
                        sDriverList = new StringBuilder();
                        sDriverList.Append(sName);
                    }
                    else
                    {
                        sDriverList = sDriverList.Append(" " + Environment.NewLine + " ");
                        sDriverList = sDriverList.Append("<br>");
                        sDriverList = sDriverList.Append(sName);
                    }
                }
            }

            return sDriverList;
        }

        private string GetEnhPolicyQuery(int policyId, bool isPolicyIdIncluded, int iClaimTypeCode, int iCoverageTypeCode, Event objEvent, string sGetOrgForDept)
        {
            string sSQLSelect = "SELECT DISTINCT POLICY_ENH.POLICY_ID ";
            string sSQLFrom = " FROM POLICY_ENH, POLICY_X_TERM_ENH, POLICY_X_CVG_ENH, POLICY_X_INSRD_ENH, ENTITY";
            string sSQLWhere = " WHERE (POLICY_ENH.POLICY_ID = POLICY_X_INSRD_ENH.POLICY_ID";
            sSQLWhere += " AND POLICY_ENH.POLICY_ID = POLICY_X_CVG_ENH.POLICY_ID AND POLICY_ENH.INSURER_EID = ENTITY.ENTITY_ID";
            sSQLWhere += " AND POLICY_ENH.POLICY_ID = POLICY_X_TERM_ENH.POLICY_ID AND POLICY_ENH.POLICY_ID = POLICY_X_INSRD_ENH.POLICY_ID)";
            sSQLWhere += " AND (POLICY_X_CVG_ENH.COVERAGE_TYPE_CODE IN (" + iCoverageTypeCode + ", " + iClaimTypeCode + ")";
            sSQLWhere += " AND POLICY_X_INSRD_ENH.INSURED_EID IN (" + sGetOrgForDept + "))";
            sSQLWhere += " AND ((POLICY_X_TERM_ENH.EFFECTIVE_DATE <= '" + objEvent.DateOfEvent + "'";
            sSQLWhere += " AND POLICY_X_TERM_ENH.EXPIRATION_DATE >= '" + objEvent.DateOfEvent + "'";
            sSQLWhere += " AND POLICY_ENH.TRIGGER_CLAIM_FLAG = 0)";
            sSQLWhere += " OR (POLICY_ENH.TRIGGER_CLAIM_FLAG <> 0))";
            sSQLWhere += " AND (POLICY_ENH.POLICY_INDICATOR = " + Cache.GetCodeId("P", "POLICY_INDICATOR") + ")";
            sSQLWhere += " AND PRIMARY_POLICY_FLG <> 0 ";
            sSQLWhere += isPolicyIdIncluded ? " AND POLICY_ENH.POLICY_ID =" + policyId : string.Empty;
            return sSQLSelect + sSQLFrom + sSQLWhere;
        }

        /// <summary>
        /// Gets the type of the filtered list for claim.
        /// </summary>
        private void GetFilteredListForClaimType()
        {
            List<int> codeList = new();
            string sQuery = string.Format("SELECT CODE2 FROM CODE_X_CODE WHERE CODE1 = {0} AND DELETED_FLAG = 0", ClaimData.ClaimTypeCode);
            using (DbReader objRdr = DbFactory.GetDbReader(ClaimData.Context.DbConn.ConnectionString, sQuery))
            {
                while (objRdr.Read())
                {
                    codeList.Add(Convert.ToInt32(objRdr.GetValue("CODE2").ToString()));
                }
            }

            if (!codeList.Contains(ClaimData.Context.LocalCache.GetCodeId("LL", "LOSS_COMPONENT")))
            {
                base.AddKillNode("btnLiabilityloss");
            }

            if (!codeList.Contains(ClaimData.Context.LocalCache.GetCodeId("VL", "LOSS_COMPONENT")) && ClaimData.LineOfBusCode == 241)
            {
                base.AddKillNode("btnUnit");
            }

            if (!codeList.Contains(ClaimData.Context.LocalCache.GetCodeId("PL", "LOSS_COMPONENT")) && ClaimData.LineOfBusCode == 241)
            {
                base.AddKillNode("btnPropertyloss");
            }
        }

        /// <summary>
        /// Gets the org list for dept.
        /// </summary>
        /// <param name="p_iDeptEId">The p_i dept e identifier.</param>
        /// <returns></returns>
        private string GetOrgListForDept(int p_iDeptEId)
        {
            string sGetOrgListForDept = string.Empty;
            string sSQL = "SELECT ENTITY.ENTITY_ID, E1.ENTITY_ID, E2.ENTITY_ID, E3.ENTITY_ID, E4.ENTITY_ID, E5.ENTITY_ID, E6.ENTITY_ID, E7.ENTITY_ID " +
                " FROM ENTITY, ENTITY E1, ENTITY E2, ENTITY E3, ENTITY E4, ENTITY E5, ENTITY E6, ENTITY E7 " +
                " WHERE ENTITY.ENTITY_ID=" + p_iDeptEId + " AND E1.ENTITY_ID=ENTITY.PARENT_EID AND " +
                " E2.ENTITY_ID=E1.PARENT_EID AND E3.ENTITY_ID=E2.PARENT_EID AND E4.ENTITY_ID=E3.PARENT_EID " +
                " AND E5.ENTITY_ID=E4.PARENT_EID AND E6.ENTITY_ID=E5.PARENT_EID AND E7.ENTITY_ID=E6.PARENT_EID";
            using (DbReader objReader = ClaimData.Context.DbConnLookup.ExecuteReader(sSQL))
            {
                if (objReader.Read())
                {
                    sGetOrgListForDept = p_iDeptEId.ToString() + "," +
                        Convert.ToString(objReader.GetValue(0)) + "," +
                        Convert.ToString(objReader.GetValue(1)) + "," +
                        Convert.ToString(objReader.GetValue(2)) + "," +
                        Convert.ToString(objReader.GetValue(3)) + "," +
                        Convert.ToString(objReader.GetValue(4)) + "," +
                        Convert.ToString(objReader.GetValue(5)) + "," +
                        Convert.ToString(objReader.GetValue(6)) + "," +
                        Convert.ToString(objReader.GetValue(7));
                }
            }

            return sGetOrgListForDept;
        }

        private void GetOrgTimeZone(Event objEvent, int OrgTimeZoneLevel, out int iTimeZoneTracking, out int iOrgLevelID)
        {
            string sSQL = @"SELECT ";
            sSQL = OrgTimeZoneLevel switch
            {
                1005 => sSQL + "CLIENT_EID",
                1006 => sSQL + "COMPANY_EID",
                1007 => sSQL + "OPERATION_EID",
                1008 => sSQL + "REGION_EID",
                1009 => sSQL + "DIVISION_EID",
                1010 => sSQL + "LOCATION_EID",
                1011 => sSQL + "FACILITY_EID",
                _ => sSQL + "DEPARTMENT_EID",
            };
            if (objEvent.DeptEid == 0 && objEvent.Context.InternalSettings.SysSettings.AutoPopulateDpt == -1)
            {
                objEvent.DeptEid = objEvent.Context.InternalSettings.SysSettings.AutoFillDpteid;
            }

            sSQL = sSQL + " FROM ORG_HIERARCHY WHERE DEPARTMENT_EID = " + objEvent.DeptEid;
            iOrgLevelID = Convert.ToInt32(Convert.ToString(ClaimData.Context.DbConn.ExecuteScalar(sSQL)));

            sSQL = @"SELECT TIME_ZONE_TRACKING FROM ENTITY WHERE ENTITY_ID = " + iOrgLevelID.ToString();
            iTimeZoneTracking = Convert.ToInt32(ClaimData.Context.DbConn.ExecuteScalar(sSQL));
        }

        private string GetPolicyWithStateQuery(int policyId, bool isPolicyIdIncluded, int iCoverageTypeCode, Event objEvent, string sGetOrgForDept)
        {
            int iCN_POLICY_IN_EFFECT = Cache.GetCodeId("I", "POLICY_STATUS");
            int iCN_POLICY_EXPIRED = Cache.GetCodeId("E", "POLICY_STATUS");
            int iCN_POLICY_CANCELED = Cache.GetCodeId("C", "POLICY_STATUS");
            string sSQLSelect = "SELECT DISTINCT POLICY.POLICY_ID ";
            string sSQLFrom = " FROM POLICY JOIN POLICY_X_CVG_TYPE ON POLICY.POLICY_ID = POLICY_X_INSURED.POLICY_ID, POLICY_X_INSURED, ENTITY ";
            sSQLFrom += " JOIN POLICY_X_INSURED ON POLICY.POLICY_ID = POLICY_X_CVG_TYPE.POLICY_ID";
            sSQLFrom += " JOIN ENTITY ON POLICY.INSURER_EID = ENTITY.ENTITY_ID";
            sSQLFrom += objEvent.StateId != 0 ? " JOIN POLICY_X_STATE ON POLICY.POLICY_ID = POLICY_X_STATE.POLICY_ID" : string.Empty;
            string sSQLWhere = $" WHERE  (POLICY_X_CVG_TYPE.COVERAGE_TYPE_CODE = {iCoverageTypeCode}";
            sSQLWhere += $" AND POLICY_X_INSURED.INSURED_EID IN ({sGetOrgForDept}))";
            sSQLWhere += $" AND ((POLICY.POLICY_STATUS_CODE IN ({iCN_POLICY_IN_EFFECT},{iCN_POLICY_EXPIRED}))";
            sSQLWhere += $" OR (POLICY.POLICY_STATUS_CODE = {iCN_POLICY_CANCELED} ";
            sSQLWhere += $" AND POLICY.CANCEL_DATE > '{ClaimData.DateOfClaim}'";
            sSQLWhere += " AND POLICY.TRIGGER_CLAIM_FLAG <> 0)";
            sSQLWhere += $" OR (POLICY.POLICY_STATUS_CODE = {iCN_POLICY_CANCELED}";
            sSQLWhere += $" AND POLICY.CANCEL_DATE > '{objEvent.DateOfEvent}'";
            sSQLWhere += " AND POLICY.TRIGGER_CLAIM_FLAG = 0))";
            sSQLWhere += " AND ((POLICY.EFFECTIVE_DATE <= '" + objEvent.DateOfEvent + "'";
            sSQLWhere += $" AND POLICY.EXPIRATION_DATE >= '" + objEvent.DateOfEvent + "'";
            sSQLWhere += " AND POLICY.TRIGGER_CLAIM_FLAG = 0)";
            sSQLWhere += " OR (POLICY.EFFECTIVE_DATE <= '" + ClaimData.DateOfClaim + "'";
            sSQLWhere += " AND POLICY.EXPIRATION_DATE >= '" + ClaimData.DateOfClaim + "'";
            sSQLWhere += " AND POLICY.TRIGGER_CLAIM_FLAG <> 0))";
            sSQLWhere += " AND PRIMARY_POLICY_FLG <> 0 ";
            sSQLWhere += isPolicyIdIncluded ? " AND POLICY.POLICY_ID =" + policyId : string.Empty;
            sSQLWhere += objEvent.StateId != 0 ? $" AND POLICY_X_STATE.STATE_ID ={objEvent.StateId}" : string.Empty;
            return sSQLSelect + sSQLFrom + sSQLWhere;
        }

        private void GetTimeZoneTrackingDetails(Event objEvent, out int OrgTimeZoneLevel, out string sOrgLevelToday, out DateTime dtOrgLevelCurrentDateTime, out string sOrgLevelCurrentTime, out int iTimeZoneTracking, out string sTimeZone)
        {
            OrgTimeZoneLevel = ClaimData.Context.InternalSettings.SysSettings.OrgTimeZoneLevel;
            sOrgLevelToday = Conversion.ToDbDate(OverRideDate);
            dtOrgLevelCurrentDateTime = OverRideDate;
            sOrgLevelCurrentTime = string.Empty;
            iTimeZoneTracking = 0;
            sTimeZone = string.Empty;
            if (OrgTimeZoneLevel != 0)
            {
                GetOrgTimeZone(objEvent, OrgTimeZoneLevel, out iTimeZoneTracking, out int iOrgLevelID);
                if (iTimeZoneTracking != 0 && OrgTimeZoneLevel != 0)
                {
                    string sSQL = $"SELECT SHORT_CODE FROM CODES WHERE CODE_ID= (SELECT TIME_ZONE_CODE FROM ENTITY WHERE ENTITY_ID={iOrgLevelID})";
                    sTimeZone = ClaimData.Context.DbConn.ExecuteScalar(sSQL).ToString();
                    DateTime dtTemp = OverRideDate.ToUniversalTime();
                    dtOrgLevelCurrentDateTime = Conversion.ConvertGMTToOrgHierarchyTime(sTimeZone, dtTemp);
                    sOrgLevelToday = Conversion.ToDbDate(dtOrgLevelCurrentDateTime);
                    sOrgLevelCurrentTime = Conversion.ToDbTime(dtOrgLevelCurrentDateTime);
                }
            }
        }

        private int GetUnitRowId(PolicyXUnit objPolicXUnit)
        {
            int iUnitRowId = 0;
            using (DbReader objReader = DbFactory.GetDbReader(ClaimData.Context.DbConn.ConnectionString, "SELECT ROW_ID FROM CLAIM_X_PROPERTYLOSS WHERE CLAIM_ID = " + ClaimData.ClaimId + " AND PROPERTY_ID = " + objPolicXUnit.UnitId))
            {
                if (objReader.Read())
                {
                    iUnitRowId = Convert.ToInt32(objReader.GetValue(0));
                }
            }

            return iUnitRowId;
        }

        /// <summary>
        /// Gets the unit state row identifier.
        /// </summary>
        /// <param name="iUnitId">The i unit identifier.</param>
        /// <param name="sUnitType">Type of the s unit.</param>
        /// <returns></returns>
        private int GetUnitStateRowId(int iUnitId, string sUnitType)
        {
            int iStateRowId = 0;
            string sSql = string.Empty;
            if (String.Compare(sUnitType, "V", true) == 0)
            {
                sSql = string.Concat("SELECT STATE_ROW_ID FROM VEHICLE WHERE UNIT_ID= ", iUnitId);
            }
            else if (String.Compare(sUnitType, "SU", true) == 0)
            {
                sSql = string.Concat("SELECT E.STATE_ID FROM ENTITY E INNER JOIN OTHER_UNIT O ON E.ENTITY_ID = O.ENTITY_ID WHERE O.OTHER_UNIT_ID= ", iUnitId);
            }
            else if (String.Compare(sUnitType, "P", true) == 0)
            {
                sSql = string.Concat(" SELECT STATE_ID FROM PROPERTY_UNIT WHERE PROPERTY_ID= ", iUnitId);
            }
            else if (String.Compare(sUnitType, "S", true) == 0)
            {
                sSql = string.Concat("SELECT STATE_ID FROM SITE_UNIT WHERE SITE_ID= ", iUnitId);
            }

            if (sSql.Length > 0)
            {
                iStateRowId = DbFactory.ExecuteAsType<int>(ClaimData.Context.DbConnLookup.ConnectionString, sSql);
            }

            return iStateRowId;
        }

        /// <summary>
        /// Gets the validation failed message.
        /// </summary>
        /// <param name="sFailedPoliciesNames">The s failed policies names.</param>
        /// <returns></returns>
        private string GetValidationFailedMessage(string sFailedPoliciesNames)
        {
            StringBuilder sbMessage = new($"Policy validation failed for Policies {sFailedPoliciesNames}: Please verify following parameters-<br/>");
            sbMessage.Append("Policy status should be In-Effect <br/>");
            sbMessage.Append("Policy should be primary policy <br/>");
            sbMessage.Append("Date Of Claim/Event should be between Policy effective and expiration date <br/>");
            sbMessage.Append("Policy LOB should be same as Claim LOB(In case of External Policy) <br/>");
            if (int.Equals(ClaimData.Context.InternalSettings.SysSettings.UseMultiCurrency, -1))
            {
                sbMessage.Append("Policy currency of all attached policies(If multiple) should be same");
            }
            else
            {
                sbMessage.Append("Policy currency should be same as Base currency");
            }

            return sbMessage.ToString();
        }

        private void InitializeClaimData()
        {
            base.InitNew();
            ClaimData.LineOfBusCode = m_LOB;
            objSysSettings = ClaimData.Context.InternalSettings.SysSettings;
            ClaimData.NavType = ClaimNavType.ClaimNavLOB;

            if (m_ParentId > 0)
            {
                (Data as INavigation).Filter = "EVENT_ID=" + m_ParentId;
            }

            if (!string.IsNullOrEmpty(m_ClaimLimitFilter))
            {
                (ClaimData as INavigation).Filter += m_ParentId > 0 ? $" AND {m_ClaimLimitFilter}" : m_ClaimLimitFilter;
            }

            m_ParentId = Math.Max(m_ParentId, 0);
            ClaimData.EventId = m_ParentId;
        }

        private void InitializeClaimLimitFilter()
        {
            if (objLobSettings.ClmAccLmtFlag && objLimits != null)
            {
                string[,] arr = objLimits.ClaimStatusTypeAccessList(m_LOB);
                if (arr.Length != 0)
                {
                    m_ClaimLimitFilter = BuildClaimLimitFilter(arr);
                }
            }
        }

        private void InitializeFinancialData()
        {
            m_objFinancialData = new FinancialData(base.ClientId, base.Adaptor.ConnectionString);
            int codeId = Conversion.ConvertStrToBool(ClaimData.Context.InternalSettings.SysSettings.FilterfinancialkeywithPolicyLOB.ToString())
                ? ((Application.Claim)(this.RequestData.ViewModel)).PolicyLOBCode.Id
                : ((Application.Claim)(this.RequestData.ViewModel)).ClaimTypeCode.Id;

            int defaultCodeId = ClaimData.Context.LocalCache.GetCodeId("GC", "LINE_OF_BUSINESS");
            if (codeId != 0)
            {
                if (ClaimData.Context.InternalSettings.SysSettings.FilterfinancialkeywithPolicyLOB != 0)
                {
                    m_objFinancialData.GetFinancialKeyFromPolicyLOB(codeId, defaultCodeId);
                }
                else
                {
                    m_objFinancialData.GetFinancialKeyFromClaimType(codeId, defaultCodeId);
                }
            }
            else
            {
                m_objFinancialData.GetFinancialKeyFromClaimType(-1, defaultCodeId);
            }

            ClaimData.FinancialData = m_objFinancialData;
        }

        private void InitializeLOBAndSettings()
        {
            m_LOB = m_fda.Factory.Context.LocalCache.GetCodeId("GC", "LINE_OF_BUSINESS");
            objLobSettings = m_fda.Factory.Context.InternalSettings.ColLobSettings[m_LOB];
        }

        private void InitializeParentId()
        {
            string eventIdText = base.GetSysExDataNodeText("EventId");
            if (!string.IsNullOrEmpty(eventIdText))
            {
                this.m_ParentId = Convert.ToInt32(eventIdText);
            }
        }

        /// <summary>
        /// Determines whether [is dupe claim].
        /// </summary>
        /// <returns></returns>
        private bool IsDupeClaim()
        {
            Event objEvent = (ClaimData.Parent as Event);
            string SQL;
            int iDupNumDays;
            int iDupPayCriteria;

            if (!objLobSettings.DuplicateFlag)
            {
                return false;
            }

            //User already saw dup popup and is choosing to proceed.
            if (base.GetSysExDataNodeText("dupeoverride") != null && base.GetSysExDataNodeText("dupeoverride") == "IsSaveDup")  //If user saves Duplicate Claim.
            {
                return false;
            }

            iDupNumDays = objLobSettings.DupNumDays;
            iDupPayCriteria = objLobSettings.DupPayCriteria;
            switch (iDupPayCriteria)
            {
                case 0: //No Additional Criteria
                    SQL = @"SELECT CLAIM.CLAIM_ID
						FROM CLAIM, EVENT 
						WHERE CLAIM.LINE_OF_BUS_CODE =" + ClaimData.LineOfBusCode
                        + " AND CLAIM.CLAIM_TYPE_CODE = " + ClaimData.ClaimTypeCode
                        + " AND CLAIM.EVENT_ID = EVENT.EVENT_ID "
                        + " AND EVENT.DEPT_EID = " + objEvent.DeptEid
                        + " AND EVENT.DATE_OF_EVENT = '" + objEvent.DateOfEvent + "'"
                        + " AND CLAIM.DATE_OF_CLAIM = '" + ClaimData.DateOfClaim + "'";
                    break;

                case 1: //Department and Event Date within X Days
                    SQL = @"SELECT CLAIM.CLAIM_ID
						FROM CLAIM, EVENT
						WHERE CLAIM.LINE_OF_BUS_CODE =" + ClaimData.LineOfBusCode
                        + " AND CLAIM.EVENT_ID = EVENT.EVENT_ID "
                        + " AND EVENT.DEPT_EID = " + objEvent.DeptEid
                        + " AND EVENT.DATE_OF_EVENT >= '" + Conversion.ToDbDate(Conversion.ToDate(objEvent.DateOfEvent).AddDays(-iDupNumDays)) + "'"
                        + " AND EVENT.DATE_OF_EVENT <= '" + Conversion.ToDbDate(Conversion.ToDate(objEvent.DateOfEvent).AddDays(iDupNumDays)) + "'";
                    break;

                case 2: //Operation Org Level and Event Date within X Days
                    string sAbbreviation = string.Empty;
                    string sName = string.Empty;
                    int iParentId = 0;
                    Cache.GetParentOrgInfo(objEvent.DeptEid, 1007, ref sAbbreviation, ref sName, ref iParentId);
                    SQL = @"SELECT CLAIM.CLAIM_ID
						FROM CLAIM, EVENT, ORG_HIERARCHY
						WHERE CLAIM.LINE_OF_BUS_CODE = " + ClaimData.LineOfBusCode
                        + " AND CLAIM.EVENT_ID = EVENT.EVENT_ID "
                        + " AND EVENT.DEPT_EID = ORG_HIERARCHY.DEPARTMENT_EID "
                        + " AND ORG_HIERARCHY.OPERATION_EID = " + iParentId
                        + " AND EVENT.DATE_OF_EVENT >= '" + Conversion.ToDbDate(Conversion.ToDate(objEvent.DateOfEvent).AddDays(-iDupNumDays)) + "'"
                        + " AND EVENT.DATE_OF_EVENT <= '" + Conversion.ToDbDate(Conversion.ToDate(objEvent.DateOfEvent).AddDays(iDupNumDays)) + "'";
                    break;

                case 3: //Dept, Clm Type and Event Date within X Days
                    SQL = @"SELECT CLAIM.CLAIM_ID
						FROM CLAIM, EVENT 
						WHERE CLAIM.LINE_OF_BUS_CODE =" + ClaimData.LineOfBusCode
                        + " AND CLAIM.CLAIM_TYPE_CODE = " + ClaimData.ClaimTypeCode
                        + " AND CLAIM.EVENT_ID = EVENT.EVENT_ID "
                        + " AND EVENT.DEPT_EID = " + objEvent.DeptEid
                        + " AND EVENT.DATE_OF_EVENT >= '" + Conversion.ToDbDate(Conversion.ToDate(objEvent.DateOfEvent).AddDays(-iDupNumDays)) + "'"
                        + " AND EVENT.DATE_OF_EVENT <= '" + Conversion.ToDbDate(Conversion.ToDate(objEvent.DateOfEvent).AddDays(iDupNumDays)) + "'";
                    break;

                case 4:
                    List<int> policyIds = new();
                    int iprevClaimPolicyCount;
                    foreach (ClaimXPolicy ClaimDataXPolicy in ClaimData.ClaimPolicyList)
                    {
                        iprevClaimPolicyCount = ClaimData.Context.DbConnLookup.ExecuteInt("SELECT Count(CLAIM_X_POLICY.ROW_ID) FROM CLAIM , CLAIM_X_POLICY WHERE CLAIM_X_POLICY.Claim_ID = Claim.Claim_ID AND Claim.CLAIM_ID=" + ClaimData.ClaimId + " AND CLAIM_X_POLICY.POLICY_ID = " + ClaimDataXPolicy.PolicyId);
                        if (iprevClaimPolicyCount == 0)
                        {
                            policyIds.Add(ClaimDataXPolicy.PolicyId);
                        }
                    }

                    string sClaimPolicyList = policyIds.Count > 0 ? string.Join(',', policyIds) : "0";

                    SQL = @"SELECT DISTINCT CLAIM.CLAIM_ID AS CLAIM_ID, POLICY.POLICY_SYMBOL AS SYMBOL, POLICY.POLICY_NUMBER AS POL_NBR, POLICY.MODULE AS MODULE FROM CLAIM, EVENT, CLAIM_X_POLICY, POLICY WHERE CLAIM.LINE_OF_BUS_CODE =" + ClaimData.LineOfBusCode
                        + " AND CLAIM.CLAIM_TYPE_CODE = " + ClaimData.ClaimTypeCode
                        + " AND CLAIM.EVENT_ID = EVENT.EVENT_ID AND CLAIM.CLAIM_ID = CLAIM_X_POLICY.CLAIM_ID AND CLAIM_X_POLICY.POLICY_ID = POLICY.POLICY_ID "
                        + " AND POLICY.POLICY_NUMBER IN (SELECT DISTINCT(POLICY_NUMBER) FROM POLICY WHERE POLICY_ID in (" + sClaimPolicyList + ")) "
                        + " AND EVENT.DATE_OF_EVENT >= '" + Conversion.ToDbDate(Conversion.ToDate(objEvent.DateOfEvent).AddDays(-iDupNumDays)) + "'"
                        + " AND EVENT.DATE_OF_EVENT <= '" + Conversion.ToDbDate(Conversion.ToDate(objEvent.DateOfEvent).AddDays(iDupNumDays)) + "'";

                    break;

                default:
                    SQL = @"SELECT CLAIM.CLAIM_ID
						FROM CLAIM, EVENT 
						WHERE CLAIM.LINE_OF_BUS_CODE =" + ClaimData.LineOfBusCode
                        + " AND CLAIM.CLAIM_TYPE_CODE = " + ClaimData.ClaimTypeCode
                        + " AND CLAIM.EVENT_ID = EVENT.EVENT_ID "
                        + " AND EVENT.DEPT_EID = " + objEvent.DeptEid
                        + " AND EVENT.DATE_OF_EVENT = '" + objEvent.DateOfEvent + "'"
                        + " AND CLAIM.DATE_OF_CLAIM = '" + ClaimData.DateOfClaim + "'";
                    break;
            }

            using DbReader rdr = ClaimData.Context.DbConnLookup.ExecuteReader(SQL);
            if (!rdr.Read())
            {
                return false;
            }

            base.ResetSysExData("dupeoverride", string.Empty);
            List<int> claimsIds = new();
            while (rdr.Read())
            {
                claimsIds.Add(rdr.GetInt("CLAIM_ID"));
            }

            base.ResetSysExData("dupeoverride", string.Join(',', claimsIds));

            return true;
        }

        private bool IsDuplicate()
        {
            return objLobSettings.ClmAccLmtFlag && objLimits != null && ((ClaimData.IsNew && !objLimits.ClaimCreateAllowed(ClaimData.LineOfBusCode, ClaimData.ClaimTypeCode, ClaimData.ClaimStatusCode, objLobSettings.ClmAccLmtUsrFlag)) || !ClaimData.IsNew && !objLimits.ClaimCreateAllowed(ClaimData.LineOfBusCode, ClaimData.ClaimTypeCode, ClaimData.ClaimStatusCode, objLobSettings.ClmAccLmtUsrFlag));
        }

        /// <summary>
        /// This method is used to check whether the policy is from STAGING or not.
        /// </summary>
        /// RMA-26212 pkandhari
        private void IsPolicyFromStaging()
        {
            string sPolicyFromStaging = string.Empty;
            foreach (ClaimXPolicy item in ClaimData.ClaimPolicyList)
            {
                bool value = false;
                string sSQL = "SELECT SHORT_CODE FROM CODES WHERE CODE_ID IN (SELECT POLICY_SYSTEM_CODE FROM POLICY_X_WEB WHERE POLICY_SYSTEM_ID IN "
                       + " (SELECT POLICY_SYSTEM_ID FROM POLICY WHERE POLICY_ID = " + item.PolicyId + "))";

                string sShortCode = ClaimData.Context.DbConn.ExecuteString(sSQL);

                if (sShortCode.ToUpper() == "STAGING")
                {
                    value = true;
                }

                sPolicyFromStaging = $"{sPolicyFromStaging};{item.PolicyId}|{value}";
            }

            base.ResetSysExData("PolicyFromStaging", sPolicyFromStaging.Trim(';'));
        }

        private void KillClaimNodes()
        {
            if (ClaimData.Context.InternalSettings.ColLobSettings[m_LOB].ClmProgressNotesFlag.Equals(0))
            {
                base.AddKillNode("enhancednotes");
            }

            if (ClaimData.Context.InternalSettings.ColLobSettings[m_LOB].ClmCommentsFlag == 0)
            {
                base.AddKillNode("comments");
            }

            int iUseISOSubmission = ClaimData.Context.InternalSettings.ColLobSettings[m_LOB].ClmISOSubmissionFlag;
            if (iUseISOSubmission == 0 || iUseISOSubmission.ToString() == null)
            {
                base.AddKillNode("iso");
            }

            if (!ClaimData.Context.InternalSettings.SysSettings.ClaimActivityLog || !Adaptor.UserLogin.IsAllowedEx(RMB_ClaimActLog_GC))
            {
                base.AddKillNode("claimActLog");
            }
            else
            {
                base.AddDisplayNode("claimActLog");
            }
            if (!ClaimData.Context.InternalSettings.SysSettings.OpenPointPolicy)
            {
                base.AddKillNode("multipolicyidbtnopenpointpolicy");
            }
            else
            {
                base.AddDisplayNode("multipolicyidbtnopenpointpolicy");
            }
        }

        private void ModifyBesControls()
        {
            if (!(Adaptor.UserLogin.objRiskmasterDatabase.OrgSecFlag && Adaptor.UserLogin.objRiskmasterDatabase.ConfClaimFlag == -2 && ClaimData.Context.RMUser.IsAllowedEx(27000)))
            {
                base.AddKillNode("confrecflag");
            }
        }

        private void ModifyClosedClaimNodes()
        {
            if (ClaimData.Context.InternalSettings.CacheFunctions.GetRelatedCodeID(ClaimData.ClaimStatusCode) != 8)
            {
                ClaimData.DttmClosed = string.Empty;
            }

            int bClosedCodeId = ClaimData.Context.LocalCache.GetCodeId("C", "Status");
            bool claimCloseStatus = (ClaimData.Context.LocalCache.GetRelatedCodeId(ClaimData.ClaimStatusCode) == bClosedCodeId);
            if (!claimCloseStatus)
            {
                base.AddReadOnlyNode("methodclosedcode");
                base.AddReadOnlyNode("btn_methodclosedcode");
            }
        }

        private void ModifyControls()
        {
            if (ClaimData.ClaimId > 0)
            {
                this.GetFraudScoreRangeType(ClaimData.FraudScore);
            }

            ModifyPolicyControls();
            ModifyControlsOnPermission();
            ModifyBesControls();

            if (ClaimData.Context.InternalSettings.SysSettings.EnableCustomHierarchy == -1)
            {
                string sTableName = m_fda.Factory.Context.LocalCache.GetTableName(ClaimData.Context.InternalSettings.SysSettings.ClaimLinkLevel);
                base.ModifyControlProperties("claim_customhierarchy", "orglevel", sTableName);
            }
            else
            {
                base.AddKillNode("claim_customhierarchy");
            }

            if (this.CurrentAction == EnumFormActionType.AddNew && ClaimData.Context.InternalSettings.SysSettings.DefaultTimeFlag == -1)
            {
                base.ModifyControlProperties("SysNotReqNew", "value", "claimnumber|ev_eventnumber");
            }

            if (!ClaimData.IsNew && !ClaimData.Context.RMUser.IsAllowedEx(this.SecurityId, FormBase.RMO_ALLOW_EDIT_EVENT_NUM))
            {
                base.ModifyControlProperties("ev_eventnumber", "readonly", "true");
            }

            if (this.CurrentAction == EnumFormActionType.AddNew)
            {
                string objEventNode = base.GetSysExDataNodeText("EventId");
                if (objEventNode != null && ClaimData.EventId == 0)
                {
                    ClaimData.EventId = Convert.ToInt32(objEventNode);
                }

                base.ResetSysExData("NewClaim", "1");
            }
            else
            {
                base.ResetSysExData("NewClaim", "0");
            }
        }

        private void ModifyControlsOnPermission()
        {
            if (!ClaimData.Context.RMUser.IsAllowedEx(FormBase.RMO_SEARCH, FormBase.RMO_CLAIM_SEARCH))
            {
                base.AddKillNode("search");
            }
            if (!ClaimData.Context.RMUser.IsAllowedEx(FormBase.RMO_LOOKUP, FormBase.RMO_CLAIM_SEARCH))
            {
                base.AddKillNode("lookupux");
            }
            if (!Adaptor.UserLogin.IsAllowedEx(RMBClaimNotesGC) && !base.KillNodes.Contains("comments"))
            {
                base.AddKillNode("comments");
            }
        }

        private void ModifyPolicyControls()
        {
            if (objLobSettings.UseEnhPolFlag.Equals(-1))
            {
                base.ModifyControlProperties("primarypolicyid", "idref", "/Instance/Claim/PrimaryPolicyIdEnh");
                base.ModifyControlProperties("primarypolicyid", "ref", "/Instance/Claim/PrimaryPolicyIdEnh/@defaultdetail");
                base.ResetSysExData("UseEnhPolFlag", "-1");
            }
            else if (!ClaimData.FinancialData.FinancialKey.PolicyCvgRowId)
            {
                base.ModifyControlProperties("primarypolicyid", "idref", "/Instance/Claim/PrimaryPolicyId");
                base.ModifyControlProperties("primarypolicyid", "ref", "/Instance/Claim/PrimaryPolicyId/@defaultdetail");
                base.ResetSysExData("UseEnhPolFlag", "0");
                base.AddKillNode("multipolicyid");
                base.ResetSysExData("UseAdvancedClaim", "0");
                base.AddKillNode("btnPolicy");
            }
            else
            {
                base.ResetSysExData("UseAdvancedClaim", "-1");
                base.AddKillNode("primarypolicyid");
                if (ClaimData.Context.InternalSettings.SysSettings.OpenPointPolicy)
                {
                    base.ModifyControlProperties("multipolicyid", "showpolicyinpoint", "true");
                }
                else
                {
                    base.ModifyControlProperties("multipolicyid", "showpolicyinpoint", "false");
                }
                base.AddKillNode("btnClaimPolicy");
            }
        }

        private void ProcessCueControls()
        {
            if (!ClaimData.Context.InternalSettings.SysSettings.UseCLUEReportingFields)
            {
                base.AddKillNode("ClueFaultInd");
                base.AddKillNode("ClueLossofDispos");
                base.AddKillNode("ClueReportingStatus");
                base.AddKillNode("ClueRemovalReason");
            }
            else
            {
                base.AddDisplayNode("ClueFaultInd");
                base.AddDisplayNode("ClueLossofDispos");
                base.AddDisplayNode("ClueReportingStatus");
                base.AddDisplayNode("ClueRemovalReason");
            }
        }

        private void ProcessDiaryNodes()
        {
            base.ResetSysExData("DeleteAllClaimDiaries", ClaimData.Context.InternalSettings.SysSettings.DeleteAllClaimDiaries == 0 ? "false" : "true");

            if (!this.ClaimData.Context.RMUser.IsAllowed(FormBase.RMO_DELETE_ALL_DIARIES))
            {
                base.AddKillNode("deletealldiaries");
            }
        }

        private void ProcessEventOnPremise(Event objEvent)
        {
            CreateSysExData("EventOnPremiseChecked", "false");
            if (base.GetSysExDataNodeText("EventOnPremiseChecked").Equals("true", StringComparison.InvariantCultureIgnoreCase))
            {
                PopulateEventDetailLocation(objEvent);
                base.ResetSysExData("EventOnPremiseChecked", "false");
            }
        }

        private void ProcessLSSNodes()
        {
            try
            {
                bool bLSSEnable = ClaimData.Context.InternalSettings.SysSettings.RMXLSSEnable;
                if (!bLSSEnable)
                {
                    base.AddKillNode("lssclaimind");
                }
            }
            catch
            {
                base.AddKillNode("lssclaimind");
            }
        }

        private void ProcessNewClaimsNodes(Event objEvent)
        {
            if (!ClaimData.IsNew)
            {
                if (!objEvent.Context.RMUser.IsAllowedEx(this.SecurityId, RMO_ALLOW_EDIT_EVENT_NUM))
                    base.AddReadOnlyNode("ev_eventnumber");
                if (!objEvent.Context.RMUser.IsAllowedEx(GC_RESERVE, RMO_VIEW))
                    base.AddKillNode("finreserve");
            }
            else if ((objEvent.EventId == 0 && !objEvent.Context.RMUser.IsAllowedEx(this.SecurityId, RMO_ALLOW_ENTRY_EVENT_NUM))
                    || (objEvent.EventId != 0 && !objEvent.Context.RMUser.IsAllowedEx(this.SecurityId, RMO_ALLOW_EDIT_EVENT_NUM)))
                base.AddReadOnlyNode("ev_eventnumber");
        }

        private void ProcessNodes(Event objEvent)
        {
            if (!objSysSettings.AutoFROIACORDFlag)
            {
                base.AddKillNode("emailaddresses");
            }
            if (ClaimData.ReserveCurrentList.Count > 0)
            {
                base.AddReadOnlyNode("policyLOBCode");
            }
            if (objEvent.Context.InternalSettings.SysSettings.AutoPopulateDpt == 0)
            {
                base.ModifyControlProperties("ev_depteid", "required", "yes");
            }

            if (ClaimData.FinancialData.FinancialKey.PolicyCvgRowId)
            {
                base.AddKillChildNode("claimpolicy");
            }
            else
            {
                base.AddKillChildNode("claimxpolicy");
            }

            int Attachment = FormBase.RMO_ATTACHMENT;
            int Annotate = FormBase.RMO_ATTACHMENT_ANNOTATE;
            int addAttachment = FormBase.RMO_ATTACHMENT_ADD;
            if (ClaimData.Context.InternalSettings.SysSettings.UseXybionDocumentInterface || !Adaptor.UserLogin.IsAllowedEx(this.m_SecurityId, Attachment) || !Adaptor.UserLogin.IsAllowedEx((this.m_SecurityId + Attachment) * 100 + Annotate) || !Adaptor.UserLogin.IsAllowedEx((this.m_SecurityId + Attachment) * 100 + addAttachment))
            {
                base.AddKillNode("annotate");
            }
            if (this.bIsNew)
            {
                CreateSysExData("isNew", "true");
            }

            if (!ClaimData.Context.InternalSettings.SysSettings.UsePremonition)
            {
                base.AddKillNode("premonition");
            }
        }

        private void ProcessPointClaimEventSetting()
        {
            if (ClaimData.Context.InternalSettings.SysSettings.UsePolicyInterface)
            {
                if (ClaimData.Context.InternalSettings.SysSettings.PolicyCvgType == 0)
                {
                    base.ResetSysExData("PointClaimEventSetting", "true");
                }
                else if (ClaimData.Context.InternalSettings.SysSettings.PolicyCvgType == 1)
                {
                    base.ResetSysExData("PointClaimEventSetting", "false");
                }
            }
        }

        private void ProcessPolicies()
        {
            List<int> policies = new();
            if (m_objFinancialData.FinancialKey.PolicyCvgRowId)
            {
                hSetPoliciesAdded = new HashSet<int>();
                if (base.GetSysExDataNodeText("ClaimPolicyListCodeId") != null)
                {
                    string sClaimPolicyList = base.GetSysExDataNodeText("ClaimPolicyListCodeId");
                    policies = sClaimPolicyList.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(Int32.Parse).ToList();
                }

                policies.ForEach(policy =>
                {
                    bool bAdd = true;
                    foreach (ClaimXPolicy OClaimXPolicy in ClaimData.ClaimPolicyList)
                    {
                        if (policy == OClaimXPolicy.PolicyId)
                        {
                            bAdd = false;
                            break;
                        }
                    }
                    if (bAdd)
                    {
                        ClaimXPolicy ClaimDataXPolicy = ClaimData.ClaimPolicyList.AddNew();
                        ClaimDataXPolicy.PolicyId = policy;
                        hSetPoliciesAdded.Add(ClaimDataXPolicy.PolicyId);
                    }
                    else if (ClaimData.ClaimId > 0 && ValidateNewCoverageDwnloadedOnClaim(ClaimData.ClaimId, policy))
                    {
                        hSetPoliciesAdded.Add(policy);
                    }
                });

                IEnumerable<int> claimPolicyList = ClaimData.ClaimPolicyList.Cast<ClaimXPolicy>().Select(x => x.PolicyId);
                IEnumerable<int> policyToBeRemoved = claimPolicyList.Where(x => !policies.Contains(x));
                policyToBeRemoved.ForEach(policy =>
                {
                    ClaimData.ClaimPolicyList.Cast<ClaimXPolicy>().Where(x => x.PolicyId == policy).ForEach(policy =>
                    {
                        ClaimData.ClaimPolicyList.Remove(policy.RowId);
                        arrPoliciesDeleted.Add(policy.PolicyId);
                    });
                });
            }
        }

        private void ProcessPolicyControls()
        {
            if (ClaimData.FinancialData.FinancialKey.PolicyCvgRowId && (ClaimData.Context.InternalSettings.SysSettings.UsePolicyInterface))
            {
                if (ClaimData.Context.InternalSettings.SysSettings.FNOLReserve)
                {
                    if (ClaimData.IsNew || ClaimData.PrimaryPolicyId == 0 || Data.Context.InternalSettings.CacheFunctions.GetShortCode(Data.Context.InternalSettings.CacheFunctions.GetRelatedCodeID(ClaimData.ClaimStatusCode)) == "C")
                    {
                        base.AddKillNode("fnolReserve");
                    }
                    else
                    {
                        base.AddDisplayNode("fnolReserve");
                    }
                }
                else
                {
                    base.AddKillNode("fnolReserve");
                }
                base.AddDisplayNode("noticedate");
                base.AddDisplayNode("errordate");
                base.AddDisplayNode("underlyinglossdate");
            }
            else
            {
                base.AddKillNode("fnolReserve");
                base.AddKillNode("noticedate");
                base.AddKillNode("errordate");
                base.AddKillNode("underlyinglossdate");
            }
        }

        private void ProcessPolicyRecordSummary()
        {
            if (!IsRecordSummary)
            {
                RenderPolicyList();
            }
            else
            {
                CommonForm cm = new(m_fda);
                cm.RenderPolicyListRecordSummary((Claim)this.Data);
            }
        }

        /// <summary>
        /// Renders the policy list.
        /// </summary>
        private void RenderPolicyList()
        {
            string sCodeId = string.Empty;
            Policy objPolicy = (Policy)m_fda.Factory.GetDataModelObject("Policy", false);
            string sPolicies = string.Empty;
            List<Dictionary<string, string>> spolicyDetails = new();

            try
            {
                foreach (ClaimXPolicy ClaimDataXPolicy in ClaimData.ClaimPolicyList)
                {
                    if (ClaimDataXPolicy.PolicyId != 0)
                    {
                        sCodeId = string.IsNullOrEmpty(sCodeId) ? ClaimDataXPolicy.PolicyId.ToString() : $"{sCodeId} {ClaimDataXPolicy.PolicyId}";
                    }

                    objPolicy.MoveTo(ClaimDataXPolicy.PolicyId);
                    if (objPolicy.PolicySystemId > 0)
                    {
                        Dictionary<string, string> spolicyData = new()
                    {
                        { "PolicyName", objPolicy.PolicyName },
                        { "PolicyNumber", objPolicy.PolicyNumber },
                        { "PolicySymbol", objPolicy.PolicySymbol },
                        { "PolicySystemId", objPolicy.PolicySystemId.ToString() },
                        { "MasterCompany", objPolicy.MasterCompany },
                        { "LocationCompany", objPolicy.LocationCompany },
                        { "Module", objPolicy.Module }
                    };
                        sPolicies = GetPolicyFormat(objPolicy, sPolicies);
                        spolicyDetails.Add(spolicyData);
                    }
                    else
                    {
                        sPolicies = string.IsNullOrEmpty(sPolicies) ? objPolicy.PolicyName : $"{sPolicies}~~{objPolicy.PolicyName}";
                    }
                }

                base.ResetSysExData("ClaimPolicyListCodeId", sCodeId);
                base.ResetSysExData("ClaimPolicyList", sPolicies);
                base.ResetSysExData("hdn_policyDetails", spolicyDetails);
            }
            catch (Exception exception)
            {
                this.Errors.Add(exception, exception.Message, BusinessAdaptorErrorType.Error);
            }
        }

        /// <summary>
        /// Reserves the exist on policy.
        /// </summary>
        private void ReserveExistOnPolicy()
        {
            string ReserveExistOnPolicy = string.Empty;
            foreach (ClaimXPolicy item in ClaimData.ClaimPolicyList)
            {
                bool value = false;
                string sql = "SELECT COUNT(1) FROM RESERVE_CURRENT inner join COVERAGE_X_LOSS on"
                        + " RESERVE_CURRENT.POLCVG_LOSS_ROW_ID = COVERAGE_X_LOSS.CVG_LOSS_ROW_ID"
                        + " inner join POLICY_X_CVG_TYPE on COVERAGE_X_LOSS.POLCVG_ROW_ID = POLICY_X_CVG_TYPE.POLCVG_ROW_ID"
                        + " inner join POLICY_X_UNIT on POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID= POLICY_X_UNIT.POLICY_UNIT_ROW_ID"
                        + " WHERE RESERVE_CURRENT.CLAIM_ID = " + ClaimData.ClaimId + " AND POLICY_X_UNIT.POLICY_ID = " + item.PolicyId;

                int iTransCount = ClaimData.Context.DbConn.ExecuteInt(sql);


                if (iTransCount > 0)
                {
                    value = true;
                }

                ReserveExistOnPolicy = string.IsNullOrEmpty(ReserveExistOnPolicy) ? $"{item.PolicyId}|{value}" : $"{ReserveExistOnPolicy};{item.PolicyId}|{value}";

            }

            base.ResetSysExData("ReserveExistOnPolicy", ReserveExistOnPolicy);

        }

        private void ResetSysExEnhPolicyData(PolicyEnh objPolicy)
        {
            objPolicy.MoveTo(ClaimData.PrimaryPolicyIdEnh);
            SortedList objPolicyXTermEnhSorted = new();
            foreach (PolicyXTermEnh objPolicyXTermEnh in objPolicy.PolicyXTermEnhList)
            {
                string sKeyValue = objPolicyXTermEnh.DttmRcdAdded;
                objPolicyXTermEnhSorted.Add(sKeyValue, objPolicyXTermEnh);
            }

            PolicyXTermEnh objPolicyXTermEnhProper = (PolicyXTermEnh)objPolicyXTermEnhSorted.GetByIndex(objPolicyXTermEnhSorted.Count - 1);

            if (!string.IsNullOrEmpty(objPolicyXTermEnhProper.EffectiveDate))
            {
                string primaryPolicyEffectiveDate = Conversion.ToDate(objPolicyXTermEnhProper.EffectiveDate).ToShortDateString();
                base.ResetSysExData("PrimaryPolicyEffectiveDate", primaryPolicyEffectiveDate);
            }
            else
            {
                base.ResetSysExData("PrimaryPolicyEffectiveDate", string.Empty);
            }

            if (!string.IsNullOrEmpty(objPolicyXTermEnhProper.ExpirationDate))
            {
                string primaryPolicyExpirationDate = Conversion.ToDate(objPolicyXTermEnhProper.ExpirationDate).ToShortDateString();
                base.ResetSysExData("PrimaryPolicyExpirationDate", primaryPolicyExpirationDate);
            }
            else
            {
                base.ResetSysExData("PrimaryPolicyExpirationDate", string.Empty);
            }
        }

        private void ResetSysExPolicyData()
        {
            if (ClaimData.FinancialData.FinancialKey.PolicyCvgRowId)
            {
                return;
            }

            if (Conversion.ConvertStrToBool(ClaimData.Context.InternalSettings.ColLobSettings[ClaimData.LineOfBusCode].UseEnhPolFlag.ToString()))
            {
                using PolicyEnh objPolicy = (PolicyEnh)m_fda.Factory.GetDataModelObject("PolicyEnh", false);
                if (ClaimData.PrimaryPolicyIdEnh != default)
                {
                    ResetSysExEnhPolicyData(objPolicy);
                }
                else
                {
                    base.ResetSysExData("PrimaryPolicyExpirationDate", string.Empty);
                    base.ResetSysExData("PrimaryPolicyEffectiveDate", string.Empty);
                }
                bool claimTriggerClaimFlag = objPolicy.TriggerClaimFlag;
                base.ResetSysExData("ClaimTriggerClaimFlag", claimTriggerClaimFlag.ToString());
            }
            else
            {
                using Policy objPolicy = (Policy)m_fda.Factory.GetDataModelObject("Policy", false);
                if (ClaimData.PrimaryPolicyId != default)
                {
                    ResetSysExPolicyData(objPolicy);
                }
                else
                {
                    base.ResetSysExData("PrimaryPolicyExpirationDate", string.Empty);
                    base.ResetSysExData("PrimaryPolicyEffectiveDate", string.Empty);
                }
                bool claimTriggerClaimFlag = objPolicy.TriggerClaimFlag;
                base.ResetSysExData("ClaimTriggerClaimFlag", claimTriggerClaimFlag.ToString());
            }
        }

        private void ResetSysExPolicyData(Policy objPolicy)
        {
            objPolicy.MoveTo(ClaimData.PrimaryPolicyId);
            if (objPolicy.CurrencyCode != default && ClaimData.CurrencyType != default && objPolicy.CurrencyCode != ClaimData.CurrencyType)
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(Globalization.GetString("Validation.DifferentPolCurrency", base.ClientId)), BusinessAdaptorErrorType.Error);
            }

            if (!string.IsNullOrEmpty(objPolicy.EffectiveDate))
            {
                string primaryPolicyEffectiveDate = Conversion.ToDate(objPolicy.EffectiveDate).ToShortDateString();
                base.ResetSysExData("PrimaryPolicyEffectiveDate", primaryPolicyEffectiveDate);
            }
            else
            {
                base.ResetSysExData("PrimaryPolicyEffectiveDate", string.Empty);
            }

            if (!string.IsNullOrEmpty(objPolicy.ExpirationDate))
            {
                string primaryPolicyExpirationDate = Conversion.ToDate(objPolicy.ExpirationDate).ToShortDateString();
                base.ResetSysExData("PrimaryPolicyExpirationDate", primaryPolicyExpirationDate);
            }
            else
            {
                base.ResetSysExData("PrimaryPolicyExpirationDate", string.Empty);
            }
        }

        /// <summary>
        /// Saves the claimants.
        /// </summary>
        /// <param name="sPolicySystemType">Type of the s policy system.</param>
        /// <param name="ClaimData">The object claim.</param>
        /// <param name="ClaimantEid">The claimant eid.</param>
        /// <param name="bAddAsClaimant">if set to <c>true</c> [b add as claimant].</param>
        /// <param name="sPolicyInsuredasClaimant">The s policy insuredas claimant.</param>
        /// <param name="ClaimDataXPol">The object claim x pol.</param>
        private void SaveClaimants(string sPolicySystemType, Claim ClaimData, int ClaimantEid, bool bAddAsClaimant, string[] sPolicyInsuredasClaimant, ClaimXPolicy ClaimDataXPol)
        {
            int clmStatus = CommonFunctions.GetChildIDFromParent(Cache.GetTableId("CLAIMANT_STATUS"), Cache.GetCodeId("O", "CLAIMANT_STATUS_PARENT"), ClaimData.Context.DbConn.ConnectionString, base.ClientId);
            if (CommonFunctions.GetPolicySystemTypeIndicator(sPolicySystemType) == Constants.POLICY_SYSTEM_TYPE.POINT || CommonFunctions.GetPolicySystemTypeIndicator(sPolicySystemType) == Constants.POLICY_SYSTEM_TYPE.INTEGRAL)
            {
                bAddAsClaimant = sPolicyInsuredasClaimant != null && sPolicyInsuredasClaimant.Length > 0 && Array.IndexOf(sPolicyInsuredasClaimant, ClaimDataXPol.PolicyId.ToString()) > -1;
            }

            // add claimant based on the parameter bAddAsClaimant value
            if (bAddAsClaimant)
            {
                string sClaimantSQL = $"SELECT CLAIMANT_ROW_ID FROM CLAIMANT WHERE CLAIM_ID= {ClaimData.ClaimId} AND CLAIMANT_EID ={ClaimantEid}";
                using DbReader objRdr = DbFactory.GetDbReader(ClaimData.Context.DbConn.ConnectionString, sClaimantSQL);
                if (!objRdr.Read())
                {
                    using Claimant ClaimDataant = ClaimData.ClaimantList.AddNew();
                    ClaimDataant.ClaimantEid = ClaimantEid;
                    ClaimDataant.ClaimId = ClaimData.ClaimId;
                    ClaimDataant.FiringScriptFlag = 2;

                    if (!clmStatus.Equals(0) && ClaimDataant.ClaimantStatusCode == 0)
                    {
                        ClaimDataant.ClaimantStatusCode = clmStatus;
                    }

                    ClaimDataant.Save();
                }
            }

        }

        private void SaveOtherUnit(PolicyXUnit objPolicXUnit)
        {
            int iUnitRowId = 0;
            using (DbReader objReader = DbFactory.GetDbReader(ClaimData.Context.DbConn.ConnectionString, "SELECT ROW_ID FROM CLAIM_X_OTHERUNIT WHERE CLAIM_ID = " + ClaimData.ClaimId + " AND OTHER_UNIT_ID = " + objPolicXUnit.UnitId))
            {
                if (objReader.Read())
                {
                    iUnitRowId = Convert.ToInt32(objReader.GetValue(0));
                }
            }
            if (iUnitRowId == 0)
            {
                using ClaimXOtherUnit ClaimDataXOtherUnit = (ClaimXOtherUnit)ClaimData.Context.Factory.GetDataModelObject("ClaimXOtherUnit", false);
                ClaimDataXOtherUnit.ClaimId = ClaimData.ClaimId;
                ClaimDataXOtherUnit.OtherUnitId = objPolicXUnit.UnitId;
                ClaimDataXOtherUnit.Insured = true;
                ClaimDataXOtherUnit.Save();
            }
        }

        private void SavePropertyLoss(PolicyXUnit objPolicXUnit)
        {
            int iUnitRowId = GetUnitRowId(objPolicXUnit);
            if (iUnitRowId == 0)
            {
                using ClaimXPropertyLoss ClaimDataXPropertyLoss = (ClaimXPropertyLoss)ClaimData.Context.Factory.GetDataModelObject("ClaimXPropertyLoss", false);
                ClaimDataXPropertyLoss.ClaimId = ClaimData.ClaimId;
                ClaimDataXPropertyLoss.PropertyID = objPolicXUnit.UnitId;
                ClaimDataXPropertyLoss.Insured = true;
                ClaimDataXPropertyLoss.Save();
            }
        }

        private void SaveVehicle(PolicyXUnit objPolicXUnit)
        {
            int iUnitRowId = 0;
            using (DbReader objReader = DbFactory.GetDbReader(ClaimData.Context.DbConn.ConnectionString, "SELECT UNIT_ROW_ID FROM UNIT_X_CLAIM WHERE CLAIM_ID = " + ClaimData.ClaimId + " AND UNIT_ID = " + objPolicXUnit.UnitId))
            {
                if (objReader.Read())
                {
                    iUnitRowId = Convert.ToInt32(objReader.GetValue(0));
                }
            }

            if (iUnitRowId == 0)
            {
                using UnitXClaim objUnitXClaim = (UnitXClaim)ClaimData.Context.Factory.GetDataModelObject("UnitXClaim", false);
                using Vehicle objVehicle = (Vehicle)ClaimData.Context.Factory.GetDataModelObject("Vehicle", false);
                objVehicle.MoveTo(objPolicXUnit.UnitId);
                objUnitXClaim.ClaimId = ClaimData.ClaimId;
                objUnitXClaim.UnitId = objVehicle.UnitId;
                objUnitXClaim.Vin = objVehicle.Vin;
                objUnitXClaim.VehicleMake = objVehicle.VehicleMake;
                objUnitXClaim.VehicleYear = objVehicle.VehicleYear;
                objUnitXClaim.StateRowId = objVehicle.StateRowId;
                objUnitXClaim.HomeDeptEid = objVehicle.HomeDeptEid;
                objUnitXClaim.LicenseNumber = objVehicle.LicenseNumber;
                objUnitXClaim.UnitTypeCode = objVehicle.UnitTypeCode;
                objUnitXClaim.Insured = true;
                objUnitXClaim.Save();
            }
        }
        private void SetBaseCurrency(int iResCount, int iResCurrCount, int iBaseCurrCode)
        {
            if (iBaseCurrCode > 0)
            {
                SetBaseCurrency(iBaseCurrCode);
            }
            else
            {
                Errors.Add(Globalization.GetString("BaseCurrency.Error", base.ClientId), "Please set the Base Currency in the Utilities", BusinessAdaptorErrorType.Error);
            }

            if (iResCurrCount > 0 || ClaimData.ReserveCurrentList.Count > 0)
            {
                base.AddReadOnlyNode("currencytypetext");
            }
            if (iResCount > 0)
            {
                base.AddReadOnlyNode("currencytypetext");
            }
        }

        private void SetBaseCurrency(int iBaseCurrCode)
        {
            string sCurrency = ClaimData.Context.DbConn.ExecuteString("SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID=" + iBaseCurrCode);
            base.ResetSysExData("BaseCurrencyType", sCurrency.Split('|')[1]);
        }

        private void SetCatastropheNodes()
        {
            string CaterstropheDescription = string.Empty;
            string CaterstropheNumber = string.Empty;
            string s_cat = GetCatastropheNumber();
            if (s_cat.Contains("^*^*^"))
            {
                string[] sArrSeparator = { "^*^*^" };
                string[] a_cat;
                a_cat = GetCatastropheNumber().Split(sArrSeparator, StringSplitOptions.RemoveEmptyEntries);
                if (a_cat.Length > 0)
                {
                    CaterstropheNumber = a_cat[0];
                    if (a_cat.Length >= 1)
                    {
                        CaterstropheDescription = a_cat[1];
                    }
                }
            }
            else
            {
                CaterstropheNumber = s_cat;
            }

            if (!ClaimData.IsNew)
            {
                base.ResetSysExData("CatastropheNumber", CaterstropheNumber);
                base.ResetSysExData("CatastropheDescription", CaterstropheDescription);
            }
            else
            {
                string CatastropheNum = base.GetSysExDataNodeText("CatastropheNumber");
                string CatastropheDes = base.GetSysExDataNodeText("CatastropheDescription");
                base.ResetSysExData("CatastropheNumber", CatastropheNum);
                base.ResetSysExData("CatastropheDescription", CatastropheDes);
            }
        }

        private void SetCdtNode()
        {
            if (!objSysSettings.UseCDTIntegration)
            {
                base.AddKillNode("CDTIntegration");
            }
            else
            {
                base.ResetSysExData("CDTIntegrationURL", objSysSettings.CDTIntegrationURL);
            }
        }

        private void SetClaimCloseDate()
        {
            int ClosedClaimCodeId = ClaimData.Context.LocalCache.GetCodeId("C", "CLAIM_STATUS");

            if ((ClaimData.ClaimStatusCode) == ClosedClaimCodeId && string.IsNullOrEmpty(ClaimData.DttmClosed))
            {
                ClaimData.DttmClosed = this.OverRideDate.ToString();
            }
        }

        private void SetClaimCurrency(int iBaseCurrCode)
        {
            if (iBaseCurrCode > 0 && ClaimData.CurrencyType <= 0)
            {
                SetBaseCurrency(iBaseCurrCode);
                ClaimData.CurrencyType = iBaseCurrCode;
            }
            else
            {
                if (ClaimData.CurrencyType <= 0)
                {
                    Errors.Add(Globalization.GetString("BaseCurrency.Error", base.ClientId), "Please set the Base Currency in the Utilities", BusinessAdaptorErrorType.Error);
                }
            }
        }

        private void SetClaimNumber(Event objEvent, Dictionary<string, object> sqlParameters)
        {
            if (ClaimData.IsNew && !m_fda.UserLogin.IsAllowedEx(this.SecurityId, FormBase.RMO_CLAIM_NUMBER_ALLOW_ENTRY))
            {
                ClaimData.ClaimNumber = string.Empty;
            }
            else if (!ClaimData.IsNew && !m_fda.UserLogin.IsAllowedEx(this.SecurityId, FormBase.RMO_CLAIM_NUMBER_ALLOW_EDIT))
            {
                ClaimData.ClaimNumber = Convert.ToString(DbFactory.ExecuteScalar(objEvent.Context.DbConnLookup.ConnectionString, "SELECT CLAIM_NUMBER FROM CLAIM WHERE CLAIM_ID=~ClaimId~", sqlParameters));
            }
        }

        private void SetCurrencyType(int iResCount, int iResCurrCount)
        {
            int iBaseCurrCode = ClaimData.Context.InternalSettings.SysSettings.BaseCurrencyType;
            if (ClaimData.Context.InternalSettings.SysSettings.UseMultiCurrency != 0)
            {
                if (ClaimData.IsNew)
                {
                    SetClaimCurrency(iBaseCurrCode);
                }
                else
                {
                    SetBaseCurrency(iResCount, iResCurrCount, iBaseCurrCode);
                }
            }
            else
            {
                if (iBaseCurrCode > 0)
                {
                    SetBaseCurrency(iBaseCurrCode);
                    if (ClaimData.CurrencyType <= 0)
                    {
                        ClaimData.CurrencyType = iBaseCurrCode;
                    }

                    base.AddKillNode("currencytypetext");
                }
            }
        }

        private void SetDataForDownloadedPolicy(Event objEvent)
        {
            if (!string.IsNullOrEmpty(base.GetSysExDataNodeText("DownloadedPolicyId")))
            {
                int policyId = Convert.ToInt32(base.GetSysExDataNodeText("DownloadedPolicyId"));
                ClaimData.DateOfClaim = base.GetSysExDataNodeText("DateOfLoss");
                ClaimData.DateRptdToRm = base.GetSysExDataNodeText("ClaimDateReported");
                objEvent.DateOfEvent = base.GetSysExDataNodeText("DateOfLoss");
                base.ResetSysExData("ClaimPolicyList", this.GetSysExDataNodeText("PolicyName").ToUpper() + " " + base.GetSysExDataNodeText("PolicyNumber").ToUpper());
                ClaimData.ClaimStatusCode = ClaimData.Context.LocalCache.GetCodeId("O", "CLAIM_STATUS");
                base.ResetSysExData("ClaimPolicyListCodeId", policyId.ToString());
                ClaimData.PolicyLOBCode = Conversion.ConvertStrToInteger(base.GetSysExDataNodeText("PolicyLobCode"));
                ClaimData.CurrencyType = Conversion.ConvertStrToInteger(base.GetSysExDataNodeText("PolicyCurrency"));
                base.ResetSysExData("AddNotesForExcludedDriver", policyId.ToString());
                string isAddPolicyInsuredAsClaimant = base.GetSysExDataNodeText("isAddPolicyInsuredAsClaimant");
                if (isAddPolicyInsuredAsClaimant == bool.TrueString.ToLower())
                {
                    base.ResetSysExData("AddPolicyInsuredAsClaimant", policyId.ToString());
                }
                this.ResetSysExData("Source", string.Empty);
                this.ResetSysExData("DownloadedPolicyId", string.Empty);
                this.ResetSysExData("DateOfLoss", string.Empty);
                this.ResetSysExData("PolicyCurrency", string.Empty);
                this.ResetSysExData("PolicyLobCode", string.Empty);
                this.ResetSysExData("PolicyNumber", string.Empty);
                this.ResetSysExData("PolicyName", string.Empty);
                this.ResetSysExData("isAddPolicyInsuredAsClaimant", string.Empty);
            }
        }

        private void SetDateReported()
        {
            var ClaimDateRptTypeSetting = ClaimData.Context.InternalSettings.SysSettings.ClaimDateRptType.ToString();
            if ((ClaimData.DateRptdToRm == "" && ClaimData.ClaimId < 0) && (ClaimDateRptTypeSetting == "2"))
            {
                ClaimData.DateRptdToRm = Conversion.GetUIDate(Conversion.GetOverRideDate(base.ClientId, Configuration, ConnectionStrings).ToString(), base.Adaptor.UserLogin.objUser.NlsCode.ToString(), base.ClientId, Configuration, ConnectionStrings);
            }
        }

        private void SetDefaultTime(Event objEvent)
        {
            if (objEvent.TimeOfEvent == string.Empty && ClaimData.Context.InternalSettings.SysSettings.DefaultTimeFlag != -1)
            {
                objEvent.TimeOfEvent = "12:00 AM";
            }

            if (ClaimData.TimeOfClaim == string.Empty && ClaimData.Context.InternalSettings.SysSettings.DefaultTimeFlag != -1)
            {
                ClaimData.TimeOfClaim = "12:00 AM";
            }

            if (objEvent.TimeReported == string.Empty && ClaimData.Context.InternalSettings.SysSettings.DefaultTimeFlag != -1)
            {
                objEvent.TimeReported = "12:00 AM";
            }
        }

        private void SetDirection(int iDirection)
        {
            int iClaim_Id;
            switch (iDirection.ToString())
            {
                case "1":
                    MoveNext();
                    break;
                case "2":
                    MovePrevious();
                    break;
                case "3":
                    iClaim_Id = ClaimData.Context.DbConnLookup.ExecuteInt("SELECT MAX(CLAIM_ID) FROM CLAIM WHERE (LINE_OF_BUS_CODE=" + ClaimData.LineOfBusCode + ")");
                    if (ClaimData.ClaimId == iClaim_Id)
                        MovePrevious();
                    else
                        MoveNext();
                    break;
                case "4":
                    iClaim_Id = ClaimData.Context.DbConnLookup.ExecuteInt("SELECT MIN(CLAIM_ID) FROM CLAIM WHERE (LINE_OF_BUS_CODE=" + ClaimData.LineOfBusCode + ")");
                    if (ClaimData.ClaimId == iClaim_Id)
                        MoveNext();
                    else
                        MovePrevious();
                    break;
            }
        }

        private void SetEventNumber(Event objEvent, Dictionary<string, object> sqlParameters)
        {
            if (!ClaimData.IsNew)
            {
                if (!m_fda.UserLogin.IsAllowedEx(this.SecurityId, FormBase.RMO_ALLOW_EDIT_EVENT_NUM))
                {
                    string sPrev = Convert.ToString(DbFactory.ExecuteScalar(objEvent.Context.DbConnLookup.ConnectionString, "SELECT EVENT_NUMBER FROM EVENT WHERE EVENT_ID=~EventId~", sqlParameters));
                    objEvent.EventNumber = sPrev;
                    ClaimData.EventNumber = sPrev;
                }
                else
                {
                    ClaimData.EventNumber = objEvent.EventNumber;
                }
            }
            else
            {
                if (objEvent.EventId == 0)
                {
                    if (!m_fda.UserLogin.IsAllowedEx(this.SecurityId, FormBase.RMO_ALLOW_ENTRY_EVENT_NUM))
                    {
                        objEvent.EventNumber = string.Empty;
                        ClaimData.EventNumber = string.Empty;
                    }
                }
                else
                {
                    if (!m_fda.UserLogin.IsAllowedEx(this.SecurityId, FormBase.RMO_ALLOW_EDIT_EVENT_NUM))
                    {
                        string sPrev = Convert.ToString(DbFactory.ExecuteScalar(objEvent.Context.DbConnLookup.ConnectionString, "SELECT EVENT_NUMBER FROM EVENT WHERE EVENT_ID=~EventId~", sqlParameters));
                        objEvent.EventNumber = sPrev;
                        ClaimData.EventNumber = sPrev;
                    }
                }
            }
        }

        private void SetGlobal360Nodes(Dictionary<string, object> sqlParameters)
        {
            if (!ClaimData.Context.InternalSettings.SysSettings.UseDigital360)
            {
                base.AddKillNode("evidences");
                base.AddKillNode("requestforevidence");
            }
            else
            {
                if (ClaimData.ClaimNumber != string.Empty)
                {
                    sqlParameters.Clear();
                    sqlParameters.Add("CLAIMNUMBER", ClaimData.ClaimNumber);
                    sqlParameters.Add("TABLEID", ClaimData.Context.LocalCache.GetTableId("CLAIM"));
                    string sIntegrationConnString = ClaimData.Context.DbConn.ConnectionString;
                    string sMeetingId = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(sIntegrationConnString, "SELECT MEETING_ID FROM CLAIMS_360_MAPPING WHERE RMA_REF_ID=~CLAIMNUMBER~ AND RMA_TABLE_ID = ~TABLEID~", sqlParameters));
                    base.ResetSysExData("ClaimNo360", sMeetingId);
                    base.ResetSysExData("Digital360Url", ClaimData.Context.InternalSettings.SysSettings.Digital360Url);
                }
            }
        }

        private void SetImageRightNodes()
        {
            if (!ClaimData.Context.InternalSettings.SysSettings.UseImgRight)
            {
                base.AddKillNode("openImageRight");
                base.AddKillNode("generateFUP");
            }

            int iIRCodeId;
            if (ClaimData.Supplementals["IR_DRAWER_CODE"] != null)
            {
                iIRCodeId = Conversion.CastToType<int>(ClaimData.Supplementals["IR_DRAWER_CODE"].Value.ToString(), out bool _);
                base.ResetSysExData("irdrawer", ClaimData.Context.LocalCache.GetCodeDesc(iIRCodeId));
            }

            if (ClaimData.Supplementals["IR_FILE_TYPE_CODE"] != null)
            {
                iIRCodeId = Conversion.CastToType<int>(ClaimData.Supplementals["IR_FILE_TYPE_CODE"].Value.ToString(), out bool _);
                base.ResetSysExData("irfiletype", ClaimData.Context.LocalCache.GetCodeDesc(iIRCodeId));
            }

            if (string.Compare(base.GetSysExDataNodeText("generateFUPFile"), "-1") == 0)
            {
                base.ResetSysExData("generateFUPFile", "-1");
            }
            else
            {
                base.ResetSysExData("generateFUPFile", "0");
            }
        }

        private void SetNodeIfTransactionExists(Dictionary<string, object> sqlParameters)
        {
            string sTransStatus = "false";
            if (ClaimData.Context.InternalSettings.SysSettings.UsePolicyInterface)
            {
                int iTransCount = Convert.ToInt32(DbFactory.ExecuteScalar(ClaimData.Context.DbConn.ConnectionString, "SELECT COUNT(1) FROM FUNDS WHERE FUNDS.CLAIM_ID =~ClaimId~", sqlParameters));
                if (iTransCount > 0)
                {
                    sTransStatus = "true";
                }

                iTransCount = Convert.ToInt32(DbFactory.ExecuteScalar(ClaimData.Context.DbConn.ConnectionString, "SELECT COUNT(1) FROM RESERVE_CURRENT WHERE CLAIM_ID =~ClaimId~", sqlParameters));
                if (iTransCount > 0)
                {
                    sTransStatus = "true";
                }

                iTransCount = Convert.ToInt32(DbFactory.ExecuteScalar(ClaimData.Context.DbConn.ConnectionString, "SELECT COUNT(1) FROM FUNDS_AUTO WHERE FUNDS_AUTO.CLAIM_ID  =~ClaimId~", sqlParameters));
                if (iTransCount > 0)
                {
                    sTransStatus = "true";
                }
            }

            CreateSysExData("TransStatus", sTransStatus);
            if (String.Compare(sTransStatus, "true", true) == 0 && !ClaimData.Context.InternalSettings.SysSettings.EditclaimEvtDate && !ClaimData.IsNew)
            {
                base.AddReadOnlyNode("ev_dateofevent");
                base.AddReadOnlyNode("dateofclaim");
                base.AddReadOnlyNode("clm_datereported");
            }
        }

        private void SetOrgCurrCode(StringBuilder strB, int resCount)
        {
            if (ClaimData.Context.InternalSettings.SysSettings.UseMultiCurrency == 0)
            {
                return;
            }

            string sCurrCode = string.Empty;
            string orgIds = strB.ToString();
            if (!string.IsNullOrEmpty(orgIds))
            {
                List<string> ids = orgIds.Split(',').ToList();
                foreach (string id in ids)
                {
                    int orgCurrCode = ClaimData.Context.DbConnLookup.ExecuteInt("SELECT ORG_CURR_CODE FROM ENTITY WHERE ENTITY_ID =" + id);
                    if (orgCurrCode > 0)
                    {
                        sCurrCode = orgCurrCode.ToString();
                        break;
                    }
                }
            }

            if (ValidateCurrCode(resCount, sCurrCode))
            {
                ClaimData.CurrencyType = Convert.ToInt32(sCurrCode);
            }
        }

        private void SetParent(Event objEvent)
        {
            string parent = base.GetSysExDataNodeText("parent");
            if (!string.IsNullOrEmpty(parent))
            {
                XmlDocument objXML = new();
                objXML.LoadXml(parent);
                XmlElement objNew = objXML.CreateElement("Parent");
                objNew.InnerXml = objEvent.SerializeObject();
                base.ResetSysExData("parent", objNew.InnerXml);
            }
        }

        private void SetPiDriverDetails(int iEntityId, string sPiType, int iEntityRoleId, PersonInvolved objPersonInvloved, int iPiRowId)
        {
            if ((sPiType.Trim().ToUpper() == "D" || iEntityRoleId == Cache.GetTableId("DRIVERS")) && iPiRowId == 0)
            {
                string sSQL = string.Format("SELECT DRIVER_ROW_ID, DRV_LIC_STATE_CODE  FROM DRIVER WHERE DRIVER_EID = {0}", iEntityId);
                using DbReader objReader = DbFactory.GetDbReader(ClaimData.Context.DbConn.ConnectionString, sSQL);
                if (objReader.Read())
                {
                    int iDriverRowId = Convert.ToInt32(objReader.GetValue(0));
                    objPersonInvloved.DriverRowId = iDriverRowId;
                    objPersonInvloved.DrivlicState = Convert.ToInt32(objReader.GetValue(1));
                }
            }
        }

        private void SetPiRoleTableId(string sPiType, int iEntityRoleId, PersonInvolved objPersonInvloved)
        {
            objPersonInvloved.RoleTableId = sPiType switch
            {
                "MED" => (iEntityRoleId == 0) ? Cache.GetTableId(Globalization.IndividualGlossaryTableNames.MEDICAL_STAFF.ToString()) : iEntityRoleId,
                "PHYS" => (iEntityRoleId == 0) ? Cache.GetTableId(Globalization.IndividualGlossaryTableNames.PHYSICIANS.ToString()) : iEntityRoleId,
                "W" => (iEntityRoleId == 0) ? Cache.GetTableId(Globalization.IndividualGlossaryTableNames.WITNESS.ToString()) : iEntityRoleId,
                "D" => (iEntityRoleId == 0) ? Cache.GetTableId(Globalization.IndividualGlossaryTableNames.DRIVERS.ToString()) : iEntityRoleId,
                _ => iEntityRoleId == 0 ? Cache.GetTableId(Globalization.IndividualGlossaryTableNames.OTHER_PEOPLE.ToString()) : iEntityRoleId,
            };
        }

        private void SetPolicyId(ref int iNumPolicy, ref int iPolicyId)
        {
            if (ClaimData.Context.InternalSettings.SysSettings.AutoSelectPolicy && ClaimData.Context.InternalSettings.ColLobSettings[m_LOB].UseEnhPolFlag != -1)
            {
                AutoFillPolicy(ref iPolicyId, ref iNumPolicy);
                if (objLobSettings.UseEnhPolFlag == -1 && ClaimData.PrimaryPolicyIdEnh == 0 && iNumPolicy <= 1)
                {
                    ClaimData.PrimaryPolicyIdEnh = iPolicyId;
                }
                else if (objLobSettings.UseEnhPolFlag != -1 && ClaimData.PrimaryPolicyId == 0 && iNumPolicy <= 1)
                {
                    ClaimData.PrimaryPolicyId = iPolicyId;
                }
            }
        }

        private void SetPolicyLobCodeRequired()
        {
            if (ClaimData.FinancialData.FinancialKey.PolicyCvgRowId || Conversion.ConvertStrToBool(ClaimData.Context.InternalSettings.SysSettings.FilterfinancialkeywithPolicyLOB.ToString()))
            {
                base.AddSysRequiredFields("policyLOBCode");
                base.ResetSysExData("MakePolicyLOBMandatory", "true");
            }
            else
            {
                base.ModifyControlProperties("policyLOBCode", "required", "no");
                base.ResetSysExData("MakePolicyLOBMandatory", "false");
            }
        }

        private void SetScopeNodes()
        {
            if (!ClaimData.Context.InternalSettings.SysSettings.UseScope)
            {
                base.AddKillNode("scope");
            }
            else
            {
                base.ResetSysExData("ScopeUrl", ClaimData.Context.InternalSettings.SysSettings.ScopeUrl);
            }
        }

        private void SetSysExForCurrentAdjuster()
        {
            ClaimAdjuster objAdj = ClaimData.CurrentAdjuster;
            if (objAdj != null)
            {
                if (objAdj.CurrentAdjFlag)
                {
                    base.ResetSysExData("CurrentAdjuster", objAdj.AdjusterEntity.Default);
                }
                else
                {
                    base.ResetSysExData("CurrentAdjuster", string.Empty);
                }
            }
            else
            {
                base.ResetSysExData("CurrentAdjuster", string.Empty);
            }
        }

        private void ShouldTriggerLetters(Event objEvent, Dictionary<string, object> sqlParameters)
        {
            int prevStatusCode = Convert.ToInt32(DbFactory.ExecuteScalar(objEvent.Context.DbConnLookup.ConnectionString, "SELECT CLAIM_STATUS_CODE FROM CLAIM WHERE CLAIM_ID=~ClaimId~", sqlParameters));//vkumar258 RMA-20876
            if (prevStatusCode != ClaimData.ClaimStatusCode)
            {
                string sStatInList = Convert.ToString(ClaimData.Context.DbConn.ExecuteScalar($"SELECT COLUMN_DESC FROM SYS_UTIL_CLM_LTR WHERE ROW_ID = 3 AND CODE_EID IN ({ClaimData.ClaimStatusCode})"));
                if (sStatInList != string.Empty)
                {
                    bTriggerLetter = true;
                }
            }
        }

        /// <summary>
        /// Updates the claim deductibles for added policy.
        /// </summary>
        /// <param name="p_ClaimId">The p_ claim identifier.</param>
        private void UpdateClaimDeductiblesForAddedPolicy(int p_ClaimId)
        {
            if (!m_objFinancialData.FinancialKey.PolicyCvgRowId || ClaimData.Context.InternalSettings.ColLobSettings[ClaimData.LineOfBusCode].ApplyDedToPaymentsFlag != -1)
            {
                return;
            }

            using Policy objPolicy = ClaimData.Context.Factory.GetDataModelObject("Policy", false) as Policy;
            foreach (var ClaimDataXPolicy in from ClaimXPolicy ClaimDataXPolicy in ClaimData.ClaimPolicyList
                                             where hSetPoliciesAdded.Contains(ClaimDataXPolicy.PolicyId)
                                             select ClaimDataXPolicy)
            {
                objPolicy.MoveTo(ClaimDataXPolicy.PolicyId);
                PolicySystemInterface objpolicyInterface = new(ClaimData.Context.DbConnLookup.ConnectionString, ClientId, Configuration, ConnectionStrings);
                int policySystemCode = Conversion.CastToType<int>(objpolicyInterface.GetPolicySystemParamteres("POLICY_SYSTEM_CODE", objPolicy.PolicySystemId), out bool bSuccess);
                string sPolicySystemType = ClaimData.Context.LocalCache.GetShortCode(policySystemCode);
                if (objPolicy.PolicySystemId <= 0)
                {
                    continue;
                }

                switch (CommonFunctions.GetPolicySystemTypeIndicator(sPolicySystemType))
                {
                    case Constants.POLICY_SYSTEM_TYPE.RMA:
                    case Constants.POLICY_SYSTEM_TYPE.STAGING:
                        UpdateDedForStaging(p_ClaimId, objPolicy, ClaimDataXPolicy);
                        break;
                    case Constants.POLICY_SYSTEM_TYPE.POINT:
                        UpdateDedForPoint(p_ClaimId, objPolicy, ClaimDataXPolicy, objpolicyInterface);
                        break;
                }

                ClaimDataXPolicy.Dispose();
            }
        }

        /// <summary>
        /// Updates the claim deductibles for removed policy.
        /// </summary>
        /// <param name="p_ClaimId">The p_ claim identifier.</param>
        /// <param name="p_PolicyIDs">The p_ policy i ds.</param>
        private void UpdateClaimDeductiblesForRemovedPolicy(int p_ClaimId, string p_PolicyIDs)
        {
            Dictionary<string, object> sqlparameters = new()
        {
            { "p_ClaimId", p_ClaimId }
        };
            DbFactory.ExecuteNonQuery(ClaimData.Context.DbConnLookup.ConnectionString, "DELETE FROM CLAIM_X_POL_DED_HIST WHERE CLM_X_POL_DED_ID IN (SELECT CLM_X_POL_DED_ID FROM CLAIM_X_POL_DED WHERE CLAIM_ID=~p_ClaimId~ AND POLICY_ID IN(" + p_PolicyIDs + "))", sqlparameters);//vkumar258 RMA-20876
            DbFactory.ExecuteNonQuery(ClaimData.Context.DbConnLookup.ConnectionString, "DELETE FROM CLAIM_X_POL_DED WHERE CLAIM_ID=~p_ClaimId~ AND POLICY_ID IN(" + p_PolicyIDs + ")", sqlparameters);//vkumar258 RMA-20876.
        }

        /// <summary>
        /// Updates the claim units for removed policy.
        /// </summary>
        /// <param name="ClaimID">The claim identifier.</param>
        /// <param name="PolicyIDs">The policy i ds.</param>
        private void UpdateClaimUnitsForRemovedPolicy(int ClaimID, string PolicyIDs)
        {
            string strVUnitID = string.Empty;
            string strPUnitID = string.Empty;
            string strSUUnitID = string.Empty;
            Dictionary<string, object> sqlparameters = new()
        {
            { "ClaimId", ClaimID },
            { "PolicyIDs", PolicyIDs }
        };

            using DbReader objReader = DbFactory.ExecuteReader(ClaimData.Context.DbConn.ConnectionString, "SELECT UNIT_ID, UNIT_TYPE FROM POLICY_X_UNIT WHERE POLICY_ID IN (~PolicyIDs~)", sqlparameters);//vkumar258 RMA-20876 
            while (objReader.Read())
            {
                switch (Convert.ToString(objReader.GetValue("UNIT_TYPE")).ToUpper())
                {
                    case "V":
                        strVUnitID = string.IsNullOrEmpty(strVUnitID)
                            ? Convert.ToString(objReader.GetValue("UNIT_ID"))
                            : $"{strVUnitID}, {Convert.ToString(objReader.GetValue("UNIT_ID"))}";
                        break;
                    case "P":
                        strPUnitID = string.IsNullOrEmpty(strPUnitID)
                            ? Convert.ToString(objReader.GetValue("UNIT_ID"))
                            : $"{strPUnitID}, {Convert.ToString(objReader.GetValue("UNIT_ID"))}";
                        break;
                    case "SU":
                        strSUUnitID = string.IsNullOrEmpty(strSUUnitID)
                            ? Convert.ToString(objReader.GetValue("UNIT_ID"))
                            : $"{strSUUnitID}, {Convert.ToString(objReader.GetValue("UNIT_ID"))}";
                        break;
                    case "S":
                        break;
                }
            }

            if (!string.IsNullOrEmpty(strVUnitID))
                UpdateInsuredFlag(ClaimID, strVUnitID, "UNIT_X_CLAIM", "ISINSURED", "UNIT_ID");
            if (!string.IsNullOrEmpty(strPUnitID))
                UpdateInsuredFlag(ClaimID, strPUnitID, "CLAIM_X_PROPERTYLOSS", "INSURED", "PROPERTY_ID");
            if (!string.IsNullOrEmpty(strSUUnitID))
                UpdateInsuredFlag(ClaimID, strSUUnitID, "CLAIM_X_OTHERUNIT", "ISINSURED", "OTHER_UNIT_ID");
        }

        private void UpdateDedForPoint(int p_ClaimId, Policy objPolicy, ClaimXPolicy ClaimDataXPolicy, PolicySystemInterface objpolicyInterface)
        {
            string sCustomerNumber = objpolicyInterface.GetDownLoadXMLNodeSpecificData("POLICY", objPolicy.PolicyId, "CustPermId", false, string.Empty);
            using DbReader oDbReader = DbFactory.GetDbReader(ClaimData.Context.DbConnLookup.ConnectionString, string.Format("SELECT PUD.STAT_UNIT_NUMBER,CVG.COVERAGE_CLASS_CODE, CVG.SUB_LINE, CVG.COVERAGE_TYPE_CODE, CVG.DED_TYPE_CODE, CVG.SELF_INSURE_DEDUCT, CVG.POLCVG_ROW_ID, CVG.PRODLINE, CVG.ASLINE, PXU.UNIT_ID, PXU.UNIT_TYPE, PXU.POLICY_UNIT_ROW_ID, PUD.INS_LINE FROM POLICY_X_CVG_TYPE CVG INNER JOIN POLICY_X_UNIT PXU ON CVG.POLICY_UNIT_ROW_ID=PXU.POLICY_UNIT_ROW_ID INNER JOIN POINT_UNIT_DATA PUD ON PXU.UNIT_ID=PUD.UNIT_ID AND PXU.UNIT_TYPE=PUD.UNIT_TYPE WHERE PXU.POLICY_ID={0} ", ClaimDataXPolicy.PolicyId));
            while (oDbReader.Read())
            {
                string sInsLine = oDbReader.GetString("INS_LINE");
                string sProdLine = oDbReader.GetString("PRODLINE");
                double sAslLine = oDbReader.GetDouble("ASLINE");
                int iCvgCode = oDbReader.GetInt("COVERAGE_TYPE_CODE");
                int iUnitRowId = oDbReader.GetInt("POLICY_UNIT_ROW_ID");
                int iPolCovRowId = oDbReader.GetInt("POLCVG_ROW_ID");
                int iUnitId = oDbReader.GetInt("UNIT_ID");
                string sUnitType = oDbReader.GetString("UNIT_TYPE");
                int iUnitStateRowId = GetUnitStateRowId(iUnitId, sUnitType);
                string sCovClassCode = oDbReader.GetString("COVERAGE_CLASS_CODE");
                string sCovSubLineCode = oDbReader.GetString("SUB_LINE");
                string sStatUnitNumber = oDbReader.GetString("STAT_UNIT_NUMBER");
                int iDedRecExist = DbFactory.ExecuteAsType<int>(ClaimData.Context.DbConnLookup.ConnectionString, $"SELECT COUNT(*) FROM CLAIM_X_POL_DED WHERE CLAIM_ID={p_ClaimId} AND POLICY_ID={objPolicy.PolicyId} AND POLICY_UNIT_ROW_ID={iUnitRowId} AND POLCVG_ROW_ID={iPolCovRowId}");
                if (iDedRecExist != 0)
                {
                    continue;
                }

                PolicyXInslineGroup oPolicyXInsLineGroup = ClaimData.Context.Factory.GetDataModelObject("PolicyXInslineGroup", false) as PolicyXInslineGroup;
                int iPolicyXInsLineGroupId = DbFactory.ExecuteAsType<int>(objPolicy.Context.DbConnLookup.ConnectionString, $"SELECT POLICY_X_INSLINE_GROUP_ID FROM POLICY_X_INSLINE_GROUP WHERE POLICY_SYSTEM_ID={objPolicy.PolicySystemId} AND POLICY_NUMBER='{objPolicy.PolicyNumber}' AND POLICY_SYMBOL='{objPolicy.PolicySymbol}' AND MODULE='{objPolicy.Module}' AND MASTER_COMPANY='{objPolicy.MasterCompany}' AND LOCATION_COMPANY='{objPolicy.LocationCompany}' AND (INS_LINE='{sInsLine}' OR INS_LINE IS NULL) AND (PRODLINE='{sProdLine}' OR PRODLINE IS NULL) AND (ASLINE='{sAslLine}' OR ASLINE IS NULL) AND COVERAGE_CODE={iCvgCode} AND STAT_UNIT_NUMBER ='{sStatUnitNumber}' AND (COVERAGE_CLASS_CODE='{sCovClassCode}' OR COVERAGE_CLASS_CODE IS NULL) AND (COVERAGE_SUBLINE_CODE='{sCovSubLineCode}' OR COVERAGE_SUBLINE_CODE IS NULL)  ");
                if (iPolicyXInsLineGroupId == 0)
                {
                    oPolicyXInsLineGroup.PolicySystemId = objPolicy.PolicySystemId;
                    oPolicyXInsLineGroup.PolicyNumber = objPolicy.PolicyNumber;
                    oPolicyXInsLineGroup.PolicySymbol = objPolicy.PolicySymbol;
                    oPolicyXInsLineGroup.Module = objPolicy.Module;
                    oPolicyXInsLineGroup.MasterCompany = objPolicy.MasterCompany;
                    oPolicyXInsLineGroup.LocationCompany = objPolicy.LocationCompany;
                    oPolicyXInsLineGroup.InsLine = sInsLine;
                    oPolicyXInsLineGroup.ProdLine = sProdLine;
                    oPolicyXInsLineGroup.AslLine = Conversion.ConvertObjToStr(sAslLine);
                    oPolicyXInsLineGroup.Coverage = iCvgCode;
                    oPolicyXInsLineGroup.StatUnitNumber = sStatUnitNumber;
                    oPolicyXInsLineGroup.UnitStateRowId = iUnitStateRowId;
                    oPolicyXInsLineGroup.CoverageClassCode = sCovClassCode;
                    oPolicyXInsLineGroup.CoverageSubLineCode = sCovSubLineCode;
                    oPolicyXInsLineGroup.ClaimLineOfBusiness = ClaimData.LineOfBusCode;
                    oPolicyXInsLineGroup.Save();
                    iPolicyXInsLineGroupId = oPolicyXInsLineGroup.PolicyXInslineGroupId;
                }

                oPolicyXInsLineGroup.MoveTo(iPolicyXInsLineGroupId);
                ClaimXPolDed objClmXPolDed = ClaimData.Context.Factory.GetDataModelObject("ClaimXPolDed", false) as ClaimXPolDed;
                objClmXPolDed.PolicyId = objPolicy.PolicyId;
                objClmXPolDed.ClaimId = p_ClaimId;
                objClmXPolDed.AddedByUser = "SYSTEM";
                objClmXPolDed.UpdatedByUser = "SYSTEM";
                objClmXPolDed.PolicyLobCode = Convert.ToInt32(objPolicy.PolicyLOB);
                objClmXPolDed.DedTypeCode = oDbReader.GetInt("DED_TYPE_CODE") > 0 ? oDbReader.GetInt("DED_TYPE_CODE") : Cache.GetCodeId("None", "DEDUCTIBLE_TYPE");
                objClmXPolDed.UnitRowId = oDbReader.GetInt("POLICY_UNIT_ROW_ID");
                objClmXPolDed.PolcvgRowId = oDbReader.GetInt("POLCVG_ROW_ID");
                objClmXPolDed.SirDedAmt = oDbReader.GetDouble("SELF_INSURE_DEDUCT");
                objClmXPolDed.CustomerNum = sCustomerNumber;
                objClmXPolDed.PolicyXInslineGroupId = iPolicyXInsLineGroupId;
                objClmXPolDed.EventId = (ClaimData.Parent as Event).EventId;
                objClmXPolDed.UnitStateRowId = iUnitStateRowId;
                objClmXPolDed.Save();
                if (oPolicyXInsLineGroup.CovGroupId > 0 && objClmXPolDed.DedTypeCode != Cache.GetCodeId("FP", "DEDUCTIBLE_TYPE"))
                {
                    int iDeductiblePerEventEnabled = DbFactory.ExecuteAsType<int>(objPolicy.Context.DbConnLookup.ConnectionString, string.Concat("SELECT USE_SHARED_DED_FLAG FROM COVERAGE_GROUP WHERE COVERAGE_GROUP_ID= ", oPolicyXInsLineGroup.CovGroupId));
                    if (iDeductiblePerEventEnabled == -1)
                    {
                        objClmXPolDed.MoveTo(objClmXPolDed.ClmXPolDedId);
                        objClmXPolDed.SirDedAmt = DbFactory.ExecuteAsType<double>(objPolicy.Context.DbConnLookup.ConnectionString, string.Concat("SELECT SIR_DED_PEREVENT_AMT FROM CLAIM_X_POL_DED_AGG_LIMIT WHERE COV_GROUP_CODE=", oPolicyXInsLineGroup.CovGroupId));
                        objClmXPolDed.UpdatedByUser = "SYSTEM";
                        objClmXPolDed.Save();
                    }
                }
                oPolicyXInsLineGroup.Dispose();
                objClmXPolDed.Dispose();
            }
        }

        private void UpdateDedForStaging(int p_ClaimId, Policy objPolicy, ClaimXPolicy ClaimDataXPolicy)
        {
            using DbReader oDbReader = DbFactory.GetDbReader(ClaimData.Context.DbConnLookup.ConnectionString, string.Format("SELECT CVG.DED_TYPE_CODE, CVG.SELF_INSURE_DEDUCT, CVG.POLCVG_ROW_ID, PXU.POLICY_UNIT_ROW_ID FROM POLICY_X_CVG_TYPE CVG INNER JOIN POLICY_X_UNIT PXU ON CVG.POLICY_UNIT_ROW_ID=PXU.POLICY_UNIT_ROW_ID WHERE PXU.POLICY_ID={0} ", ClaimDataXPolicy.PolicyId));
            while (oDbReader.Read())
            {
                int iUnitRowId = oDbReader.GetInt("POLICY_UNIT_ROW_ID");
                int iPolCovRowId = oDbReader.GetInt("POLCVG_ROW_ID");
                int iDedRecExist = DbFactory.ExecuteAsType<int>(ClaimData.Context.DbConnLookup.ConnectionString, $"SELECT COUNT(*) FROM CLAIM_X_POL_DED WHERE CLAIM_ID={p_ClaimId} AND POLICY_ID={objPolicy.PolicyId} AND POLICY_UNIT_ROW_ID={iUnitRowId} AND POLCVG_ROW_ID={iPolCovRowId}");
                if (iDedRecExist == 0)
                {
                    ClaimXPolDed objClmXPolDed = ClaimData.Context.Factory.GetDataModelObject("ClaimXPolDed", false) as ClaimXPolDed;
                    objClmXPolDed.PolicyId = objPolicy.PolicyId;
                    objClmXPolDed.ClaimId = p_ClaimId;
                    objClmXPolDed.AddedByUser = "SYSTEM";
                    objClmXPolDed.UpdatedByUser = "SYSTEM";
                    objClmXPolDed.PolicyLobCode = Convert.ToInt32(objPolicy.PolicyLOB);
                    objClmXPolDed.DedTypeCode = oDbReader.GetInt("DED_TYPE_CODE") > 0 ? oDbReader.GetInt("DED_TYPE_CODE") : Cache.GetCodeId("None", "DEDUCTIBLE_TYPE");
                    objClmXPolDed.UnitRowId = oDbReader.GetInt("POLICY_UNIT_ROW_ID");
                    objClmXPolDed.PolcvgRowId = oDbReader.GetInt("POLCVG_ROW_ID");
                    objClmXPolDed.SirDedAmt = oDbReader.GetDouble("SELF_INSURE_DEDUCT");
                    objClmXPolDed.EventId = (ClaimData.Parent as Event).EventId;
                    objClmXPolDed.UnitStateRowId = default;
                    objClmXPolDed.Save();
                }
            }
        }

        /// <summary>
        /// Updates the insured flag.
        /// </summary>
        /// <param name="ClaimID">The claim identifier.</param>
        /// <param name="UnitID">The unit identifier.</param>
        /// <param name="TableName">Name of the table.</param>
        /// <param name="UpdatedColumnName">Name of the updated column.</param>
        /// <param name="WhereColumnName">Name of the where column.</param>
        private void UpdateInsuredFlag(int ClaimID, string UnitID, string TableName, string UpdatedColumnName, string WhereColumnName)
        {
            StringBuilder sbSQL = new();
            using DbConnection objConn = DbFactory.GetDbConnection(ClaimData.Context.DbConn.ConnectionString);
            objConn.Open();
            sbSQL.Append(" UPDATE " + TableName + " ");
            sbSQL.Append(" SET " + UpdatedColumnName + " = -2");
            sbSQL.Append(" WHERE CLAIM_ID = " + ClaimID);
            sbSQL.Append(" AND " + WhereColumnName + " IN (" + UnitID + ")");
            objConn.ExecuteNonQuery(sbSQL.ToString());
        }

        /// <summary>
        /// Updates the insured flag for duplicate claim units.
        /// </summary>
        /// <param name="p_sClaimID">The P_S claim identifier.</param>
        private void UpdateInsuredFlagForDuplicateClaimUnits(string p_sClaimID)
        {
            List<int> unitIds = new();
            int claimId = Convert.ToInt32(p_sClaimID);
            string sSql = "SELECT UNIT_ID FROM UNIT_X_CLAIM WHERE UNIT_ID NOT IN ( ";
            sSql = sSql + "SELECT UNIT_ID FROM POLICY_X_UNIT, CLAIM_X_POLICY WHERE CLAIM_ID = " + p_sClaimID + " AND CLAIM_X_POLICY.POLICY_ID = POLICY_X_UNIT.POLICY_ID";
            sSql = sSql + " AND POLICY_X_UNIT.UNIT_TYPE='V' ) AND CLAIM_ID = " + p_sClaimID + " AND ISINSURED <> 0"; // aaggarwal29 : MITS 37196, this is added because third party units were also getting effected, to exclude from getting updated
            using (DbReader objReader = DbFactory.GetDbReader(ClaimData.Context.DbConn.ConnectionString, sSql))
            {
                while (objReader.Read())
                {
                    unitIds.Add(objReader.GetInt("UNIT_ID"));
                }
            }

            string unitIdList = string.Join(',', unitIds);
            unitIds.Clear();
            if (unitIdList.Trim() != string.Empty)
            {
                UpdateInsuredFlag(claimId, unitIdList, "UNIT_X_CLAIM", "ISINSURED", "UNIT_ID");
            }

            sSql = "SELECT PROPERTY_ID FROM CLAIM_X_PROPERTYLOSS WHERE PROPERTY_ID NOT IN ( ";
            sSql = sSql + "SELECT UNIT_ID FROM POLICY_X_UNIT, CLAIM_X_POLICY WHERE CLAIM_ID = " + p_sClaimID + " AND CLAIM_X_POLICY.POLICY_ID = POLICY_X_UNIT.POLICY_ID";
            sSql = sSql + " AND POLICY_X_UNIT.UNIT_TYPE='P' ) AND CLAIM_ID = " + p_sClaimID + " AND INSURED <> 0";
            using (DbReader objReader = DbFactory.GetDbReader(ClaimData.Context.DbConn.ConnectionString, sSql))
            {
                while (objReader.Read())
                {
                    unitIds.Add(objReader.GetInt("PROPERTY_ID"));
                }
            }

            unitIdList = string.Join(',', unitIds);
            unitIds.Clear();
            if (unitIdList.Trim() != string.Empty)
            {
                UpdateInsuredFlag(claimId, unitIdList, "CLAIM_X_PROPERTYLOSS", "INSURED", "PROPERTY_ID");
            }

            // check for other unit(stat unit) 
            sSql = "SELECT OTHER_UNIT_ID FROM CLAIM_X_OTHERUNIT WHERE OTHER_UNIT_ID NOT IN ( ";
            sSql = sSql + "SELECT UNIT_ID FROM POLICY_X_UNIT, CLAIM_X_POLICY WHERE CLAIM_ID = " + p_sClaimID + " AND CLAIM_X_POLICY.POLICY_ID = POLICY_X_UNIT.POLICY_ID";
            sSql = sSql + " AND POLICY_X_UNIT.UNIT_TYPE='SU' ) AND CLAIM_ID = " + p_sClaimID + " AND ISINSURED <> 0";
            using (DbReader objReader = DbFactory.GetDbReader(ClaimData.Context.DbConn.ConnectionString, sSql))
            {
                while (objReader.Read())
                {
                    while (objReader.Read())
                    {
                        unitIds.Add(objReader.GetInt("OTHER_UNIT_ID"));
                    }
                }
            }

            unitIdList = string.Join(',', unitIds);
            if (unitIdList.Trim() != string.Empty)
            {
                UpdateInsuredFlag(claimId, unitIdList, "CLAIM_X_OTHERUNIT", "ISINSURED", "OTHER_UNIT_ID");
            }
        }

        private void ValidateClaimCloseDate(string sOrgLevelToday, DateTime dtOrgLevelCurrentDateTime, string sTimeZone, string sToday, string dateFormat, bool isTimeZoneTrackingEnabled)
        {
            if (ClaimData.DttmClosed != string.Empty)
            {
                if (isTimeZoneTrackingEnabled)
                {
                    if (Conversion.ToDbDate(Conversion.ConvertGMTToOrgHierarchyTime(sTimeZone, Conversion.ToDate(ClaimData.DttmClosed))).CompareTo(sOrgLevelToday) > 0 &&
                        Data.Context.InternalSettings.CacheFunctions.GetShortCode(Data.Context.InternalSettings.CacheFunctions.GetRelatedCodeID(ClaimData.ClaimStatusCode)) == "C")
                    {
                        Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId), Configuration), CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.DttmClosed", base.ClientId), Configuration), dtOrgLevelCurrentDateTime.ToString(dateFormat)), BusinessAdaptorErrorType.Error);
                    }
                }
                else if (ClaimData.DttmClosed[..8].CompareTo(sToday) > 0 && Data.Context.InternalSettings.CacheFunctions.GetShortCode(Data.Context.InternalSettings.CacheFunctions.GetRelatedCodeID(ClaimData.ClaimStatusCode)) == "C")
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId), Configuration), CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.DttmClosed", base.ClientId), Configuration), OverRideDate.ToString(dateFormat)), BusinessAdaptorErrorType.Error);
                }

                if (ClaimData.DttmClosed[..8].CompareTo(ClaimData.DateOfClaim) < 0 &&
                    Data.Context.InternalSettings.CacheFunctions.GetShortCode(Data.Context.InternalSettings.CacheFunctions.GetRelatedCodeID(ClaimData.ClaimStatusCode)) == "C")
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Validation.MustBeGreaterThanClaimDate", base.ClientId), Configuration), CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.DttmClosed", base.ClientId), Configuration), Conversion.ToDate(ClaimData.DateOfClaim).ToString(dateFormat)), BusinessAdaptorErrorType.Error);
                }
            }
        }

        private void ValidateClaimPolicies(Event objEvent)
        {
            foreach (ClaimXPolicy ClaimDataXPolicy in ClaimData.ClaimPolicyList)
            {
                ValidatePolicyDates(objEvent, ClaimDataXPolicy);
            }
        }

        private bool ValidateCurrCode(int iResCount, string sCurrCode)
        {
            return !string.IsNullOrEmpty(sCurrCode) && m_CurrentAction != EnumFormActionType.Save && m_CurrentAction != EnumFormActionType.Delete && m_CurrentAction != EnumFormActionType.Refresh && m_CurrentAction != EnumFormActionType.MoveTo && iResCount <= 0 && ClaimData.CurrencyType == 0;
        }

        private void ValidateDateOfClaim(Event objEvent, string dateFormat)
        {
            if (ClaimData.DateOfClaim.CompareTo(objEvent.DateOfEvent) < 0)
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Validation.MustBeGreaterThanEventDate", base.ClientId), Configuration), CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.ClaimDate", base.ClientId), Configuration), Conversion.ToDate(objEvent.DateOfEvent).ToString(dateFormat)), BusinessAdaptorErrorType.Error);
            }

            if (!string.IsNullOrEmpty(ClaimData.DocRetentionDate) && ClaimData.DocRetentionDate.CompareTo(ClaimData.DateOfClaim) < 0)
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Validation.MustBeGreaterThanClaimDate", base.ClientId), Configuration), CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.RetentionDate", base.ClientId), Configuration), Conversion.ToDate(ClaimData.DocRetentionDate).ToString(dateFormat)), BusinessAdaptorErrorType.Error);
            }

            if (objEvent.DateOfEvent.CompareTo(ClaimData.DateOfClaim) == 0 && ClaimData.TimeOfClaim.CompareTo(objEvent.TimeOfEvent) < 0)
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Validation.MustBeGreaterThanEventTime", base.ClientId), Configuration), CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.ClaimTime", base.ClientId), Configuration), Conversion.ToDate(objEvent.TimeOfEvent).ToLongTimeString()), BusinessAdaptorErrorType.Error);
            }
        }

        private void ValidateDateReported(Event objEvent, string sOrgLevelToday, DateTime dtOrgLevelCurrentDateTime, string sToday, string dateFormat, bool isTimeZoneTrackingEnabled)
        {
            if (objEvent.DateReported != string.Empty)
            {
                if (isTimeZoneTrackingEnabled)
                {
                    if (objEvent.DateReported.CompareTo(sOrgLevelToday) > 0)
                    {
                        Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId), Configuration), CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.DateReported", base.ClientId), Configuration), dtOrgLevelCurrentDateTime.ToString(dateFormat)), BusinessAdaptorErrorType.Error);
                    }
                }
                else if (objEvent.DateReported.CompareTo(sToday) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId), Configuration), CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.DateReported", base.ClientId), Configuration), OverRideDate.ToString(dateFormat)), BusinessAdaptorErrorType.Error);
                }

                if (objEvent.DateReported.CompareTo(objEvent.DateOfEvent) < 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Validation.MustBeGreaterThanEventDate", base.ClientId), Configuration), CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.DateReported", base.ClientId), Configuration), Conversion.ToDate(objEvent.DateOfEvent).ToString(dateFormat)), BusinessAdaptorErrorType.Error);
                }

                if (objEvent.DateOfEvent.CompareTo(objEvent.DateReported) == 0 && objEvent.TimeReported != string.Empty && objEvent.TimeReported.CompareTo(objEvent.TimeOfEvent) < 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Validation.MustBeGreaterThanEventTime", base.ClientId), Configuration), CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.EventTimeReported", base.ClientId), Configuration), Conversion.ToDate(objEvent.DateOfEvent + objEvent.TimeOfEvent).ToLongTimeString()), BusinessAdaptorErrorType.Error);
                }
            }
        }

        private void ValidateDateReportedToRm(string sOrgLevelToday, DateTime dtOrgLevelCurrentDateTime, string sToday, string dateFormat, bool isTimeZoneTrackingEnabled)
        {
            if (ClaimData.DateRptdToRm != string.Empty)
            {
                if (isTimeZoneTrackingEnabled)
                {
                    if (ClaimData.DateRptdToRm.CompareTo(sOrgLevelToday) > 0)
                    {
                        Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId), Configuration), CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.DateReported", base.ClientId), Configuration), dtOrgLevelCurrentDateTime.ToString(dateFormat)), BusinessAdaptorErrorType.Error);
                    }
                }
                else if (ClaimData.DateRptdToRm.CompareTo(sToday) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId), Configuration), CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.DateReported", base.ClientId), Configuration), OverRideDate.ToString(dateFormat)), BusinessAdaptorErrorType.Error);
                }

                if (ClaimData.DateRptdToRm.CompareTo(ClaimData.DateOfClaim) < 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Validation.MustBeGreaterThanClaimDate", base.ClientId), Configuration), CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.DateReported", base.ClientId), Configuration), Conversion.ToDate(ClaimData.DateOfClaim).ToString(dateFormat)), BusinessAdaptorErrorType.Error);
                }
            }
        }

        private void ValidateDates(Event objEvent, int OrgTimeZoneLevel, string sOrgLevelToday, DateTime dtOrgLevelCurrentDateTime, string sOrgLevelCurrentTime, int iTimeZoneTracking, string sTimeZone)
        {
            string sToday = ValidateTime(objEvent, OrgTimeZoneLevel, sOrgLevelToday, dtOrgLevelCurrentDateTime, sOrgLevelCurrentTime, iTimeZoneTracking);
            string dateFormat = Conversion.GetDateFormatForLanguageCode(Convert.ToString(base.Adaptor.UserLogin.objUser.NlsCode), ClientId, Configuration, ConnectionStrings);
            bool isTimeZoneTrackingEnabled = iTimeZoneTracking != 0 && OrgTimeZoneLevel != 0;
            ValidateRecordDates(objEvent, sOrgLevelToday, dtOrgLevelCurrentDateTime, sToday, dateFormat, isTimeZoneTrackingEnabled);
            ValidateDateOfClaim(objEvent, dateFormat);
            ValidateClaimCloseDate(sOrgLevelToday, dtOrgLevelCurrentDateTime, sTimeZone, sToday, dateFormat, isTimeZoneTrackingEnabled);
            ValidateDateReported(objEvent, sOrgLevelToday, dtOrgLevelCurrentDateTime, sToday, dateFormat, isTimeZoneTrackingEnabled);
            ValidateDateReportedToRm(sOrgLevelToday, dtOrgLevelCurrentDateTime, sToday, dateFormat, isTimeZoneTrackingEnabled);
        }

        private void ValidateDepartment(Event objEvent)
        {
            if (objEvent.DeptEid > 0)
            {
                bool bValerror = ClaimData.OrgHierarchyValidate();
                if (bValerror)
                {
                    Errors.Add(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ValidationError", base.ClientId), Configuration), "Selected Department Not Within Effective Date Range", BusinessAdaptorErrorType.Error);
                }
            }
        }

        private void ValidateFinancialKey()
        {
            if (ClaimData.ClaimId > 0)
            {
                string query;
                FinancialData objFinancial = new(base.ClientId, base.Adaptor.ConnectionString);
                if (Conversion.ConvertStrToBool(ClaimData.Context.InternalSettings.SysSettings.FilterfinancialkeywithPolicyLOB.ToString()))
                {
                    ValidatePolicyCode(objFinancial);
                }
                else
                {
                    query = "SELECT CLAIM_TYPE_CODE FROM CLAIM WHERE CLAIM_ID=" + ClaimData.ClaimId;
                    int claimTypeCode = Convert.ToInt32(ClaimData.Context.DbConn.ExecuteScalar(query).ToString());
                    if (ClaimData.ClaimTypeCode != claimTypeCode)
                    {
                        objFinancial.GetFinancialKeyFromClaimType(claimTypeCode, ClaimData.Context.LocalCache.GetCodeId("GC", "LINE_OF_BUSINESS"));
                        bool bResult = m_objFinancialData.CompareReserveKeys(objFinancial.FinancialKey);
                        if (!bResult)
                        {
                            Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(Globalization.GetString("Validation.DifferentClaimType", base.ClientId)), BusinessAdaptorErrorType.Error);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// bs the validate new coverage dwnloaded on claim.
        /// </summary>
        /// <param name="iClaimId">The i claim identifier.</param>
        /// <param name="iPolicyId">The i policy identifier.</param>
        /// <returns></returns>
        private bool ValidateNewCoverageDwnloadedOnClaim(int iClaimId, int iPolicyId)
        {
            bool bNewCoverage = false;
            int iCountCoverageonClaim = DbFactory.ExecuteAsType<int>(ClaimData.Context.DbConnLookup.ConnectionString, string.Format("SELECT COUNT(POLCVG_ROW_ID) FROM POLICY_X_CVG_TYPE PXCT INNER JOIN POLICY_X_UNIT PXU ON PXU.POLICY_UNIT_ROW_ID=PXCT.POLICY_UNIT_ROW_ID INNER JOIN CLAIM_X_POLICY CXP ON CXP.POLICY_ID=PXU.POLICY_ID WHERE PXU.POLICY_ID= {0} AND CXP.CLAIM_ID={1}", iPolicyId, iClaimId));
            int iCountCoverageonClaimXPolDed = DbFactory.ExecuteAsType<int>(ClaimData.Context.DbConnLookup.ConnectionString, string.Format("SELECT COUNT(POLCVG_ROW_ID) FROM CLAIM_X_POL_DED CXPD WHERE CXPD.POLICY_ID= {0} AND CXPD.CLAIM_ID={1}", iPolicyId, iClaimId));
            if (iCountCoverageonClaim > iCountCoverageonClaimXPolDed)
            {
                bNewCoverage = true;
            }

            return bNewCoverage;
        }
        private void ValidatePolicies()
        {
            if (m_objFinancialData.FinancialKey.PolicyCvgRowId)
            {
                foreach (int iPolicyId in arrPoliciesDeleted)
                {
                    Dictionary<string, object> sqlParameters = new();
                    string sSQL = "SELECT COUNT(*) FROM RESERVE_CURRENT,COVERAGE_X_LOSS, POLICY_X_CVG_TYPE,POLICY_X_UNIT WHERE RESERVE_CURRENT.POLCVG_LOSS_ROW_ID = COVERAGE_X_LOSS.CVG_LOSS_ROW_ID AND POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID= POLICY_X_UNIT.POLICY_UNIT_ROW_ID AND  COVERAGE_X_LOSS.POLCVG_ROW_ID = POLICY_X_CVG_TYPE.POLCVG_ROW_ID AND RESERVE_CURRENT.CLAIM_ID = ~ClaimId~ AND POLICY_X_UNIT.POLICY_ID = ~iPolicyId~";
                    sqlParameters.Add("ClaimId", ClaimData.ClaimId);
                    sqlParameters.Add("iPolicyId", iPolicyId);
                    int iRecordCount = Convert.ToInt32(DbFactory.ExecuteScalar(ClaimData.Context.DbConn.ConnectionString, sSQL, sqlParameters));
                    if (iRecordCount > 0)
                    {
                        Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.Policies", base.ClientId), Configuration)), BusinessAdaptorErrorType.Error);
                        break;
                    }
                }
            }
        }

        private void ValidatePolicy()
        {
            bool bCheckPolicyValidation = false;
            if (!string.IsNullOrEmpty(base.GetSysExDataNodeText("CheckPolicyValidation")))
            {
                bCheckPolicyValidation = Conversion.ConvertStrToBool(base.GetSysExDataNodeText("CheckPolicyValidation"));
            }
            if (!m_objFinancialData.FinancialKey.PolicyCvgRowId)
            {
                if (objLobSettings.UseEnhPolFlag == -1)
                {
                    if (!ValidatePolicy(ClaimData.PrimaryPolicyIdEnh))
                    {
                        ClaimData.PrimaryPolicyIdEnh = 0;
                    }
                }
                else
                {
                    if (bCheckPolicyValidation && !ValidatePolicy(ClaimData.PrimaryPolicyId))
                    {
                        ClaimData.PrimaryPolicyId = 0;
                    }
                }
            }
        }
        /// <summary>
        /// Validates the policy.
        /// </summary>
        /// <param name="policyId">The policy identifier.</param>
        /// <returns></returns>
        private bool ValidatePolicy(int policyId)
        {
            string sSQL = CreateSqlForSelectingPolicy(policyId, true);
            using DbReader objReader = ClaimData.Context.DbConnLookup.ExecuteReader(sSQL);
            return objReader.Read();
        }
        private void ValidatePolicyCode(FinancialData objFinancial)
        {
            string query = "SELECT POLICY_LOB_CODE FROM CLAIM WHERE CLAIM_ID=" + ClaimData.ClaimId;
            int policyLOBCode = Convert.ToInt32(ClaimData.Context.DbConn.ExecuteScalar(query).ToString());
            if (ClaimData.PolicyLOBCode != policyLOBCode)
            {
                objFinancial.GetFinancialKeyFromPolicyLOB(policyLOBCode, ClaimData.Context.LocalCache.GetCodeId("GC", "LINE_OF_BUSINESS"));
                bool bResult = m_objFinancialData.CompareReserveKeys(objFinancial.FinancialKey);
                if (!bResult)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(Globalization.GetString("Validation.DifferentPolicyLOB", base.ClientId)), BusinessAdaptorErrorType.Error);
                }
            }
        }

        private void ValidatePolicyDates(Event objEvent, ClaimXPolicy ClaimDataXPolicy)
        {
            Policy objPolicy = (Policy)ClaimData.Context.Factory.GetDataModelObject("Policy", false);
            objPolicy.MoveTo(ClaimDataXPolicy.PolicyId);
            int iPolicySystemId = objPolicy.PolicySystemId;
            bool bResult = ClaimData.FinancialData.CompareFinancialKey(iPolicySystemId);
            ValidatePolicyEffectiveDate(objEvent, objPolicy);

            if (!bResult)
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(Globalization.GetString("Validation.DifferentClaimPolicy", base.ClientId)), BusinessAdaptorErrorType.Error);
            }

            bResult = ClaimData.FinancialData.CompareFinancialKey(iPolicySystemId);
            if (!string.IsNullOrEmpty(objPolicy.ExpirationDate) && !objEvent.Context.InternalSettings.SysSettings.EditclaimEvtDate)
            {
                if ((ClaimData.DateOfClaim.CompareTo(objPolicy.ExpirationDate) > 0) && (objEvent.DateOfEvent.CompareTo(objPolicy.ExpirationDate) > 0) && (!string.IsNullOrEmpty(ClaimData.DateRptdToRm) && ClaimData.DateRptdToRm.CompareTo(objPolicy.EffectiveDate) > 0))
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(Globalization.GetString("ClaimMade.Claim.EventClaimEffectiveDatePolicy", base.ClientId)), BusinessAdaptorErrorType.Error);
                }
                else if (objEvent.DateOfEvent.CompareTo(objPolicy.ExpirationDate) > 0 && (!string.IsNullOrEmpty(ClaimData.DateRptdToRm) && ClaimData.DateRptdToRm.CompareTo(objPolicy.EffectiveDate) > 0))
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(Globalization.GetString("ClaimMade.Claim.EventEffectiveDatePolicy", base.ClientId)), BusinessAdaptorErrorType.Error);
                }
            }

            if (!bResult)
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId),
                             String.Format(Globalization.GetString("Validation.DifferentClaimPolicy", base.ClientId)),
                             BusinessAdaptorErrorType.Error);
            }
        }

        private void ValidatePolicyEffectiveDate(Event objEvent, Policy objPolicy)
        {
            if (!string.IsNullOrEmpty(objPolicy.EffectiveDate) && !objEvent.Context.InternalSettings.SysSettings.EditclaimEvtDate)
            {
                if ((ClaimData.DateOfClaim.CompareTo(objPolicy.EffectiveDate) < 0) && (objEvent.DateOfEvent.CompareTo(objPolicy.EffectiveDate) < 0) && (!string.IsNullOrEmpty(ClaimData.DateRptdToRm) && ClaimData.DateRptdToRm.CompareTo(objPolicy.EffectiveDate) < 0))
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(Globalization.GetString("ClaimMade.Claim.EventClaimEffectiveDatePolicy", base.ClientId)), BusinessAdaptorErrorType.Error);
                }
                else if (objEvent.DateOfEvent.CompareTo(objPolicy.EffectiveDate) < 0 && (!string.IsNullOrEmpty(ClaimData.DateRptdToRm) && ClaimData.DateRptdToRm.CompareTo(objPolicy.EffectiveDate) < 0))
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(Globalization.GetString("ClaimMade.Claim.EventEffectiveDatePolicy", base.ClientId)), BusinessAdaptorErrorType.Error);
                }
            }
        }

        private void ValidateRecordDates(Event objEvent, string sOrgLevelToday, DateTime dtOrgLevelCurrentDateTime, string sToday, string dateFormat, bool isTimeZoneTrackingEnabled)
        {
            if (isTimeZoneTrackingEnabled)
            {
                if (objEvent.DateOfEvent.CompareTo(sOrgLevelToday) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId), Configuration), CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.EventDate", base.ClientId), Configuration), dtOrgLevelCurrentDateTime.ToString(dateFormat)), BusinessAdaptorErrorType.Error);
                }

                if (ClaimData.DateOfClaim.CompareTo(sOrgLevelToday) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId), Configuration), CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.ClaimDate", base.ClientId), Configuration), dtOrgLevelCurrentDateTime.ToString(dateFormat)), BusinessAdaptorErrorType.Error);
                }
            }
            else
            {
                if (objEvent.DateOfEvent.CompareTo(sToday) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId), Configuration), CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.EventDate", base.ClientId), Configuration), OverRideDate.ToString(dateFormat)), BusinessAdaptorErrorType.Error);
                }

                if (ClaimData.DateOfClaim.CompareTo(sToday) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId), Configuration), CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.ClaimDate", base.ClientId), Configuration), OverRideDate.ToString(dateFormat)), BusinessAdaptorErrorType.Error);
                }
            }
        }

        private string ValidateTime(Event objEvent, int OrgTimeZoneLevel, string sOrgLevelToday, DateTime dtOrgLevelCurrentDateTime, string sOrgLevelCurrentTime, int iTimeZoneTracking)
        {
            string sToday = Conversion.ToDbDate(OverRideDate);
            string sTime = Conversion.GetTime(System.DateTime.Now.ToShortTimeString());
            bool isTimeZoneTrackingEnabled = iTimeZoneTracking != 0 && OrgTimeZoneLevel != 0;
            ValidateTimeReported(objEvent, sOrgLevelToday, dtOrgLevelCurrentDateTime, sOrgLevelCurrentTime, sToday, sTime, isTimeZoneTrackingEnabled);

            if (isTimeZoneTrackingEnabled)
            {
                if (ClaimData.DateOfClaim.CompareTo(sOrgLevelToday) == 0 && ClaimData.TimeOfClaim.CompareTo(sOrgLevelCurrentTime) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.TimeOfClaim", base.ClientId), Configuration), dtOrgLevelCurrentDateTime.ToLongTimeString()), BusinessAdaptorErrorType.Error);
                }
            }
            else if (ClaimData.DateOfClaim.CompareTo(sToday) == 0 && ClaimData.TimeOfClaim.CompareTo(sTime) > 0)
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.TimeOfClaim", base.ClientId), Configuration), System.DateTime.Now.ToLongTimeString()), BusinessAdaptorErrorType.Error);
            }

            if (isTimeZoneTrackingEnabled)
            {
                if (objEvent.DateOfEvent.CompareTo(sOrgLevelToday) == 0 && objEvent.TimeOfEvent.CompareTo(sOrgLevelCurrentTime) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.TimeOfEvent", base.ClientId), Configuration), dtOrgLevelCurrentDateTime.ToLongTimeString()), BusinessAdaptorErrorType.Error);
                }
            }
            else if (objEvent.DateOfEvent.CompareTo(sToday) == 0 && objEvent.TimeOfEvent.CompareTo(sTime) > 0)
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.TimeOfEvent", base.ClientId), Configuration), System.DateTime.Now.ToLongTimeString()), BusinessAdaptorErrorType.Error);
            }

            return sToday;
        }

        private void ValidateTimeReported(Event objEvent, string sOrgLevelToday, DateTime dtOrgLevelCurrentDateTime, string sOrgLevelCurrentTime, string sToday, string sTime, bool isTimeZoneTrackingEnabled)
        {
            if (isTimeZoneTrackingEnabled)
            {
                if (objEvent.DateReported.CompareTo(sOrgLevelToday) == 0 && objEvent.TimeReported.CompareTo(sOrgLevelCurrentTime) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.TimeReported", base.ClientId), Configuration), dtOrgLevelCurrentDateTime.ToLongTimeString()), BusinessAdaptorErrorType.Error);
                }
            }
            else if (objEvent.DateReported.CompareTo(sToday) == 0 && objEvent.TimeReported.CompareTo(sTime) > 0)
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId), String.Format(CommonFunctions.FilterBusinessMessage(Globalization.GetString("Field.TimeReported", base.ClientId), Configuration), System.DateTime.Now.ToLongTimeString()), BusinessAdaptorErrorType.Error);
            }
        }
    }
}