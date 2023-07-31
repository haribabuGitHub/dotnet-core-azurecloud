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
#pragma warning disable S1450 // Private fields only used as local variables in methods should become local variables
        private string m_sParentTableName = string.Empty;
#pragma warning restore S1450 // Private fields only used as local variables in methods should become local variables
#pragma warning disable S2933 // Fields that are only assigned in the constructor should be "readonly"
        int iUseCaseMgmt = 0;
#pragma warning restore S2933 // Fields that are only assigned in the constructor should be "readonly"
#pragma warning disable S2933 // Fields that are only assigned in the constructor should be "readonly"
        private string sConnectionString = null; // Mob apps
#pragma warning restore S2933 // Fields that are only assigned in the constructor should be "readonly"
#pragma warning disable S2933 // Fields that are only assigned in the constructor should be "readonly"
        private string sLangCode;
#pragma warning restore S2933 // Fields that are only assigned in the constructor should be "readonly"

        //Start gsingh272 RMA-59608
        //start BSI Custom performance svinchurkar RMA-53827       
        Claim objClaim = null;
#pragma warning disable S1450 // Private fields only used as local variables in methods should become local variables
        Event objParentEvent = null;
#pragma warning restore S1450 // Private fields only used as local variables in methods should become local variables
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
        private LocalCache objCache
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
        {//MGaba2:MITS 9052            
            string eltDupe = string.Empty;
            string sSQL = "";

            //User already saw dup popup and is choosing to proceed.
            if (base.GetSysExDataNodeText("DupSSN") != null && base.GetSysExDataNodeText("DupSSN").Trim() == "AfterIgnore")
                return false;
            DbConnection objDbConnection = null;

            if (PiEmployee.PiEntity.EntityId.ToString() != "0")
            {
                sSQL = "SELECT TAX_ID FROM ENTITY WHERE ENTITY_ID = " + PiEmployee.PiEntity.EntityId.ToString();
                objDbConnection = DbFactory.GetDbConnection(PiEmployee.Context.DbConn.ConnectionString);
                if (objDbConnection != null)
                    objDbConnection.Open();
#pragma warning disable S2259 // Null pointers should not be dereferenced
                string sTaxId = Conversion.ConvertObjToStr(objDbConnection.ExecuteScalar(sSQL));
#pragma warning restore S2259 // Null pointers should not be dereferenced
                if (sTaxId == PiEmployee.PiEntity.TaxId)
                    return false;
                objDbConnection.Close();
            }
            if (PiEmployee.PiEntity.TaxId.Trim() != "")
            {
                sSQL = "SELECT TAX_ID FROM ENTITY WHERE TAX_ID = " + Utilities.FormatSqlFieldValue(PiEmployee.PiEntity.TaxId.Trim()) + " AND ENTITY_ID <> " + PiEmployee.PiEntity.EntityId.ToString() + " AND DELETED_FLAG = 0 ";
                objDbConnection = DbFactory.GetDbConnection(PiEmployee.Context.DbConn.ConnectionString);
                if (objDbConnection != null)
                    objDbConnection.Open();
#pragma warning disable S2259 // Null pointers should not be dereferenced
                Object objDuplicate = objDbConnection.ExecuteScalar(sSQL);
#pragma warning restore S2259 // Null pointers should not be dereferenced
                objDbConnection.Close();
                if (objDuplicate != null)
                {
                    base.ResetSysExData("DupSSN", "");
#pragma warning disable S1854 // Unnecessary assignment of a value
                    eltDupe = base.GetSysExDataNodeText("DupSSN");
                    // Unnecessary assignment of a value
                    eltDupe = "BeforeIgnore";
#pragma warning restore S1854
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
            string sFilter = string.Empty;
            base.InitNew();

            //rsushilaggar JITA 11736  

#pragma warning disable S125 // Sections of code should not be commented out
            //this.m_iEventId = base.GetSysExDataNodeInt("/SysExData/" + FILTER_KEY_NAME,false);           
            this.m_iParentRowId = base.GetSysExDataNodeInt("ParentRowId");
#pragma warning restore S125 // Sections of code should not be commented out
            this.m_sParentTableName = base.GetSysExDataNodeText("SysFormPForm");

            this.PiEmployee.ParentRowId = this.m_iParentRowId;

            switch (this.m_sParentTableName.ToUpper())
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
                objParentEvent = (Event)this.PiEmployee.Context.Factory.GetDataModelObject("Event", false);
                objParentEvent.MoveTo(PiEmployee.ParentRowId);
                objEvent = objParentEvent;
            }
            else
            {
                objEvent = (Event)this.PiEmployee.Context.Factory.GetDataModelObject("Event", false);
                objEvent.MoveTo(this.PiEmployee.EventId);
            }
            //end BSI Custom performance svinchurkar RMA-53827 
            //End gsingh272 RMA-59608

            if (iPiEid > 0) //Neha
            {
                //this is  to check if front end is employee or injury.
                string sSQL = "SELECT EMPLOYEE_EID FROM EMPLOYEE where EMPLOYEE_EID =" + iPiEid;
                int iEmplEID = 0;
                iEmplEID = this.PiEmployee.Context.DbConnLookup.ExecuteInt(sSQL);

                if (iEmplEID > 0)
                {
                    Employee objEmployee =
                        (Employee)this.PiEmployee.Context.Factory.GetDataModelObject("Employee", false);

                    objEmployee.MoveTo(iEmplEID);
                    objEmployee.CopyToPiEmployee(this.PiEmployee);
#pragma warning disable S1854 // Unnecessary assignment of a value
                    objEmployee = null;
#pragma warning restore S1854 // Unnecessary assignment of a value
                }
            }//Neh end

            //rsushilaggar JIRA 7767
            if (PiEmployee.Context.InternalSettings.SysSettings.UseEntityRole && PiEmployee.PiEntity.EntityId <= 0 && PiEmployee.PiEntity.NameType <= 0)
            {
                PiEmployee.PiEntity.NameType = objCache.GetCodeId("IND", "ENTITY_NAME_TYPE");
            }
            //aaggarwal29 - RMA-22560 - start
            string sPiRowId = RequestData.SysFormId.ToString();
            string sParentTableNm = "";
            int iParentRowId = 0;
            if (!string.IsNullOrEmpty(sPiRowId))
            {
                string sSqlNew = "SELECT PARENT_ROW_ID,PARENT_TABLE_NAME FROM PERSON_INVOLVED WHERE PI_ROW_ID = " + sPiRowId;
                using (DbReader objReader = DbFactory.GetDbReader(sConnectionString, sSqlNew))
                {
                    if (objReader.Read())
                    {
#pragma warning disable S1854 // Unused assignments should be removed
                        sParentTableNm = Conversion.ConvertObjToStr(objReader.GetValue("PARENT_TABLE_NAME"));
#pragma warning restore S1854 // Unused assignments should be removed
                        iParentRowId = Conversion.ConvertObjToInt(objReader.GetValue("PARENT_ROW_ID"), base.ClientId);
                    }
                }
                SetSecurityID(iParentRowId);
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
                string sSQL = string.Empty;
                if (this.PiEmployee.Context.InternalSettings.SysSettings.UseEntityRole)
                    sSQL = string.Format("SELECT PI_ROW_ID FROM PERSON_INVOLVED WHERE PARENT_ROW_ID= {0} AND PI_EID= {1} AND ROLE_TABLE_ID= {2} AND  PARENT_TABLE_NAME = '{3}' ", this.m_iParentRowId, iPiEid, iRoleTableId, this.PiEmployee.ParentTableName);
                else
                    sSQL = string.Format("SELECT PI_ROW_ID FROM PERSON_INVOLVED WHERE PARENT_ROW_ID= {0} AND PI_EID= {1} AND  PARENT_TABLE_NAME = '{2}' ", this.m_iParentRowId, iPiEid, this.PiEmployee.ParentTableName);
                int iPiRowId = 0;
                iPiRowId = this.PiEmployee.Context.DbConnLookup.ExecuteInt(sSQL);
                if (iPiRowId > 0)
                {
                    // PI Record already exists	
                    Cancel = true;
                    // pgupta215: RMA-18997
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), string.Format(Globalization.GetString("Validation.EmployeeAlreadyExistsAsPI", base.ClientId, sLangCode), this.PiEmployee.ParentTableName.ToLower()), BusinessAdaptorErrorType.Error);
                    return;
                }

            }
            // Anjaneya : MITS 9941 ends
            //MITS 9052:Start          
            if (IsDuplicateSSN())   //MGaba2:MITS 9052
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId), string.Empty, BusinessAdaptorErrorType.IgnoreErrorMessage);
                Cancel = true;
