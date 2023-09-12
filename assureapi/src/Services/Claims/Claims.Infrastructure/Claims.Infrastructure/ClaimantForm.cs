using Claims.Cache;
using Claims.Common;
using Claims.DataModel;
using Claims.Db;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;

namespace Claims.Infrastructure
{
    public class ClaimantForm : DataEntryFormBase
    {
        const string CLASS_NAME = "Claimant";
        const string FILTER_KEY_NAME = "ClaimId";
        private Claimant Claimant { get { return Data as Claimant; } }
        public ClaimantForm(FormDataAdaptor fda)
            : base(fda)
        {
            base.ClassName = CLASS_NAME;
        }


        public override void InitNew()
        {
            base.InitNew();
            // set filter for ClaimId
            Claimant.ClaimId = base.GetSysExDataNodeInt(FILTER_KEY_NAME, false);
            if (Claimant.ClaimId > 0)
            {
                this.m_ParentId = Claimant.ClaimId;
                (Data as INavigation).Filter = "CLAIM_ID=" + this.m_ParentId;
            }
        }


        public override void OnUpdateObject()
        {
            if (this.Claimant.Context.InternalSettings.SysSettings.UseEntityRole)
            {
                if (int.Equals(this.Claimant.ClaimantEntity.NameType, 0))
                    this.Claimant.ClaimantEntity.NameType = this.Claimant.Context.LocalCache.GetCodeId("IND", "ENTITY_NAME_TYPE");
                if (int.Equals(this.Claimant.AttorneyEntity.NameType, 0))
                    this.Claimant.AttorneyEntity.NameType = this.Claimant.Context.LocalCache.GetCodeId("IND", "ENTITY_NAME_TYPE");
            }


            base.OnUpdateObject();
            if (Claimant.ClaimantRowId > 0)
            {
                Claimant objClaimantDB = (Claimant)Claimant.Context.Factory.GetDataModelObject("Claimant", false);
                objClaimantDB.MoveTo(Claimant.ClaimantRowId);
                if (Claimant.DisabilityCode != objClaimantDB.DisabilityCode)
                {
                    foreach (BodyInjuryIllness obj in Claimant.BodyInjuryIllnessList)
                        Claimant.BodyInjuryIllnessList.Remove(obj.RowId);
                }
            }

            UpdateEntityCategory();

            CreateUnits();

            if (!this.Claimant.ClaimantEntity.GSTRegistered)
            {
                this.Claimant.ClaimantEntity.GSTStatus = 0;
            }
        }

        private void UpdateEntityCategory()
        {
            if (Claimant.Context.InternalSettings.SysSettings.UseEntityRole && Claimant.AttorneyEntity.EntityId > 0 && this.Claimant.AttorneyEntity.ParentEid != 0)
            {
                int iUserCatCodeID = Claimant.Context.LocalCache.GetChildCatCodeID("ATT");
                if (iUserCatCodeID > 0)
                {
                    Entity objEntity = (Entity)this.Claimant.Context.Factory.GetDataModelObject("Entity", false);
                    objEntity.MoveTo(this.Claimant.AttorneyEntity.ParentEid);
                    this.Claimant.AttorneyEntity.UpdateEntityCategory((objEntity as IDataModel), iUserCatCodeID.ToString(), true);
                }
            }
        }
        private void CreateUnits()
        {
            this.RequestData.SysExData.TryGetMember("ClaimantUnitList", out object tempobj);
            var dbUnitIds = Claimant.ClaimantXUnitList.Cast<ClaimantXUnit>().Select(x => x.ClaimantUnitRowId).ToList();
            if (!string.IsNullOrEmpty(tempobj.ToString()))
            {
                JArray objTempArray = (JsonConvert.DeserializeObject(tempobj.ToString()) as JArray);
                var uiUnitList = objTempArray.Select(x => (int)x["rowID"]).ToList();
                var removedlist = dbUnitIds.FindAll(x => !uiUnitList.Contains(x));

                removedlist.ForEach(x => { Claimant.ClaimantXUnitList.Remove(x); });

                foreach (var item in objTempArray.Children())
                {
                    if (item != null)
                    {
                        var itemProperties = item.Children<JProperty>();
                        var myElement = itemProperties.First(x => x.Name == "rowID");

                        if (Conversion.ConvertStrToInteger(myElement.Value.ToString()) > 0)
                        {
                            continue;
                        }

                        myElement = itemProperties.First(x => x.Name == "value");
                        if (!string.IsNullOrEmpty(myElement.Value.ToString().Trim()))
                        {
                            ClaimantXUnit OClaimantXUnit = Claimant.ClaimantXUnitList.AddNew();
                            OClaimantXUnit.UnitId = Conversion.ConvertStrToInteger(myElement.Value.ToString().Split('|')[0]);
                            OClaimantXUnit.UnitType = myElement.Value.ToString().Split('|')[1];
                        }
                    }
                }
            }
        }

