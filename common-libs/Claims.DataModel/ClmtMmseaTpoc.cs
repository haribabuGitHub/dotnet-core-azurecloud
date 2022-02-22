namespace Claims.DataModel
{
    [Claims.DataModel.Summary("CLMT_MMSEA_TPOC", "TPOC_ROW_ID")]
    public class ClmtMmseaTpoc : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                            {"TpocRowID","TPOC_ROW_ID"},
                            {"ClaimantRowID", "CLAIMANT_ROW_ID"},
                            {"PaymentObligationAmount","MMSEA_TPOC_AMT"},
                            {"DelayedBeyongTPOCStartDate","MMSEA_TPOC_DY_DATE"},
                            {"DateofWrittenAgreement", "AGREEMENT_DATE"},
                            {"DateofCourtApproval", "JUDGEMENT_DATE"},
                            {"DateofPaymentIssue","PAYMENT_DATE"},
                            {"AddedByUser","ADDED_BY_USER"},
                            {"UpdatedByUser","UPDATED_BY_USER"},
                            {"DttmRcdAdded","DTTM_RCD_ADDED"},
                            {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
                            {"TpocEditFlag","TPOC_EDIT_FLAG"},
                            {"DeletedFlag","DELETED_FLAG"},
                            {"FilMdcreRcdDATE","FIL_MDCRE_RCD_DATE"},
                        };



        public int TpocRowID { get { return GetFieldInt("TPOC_ROW_ID"); } set { SetField("TPOC_ROW_ID", value); } }
        public int ClaimantRowID { get { return GetFieldInt("CLAIMANT_ROW_ID"); } set { SetField("CLAIMANT_ROW_ID", value); } }
        public double PaymentObligationAmount { get { return GetFieldDouble("MMSEA_TPOC_AMT"); } set { SetField("MMSEA_TPOC_AMT", value); } }
        public string DelayedBeyongTPOCStartDate { get { return GetFieldString("MMSEA_TPOC_DY_DATE"); } set { SetField("MMSEA_TPOC_DY_DATE", value); } }
        public string DateofWrittenAgreement { get { return GetFieldString("AGREEMENT_DATE"); } set { SetField("AGREEMENT_DATE", value); } }
        public string DateofCourtApproval { get { return GetFieldString("JUDGEMENT_DATE"); } set { SetField("JUDGEMENT_DATE", value); } }
        public string DateofPaymentIssue { get { return GetFieldString("PAYMENT_DATE"); } set { SetField("PAYMENT_DATE", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        public int TpocEditFlag { get { return GetFieldInt("TPOC_EDIT_FLAG"); } set { SetField("TPOC_EDIT_FLAG", value); } }
        public bool DeletedFlag { get { return GetFieldBool("DELETED_FLAG"); } set { SetField("DELETED_FLAG", value); } }
        public string FilMdcreRcdDATE { get { return GetFieldString("FIL_MDCRE_RCD_DATE"); } set { SetField("FIL_MDCRE_RCD_DATE", value); } }

        #endregion


        internal ClmtMmseaTpoc(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        public override bool IsNew
        {
            get
            {
                return (this.KeyFieldValue <= 0);
            }
        }


        new private void Initialize()
        {
            this.m_sTableName = "CLMT_MMSEA_TPOC";
            this.KeyFieldName = "TPOC_ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            this.m_sParentClassName = "ClaimantMmsea";
            base.Initialize();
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
    }
}