#pragma warning disable S3626 // Jump statements should not be redundant
                return;
#pragma warning restore S3626 // Jump statements should not be redundant
            }
            //MITS 9052:End            
        }

        public override void AfterSave()
        {

            base.ResetSysExData("DupSSN", "");
        }

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public override void OnUpdateForm()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            base.OnUpdateForm();
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            int workloss_securityid = Convert.ToInt32(this.SetSecurityIDForWorkloss());
            if (!PiEmployee.Context.RMUser.IsAllowedEx(workloss_securityid))
            {
                base.AddKillNode("btnWorkloss");
            }
            int restrictions_securityid = Convert.ToInt32(this.SetSecurityIDForRestrictions());
            if (!PiEmployee.Context.RMUser.IsAllowedEx(restrictions_securityid))
            {
                base.AddKillNode("btnRestr");
            }
            base.AddKillNode("btnInjury");
            SetSecurityID(this.PiEmployee.ParentRowId);
            string objWeeksPerMonth = string.Empty;
            if (this.PiEmployee.Context.InternalSettings.SysSettings.UseEntityRole)
            {
                base.RenderEntityCategoryList(this.PiEmployee.PiEntity);
            }
            else
                base.AddKillNode("entitycategory");

            //hgupta30 RMA-57749 retrofitted code from nghodke RMA-42320 for OMIG
            if (!PiEmployee.Context.RMUser.IsAllowedEx(16500))
            {
                base.ResetSysExData("btnlaunch", false);
            }
            else
            {
                base.ResetSysExData("btnlaunch", true);
            }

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
            else
            {
                if (objEventNumberNode.Length > 0)
                    sSubTitleText = string.Format(" [{0}]", objEventNumberNode);
#pragma warning disable IDE0059 // Unnecessary assignment of a value
#pragma warning disable S1854 // Unused assignments should be removed
                objEventNumberNode = null;
#pragma warning restore S1854 // Unused assignments should be removed
#pragma warning restore IDE0059 // Unnecessary assignment of a value
            }

            string objClaimNumberNode = base.GetSysExDataNodeText("ClaimNumber");
            if (string.IsNullOrEmpty(objClaimNumberNode))
            {
                base.CreateSysExData("ClaimNumber");
            }
            else
            {
                if (objClaimNumberNode.Length > 0)
                    sSubTitleText = string.Format(" [{0}]", objClaimNumberNode);
#pragma warning disable S1854 // Unnecessary assignment of a value
                objClaimNumberNode = null;
#pragma warning restore S1854 // Unnecessary assignment of a value
            }

            base.ResetSysExData("SubTitle", sSubTitleText);

            if (this.PiEmployee != null && Convert.ToString(this.PiEmployee.PiEid) != "" && this.PiEmployee.PiEid > 0)
            {
                this.CurrentAction = EnumFormActionType.ApplyLookupData;
            }
            //Mits 14165:Asif End
            // Defect no. 1468 week days should get checked automatically, according to the utilities settings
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

            // Set WorkFlags Node
            string sWorkFlags = string.Empty;

            sWorkFlags = PiEmployee.WorkSunFlag + ","
                            + PiEmployee.WorkMonFlag + ","
                            + PiEmployee.WorkTueFlag + ","
                            + PiEmployee.WorkWedFlag + ","
                            + PiEmployee.WorkThuFlag + ","
                            + PiEmployee.WorkFriFlag + ","
                            + PiEmployee.WorkSatFlag;

            base.ResetSysExData("WorkFlags", sWorkFlags);

            CheckAutoGenerateEmpNo();

            if (string.IsNullOrEmpty(base.GetSysExDataNodeText("DupSSN"))) //MGaba2:MITS 9052      
                base.ResetSysExData("DupSSN", "");
            string sEventDateFromDB = string.Empty;
            if (!object.ReferenceEquals(objEvent, null))
            {
                sEventDateFromDB = objEvent.DateOfEvent;
                if (!String.IsNullOrEmpty(sEventDateFromDB) && string.IsNullOrEmpty(base.GetSysExDataNodeText("DateOfEvent")))
                {
                    string sUIEventDate = string.Empty;
                    sUIEventDate = Conversion.ToDate(sEventDateFromDB).ToString("MM/dd/yyyy");
                    base.CreateSysExData("DateOfEvent", sUIEventDate);
                }
                switch (PiEmployee.ParentTableName.ToUpper())  //ijain4 : JIRA 17480 : 20/11/2015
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
            //Added for Mits 19315:The person involved age is being calculated off the current date, and not the date of event.  
            if (PiEmployee.PiEntity.BirthDate != string.Empty)
                base.ResetSysExData("EmployeeAge", Utilities.CalculateAgeInYears(PiEmployee.PiEntity.BirthDate, sEventDateFromDB, base.ClientId, Configuration, ConnectionStrings));
            else
                base.ResetSysExData("EmployeeAge", "");

            if (!PiEmployee.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_VIEW_HOSPITAL_INFO))
                base.AddKillNode("hospitallist");
            if (!PiEmployee.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_VIEW_PHYSICIAN_INFO))
                base.AddKillNode("physicianslist");
            if (!PiEmployee.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_VIEW_DIAGNOSIS_INFO))
                base.AddKillNode("diagnosislist");
            if (!PiEmployee.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_VIEW_TREATMENT_INFO))
                base.AddKillNode("treatmentlist");
            //smishra25: MITS 24395, MITS 13748 implementation was missing
            //nadim for 13748 hide/unhide ssn field
            //pyadav25 - MITS 31338 - 04/24/2013 Add support for View SSN permission
            if (PiEmployee.PiEid > 0 && !PiEmployee.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_PI_EMP_VIEW_SSN))
                base.AddKillNode("taxid");

            if (RequestData.SysFormPForm != null && RequestData.SysFormPForm.ToLower() != "events" && (PiEmployee.PiEid > 0 && !PiEmployee.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_PI_EMP_UPDATE_SSN)))
            {
                // rsaini31 for 42182 (START) // Retrofit by aswaroop2 for JIRA RMA-57670 START
                base.AddReadOnlyNode("taxid");
                // rsaini31 for 42182 (END) //Retrofit by aswaroop2 for JIRA RMA-57670 END
            }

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
            //nadim for 13748 hide/unhide ssn field

            if (!PiEmployee.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_ENABLE_SALARY))
            {
                base.AddKillNode("paytypecode");
                base.AddKillNode("payamount");
                base.AddKillNode("hourlyrate");
                base.AddKillNode("weeklyhours");
                base.AddKillNode("weeklyrate");
                base.AddKillNode("monthlyrate");
                //nkaranam2 - MITS : 34643
                base.AddKillNode("dailyhours");
                base.AddKillNode("dailyrate");
                base.AddKillNode("collateralsources");
                base.AddKillNode("collateraloffset");
                //nkaranam2 - MITS : 34643
            }


            if (this.PiEmployee.PiRowId > 0 || this.PiEmployee.PiEid <= 0)
                base.AddKillNode("javascript_SetDirtyFlag");

            //MITS 20237 Add support for View SSN permission
            if (PiEmployee.PiEid > 0 && !PiEmployee.Context.RMUser.IsAllowedEx(RMPermissions.RMO_EMPLOYEE, RMPermissions.RMO_EMPLOYEE_VIEW_SSN))
            {
                base.AddKillNode("taxid");
            }

            //Check for People Maintenance permission

