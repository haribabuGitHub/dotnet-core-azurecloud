namespace Claims.DataModel
{
    [Claims.DataModel.Summary("CLAIM_X_POL_DED_EXCLUSION", "CLM_X_POL_EXCL_ID")]
    public class ClaimXPolDedExclusion : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                        {"ClmXPolDedExclId", "CLM_X_POL_EXCL_ID"},
                                        {"ClmXPolDedId", "CLM_POL_DED_ID"},
                                        {"ReserveTypeCode", "RESERVE_TYPE_CODE"}
                                    };
        public int ClmXPolDedExclId { get { return GetFieldInt("CLM_X_POL_EXCL_ID"); } set { SetField("CLM_X_POL_EXCL_ID", value); } }
        public int ClmXPolDedId { get { return GetFieldInt("CLM_POL_DED_ID"); } set { SetField("CLM_POL_DED_ID", value); } }
        public int ReserveTypeCode { get { return GetFieldInt("RESERVE_TYPE_CODE"); } set { SetField("RESERVE_TYPE_CODE", value); } }

        #endregion

        internal ClaimXPolDedExclusion(bool isLocked, Context context)
            : base(isLocked, context)
		{
			this.Initialize();
		}
        
        new private void Initialize()
        {
            this.m_sTableName = "CLAIM_X_POL_DED_EXCLUSION";
            this.KeyFieldName = "CLM_X_POL_EXCL_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            base.Initialize();
        }
    }
}