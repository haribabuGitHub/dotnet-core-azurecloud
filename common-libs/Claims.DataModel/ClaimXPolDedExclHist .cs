namespace Claims.DataModel
{
    /// <summary>
    /// Table Name: CLAIM_X_POL_DED_EXCLUSION_HIST 
    /// Maintains History of the changes done to CLAIM_X_POL_DED_EXCLUSION  (ClaimXPolDedExclusion)
    /// mits 30910
    /// </summary>
    [Claims.DataModel.Summary("CLAIM_X_POL_DED_EXCLUSION_HIST", "CLM_X_POL_DED_EXCL_HIST_ID")]
    public class ClaimXPolDedExclHist : DataObject
    {

    #region Database Field List
        private readonly string[,] sFields = {
                                        {"ClmXPolDedExclHistId", "CLM_X_POL_DED_EXCL_HIST_ID"},
                                        {"ClmXPolDedHistId", "CLM_X_POL_DED_HIST_ID"},
                                        {"ClmXPolDedId", "CLM_X_POL_DED_ID"},
                                        {"ReserveTypeCode", "RESERVE_TYPE_CODE"},
                                        {"ClmXPolDedExclId", "CLM_X_POL_DED_EXCL_ID"},
                                       
                                    };
        public int ClmXPolDedExclHistId { get { return GetFieldInt("CLM_X_POL_DED_EXCL_HIST_ID"); } set { SetField("CLM_X_POL_DED_EXCL_HIST_ID", value); } }
        public int ClmXPolDedHistId { get { return GetFieldInt("CLM_X_POL_DED_HIST_ID"); } set { SetField("CLM_X_POL_DED_HIST_ID", value); } }
        public int ClmXPolDedId { get { return GetFieldInt("CLM_X_POL_DED_ID"); } set { SetField("CLM_X_POL_DED_ID", value); } }
        public int ClmXPolDedExclId { get { return GetFieldInt("CLM_X_POL_DED_EXCL_ID"); } set { SetField("CLM_X_POL_DED_EXCL_ID", value); } }

        public int ReserveTypeCode { get { return GetFieldInt("RESERVE_TYPE_CODE"); } set { SetField("RESERVE_TYPE_CODE", value); } }
        #endregion

        internal ClaimXPolDedExclHist(bool isLocked, Context context)
            : base(isLocked, context)
		{
			this.Initialize();
		}

        new private void Initialize()
        {
            this.m_sTableName = "CLAIM_X_POL_DED_EXCLUSION_HIST";
            this.KeyFieldName = "CLM_X_POL_DED_EXCL_HIST_ID";
            this.m_sFilterClause = "";

            //Add all obect Fields into the Field Collection from our Field List.
            base.InitFields(sFields);

            this.m_sParentClassName = "ClaimXPolDedExclusion";
            base.Initialize(); 

        }
    }
}