#pragma warning disable S125 // Sections of code should not be commented out
            //   PeoplePermissionChecks4PI("piemployee", m_SecurityId + RMO_UPDATE);
            //neha 
            if (iUseCaseMgmt == -1)
#pragma warning disable S108 // Nested blocks of code should not be left empty
            {
            }
#pragma warning restore S108 // Nested blocks of code should not be left empty
            else
            {
                base.AddKillNode("casemanagementlist");
            }
#pragma warning restore S125 // Sections of code should not be commented out
            //Raman Bhatia - LTD Phase 3 changes : Weeks Per Month should be passed via a node in SYSEX

#pragma warning disable S125 // Sections of code should not be commented out
            //string sSQL = "SELECT NO_WEEKS_PER_MONTH FROM SYS_PARMS_LOB WHERE LINE_OF_BUS_CODE = 844";
            //Start gsingh272 RMA-59608
            //start BSI Custom performance svinchurkar RMA-53827       
            //DbReader objReader = null;
            //using (objReader = objData.Context.DbConnLookup.ExecuteReader(sSQL))
            //{
            //    if (objReader != null)
            //    {
            //        if (objReader.Read())
            //        {
            //            objWeeksPerMonth = Conversion.ConvertObjToStr(objReader.GetValue(0));
            //        }

            //    }
            //}
            //objWeeksPerMonth = DbFactory.ExecuteAsType<string>(sConnectionString, string.Format(sSQL));           
            objWeeksPerMonth = PiEmployee.Context.InternalSettings.ColLobSettings[844].NoWeeksPerMonth.ToString();
