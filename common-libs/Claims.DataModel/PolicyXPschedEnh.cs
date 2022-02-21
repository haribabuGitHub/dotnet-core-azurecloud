namespace Claims.DataModel
{
    /// <summary>
    /// PolicyXPschedEnh class.
    /// </summary>
    [Claims.DataModel.Summary("POLICY_X_PSCHED_ENH", "PSCHED_ROW_ID")]
    public class PolicyXPschedEnh : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                        {"PschedRowID","PSCHED_ROW_ID"},
                                         {"UarId","UAR_ROW_ID"},
                                        {"PolicyId","POLICY_ID"},
                                        {"Name", "NAME"},
                                        {"Amount", "AMOUNT"},
                                    };

        public int PschedRowID { get { return GetFieldInt("PSCHED_ROW_ID"); } set { SetField("PSCHED_ROW_ID", value); } }
        [ExtendedTypeAttribute(RMExtType.ChildLink, "Property")]
        public int UarId { get { return GetFieldInt("UAR_ROW_ID"); } set { SetField("UAR_ROW_ID", value); } }
        
        [ExtendedTypeAttribute(RMExtType.ChildLink, "policy_enh")]
        public int PolicyId { get { return GetFieldInt("POLICY_ID"); } set { SetField("POLICY_ID", value); } }
        public string Name { get { return GetFieldString("NAME"); } set { SetField("NAME", value); } }
        public double Amount { get { return GetFieldDouble("AMOUNT"); } set { SetField("AMOUNT", value); } }

        #endregion
        internal PolicyXPschedEnh(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "POLICY_X_PSCHED_ENH";
            this.KeyFieldName = "PSCHED_ROW_ID";
            this.m_sFilterClause = string.Empty;
            base.InitFields(sFields);
            this.m_sParentClassName = "PolicyXUar";
            base.Initialize();
        }
    }
}