        public override void OnUpdateForm()
        {
            base.OnUpdateForm();
            base.AddKillNode("btnFinancials");
            using Claim objClaim = (Claim)Claimant.Context.Factory.GetDataModelObject("Claim", false);
            objClaim.MoveTo(Claimant.ClaimId);
            if (!objClaim.FinancialData.FinancialKey.ClaimantEid)
                base.AddKillNode("finreserve");
            base.ResetSysExData("btnlaunch", Claimant.Context.RMUser.IsAllowedEx(16500));
            base.ResetSysExData("SysAttachedUnits",
                objClaim.UnitList.Count <= 0 && objClaim.PropertyLossList.Count <= 0 && objClaim.SiteLossList.Count <= 0 && objClaim.OtherUnitLossList.Count <= 0
                ? "false"
                : string.Empty);

            if (Claimant.ClaimantRowId == 0)
            {
                if (!Claimant.Context.RMUser.IsAllowedEx(m_SecurityId, RMO_CREATE))
                {
                    m_CurrentAction = EnumFormActionType.None;
                    return;
                }
            }
            else
            {
                if (!Claimant.Context.RMUser.IsAllowedEx(m_SecurityId, RMO_VIEW))
                {
                    m_CurrentAction = EnumFormActionType.None;
                    return;
                }

                if (!Claimant.Context.RMUser.IsAllowedEx(GetReserveSecurityId(objClaim.LineOfBusCode), RMO_VIEW))
                    base.AddKillNode("finreserve");
            }

            base.ResetSysExData("RestrictAddNew", Claimant.Context.RMUser.IsAllowedEx(m_SecurityId, RMO_Restrict_Add_New));
            ProcessMmsesData(objClaim);
            ProcessEnhancedNotesButton(objClaim);
            string caption = base.GetCaption();
            base.ResetSysExData("SubTitle", caption);
            base.ModifyControlProperties("formsubtitle", "title", caption);
            ProcessFinancialButton(objClaim);
            string sDiaryMessage = objClaim.EventId != 0 && objClaim.PrimaryClaimant != null ? objClaim.PrimaryClaimant.ClaimantEntity.GetLastFirstName() : "";
            base.ResetSysExData("DiaryMessage", sDiaryMessage);
            ProcessClmntTaxId(objClaim);
            base.ResetSysExData("dateofclaim", objClaim.DateOfClaim);
            base.ResetSysExData("ev_depteid_cid", (objClaim.Parent as Event).DeptEid.ToString());
            base.ResetSysExData("ev_dateofevent", (objClaim.Parent as Event).DateOfEvent);
            base.ResetSysExData("ClaimantChanged", "false");
            base.ResetSysExData("ClaimantAttorneyChanged", "false");
            string sEventDateFromDB = (objClaim.Parent as Event).DateOfEvent;
            SetDateOfEvent(sEventDateFromDB);
            base.ResetSysExData("clmntage", !string.IsNullOrEmpty(Claimant.ClaimantEntity.BirthDate) ?
                Utilities.CalculateAgeInYears(Claimant.ClaimantEntity.BirthDate, sEventDateFromDB, m_fda.ClientId, m_fda.Configuration, m_fda.ConnectionStrings) : string.Empty);
            SetStatus();
            RenderUnitList();

            if (objClaim.LineOfBusCode == 847)
            {
                base.AddKillNode("claimantunitlookup");
            }

            CheckReserves();
            ProcessControls(objClaim);
            ProcessGstControls();
        }

