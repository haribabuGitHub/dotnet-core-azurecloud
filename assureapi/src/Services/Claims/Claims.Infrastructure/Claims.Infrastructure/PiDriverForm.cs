using Claims.Cache;
using Claims.Common;
using Claims.DataModel;
using Claims.Db;
using System;
using System.Collections.Generic;
namespace Claims.Infrastructure
{

    public class PiDriverForm : DataEntryFormBase
    {
        /// <summary>
        /// The class name
        /// </summary>
        const string CLASS_NAME = "PiDriver";
        const string FILTER_KEY_NAME = "EventId";
        const string FILTER_KEY_NAME2 = "ParentRowId";
        const string FILTER_KEY_NAME3 = "ParentTableName";
        private int m_iEventId = 0;
#pragma warning disable S2933 // Fields that are only assigned in the constructor should be "readonly"
        private string sConnectionString = null;
#pragma warning restore S2933 // Fields that are only assigned in the constructor should be "readonly"
#pragma warning disable IDE0052 // Remove unread private members
#pragma warning disable S4487 // Unread "private" fields should be removed
        private bool bIsNew = false;
#pragma warning restore S4487 // Unread "private" fields should be removed
#pragma warning restore IDE0052 // Remove unread private members
        private bool bIsDriverExists = false;
        private int m_iParentRowId = 0;
#pragma warning disable S2933 // Fields that are only assigned in the constructor should be "readonly"
        private string sLangCode;
#pragma warning restore S2933 // Fields that are only assigned in the constructor should be "readonly"

