using Claims.Cache;
using Claims.Common;
using Claims.DataModel;
using Claims.Db;
using System;
using System.Linq;
using System.Text;

namespace Claims.Infrastructure
{
    public class PiWitnessForm : DataEntryFormBase
    {
        const string CLASS_NAME = "PiWitness";
        private PiWitness PiWitness { get { return Data as PiWitness; } }
        const string FILTER_KEY_NAME = "EventId";
        private int m_iEventId = 0;
        private readonly string sConnectionString = null;
        private int m_iParentRowId = 0;
        const string FILTER_KEY_NAME2 = "ParentRowId";
        const string FILTER_KEY_NAME3 = "ParentTableName";

        public PiWitnessForm(FormDataAdaptor fda)
            : base(fda)
        {
            base.ClassName = CLASS_NAME;
            sConnectionString = fda.ConnectionString;
        }

        public override void InitNew()
        {
            base.InitNew();
            this.m_iParentRowId = base.GetSysExDataNodeInt("ParentRowId", false);
            string parentTableName = RequestData.SysFormPForm;
            this.PiWitness.ParentRowId = this.m_iParentRowId;

            string sFilter;
            switch (parentTableName.ToUpper())
            {
                case "CLAIMGC":
                case "CLAIMDI":
                case "CLAIMPC":
                case "CLAIMWC":
                case "CLAIMVA":
                case "CLAIMHC":
                case "CLAIMLC":
                case "CLAIM":
                    m_iEventId = CommonFunctions.GetEventIdByClaimId(this.m_iParentRowId, this.sConnectionString);
                    this.PiWitness.ParentTableName = Globalization.PIParentComponent.CLAIM.ToString();
                    sFilter = $"{Data.PropertyNameToField(FILTER_KEY_NAME2)}={this.m_iParentRowId} AND {Data.PropertyNameToField(FILTER_KEY_NAME3)} = '{this.PiWitness.ParentTableName}' ";
                    break;
                case "CLAIMXPOLICY":
                    m_iEventId = CommonFunctions.GetEventIdByPolicyId(this.m_iParentRowId, this.sConnectionString);
                    this.PiWitness.ParentTableName = Globalization.PIParentComponent.POLICY.ToString();
                    sFilter = $"{Data.PropertyNameToField(FILTER_KEY_NAME2)}={this.m_iParentRowId} AND {Data.PropertyNameToField(FILTER_KEY_NAME3)} = '{this.PiWitness.ParentTableName}' ";
                    break;
                case "LITIGATIONS":
                    m_iEventId = CommonFunctions.GetEventIdByLitigationRowId(this.m_iParentRowId, this.sConnectionString);
                    this.PiWitness.ParentTableName = Globalization.PIParentComponent.CLAIM_X_LITIGATION.ToString();
                    sFilter = $"{Data.PropertyNameToField(FILTER_KEY_NAME2)}={this.m_iParentRowId} AND {Data.PropertyNameToField(FILTER_KEY_NAME3)} = '{this.PiWitness.ParentTableName}' ";
                    break;
                default:
                    m_iEventId = m_iParentRowId;
                    this.PiWitness.ParentTableName = Globalization.PIParentComponent.EVENT.ToString();
                    sFilter = $"({Data.PropertyNameToField(FILTER_KEY_NAME)}={this.m_iEventId} OR ({Data.PropertyNameToField(FILTER_KEY_NAME2)}={this.m_iParentRowId} AND {Data.PropertyNameToField(FILTER_KEY_NAME3)} = '{this.PiWitness.ParentTableName}'))";
                    break;
            }

            SetSecurityID();
            int iPiEid = base.GetSysExDataNodeInt("PiEid", false);
            sFilter += $" AND PI_EID={iPiEid}";

            (Data as INavigation).Filter = sFilter;

            this.PiWitness.EventId = this.m_iEventId;
            this.PiWitness.PiEid = iPiEid;

            if (this.PiWitness.Context.InternalSettings.SysSettings.UseEntityRole && this.PiWitness.PiEntity.EntityId <= 0 && this.PiWitness.PiEntity.NameType <= 0)
            {
                this.PiWitness.PiEntity.NameType = Cache.GetCodeId("IND", "ENTITY_NAME_TYPE");
            }
        }
        public override void BeforeSave(ref bool Cancel)
        {
            int iPiEid = base.GetSysExDataNodeInt("PiEid", false);
            int iRoleTableId = this.PiWitness.Context.LocalCache.GetTableId(Globalization.IndividualGlossaryTableNames.WITNESS.ToString());
            this.m_iParentRowId = base.GetSysExDataNodeInt("ParentRowId", false);

            if (this.PiWitness.PiRowId <= 0 && (this.m_objData as PiWitness).IsNew && (!this.PiWitness.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_CREATE)))
            {
                Errors.Add(Globalization.GetString("SaveError", base.ClientId),
                    String.Format(Globalization.GetString("PI.NoCreatePermission", base.ClientId)),
                    BusinessAdaptorErrorType.Warning);
                Cancel = true;
                return;
            }
            if (iPiEid > 0 && (this.m_objData as PiWitness).IsNew)
            {
                string sSQL = this.PiWitness.Context.InternalSettings.SysSettings.UseEntityRole
                    ? string.Format("SELECT PI_ROW_ID FROM PERSON_INVOLVED WHERE PARENT_ROW_ID= {0} AND PI_EID= {1} AND ROLE_TABLE_ID= {2} AND  PARENT_TABLE_NAME = '{3}' ", this.m_iParentRowId, iPiEid, iRoleTableId, this.PiWitness.ParentTableName)
                    : string.Format("SELECT PI_ROW_ID FROM PERSON_INVOLVED WHERE PARENT_ROW_ID= {0} AND PI_EID= {1} AND  PARENT_TABLE_NAME = '{2}' ", this.m_iParentRowId, iPiEid, this.PiWitness.ParentTableName);

                int iPiRowId = this.PiWitness.Context.DbConnLookup.ExecuteInt(sSQL);
                if (iPiRowId > 0)
                {
                    Cancel = true;
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId), string.Format(Globalization.GetString("Validation.WitnessAlreadyExistsAsPI", base.ClientId, m_fda.UserLogin.objUser.NlsCode.ToString()), this.PiWitness.ParentTableName.ToLower()), BusinessAdaptorErrorType.Error);
                }
            }
        }
        private void SetSecurityID()
        {
            m_SecurityId = Convert.ToInt32(this.RequestData.SysSid);
        }
        public override void OnUpdateForm()
        {
            base.OnUpdateForm();
            base.AddKillNode("btnInjury");
            SetSecurityID();
            if (this.PiWitness.Context.InternalSettings.SysSettings.UseEntityRole)
            {
                base.RenderEntityCategoryList(this.PiWitness.PiEntity);
            }
            else
            {
                base.AddKillNode("entitycategory");
            }

            base.ResetSysExData("btnlaunch", PiWitness.Context.RMUser.IsAllowedEx(16500));
            string sSubTitleText = string.Empty;
            string objEventNumberNode = base.GetSysExDataNodeText("EventNumber");

            if (string.IsNullOrEmpty(objEventNumberNode))
            {
                if (this.PiWitness.Context.InternalSettings.SysSettings.UseAcrosoftInterface || this.PiWitness.Context.InternalSettings.SysSettings.UseXybionDocumentInterface)
                {
                    string sEventnumber = this.PiWitness.Context.DbConnLookup.ExecuteString("SELECT EVENT_NUMBER FROM EVENT WHERE EVENT_ID=" + this.PiWitness.EventId);
                    base.CreateSysExData("EventNumber", sEventnumber);
                }
                else
                {
                    base.CreateSysExData("EventNumber");
                }
            }
            else if (objEventNumberNode.Length > 0)
            {
                sSubTitleText = $" [{objEventNumberNode}]";
            }

            string objClaimNumberNode = base.GetSysExDataNodeText("ClaimNumber");

            if (string.IsNullOrEmpty(objClaimNumberNode))
            {
                base.CreateSysExData("ClaimNumber");
            }
            else if (objClaimNumberNode.Length > 0)
            {
                sSubTitleText = " [" + objClaimNumberNode + "]";
            }

            base.ResetSysExData("SubTitle", sSubTitleText);
            base.ResetSysExData("LastNameFirstName", PiWitness.PiEntity.GetLastFirstName());
            ProcessEventNodes();
            ProcessNodes();
            ProcessCueNodes();
            ProcessEntityRoleNodes();

            if (base.RequestData.SysSid == 0)
            {
                base.RequestData.SysSid = m_SecurityId;
            }

            base.ModifyControlProperties("age", "ref", "=");
            ProCessGstNodes();
            ProcessClaimNodes();
        }

        private void ProcessNodes()
        {
            if (this.PiWitness.PiRowId > 0 || this.PiWitness.PiEid <= 0)
            {
                base.AddKillNode("javascript_SetDirtyFlag");
            }

            if (!PiWitness.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_PI_WITNESS_VIEW_SSN))
            {
                base.AddKillNode("taxid");

            }

            if (RequestData.SysFormPForm != null && RequestData.SysFormPForm.ToLower() != "events" && PiWitness.PiEid > 0 && !PiWitness.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_PI_WITNESS_UPDATE_SSN))
            {
                base.AddReadOnlyNode("taxid");
            }

            string objDiaryMessageNode = base.GetSysExDataNodeText("DiaryMessage");

            if (string.IsNullOrEmpty(objDiaryMessageNode))
            {
                base.CreateSysExData("DiaryMessage");
            }

            if (PiWitness.PolicyUnitRowId != 0)
            {
                DisplayUnitNo();
            }
            else
            {
                base.AddKillNode("Unitno");
            }
        }

        private void ProcessEventNodes()
        {
            Event objEvent = (Event)this.PiWitness.Context.Factory.GetDataModelObject("Event", false);
            string sEventDateFromDB = string.Empty;
            if (objEvent != null)
            {
                int iEventId = PiWitness.EventId;
                if (iEventId != 0)
                {
                    objEvent.MoveTo(iEventId);
                    sEventDateFromDB = objEvent.DateOfEvent;
                    if (!String.IsNullOrEmpty(sEventDateFromDB) && string.IsNullOrEmpty(base.GetSysExDataNodeText("DateOfEvent")))
                    {
                        string sUIEventDate = Conversion.ToDate(sEventDateFromDB).ToString("MM/dd/yyyy");
                        base.CreateSysExData("DateOfEvent", sUIEventDate);
                    }

                    SetSubTitleText(objEvent);
                }
            }
            base.ResetSysExData("EntityAge", !string.IsNullOrEmpty(PiWitness.PiEntity.BirthDate) ? Utilities.CalculateAgeInYears(PiWitness.PiEntity.BirthDate, sEventDateFromDB, ClientId, m_fda.Configuration, m_fda.ConnectionStrings) : string.Empty);
        }

        private void ProcessClaimNodes()
        {
            if (string.Equals(base.GetSysExDataNodeText("FromClaim"), "true", StringComparison.InvariantCultureIgnoreCase))
            {
                base.AddReadOnlyNode("readOnlyPage");
                base.AddKillNode("btnInjury");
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

        private void ProCessGstNodes()
        {
            if (!CommonFunctions.UseGST(PiWitness.Context.DbConn.ConnectionString, PiWitness.PiEntity.CountryCode, base.ClientId))
            {
                base.AddKillNode("gstregistered");
                base.AddKillNode("gstnumber");
                base.AddKillNode("gststatus");
            }

            bool bdisplayGSTFields = Conversion.ConvertObjToBool(DbFactory.ExecuteScalar(Data.Context.DbConn.ConnectionString, "SELECT USE_GST FROM GST_SETTING WHERE USE_GST<>0"), base.ClientId);

            base.ResetSysExData("usegst", bdisplayGSTFields);
            if (!PiWitness.PiEntity.GSTRegistered)
            {
                base.ModifyControlProperties("gstnumber", "required", "no");
                base.AddReadOnlyNode("gststatus");
            }
        }

        private void ProcessEntityRoleNodes()
        {
            if (this.PiWitness.Context.InternalSettings.SysSettings.UseEntityRole)
            {
                if (this.PiWitness != null && this.PiWitness.PiEntity != null && this.PiWitness.PiEntity.NameType > 0)
                {
                    this.ResetSysExData("EntityType", Cache.GetCodeDesc(this.PiWitness.PiEntity.NameType));
                }
                else
                {
                    this.ResetSysExData("EntityType", Cache.GetCodeDesc(Cache.GetCodeId("IND", "ENTITY_NAME_TYPE")));
                }
            }
            else
            {
                this.AddKillNode("entitytype");
            }
        }

        private void ProcessCueNodes()
        {
            if (!PiWitness.Context.InternalSettings.SysSettings.UseCLUEReportingFields)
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

        private void SetSubTitleText(Event objEvent)
        {
            string sSubTitleText;
            switch (PiWitness.ParentTableName.ToUpper())
            {
                case "CLAIM":
                    Claim objClaim = (Claim)this.PiWitness.Context.Factory.GetDataModelObject("Claim", false);
                    objClaim.MoveTo(PiWitness.ParentRowId);
                    sSubTitleText = $" [{objClaim.ClaimNumber} * {PiWitness.PiEntity.FirstName} {PiWitness.PiEntity.LastName}]";
                    break;
                case "POLICY":
                    Policy objPolicy = (Policy)this.PiWitness.Context.Factory.GetDataModelObject("Policy", false);
                    objPolicy.MoveTo(PiWitness.ParentRowId);
                    sSubTitleText = $" [{objPolicy.PolicyNumber} * {PiWitness.PiEntity.FirstName} {PiWitness.PiEntity.LastName}]";
                    break;
                case "CLAIM_X_LITIGATION":
                    ClaimXLitigation objLitigation = (ClaimXLitigation)this.PiWitness.Context.Factory.GetDataModelObject("ClaimXLitigation", false);
                    objLitigation.MoveTo(PiWitness.ParentRowId);
                    sSubTitleText = $" [{objLitigation.LitigationRowId} * {PiWitness.PiEntity.FirstName} {PiWitness.PiEntity.LastName}]";
                    base.CreateSysExData("claimid", CommonFunctions.GetClaimIdByLitigationRowId(this.PiWitness.ParentRowId, sConnectionString).ToString());
                    break;
                default:
                    sSubTitleText = $" [{objEvent.EventNumber} * {PiWitness.PiEntity.FirstName} {PiWitness.PiEntity.LastName}]";
                    break;
            }
            base.ModifyControlProperties("formsubtitle", "title", sSubTitleText);
        }

        public override void OnValidate(ref bool Cancel)
        {
            bool bError = false;
            string sToday = Conversion.ToDbDate(OverRideDate);

            if (!string.IsNullOrEmpty(PiWitness.PiEntity.BirthDate) && PiWitness.PiEntity.BirthDate.CompareTo(sToday) > 0)
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId),
                    String.Format(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId), Globalization.GetString("Field.BirthDate", base.ClientId), OverRideDate.ToShortDateString()),
                    BusinessAdaptorErrorType.Error);

                bError = true;
            }
            Cancel = bError;
        }

        public override void OnUpdateObject()
        {
            base.OnUpdateObject();
            base.UpdateEntityCategory(this.PiWitness.PiEntity);
            if (base.RequestData.SysCmd == Convert.ToInt32(EnumSystemCmd.Save))
            {
                PiWitness.PiEntity.FormName = "PiWitnessForm";
                UpdateAddreessInfo();
                UpdatePhoneNumbers();
            }

            if (!this.PiWitness.PiEntity.GSTRegistered)
            {
                this.PiWitness.PiEntity.GSTStatus = 0;
            }
        }

        private void UpdatePhoneNumbers()
        {
            string sOfficePhone = PiWitness.PiEntity.Phone1.Trim();
            string sHomePhone = PiWitness.PiEntity.Phone2.Trim();
            int iHomeCode = Cache.GetCodeId("h", "PHONES_CODES");
            int iOfficeCode = Cache.GetCodeId("o", "PHONES_CODES");

            if (PiWitness.PiEntity.AddressXPhoneInfoList.Count == 0)
            {
                SetPhoneNumber(sOfficePhone, iOfficeCode);
                SetPhoneNumber(sHomePhone, iHomeCode);
            }
            else
            {
                UpdateExistingPhoneNumbers(sOfficePhone, sHomePhone, iHomeCode, iOfficeCode);
            }
        }

        private void UpdateExistingPhoneNumbers(string sOfficePhone, string sHomePhone, int iHomeCode, int iOfficeCode)
        {
            bool bOfficeCodeExists = false;
            bool bHomeCodeExists = false;
            foreach (AddressXPhoneInfo objXAddressesInfo in PiWitness.PiEntity.AddressXPhoneInfoList)
            {
                if (objXAddressesInfo.PhoneCode == iOfficeCode)
                {
                    if (!string.IsNullOrEmpty(sOfficePhone))
                    {
                        objXAddressesInfo.PhoneNo = sOfficePhone;
                        bOfficeCodeExists = true;
                    }
                    else
                    {
                        PiWitness.PiEntity.AddressXPhoneInfoList.Remove(objXAddressesInfo.PhoneId);
                    }
                }
                else if (objXAddressesInfo.PhoneCode == iHomeCode)
                {
                    if (!string.IsNullOrEmpty(sHomePhone))
                    {
                        objXAddressesInfo.PhoneNo = sHomePhone;
                        bHomeCodeExists = true;
                    }
                    else
                    {
                        PiWitness.PiEntity.AddressXPhoneInfoList.Remove(objXAddressesInfo.PhoneId);
                    }
                }
            }
            AddNewPhoneNumber(sOfficePhone, iOfficeCode, bOfficeCodeExists);
            AddNewPhoneNumber(sHomePhone, iHomeCode, bHomeCodeExists);
        }

        private void AddNewPhoneNumber(string phoneNumber, int phoneCodeId, bool isCodeExists)
        {
            if (!string.IsNullOrEmpty(phoneNumber) && !isCodeExists)
            {
                AddressXPhoneInfo objAddressesInfo = PiWitness.PiEntity.AddressXPhoneInfoList.AddNew();
                objAddressesInfo.PhoneCode = phoneCodeId;
                objAddressesInfo.PhoneNo = phoneNumber;
            }
        }

        private void SetPhoneNumber(string phoneNumber, int codeId)
        {
            if (!string.IsNullOrEmpty(phoneNumber))
            {
                AddressXPhoneInfo objAddressesInfo = PiWitness.PiEntity.AddressXPhoneInfoList.AddNew();
                objAddressesInfo.PhoneCode = codeId;
                objAddressesInfo.PhoneNo = phoneNumber;
            }
        }

        private void UpdateAddreessInfo()
        {
            string sAddr1 = PiWitness.PiEntity.Addr1.Trim();
            string sAddr2 = PiWitness.PiEntity.Addr2.Trim();
            string sAddr3 = PiWitness.PiEntity.Addr3.Trim();
            string sAddr4 = PiWitness.PiEntity.Addr4.Trim();
            string sCity = PiWitness.PiEntity.City.Trim();
            int iCountryCode = PiWitness.PiEntity.CountryCode;
            int iStateId = PiWitness.PiEntity.StateId;
            string sEmailAddress = PiWitness.PiEntity.EmailAddress.Trim();
            string sFaxNumber = PiWitness.PiEntity.FaxNumber.Trim();
            string sCounty = PiWitness.PiEntity.County.Trim();
            string sZipCode = PiWitness.PiEntity.ZipCode.Trim();
            string sSearchString = string.Empty;

            if (
                    sAddr1 != string.Empty || sAddr2 != string.Empty || sAddr3 != string.Empty || sAddr4 != string.Empty ||
                    sCity != string.Empty || iCountryCode != 0 || iStateId != 0 || sEmailAddress != string.Empty ||
                    sFaxNumber != string.Empty || sCounty != string.Empty || sZipCode != string.Empty
                )
            {

                if (PiWitness.PiEntity.EntityXAddressesList.Count == 0)
                {
                    EntityXAddresses objEntityXAddressesInfo = PiWitness.PiEntity.EntityXAddressesList.AddNew();
                    objEntityXAddressesInfo.Address.Addr1 = sAddr1;
                    objEntityXAddressesInfo.Address.Addr2 = sAddr2;
                    objEntityXAddressesInfo.Address.Addr3 = sAddr3;
                    objEntityXAddressesInfo.Address.Addr4 = sAddr4;
                    objEntityXAddressesInfo.Address.City = sCity;
                    objEntityXAddressesInfo.Address.Country = iCountryCode;
                    objEntityXAddressesInfo.Address.State = iStateId;
                    objEntityXAddressesInfo.Email = sEmailAddress;
                    objEntityXAddressesInfo.Fax = sFaxNumber;
                    objEntityXAddressesInfo.Address.County = sCounty;
                    objEntityXAddressesInfo.Address.ZipCode = sZipCode;
                    objEntityXAddressesInfo.EntityId = PiWitness.PiEntity.EntityId;
                    objEntityXAddressesInfo.PrimaryAddress = -1;
                    AddressForm objAddressForm = new (m_fda);
                    sSearchString = objAddressForm.SearchStringForAddress(objEntityXAddressesInfo.Address);
                    objEntityXAddressesInfo.Address.SearchString = sSearchString;
                    objEntityXAddressesInfo.AddressId = CommonFunctions.CheckAddressDuplication(sSearchString, PiWitness.Context.RMDatabase.ConnectionString);
                    objEntityXAddressesInfo.Address.AddressId = objEntityXAddressesInfo.AddressId;
                }
                else
                {
                    EntityXAddresses objEntityXAddressesInfo = PiWitness.PiEntity.EntityXAddressesList.Cast<EntityXAddresses>().First(x => x.PrimaryAddress == -1);
                    objEntityXAddressesInfo.Address.Addr1 = sAddr1;
                    objEntityXAddressesInfo.Address.Addr2 = sAddr2;
                    objEntityXAddressesInfo.Address.Addr3 = sAddr3;
                    objEntityXAddressesInfo.Address.Addr4 = sAddr4;
                    objEntityXAddressesInfo.Address.City = sCity;
                    objEntityXAddressesInfo.Address.Country = iCountryCode;
                    objEntityXAddressesInfo.Address.State = iStateId;
                    objEntityXAddressesInfo.Email = sEmailAddress;
                    objEntityXAddressesInfo.Fax = sFaxNumber;
                    objEntityXAddressesInfo.Address.County = sCounty;
                    objEntityXAddressesInfo.Address.ZipCode = sZipCode;
                    AddressForm objAddressForm = new (m_fda);
                    sSearchString = objAddressForm.SearchStringForAddress(objEntityXAddressesInfo.Address);
                    objEntityXAddressesInfo.Address.SearchString = sSearchString;
                    objEntityXAddressesInfo.AddressId = CommonFunctions.CheckAddressDuplication(sSearchString, PiWitness.Context.RMDatabase.ConnectionString);
                    objEntityXAddressesInfo.Address.AddressId = objEntityXAddressesInfo.AddressId;
                }
            }
            else
            {
                if (PiWitness.PiEntity.EntityXAddressesList.Count > 0)
                {
                    foreach (EntityXAddresses objEntityXAddressesInfo in PiWitness.PiEntity.EntityXAddressesList)
                    {
                        if (objEntityXAddressesInfo.PrimaryAddress == -1)
                        {
                            PiWitness.PiEntity.EntityXAddressesList.Remove(objEntityXAddressesInfo.RowId);
                            break;
                        }
                    }
                }
            }
        }

        private void DisplayUnitNo()
        {
            StringBuilder sbSql = new ();
            sbSql.Append("SELECT POINT_UNIT_DATA.STAT_UNIT_NUMBER, POINT_UNIT_DATA.UNIT_RISK_LOC, POINT_UNIT_DATA.UNIT_RISK_SUB_LOC from POLICY_X_UNIT,POINT_UNIT_DATA,PERSON_INVOLVED ");
            sbSql.Append(" WHERE POLICY_X_UNIT.POLICY_UNIT_ROW_ID=PERSON_INVOLVED.POLICY_UNIT_ROW_ID AND POLICY_X_UNIT.UNIT_ID=POINT_UNIT_DATA.UNIT_ID ");
            sbSql.Append(" AND POINT_UNIT_DATA.UNIT_TYPE=POLICY_X_UNIT.UNIT_TYPE AND PERSON_INVOLVED.PI_ROW_ID=" + PiWitness.PiRowId);
            using DbReader objReader = DbFactory.GetDbReader(m_fda.ConnectionString, sbSql.ToString());
            if (objReader != null && objReader.Read())
            {
                string sStaUnitNo = objReader.GetValue("STAT_UNIT_NUMBER").ToString();
                string sRiskLoc = objReader.GetValue("UNIT_RISK_LOC").ToString();
                if (!string.IsNullOrEmpty(sRiskLoc))
                {
                    sRiskLoc = "-";
                }

                string sSubLoc = objReader.GetValue("UNIT_RISK_SUB_LOC").ToString();
                if (!string.IsNullOrEmpty(sSubLoc))
                {
                    sSubLoc = "-";
                }

                base.ResetSysExData("UnitNo", sStaUnitNo + "/" + sRiskLoc + "/" + sSubLoc);
            }
        }
    }
}