#pragma warning restore S125 // Sections of code should not be commented out
            //end BSI Custom performance svinchurkar RMA-53827
            //End gsingh272 RMA-59608
            base.SysEx.weekspermonth = objWeeksPerMonth;
            string objDiaryMessageNode = base.GetSysExDataNodeText("DiaryMessage");
            if (objDiaryMessageNode == null)
            {
                base.CreateSysExData("DiaryMessage");
            }
#pragma warning restore S125
            //Shruti Choudhary updated code for mits 10384

#pragma warning disable S125 // Sections of code should not be commented out
            //if (this.SysFormStack.SelectSingleNode("//ScreenFlowStack/ScreenFlow[2]/SysFormName") != null)
            //{
            //    ((XmlElement)base.SysView.SelectSingleNode("//internal[@name='SysFormPForm']")).SetAttribute("value",
            //        this.SysFormStack.SelectSingleNode("//ScreenFlowStack/ScreenFlow[2]/SysFormName").InnerText);
            //}

            //objSysExDataXmlDoc = null;
#pragma warning restore S125
            //MITS 28903: Raman Bhatia
            //Injury info has been moved to new screen under piemployee.. hence removing tab
            base.AddKillNode("injuryinfo");
#pragma warning restore S125 // Sections of code should not be commented out

            if (PiEmployee.PolicyUnitRowId != 0)
            {
                DisplayUnitNo();

            }
            else
            {
                base.AddKillNode("Unitno");

            }
            //added by neha goel MITS# 36916: PMC gap 7 CLUE fields - RMA - 5499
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
            //end by neha goel MITS#36916 PMC CLUE gap 7- RMA - 5499
            //rsushilaggar JIRA 7767
            if (this.PiEmployee.Context.InternalSettings.SysSettings.UseEntityRole)
            {
                if (this.PiEmployee != null && this.PiEmployee.PiEntity != null && this.PiEmployee.PiEntity.NameType > 0)
                    this.ResetSysExData("EntityType", objCache.GetCodeDesc(this.PiEmployee.PiEntity.NameType));
                else
                    this.ResetSysExData("EntityType", objCache.GetCodeDesc(objCache.GetCodeId("IND", "ENTITY_NAME_TYPE")));
            }
            else
            {
                this.AddKillNode("entitytype");
            }

            if (base.RequestData.SysSid != 0)
                base.RequestData.SysSid = m_SecurityId;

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
            if (!this.objData.Context.InternalSettings.SysSettings.UseMedicalManagement)
            {
                base.AddKillNode("btnmedicalmanagement");
            }
            base.ModifyControlProperties("weeklyhours", "allowdecimal", "true");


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

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public override void OnValidate(ref bool Cancel)
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            bool bError = false;
            string sSQL;
            DbConnection objDbConnection = null;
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
            //Neha End

            try
            {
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
                        int count = 0;
                        count = PiEmployee.Context.DbConnLookup.ExecuteInt(sSQL);
                        if (count > 0)
                        {
                            Errors.Add(Globalization.GetString("ValidationError", base.ClientId), string.Format(Globalization.GetString("Validation.Duplicate", base.ClientId, sLangCode), PiEmployee.EmployeeNumber), BusinessAdaptorErrorType.Error);
                            bError = true;
                        }
                    }
                    else
                    {
                        sSQL = string.Format("SELECT COUNT(*) FROM PERSON_INVOLVED PI LEFT JOIN EMPLOYEE EMP ON PI.EMPLOYEE_NUMBER = EMP.EMPLOYEE_NUMBER WHERE PARENT_ROW_ID= {0} AND PARENT_TABLE_NAME='{1}' AND PI.PI_EID ={2}", PiEmployee.ParentRowId, PiEmployee.ParentTableName, PiEmployee.PiEid);
                        int count = 0;
                        count = PiEmployee.Context.DbConnLookup.ExecuteInt(sSQL);
                        if (count > 0)
                        {
                            Errors.Add(Globalization.GetString("ValidationError", base.ClientId), string.Format(Globalization.GetString("Validation.Duplicate", base.ClientId, sLangCode), PiEmployee.EmployeeNumber), BusinessAdaptorErrorType.Error);
                            bError = true;
                        }
                    }
                }
            }