        private PiDriver PiDriver
        {
            get
            {
                return objData as PiDriver;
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
        /// Initializes a new instance of the <see cref="oldPiDriver"/> class.
        /// </summary>
        /// <param name="fda">The fda.</param>
        public PiDriverForm(FormDataAdaptor fda)
            : base(fda)
        {
            base.m_ClassName = CLASS_NAME;
            sConnectionString = fda.ConnectionString;
            sLangCode = Convert.ToString(fda.UserLogin.objUser.NlsCode);
        }

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public override void InitNew()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            base.InitNew();
            string m_sParentTableName;
            string sFilter;
            this.m_iParentRowId = base.GetSysExDataNodeInt("ParentRowId");
            m_sParentTableName = RequestData.SysFormPForm;
            string sPiRowId = RequestData.SysFormId.ToString();
#pragma warning disable IDE0059 // Unnecessary assignment of a value
            int iParentRowId = 0;
#pragma warning restore IDE0059 // Unnecessary assignment of a value
            if (!string.IsNullOrEmpty(sPiRowId))
            {
                string sSqlNew = "SELECT PARENT_ROW_ID,PARENT_TABLE_NAME FROM PERSON_INVOLVED WHERE PI_ROW_ID = " + sPiRowId;
                using (DbReader objReader = DbFactory.GetDbReader(sConnectionString, sSqlNew))
                {
                    if (objReader.Read())
                    {
#pragma warning disable S1854 // Unused assignments should be removed
                        iParentRowId = Conversion.ConvertObjToInt(objReader.GetValue("PARENT_ROW_ID"), base.ClientId);
#pragma warning restore S1854 // Unused assignments should be removed
                    }
                }
            }

            this.PiDriver.ParentRowId = this.m_iParentRowId;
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
                    this.PiDriver.ParentTableName = Globalization.PIParentComponent.CLAIM.ToString();
                    sFilter = objData.PropertyNameToField(FILTER_KEY_NAME2) + "=" + this.m_iParentRowId + " AND " + objData.PropertyNameToField(FILTER_KEY_NAME3) + " = '" + this.PiDriver.ParentTableName + "' ";
                    break;
                case "CLAIMXPOLICY":
                    m_iEventId = CommonFunctions.GetEventIdByPolicyId(this.m_iParentRowId, this.sConnectionString);
                    this.PiDriver.ParentTableName = Globalization.PIParentComponent.POLICY.ToString();
                    sFilter = objData.PropertyNameToField(FILTER_KEY_NAME2) + "=" + this.m_iParentRowId + " AND " + objData.PropertyNameToField(FILTER_KEY_NAME3) + " = '" + this.PiDriver.ParentTableName + "' ";
                    break;
                case "LITIGATIONS":
                    m_iEventId = CommonFunctions.GetEventIdByLitigationRowId(this.m_iParentRowId, this.sConnectionString);
                    this.PiDriver.ParentTableName = Globalization.PIParentComponent.CLAIM_X_LITIGATION.ToString();
                    sFilter = objData.PropertyNameToField(FILTER_KEY_NAME2) + "=" + this.m_iParentRowId + " AND " + objData.PropertyNameToField(FILTER_KEY_NAME3) + " = '" + this.PiDriver.ParentTableName + "' ";
                    break;
                default:
                    m_iEventId = m_iParentRowId;
                    this.PiDriver.ParentTableName = Globalization.PIParentComponent.EVENT.ToString();
                    sFilter = "(" + objData.PropertyNameToField(FILTER_KEY_NAME) + "=" + this.m_iEventId.ToString() + " OR (" + objData.PropertyNameToField(FILTER_KEY_NAME2) + "=" + this.m_iParentRowId + " AND " + objData.PropertyNameToField(FILTER_KEY_NAME3) + " = '" + this.PiDriver.ParentTableName + "'))";
                    break;
            }
            bIsDriverExists = false;

            int iPiEid = base.GetSysExDataNodeInt("PiEid");
            int iDriverRowID = base.GetSysExDataNodeInt("DriverRowId");
            sFilter += " AND PI_EID=" + iPiEid;
            (objData as INavigation).Filter = sFilter;
            this.PiDriver.EventId = this.m_iEventId;
            if (this.PiDriver.Context.InternalSettings.SysSettings.UseEntityRole && (iDriverRowID == 0))
            {
                string sSql = "SELECT DRIVER_ROW_ID FROM DRIVER WHERE DRIVER_EID = " + iPiEid;
                this.PiDriver.DriverRowId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(sConnectionString, sSql), base.ClientId);
                this.PiDriver.PiEid = iPiEid;
                if (this.PiDriver.DriverRowId > 0)
                {
                    bIsDriverExists = true;
                }
            }
            else
            {
                this.PiDriver.DriverRowId = iDriverRowID != 0 ? iDriverRowID : iPiEid;
                string sSql = "SELECT DRIVER_EID FROM DRIVER WHERE DRIVER_ROW_ID = " + this.PiDriver.DriverRowId;
                using DbReader objReader = DbFactory.GetDbReader(sConnectionString, sSql);
                if (objReader.Read())
                {
                    this.PiDriver.PiEid = Conversion.ConvertObjToInt(objReader.GetValue("DRIVER_EID"), base.ClientId);
                }

                if (this.PiDriver.PiEid > 0)
                {
                    bIsDriverExists = true;
                }
            }
            if (PiDriver.Context.InternalSettings.SysSettings.UseEntityRole && PiDriver.PiEntity.EntityId <= 0 && PiDriver.PiEntity.NameType <= 0)
            {
                PiDriver.PiEntity.NameType = objCache.GetCodeId("IND", "ENTITY_NAME_TYPE");
            }
            SetSecurityID();
        }