        private void ProcessEnhancedNotesButton(Claim objClaim)
        {
            int iUseClaimProgressNotes = objClaim.Context.InternalSettings.ColLobSettings[objClaim.LineOfBusCode].ClmProgressNotesFlag;
            if (iUseClaimProgressNotes == 0)
            {
                base.AddKillNode("enhancednotes");
            }
        }

        private void ProcessFinancialButton(Claim objClaim)
        {
            if ((objClaim.LineOfBusCode == Claimant.Context.LocalCache.GetCodeId("VA", "LINE_OF_BUSINESS") ||
                objClaim.LineOfBusCode == Claimant.Context.LocalCache.GetCodeId("GC", "LINE_OF_BUSINESS")) && objClaim.FinancialData.FinancialKey.ClaimantEid && !objClaim.FinancialData.FinancialKey.PolicyCvgRowId)
            {
                base.AddKillNode("btnFinancials");
            }
        }

        private void SetDateOfEvent(string sEventDateFromDB)
        {
            if (!string.IsNullOrEmpty(sEventDateFromDB))
            {
                string sUIEventDate = Conversion.ToDate(sEventDateFromDB).ToString("MM/dd/yyyy");
                base.ResetSysExData("ev_dateofevent", sUIEventDate);
            }
        }

        private void SetStatus()
        {
            int ClmStatus = CommonFunctions.GetChildIDFromParent(Claimant.Context.LocalCache.GetTableId("CLAIMANT_STATUS"), Claimant.Context.LocalCache.GetCodeId("O", "CLAIMANT_STATUS_PARENT"), Claimant.Context.DbConn.ConnectionString, base.ClientId);

            if (!ClmStatus.Equals(0) && Claimant.ClaimantStatusCode == 0 && m_CurrentAction != EnumFormActionType.Save && m_CurrentAction != EnumFormActionType.Delete && m_CurrentAction != EnumFormActionType.Refresh && m_CurrentAction != EnumFormActionType.MoveTo)
                Claimant.ClaimantStatusCode = ClmStatus;
        }

        private void ProcessControls(Claim objClaim)
        {
            if (!Claimant.Context.InternalSettings.SysSettings.UseMulBodyInjIllMapping)
            {
                base.AddKillNode("claimantInjury");
            }
            this.RequestData.SysExData.TrySetMember("MMSEAScreenCurrCd", Claimant.Context.InternalSettings.SysSettings.UseMultiCurrency != 0 ? Claimant.Context.LocalCache.GetShortCode(objClaim.CurrencyType) : Claimant.Context.LocalCache.GetShortCode(Claimant.Context.InternalSettings.SysSettings.BaseCurrencyType));

            if (Claimant.Context.RMUser.IsAllowed(FormBase.RMO_ISMASKON) && (Claimant.Context.RMUser.IsAllowed(FormBase.RMO_PARTIALMASK) || Claimant.Context.RMUser.IsAllowed(FormBase.RMO_FULLMASK)) && Claimant.ClaimantEntity.TaxId.Contains('#'))
            {
                base.AddReadOnlyNode("clmnttaxid");
            }

            if (Claimant.Context.InternalSettings.SysSettings.UseMulBodyInjIllMapping && Claimant.ClaimantRowId > 0 && string.Equals(this.RequestData.SysFormName.ToLower(), "claimant") && (Claimant.DisabilityCode == 0 || Claimant.DisabilityCode == -1))
            {
                base.AddKillChildNode("bodyinjuryillness");
            }
        }

        private void ProcessGstControls()
        {
            if (!CommonFunctions.UseGST(Claimant.Context.DbConn.ConnectionString, Claimant.ClaimantEntity.CountryCode, base.ClientId))
            {
                base.AddKillNode("gstregistered");
                base.AddKillNode("gstnumber");
                base.AddKillNode("gststatus");
            }

            bool bdisplayGSTFields = Conversion.ConvertObjToBool(DbFactory.ExecuteScalar(Data.Context.DbConn.ConnectionString, "SELECT USE_GST FROM GST_SETTING WHERE USE_GST<>0"), base.ClientId);

            base.ResetSysExData("usegst", bdisplayGSTFields);
            if (!Claimant.ClaimantEntity.GSTRegistered)
            {
                base.ModifyControlProperties("gstnumber", "required", "no");
                base.AddReadOnlyNode("gststatus");
            }
        }

