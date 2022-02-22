namespace Claims.DataModel
{
    [Claims.DataModel.Summary("CLAIM_X_POLICY", "ROW_ID")]
    public class ClaimXPolicy : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
														{"RowId", "ROW_ID"},
														{"ClaimId", "CLAIM_ID"},
														{"PolicyId", "POLICY_ID"},
		};

        public int RowId { get { return GetFieldInt("ROW_ID"); } set { SetField("ROW_ID", value); } }
        
        public int ClaimId { get { return GetFieldInt("CLAIM_ID"); } set { SetField("CLAIM_ID", value); } }
        public int PolicyId { get { return GetFieldInt("POLICY_ID"); } set { SetField("POLICY_ID", value); } }
        #endregion

        internal ClaimXPolicy(bool isLocked, Context context)
            : base(isLocked, context)
		{
			this.Initialize();
		}

        new private void Initialize()
        {
            this.m_sTableName = "CLAIM_X_POLICY";
            this.KeyFieldName = "ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            this.m_sParentClassName = "Claim";
            base.Initialize();
        }
    }
}