        /// <summary>
        /// Befores the save.
        /// </summary>
        /// <param name="Cancel">if set to <c>true</c> [cancel].</param>
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public override void BeforeSave(ref bool Cancel)
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            int iPiEid = base.GetSysExDataNodeInt("PiEid");
            this.m_iParentRowId = base.GetSysExDataNodeInt("ParentRowId");
            int iRoleTableId = this.PiDriver.Context.LocalCache.GetTableId(Globalization.IndividualGlossaryTableNames.DRIVERS.ToString());
            if (this.PiDriver.PiRowId <= 0 && (this.m_objData as PiDriver).IsNew && (!this.PiDriver.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_CREATE)))
            {
                Errors.Add(Globalization.GetString("SaveError", base.ClientId),
                    String.Format(Globalization.GetString("PI.NoCreatePermission", base.ClientId)),
                    BusinessAdaptorErrorType.Warning);
                Cancel = true;
                return;
            }

            if (iPiEid > 0 && (this.m_objData as PiDriver).IsNew && iPiEid > 0 && PiDriver.IsNew)
            {
                string sSQL = string.Empty;
                if (this.PiDriver.Context.InternalSettings.SysSettings.UseEntityRole)
                    sSQL = string.Format("SELECT PI_ROW_ID FROM PERSON_INVOLVED WHERE PARENT_ROW_ID= {0} AND PI_EID= {1} AND ROLE_TABLE_ID= {2} AND  PARENT_TABLE_NAME = '{3}' ", this.m_iParentRowId, iPiEid, iRoleTableId, this.PiDriver.ParentTableName);
                else
                    sSQL = string.Format("SELECT PI_ROW_ID FROM PERSON_INVOLVED WHERE PARENT_ROW_ID= {0} AND PI_EID= {1} AND  PARENT_TABLE_NAME = '{2}' ", this.m_iParentRowId, iPiEid, this.PiDriver.ParentTableName);


                int iPiRowId = 0;
                iPiRowId = this.PiDriver.Context.DbConnLookup.ExecuteInt(sSQL);
                if (iPiRowId > 0)
                {
                    Cancel = true;
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), string.Format(Globalization.GetString("Validation.DriverAlreadyExistsAsPI", base.ClientId, sLangCode), this.PiDriver.ParentTableName.ToLower()), BusinessAdaptorErrorType.Error);
                    return;
                }
                if (this.PiDriver.Context.InternalSettings.SysSettings.UseEntityRole)
                {
#pragma warning disable S1481 // Unused local variables should be removed
                    int iEntityTableID = this.PiDriver.Context.LocalCache.GetTableId(Globalization.IndividualGlossaryTableNames.DRIVERS.ToString());
#pragma warning restore S1481 // Unused local variables should be removed
                }
            }

        }

        /// <summary>
        /// Called when [update form].
        /// </summary>
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public override void OnUpdateForm()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            string sSubTitleText = string.Empty; //Aman MITS 30248
            base.OnUpdateForm();
            base.AddKillNode("btnInjury");
            SetSecurityID();
            PopulateEntityTypes();
            if (this.PiDriver.Context.InternalSettings.SysSettings.UseEntityRole)
            {
                base.RenderEntityCategoryList(this.PiDriver.PiEntity);
            }
            else
                base.AddKillNode("entitycategory");
            if (!PiDriver.Context.RMUser.IsAllowedEx(16500))
            {
                base.ResetSysExData("btnlaunch", false);
            }
            else
            {
                base.ResetSysExData("btnlaunch", true);
            }
            if (bIsDriverExists || this.PiDriver.DriverRowId > 0)
            {
                this.AddKillNode("Drivertyped");
                this.AddDisplayNode("drivertypeid");
                this.AddDisplayNode("Drivertextname");
            }
            else
            {
                this.AddKillNode("drivertypeid");
                this.AddKillNode("Drivertextname");
                this.AddDisplayNode("Drivertyped");
            }

            if (!PiDriver.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_PI_DRIVER_VIEW_SSN))
            {
                base.AddKillNode("taxid");
            }
            if (RequestData.SysFormPForm != null && RequestData.SysFormPForm.ToLower() != "events" && PiDriver.PiEid > 0 && !PiDriver.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_PI_DRIVER_UPDATE_SSN))
                base.AddReadOnlyNode("taxid");

            // rsaini31 for 42182 (START) ////Retrofit by aswaroop2 for JIRA RMA-57670 start
            if (PiDriver.PiEid > 0 && !PiDriver.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_PI_DRIVER_UPDATE_SSN))
                base.AddReadOnlyNode("taxid");
            // rsaini31 for 42182 (END)////Retrofit by aswaroop2 for JIRA RMA-57670 END

            Event objEvent = (Event)this.PiDriver.Context.Factory.GetDataModelObject("Event", false);
            string sEventDateFromDB = string.Empty;
            if (!object.ReferenceEquals(objEvent, null))
            {
                int iEventId = PiDriver.EventId;
                if (iEventId != 0)
                {
                    objEvent.MoveTo(iEventId);
                    sEventDateFromDB = objEvent.DateOfEvent;
                    if (!String.IsNullOrEmpty(sEventDateFromDB) && string.IsNullOrEmpty(base.GetSysExDataNodeText("DateOfEvent")))
                    {
                        string sUIEventDate = string.Empty;
                        sUIEventDate = Conversion.ToDate(sEventDateFromDB).ToString("MM/dd/yyyy");
                        base.CreateSysExData("DateOfEvent", sUIEventDate);
                    }
                }
            }
            base.ResetSysExData("SubTitle", sSubTitleText);
            if (!PiDriver.Context.InternalSettings.SysSettings.UseCLUEReportingFields)
            {
                base.AddKillNode("VehicleOperRel");
                base.AddKillNode("ClueSubjIdentifier");
                base.AddKillNode("ClueSubjRemovalIdentifier");
            }
            else
            {
                base.AddDisplayNode("VehicleOperRel");
                base.AddDisplayNode("ClueSubjIdentifier");
                base.AddDisplayNode("ClueSubjRemovalIdentifier");
            }
            switch (PiDriver.ParentTableName.ToUpper()) //ijain4 : JIRA 17480 : 20/11/2015
            {
                case "CLAIM":
                    Claim objClaim = (Claim)this.PiDriver.Context.Factory.GetDataModelObject("Claim", false);
                    objClaim.MoveTo(PiDriver.ParentRowId);
                    sSubTitleText = string.Format(" [{0} * {1} {2}]", objClaim.ClaimNumber, PiDriver.PiEntity.FirstName, PiDriver.PiEntity.LastName);
                    break;
                case "POLICY":
                    Policy objPolicy = (Policy)this.PiDriver.Context.Factory.GetDataModelObject("Policy", false);
                    objPolicy.MoveTo(PiDriver.ParentRowId);
                    sSubTitleText = string.Format(" [{0} * {1} {2}]", objPolicy.PolicyNumber, PiDriver.PiEntity.FirstName, PiDriver.PiEntity.LastName);
                    break;
                case "CLAIM_X_LITIGATION":
                    sSubTitleText = string.Format(" [{0} * {1} {2}]", PiDriver.ParentRowId, PiDriver.PiEntity.FirstName, PiDriver.PiEntity.LastName);
                    base.CreateSysExData("claimid", CommonFunctions.GetClaimIdByLitigationRowId(this.PiDriver.ParentRowId, sConnectionString).ToString());
                    break;
                default:
#pragma warning disable S2259 // Null pointers should not be dereferenced
                    sSubTitleText = string.Format(" [{0} * {1} {2}]", objEvent.EventNumber, PiDriver.PiEntity.FirstName, PiDriver.PiEntity.LastName);
#pragma warning restore S2259 // Null pointers should not be dereferenced
                    break;
            }

            base.ModifyControlProperties("formsubtitle", "title", sSubTitleText);
            if (PiDriver.Driver.DriverEntity.BirthDate != string.Empty)
                base.ResetSysExData("EntityAge", Utilities.CalculateAgeInYears(PiDriver.Driver.DriverEntity.BirthDate, sEventDateFromDB, ClientId, Configuration, ConnectionStrings));
            else
                base.ResetSysExData("EntityAge", "");
            if (this.PiDriver.Context.InternalSettings.SysSettings.UseEntityRole)
            {
                if (this.PiDriver != null && this.PiDriver.PiEntity != null && this.PiDriver.PiEntity.NameType > 0)
                    this.ResetSysExData("EntityType", objCache.GetCodeDesc(this.PiDriver.PiEntity.NameType));
                else
                    this.ResetSysExData("EntityType", objCache.GetCodeDesc(objCache.GetCodeId("IND", "ENTITY_NAME_TYPE")));
            }
            else
            {
                this.AddKillNode("entitytype");
            }