        private void ProcessMmsesData(Claim claim)
        {
            int mmseaSid = 0;
            switch (claim.LineOfBusCode)
            {
                case 241:
                    mmseaSid = RMPermissions.RMO_GC_MMSEA;
                    break;
                case 242:
                    mmseaSid = RMPermissions.RMO_VA_MMSEA;
                    break;
                case 847:
                    mmseaSid = RMPermissions.RMO_HC_MMSEA;
                    break;
            }

            if (!Claimant.Context.RMUser.IsAllowedEx(mmseaSid, RMO_VIEW) || claim.LineOfBusCode == 845)
            {
                base.AddKillNode("btnMMSEAData");
            }
            else
            {
                base.AddDisplayNode("btnMMSEAData");
            }
        }
        private void CheckReserves()
        {
            if (Claimant.ClaimantEid > 0)
            {
                int iReservesCount = Claimant.Context.DbConnLookup.ExecuteInt(string.Format("SELECT COUNT (*) FROM RESERVE_CURRENT WHERE CLAIM_ID={0} AND CLAIMANT_EID={1}",
                    this.Claimant.ClaimId, Claimant.ClaimantEid));
                if (iReservesCount > 0)
                {
                    base.AddReadOnlyNode("clmntlastnamebtn");
                    base.AddReadOnlyNode("clmntlastnamepibtn");
                    base.AddLookUpFieldsReadOnlyNode("clmntlastname", true, false);

                }
            }
        }

        private void ProcessClmntTaxId(Claim objClaim)
        {
            if (objClaim.LineOfBusCode == 241 || objClaim.LineOfBusCode == 242 || objClaim.LineOfBusCode == 845 || objClaim.LineOfBusCode == 847)
            {
                if (!objClaim.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_MAINT_VIEW_SSN))
                {
                    base.AddKillNode("clmnttaxid");
                }

                if (Claimant != null && Claimant.ClaimantEid > 0 && !objClaim.Context.RMUser.IsAllowedEx(m_SecurityId, FormBase.RMO_CLMNT_UPDATE_SSN))
                {
                    base.AddReadOnlyNode("clmnttaxid");
                }
            }
        }

        /// <summary> 
        /// Gets the Reserve security identifier. 
        /// </summary> 
        /// <returns>The security identifier for Reserve.</returns> 
        private static int GetReserveSecurityId(int lob)
        {
            return lob switch
            {
                241 => FormBase.GC_CLMNTS_RESERVE,
                242 => FormBase.VA_CLMNTS_RESERVE,
                845 => FormBase.PC_CLMNTS_RESERVE,
                847 => FormBase.HC_CLMNTS_RESERVE,
                _ => 0,
            };
        }