#pragma warning disable S2737
            catch (Exception)
            {
                throw;
            }
#pragma warning restore S2737
            finally
            {
                if (objDbConnection != null)
                    objDbConnection.Dispose();
            }


            // Return true if there were validation errors
            Cancel = bError;
        }

        public override void BeforeDelete(ref bool Cancel)
        {
            try
            {
                // MGaba2:MITS 15632: Primary employee cannot be deleted:start
                string sSql = "SELECT EVENT_ID FROM CLAIM WHERE CLAIM_ID IN (SELECT CLAIM_ID FROM CLAIMANT WHERE CLAIMANT_EID = " + PiEmployee.PiEntity.EntityId + " AND PRIMARY_CLMNT_FLAG = -1)";
#pragma warning disable S3966 // Objects should not be disposed more than once
                using (DbReader objReader = DbFactory.GetDbReader(PiEmployee.Context.DbConn.ConnectionString, sSql))
                {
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
                            objReader.Close();
                            objReader.Dispose();
                            Cancel = true;
                            Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                                "Employee " + sFullName + " can't be deleted as it is Primary Employee for this claim.",
                                BusinessAdaptorErrorType.Error);
                            return;
                        }
                    }
                }
#pragma warning restore S3966 // Objects should not be disposed more than once
            }
#pragma warning disable S2737
            catch (Exception)
            {
                throw;
            }
