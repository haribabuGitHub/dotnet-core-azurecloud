namespace Claims.DataModel
{
    [Claims.DataModel.Summary("FUNDS_X_DED_COL_MAP", "FUNDS_X_DED_COL_MAP_ID")]
    public class FundsXDedColMap : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                        {"FundsXDedColMapId", "FUNDS_X_DED_COL_MAP_ID"},
                                        {"ClaimId", "CLAIM_ID"},
                                        //{"PolcvgRowId", "POLCVG_ROW_ID"},
                                        {"DedPayTransId", "DED_PAY_TRANS_ID"},
                                        {"DedColTransId", "DED_COL_TRANS_ID"}
                                    };

        public int FundsXDedColMapId { get { return GetFieldInt("FUNDS_X_DED_COL_MAP_ID"); } set { SetField("FUNDS_X_DED_COL_MAP_ID", value); } }
        public int ClaimId { get { return GetFieldInt("CLAIM_ID"); } set { SetField("CLAIM_ID", value); } }
        //public int PolcvgRowId { get { return GetFieldInt("POLCVG_ROW_ID"); } set { SetField("POLCVG_ROW_ID", value); } }
        public int DedPayTransId { get { return GetFieldInt("DED_PAY_TRANS_ID"); } set { SetField("DED_PAY_TRANS_ID", value); } }
        public int DedColTransId { get { return GetFieldInt("DED_COL_TRANS_ID"); } set { SetField("DED_COL_TRANS_ID", value); } }
        #endregion

        internal FundsXDedColMap(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "FUNDS_X_DED_COL_MAP";
            this.KeyFieldName = "FUNDS_X_DED_COL_MAP_ID";
            this.m_sFilterClause = "";

            base.InitFields(sFields);
            base.Initialize();
        }
    }
}
