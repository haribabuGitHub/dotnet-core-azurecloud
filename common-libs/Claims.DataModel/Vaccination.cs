namespace Claims.DataModel
{
    using Claims.Common;

    [Claims.DataModel.Summary("OHM_EMP_VACCINATION", "OHM_VACCINE_ROW_ID")]
    public class Vaccination : DataObject
    {
        #region Database  Field List
        private readonly string[,] sFields = {
                                       {"VaccineRowId","OHM_VACCINE_ROW_ID"},
                                       {"MedicalManagementRowId","OHM_ENC_ROW_ID"},
                                       {"EmpEid","EMP_EID"},
                                       {"PiRowId","PI_ROW_ID"},
                                       {"ClaimId","CLAIM_ID"},
                                       {"VaccineDate","VACCINE_DATE"},
                                       {"VaccineExpDate","VACCINE_EXP_DATE"},
                                       {"VaccineTypeCode","VACCINE_TYPE_CODE"},
                                       {"VaccineCostAmt","VACCINE_COST_AMT"},
                                       {"VaccineManufCode","VACCINE_MANUF_CODE"},
                                       {"VaccineDoseText","VACCINE_DOSE_TEXT"},
                                       {"VaccineLotnumText","VACCINE_LOTNUM_TEXT"},
                                       {"VaccineVisgivenDate","VACCINE_VISGIVEN_DATE"},
                                       {"VaccineStatusCode","VACCINE_STATUS_CODE"},
                                       {"VaccineVispubDate","VACCINE_VISPUB_DATE"},
                                       {"VaccineGivenbyCode","VACCINE_GIVENBY_CODE"},
                                       {"VaccineSiteText","VACCINE_SITE_TEXT"},
                                       {"VaccineCommentMemo","VACCINE_COMMENT_MEMO"},
                                       {"VaccineCommentMemo_HTMLComments","VACCINE_COMMENT_MEMO_HTMLCOMM"},
                                       {"VaccineBoostersFlag","VACCINE_BOOSTERS_FLAG"},
                                       {"DttmRcdAdded", "DTTM_RCD_ADDED"},
                                       {"AddedByUser", "ADDED_BY_USER"},
                                       {"DttmRcdLastUpd", "DTTM_RCD_LAST_UPD"},
                                       {"UpdatedByUser", "UPDATED_BY_USER"},
                                       {"DeleteFlag","DELETE_FLAG"}
                                    };
        public int VaccineRowId { get { return GetFieldInt("OHM_VACCINE_ROW_ID"); } set { SetField("OHM_VACCINE_ROW_ID", value); } }
        public int MedicalManagementRowId { get { return GetFieldInt("OHM_ENC_ROW_ID"); } set { SetField("OHM_ENC_ROW_ID", value); } }
        public int EmpEid { get { return GetFieldInt("EMP_EID"); } set { SetField("EMP_EID", value); } }
        public int PiRowId { get { return GetFieldInt("PI_ROW_ID"); } set { SetField("PI_ROW_ID", value); } }
        public int ClaimId { get { return GetFieldInt("CLAIM_ID"); } set { SetField("CLAIM_ID", value); } }

        public string VaccineDate { get { return GetFieldString("VACCINE_DATE"); } set { SetField("VACCINE_DATE", Conversion.GetDate(value)); } }

        public string VaccineExpDate { get { return GetFieldString("VACCINE_EXP_DATE"); } set { SetField("VACCINE_EXP_DATE", Conversion.GetDate(value)); } }


        [ExtendedType(RMExtType.Code, "IMMUNIZATION_TYPE")]
        public int VaccineTypeCode { get { return GetFieldInt("VACCINE_TYPE_CODE"); } set { SetField("VACCINE_TYPE_CODE", value); } }
        public double VaccineCostAmt { get { return GetFieldDouble("VACCINE_COST_AMT"); } set { SetField("VACCINE_COST_AMT", value); } }
        [ExtendedType(RMExtType.Code, "VACCINE_MANUFACTUER")]
        public int VaccineManufCode { get { return GetFieldInt("VACCINE_MANUF_CODE"); } set { SetField("VACCINE_MANUF_CODE", value); } }
        public string VaccineDoseText { get { return GetFieldString("VACCINE_DOSE_TEXT"); } set { SetField("VACCINE_DOSE_TEXT", value); } }
        public string VaccineLotnumText { get { return GetFieldString("VACCINE_LOTNUM_TEXT"); } set { SetField("VACCINE_LOTNUM_TEXT", value); } }
        public string VaccineVisgivenDate { get { return GetFieldString("VACCINE_VISGIVEN_DATE"); } set { SetField("VACCINE_VISGIVEN_DATE", Conversion.GetDate(value)); } }
        [ExtendedType(RMExtType.Code, "IMMUNIZATION")]
        public int VaccineStatusCode { get { return GetFieldInt("VACCINE_STATUS_CODE"); } set { SetField("VACCINE_STATUS_CODE", value); } }
        public string VaccineVispubDate { get { return GetFieldString("VACCINE_VISPUB_DATE"); } set { SetField("VACCINE_VISPUB_DATE", Conversion.GetDate(value)); } }
        [ExtendedType(RMExtType.Code, "IMMUNIZATION_EXAMINER")]
        public int VaccineGivenbyCode { get { return GetFieldInt("VACCINE_GIVENBY_CODE"); } set { SetField("VACCINE_GIVENBY_CODE", value); } }
        public string VaccineSiteText { get { return GetFieldString("VACCINE_SITE_TEXT"); } set { SetField("VACCINE_SITE_TEXT", value); } }
        public string VaccineCommentMemo { get { return GetFieldString("VACCINE_COMMENT_MEMO"); } set { SetField("VACCINE_COMMENT_MEMO", value); } }
        public string VaccineCommentMemo_HTMLComments { get { return GetFieldString("VACCINE_COMMENT_MEMO_HTMLCOMM"); } set { SetField("VACCINE_COMMENT_MEMO_HTMLCOMM", value); } }
        public bool VaccineBoostersFlag { get { return GetFieldBool("VACCINE_BOOSTERS_FLAG"); } set { SetField("VACCINE_BOOSTERS_FLAG", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public bool DeleteFlag { get { return GetFieldBool("DELETE_FLAG"); } set { SetField("DELETE_FLAG", value); } }
        #endregion

        internal Vaccination(bool isLocked, Context context)
           : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "OHM_EMP_VACCINATION";
            this.KeyFieldName = "OHM_VACCINE_ROW_ID";
            this.m_sFilterClause = "";

            base.InitFields(sFields);
            base.Initialize();
        }

        internal override string OnBuildDeleteSQL()
        {
            return string.Format("UPDATE OHM_EMP_VACCINATION SET DELETE_FLAG = -1, DTTM_RCD_LAST_UPD= '{0}', UPDATED_BY_USER='{1}' WHERE OHM_ENC_ROW_ID = {2}", Common.Conversion.ToDbDateTime(System.DateTime.Now), Context.RMUser.LoginName, MedicalManagementRowId);
        }
    }
}