#pragma warning restore S2737
            // MGaba2:MITS 15632:End

        }

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public override void OnUpdateObject()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            base.OnUpdateObject();
            string objCaller = string.Empty;
            PiEmployee objPiEmployeeDB = null;
            #region "Updating Entity Category Object"
            base.UpdateEntityCategory(this.PiEmployee.PiEntity);
            #endregion

            // Ishan Mobile Apps

            objCaller = base.GetSysExDataNodeText("caller");
            if (!string.IsNullOrEmpty(objCaller) && objCaller == "MobileAdjuster")
            {
                string sSQL = " SELECT EVENT_ID FROM CLAIM WHERE CLAIM_NUMBER = '" + base.GetSysExDataNodeText("ClaimNumber") + "'";
                using (DbReader objReader = DbFactory.ExecuteReader(sConnectionString, sSQL))
                {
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
            }
            // Ishan end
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
                PiEmployee.PiEntity.FormName = "PiEmployeeForm"; //Mits 22497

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
                //RMA-8753 nshah28(Added by ashish)
                string sSearchString = string.Empty;
                //RMA-8753 nshah28(Added by ashish) END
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
                int iHomeCode = objCache.GetCodeId("h", "PHONES_CODES");
                int iOfficeCode = objCache.GetCodeId("o", "PHONES_CODES");
                bool bOfficePhoneEntered = false;
                AddressXPhoneInfo objAddressesInfo = null;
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

#pragma warning disable S1172 // Unused method parameters should be removed
        private void SetSecurityID(int iParentRowId)
#pragma warning restore S1172 // Unused method parameters should be removed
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
            string sStaUnitNo = string.Empty;
            string sRiskLoc = string.Empty;
            string sSubLoc = string.Empty;

            StringBuilder sbSql = new StringBuilder();
            sbSql.Append("SELECT POINT_UNIT_DATA.STAT_UNIT_NUMBER, POINT_UNIT_DATA.UNIT_RISK_LOC, POINT_UNIT_DATA.UNIT_RISK_SUB_LOC from POLICY_X_UNIT,POINT_UNIT_DATA,PERSON_INVOLVED ");
            sbSql.Append(" WHERE POLICY_X_UNIT.POLICY_UNIT_ROW_ID=PERSON_INVOLVED.POLICY_UNIT_ROW_ID AND POLICY_X_UNIT.UNIT_ID=POINT_UNIT_DATA.UNIT_ID ");
            sbSql.Append(" AND POINT_UNIT_DATA.UNIT_TYPE=POLICY_X_UNIT.UNIT_TYPE AND PERSON_INVOLVED.PI_ROW_ID=" + PiEmployee.PiRowId);

            DbReader objReader = null;
            objReader = DbFactory.GetDbReader(base.m_fda.ConnectionString, sbSql.ToString());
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