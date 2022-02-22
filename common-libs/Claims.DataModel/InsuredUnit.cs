namespace Claims.DataModel
{
    [Claims.DataModel.Summary("INSURED_UNIT", "INSURED_UNIT_ID")]
    public class InsuredUnit : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                        {"InsuredUnitId", "INSURED_UNIT_ID"},
                                        {"EntityId", "ENTITY_ID"},
                                        {"DeletedFlag", "DELETED_FLAG"},
                                        {"DttmRcdAdded", "DTTM_RCD_ADDED"},
                                        {"DttmRcdLastUpd", "DTTM_RCD_LAST_UPD"},
                                        {"AddedByUser", "ADDED_BY_USER"},
                                        {"UpdatedByUser", "UPDATED_BY_USER"}


                                    };

        public int InsuredUnitId { get { return GetFieldInt("INSURED_UNIT_ID"); } set { SetField("INSURED_UNIT_ID", value); } }
        //public int EntityId { get { return GetFieldInt("ENTITY_ID"); } set { SetField("ENTITY_ID", value); } }
        [ExtendedTypeAttribute(RMExtType.Entity, "ANY")]
        public int EntityId
        {
            get { return GetFieldInt("ENTITY_ID"); }
            set
            {
                SetFieldAndNavTo("ENTITY_ID", value, "InsuredEntity");
            }
        }
        public bool DeletedFlag { get { return GetFieldBool("DELETED_FLAG"); } set { SetField("DELETED_FLAG", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }


        #endregion

        #region Child Implementation
        private readonly string[,] sChildren = { { "InsuredEntity", "Entity" } };

        public Entity InsuredEntity
        {
            get
            {
                Entity objItem = base.m_Children["InsuredEntity"] as Entity;
                if ((objItem as IDataModel).IsStale)
                    objItem = this.CreatableMoveChildTo("InsuredEntity", (objItem as DataObject), this.EntityId) as Entity;

                return objItem;
            }
        }

        override internal void OnChildInit(string childName, string childType)
        {
            //Do default per-child processing.
            base.OnChildInit(childName, childType);

            //Do any custom per-child processing.
            switch (childType)
            {
                case "Entity":
                    switch (childName)
                    {

                        case "InsuredEntity":
                            Entity objEnt = (base.m_Children[childName] as Entity);
                            objEnt.SetLockEntityTableChange(false);
                            objEnt.SetLockMoveNavigation(true);
                            objEnt.DataChanged = false;
                            break;
                    }
                    break;
            }
        }

        internal override void LoadData(Claims.Db.DbReader objReader)
        {
            base.LoadData(objReader);

            this.SetFieldAndNavTo("ENTITY_ID", this.EntityId, "InsuredEntity", true);
        }

        internal override void OnChildPreSave(string childName, IDataModel childValue)
        {

            // If Entity is involved we save this first (in case we need the EntityId.)
            if (childName == "InsuredEntity")
            {
                if ((childValue as Entity).EntityTableId == 0)
                    (childValue as Entity).EntityTableId = Context.LocalCache.GetTableId("INSURED");
                (childValue as IPersistence).Save();
                this.m_Fields["ENTITY_ID"] = (childValue as Entity).EntityId;
            }
        }
        
        #endregion

        internal InsuredUnit(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "INSURED_UNIT";
            this.KeyFieldName = "INSURED_UNIT_ID";
            this.m_sFilterClause = string.Empty;
            //Add all object Fields into the Field Collection from our Field List.
            base.InitFields(sFields);
            this.m_sParentClassName = "";
            base.InitChildren(sChildren);


            base.Initialize();
        }

        internal override string OnBuildDeleteSQL()
        {
            return "UPDATE INSURED_UNIT SET DELETED_FLAG = -1 WHERE INSURED_UNIT_ID=" + this.InsuredUnitId;
        }

        internal override bool OnSuppDelete()
        {
            return false;
        }


        internal override void OnChildDelete(string childName, IDataModel childValue)
        {
            // Don't perform anything.
        }

        internal override string OnApplyFilterClauseSQL(string CurrentSQL)
        {
            string sExtendedFilterClause = this.m_sFilterClause;
            string sSQL = CurrentSQL;
            if (!string.IsNullOrEmpty(sExtendedFilterClause))
            {
                sExtendedFilterClause += " AND ";
            }
            sExtendedFilterClause += "DELETED_FLAG=0";

            if (!string.IsNullOrEmpty(sExtendedFilterClause))
            {
                if (sSQL.IndexOf(" WHERE ") > -1)
                {
                    sSQL += " AND (" + sExtendedFilterClause + ")";
                }
                else
                {
                    sSQL += " WHERE " + sExtendedFilterClause;
                }
            }
            return sSQL;
        }


        #region Supplemental Fields Exposed

        /// <summary>
        /// Supplementals are implemented in the base class but not exposed externally.
        ///This allows the derived class to control whether the object appears to have
        ///supplementals or not. Entity exposes Supplementals.
        /// </summary>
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
