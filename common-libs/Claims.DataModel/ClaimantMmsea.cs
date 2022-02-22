using Claims.Common;

namespace Claims.DataModel
{
    [Claims.DataModel.Summary("CLAIMANT_MMSEA", "CLAIMANT_ROW_ID")]
    public class ClaimantMmsea : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                        {"ClaimantRowID", "CLAIMANT_ROW_ID"},
                        {"IsBenificaryCode", "MMSEA_BENEFIY_CODE"},
                        {"IsPaymentNonMedical","MMSEA_NON_MED_CODE"},
                        {"ConfirmedDate", "MMSEA_CONFIRM_DATE"} ,
                        {"IDType", "MMSEA_ID_TYPE"},
                        {"HealthClaimNumber", "MMSEA_HICN_TEXT"},
                        {"ICDEventCode", "ICD_EVENT_CODE"},
                        {"ProductLiabilityCode","MMSEA_PRO_LIY_CODE"},
                        {"ProductGenericName","MMSEA_PRO_GEN_TEXT"},
                        {"ProductBrandName","MMSEA_PRO_BRD_TEXT"},
                        {"ProductManufacturer", "MMSEA_PRO_MAN_TEXT"},
                        {"ProductHarmText", "MMSEA_PRO_ALL_TEXT"},
                        {"ResponsiblityForMedicalsCode", "MMSEA_ORM_CODE"},
                        {"ResponsibilityTerminationDate", "MMSEA_ORM_DATE"},
                        {"FirstExtractDate","MMSEA_FRT_EXT_DATE"},
                        {"LastExtractDate","MMSEA_LST_EXT_DATE"},
                        {"MMSEAEditedFlag","MMSEA_EDITED_FLAG"},
                        {"MSPEffectiveDate","MMSEA_MSP_EFF_DATE"},
                        {"MSPTerminationDate", "MMSEA_MSP_TER_DATE"},
                        {"MSPTypeIndicator", "MMSEA_MSP_TYP_CODE"},
                        {"DispositionCode", "MMSEA_MSP_DIS_CODE"},
                        {"AddedByUser","ADDED_BY_USER"},
                        {"DttmRcdAdded", "DTTM_RCD_ADDED"},
                        {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
                        {"UpdatedByUser","UPDATED_BY_USER"},
                        {"DelMDCRERCDFlag","DEL_MDCRE_RCD_FLAG"},
                        {"DelMDCRERCDDate","DEL_MDCRE_RCD_DATE"},
                        {"NoFaultIndicator","NO_FAULT_INDICATOR"},
                        {"NoFaultInsuranceLimit","NO_FAULT_INSURANCE_LIMIT"},
                        {"NoFaultExhaustDate","NO_FAULT_EXHAUST_DATE"},
                        {"ClaimantRepresentativeCode","MMSEA_CLMT_REP_CODE"},
                        {"ICD10EventCode", "ICD10_EVENT_CODE"}, //prashbiharis MITS 32423 ICD-10 changes
                        {"ClaimantRepresentativeEID","MMSEA_CLMT_REP_EID"}
                        };//Added by Amitosh for Mits 24380 (03/16/2011)
                          //Added by Kiran for Mits 24985(02/22/2013)
                          //Added by asingh263 for mits 32440




