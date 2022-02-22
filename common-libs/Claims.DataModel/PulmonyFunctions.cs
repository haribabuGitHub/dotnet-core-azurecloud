namespace Claims.DataModel
{
    using Claims.Common;
    using System.Collections.Generic;

    [Claims.DataModel.Summary("OHM_EMP_PFT", "OHM_PFT_ROW_ID", "PftTestDate")]
    public class PulmonyFunctions : DataObject
    {
        #region Database  Field List
        private readonly string[,] sFields = {
                                        {"OhmPftRowId","OHM_PFT_ROW_ID"},
                                        {"MedicalManagementRowId","OHM_ENC_ROW_ID"},
                                        {"EmpEid","EMP_EID"},
                                        {"PiRowId","PI_ROW_ID"},
                                        {"ClaimId","CLAIM_ID"},
                                        {"PftTestDate","PFT_TEST_DATE"},
                                        {"PftHeight","PFT_HEIGHT"},
                                        {"PftHeightUnit","PFT_HEIGHT_UNIT"},
                                        {"PftTestTime","PFT_TEST_TIME"},
                                        {"PftWeight","PFT_WEIGHT"},
                                        {"PftWeightUnit","PFT_WEIGHT_UNIT"},
                                        {"PftIsbasetestFlag","PFT_ISBASETEST_FLAG"},
                                        {"PftBpLower","PFT_BP_LOWER"},
                                        {"PftBpUpper","PFT_BP_UPPER"},
                                        {"PftBarPressNum","PFT_BAR_PRESS_NUM"},
                                        {"PftTempNum","PFT_TEMP_NUM"},
                                        {"PftTempUnit","PFT_TEMP_UNIT"},
                                        {"PftIssmokeFlag","PFT_ISSMOKE_FLAG"},
                                        {"PftRacecorrFlag","PFT_RACECORR_FLAG"},
                                        {"PftPackperdayNum","PFT_PACKPERDAY_NUM"},
                                        {"PftYrssmokedNum","PFT_YRSSMOKED_NUM"},
                                        {"PftTestTypeCode","PFT_TEST_TYPE_CODE"},
                                        {"PftSpiroSerialCode","PFT_SPIRO_SERIAL_CODE"},
                                        {"PftExaminerCode","PFT_EXAMINER_CODE"},
                                        {"PftPhysText","PFT_PHYS_TEXT"},
                                        {"PftRespOpnCode","PFT_RESP_OPN_CODE"},
                                        {"PftPercUsageText","PFT_PERC_USAGE_TEXT"},
                                        {"PftCommentMemo","PFT_COMMENT_MEMO"},
                                        {"PftCommentMemo_HTMLComments","PFT_COMMENT_MEMO_HTMLCOMMENTS"},
                                        {"PftFvcNum","PFT_FVC_NUM"},
                                        {"PftFev05Num","PFT_FEV05_NUM"},
                                        {"PftFev05byfvcNum","PFT_FEV05BYFVC_NUM"},
                                        {"PftFev1Num","PFT_FEV1_NUM"},
                                        {"PftFev1byfvcNum","PFT_FEV1BYFVC_NUM"},
                                        {"PftFev3Num","PFT_FEV3_NUM"},
                                        {"PftFev3byfvcNum","PFT_FEV3BYFVC_NUM"},
                                        {"PftFef25Num","PFT_FEF25_NUM"},
                                        {"PftFef50Num","PFT_FEF50_NUM"},
                                        {"PftFef75Num","PFT_FEF75_NUM"},
                                        {"PftFef2575Num","PFT_FEF2575_NUM"},
                                        {"PftFef7585Num","PFT_FEF7585_NUM"},
                                        {"PftFef02102Num","PFT_FEF02102_NUM"},
                                        {"PftPefrNum","PFT_PEFR_NUM"},
                                        {"PftMvvNum","PFT_MVV_NUM"},
                                        {"PftPifNum","PFT_PIF_NUM"},
                                        {"PftFif25Num","PFT_FIF25_NUM"},
                                        {"PftFif50Num","PFT_FIF50_NUM"},
                                        {"PftFif75Num","PFT_FIF75_NUM"},
                                        {"PftFif2575Num","PFT_FIF2575_NUM"},
                                        {"DttmRcdAdded", "DTTM_RCD_ADDED"},
                                        {"AddedByUser", "ADDED_BY_USER"},
                                        {"DttmRcdLastUpd", "DTTM_RCD_LAST_UPD"},
                                        {"UpdatedByUser", "UPDATED_BY_USER"},
                                        {"PFTAnlysInterpText","PFT_ANLYS_INTERP_TEXT"},
                                        {"PftAnlysRespiratText","PFT_ANLYS_RESPIRAT_TEXT"},
                                        {"DeleteFlag","DELETE_FLAG"}
                                    };


        public int OhmPftRowId { get { return GetFieldInt("OHM_PFT_ROW_ID"); } set { SetField("OHM_PFT_ROW_ID", value); } }
        public int MedicalManagementRowId { get { return GetFieldInt("OHM_ENC_ROW_ID"); } set { SetField("OHM_ENC_ROW_ID", value); } }
        public int EmpEid { get { return GetFieldInt("EMP_EID"); } set { SetField("EMP_EID", value); } }
        public int PiRowId { get { return GetFieldInt("PI_ROW_ID"); } set { SetField("PI_ROW_ID", value); } }
        public int ClaimId { get { return GetFieldInt("CLAIM_ID"); } set { SetField("CLAIM_ID", value); } }
        public string PftTestDate { get { return GetFieldString("PFT_TEST_DATE"); } set { SetField("PFT_TEST_DATE", Conversion.GetDate(value)); } }
        public double PftHeight { get { return GetFieldDouble("PFT_HEIGHT"); } set { SetField("PFT_HEIGHT", value); } }
        public double PftHeightUnit { get { return GetFieldInt("PFT_HEIGHT_UNIT"); } set { SetField("PFT_HEIGHT_UNIT", value); } }
        public string PftTestTime { get { return GetFieldString("PFT_TEST_TIME"); } set { SetField("PFT_TEST_TIME", Conversion.GetTime(value)); } }
        public double PftWeight { get { return GetFieldDouble("PFT_WEIGHT"); } set { SetField("PFT_WEIGHT", value); } }
        public double PftWeightUnit { get { return GetFieldInt("PFT_WEIGHT_UNIT"); } set { SetField("PFT_WEIGHT_UNIT", value); } }
        public bool PftIsbasetestFlag { get { return GetFieldBool("PFT_ISBASETEST_FLAG"); } set { SetField("PFT_ISBASETEST_FLAG", value); } }
        public double PftBpLower { get { return GetFieldDouble("PFT_BP_LOWER"); } set { SetField("PFT_BP_LOWER", value); } }
        public double PftBpUpper { get { return GetFieldDouble("PFT_BP_UPPER"); } set { SetField("PFT_BP_UPPER", value); } }
        public int PftBarPressNum { get { return GetFieldInt("PFT_BAR_PRESS_NUM"); } set { SetField("PFT_BAR_PRESS_NUM", value); } }
        public double PftTempNum { get { return GetFieldDouble("PFT_TEMP_NUM"); } set { SetField("PFT_TEMP_NUM", value); } }
        public double PftTempUnit { get { return GetFieldInt("PFT_TEMP_UNIT"); } set { SetField("PFT_TEMP_UNIT", value); } }
        public bool PftIssmokeFlag { get { return GetFieldBool("PFT_ISSMOKE_FLAG"); } set { SetField("PFT_ISSMOKE_FLAG", value); } }
        public bool PftRacecorrFlag { get { return GetFieldBool("PFT_RACECORR_FLAG"); } set { SetField("PFT_RACECORR_FLAG", value); } }
        public int PftPackperdayNum { get { return GetFieldInt("PFT_PACKPERDAY_NUM"); } set { SetField("PFT_PACKPERDAY_NUM", value); } }
        public int PftYrssmokedNum { get { return GetFieldInt("PFT_YRSSMOKED_NUM"); } set { SetField("PFT_YRSSMOKED_NUM", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "PULMONARY FUNCTION TEST TYPE")]
        public int PftTestTypeCode { get { return GetFieldInt("PFT_TEST_TYPE_CODE"); } set { SetField("PFT_TEST_TYPE_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "PULMONARY FUNCTION SPIROMETER")]
        public int PftSpiroSerialCode { get { return GetFieldInt("PFT_SPIRO_SERIAL_CODE"); } set { SetField("PFT_SPIRO_SERIAL_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "PULMONARY FUNCTION EXAMINER")]
        public int PftExaminerCode { get { return GetFieldInt("PFT_EXAMINER_CODE"); } set { SetField("PFT_EXAMINER_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "RESPIRATOR OPINION")]
        public int PftRespOpnCode { get { return GetFieldInt("PFT_RESP_OPN_CODE"); } set { SetField("PFT_RESP_OPN_CODE", value); } }
        public string PftPhysText { get { return GetFieldString("PFT_PHYS_TEXT"); } set { SetField("PFT_PHYS_TEXT", value); } }
        public string PftPercUsageText { get { return GetFieldString("PFT_PERC_USAGE_TEXT"); } set { SetField("PFT_PERC_USAGE_TEXT", value); } }
        public string PftCommentMemo { get { return GetFieldString("PFT_COMMENT_MEMO"); } set { SetField("PFT_COMMENT_MEMO", value); } }
        public string PftCommentMemo_HTMLComments { get { return GetFieldString("PFT_COMMENT_MEMO_HTMLCOMMENTS"); } set { SetField("PFT_COMMENT_MEMO_HTMLCOMMENTS", value); } }
        public double PftFvcNum { get { return GetFieldDouble("PFT_FVC_NUM"); } set { SetField("PFT_FVC_NUM", value); } }
        public double PftFev05Num { get { return GetFieldDouble("PFT_FEV05_NUM"); } set { SetField("PFT_FEV05_NUM", value); } }
        public double PftFev05byfvcNum { get { return GetFieldDouble("PFT_FEV05BYFVC_NUM"); } set { SetField("PFT_FEV05BYFVC_NUM", value); } }
        public double PftFev1Num { get { return GetFieldDouble("PFT_FEV1_NUM"); } set { SetField("PFT_FEV1_NUM", value); } }
        public double PftFev1byfvcNum { get { return GetFieldDouble("PFT_FEV1BYFVC_NUM"); } set { SetField("PFT_FEV1BYFVC_NUM", value); } }
        public double PftFev3Num { get { return GetFieldDouble("PFT_FEV3_NUM"); } set { SetField("PFT_FEV3_NUM", value); } }
        public double PftFev3byfvcNum { get { return GetFieldDouble("PFT_FEV3BYFVC_NUM"); } set { SetField("PFT_FEV3BYFVC_NUM", value); } }
        public double PftFef25Num { get { return GetFieldDouble("PFT_FEF25_NUM"); } set { SetField("PFT_FEF25_NUM", value); } }
        public double PftFef50Num { get { return GetFieldDouble("PFT_FEF50_NUM"); } set { SetField("PFT_FEF50_NUM", value); } }
        public double PftFef75Num { get { return GetFieldDouble("PFT_FEF75_NUM"); } set { SetField("PFT_FEF75_NUM", value); } }
        public double PftFef2575Num { get { return GetFieldDouble("PFT_FEF2575_NUM"); } set { SetField("PFT_FEF2575_NUM", value); } }
        public double PftFef7585Num { get { return GetFieldDouble("PFT_FEF7585_NUM"); } set { SetField("PFT_FEF7585_NUM", value); } }
        public double PftFef02102Num { get { return GetFieldDouble("PFT_FEF02102_NUM"); } set { SetField("PFT_FEF02102_NUM", value); } }
        public double PftPefrNum { get { return GetFieldDouble("PFT_PEFR_NUM"); } set { SetField("PFT_PEFR_NUM", value); } }
        public double PftMvvNum { get { return GetFieldDouble("PFT_MVV_NUM"); } set { SetField("PFT_MVV_NUM", value); } }
        public double PftPifNum { get { return GetFieldDouble("PFT_PIF_NUM"); } set { SetField("PFT_PIF_NUM", value); } }
        public double PftFif25Num { get { return GetFieldDouble("PFT_FIF25_NUM"); } set { SetField("PFT_FIF25_NUM", value); } }
        public double PftFif50Num { get { return GetFieldDouble("PFT_FIF50_NUM"); } set { SetField("PFT_FIF50_NUM", value); } }
        public double PftFif75Num { get { return GetFieldDouble("PFT_FIF75_NUM"); } set { SetField("PFT_FIF75_NUM", value); } }
        public double PftFif2575Num { get { return GetFieldDouble("PFT_FIF2575_NUM"); } set { SetField("PFT_FIF2575_NUM", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public string PFTAnlysInterpText { get { return GetFieldString("PFT_ANLYS_INTERP_TEXT"); } set { SetField("PFT_ANLYS_INTERP_TEXT", value); } }
        public string PftAnlysRespiratText { get { return GetFieldString("PFT_ANLYS_RESPIRAT_TEXT"); } set { SetField("PFT_ANLYS_RESPIRAT_TEXT", value); } }
        public bool DeleteFlag { get { return GetFieldBool("DELETE_FLAG"); } set { SetField("DELETE_FLAG", value); } }
        #endregion

        internal PulmonyFunctions(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "OHM_EMP_PFT";
            this.KeyFieldName = "OHM_PFT_ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            base.Initialize();
        }
    }

    public class PulmonaryFunctionsProperties
    {
        /// <summary>
        /// hold fvc data
        /// </summary>
        public string Fvc { get; set; }

        /// <summary>
        /// hold actual data
        /// </summary>
        public double Actual { get; set; }

        /// <summary>
        /// hold predicted data
        /// </summary>
        public double Predicted { get; set; }

        /// <summary>
        /// hold percpredicted data
        /// </summary>
        public double Percofpred { get; set; }

        /// <summary>
        /// hold baseline data
        /// </summary>
        public double Baseline { get; set; }

        /// <summary>
        /// hold Change data
        /// </summary>
        public double Change { get; set; }

        /// <summary>
        /// hold changeperc data
        /// </summary>
        public double Percchange { get; set; }
    }

    public class GridPulmonaryFunctions
    {
        /// <summary>
        /// hold grid state data
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public List<PulmonaryFunctionsProperties> PulmonaryFunctions { get; set; }
    }
}