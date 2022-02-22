using Claims.Common;

namespace Claims.DataModel
{
    /// <summary>   ;
    /// Summary description for DrugTesting.cs.
    /// </summary>
    [Claims.DataModel.Summary("OHM_EMP_DRUG_TESTING", "OHM_DRUG_ROW_ID")]
    public class DrugTesting : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                        {"DrugRowId","OHM_DRUG_ROW_ID"},
                                        {"EmpEid","EMP_EID"},
                                        {"PiRowId","PI_ROW_ID"},
                                        {"ClaimId","CLAIM_ID"},
                                        {"MedicalManagementRowId","OHM_ENC_ROW_ID"},
                                        {"DrgTestDate","DRG_TEST_DATE" },
                                        {"DrgSpecIdText","DRG_SPEC_ID_TEXT" },
                                        {"DrgCocText","DRG_COC_TEXT"},
                                        {"DrgGravityText","DRG_GRAVITY_TEXT" },
                                        {"DrgCreatinineText","DRG_CREATININE_TEXT" },
                                        {"DrgTestTime","DRG_TEST_TIME" },
                                        {"DrgTestPnlCode","DRG_TEST_PNL_CODE" },
                                        {"DrgReasonCode","DRG_REASON_CODE" },
                                        {"DrgLabCode","DRG_LAB_CODE" },
                                        {"DrgActionCode","DRG_ACTION_CODE" },
                                        {"DrgCommentMemo","DRG_COMMENT_MEMO" },
                                        {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                        {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
                                        {"AddedByUser","ADDED_BY_USER"},
                                        {"UpdatedByUser","UPDATED_BY_USER"},
                                        {"DeleteFlag","DELETE_FLAG" },
                                        {"DrgCommentMemo_HTMLComments","DRG_COMMENT_MEMO_HTMLCOMM" }
             };

        public string DrgCommentMemo_HTMLComments { get { return GetFieldString("DRG_COMMENT_MEMO_HTMLCOMM"); } set { SetField("DRG_COMMENT_MEMO_HTMLCOMM", value); } }
        public int DrugRowId { get { return GetFieldInt("OHM_DRUG_ROW_ID"); } set { SetField("OHM_DRUG_ROW_ID", value); } }
        public int EmpEid { get { return GetFieldInt("EMP_EID"); } set { SetField("EMP_EID", value); } }
        public int MedicalManagementRowId { get { return GetFieldInt("OHM_ENC_ROW_ID"); } set { SetField("OHM_ENC_ROW_ID", value); } }
        public int PiRowId { get { return GetFieldInt("PI_ROW_ID"); } set { SetField("PI_ROW_ID", value); } }
        public int ClaimId { get { return GetFieldInt("CLAIM_ID"); } set { SetField("CLAIM_ID", value); } }
        public string DrgTestDate { get { return GetFieldString("DRG_TEST_DATE"); } set { SetField("DRG_TEST_DATE", Conversion.GetDate( value)); } }
        public string DrgSpecIdText { get { return GetFieldString("DRG_SPEC_ID_TEXT"); } set { SetField("DRG_SPEC_ID_TEXT", value); } }
        public string DrgCocText { get { return GetFieldString("DRG_COC_TEXT"); } set { SetField("DRG_COC_TEXT", value); } }
        public string DrgGravityText { get { return GetFieldString("DRG_GRAVITY_TEXT"); } set { SetField("DRG_GRAVITY_TEXT", value); } }
        public string DrgCreatinineText { get { return GetFieldString("DRG_CREATININE_TEXT"); } set { SetField("DRG_CREATININE_TEXT", value); } }
        public string DrgTestTime { get { return GetFieldString("DRG_TEST_TIME"); } set { SetField("DRG_TEST_TIME", Conversion.GetTime( value)); } }
        [ExtendedTypeAttribute(RMExtType.Code, "DRUG_TEST_PANELS")]
        public int DrgTestPnlCode { get { return GetFieldInt("DRG_TEST_PNL_CODE"); } set { SetField("DRG_TEST_PNL_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "DRUG_REASON")]
        public int DrgReasonCode { get { return GetFieldInt("DRG_REASON_CODE"); } set { SetField("DRG_REASON_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "LABORATORY")]
        public int DrgLabCode { get { return GetFieldInt("DRG_LAB_CODE"); } set { SetField("DRG_LAB_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "DRUG_DISPOSITION")]
        public int DrgActionCode { get { return GetFieldInt("DRG_ACTION_CODE"); } set { SetField("DRG_ACTION_CODE", value); } }
        public string DrgCommentMemo { get { return GetFieldString("DRG_COMMENT_MEMO"); } set { SetField("DRG_COMMENT_MEMO", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public bool DeleteFlag { get { return GetFieldBool("DELETE_FLAG"); } set { SetField("DELETE_FLAG", value); } }

        #endregion

        internal DrugTesting(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "OHM_EMP_DRUG_TESTING";
            this.KeyFieldName = "OHM_DRUG_ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            this.m_sParentClassName = "Entity";
            base.Initialize();
        }
    }
}