        public int ClaimantRowID { get { return GetFieldInt("CLAIMANT_ROW_ID"); } set { SetField("CLAIMANT_ROW_ID", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "YES_NO")]
        public int IsPaymentNonMedical { get { return GetFieldInt("MMSEA_NON_MED_CODE"); } set { SetField("MMSEA_NON_MED_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "YES_NO")]
        public int IsBenificaryCode { get { return GetFieldInt("MMSEA_BENEFIY_CODE"); } set { SetField("MMSEA_BENEFIY_CODE", value); } }
        public string ConfirmedDate { get { return GetFieldString("MMSEA_CONFIRM_DATE"); } set { SetField("MMSEA_CONFIRM_DATE", Conversion.GetDate(value)); } }
        public int IDType { get { return GetFieldInt("MMSEA_ID_TYPE"); } set { SetField("MMSEA_ID_TYPE", value); } }
        public string HealthClaimNumber { get { return GetFieldString("MMSEA_HICN_TEXT"); } set { SetField("MMSEA_HICN_TEXT", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "CDC_EVENT_CODE")]
        public int ICDEventCode { get { return GetFieldInt("ICD_EVENT_CODE"); } set { SetField("ICD_EVENT_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "MMSEA_PRO_LIA_CODE")]
        public int ProductLiabilityCode { get { return GetFieldInt("MMSEA_PRO_LIY_CODE"); } set { SetField("MMSEA_PRO_LIY_CODE", value); } }
        public string ProductGenericName { get { return GetFieldString("MMSEA_PRO_GEN_TEXT"); } set { SetField("MMSEA_PRO_GEN_TEXT", value); } }
        public string ProductBrandName { get { return GetFieldString("MMSEA_PRO_BRD_TEXT"); } set { SetField("MMSEA_PRO_BRD_TEXT", value); } }
        public string ProductManufacturer { get { return GetFieldString("MMSEA_PRO_MAN_TEXT"); } set { SetField("MMSEA_PRO_MAN_TEXT", value); } }
        public string ProductHarmText { get { return GetFieldString("MMSEA_PRO_ALL_TEXT"); } set { SetField("MMSEA_PRO_ALL_TEXT", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "YES_NO")]
        public int ResponsiblityForMedicalsCode { get { return GetFieldInt("MMSEA_ORM_CODE"); } set { SetField("MMSEA_ORM_CODE", value); } }
        public string ResponsibilityTerminationDate { get { return GetFieldString("MMSEA_ORM_DATE"); } set { SetField("MMSEA_ORM_DATE", Conversion.GetDate(value)); } }
        public string FirstExtractDate { get { return GetFieldString("MMSEA_FRT_EXT_DATE"); } set { SetField("MMSEA_FRT_EXT_DATE", Conversion.GetDate(value)); } }
        public string LastExtractDate { get { return GetFieldString("MMSEA_LST_EXT_DATE"); } set { SetField("MMSEA_LST_EXT_DATE", Conversion.GetDate(value)); } }
        public int MMSEAEditedFlag { get { return GetFieldInt("MMSEA_EDITED_FLAG"); } set { SetField("MMSEA_EDITED_FLAG", value); } }
        public string MSPEffectiveDate { get { return GetFieldString("MMSEA_MSP_EFF_DATE"); } set { SetField("MMSEA_MSP_EFF_DATE", Conversion.GetDate(value)); } }
        public string MSPTerminationDate { get { return GetFieldString("MMSEA_MSP_TER_DATE"); } set { SetField("MMSEA_MSP_TER_DATE", Conversion.GetDate(value)); } }
        [ExtendedTypeAttribute(RMExtType.Code, "")]
        public int MSPTypeIndicator { get { return GetFieldInt("MMSEA_MSP_TYP_CODE"); } set { SetField("MMSEA_MSP_TYP_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "")]
        public int DispositionCode { get { return GetFieldInt("MMSEA_MSP_DIS_CODE"); } set { SetField("MMSEA_MSP_DIS_CODE", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public int DelMDCRERCDFlag { get { return GetFieldInt("DEL_MDCRE_RCD_FLAG"); } set { SetField("DEL_MDCRE_RCD_FLAG", value); } }
        public string DelMDCRERCDDate { get { return GetFieldString("DEL_MDCRE_RCD_DATE"); } set { SetField("DEL_MDCRE_RCD_DATE", value); } }
        //Added by Amitosh for Mits 24380 (03/16/2011)
        [ExtendedTypeAttribute(RMExtType.Code, "YES_NO")]
        public int NoFaultIndicator { get { return GetFieldInt("NO_FAULT_INDICATOR"); } set { SetField("NO_FAULT_INDICATOR", value); } }
        public double NoFaultInsuranceLimit { get { return GetFieldDouble("NO_FAULT_INSURANCE_LIMIT"); } set { SetField("NO_FAULT_INSURANCE_LIMIT", value); } }
        public string NoFaultExhaustDate { get { return GetFieldString("NO_FAULT_EXHAUST_DATE"); } set { SetField("NO_FAULT_EXHAUST_DATE", Conversion.GetDate(value)); } }
        //end Amitosh
        //Added by Kiran for Mits 24985(02/22/2013)
        [ExtendedTypeAttribute(RMExtType.Code, "MMSEA_CLPYREP_CODE")]
        public int ClaimantRepresentativeCode { get { return GetFieldInt("MMSEA_CLMT_REP_CODE"); } set { SetField("MMSEA_CLMT_REP_CODE", value); } }
        //end Kiran
        [ExtendedTypeAttribute(RMExtType.Code, "CDC_ICD10_EVENT_CODE")]
        public int ICD10EventCode { get { return GetFieldInt("ICD10_EVENT_CODE"); } set { SetField("ICD10_EVENT_CODE", value); } } //prashbiharis MITS 32423 ICD-10 changes
        //Added by asingh263 for mits 32440
        [ExtendedTypeAttribute(RMExtType.Entity, "")]
        public int ClaimantRepresentativeEID { get { return GetFieldInt("MMSEA_CLMT_REP_EID"); } set { SetField("MMSEA_CLMT_REP_EID", value); } }


        //end
        #endregion


        #region Child Implementation

        private readonly string[,] sChildren = {{"ClaimantMMSEAXPartyList","ClaimantMMSEAXPartyList"},
                                          {"ClmtMmseaTpocList","ClmtMmseaTpocList"},
                                          {"ICD9DiagnosisList","DataSimpleList"},
                                          {"ICD10DiagnosisList","DataSimpleList"}
                                      };



        override internal void OnChildInit(string childName, string childType)
        {
            //Do default per-child processing.
            base.OnChildInit(childName, childType);
            object obj = base.m_Children[childName];
            switch (childType)
            {
                case "DataSimpleList":
                    DataSimpleList objList = obj as DataSimpleList;
                    switch (childName)
                    {
                        case "ICD9DiagnosisList":
                            objList.Initialize("CDC_ICD_DIGNS_CODE", "CT_MMS_X_DIAGNOSIS", "CLAIMANT_ROW_ID");
                            break;
                        case "ICD10DiagnosisList":
                            objList.Initialize("CDC_ICD_DIGNS_CODE", "CT_MMS_X_DIAGNOSIS_ICD10", "CLAIMANT_ROW_ID");
                            break;
                    }
                    break;
            }
        }
        public override bool IsNew
        {
            // If the ClaimantMMSEA object is intialized, then we will always get the KeyFieldValue > 0 even if it is a new object because ClaimantMMSEA does not have a primary key of its own.
            // It uses the ClaimantRowID as primary key. So even if there is no record in DB, IsNew is false for a new record
            get
            {
                if (this.KeyFieldValue <= 0)
                    return true;
                else
                {
                    if (this.Context.DbConnLookup.ExecuteInt(string.Format("SELECT CLAIMANT_ROW_ID FROM CLAIMANT_MMSEA WHERE CLAIMANT_ROW_ID = {0}", this.KeyFieldValue)) > 0)
                        return false;
                    else
                        return true;
                }
            }
        }
        // We do have to build the unique Id again. As this table we do not have a primary key of its own. Claimant Row Id is passed from previous screen and is used as its primary key
        protected override void OnBuildNewUniqueId()
        {
            // Don't do anything.
        }
        internal override void OnChildItemAdded(string childName, IDataModel itemValue)
        {
            switch (childName)
            {

                case "ClaimantMMSEAXPartyList":
                    itemValue.Parent = this;
                    (itemValue as ClaimantMmseaXParty).ClaimantRowID = this.ClaimantRowID;
                    break;
                case "ClmtMmseaTpocList":
                    itemValue.Parent = this;
                    (itemValue as ClmtMmseaTpoc).ClaimantRowID = this.ClaimantRowID;
                    break;
            }

            base.OnChildItemAdded(childName, itemValue);
        }
        #endregion
        internal ClaimantMmsea(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        public ClaimantMmseaXPartyList ClaimantMMSEAXPartyList
        {
            get
            {
                ClaimantMmseaXPartyList objList = base.m_Children["ClaimantMMSEAXPartyList"] as ClaimantMmseaXPartyList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = this.KeyFieldName + "=" + this.KeyFieldValue;
                return objList;
            }
        }

        public ClmtMmseaTpocList ClmtMmseaTpocList
        {
            get
            {
                ClmtMmseaTpocList objList = base.m_Children["ClmtMmseaTpocList"] as ClmtMmseaTpocList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = this.KeyFieldName + "=" + this.KeyFieldValue;
                return objList;
            }
        }

        [ExtendedTypeAttribute(RMExtType.CodeList, "CDC_DIAGNOSIS_CODE")]
        public DataSimpleList ICD9DiagnosisList
        {
            get
            {
                DataSimpleList objList = base.m_Children["ICD9DiagnosisList"] as DataSimpleList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.LoadSimpleList(KeyFieldValue);
                return objList;

            }
        }

        [ExtendedTypeAttribute(RMExtType.CodeList, "CDC_ICD10_Diagnosis_Code")]
        public DataSimpleList ICD10DiagnosisList
        {
            get
            {
                DataSimpleList objList = base.m_Children["ICD10DiagnosisList"] as DataSimpleList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.LoadSimpleList(KeyFieldValue);
                return objList;
            }
        }

        internal override void OnChildPostSave(string childName, IDataModel childValue, bool isNew)
        {
            switch (childName)
            {
                case "ICD9DiagnosisList":
                case "ICD10DiagnosisList":
                    if (isNew)
                        (childValue as DataSimpleList).SetKeyValue(this.ClaimantRowID);
                    (childValue as DataSimpleList).SaveSimpleList();
                    break;
            }
            base.OnChildPostSave(childName, childValue, isNew);
        }

        #region Supplemental Fields Exposed

        //Supplementals are implemented in the base class but not exposed externally.
        //This allows the derived class to control whether the object appears to have
        //supplementals or not. 
        //Entity exposes Supplementals.
        public new Supplementals Supplementals
        {
            get
            {
                return base.Supplementals;
            }
        }
        #endregion
        new private void Initialize()
        {
            this.m_sTableName = "CLAIMANT_MMSEA";
            this.KeyFieldName = "CLAIMANT_ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            base.InitChildren(sChildren);
            this.m_sParentClassName = "Claimant";
            base.Initialize();
        }
    }
}
