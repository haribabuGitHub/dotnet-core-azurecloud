using Claims.Common;

namespace Claims.DataModel
{
    /// <summary>
    /// Summary of Demand Class.
    /// </summary>
    [Claims.DataModel.Summary("OHM_EMP_DRUG_ALCL_TESTING", "OHM_DRUG_ALCL_ROW_ID")]
    public class Alcohol : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"EmpEid", "EMP_EID"},
                                                        {"AlcoholRowId", "OHM_DRUG_ALCL_ROW_ID"},
                                                        {"ParentId", "PI_ROW_ID"},
                                                        {"ClaimId", "CLAIM_ID"},
                                                        {"MedicalManagementRowId", "OHM_ENC_ROW_ID"},
                                                        {"AlcoholDate", "DRG_ALCL_DATE"},
                                                        {"AlcoholTime", "DRG_ALCL_TIME"},
                                                        {"TestReasonCode", "DRG_ALCL_TEST_REASN_CODE"},
                                                        {"DeniedPositionFlag", "DRG_ALCL_DEN_POS_FLAG"},
                                                        {"RefusedTestFlag","DRG_ALCL_REF_TEST_FLAG"},
                                                        {"AlcoholLevel","DRG_ALCL_LEVEL_TEXT"},
                                                        {"ShyLungFlag","DRG_ALCL_SHYLUNG_FLAG"},
                                                        {"DispositionCode","DRG_ALCL_DISP_CODE"},
                                                        {"ResultVerifiedFlag","DRG_ALCL_RES_VER_FLAG"},
                                                        {"TechnicianCode","DRG_ALCL_TECH_CODE"},
                                                        {"Minute15WaitFlag","DRG_ALCL_15MINWAIT_FLAG"},
                                                        {"BAT_STTCode","DRG_ALCL_BATSTT_CODE"},
                                                        {"ConfirmationTestFlag","DRG_ALCL_CONF_TEST_FLAG"},
                                                        {"TechCompanyCode","DRG_ALCL_TECHCOMP_CODE"},
                                                        {"ResultCancelledFlag","DRG_ALCL_RES_CANC_FLAG"},
                                                        {"DeviceCode","DRG_ALCL_DEV_CODE"},
                                                        {"LotNumber","DRG_ALCL_LOT_TEXT"},
                                                        {"ExpireDate","DRG_ALCL_EXP_DATE"},
                                                        {"ExpireTime","DRG_ALCL_EXP_TIME"},
                                                        {"TestNumber","DRG_ALCL_TEST_NUM"},
                                                        {"ShiftCode","DRG_ALCLSHIFT_CODE"},
                                                        {"Comments","DRG_ALCL_COMMENT_MEMO"},
                                                        {"Comments_HTMLComments","DRG_ALCL_COMMENT_MEMO_HTML"},
                                                        {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                                        {"AddedByUser","ADDED_BY_USER"},
                                                        {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
                                                        {"UpdatedByUser","UPDATED_BY_USER"},
                                                        {"DeleteFlag","DELETE_FLAG"}
        };

        public int EmpEid { get { return GetFieldInt("EMP_EID"); } set { SetField("EMP_EID", value); } }
        public int AlcoholRowId { get { return GetFieldInt("OHM_DRUG_ALCL_ROW_ID"); } set { SetField("OHM_DRUG_ALCL_ROW_ID", value); } }
        public int ParentId { get { return GetFieldInt("PI_ROW_ID"); } set { SetField("PI_ROW_ID", value); } }
        public int ClaimId { get { return GetFieldInt("CLAIM_ID"); } set { SetField("CLAIM_ID", value); } }
        public int MedicalManagementRowId { get { return GetFieldInt("OHM_ENC_ROW_ID"); } set { SetField("OHM_ENC_ROW_ID", value); } }

        public string AlcoholDate { get { return GetFieldString("DRG_ALCL_DATE"); } set { SetField("DRG_ALCL_DATE", Conversion.GetDate(value)); } }
        public string AlcoholTime { get { return GetFieldString("DRG_ALCL_TIME"); } set { SetField("DRG_ALCL_TIME", Conversion.GetTime(value)); } }
        [ExtendedTypeAttribute(RMExtType.Code, "DRUG_REASON")]
        public int TestReasonCode { get { return GetFieldInt("DRG_ALCL_TEST_REASN_CODE"); } set { SetField("DRG_ALCL_TEST_REASN_CODE", value); } }
        public bool DeniedPositionFlag { get { return GetFieldBool("DRG_ALCL_DEN_POS_FLAG"); } set { SetField("DRG_ALCL_DEN_POS_FLAG", value); } }
        
        public bool RefusedTestFlag { get { return GetFieldBool("DRG_ALCL_REF_TEST_FLAG"); } set { SetField("DRG_ALCL_REF_TEST_FLAG", value); } }
        public string AlcoholLevel { get { return GetFieldString("DRG_ALCL_LEVEL_TEXT"); } set { SetField("DRG_ALCL_LEVEL_TEXT", value); } }
        public bool ShyLungFlag { get { return GetFieldBool("DRG_ALCL_SHYLUNG_FLAG"); } set { SetField("DRG_ALCL_SHYLUNG_FLAG", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "DRUG_DISPOSITION")]
        public int DispositionCode { get { return GetFieldInt("DRG_ALCL_DISP_CODE"); } set { SetField("DRG_ALCL_DISP_CODE", value); } }
        public bool ResultVerifiedFlag { get { return GetFieldBool("DRG_ALCL_RES_VER_FLAG"); } set { SetField("DRG_ALCL_RES_VER_FLAG", value); } }

        [ExtendedTypeAttribute(RMExtType.Code, "DRUG_TEST_EXAMINER")]
        public int TechnicianCode { get { return GetFieldInt("DRG_ALCL_TECH_CODE"); } set { SetField("DRG_ALCL_TECH_CODE", value); } }
        public bool Minute15WaitFlag { get { return GetFieldBool("DRG_ALCL_15MINWAIT_FLAG"); } set { SetField("DRG_ALCL_15MINWAIT_FLAG", value); } }
        public int BAT_STTCode { get { return GetFieldInt("DRG_ALCL_BATSTT_CODE"); } set { SetField("DRG_ALCL_BATSTT_CODE", value); } }
        public bool ConfirmationTestFlag { get { return GetFieldBool("DRG_ALCL_CONF_TEST_FLAG"); } set { SetField("DRG_ALCL_CONF_TEST_FLAG", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "DRUG_TEST_EXAMINER")]
        public int TechCompanyCode { get { return GetFieldInt("DRG_ALCL_TECHCOMP_CODE"); } set { SetField("DRG_ALCL_TECHCOMP_CODE", value); } }

        public bool ResultCancelledFlag { get { return GetFieldBool("DRG_ALCL_RES_CANC_FLAG"); } set { SetField("DRG_ALCL_RES_CANC_FLAG", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "ALCOHOL_TESTING_DEVICES")]
        public int DeviceCode { get { return GetFieldInt("DRG_ALCL_DEV_CODE"); } set { SetField("DRG_ALCL_DEV_CODE", value); } }
        public string LotNumber { get { return GetFieldString("DRG_ALCL_LOT_TEXT"); } set { SetField("DRG_ALCL_LOT_TEXT", value); } }
        public string ExpireDate { get { return GetFieldString("DRG_ALCL_EXP_DATE"); } set { SetField("DRG_ALCL_EXP_DATE", Conversion.GetDate(value)); } }
        public string ExpireTime { get { return GetFieldString("DRG_ALCL_EXP_TIME"); } set { SetField("DRG_ALCL_EXP_TIME", Conversion.GetTime(value)); } }

        public string TestNumber { get { return GetFieldString("DRG_ALCL_TEST_NUM"); } set { SetField("DRG_ALCL_TEST_NUM", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "SHIFT")]
        public int ShiftCode { get { return GetFieldInt("DRG_ALCLSHIFT_CODE"); } set { SetField("DRG_ALCLSHIFT_CODE", value); } }
        public string Comments { get { return GetFieldString("DRG_ALCL_COMMENT_MEMO"); } set { SetField("DRG_ALCL_COMMENT_MEMO", value); } }
        public string Comments_HTMLComments { get { return GetFieldString("DRG_ALCL_COMMENT_MEMO_HTML"); } set { SetField("DRG_ALCL_COMMENT_MEMO_HTML", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }

        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public bool DeleteFlag { get { return GetFieldBool("DELETE_FLAG"); } set { SetField("DELETE_FLAG", value); } }

        #endregion

        #region Child Implementation

        #endregion
        internal Alcohol(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }
        new private void Initialize()
        {
            this.m_sTableName = "OHM_EMP_DRUG_ALCL_TESTING";
            this.KeyFieldName = "OHM_DRUG_ALCL_ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            base.Initialize();
        }
        #region Supplemental Fields Exposed
        public new Supplementals Supplementals
        {
            get
            {
                return base.Supplementals;
            }
        }
        #endregion
    }  
}