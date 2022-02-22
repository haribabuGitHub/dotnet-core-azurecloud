namespace Claims.DataModel
{
    // EventXOsha will have a problem saving new records.  The base class will 
    // try to call GetNextUID() for a new key value and foul up referential integrity.
    // DBUpgrade Required to place both a row_id and the timestamp fields into this table.
    /// <summary>
    /// Summary description for EventXOsha.
    /// </summary>
    [Claims.DataModel.Summary("EVENT_X_OSHA", "EVENT_ID", "HowAccOccurred")]
    public class EventXOsha : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                        {"ActivityWhenInj","ACTIVITY_WHEN_INJ"},
                                       {"EventId","EVENT_ID"},
                                       {"HowAccOccurred","HOW_ACC_OCCURRED"},
									   {"ObjSubstThatInj","OBJ_SUBST_THAT_INJ"},
                                       {"RecordableFlag","RECORDABLE_FLAG"},
									   {"PrivacyCaseFlag","PRIVACY_CASE_FLAG"},
                                       {"SharpsObject","SHARPS_OBJECT"},
                                       {"SharpsBrandMake","SHARPS_BRAND_MAKE"},
                                       {"SafegNotUsed","SAFEG_NOTUSED"},
                                       {"SafegProvided","SAFEG_PROVIDED"},
                                       {"RulesNotFollowed","RULES_NOT_FOLLOWED"},
                                       {"OshaEstabEID","OSHA_ESTAB_EID"}
        };
        public string ActivityWhenInj { get { return GetFieldString("ACTIVITY_WHEN_INJ"); } set { SetField("ACTIVITY_WHEN_INJ", value); } }
        public int EventId { get { return GetFieldInt("EVENT_ID"); } set { SetField("EVENT_ID", value); } }
        public string HowAccOccurred { get { return GetFieldString("HOW_ACC_OCCURRED"); } set { SetField("HOW_ACC_OCCURRED", value); } }
        public string ObjSubstThatInj { get { return GetFieldString("OBJ_SUBST_THAT_INJ"); } set { SetField("OBJ_SUBST_THAT_INJ", value); } }
        public bool RecordableFlag { get { return GetFieldBool("RECORDABLE_FLAG"); } set { SetField("RECORDABLE_FLAG", value); } }
        //The code will convert back to int for DB storage as needed.
        public bool PrivacyCaseFlag { get { return GetFieldBool("PRIVACY_CASE_FLAG"); } set { SetField("PRIVACY_CASE_FLAG", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "SHAPRS_LOG_OBJECT")]
        public int SharpsObject { get { return GetFieldInt("SHARPS_OBJECT"); } set { SetField("SHARPS_OBJECT", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "SHAPRS_LOG_BRAND")]
        public int SharpsBrandMake { get { return GetFieldInt("SHARPS_BRAND_MAKE"); } set { SetField("SHARPS_BRAND_MAKE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "YES_NO")]
        public int SafegNotUsed { get { return GetFieldInt("SAFEG_NOTUSED"); } set { SetField("SAFEG_NOTUSED", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "YES_NO")]
        public int SafegProvided { get { return GetFieldInt("SAFEG_PROVIDED"); } set { SetField("SAFEG_PROVIDED", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "YES_NO")]
        public int RulesNotFollowed { get { return GetFieldInt("RULES_NOT_FOLLOWED"); } set { SetField("RULES_NOT_FOLLOWED", value); } }
        [ExtendedTypeAttribute(RMExtType.Entity, "OSHA_ESTABLISHMENT")]
        public int OshaEstabEID { get { return GetFieldInt("OSHA_ESTAB_EID"); } set { SetField("OSHA_ESTAB_EID", value); } }

        #endregion

        #region Supplemental Fields Exposed
        public new Supplementals Supplementals
        {
            get
            {
                return base.Supplementals;
            }
        }
        #endregion

        internal EventXOsha(bool isLocked, Context context) : base(isLocked, context)
        {
            this.Initialize();
        }
        new private void Initialize()
        {
            this.m_sTableName = "EVENT_X_OSHA";
            this.KeyFieldName = "EVENT_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            this.m_sParentClassName = "Event";
            base.Initialize();
        }

        protected override void OnBuildNewUniqueId()
        {
            //Don't do anything since we're "grafted" onto the event and use the already assigned event id for this.
        }
        
        public override string ToString()
        {
            return (this as DataObject).Dump();
        }
    }
}