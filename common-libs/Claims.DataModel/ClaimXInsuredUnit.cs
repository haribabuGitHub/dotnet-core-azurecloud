namespace Claims.DataModel
{
    [Claims.DataModel.Summary("CLAIM_X_INSUREDUNIT", "ROW_ID","IsInsured")]
   public class ClaimXInsuredUnit : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
														{"RowId", "ROW_ID"},
                                                        {"ClaimId","CLAIM_ID"},
														{"InsuredUnitId", "INSURED_UNIT_ID"},
														{"IsInsured", "ISINSURED"},
                                                        {"IsSuicide", "ISSUICIDE"},
														{"IncidentLocation", "INCIDENT_LOCATION"},
														{"IncidentDescription", "INCIDENT_DESCRIPTION"},
														{"AgeLastRcd", "AGE_LAST_RCD"},
														{"Occupation", "OCCUPATION"},
														{"AddedByUser","ADDED_BY_USER"},
                                                        {"UpdatedByUser","UPDATED_BY_USER"},
                                                        {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                                        {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"}

		};
        

         public int RowId { get { return GetFieldInt("ROW_ID"); } set { SetField("ROW_ID", value); } }
        public int ClaimId { get { return GetFieldInt("CLAIM_ID"); } set { SetField("CLAIM_ID", value); } }
        //public int InsuredUnitId { get { return GetFieldInt("INSURED_UNIT_ID"); } set { SetField("INSURED_UNIT_ID", value); } }
        public int InsuredUnitId
        {
            get { return GetFieldInt("INSURED_UNIT_ID"); }
            set
            {
                SetFieldAndNavTo("INSURED_UNIT_ID", value, "InsuredUnit");
            }
        }
        public bool IsInsured { get { return GetFieldBool("ISINSURED"); } set { SetField("ISINSURED", value); } }
		public bool IsSuicide { get { return GetFieldBool("ISSUICIDE"); } set { SetField("ISSUICIDE", value); } }
        public string IncidentLocation { get { return GetFieldString("INCIDENT_LOCATION"); } set { SetField("INCIDENT_LOCATION", value); } }
        public string IncidentDescription { get { return GetFieldString("INCIDENT_DESCRIPTION"); } set { SetField("INCIDENT_DESCRIPTION", value); } }
        public string AgeLastRcd { get { return GetFieldString("AGE_LAST_RCD"); } set { SetField("AGE_LAST_RCD", value); } }
        public string Occupation { get { return GetFieldString("OCCUPATION"); } set { SetField("OCCUPATION", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        
        #endregion

        #region Child Implementation
        private readonly string[,] sChildren = { {"InsuredUnit","InsuredUnit"},
                                      
                                      { "DemandOfferList", "DemandOfferList" }}; //pagarwal42

        public InsuredUnit InsuredUnit
        {
            get
            {
                InsuredUnit objItem = base.m_Children["InsuredUnit"] as InsuredUnit;
                if ((objItem as IDataModel).IsStale)
                    objItem = this.CreatableMoveChildTo("InsuredUnit", (objItem as DataObject), this.InsuredUnitId) as InsuredUnit;
                return objItem;
            }
        }
        //pagarwal42
        public DemandOfferList DemandOfferList
        {
            get
            {
                DemandOfferList objList = base.m_Children["DemandOfferList"] as DemandOfferList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = DemandOffer.ParentKeyFieldName + "=" + this.KeyFieldValue + " AND " + DemandOffer.ParentNameFieldName + "='" + typeof(ClaimXInsuredUnit).Name + "'";
                return objList;
            }
        }

        internal override void OnChildItemAdded(string childName, IDataModel itemValue)
        {
            switch (childName)
            {
                case "DemandOfferList":
                    (itemValue as DemandOffer).ParentId = this.RowId;
                    (itemValue as DemandOffer).ParentName = typeof(ClaimXInsuredUnit).Name;
                    break;
            }
            //pagarwal42
            base.OnChildItemAdded(childName, itemValue);
        }

        internal override void LoadData(Claims.Db.DbReader objReader)
        {
            base.LoadData(objReader);
           this.SetFieldAndNavTo("INSURED_UNIT_ID", this.InsuredUnitId, "InsuredUnit", true);
        }

        //Handle any sub-object(s) for which we need the key in our own table.
        internal override void OnChildPreSave(string childName, IDataModel childValue)
        {
            if (childName == "InsuredUnit")
            {
                (childValue as IPersistence).Save();
                this.m_Fields["INSURED_UNIT_ID"] = (childValue as InsuredUnit).InsuredUnitId;
            }
        }

        //Handle child saves.  Set the current key into the children since this could be a new record.
        override internal void OnChildPostSave(string childName, IDataModel childValue, bool isNew)
        {
            switch (childName)
            { //pagarwal42
                case "DemandOfferList":
                    if (isNew)
                        foreach (DemandOffer item in (childValue as DemandOfferList))
                        {
                            item.ParentId = this.RowId;
                            item.ParentName = typeof(ClaimXInsuredUnit).Name;
                        }
                    (childValue as IPersistence).Save();
                    break;
            }
            //pagarwal42
            base.OnChildPostSave(childName, childValue, isNew);
        }
      
        #endregion

        internal ClaimXInsuredUnit(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        public override IDataModel Parent
        {
            get
            {


                if (base.Parent == null)
                {
                    base.Parent = Context.Factory.GetDataModelObject("Claim", true);
                    m_isParentStale = false;
                    if (this.ClaimId != 0)
                        (base.Parent as DataObject).MoveTo(this.ClaimId);
                }

                return base.Parent;
            }
            set
            {
                base.Parent = value;
            }
        }

        new private void Initialize()
        {
            this.m_sTableName = "CLAIM_X_INSUREDUNIT";
            this.KeyFieldName = "ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            base.InitChildren(sChildren);
            this.m_sParentClassName = "Claim";
            base.Initialize();
        }

        public new Supplementals Supplementals
        {
            get
            {
                return base.Supplementals;
            }
        }
    }
}
