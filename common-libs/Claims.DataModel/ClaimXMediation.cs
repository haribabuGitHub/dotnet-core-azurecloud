namespace Claims.DataModel
{
    using System;
    using Claims.Common;

    /// <summary>
    /// Summary of ClaimXArbitration Class.
    /// </summary>
    [Claims.DataModel.Summary("CLAIM_X_MEDIATION", "MEDIATION_ROW_ID", "MediationDate")]
    public class ClaimXMediation : DataObject
    {
        #region Database Field List

        private readonly string[,] sFields = {
														{"MediationRowId", "MEDIATION_ROW_ID"},
														{"ClaimId", "CLAIM_ID"},
														{"MediationDate", "MEDIATION_DATE"},
                                                        {"MedStatusCode", "MED_STATUS_CODE"},
                                                        {"MedLocation", "MED_LOCATION"},
                                                        {"CourtAppointed", "COURT_APPOINTED"},
                                                        {"TimeStarted", "TIME_STARTED"},
														{"TimeStopped", "TIME_STOPPED"},
														{"CourtOrdered", "COURT_ORDERED"},
														{"AuthorityAmount", "AUTHORITY_AMOUNT"},
														{"AuthamtGrantedBy", "AUTH_AMT_GRANTEDBY"},
														{"DateAuthGranted", "DATE_AUTH_GRANTED"},
														{"TargetAmount", "TARGET_AMOUNT"},
														{"ResolvedFlag", "RESOLVED_FLAG"},
                                                        {"Comments", "COMMENTS"},
														{"HTMLComments", "HTMLCOMMENTS"},
														{"CostofMediator","MEDIATOR_COST"},			
														{"MediationFee","MEDIATION_FEE"}
		};
        public int MediationRowId { get { return GetFieldInt("MEDIATION_ROW_ID"); } set { SetField("MEDIATION_ROW_ID", value); } }
        public int ClaimId { get { return GetFieldInt("CLAIM_ID"); } set { SetField("CLAIM_ID", value); } }

        public string MediationDate { get { return GetFieldString("MEDIATION_DATE"); } set { SetField("MEDIATION_DATE", Conversion.GetDate(value)); } }
        [ExtendedTypeAttribute(RMExtType.Code, "MEDIATION_STATUS")]
        public int MedStatusCode { get { return GetFieldInt("MED_STATUS_CODE"); } set { SetField("MED_STATUS_CODE", value); } }
        public string MedLocation { get { return GetFieldString("MED_LOCATION"); } set { SetField("MED_LOCATION", value); } }
        
        [ExtendedTypeAttribute(RMExtType.Code, "YES_NO")]
        public int CourtAppointed { get { return GetFieldInt("COURT_APPOINTED"); } set { SetField("COURT_APPOINTED", value); } }

        public string TimeStarted { get { return GetFieldString("TIME_STARTED"); } set { SetField("TIME_STARTED", Conversion.GetTime(value)); } }
        public string TimeStopped { get { return GetFieldString("TIME_STOPPED"); } set { SetField("TIME_STOPPED", Conversion.GetTime(value)); } }
        [ExtendedTypeAttribute(RMExtType.Code, "YES_NO")]
        public int CourtOrdered { get { return GetFieldInt("COURT_ORDERED"); } set { SetField("COURT_ORDERED", value); } }
        public double AuthorityAmount { get { return GetFieldDouble("AUTHORITY_AMOUNT"); } set { SetField("AUTHORITY_AMOUNT", value); } }
        [ExtendedTypeAttribute(RMExtType.Entity, "ANY")]
        public int AuthamtGrantedBy { get { return GetFieldInt("AUTH_AMT_GRANTEDBY"); } set { SetField("AUTH_AMT_GRANTEDBY", value); } }
        public string DateAuthGranted { get { return GetFieldString("DATE_AUTH_GRANTED"); } set { SetField("DATE_AUTH_GRANTED", Conversion.GetDate(value)); } }

        public double TargetAmount { get { return GetFieldDouble("TARGET_AMOUNT"); } set { SetField("TARGET_AMOUNT", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "YES_NO")]
        public int ResolvedFlag { get { return GetFieldInt("RESOLVED_FLAG"); } set { SetField("RESOLVED_FLAG", value); } }
        public string Comments { get { return GetFieldString("COMMENTS"); } set { SetField("COMMENTS", value); } }
        public string HTMLComments { get { return GetFieldStringFallback("HTMLCOMMENTS", "COMMENTS"); } set { SetField("HTMLCOMMENTS", value); } }
        public double CostofMediator { get { return GetFieldDouble("MEDIATOR_COST"); } set { SetField("MEDIATOR_COST", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "MEDIATION_FEE")]
        public int MediationFee { get { return GetFieldInt("MEDIATION_FEE"); } set { SetField("MEDIATION_FEE", value); } }


        #endregion

        #region Child Implementation
        private readonly string[,] sChildren = {
                                      {"Mediators","DataSimpleList"},
                                      { "DemandOfferList", "DemandOfferList" }, 
                                      { "MediationStatusHistList", "MediationStatusHistList" } };

        // Lock Entity Tables
        // Also Initialize SimpleList with desired table, field details.
        override internal void OnChildInit(string childName, string childType)
        {
           
            base.OnChildInit(childName, childType);

            //Do any custom per-child processing.
            object obj = base.m_Children[childName];
            switch (childType)
            {
              
                case "DataSimpleList":
                    DataSimpleList objList = obj as DataSimpleList;
                    switch (childName)
                    {

                        case "Mediators":
                            objList.Initialize("MEDIATOR_EID", "MEDIATION_ENTITY", "MED_ROW_ID");
                            break;
                    }
                    break;
            }
        }
        //Handle adding the our key to any additions to the record collection properties.
        internal override void OnChildItemAdded(string childName, IDataModel itemValue)
        {
            switch (childName)
            {
                case "DemandOfferList":
                    (itemValue as DemandOffer).ParentId = this.MediationRowId;
                    (itemValue as DemandOffer).ParentName = typeof(ClaimXMediation).Name;
                    break;
                case "MediationStatusHistList":
                    (itemValue as MediationStatusHist).MediationRowId = this.MediationRowId;
                    break;
            }
            base.OnChildItemAdded(childName, itemValue);
        }

        #region MediationStatusHistory Fields
        // Mediation Status History Fields.  Not represented in Mediation table but appended to the most recent 
        // record in MED_STATUS_HIST table and exposed via ClaimXLitigation object.
        private string m_StatusApprovedBy = string.Empty;
        private string m_StatusReason = string.Empty;
        private string m_StatusDateChg = string.Empty;

        protected override void Clear()
        {
            m_StatusApprovedBy = string.Empty;
            m_StatusReason = string.Empty;
            m_StatusDateChg = string.Empty;
            base.Clear();
        }
        public string StatusApprovedBy
        {
            get { return m_StatusApprovedBy; }
            set
            {
                if (m_StatusApprovedBy != value)
                {
                    m_StatusApprovedBy = value;
                    this.DataChanged = true;
                }
            }
        }
        public string StatusReason
        {
            get { return m_StatusReason; }
            set
            {
                if (m_StatusReason != value)
                {
                    m_StatusReason = value;
                    this.DataChanged = true;
                }
            }
        }
        public string StatusDateChg
        {
            get { return m_StatusDateChg; }
            set
            {
                if (m_StatusDateChg != Conversion.GetDate(value))
                {
                    m_StatusDateChg = Conversion.GetDate(value);
                    this.DataChanged = true;
                }
            }
        }
        #endregion

        internal override void LoadData(Claims.Db.DbReader objReader)
        {
            base.LoadData(objReader);
            MediationStatusHist objHist = this.MediationStatusHistList.LastStatusChange();
            if (objHist != null)
            {
                m_StatusApprovedBy = objHist.ApprovedBy;
                m_StatusReason = objHist.Reason;
            }
            else
            {
                m_StatusApprovedBy = string.Empty;
                m_StatusReason = string.Empty;
            }
            //RMA-29115 -- Safeway Litigation Status History end
        }

        //Handle child saves.  Set the current key into the children since this could be a new record.
        override internal void OnChildPostSave(string childName, IDataModel childValue, bool isNew)
        {
            switch (childName)
            {
                case "DemandOfferList":
                    if (isNew)
                        foreach (DemandOffer item in (childValue as DemandOfferList))
                        {
                            item.ParentId = this.MediationRowId;
                            item.ParentName = typeof(ClaimXMediation).Name;
                        }
                    (childValue as IPersistence).Save();
                    break;
                case "MediationStatusHistList":
                    if (isNew)
                    {
                        (childValue as MediationStatusHistList).SQLFilter = String.Format("{0}={1}", "MEDIATION_ROW_ID", this.MediationRowId);
                        foreach (MediationStatusHist item in (childValue as MediationStatusHistList))
                            item.MediationRowId = this.MediationRowId;
                    }
                    UpdateMediationStatusHistory();
                    (childValue as IPersistence).Save();
                    break;
                case "Mediators":
                    if (isNew)
                        (childValue as DataSimpleList).SetKeyValue(this.MediationRowId);
                    (childValue as DataSimpleList).SaveSimpleList();
                    break;
            }
            base.OnChildPostSave(childName, childValue, isNew);
        }

        public DemandOfferList DemandOfferList
        {
            get
            {
                DemandOfferList objList = base.m_Children["DemandOfferList"] as DemandOfferList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = DemandOffer.ParentKeyFieldName + "=" + this.KeyFieldValue + " AND " + DemandOffer.ParentNameFieldName + "='" + typeof(ClaimXMediation).Name + "'";
                return objList;
            }
        }
        [ExtendedTypeAttribute(RMExtType.EntityList, "MEDIATOR")]
        public DataSimpleList Mediators
        {
            get
            {
                DataSimpleList objList = base.m_Children["Mediators"] as DataSimpleList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.LoadSimpleList(KeyFieldValue);
                return objList;
            }
        }
        
        public MediationStatusHistList MediationStatusHistList
        {
            get
            {
                MediationStatusHistList objList = base.m_Children["MediationStatusHistList"] as MediationStatusHistList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = String.Format("{0}={1}", "MEDIATION_ROW_ID", this.MediationRowId);
                return objList;
            }
        }
        //Rijul 340
        //Rijul 340 end
        #endregion

        internal ClaimXMediation(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }
        new private void Initialize()
        {
            this.m_sTableName = "CLAIM_X_MEDIATION";
            this.KeyFieldName = "MEDIATION_ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            base.InitChildren(sChildren);
            this.m_sParentClassName = "Claim";
            base.Initialize();
        }

        private void UpdateMediationStatusHistory()
        {
            MediationStatusHist objHist = MediationStatusHistList.LastStatusChange();

            if (objHist == null || objHist.StatusCode != this.MedStatusCode)
            {
                if (objHist == null || !objHist.IsNew)
                {
                    objHist = this.MediationStatusHistList.AddNew();
                }

                objHist.StatusCode = this.MedStatusCode;
                objHist.Reason = this.StatusReason;
                objHist.StatusChgdBy = Context.RMUser.LoginName;
                objHist.ApprovedBy = this.StatusApprovedBy;
                if (string.IsNullOrEmpty(this.StatusDateChg))
                {
                    objHist.DateStatusChgd = Conversion.ToDbDate(Conversion.GetOverRideDate(this.Context.ClientId, this.Context.Configuration, this.Context.ConnectionStrings).Date);
                }
                else
                {
                    objHist.DateStatusChgd = this.StatusDateChg;
                }
            }
        }
        //Override Parent by Shivendu for MITS 9467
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
        #region Supplemental Fields Exposed
        //Supplementals are implemented in the base class but not exposed externally.
        //This allows the derived class to control whether the object appears to have
        //supplementals or not. 
        //Entity exposes Supplementals.
        internal override string OnBuildSuppTableName()
        {
            return "MEDIATION_SUPP";
        }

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