        private void RenderUnitList()
        {
            List<dynamic> objList = new ();
            foreach (ClaimantXUnit objClaimantXUnit in Claimant.ClaimantXUnitList)
            {
                if (objClaimantXUnit.ClaimantRowId != 0)
                {
                    dynamic ClaimantUnitList = new ExpandoObject();
                    ClaimantUnitList.rowID = objClaimantXUnit.ClaimantUnitRowId;
                    switch (objClaimantXUnit.UnitType)
                    {
                        case "P":
                            {
                                using PropertyUnit objProperty = (PropertyUnit)m_fda.Factory.GetDataModelObject("PropertyUnit", false);
                                objProperty.MoveTo(objClaimantXUnit.UnitId);
                                ClaimantUnitList.name = "PIN: " + objProperty.Pin;
                                ClaimantUnitList.value = objProperty.PropertyId + "|P";
                                break;
                            }
                        case "V":
                            {
                                using Vehicle objVehicle = (Vehicle)m_fda.Factory.GetDataModelObject("Vehicle", false);
                                objVehicle.MoveTo(objClaimantXUnit.UnitId);
                                ClaimantUnitList.name = $"VIN: {objVehicle.Vin}";
                                ClaimantUnitList.value = $"{objVehicle.UnitId}|V";
                                break;
                            }
                        case "S":
                            {
                                using SiteUnit objSiteUnit = (SiteUnit)m_fda.Factory.GetDataModelObject("SiteUnit", false);
                                objSiteUnit.MoveTo(objClaimantXUnit.UnitId);
                                ClaimantUnitList.name = $"SITE: {objSiteUnit.SiteNumber}";
                                ClaimantUnitList.value = objSiteUnit.SiteId + "|S";
                                break;
                            }
                        case "SU":
                            {
                                using OtherUnit objOtherUnit = (OtherUnit)m_fda.Factory.GetDataModelObject("OtherUnit", false);
                                objOtherUnit.MoveTo(objClaimantXUnit.UnitId);
                                using Entity objEntity = (Entity)m_fda.Factory.GetDataModelObject("Entity", false);
                                objEntity.MoveTo(objOtherUnit.EntityId);
                                ClaimantUnitList.name = "STAT: " + objEntity.LastName + " " + objEntity.FirstName;
                                ClaimantUnitList.value = objOtherUnit.OtherUnitId + "|SU";
                                break;
                            }
                    }
                    objList.Add(ClaimantUnitList);
                }
            }

            ResetSysExData("ClaimantUnitList", objList);
        }

        public override void BeforeApplyLookupData(ref bool Cancel, ArrayList arrToSaveFields)
        {
            arrToSaveFields.Add("EntityTableId");
        }

