namespace Claims.DataModel
{
    using Claims.Common;
    /// <summary>
    /// Adjudication_X_Coverage
    /// </summary>
    /// <seealso cref="DataObject" />
    [Claims.DataModel.Summary("ADJUDICATION_X_COVERAGE", "ADJUDICATION_X_COVERAGE_ROW_ID")]
    public class AdjudicationXCoverage : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"AdjudicationXCoverageRowId", "ADJUDICATION_X_COVERAGE_ROW_ID"},
                                                        {"AdjudicationRowId", "ADJUDICATION_ROW_ID"},
                                                        {"DesigneeRowId", "DESIGNEE_ROW_ID"},
                                                        {"Contestable","CONTESTABLE"},                                                        
                                                        {"AdjudicationDecision","ADJUDICATION_DECISION"},
                                                        {"StatusReason","STATUS_REASON"},
                                                        {"PendingUCPDate","PENDING_UCP_DATE"},
                                                        {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                                        {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
                                                        {"AddedByUser","ADDED_BY_USER"},
                                                        {"UpdatedByUser","UPDATED_BY_USER"}
                                    };          
        public int AdjudicationXCoverageRowId { get { return GetFieldInt("ADJUDICATION_X_COVERAGE_ROW_ID"); } set { SetField("ADJUDICATION_X_COVERAGE_ROW_ID", value); } }
        public int DesigneeRowId { get { return GetFieldInt("DESIGNEE_ROW_ID"); } set { SetField("DESIGNEE_ROW_ID", value); } }
        public int AdjudicationRowId { get { return GetFieldInt("ADJUDICATION_ROW_ID"); } set { SetField("ADJUDICATION_ROW_ID", value); } }
        public bool Contestable { get { return GetFieldBool("CONTESTABLE"); } set { SetField("CONTESTABLE", value); } }
        public int AdjudicationDecision { get { return GetFieldInt("ADJUDICATION_DECISION"); } set { SetField("ADJUDICATION_DECISION", value); } }        
        public int StatusReason { get { return GetFieldInt("STATUS_REASON"); } set { SetField("STATUS_REASON", value); } }        
        public string PendingUCPDate { get { return GetFieldString("PENDING_UCP_DATE"); } set { SetField("PENDING_UCP_DATE", Conversion.GetDate(value)); } }
        /// <summary>
        /// Gets or sets the date added. 
        /// </summary>
        /// <value>
        /// Added Date.
        /// </value>
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        /// <summary>
        /// Gets or sets the date updated. 
        /// </summary>
        /// <value>
        /// Updated Date.
        /// </value>
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        /// <summary>
        /// Gets or sets the user added. 
        /// </summary>
        /// <value>
        /// Added User.
        /// </value>
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        /// <summary>
        /// Gets or sets the user updated. 
        /// </summary>
        /// <value>
        /// Updated User.
        /// </value>
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        #endregion

        internal AdjudicationXCoverage(bool isLocked, Context context)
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
                    base.Parent = Context.Factory.GetDataModelObject("Adjudication", true);
                    m_isParentStale = false;
                    if (this.AdjudicationRowId != 0)
                        (base.Parent as DataObject).MoveTo(this.AdjudicationRowId);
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
            this.m_sTableName = "ADJUDICATION_X_COVERAGE";
            this.KeyFieldName = "ADJUDICATION_X_COVERAGE_ROW_ID";
            this.m_sFilterClause = "";
            this.m_sParentClassName = "Adjudication";
            base.InitFields(sFields);
            if (this.GetType().Name == "Adjudication")
            {
                base.Initialize();
            }
        }        
    }
}