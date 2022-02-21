namespace Claims.DataModel
{
    /// <summary>
    /// Summary of Demand Class.
    /// </summary>
    [Claims.DataModel.Summary("ENTITY_X_SUPER_FUNDS", "ROW_ID")]
    public class EntityXSuperFunds : DataObject
    {

        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"RowId", "ROW_ID"},
                                                        {"EntityId", "ENTITY_ID"},
                                                        {"SuperIdentificationNumber", "SUPER_IDENIFICATION_NUMBER"},
                                                        {"SuperFundType", "SUPER_FUND_TYPE"},
                                                        {"TfnProvidedToFund", "TFN_PROVIDED_TO_FUND"},
                                                        {"SuperFundProvider", "SUPER_FUND_PROVIDER"},
                                                        {"MembershipNumber", "MEMBERSHIP_NUM"},
                                                        {"AddedByUser","ADDED_BY_USER"},
                                                        {"UpdatedByUser","UPDATED_BY_USER"},
                                                        {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                                        {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"}
        };
        public string MembershipNumber { get { return GetFieldString("MEMBERSHIP_NUM"); } set { SetField("MEMBERSHIP_NUM", value); } }
        public int RowId { get { return GetFieldInt("ROW_ID"); } set { SetField("ROW_ID", value); } }
        public int EntityId { get { return GetFieldInt("ENTITY_ID"); } set { SetField("ENTITY_ID", value); } }

        [ExtendedTypeAttribute(RMExtType.Entity, "ANY")]
        public int SuperFundProvider { get { return GetFieldInt("SUPER_FUND_PROVIDER"); } set { SetField("SUPER_FUND_PROVIDER", value); } }
        public string SuperIdentificationNumber { get { return GetFieldString("SUPER_IDENIFICATION_NUMBER"); } set { SetField("SUPER_IDENIFICATION_NUMBER", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "SUPER_FUND_TYPE")]
        public int SuperFundType { get { return GetFieldInt("SUPER_FUND_TYPE"); } set { SetField("SUPER_FUND_TYPE", value); } }

        public bool TfnProvidedToFund { get { return GetFieldBool("TFN_PROVIDED_TO_FUND"); } set { SetField("TFN_PROVIDED_TO_FUND", value); } }

        
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        #endregion

        #region Child Implementation

        internal override void OnChildPreSave(string childName, IDataModel childValue)
        {
            //Handle any sub-object(s) for which we need the key in our own table.
        }
        #endregion
        internal EntityXSuperFunds(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }
        new private void Initialize()
        {
            this.m_sTableName = "ENTITY_X_SUPER_FUNDS";
            this.KeyFieldName = "ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            base.Initialize();
        }
    }
}