#pragma warning disable CS0472 // The result of the expression is always the same since a value of this type is never equal to 'null'
            if (base.RequestData.SysSid != null)
                base.RequestData.SysSid = m_SecurityId;
#pragma warning restore CS0472 // The result of the expression is always the same since a value of this type is never equal to 'null'
            if (!CommonFunctions.UseGST(PiDriver.Context.DbConn.ConnectionString, PiDriver.PiEntity.CountryCode, base.ClientId))
            {
                base.AddKillNode("gstregistered");
                base.AddKillNode("gstnumber");
                base.AddKillNode("gststatus");
            }

            bool bdisplayGSTFields = Conversion.ConvertObjToBool(DbFactory.ExecuteScalar(objData.Context.DbConn.ConnectionString, "SELECT USE_GST FROM GST_SETTING WHERE USE_GST<>0"), base.ClientId);

            base.ResetSysExData("usegst", bdisplayGSTFields);
            if (!PiDriver.PiEntity.GSTRegistered)
            {
                base.ModifyControlProperties("gstnumber", "required", "no");
                base.AddReadOnlyNode("gststatus");
            }

            if (string.Equals(base.GetSysExDataNodeText("FromClaim"), "true", StringComparison.InvariantCultureIgnoreCase))
            {
                base.AddReadOnlyNode("readOnlyPage");
                base.AddKillNode("btnInjury");
                base.AddKillNode("btnDriver");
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
                base.AddKillNode("lookupux");
            }
        }

        /// <summary>
        /// Called when [update object].
        /// </summary>
        public override void OnUpdateObject()
        {
            bIsNew = PiDriver.IsNew;
            base.OnUpdateObject();
            base.UpdateEntityCategory(this.PiDriver.PiEntity);
            if (int.Equals(PiDriver.Driver.DriverTypeCode, 0) && base.GetSysExDataNodeInt("piType", false) > 0)
            {
                PiDriver.Driver.DriverTypeCode = base.GetSysExDataNodeInt("piType", false);
            }
            if (PiDriver.PiEid != 0)
            {
                PiDriver.PiTypeCode = PiDriver.Context.LocalCache.GetCodeId("D", "PERSON_INV_TYPE");
                return;
            }
            string objOrig = base.GetSysExDataNodeText("piType");
            if (PiDriver.PiEid == 0 && objOrig != null)
            {
                PiDriver.PiTypeCode = PiDriver.Context.LocalCache.GetCodeId("D", "PERSON_INV_TYPE");
                PiDriver.Driver.DriverTypeCode = Conversion.ConvertStrToInteger(objOrig);
            }
            if (!this.PiDriver.PiEntity.GSTRegistered)
            {
                this.PiDriver.PiEntity.GSTStatus = 0;

            }
        }

        /// <summary>
        /// Sets the security identifier.
        /// </summary>
        /// <param name="iParentRowId">The i parent row identifier.</param>
        private void SetSecurityID()
        {
            m_SecurityId = this.RequestData.SysSid;
        }

        /// <summary>
        /// Populates the entity types.
        /// </summary>
        private void PopulateEntityTypes()
        {
            string strTableName;
            strTableName = "DRIVER_TYPE";

            string tSql = @"SELECT CODES.CODE_ID,CODES.SHORT_CODE,CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT  WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID " +
      " AND DELETED_FLAG = 0 AND CODES.TABLE_ID =(SELECT G.TABLE_ID FROM GLOSSARY_TEXT GT, GLOSSARY G " +
      " WHERE GT.TABLE_ID=G.TABLE_ID AND UPPER(SYSTEM_TABLE_NAME) = '" + strTableName + "') ORDER BY CODES.SHORT_CODE";

            List<Application.DriverType> option = new List<Application.DriverType>();
            Application.DriverType priorityCode = null;
            using (DbReader objReader = PiDriver.Context.DbConnLookup.ExecuteReader(tSql))
            {
                if (objReader != null)
                {
                    while (objReader.Read())
                    {
                        priorityCode = new Application.DriverType();
                        priorityCode.Value = objReader.GetInt("CODE_ID");
                        priorityCode.Name = objReader.GetString("CODE_DESC");
                        option.Add(priorityCode);
                    }
                }
            }
            base.CreateSysExData("entityTypeList", option);

            base.ResetSysExData("piType", PiDriver.Context.LocalCache.GetUserTableName(PiDriver.PiEntity.EntityTableId));
            string sSQL = "SELECT DISTINCT DRIVER_TYPE FROM DRIVER WHERE DRIVER_EID=" + PiDriver.PiEid;
            int iTypeCode = Conversion.ConvertObjToInt(PiDriver.Context.DbConn.ExecuteScalar(sSQL), base.ClientId);
            base.ResetSysExData("PiType", iTypeCode);
            base.ResetSysExData("PiTypeCode", PiDriver.Context.LocalCache.GetCodeDesc(iTypeCode)); //agupta338,RMA-38911
        }
    }

}