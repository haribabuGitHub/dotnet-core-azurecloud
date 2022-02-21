
namespace Claims.DataModel
{
    /// <summary>
    /// Instance for adjuster change history.
    /// </summary>
    [Claims.DataModel.Summary("ADJUSTER_CHANGE_HISTORY", "ADJ_HIST_ROW_ID", "AdjusterChangeHistory")]
    public class AdjusterChangeHistory : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"AdjusterHistRowId", "ADJ_HIST_ROW_ID"},
                                                        {"AdjusterRowId", "ADJUSTER_ROW_ID"},
                                                        {"AdjusterEId", "ADJUSTER_EID"},
                                                        {"ClaimId", "CLAIM_ID"},
                                                        {"ChangeDescription", "CHANGE_DESCRIPTION"},
                                                        {"AdjusterStatusCode", "STATUS_CODE"},
                                                        {"IsCurrentAdjusterChange", "IS_CURRENT_ADJ_CHANGE"},
                                                        {"AddedByUser", "ADDED_BY_USER"},
                                                        {"DttmRcdAdded", "DTTM_RCD_ADDED"}
        };

        /// <summary>
        /// Gets or sets the Adjuster History Row Id
        /// </summary>
        /// <value>
        /// The Adjuster History Row Id
        /// </value>
        public int AdjusterHistRowId { get { return GetFieldInt("ADJ_HIST_ROW_ID"); } set { SetField("ADJ_HIST_ROW_ID", value); } }

        /// <summary>
        /// Gets or sets the related Claim Adjuster Row Id
        /// </summary>
        /// <value>
        /// The Claim Adjuster Row Id
        /// </value>
        public int AdjusterRowId { get { return GetFieldInt("ADJUSTER_ROW_ID"); } set { SetField("ADJUSTER_ROW_ID", value); } }

        /// <summary>
        /// Gets or sets the Adjuster Entity Id
        /// </summary>
        /// <value>
        /// The Adjsuter Entity Id
        /// </value>
        public int AdjusterEId { get { return GetFieldInt("ADJUSTER_EID"); } set { SetField("ADJUSTER_EID", value); } }

        /// <summary>
        /// Gets or sets the Claim Identifier
        /// </summary>
        /// <value>
        /// The Claim Identifier
        /// </value>
        public int ClaimId { get { return GetFieldInt("CLAIM_ID"); } set { SetField("CLAIM_ID", value); } }

        /// <summary>
        /// Gets or sets the change description.
        /// </summary>
        /// <value>
        /// The change description.
        /// </value>
        public string ChangeDescription { get { return GetFieldString("CHANGE_DESCRIPTION"); } set { SetField("CHANGE_DESCRIPTION", value); } }

        /// <summary>
        /// Gets or sets the Adjuster Status Code
        /// </summary>
        /// <value>
        /// The Adjuster Status Code
        /// </value>
        [ExtendedTypeAttribute(RMExtType.Code, "ADJUSTER_STATUS")]
        public int AdjusterStatusCode { get { return GetFieldInt("STATUS_CODE"); } set { SetField("STATUS_CODE", value); } }

        /// <summary>
        /// Gets or sets the field if current adjuster change.
        /// </summary>
        /// <value>
        /// The current adjuster change flag.
        /// </value>
        public int IsCurrentAdjusterChange { get { return GetFieldInt("IS_CURRENT_ADJ_CHANGE"); } set { SetField("IS_CURRENT_ADJ_CHANGE", value); } }

        /// <summary>
        /// Gets or sets the Record added date and time.
        /// </summary>
        /// <value>
        /// The Record added date and time.
        /// </value>
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }

        /// <summary>
        /// Gets or sets the adding user.
        /// </summary>
        /// <value>
        /// The adding user.
        /// </value>
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }

        #endregion

        internal AdjusterChangeHistory(bool isLocked, Context context)
         : base(isLocked, context)
        {
            this.Initialize();
        }
        new private void Initialize()
        {
            this.m_sTableName = "ADJUSTER_CHANGE_HISTORY";
            this.KeyFieldName = "ADJ_HIST_ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            this.m_sParentClassName = "ClaimAdjuster";
            base.Initialize();

        }
    }
}
