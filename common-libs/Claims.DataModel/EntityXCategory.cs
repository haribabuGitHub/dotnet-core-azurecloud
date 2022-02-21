namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for EntityXCategory.cs.
    /// </summary>
    //Created by avipinsrivas : Entity Category Enhancement JIRA - 15103
    [Claims.DataModel.Summary("ENTITY_X_CATEGORY", "CATEGORY_X_ROW_ID")]
    public class EntityXCategory : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
										{"CategoryXRowId","CATEGORY_X_ROW_ID"},										
										{"EntityId","ENTITY_ID"},
										{"CodeId","CODE_ID"},										
										{"DttmRcdAdded","DTTM_RCD_ADDED"},
										{"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
										{"AddedByUser","ADDED_BY_USER"},
                                        {"UpdatedByUser","UPDATED_BY_USER"},
									};
        public int CategoryXRowId { get { return GetFieldInt("CATEGORY_X_ROW_ID"); } set { SetField("CATEGORY_X_ROW_ID", value); } }
        public int EntityId { get { return GetFieldInt("ENTITY_ID"); } set { SetField("ENTITY_ID", value); } }
        public int CodeId { get { return GetFieldInt("CODE_ID"); } set { SetField("CODE_ID", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }

        #endregion

        internal EntityXCategory(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "ENTITY_X_CATEGORY";
            this.KeyFieldName = "CATEGORY_X_ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            this.m_sParentClassName = "Entity";
            base.Initialize();
        }
        new public bool Validate()
        {
            bool bResult = false;
            if (Context.InternalSettings.SysSettings.UseEntityRole)
                bResult = true;
            return bResult;
        }
    }
}