        public override void OnValidate(ref bool Cancel)
        {
            string sClaimantChanged = base.GetSysExDataNodeText("ClaimantChanged");
            string sAttorneyChanged = base.GetSysExDataNodeText("ClaimantAttorneyChanged");
            if ((!Adaptor.UserLogin.IsAllowedEx(RMO_ENTITYMAINTENANCE + RMO_UPDATE)) && !string.IsNullOrEmpty(sClaimantChanged) && string.Equals(sAttorneyChanged, "true", StringComparison.InvariantCultureIgnoreCase) && Claimant.AttorneyEntity.EntityId > 0)
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId),
                    Globalization.GetString("Permission.ClaimantForm.NoAttorneyUpdate", base.ClientId), BusinessAdaptorErrorType.Error);
            }
            if ((!Adaptor.UserLogin.IsAllowedEx(RMO_ENTITYMAINTENANCE + RMO_CREATE)) && Claimant.AttorneyEntity.IsNew && !string.IsNullOrEmpty(Claimant.AttorneyEntity.LastName) && Claimant.AttorneyEntity.EntityId == 0)
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId),
                    Globalization.GetString("Permission.ClaimantForm.NoAttorneyCreate", base.ClientId), BusinessAdaptorErrorType.Error);
            }

            ValidateClaimantDates();
            int iCurrentClaimantEid = Claimant.ClaimantEntity.EntityId;
            int iClaimantEid = Claimant.ClaimantEid;
            Claim objClaim = (Claim)Claimant.Context.Factory.GetDataModelObject("Claim", false);
            objClaim.MoveTo(this.m_ParentId);
            if ((iClaimantEid == 0 && iCurrentClaimantEid != 0) || (iClaimantEid != 0 && iClaimantEid != iCurrentClaimantEid))
            {
                foreach (Claimant objClaimant1 in objClaim.ClaimantList)
                {
                    if (objClaimant1.ClaimantEid == iCurrentClaimantEid && objClaimant1.ClaimId == Claimant.ClaimId)
                    {
                        Cancel = true;
                        Errors.Add(Globalization.GetString("ValidationError", base.ClientId),
                            "Selected Entity already exists as Claimant for this Claim.",
                            BusinessAdaptorErrorType.Error);
                        return;
                    }
                }
            }

            ValidateClaimantAttorney();
            Cancel = Errors.Count > 0;
        }

        private void ValidateClaimantDates()
        {

            string sToday = Conversion.ToDbDate(base.OverRideDate);
            if (!string.IsNullOrEmpty(Claimant.ClaimantEntity.BirthDate) && Claimant.ClaimantEntity.BirthDate.CompareTo(sToday) > 0)
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId),
                    String.Format(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId), Globalization.GetString("Field.BirthDate", base.ClientId), OverRideDate.ToShortDateString()),
                    BusinessAdaptorErrorType.Error);
            }

            if (Claimant.DateOfDeath.CompareTo(sToday) > 0)
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId), string.Format(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId), Globalization.GetString("Field.DateOfDeath", base.ClientId), OverRideDate.ToShortDateString()), BusinessAdaptorErrorType.Error);
            }
        }

        private void ValidateClaimantAttorney()
        {
            if ((string.IsNullOrEmpty(Claimant.AttorneyEntity.LastName) && string.IsNullOrEmpty(Claimant.AttorneyEntity.Addr1) && string.IsNullOrEmpty(Claimant.AttorneyEntity.Addr2)
                            && string.IsNullOrEmpty(Claimant.AttorneyEntity.Addr3) && string.IsNullOrEmpty(Claimant.AttorneyEntity.Addr4) && string.IsNullOrEmpty(Claimant.AttorneyEntity.City)
                            && Claimant.AttorneyEntity.StateId == 0 && Claimant.AttorneyEntity.CountryCode == 0 && string.IsNullOrEmpty(Claimant.AttorneyEntity.EmailAddress)
                            && Claimant.AttorneyEntity.EmailTypeCode == 0 && string.IsNullOrEmpty(Claimant.AttorneyEntity.FaxNumber) && string.IsNullOrEmpty(Claimant.AttorneyEntity.FirstName)
                            && string.IsNullOrEmpty(Claimant.AttorneyEntity.MiddleName) && string.IsNullOrEmpty(Claimant.AttorneyEntity.Phone1) && string.IsNullOrEmpty(Claimant.AttorneyEntity.Phone2)
                            && string.IsNullOrEmpty(Claimant.AttorneyEntity.Title) && string.IsNullOrEmpty(Claimant.AttorneyEntity.ZipCode)) || Claimant.AttorneyEntity.EntityId == 0)
            {
                Claimant.AttorneyEid = 0;
            }
            else if (string.IsNullOrEmpty(Claimant.AttorneyEntity.LastName) && (!string.IsNullOrEmpty(Claimant.AttorneyEntity.Addr1) || !string.IsNullOrEmpty(Claimant.AttorneyEntity.Addr2) || !string.IsNullOrEmpty(Claimant.AttorneyEntity.Addr3) ||
                !string.IsNullOrEmpty(Claimant.AttorneyEntity.Addr4) || !string.IsNullOrEmpty(Claimant.AttorneyEntity.City) || (Claimant.AttorneyEntity.StateId != 0) || (Claimant.AttorneyEntity.CountryCode != 0) ||
                !string.IsNullOrEmpty(Claimant.AttorneyEntity.EmailAddress) || Claimant.AttorneyEntity.EmailTypeCode != 0 || !string.IsNullOrEmpty(Claimant.AttorneyEntity.FaxNumber) || !string.IsNullOrEmpty(Claimant.AttorneyEntity.FirstName) ||
                    !string.IsNullOrEmpty(Claimant.AttorneyEntity.MiddleName) || !string.IsNullOrEmpty(Claimant.AttorneyEntity.Phone1) || (Claimant.AttorneyEntity.ParentEid != 0) || !string.IsNullOrEmpty(Claimant.AttorneyEntity.Phone2) ||
                    !string.IsNullOrEmpty(Claimant.AttorneyEntity.Title) || !string.IsNullOrEmpty(Claimant.AttorneyEntity.ZipCode)))
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId),
                       Globalization.GetString("ClmtattLastNameValidation", base.ClientId),
                       BusinessAdaptorErrorType.Error);

            }
        }

        private void CreateSubTypeEntity(int iEntityId, string entityTableName, int iEventId)
        {
            string EventTable = "EVENT";
            string sSQL;
            switch (entityTableName.ToUpper())
            {
                case "EMPLOYEES":
                    string sEmpNumber = string.Empty;
                    sSQL = "SELECT EMPLOYEE_EID, EMPLOYEE_NUMBER FROM EMPLOYEE WHERE EMPLOYEE_EID = " + iEntityId;
                    using (DbReader objReader = DbFactory.GetDbReader(Claimant.Context.DbConn.ConnectionString, sSQL))
                    {
                        if (objReader.Read())
                        {
                            sEmpNumber = Conversion.ConvertObjToStr(objReader.GetValue(1));
                        }
                    }
                    using (PiEmployee piEmployee = (PiEmployee)Claimant.Context.Factory.GetDataModelObject("PiEmployee", false))
                    {
                        piEmployee.EventId = iEventId;
                        piEmployee.PiEid = iEntityId;
                        piEmployee.EmployeeNumber = sEmpNumber;
                        piEmployee.PiTypeCode = Cache.GetCodeId("E", "PERSON_INV_TYPE");

                        if (Claimant.Context.InternalSettings.SysSettings.UseEntityRole)
                        {
                            piEmployee.RoleTableId = Cache.GetTableId(Globalization.IndividualGlossaryTableNames.EMPLOYEES.ToString());
                        }
                        piEmployee.ParentTableName = EventTable;
                        piEmployee.ParentRowId = iEventId;

                        piEmployee.PolicyUnitRowId = 0;
                        piEmployee.Save();
                    }
                    break;
                case "PATIENTS":
                    int iPatientId = 0;
                    sSQL = "SELECT PATIENT_ID FROM PATIENT WHERE PATIENT_EID = " + iEntityId;
                    using (DbReader objReader = DbFactory.GetDbReader(Claimant.Context.DbConn.ConnectionString, sSQL))
                    {
                        if (objReader.Read())
                        {
                            iPatientId = Conversion.ConvertObjToInt(objReader.GetValue(0), base.ClientId);
                        }
                    }

                    using (PiPatient objPiPatient = (PiPatient)Claimant.Context.Factory.GetDataModelObject("PiPatient", false))
                    {
                        objPiPatient.EventId = iEventId;
                        objPiPatient.PiEid = iEntityId;
                        objPiPatient.PatientId = iPatientId;
                        objPiPatient.PiTypeCode = Cache.GetCodeId("P", "PERSON_INV_TYPE");
                        objPiPatient.PolicyUnitRowId = 0;

                        if (Claimant.Context.InternalSettings.SysSettings.UseEntityRole)
                        {
                            objPiPatient.RoleTableId = Cache.GetTableId(Globalization.IndividualGlossaryTableNames.PATIENTS.ToString());
                        }
                        objPiPatient.ParentTableName = EventTable;
                        objPiPatient.ParentRowId = iEventId;

                        objPiPatient.Save();
                    }
                    break;
                case "MEDICAL_STAFF":
                    CreatePersonInvolvedEntities(iEntityId, "MED", iEventId);
                    break;
                case "PHYSICIANS":
                    CreatePersonInvolvedEntities(iEntityId, "PHYS", iEventId);
                    break;
                case "WITNESS":
                    CreatePersonInvolvedEntities(iEntityId, "W", iEventId);
                    break;
                case "DRIVERS":
                    CreatePersonInvolvedEntities(iEntityId, "D", iEventId);
                    break;
                default:
                    CreatePersonInvolvedEntities(iEntityId, "O", iEventId);
                    break;
            }
        }

        private void CreatePersonInvolvedEntities(int iEntityId, string sPiType, int iEventId)
        {
            PersonInvolved objPersonInvloved;
            int iPiRowId = 0;
            objPersonInvloved = (PersonInvolved)Claimant.Context.Factory.GetDataModelObject("PersonInvolved", false);
            objPersonInvloved.PiEid = iEntityId;

            if (sPiType.Trim().ToUpper() == "D" && iPiRowId == 0)
            {
                string sSQL = "SELECT DRIVER_ROW_ID, DRV_LIC_STATE_CODE FROM DRIVER WHERE DRIVER_EID = " + iEntityId;
                using DbReader objReader = DbFactory.GetDbReader(Claimant.Context.DbConn.ConnectionString, sSQL);
                if (objReader.Read())
                {
                    int iDriverRowId = Conversion.ConvertObjToInt(objReader.GetValue(0), base.ClientId);
                    objPersonInvloved.DriverRowId = iDriverRowId;
                    objPersonInvloved.DrivlicState = Conversion.ConvertObjToInt(objReader.GetValue(1), base.ClientId);
                }
            }

            objPersonInvloved.EventId = iEventId;
            objPersonInvloved.PiTypeCode = Cache.GetCodeId(sPiType, "PERSON_INV_TYPE");
            objPersonInvloved.PolicyUnitRowId = 0;

            if (Claimant.Context.InternalSettings.SysSettings.UseEntityRole)
            {
                objPersonInvloved.RoleTableId = sPiType switch
                {
                    "MED" => Cache.GetTableId(Globalization.IndividualGlossaryTableNames.MEDICAL_STAFF.ToString()),
                    "PHYS" => Cache.GetTableId(Globalization.IndividualGlossaryTableNames.PHYSICIANS.ToString()),
                    "W" => Cache.GetTableId(Globalization.IndividualGlossaryTableNames.WITNESS.ToString()),
                    "D" => Cache.GetTableId(Globalization.IndividualGlossaryTableNames.DRIVERS.ToString()),
                    _ => Cache.GetTableId(Globalization.IndividualGlossaryTableNames.CLAIMANTS.ToString()),
                };
            }
            objPersonInvloved.ParentTableName = "EVENT";
            objPersonInvloved.ParentRowId = iEventId;
            objPersonInvloved.Save();
            objPersonInvloved.Dispose();
        }

        /// <summary>
        /// Afters the save.
        /// </summary>
        public override void AfterSave()
        {
            base.AfterSave();
            Claimant claimant = (Claimant)this.m_objData;
            bool bIsNotPresent = true;
            Claim objClaim = (Claim)claimant.Context.Factory.GetDataModelObject("Claim", false);
            objClaim.MoveTo(this.m_ParentId);
            string sSql = "SELECT PI_ROW_ID FROM PERSON_INVOLVED WHERE PI_EID = " + claimant.ClaimantEid.ToString() + " AND PARENT_TABLE_NAME= 'EVENT' AND   PARENT_ROW_ID =" + objClaim.EventId.ToString(); // pgupta215 Jira 11736 
            using (DbReader objReaderPI = claimant.Context.DbConn.ExecuteReader(sSql))
            {
                if (objReaderPI.Read())
                    bIsNotPresent = false;
            }

            bool bIsSetting = true;
            sSql = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='ADD_CLAIMANT_PI'";
            using (DbReader objReaderPISetting = claimant.Context.DbConn.ExecuteReader(sSql))
            {
                if (objReaderPISetting.Read())
                    bIsSetting = (objReaderPISetting.GetString(0).Equals("-1"));
            }
            if (bIsNotPresent && bIsSetting)
            {
                string sTableName = claimant.Context.LocalCache.GetTableName(claimant.ClaimantEntity.EntityTableId);
                sTableName = sTableName switch
                {
                    "EMPLOYEES" => sTableName,
                    "MED" => "MEDICAL_STAFF",
                    "PATIENTS" => sTableName,
                    "PHYSICIAN" => "PHYSICIANS",
                    "WITNESS" => sTableName,
                    "DRIVERS" => sTableName,
                    _ => "O",
                };
                CreateSubTypeEntity(claimant.ClaimantEid, sTableName, objClaim.EventId);
            }
        }


        public override void BeforeDelete(ref bool Cancel)
        {

            int iReservesCount = Claimant.Context.DbConnLookup.ExecuteInt(string.Format("SELECT COUNT (*) FROM RESERVE_CURRENT WHERE CLAIM_ID={0} AND CLAIMANT_EID={1}",
                this.Claimant.ClaimId, Claimant.ClaimantEid));
            if (iReservesCount > 0)
            {
                Errors.Add(new Exception(Globalization.GetString("Claimant.AssociatedReserve.Error", base.ClientId)), BusinessAdaptorErrorType.Error);
                Cancel = true;
            }


            base.BeforeDelete(ref Cancel);

        }
    }
}
