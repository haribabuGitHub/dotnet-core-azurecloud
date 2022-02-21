namespace Claims.DataModel
{
    /// <summary>
    /// Summary of ClaimantMmseaDataSubResp Class.
    /// </summary>
    [Claims.DataModel.Summary("CLAIMANT_MMSEA_DATASUB_RESP", "CLM_DATASUB_ROW_ID")]
    public class ClaimantMmseaDataSubResp : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"ClmDataSubRowId", "CLM_DATASUB_ROW_ID"},
                                                        {"EntityId", "ENTITY_ID"},
                                                        {"RreId", "RREID"},
                                                        {"IcnText", "ICN_TEXT"},
                                                        {"ClaimantRowId", "CLAIMANT_ROW_ID"},
                                                        {"UserRefNumber", "USER_REF_NUMBER"},
                                                        {"ReportableFlag", "REPORTABLE_FLAG"},
                                                        {"IsReady", "ISREADY"},
                                                        {"LstSbmtDate", "LST_SBMT_DATE"},
                                                        {"UseDefined1", "USE_DEFINED1"},
                                                        {"UseDefined2", "USE_DEFINED2"},
                                                        {"UseDefined3", "USE_DEFINED3"},
                                                        {"UseDefined4", "USE_DEFINED4"},
                                                        {"NxtRptDate", "NEXT_RPT_DATE"},
                                                        {"NextQueryDate", "NEXT_QUERY_DATE"},
                                                        {"CpStatus", "CP_STATUS"},
                                                        {"CpActionDates", "CP_ACTION_DATES"},
                                                        {"CpInterimAmt", "CP_INTERIM_AMT"},
                                                        {"FinalDemandAmt","FINAL_DEMAND_AMT"},
                                                        {"MsaStatus", "MSA_STATUS"},
                                                        {"MsaActionDates", "MSA_ACTION_DATES"},
                                                        {"MspRecmndAmt", "MSP_RECMND_AMT"},
                                                        {"MsaApprAmt","MSA_APPR_AMT"},                                                        
                                                        {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                                        {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
                                                        {"UpdatedByUser","UPDATED_BY_USER"},
                                                        {"TYPE","TYPE"},
                                                        {"VendorTypeCode","VENDOR_TYPE"}
        };
                
        public int ClmDataSubRowId { get { return GetFieldInt("CLM_DATASUB_ROW_ID"); } set { SetField("CLM_DATASUB_ROW_ID", value); } }
        public int EntityId { get { return GetFieldInt("ENTITY_ID"); } set { SetField("ENTITY_ID", value); } }
        public int ClaimantRowId { get { return GetFieldInt("CLAIMANT_ROW_ID"); } set { SetField("CLAIMANT_ROW_ID", value); } }
        public string RreId { get { return GetFieldString("RREID"); } set { SetField("RREID", value); } }
        public string IcnText { get { return GetFieldString("ICN_TEXT"); } set { SetField("ICN_TEXT", value); } }
        public string UserRefNumber { get { return GetFieldString("USER_REF_NUMBER"); } set { SetField("USER_REF_NUMBER", value); } }
        public bool ReportableFlag { get { return GetFieldBool("REPORTABLE_FLAG"); } set { SetField("REPORTABLE_FLAG", value); } }
        public bool IsReady { get { return GetFieldBool("ISREADY"); } set { SetField("ISREADY", value); } }
        public string LstSbmtDate { get { return GetFieldString("LST_SBMT_DATE"); } set { SetField("LST_SBMT_DATE", value); } }
        public string UseDefined1 { get { return GetFieldString("USE_DEFINED1"); } set { SetField("USE_DEFINED1", value); } }
        public string UseDefined2 { get { return GetFieldString("USE_DEFINED2"); } set { SetField("USE_DEFINED2", value); } }
        public string UseDefined3 { get { return GetFieldString("USE_DEFINED3"); } set { SetField("USE_DEFINED3", value); } }
        public string UseDefined4 { get { return GetFieldString("USE_DEFINED4"); } set { SetField("USE_DEFINED4", value); } }
        public string NxtRptDate { get { return GetFieldString("NEXT_RPT_DATE"); } set { SetField("NEXT_RPT_DATE", value); } }
        public string NextQueryDate { get { return GetFieldString("NEXT_QUERY_DATE"); } set { SetField("NEXT_QUERY_DATE", value); } }
        public string CpStatus { get { return GetFieldString("CP_STATUS"); } set { SetField("CP_STATUS", value); } }
        public string CpActionDates { get { return GetFieldString("CP_ACTION_DATES"); } set { SetField("CP_ACTION_DATES", value); } }
        public double CpInterimAmt { get { return GetFieldDouble("CP_INTERIM_AMT"); } set { SetField("CP_INTERIM_AMT", value); } }
        public double FinalDemandAmt { get { return GetFieldDouble("RANCO_FINAL_DEMAND_AMT"); } set { SetField("RANCO_FINAL_DEMAND_AMT", value); } }
        public string MsaStatus { get { return GetFieldString("MSA_STATUS"); } set { SetField("MSA_STATUS", value); } }
        public string MsaActionDates { get { return GetFieldString("MSA_ACTION_DATES"); } set { SetField("MSA_ACTION_DATES", value); } }
        public double MspRecmndAmt { get { return GetFieldDouble("MSP_RECMND_AMT"); } set { SetField("MSP_RECMND_AMT", value); } }
        public double MsaApprAmt { get { return GetFieldDouble("MSA_APPR_AMT"); } set { SetField("MSA_APPR_AMT", value); } }

        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }

        [ExtendedTypeAttribute(RMExtType.Code, "MMSEA_DATASUB_VENDOR")]
        public int VendorTypeCode { get { return GetFieldInt("VENDOR_TYPE"); } set { SetField("VENDOR_TYPE", value); } }
        #endregion

        internal ClaimantMmseaDataSubResp(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }
        new private void Initialize()
        {
            this.m_sTableName = "CLAIMANT_MMSEA_DATASUB_RESP";
            this.KeyFieldName = "CLM_DATASUB_ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            this.m_sParentClassName = "";
            base.Initialize();
        }

        #region Supplemental Fields Exposed
        //Supplementals are implemented in the base class but not exposed externally.
        //This allows the derived class to control whether the object appears to have
        //supplementals or not. 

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
