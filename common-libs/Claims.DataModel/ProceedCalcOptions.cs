namespace Claims.DataModel
{
    /// <summary>
    /// Proceed Calculation Options
    /// </summary>
    /// <seealso cref="DataObject" />
    [Claims.DataModel.Summary("PROCEED_CALC_OPTIONS", "OPTION_ROW_ID")]
    public class ProceedCalcOptions : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"OptionRowId", "OPTION_ROW_ID"},
                                                        {"OptionName", "OPTION_NAME"},
                                                        {"OptionCode", "OPTION_CODE"},
                                                        {"ApplyFlag", "APPLY_FLAG"},
                                                        {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                                        {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
                                                        {"AddedByUser","ADDED_BY_USER"},
                                                        {"UpdatedByUser","UPDATED_BY_USER"}
                                    };

        /// <summary>
        /// Gets or sets the option row identifier.
        /// </summary>
        /// <value>
        /// The option row identifier.
        /// </value>
        public int OptionRowId { get { return GetFieldInt("OPTION_ROW_ID"); } set { SetField("OPTION_ROW_ID", value); } }
        /// <summary>
        /// Gets or sets the name of the option.
        /// </summary>
        /// <value>
        /// The name of the option.
        /// </value>
        public string OptionName { get { return GetFieldString("OPTION_NAME"); } set { SetField("OPTION_NAME", value); } }
        /// <summary>
        /// Gets or sets the option code.
        /// </summary>
        /// <value>
        /// The option code.
        /// </value>
        public string OptionCode { get { return GetFieldString("OPTION_CODE"); } set { SetField("OPTION_CODE", value); } }
        /// <summary>
        /// Gets or sets a value indicating whether [apply flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [apply flag]; otherwise, <c>false</c>.
        /// </value>
        public bool ApplyFlag { get { return GetFieldBool("APPLY_FLAG"); } set { SetField("APPLY_FLAG", value); } }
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

        /// <summary>
        /// Initializes a new instance of the <see cref="ProceedCalcOptions"/> class.
        /// </summary>
        /// <param name="isLocked">if set to <c>true</c> [is locked].</param>
        /// <param name="context">The context.</param>
        internal ProceedCalcOptions(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        /// <summary>
        /// Initializes this instance.
        /// </summary>
        new private void Initialize()
        {
            this.m_sTableName = "PROCEED_CALC_OPTIONS";
            this.KeyFieldName = "OPTION_ROW_ID";
            this.m_sFilterClause = "";
            bool bMetaInfoFullyPrepared = MetaInfo.IsFullyPrepared;
            base.InitFields(sFields);
            if (this.GetType().Name == "ProceedCalcOptions")
                base.Initialize();
            else
            {
                MetaInfo.IsFieldsPrepared = bMetaInfoFullyPrepared;
                MetaInfo.IsChildrenPrepared = bMetaInfoFullyPrepared;
            }
        }

        #region Supplemental Fields Exposed
        //Supplementals are implemented in the base class but not exposed externally.
        //This allows the derived class to control whether the object appears to have
        //supplementals or not. 
        //Entity exposes Supplementals.
        /// <summary>
        /// Gets the supplementals.
        /// </summary>
        /// <value>
        /// The supplementals.
        /// </value>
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