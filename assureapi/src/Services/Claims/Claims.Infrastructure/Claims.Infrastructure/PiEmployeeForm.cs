using Claims.Cache;
using Claims.Common;
using Claims.DataModel;
using Claims.Db;
using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Infrastructure
{
    public class PiEmployeeForm : DataEntryFormBase
    {
        /// <summary>
        /// The class name
        /// </summary>
        const string CLASS_NAME = "PiEmployee";
        const string FILTER_KEY_NAME = "EventId";
        const string FILTER_KEY_NAME2 = "ParentRowId";
        const string FILTER_KEY_NAME3 = "ParentTableName";
        private int m_iEventId = 0;
        private int m_iParentRowId = 0;
        readonly int iUseCaseMgmt = 0;
        readonly private string sConnectionString = null; // Mob apps
        readonly private string sLangCode;

        //Start gsingh272 RMA-59608
        //start BSI Custom performance svinchurkar RMA-53827       
        Claim objClaim = null;
        Event objEvent = null;
        //end BSI Custom performance svinchurkar RMA-53827  
        //End gsingh272 RMA-59608
        private PiEmployee PiEmployee
        {
            get
            {
                return objData as PiEmployee;
            }
        }

        /// <summary>
        /// Gets the object cache.
        /// </summary>
        /// <value>
        /// The object cache.
        /// </value>
        private LocalCache ObjCache
        {
            get
            {
                return objData.Context.LocalCache;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PiEmployeeForm"/> class.
        /// </summary>
        /// <param name="fda">The fda.</param>
        public PiEmployeeForm(FormDataAdaptor fda)
            : base(fda)
        {
            base.m_ClassName = CLASS_NAME;
            sConnectionString = fda.ConnectionString;
            sLangCode = Convert.ToString(fda.UserLogin.objUser.NlsCode);
        }

        private bool IsDuplicateSSN()
        {           
            string sSQL;

            if (base.GetSysExDataNodeText("DupSSN") != null && base.GetSysExDataNodeText("DupSSN").Trim() == "AfterIgnore")
                return false;
            DbConnection objDbConnection;

            if (PiEmployee.PiEntity.EntityId.ToString() != "0")
            {
                sSQL = "SELECT TAX_ID FROM ENTITY WHERE ENTITY_ID = " + PiEmployee.PiEntity.EntityId.ToString();
                objDbConnection = DbFactory.GetDbConnection(PiEmployee.Context.DbConn.ConnectionString);
                objDbConnection?.Open();
                string sTaxId = Conversion.ConvertObjToStr(objDbConnection?.ExecuteScalar(sSQL));
                if (sTaxId == PiEmployee.PiEntity.TaxId)
                    return false;

                objDbConnection?.Close();
            }
            if (PiEmployee.PiEntity.TaxId.Trim() != "")
            {
                sSQL = "SELECT TAX_ID FROM ENTITY WHERE TAX_ID = " + Utilities.FormatSqlFieldValue(PiEmployee.PiEntity.TaxId.Trim()) + " AND ENTITY_ID <> " + PiEmployee.PiEntity.EntityId.ToString() + " AND DELETED_FLAG = 0 ";
                objDbConnection = DbFactory.GetDbConnection(PiEmployee.Context.DbConn.ConnectionString);
                objDbConnection?.Open();
                Object objDuplicate = objDbConnection?.ExecuteScalar(sSQL);
                objDbConnection?.Close();
                if (objDuplicate != null)
                {
                    base.ResetSysExData("DupSSN", objDuplicate);
                    return true;
                }
            }

            return false;

        }


        /// <summary>
        /// Initializes the form.
        /// </summary>
        public override void Init()
        {
            InitNew();
        }

        /// <summary>
        /// Initializes the new.
        /// </summary>
        public override void InitNew()
        {
            string sFilter;
            string m_sParentTableName;
            base.InitNew();
         
            this.m_iParentRowId = ((Claims.Application.PiEmployee)this.RequestData.ViewModel).ParentRowId;
            m_sParentTableName = ((Claims.Application.PiEmployee)this.RequestData.ViewModel).ParentTableName;

            this.PiEmployee.ParentRowId = this.m_iParentRowId;

            switch (m_sParentTableName.ToUpper())
            {
                case "CLAIMGC":
                case "CLAIMDI":
                case "CLAIMPC":
                case "CLAIMWC":
                case "CLAIMVA":
                case "CLAIMHC":
                case "CLAIMLC":
                    m_iEventId = CommonFunctions.GetEventIdByClaimId(this.m_iParentRowId, this.sConnectionString);
                    this.PiEmployee.ParentTableName = Globalization.PIParentComponent.CLAIM.ToString();
                    sFilter = objData.PropertyNameToField(FILTER_KEY_NAME2) + "=" + this.m_iParentRowId + " AND " + objData.PropertyNameToField(FILTER_KEY_NAME3) + " = '" + this.PiEmployee.ParentTableName + "' ";
                    break;
                case "CLAIMXPOLICY":
                    m_iEventId = CommonFunctions.GetEventIdByPolicyId(this.m_iParentRowId, this.sConnectionString);
                    this.PiEmployee.ParentTableName = Globalization.PIParentComponent.POLICY.ToString();
                    sFilter = objData.PropertyNameToField(FILTER_KEY_NAME2) + "=" + this.m_iParentRowId + " AND " + objData.PropertyNameToField(FILTER_KEY_NAME3) + " = '" + this.PiEmployee.ParentTableName + "' ";
                    break;
                case "LITIGATIONS":
                    m_iEventId = CommonFunctions.GetEventIdByLitigationRowId(this.m_iParentRowId, this.sConnectionString);
                    this.PiEmployee.ParentTableName = Globalization.PIParentComponent.CLAIM_X_LITIGATION.ToString();
                    sFilter = objData.PropertyNameToField(FILTER_KEY_NAME2) + "=" + this.m_iParentRowId + " AND " + objData.PropertyNameToField(FILTER_KEY_NAME3) + " = '" + this.PiEmployee.ParentTableName + "' ";
                    break;
                default:
                    m_iEventId = m_iParentRowId;
                    this.PiEmployee.ParentTableName = Globalization.PIParentComponent.EVENT.ToString();
                    sFilter = "(" + objData.PropertyNameToField(FILTER_KEY_NAME) + "=" + this.m_iEventId.ToString() + " OR (" + objData.PropertyNameToField(FILTER_KEY_NAME2) + "=" + this.m_iParentRowId + " AND " + objData.PropertyNameToField(FILTER_KEY_NAME3) + " = '" + this.PiEmployee.ParentTableName + "'))";
                    break;
            }
            //-----sgupta320:Jira 15676
            //Nikhil Garg	03/02/2006 
            //Moved from problematic Code below (Not to save before user presses Save button)
            int iPiEid = base.GetSysExDataNodeInt("PiEid");
            sFilter += " AND PI_EID=" + iPiEid;

            (objData as INavigation).Filter = sFilter;

            this.PiEmployee.EventId = this.m_iEventId;
            this.PiEmployee.PiEid = iPiEid;

            //Start gsingh272 RMA-59608
            //start BSI Custom performance svinchurkar RMA-53827   
            if (string.Compare(this.PiEmployee.ParentTableName, "CLAIM", true) == 0)
            {
                objClaim = (Claim)this.PiEmployee.Context.Factory.GetDataModelObject("Claim", false);
                objClaim.MoveTo(PiEmployee.ParentRowId);
            }

            if (string.Compare(this.PiEmployee.ParentTableName, "EVENT", true) == 0)
            {
                Event objParentEvent = (Event)this.PiEmployee.Context.Factory.GetDataModelObject("Event", false);
                objParentEvent.MoveTo(PiEmployee.ParentRowId);
                objEvent = objParentEvent;
            }
            else
            {
                objEvent = (Event)this.PiEmployee.Context.Factory.GetDataModelObject("Event", false);
                objEvent.MoveTo(this.PiEmployee.EventId);
            }

            if (iPiEid > 0) //Neha
            {
                //this is  to check if front end is employee or injury.
                string sSQL = "SELECT EMPLOYEE_EID FROM EMPLOYEE where EMPLOYEE_EID =" + iPiEid;
                int iEmplEID;
                iEmplEID = this.PiEmployee.Context.DbConnLookup.ExecuteInt(sSQL);

                if (iEmplEID > 0)
                {
                    Employee objEmployee =
                        (Employee)this.PiEmployee.Context.Factory.GetDataModelObject("Employee", false);

                    objEmployee.MoveTo(iEmplEID);
                    objEmployee.CopyToPiEmployee(this.PiEmployee);
                }
            }

            if (PiEmployee.Context.InternalSettings.SysSettings.UseEntityRole && PiEmployee.PiEntity.EntityId <= 0 && PiEmployee.PiEntity.NameType <= 0)
            {
                PiEmployee.PiEntity.NameType = ObjCache.GetCodeId("IND", "ENTITY_NAME_TYPE");
            }

            string sPiRowId = RequestData.SysFormId.ToString();

            if (!string.IsNullOrEmpty(sPiRowId))
            {
                SetSecurityID();
            }

        }

        public override void BeforeSave(ref bool Cancel)
        {
            int iRoleTableId = this.PiEmployee.Context.LocalCache.GetTableId(Globalization.IndividualGlossaryTableNames.EMPLOYEES.ToString());
            this.m_iParentRowId = Conversion.ConvertStrToInteger(base.GetSysExDataNodeText("ParentRowId"));
            if ((this.SecurityId == RMB_WC_PI && base.CurrentAction == EnumFormActionType.Save &&
                !(this.m_objData as PiEmployee).IsNew && !PiEmployee.Context.RMUser.IsAllowedEx(RMO_WC_EMPLOYEE, RMO_UPDATE)) ||
                (this.SecurityId == RMB_WC_PI && base.CurrentAction == EnumFormActionType.Save &&
                !(this.m_objData as PiEmployee).IsNew && !PiEmployee.Context.RMUser.IsAllowedEx(RMPermissions.RMO_EMPLOYEE, RMO_UPDATE)))
            {
                Cancel = true;
                return;
            }

            //aaggarwal29 : RMA-21534 start
            if (this.PiEmployee.PiRowId <= 0 && (this.m_objData as PiEmployee).IsNew && (!this.PiEmployee.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_CREATE)))
            {
                Errors.Add(Globalization.GetString("SaveError", base.ClientId),
                    String.Format(Globalization.GetString("PI.NoCreatePermission", base.ClientId)),
                    BusinessAdaptorErrorType.Warning);
                Cancel = true;
                return;
            }
            //aaggarwal29 : RMA-21534 end


            // Anjaneya : MITS 9941
            int iPiEid = Conversion.ConvertStrToInteger(base.GetSysExDataNodeText("PiEid"));
            // Anjaneya : MITS 12476
            if (iPiEid > 0 && (this.m_objData as PiEmployee).IsNew)
            {
                //avipinsrivas Start : Worked for Jira-340               
                string sSQL;
                if (this.PiEmployee.Context.InternalSettings.SysSettings.UseEntityRole)
                    sSQL = string.Format("SELECT PI_ROW_ID FROM PERSON_INVOLVED WHERE PARENT_ROW_ID= {0} AND PI_EID= {1} AND ROLE_TABLE_ID= {2} AND  PARENT_TABLE_NAME = '{3}' ", this.m_iParentRowId, iPiEid, iRoleTableId, this.PiEmployee.ParentTableName);
                else
                    sSQL = string.Format("SELECT PI_ROW_ID FROM PERSON_INVOLVED WHERE PARENT_ROW_ID= {0} AND PI_EID= {1} AND  PARENT_TABLE_NAME = '{2}' ", this.m_iParentRowId, iPiEid, this.PiEmployee.ParentTableName);

                int iPiRowId = this.PiEmployee.Context.DbConnLookup.ExecuteInt(sSQL);
                if (iPiRowId > 0)
                {
                    Cancel = true;
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), string.Format(Globalization.GetString("Validation.EmployeeAlreadyExistsAsPI", base.ClientId, sLangCode), this.PiEmployee.ParentTableName.ToLower()), BusinessAdaptorErrorType.Error);
                    return;
                }

            }
            if (IsDuplicateSSN())
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId), string.Empty, BusinessAdaptorErrorType.IgnoreErrorMessage);
                Cancel = true;
            }
        }

        public override void AfterSave()
        {
            base.ResetSysExData("DupSSN", "");
        }

        public override void OnUpdateForm()
        {
            base.OnUpdateForm();

            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            SetWorkLossButton();
            SetRestrictionButton();

            base.AddKillNode("btnInjury");
            SetSecurityID();
            string objWeeksPerMonth;

            SetEntityCategory();
            SetLaunchButton();

            string sSubTitleText = SetSubTitleText();
            base.ResetSysExData("SubTitle", sSubTitleText);

            if (this.PiEmployee != null && Convert.ToString(this.PiEmployee.PiEid) != "" && this.PiEmployee.PiEid > 0)
            {
                this.CurrentAction = EnumFormActionType.ApplyLookupData;
            }

            SetWorkDays();
            SetSysExWorkFlag();

            CheckAutoGenerateEmpNo();

            if (string.IsNullOrEmpty(base.GetSysExDataNodeText("DupSSN")))
                base.ResetSysExData("DupSSN", "");

            string sEventDateFromDB = string.Empty;
            UpdateSubTitleText(ref sSubTitleText, ref sEventDateFromDB);
            SetSysExEmployeeAge(sEventDateFromDB);

            SetTreatmentDetailNodes();

            if (PiEmployee.PiEid > 0 && !PiEmployee.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_PI_EMP_VIEW_SSN))
                base.AddKillNode("taxid");

            if (RequestData.SysFormPForm != null && RequestData.SysFormPForm.ToLower() != "events" && (PiEmployee.PiEid > 0 && !PiEmployee.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_PI_EMP_UPDATE_SSN)))
            {
                base.AddReadOnlyNode("taxid");
            }

            ModifyControlForSSNMandatory(sqlParameters);
            RemoveSalaryNodes();
            SetDirtyFlagNode();
            SetTaxIdNode();
            SetCaseManagementListNode();

            objWeeksPerMonth = PiEmployee.Context.InternalSettings.ColLobSettings[844].NoWeeksPerMonth.ToString();
            base.SysEx.weekspermonth = objWeeksPerMonth;
            SetSysExDiaryMessageNode();

            base.AddKillNode("injuryinfo");

            SetUnitNo();

            ModifyClueReportingFields();
            SetSysExEntityType();

            if (base.RequestData.SysSid != 0)
                base.RequestData.SysSid = m_SecurityId;

            SetInjuryFields();

            SetGstNodes();
            SetEmploymentDetails();

            if (!this.objData.Context.InternalSettings.SysSettings.UseMedicalManagement)
            {
                base.AddKillNode("btnmedicalmanagement");
            }

            base.ModifyControlProperties("weeklyhours", "allowdecimal", "true");
            ShowHideToolbarButtons();
        }

        private void SetSysExDiaryMessageNode()
        {
            string objDiaryMessageNode = base.GetSysExDataNodeText("DiaryMessage");
            if (objDiaryMessageNode == null)
            {
                base.CreateSysExData("DiaryMessage");
            }
        }

        private void SetCaseManagementListNode()
        {
            if (iUseCaseMgmt != -1)
            {
                base.AddKillNode("casemanagementlist");
            }
        }

        private void SetDirtyFlagNode()
        {
            if (this.PiEmployee.PiRowId > 0 || this.PiEmployee.PiEid <= 0)
                base.AddKillNode("javascript_SetDirtyFlag");
        }

        private void SetTaxIdNode()
        {
            if (PiEmployee.PiEid > 0 && !PiEmployee.Context.RMUser.IsAllowedEx(RMPermissions.RMO_EMPLOYEE, RMPermissions.RMO_EMPLOYEE_VIEW_SSN))
            {
                base.AddKillNode("taxid");
            }
        }

        private void SetRestrictionButton()
        {
            int restrictions_securityid = Convert.ToInt32(this.SetSecurityIDForRestrictions());
            if (!PiEmployee.Context.RMUser.IsAllowedEx(restrictions_securityid))
            {
                base.AddKillNode("btnRestr");
            }
        }

        private void SetWorkLossButton()
        {
            int workloss_securityid = Convert.ToInt32(this.SetSecurityIDForWorkloss());

            if (!PiEmployee.Context.RMUser.IsAllowedEx(workloss_securityid))
            {
                base.AddKillNode("btnWorkloss");
            }
        }

        private void SetTreatmentDetailNodes()
        {
            if (!PiEmployee.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_VIEW_HOSPITAL_INFO))
                base.AddKillNode("hospitallist");
            if (!PiEmployee.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_VIEW_PHYSICIAN_INFO))
                base.AddKillNode("physicianslist");
            if (!PiEmployee.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_VIEW_DIAGNOSIS_INFO))
                base.AddKillNode("diagnosislist");
            if (!PiEmployee.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_VIEW_TREATMENT_INFO))
                base.AddKillNode("treatmentlist");
        }

        private void ShowHideToolbarButtons()
        {
            if (string.Equals(base.GetSysExDataNodeText("FromClaim"), "true", StringComparison.InvariantCultureIgnoreCase))
            {
                base.AddReadOnlyNode("readOnlyPage");
                base.AddKillNode("save");
                base.AddKillNode("delete");
                base.AddKillNode("attach");
                base.AddKillNode("filtereddiary");
                base.AddKillNode("diary");
                base.AddKillNode("injuryillnessaction");
                base.AddKillNode("comments");
                base.AddKillNode("recordsummary");
                base.AddKillNode("enhancednotes");
                base.AddKillNode("restriction");
                base.AddKillNode("workLoss");
                base.AddKillNode("injuryillnessaction");
                base.AddKillNode("btnmedicalmanagement");
                base.AddKillNode("btnbodyinjuryillness");
                base.AddKillNode("btnInjury");
                base.AddKillNode("lookupux");

            }
        }

        private void SetEmploymentDetails()
        {
            if (PiEmployee.EmployementCountry == 0)
            {
                PiEmployee.EmployementCountry = PiEmployee.Context.InternalSettings.SysSettings.DefaultCountry;
            }

            if (PiEmployee.SalaryCurrency == 0)
            {
                PiEmployee.SalaryCurrency = PiEmployee.Context.InternalSettings.SysSettings.BaseCurrencyType;
            }

            if (!Conversion.ConvertStrToBool(PiEmployee.Context.InternalSettings.SysSettings.UseMultiCurrency.ToString()))
            {
                base.AddKillNode("salarycurrency");
            }

            if (PiEmployee.EmployementCountry != PiEmployee.Context.LocalCache.GetCodeId("AUS", "COUNTRY"))
            {
                base.AddKillNode("medicallevy");
                base.AddKillNode("resident");
                base.AddKillNode("thresholdclaimed");
                base.AddKillNode("helpsslapplicable");
                base.AddKillNode("sfssapplicable");

            }
        }

        private void SetGstNodes()
        {
            if (!CommonFunctions.UseGST(PiEmployee.Context.DbConn.ConnectionString, PiEmployee.PiEntity.CountryCode, base.ClientId))
            {
                base.AddKillNode("gstregistered");
                base.AddKillNode("gstnumber");
                base.AddKillNode("gststatus");
            }

            bool bdisplayGSTFields = Conversion.ConvertObjToBool(DbFactory.ExecuteScalar(objData.Context.DbConn.ConnectionString, "SELECT USE_GST FROM GST_SETTING WHERE USE_GST<>0"), base.ClientId);

            base.ResetSysExData("usegst", bdisplayGSTFields);
            if (!PiEmployee.PiEntity.GSTRegistered)
            {
                base.ModifyControlProperties("gstnumber", "required", "no");
                base.AddReadOnlyNode("gststatus");
            }
        }

        private void SetWorkDays()
        {
            if (this.CurrentAction == EnumFormActionType.AddNew)
            {
                PiEmployee.WorkFriFlag = PiEmployee.Context.InternalSettings.SysSettings.WorkFri;
                PiEmployee.WorkMonFlag = PiEmployee.Context.InternalSettings.SysSettings.WorkMon;
                PiEmployee.WorkSatFlag = PiEmployee.Context.InternalSettings.SysSettings.WorkSat;
                PiEmployee.WorkSunFlag = PiEmployee.Context.InternalSettings.SysSettings.WorkSun;
                PiEmployee.WorkThuFlag = PiEmployee.Context.InternalSettings.SysSettings.WorkThu;
                PiEmployee.WorkTueFlag = PiEmployee.Context.InternalSettings.SysSettings.WorkTue;
                PiEmployee.WorkWedFlag = PiEmployee.Context.InternalSettings.SysSettings.WorkWed;
            }
        }

        private void RemoveSalaryNodes()
        {
            if (!PiEmployee.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_ENABLE_SALARY))
            {
                base.AddKillNode("paytypecode");
                base.AddKillNode("payamount");
                base.AddKillNode("hourlyrate");
                base.AddKillNode("weeklyhours");
                base.AddKillNode("weeklyrate");
                base.AddKillNode("monthlyrate");
                base.AddKillNode("dailyhours");
                base.AddKillNode("dailyrate");
                base.AddKillNode("collateralsources");
                base.AddKillNode("collateraloffset");
            }
        }

        private void SetSysExWorkFlag()
        {
            string sWorkFlags = PiEmployee.WorkSunFlag + ","
                            + PiEmployee.WorkMonFlag + ","
                            + PiEmployee.WorkTueFlag + ","
                            + PiEmployee.WorkWedFlag + ","
                            + PiEmployee.WorkThuFlag + ","
                            + PiEmployee.WorkFriFlag + ","
                            + PiEmployee.WorkSatFlag;

            base.ResetSysExData("WorkFlags", sWorkFlags);
        }

        private void SetSysExEmployeeAge(string sEventDateFromDB)
        {
            if (PiEmployee.PiEntity.BirthDate != string.Empty)
                base.ResetSysExData("EmployeeAge", Utilities.CalculateAgeInYears(PiEmployee.PiEntity.BirthDate, sEventDateFromDB, base.ClientId, Configuration, ConnectionStrings));
            else
                base.ResetSysExData("EmployeeAge", "");
        }

        private void SetUnitNo()
        {
            if (PiEmployee.PolicyUnitRowId != 0)
            {
                DisplayUnitNo();
            }
            else
            {
                base.AddKillNode("Unitno");
            }
        }

        private void SetInjuryFields()
        {
            if (this.PiEmployee.DisabilityCode == 1043)
            {
                base.AddReadOnlyNode("injurieslist1");
                base.ModifyControlProperties("illnesscode1", "required", "yes");
            }
            else if (this.PiEmployee.DisabilityCode == 1044)
            {
                base.AddReadOnlyNode("illnesscode1");
                base.ModifyControlProperties("injurieslist1", "required", "yes");
            }
            else
            {
                base.AddReadOnlyNode("illnesscode1");
                base.AddReadOnlyNode("injurieslist1");
            }
            if (PiEmployee.Context.InternalSettings.SysSettings.UseMulBodyInjIllMapping && (PiEmployee.PiRowId > 0 && string.Equals(this.RequestData.SysFormName.ToLower(), "piemployee") && (PiEmployee.DisabilityCode == 0 || PiEmployee.DisabilityCode == -1)))
            {
                base.AddKillChildNode("bodyinjuryillness");
            }
        }

        private void SetSysExEntityType()
        {
            if (this.PiEmployee.Context.InternalSettings.SysSettings.UseEntityRole)
            {
                if (this.PiEmployee != null && this.PiEmployee.PiEntity != null && this.PiEmployee.PiEntity.NameType > 0)
                    this.ResetSysExData("EntityType", ObjCache.GetCodeDesc(this.PiEmployee.PiEntity.NameType));
                else
                    this.ResetSysExData("EntityType", ObjCache.GetCodeDesc(ObjCache.GetCodeId("IND", "ENTITY_NAME_TYPE")));
            }
            else
            {
                this.AddKillNode("entitytype");
            }
        }

        private void ModifyClueReportingFields()
        {
            if (!PiEmployee.Context.InternalSettings.SysSettings.UseCLUEReportingFields)
            {
                base.AddKillNode("cluesubjidentifier");
                base.AddKillNode("cluesubjremovalidentifier");
            }
            else
            {
                base.AddDisplayNode("cluesubjidentifier");
                base.AddDisplayNode("cluesubjremovalidentifier");
            }
        }

        private void ModifyControlForSSNMandatory(Dictionary<string, object> sqlParameters)
        {
            bool bSSNMandatory = false;
            if (PiEmployee.PiEntity.StateId > 0)
            {
                sqlParameters.Add("sEmpEntityStateId", PiEmployee.PiEntity.StateId);
                using (DbReader objReader = PiEmployee.Context.DbConnLookup.ExecuteReader("SELECT SSN_MANDATORY_FLAG FROM STATES WHERE STATE_ROW_ID= ~sEmpEntityStateId~", sqlParameters))
                {
                    if (objReader.Read())
                    {
                        bSSNMandatory = Conversion.ConvertStrToBool(Conversion.ConvertObjToStr(objReader.GetValue("SSN_MANDATORY_FLAG")));
                    }
                }
                if (bSSNMandatory)
                {
                    base.ModifyControlProperties("emptaxid", "required", "no");
                }
                sqlParameters.Clear();
            }

            base.ResetSysExData("SSNMandatory", bSSNMandatory);
        }

        private void UpdateSubTitleText(ref string sSubTitleText, ref string sEventDateFromDB)
        {
            if (objEvent is not null)
            {
                sEventDateFromDB = objEvent.DateOfEvent;
                if (!String.IsNullOrEmpty(sEventDateFromDB) && string.IsNullOrEmpty(base.GetSysExDataNodeText("DateOfEvent")))
                {
                    string sUIEventDate;
                    sUIEventDate = Conversion.ToDate(sEventDateFromDB).ToString("MM/dd/yyyy");
                    base.CreateSysExData("DateOfEvent", sUIEventDate);
                }
                switch (PiEmployee.ParentTableName.ToUpper())
                {
                    case "CLAIM":
                        if (objClaim != null)
                        {
                            sSubTitleText = string.Format(" [{0} * {1} {2}]", objClaim.ClaimNumber, PiEmployee.PiEntity.FirstName, PiEmployee.PiEntity.LastName);
                        }
                        break;
                    case "POLICY":
                        Policy objPolicy = (Policy)this.PiEmployee.Context.Factory.GetDataModelObject("Policy", false);
                        objPolicy.MoveTo(PiEmployee.ParentRowId);
                        sSubTitleText = string.Format(" [{0} * {1} {2}]", objPolicy.PolicyNumber, PiEmployee.PiEntity.FirstName, PiEmployee.PiEntity.LastName);
                        break;
                    case "CLAIM_X_LITIGATION":
                        sSubTitleText = string.Format(" [{0} * {1} {2}]", PiEmployee.ParentRowId, PiEmployee.PiEntity.FirstName, PiEmployee.PiEntity.LastName);
                        base.CreateSysExData("claimid", CommonFunctions.GetClaimIdByLitigationRowId(this.PiEmployee.ParentRowId, sConnectionString).ToString());
                        break;
                    default:
                        sSubTitleText = string.Format(" [{0} * {1} {2}]", objEvent.EventNumber, PiEmployee.PiEntity.FirstName, PiEmployee.PiEntity.LastName);
                        break;
                }

                base.ModifyControlProperties("formsubtitle", "title", sSubTitleText);
            }
        }

        private void SetLaunchButton()
        {
            if (!PiEmployee.Context.RMUser.IsAllowedEx(16500))
            {
                base.ResetSysExData("btnlaunch", false);
            }
            else
            {
                base.ResetSysExData("btnlaunch", true);
            }
        }

        private void SetEntityCategory()
        {
            if (this.PiEmployee.Context.InternalSettings.SysSettings.UseEntityRole)
            {
                base.RenderEntityCategoryList(this.PiEmployee.PiEntity);
            }
            else
                base.AddKillNode("entitycategory");
        }

        private string SetSubTitleText()
        {
            string sSubTitleText = string.Empty;
            string objEventNumberNode = base.GetSysExDataNodeText("EventNumber");

            if (string.IsNullOrEmpty(objEventNumberNode))
            {
                if (this.PiEmployee.Context.InternalSettings.SysSettings.UseAcrosoftInterface || this.PiEmployee.Context.InternalSettings.SysSettings.UseXybionDocumentInterface)
                {
                    string sEventnumber = this.PiEmployee.Context.DbConnLookup.ExecuteString("SELECT EVENT_NUMBER FROM EVENT WHERE EVENT_ID=" + this.PiEmployee.EventId);
                    base.CreateSysExData("EventNumber", sEventnumber);
                }
                else
                {
                    base.CreateSysExData("EventNumber");
                }
            }
            else if (objEventNumberNode.Length > 0)
            {
                sSubTitleText = string.Format(" [{0}]", objEventNumberNode);
            }

            string objClaimNumberNode = base.GetSysExDataNodeText("ClaimNumber");

            if (string.IsNullOrEmpty(objClaimNumberNode))
            {
                base.CreateSysExData("ClaimNumber");
            }
            else if (objClaimNumberNode.Length > 0)
            {
                sSubTitleText = string.Format(" [{0}]", objClaimNumberNode);
            }

            return sSubTitleText;
        }

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public override void OnValidate(ref bool Cancel)
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            bool bError = false;
            string sSQL;
            string sEventDateFromDB = objEvent.DateOfEvent;
            string sEventDate = Conversion.ToDate(sEventDateFromDB).ToString("MM/dd/yyyy");
            string sToday = Conversion.ToDbDate(OverRideDate);
            //rsushilaggar MITS 18991 Date 10/05/2010 
            string sHiredDateText = Globalization.GetString("Field.DateHired", base.ClientId, sLangCode) + ": " + Conversion.ToDate(PiEmployee.DateHired).ToString("MM/dd/yyyy");
            string sBirthDateText = Globalization.GetString("Field.BirthDate", base.ClientId, sLangCode) + ": " + Conversion.ToDate(PiEmployee.PiEntity.BirthDate).ToString("MM/dd/yyyy");
            if (PiEmployee.PiEntity.BirthDate != "")
            {
                if (PiEmployee.PiEntity.BirthDate.CompareTo(sToday) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        String.Format(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId, sLangCode), Globalization.GetString("Field.BirthDate", base.ClientId, sLangCode), OverRideDate.ToShortDateString()),
                        BusinessAdaptorErrorType.Error);

                    bError = true;
                }
                if (PiEmployee.PiEntity.BirthDate.CompareTo(sEventDateFromDB) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        String.Format(Globalization.GetString("Validation.MustBeLessThanEventDate", base.ClientId, sLangCode), Globalization.GetString("Field.BirthDate", base.ClientId, sLangCode), sEventDate),
                        BusinessAdaptorErrorType.Error);

                    bError = true;
                }
            }


            if (PiEmployee.DateHired != "")
            {
                if (PiEmployee.DateHired.CompareTo(sToday) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        String.Format(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId, sLangCode), Globalization.GetString("Field.DateHired", base.ClientId, sLangCode), OverRideDate.ToShortDateString()),
                        BusinessAdaptorErrorType.Error);

                    bError = true;
                }
                if (PiEmployee.DateHired.CompareTo(PiEmployee.PiEntity.BirthDate) < 0)
                {
                    //rsushilaggar MITS 18991 Date 10/05/2010
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        String.Format(Globalization.GetString("Validation.MustBeGreaterThan", base.ClientId, sLangCode), Globalization.GetString("Field.DateHired", base.ClientId, sLangCode), sBirthDateText),
                        BusinessAdaptorErrorType.Error);

                    bError = true;
                }
                if (PiEmployee.DateHired.CompareTo(sEventDateFromDB) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        String.Format(Globalization.GetString("Validation.MustBeLessThanEventDate", base.ClientId, sLangCode), Globalization.GetString("Field.DateHired", base.ClientId, sLangCode), sEventDate),
                        BusinessAdaptorErrorType.Error);

                    bError = true;
                }
            }

            if (PiEmployee.TermDate != "")
            {
                if (PiEmployee.TermDate.CompareTo(sToday) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        String.Format(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId, sLangCode), Globalization.GetString("Field.TermDate", base.ClientId, sLangCode), OverRideDate.ToShortDateString()),
                        BusinessAdaptorErrorType.Error);

                    bError = true;
                }
                if (PiEmployee.TermDate.CompareTo(PiEmployee.PiEntity.BirthDate) < 0)
                {
                    //rsushilaggar MITS 18991 Date 10/05/2010
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        String.Format(Globalization.GetString("Validation.MustBeGreaterThan", base.ClientId, sLangCode), Globalization.GetString("Field.TermDate", base.ClientId, sLangCode), sBirthDateText),
                        BusinessAdaptorErrorType.Error);

                    bError = true;
                }
                if (PiEmployee.TermDate.CompareTo(PiEmployee.DateHired) < 0)
                {
                    //rsushilaggar MITS 18991 Date 10/05/2010
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        String.Format(Globalization.GetString("Validation.MustBeGreaterThan", base.ClientId, sLangCode), Globalization.GetString("Field.TermDate", base.ClientId, sLangCode), sHiredDateText),
                        BusinessAdaptorErrorType.Error);

                    bError = true;
                }
                if (PiEmployee.TermDate.CompareTo(sEventDateFromDB) < 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        String.Format(Globalization.GetString("Validation.MustBeGreaterThanEventDate", base.ClientId, sLangCode), Globalization.GetString("Field.TermDate", base.ClientId, sLangCode), sEventDate),
                        BusinessAdaptorErrorType.Error);

                    bError = true;
                }

            }

            if (PiEmployee.DateOfDeath != "")
            {
                if (PiEmployee.DateOfDeath.CompareTo(sToday) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        String.Format(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId, sLangCode), Globalization.GetString("Field.DateOfDeath", base.ClientId, sLangCode), OverRideDate.ToShortDateString()),
                        BusinessAdaptorErrorType.Error);

                    bError = true;
                }
                if (PiEmployee.DateOfDeath.CompareTo(PiEmployee.PiEntity.BirthDate) < 0)
                {
                    //rsushilaggar MITS 18991 Date 10/05/2010
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        String.Format(Globalization.GetString("Validation.MustBeGreaterThan", base.ClientId, sLangCode), Globalization.GetString("Field.DateOfDeath", base.ClientId, sLangCode), sBirthDateText),
                        BusinessAdaptorErrorType.Error);

                    bError = true;
                }
                if (PiEmployee.DateOfDeath.CompareTo(PiEmployee.DateHired) < 0)
                {
                    //rsushilaggar MITS 18991 Date 10/05/2010
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        String.Format(Globalization.GetString("Validation.MustBeGreaterThan", base.ClientId, sLangCode), Globalization.GetString("Field.DateOfDeath", base.ClientId, sLangCode), sHiredDateText),
                        BusinessAdaptorErrorType.Error);

                    bError = true;
                }

            }

            if (PiEmployee.DateDriverslicexp != "" && PiEmployee.DateDriverslicexp.CompareTo(PiEmployee.PiEntity.BirthDate) < 0)
            {
                //rsushilaggar MITS 18991 Date 10/05/2010
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                    String.Format(Globalization.GetString("Validation.MustBeGreaterThan", base.ClientId, sLangCode), Globalization.GetString("Field.DateDriverslicexp", base.ClientId, sLangCode), sBirthDateText),
                    BusinessAdaptorErrorType.Error);

                bError = true;
            }

            if (PiEmployee.LastVerifiedDate != "")
            {
                if (PiEmployee.LastVerifiedDate.CompareTo(sToday) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        String.Format(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId, sLangCode), Globalization.GetString("Field.LastVerifiedDate", base.ClientId, sLangCode), OverRideDate.ToShortDateString()),
                        BusinessAdaptorErrorType.Error);

                    bError = true;
                }
                if (PiEmployee.LastVerifiedDate.CompareTo(PiEmployee.PiEntity.BirthDate) < 0)
                {
                    //rsushilaggar MITS 18991 Date 10/05/2010
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        String.Format(Globalization.GetString("Validation.MustBeGreaterThan", base.ClientId, sLangCode), sBirthDateText),
                        BusinessAdaptorErrorType.Error);

                    bError = true;
                }
            }

            if (PiEmployee.WorkPermitDate != "" && (PiEmployee.WorkPermitDate.CompareTo(PiEmployee.PiEntity.BirthDate) < 0))
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                    String.Format(Globalization.GetString("Validation.MustBeGreaterThan", base.ClientId, sLangCode), Globalization.GetString("Field.WorkPermitDate", base.ClientId, sLangCode), sBirthDateText),
                    BusinessAdaptorErrorType.Error);
                bError = true;
            }

            //Neha begin
            //akaur9 Field.FileClosingdate changed to Field.FileClosingDate 
            if (PiEmployee.FileClosingdate != "")
            {
                if (PiEmployee.FileClosingdate.CompareTo(sToday) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        String.Format(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId, sLangCode), Globalization.GetString("Field.FileClosingDate", base.ClientId, sLangCode), OverRideDate.ToShortDateString()),
                        BusinessAdaptorErrorType.Error);

                    bError = true;
                }
                if (PiEmployee.FileClosingdate.CompareTo(PiEmployee.PiEntity.BirthDate) < 0)
                {
                    //rsushilaggar MITS 18991 Date 10/05/2010
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        String.Format(Globalization.GetString("Validation.MustBeGreaterThan", base.ClientId, sLangCode), Globalization.GetString("Field.FileClosingDate", base.ClientId, sLangCode), sBirthDateText),
                        BusinessAdaptorErrorType.Error);

                    bError = true;
                }
                if (PiEmployee.FileClosingdate.CompareTo(sEventDateFromDB) < 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        String.Format(Globalization.GetString("Validation.MustBeGreaterThanEventDate", base.ClientId, sLangCode), Globalization.GetString("Field.FileClosingDate", base.ClientId, sLangCode), sEventDate),
                        BusinessAdaptorErrorType.Error);

                    bError = true;
                }
            }
            if (!objData.Context.InternalSettings.SysSettings.UseMulBodyInjIllMapping)
            {
                switch (objData.Context.InternalSettings.CacheFunctions.GetShortCode(PiEmployee.DisabilityCode))
                {
                    case "ILL":
                        if (PiEmployee.IllnessCode == 0)
                        {
                            Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                                String.Format(Globalization.GetString("Validation.IllnessCodeIsRequired", base.ClientId, sLangCode), Globalization.GetString("Field.IllnessCode", base.ClientId, sLangCode)),
                                BusinessAdaptorErrorType.Error);

                            bError = true;
                        }
                        break;
                    case "INJ":
                        if (PiEmployee.InjuryCodes.Count == 0)
                        {
                            Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                                String.Format(Globalization.GetString("Validation.InjuryTypeCodeIsRequired", base.ClientId, sLangCode), Globalization.GetString("Field.InjuryCodes", base.ClientId, sLangCode)),
                                BusinessAdaptorErrorType.Error);

                            bError = true;
                        }
                        break;
                }
            }
                if (string.Compare(this.PiEmployee.ParentTableName, "CLAIM", true) == 0)
                {
                    objClaim = (Claim)this.PiEmployee.Context.Factory.GetDataModelObject("Claim", false);
                    objClaim.MoveTo(PiEmployee.ParentRowId);
                    if ((objClaim.LineOfBusCode == 243 || objClaim.LineOfBusCode == 844) && PiEmployee.PiEid == objClaim.PrimaryPiEmployee.PiEid)
                    {
                        Errors.Add(Globalization.GetString("ValidationError", base.ClientId), string.Format(Globalization.GetString("Validation.Duplicate", base.ClientId, sLangCode), PiEmployee.EmployeeNumber), BusinessAdaptorErrorType.Error);
                        bError = true;
                    }

                }
                if (PiEmployee.PiRowId <= 0)
                {
                    if (PiEmployee.PiEid <= 0)
                    {
                        sSQL = string.Format("SELECT COUNT(*) FROM EMPLOYEE WHERE EMPLOYEE_NUMBER= '{0}' ", PiEmployee.EmployeeNumber);
                        int count = PiEmployee.Context.DbConnLookup.ExecuteInt(sSQL);

                        if (count > 0)
                        {
                            Errors.Add(Globalization.GetString("ValidationError", base.ClientId), string.Format(Globalization.GetString("Validation.Duplicate", base.ClientId, sLangCode), PiEmployee.EmployeeNumber), BusinessAdaptorErrorType.Error);
                            bError = true;
                        }
                    }
                    else
                    {
                        sSQL = string.Format("SELECT COUNT(*) FROM PERSON_INVOLVED PI LEFT JOIN EMPLOYEE EMP ON PI.EMPLOYEE_NUMBER = EMP.EMPLOYEE_NUMBER WHERE PARENT_ROW_ID= {0} AND PARENT_TABLE_NAME='{1}' AND PI.PI_EID ={2}", PiEmployee.ParentRowId, PiEmployee.ParentTableName, PiEmployee.PiEid);

                        int count = PiEmployee.Context.DbConnLookup.ExecuteInt(sSQL);
                        
                        if (count > 0)
                        {
                            Errors.Add(Globalization.GetString("ValidationError", base.ClientId), string.Format(Globalization.GetString("Validation.Duplicate", base.ClientId, sLangCode), PiEmployee.EmployeeNumber), BusinessAdaptorErrorType.Error);
                            bError = true;
                        }
                    }
                }

            Cancel = bError;
        }

        public override void BeforeDelete(ref bool Cancel)
        {
                string sSql = "SELECT EVENT_ID FROM CLAIM WHERE CLAIM_ID IN (SELECT CLAIM_ID FROM CLAIMANT WHERE CLAIMANT_EID = " + PiEmployee.PiEntity.EntityId + " AND PRIMARY_CLMNT_FLAG = -1)";

                using DbReader objReader = DbFactory.GetDbReader(PiEmployee.Context.DbConn.ConnectionString, sSql);
                while (objReader.Read())
                {
                    if (PiEmployee.EventId == Conversion.ConvertObjToInt64(objReader.GetValue("EVENT_ID"), base.ClientId))
                    {
                        string sFullName = "";
                        if (PiEmployee.PiEntity.FirstName != "")
                        {
                            sFullName = PiEmployee.PiEntity.LastName + "," + PiEmployee.PiEntity.FirstName;
                        }
                        else
                        {
                            sFullName = PiEmployee.PiEntity.LastName;
                        }

                        Cancel = true;
                        Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                            "Employee " + sFullName + " can't be deleted as it is Primary Employee for this claim.",
                            BusinessAdaptorErrorType.Error);
                        return;
                    }
                }

            objReader.Close();
        }

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public override void OnUpdateObject()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            base.OnUpdateObject();
            string objCaller;
            PiEmployee objPiEmployeeDB;
            #region "Updating Entity Category Object"
            base.UpdateEntityCategory(this.PiEmployee.PiEntity);
            #endregion

            objCaller = base.GetSysExDataNodeText("caller");
            if (!string.IsNullOrEmpty(objCaller) && objCaller == "MobileAdjuster")
            {
                string sSQL = " SELECT EVENT_ID FROM CLAIM WHERE CLAIM_NUMBER = '" + base.GetSysExDataNodeText("ClaimNumber") + "'";
                using DbReader objReader = DbFactory.ExecuteReader(sConnectionString, sSQL);

                if (objReader.Read())
                {
                    PiEmployee.EventId = Conversion.ConvertObjToInt(objReader.GetValue("EVENT_ID"), base.ClientId);
                    this.m_iEventId = PiEmployee.EventId;
                    if (!string.IsNullOrEmpty(base.GetSysExDataNodeText("EventId")))
                    {
                        base.ResetSysExData("EventId", objReader.GetValue("EVENT_ID").ToString());
                    }
                }
            }

            if (PiEmployee.PiRowId > 0)
            {
                objPiEmployeeDB = (PiEmployee)PiEmployee.Context.Factory.GetDataModelObject("PiEmployee", false);
                objPiEmployeeDB.MoveTo(PiEmployee.PiRowId);
                if (PiEmployee.DisabilityCode != objPiEmployeeDB.DisabilityCode)//removing the mappping on disablity type code change
                {
                    foreach (BodyInjuryIllness obj in PiEmployee.BodyInjuryIllnessList)
                        PiEmployee.BodyInjuryIllnessList.Remove(obj.RowId);
                }
            }

            if (base.RequestData.SysCmd == Convert.ToInt32(EnumSystemCmd.Save))
            {
                PiEmployee.PiEntity.FormName = "PiEmployeeForm";

                #region "Updating Address Info Object"

                string sAddr1 = PiEmployee.PiEntity.Addr1;
                string sAddr2 = PiEmployee.PiEntity.Addr2;
                string sAddr3 = PiEmployee.PiEntity.Addr3;// JIRA 6420 pkandhari
                string sAddr4 = PiEmployee.PiEntity.Addr4;// JIRA 6420 pkandhari
                string sCity = PiEmployee.PiEntity.City;
                int iCountryCode = PiEmployee.PiEntity.CountryCode;
                int iStateId = PiEmployee.PiEntity.StateId;
                string sEmailAddress = PiEmployee.PiEntity.EmailAddress;
                string sFaxNumber = PiEmployee.PiEntity.FaxNumber;
                string sCounty = PiEmployee.PiEntity.County;
                string sZipCode = PiEmployee.PiEntity.ZipCode;
                string sSearchString;
                if (
                        sAddr1 != string.Empty || sAddr2 != string.Empty || sAddr3 != string.Empty || sAddr4 != string.Empty ||
                        sCity != string.Empty || iCountryCode != 0 || iStateId != 0 || sEmailAddress != string.Empty ||
                        sFaxNumber != string.Empty || sCounty != string.Empty || sZipCode != string.Empty
                    )
                {
                    if (PiEmployee.PiEntity.EntityXAddressesList.Count == 0)
                    {


                        EntityXAddresses objEntityXAddressesInfo = PiEmployee.PiEntity.EntityXAddressesList.AddNew();
                        //RMA-8753 nshah28(Added by ashish) START
                        objEntityXAddressesInfo.Address.Addr1 = sAddr1;
                        objEntityXAddressesInfo.Address.Addr2 = sAddr2;
                        objEntityXAddressesInfo.Address.Addr3 = sAddr3;// JIRA 6420 pkandhari
                        objEntityXAddressesInfo.Address.Addr4 = sAddr4;// JIRA 6420 pkandhari
                        objEntityXAddressesInfo.Address.City = sCity;
                        objEntityXAddressesInfo.Address.Country = iCountryCode;
                        objEntityXAddressesInfo.Address.State = iStateId;
                        objEntityXAddressesInfo.Email = sEmailAddress;
                        objEntityXAddressesInfo.Fax = sFaxNumber;
                        objEntityXAddressesInfo.Address.County = sCounty;
                        objEntityXAddressesInfo.Address.ZipCode = sZipCode;
                        objEntityXAddressesInfo.EntityId = PiEmployee.PiEntity.EntityId;
                        objEntityXAddressesInfo.PrimaryAddress = -1;
                        AddressForm objAddressForm = new AddressForm(m_fda);
                        sSearchString = objAddressForm.SearchStringForAddress(objEntityXAddressesInfo.Address, objData.Context.LocalCache);
                        objEntityXAddressesInfo.Address.SearchString = sSearchString;
                        objEntityXAddressesInfo.AddressId = CommonFunctions.CheckAddressDuplication(sSearchString, PiEmployee.Context.RMDatabase.ConnectionString);
                        objEntityXAddressesInfo.Address.AddressId = objEntityXAddressesInfo.AddressId;
                    }
                    else
                    {
                        foreach (EntityXAddresses objEntityXAddressesInfo in PiEmployee.PiEntity.EntityXAddressesList)
                        {
                            if (objEntityXAddressesInfo.PrimaryAddress == -1)
                            {
                                //RMA-8753 nshah28(Added by ashish) START
                                objEntityXAddressesInfo.Address.Addr1 = PiEmployee.PiEntity.Addr1;
                                objEntityXAddressesInfo.Address.Addr2 = PiEmployee.PiEntity.Addr2;
                                objEntityXAddressesInfo.Address.Addr3 = PiEmployee.PiEntity.Addr3;// JIRA 6420 pkandhari
                                objEntityXAddressesInfo.Address.Addr4 = PiEmployee.PiEntity.Addr4;// JIRA 6420 pkandhari
                                objEntityXAddressesInfo.Address.City = PiEmployee.PiEntity.City;
                                objEntityXAddressesInfo.Address.Country = PiEmployee.PiEntity.CountryCode;
                                objEntityXAddressesInfo.Address.State = PiEmployee.PiEntity.StateId;
                                objEntityXAddressesInfo.Email = PiEmployee.PiEntity.EmailAddress;
                                objEntityXAddressesInfo.Fax = PiEmployee.PiEntity.FaxNumber;
                                objEntityXAddressesInfo.Address.County = PiEmployee.PiEntity.County;
                                objEntityXAddressesInfo.Address.ZipCode = PiEmployee.PiEntity.ZipCode;
                                AddressForm objAddressForm = new AddressForm(m_fda);
                                sSearchString = objAddressForm.SearchStringForAddress(objEntityXAddressesInfo.Address, objData.Context.LocalCache);
                                objEntityXAddressesInfo.Address.SearchString = sSearchString;
                                objEntityXAddressesInfo.AddressId = CommonFunctions.CheckAddressDuplication(sSearchString, PiEmployee.Context.RMDatabase.ConnectionString);
                                objEntityXAddressesInfo.Address.AddressId = objEntityXAddressesInfo.AddressId;
                                //RMA-8753 nshah28(Added by ashish) END
                                break;
                            }

                        }
                    }
                }
                else
                {
                    if (PiEmployee.PiEntity.EntityXAddressesList.Count > 0)
                    {
                        foreach (EntityXAddresses objEntityXAddressesInfo in PiEmployee.PiEntity.EntityXAddressesList)
                        {
                            if (objEntityXAddressesInfo.PrimaryAddress == -1)
                            {
                                PiEmployee.PiEntity.EntityXAddressesList.Remove(objEntityXAddressesInfo.RowId); //RMA-8753 nshah28(Added by ashish)
                                break;
                            }

                        }
                    }

                }
                #endregion

                #region Added for updating Phone Numbers

                string sOfficePhone = PiEmployee.PiEntity.Phone1.Trim();
                string sHomePhone = PiEmployee.PiEntity.Phone2.Trim();
                int iHomeCode = ObjCache.GetCodeId("h", "PHONES_CODES");
                int iOfficeCode = ObjCache.GetCodeId("o", "PHONES_CODES");
                bool bOfficePhoneEntered = false;
                AddressXPhoneInfo objAddressesInfo;
                bool bOfficeCodeExists = false;
                bool bHomePhoneEntered = false;
                bool bHomeCodeExists = false;

                if (sOfficePhone != string.Empty)
                    bOfficePhoneEntered = true;
                if (sHomePhone != string.Empty)
                    bHomePhoneEntered = true;

                if (PiEmployee.PiEntity.AddressXPhoneInfoList.Count == 0)
                {
                    if (bOfficePhoneEntered)
                    {
                        objAddressesInfo = PiEmployee.PiEntity.AddressXPhoneInfoList.AddNew();
                        objAddressesInfo.PhoneCode = iOfficeCode;
                        objAddressesInfo.PhoneNo = sOfficePhone;
                    }
                    if (bHomePhoneEntered)
                    {
                        objAddressesInfo = PiEmployee.PiEntity.AddressXPhoneInfoList.AddNew();
                        objAddressesInfo.PhoneCode = iHomeCode;
                        objAddressesInfo.PhoneNo = sHomePhone;
                    }
                }
                else
                {
                    foreach (AddressXPhoneInfo objXAddressesInfo in PiEmployee.PiEntity.AddressXPhoneInfoList)
                    {
                        if (objXAddressesInfo.PhoneCode == iOfficeCode)
                        {
                            if (bOfficePhoneEntered)
                            {
                                objXAddressesInfo.PhoneNo = sOfficePhone;
                                bOfficeCodeExists = true;
                            }
                            else
                            {
                                PiEmployee.PiEntity.AddressXPhoneInfoList.Remove(objXAddressesInfo.PhoneId);
                            }
#pragma warning disable S3626 // Jump statements should not be redundant
                            continue;
#pragma warning restore S3626 // Jump statements should not be redundant
                        }
                        else if (objXAddressesInfo.PhoneCode == iHomeCode)
                        {
                            if (bHomePhoneEntered)
                            {
                                objXAddressesInfo.PhoneNo = sHomePhone;
                                bHomeCodeExists = true;
                            }
                            else
                            {
                                PiEmployee.PiEntity.AddressXPhoneInfoList.Remove(objXAddressesInfo.PhoneId);
                            }
                        }
                    }
                    if (bOfficePhoneEntered && !bOfficeCodeExists)
                    {
                        objAddressesInfo = PiEmployee.PiEntity.AddressXPhoneInfoList.AddNew();
                        objAddressesInfo.PhoneCode = iOfficeCode;
                        objAddressesInfo.PhoneNo = sOfficePhone;
                    }
                    if (bHomePhoneEntered && !bHomeCodeExists)
                    {
                        objAddressesInfo = PiEmployee.PiEntity.AddressXPhoneInfoList.AddNew();
                        objAddressesInfo.PhoneCode = iHomeCode;
                        objAddressesInfo.PhoneNo = sHomePhone;
                    }
                }

                #endregion

            }
            if (!this.PiEmployee.PiEntity.GSTRegistered)
            {
                this.PiEmployee.PiEntity.GSTStatus = 0;

            }
        }

        /// <summary>
        /// This method returns securityID
        /// </summary>
        /// <param name="sysFormPForm">parent form name</param>
        /// <returns>
        /// security Id
        /// </returns>
        protected string SetSecurityIDForWorkloss()
        {
            int sysID = 0;
            string formName = base.GetSysExDataNodeText("SysFormPForm");
            switch (formName.ToUpper())
            {
                case "EVENT":
                case "EVENTS":
                    sysID = FormBase.RMO_EV_PERSONINVOLVED_WorkLoss;
                    break;
                case "CLAIMGC":
                    sysID = FormBase.RMO_GC_PERSONINVOLVED_WorkLoss;
                    break;
                case "CLAIMDI":
                    sysID = FormBase.RMO_DI_PERSONINVOLVED_WorkLoss;
                    break;
                case "CLAIMPC":
                    sysID = FormBase.RMO_PC_PERSONINVOLVED_WorkLoss;
                    break;
                case "CLAIMWC":
                    sysID = FormBase.RMO_WC_PERSONINVOLVED_WorkLoss;
                    break;
                case "CLAIMVA":
                    sysID = FormBase.RMO_VA_PERSONINVOLVED_WorkLoss;
                    break;
                case "CLAIMHC":
                    sysID = FormBase.RMO_HC_PERSONINVOLVED_WorkLoss;
                    break;
                case "CLAIMLC":
                    sysID = FormBase.RMO_LC_PERSONINVOLVED_WorkLoss;
                    break;
                case "CLAIMXPOLICY":
                    sysID = FormBase.RMO_POLICY_PERSONINVOLVED_WorkLoss;
                    break;
                case "LITIGATIONS":
                    string claimLob = base.GetClaimLobShortCode(this.PiEmployee.ParentRowId);
                    switch (claimLob.ToUpper())
                    {
                        case "GC":
                            sysID = FormBase.RMO_GC_LIT_PI_WORKLOSS;
                            break;
                        case "WC":
                            sysID = FormBase.RMO_WC_LIT_PI_WORKLOSS;
                            break;
                        case "DI":
                            sysID = FormBase.RMO_DI_LIT_PI_WORKLOSS;
                            break;
                        case "PC":
                            sysID = FormBase.RMO_PC_LIT_PI_WORKLOSS;
                            break;
                        case "VA":
                            sysID = FormBase.RMO_VA_LIT_PI_WORKLOSS;
                            break;
                        case "HC":
                            sysID = FormBase.RMO_HC_LIT_PI_WORKLOSS;
                            break;
                        case "LC":
                            sysID = FormBase.RMO_LC_LIT_PI_WORKLOSS;
                            break;
                    }

                    break;
            }

            return sysID.ToString();
        }

        /// <summary>
        /// This method returns securityID
        /// </summary>
        /// <param name="sysFormPForm">parent form name</param>
        /// <returns>
        /// security Id
        /// </returns>
        protected string SetSecurityIDForRestrictions()
        {
            int sysID = 0;
            string formName = base.GetSysExDataNodeText("SysFormPForm");
            switch (formName.ToUpper())
            {
                case "EVENT":
                case "EVENTS":
                    sysID = FormBase.RMA_EV_PI_RESTRICTIONS;
                    break;
                case "CLAIMGC":
                    sysID = FormBase.RMO_GC_PERSONINVOLVED_Restrictions;
                    break;
                case "CLAIMDI":
                    sysID = FormBase.RMO_DI_PERSONINVOLVED_Restrictions;
                    break;
                case "CLAIMPC":
                    sysID = FormBase.RMO_PC_PERSONINVOLVED_Restrictions;
                    break;
                case "CLAIMWC":
                    sysID = FormBase.RMO_WC_PERSONINVOLVED_Restrictions;
                    break;
                case "CLAIMVA":
                    sysID = FormBase.RMO_VA_PERSONINVOLVED_Restrictions;
                    break;
                case "CLAIMHC":
                    sysID = FormBase.RMO_HC_PERSONINVOLVED_Restrictions;
                    break;
                case "CLAIMLC":
                    sysID = FormBase.RMO_LC_PERSONINVOLVED_Restrictions;
                    break;
                case "CLAIMXPOLICY":
                    sysID = FormBase.RMO_POLICY_PERSONINVOLVED_Restrictions;
                    break;
                case "LITIGATIONS":
                    string claimLob = base.GetClaimLobShortCode(this.PiEmployee.ParentRowId);
                    switch (claimLob.ToUpper())
                    {
                        case "GC":
                            sysID = FormBase.RMO_GC_LIT_PI_RESTRICTION;
                            break;
                        case "WC":
                            sysID = FormBase.RMO_WC_LIT_PI_RESTRICTION;
                            break;
                        case "DI":
                            sysID = FormBase.RMO_DI_LIT_PI_RESTRICTION;
                            break;
                        case "PC":
                            sysID = FormBase.RMO_PC_LIT_PI_RESTRICTION;
                            break;
                        case "VA":
                            sysID = FormBase.RMO_VA_LIT_PI_RESTRICTION;
                            break;
                        case "HC":
                            sysID = FormBase.RMO_HC_LIT_PI_RESTRICTION;
                            break;
                        case "LC":
                            sysID = FormBase.RMO_LC_LIT_PI_RESTRICTION;
                            break;
                    }

                    break;
            }

            return sysID.ToString();
        }

        private void SetSecurityID()
        {
            m_SecurityId = this.RequestData.SysSid;
        }

        private void CheckAutoGenerateEmpNo()
        {
            if (objData.Context.InternalSettings.SysSettings.AutoNumWCEmp)
            {
                this.RequestData.SysNotReqNew = !string.IsNullOrEmpty(this.RequestData.SysNotReqNew) && !RequestData.SysNotReqNew.Contains("employeenumber", StringComparison.CurrentCulture)
                    ? this.RequestData.SysNotReqNew + "|employeenumber"
                    : "employeenumber";
            }
        }

        private void DisplayUnitNo()
        {
            string sStaUnitNo;
            string sRiskLoc;
            string sSubLoc;

            StringBuilder sbSql = new StringBuilder();
            sbSql.Append("SELECT POINT_UNIT_DATA.STAT_UNIT_NUMBER, POINT_UNIT_DATA.UNIT_RISK_LOC, POINT_UNIT_DATA.UNIT_RISK_SUB_LOC from POLICY_X_UNIT,POINT_UNIT_DATA,PERSON_INVOLVED ");
            sbSql.Append(" WHERE POLICY_X_UNIT.POLICY_UNIT_ROW_ID=PERSON_INVOLVED.POLICY_UNIT_ROW_ID AND POLICY_X_UNIT.UNIT_ID=POINT_UNIT_DATA.UNIT_ID ");
            sbSql.Append(" AND POINT_UNIT_DATA.UNIT_TYPE=POLICY_X_UNIT.UNIT_TYPE AND PERSON_INVOLVED.PI_ROW_ID=" + PiEmployee.PiRowId);

            using DbReader objReader = DbFactory.GetDbReader(base.m_fda.ConnectionString, sbSql.ToString());
            if (objReader != null && objReader.Read())
            {
                sStaUnitNo = objReader.GetValue("STAT_UNIT_NUMBER").ToString();
                sRiskLoc = objReader.GetValue("UNIT_RISK_LOC").ToString();
                if (sRiskLoc == string.Empty)
                    sRiskLoc = "-";

                sSubLoc = objReader.GetValue("UNIT_RISK_SUB_LOC").ToString();
                if (sSubLoc == string.Empty)
                    sSubLoc = "-";

                base.ResetSysExData("UnitNo", sStaUnitNo + "/" + sRiskLoc + "/" + sSubLoc);
            }

        }
    }
}