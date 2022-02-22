using Claims.Common;
namespace Claims.DataModel
{
    /// <summary>
    /// Adjudication
    /// </summary>
    /// <seealso cref="DataObject" /> 
    [Claims.DataModel.Summary("ADJUDICATION", "ADJUDICATION_ROW_ID")]
    public class Adjudication : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"AdjudicationRowId", "ADJUDICATION_ROW_ID"},
                                                        {"PolicyId", "POLICY_ID"},
                                                        {"ClaimId", "CLAIM_ID"},
                                                        {"PolcvgRowId", "POLCVG_ROW_ID" },
                                                        {"CertifiedDob", "CERTIFIED_DOB" },
                                                        {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                                        {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
                                                        {"AddedByUser","ADDED_BY_USER"},
                                                        {"UpdatedByUser","UPDATED_BY_USER"}
                                    };

        /// <summary>
        /// Gets or sets the adjudication row identifier.
        /// </summary>
        /// <value>
        /// The adjudication row identifier.
        /// </value>
        public int AdjudicationRowId { get { return GetFieldInt("ADJUDICATION_ROW_ID"); } set { SetField("ADJUDICATION_ROW_ID", value); } }

        /// <summary>
        /// Gets or sets the policy identifier.
        /// </summary>
        /// <value>
        /// The policy identifier.
        /// </value>
        public int PolicyId { get { return GetFieldInt("POLICY_ID"); } set { SetField("POLICY_ID", value); } }

        /// <summary>
        /// Gets or sets the claim identifier.
        /// </summary>
        /// <value>
        /// The claim identifier.
        /// </value>
        public int ClaimId { get { return GetFieldInt("CLAIM_ID"); } set { SetField("CLAIM_ID", value); } }

        /// <summary>
        /// Gets or sets the certified date of birth.
        /// </summary>
        /// <value>
        /// The certified date of birth.
        /// </value>
        public string CertifiedDob { get { return GetFieldString("CERTIFIED_DOB"); } set { SetField("CERTIFIED_DOB", Conversion.GetDate(value)); } }

        /// <summary>
        /// Gets or sets the claim identifier.
        /// </summary>
        /// <value>
        /// The claim identifier.
        /// </value>
        public int PolcvgRowId { get { return GetFieldInt("POLCVG_ROW_ID"); } set { SetField("POLCVG_ROW_ID", value); } }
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

        private readonly string[,] sChildren = {{"AdjudicationClaimAmountsList","AdjudicationClaimAmountsList"},
                                                            {"AdjudicationXDesigneeList","AdjudicationXDesigneeList"},
                                                            {"AdjudicationXCoverageList","AdjudicationXCoverageList"}
                                                            };
        internal Adjudication(bool isLocked, Context context)
           : base(isLocked, context)
        {
            Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "ADJUDICATION";
            this.KeyFieldName = "ADJUDICATION_ROW_ID";
            this.m_sFilterClause = "";

            base.InitFields(sFields);
            base.InitChildren(sChildren);
            this.m_sParentClassName = "";
            base.Initialize();
        }

        override internal void OnChildPostSave(string childName, IDataModel childValue, bool isNew)
        {
            if (isNew)
            {
                switch (childName)
                {
                    case "AdjudicationXDesigneeList":
                        foreach (AdjudicationXDesignee item in (childValue as AdjudicationXDesigneeList))
                            item.AdjudicationRowId = this.AdjudicationRowId;
                        break;
                    case "AdjudicationClaimAmountsList":
                        foreach (AdjudicationClaimAmounts item in (childValue as AdjudicationClaimAmountsList))
                            item.AdjudicationRowId = this.AdjudicationRowId;
                        break;
                    case "AdjudicationXCoverageList":
                        foreach (AdjudicationXCoverage item in (childValue as AdjudicationXCoverageList))
                            item.AdjudicationRowId = this.AdjudicationRowId;
                        break;
                }
            }

            (childValue as IPersistence)?.Save();
        }

        internal override void OnChildItemAdded(string childName, IDataModel itemValue)
        {
            switch (childName)
            {
                case "AdjudicationXDesigneeList":
                    itemValue.Parent = this;
                    (itemValue as AdjudicationXDesignee).AdjudicationRowId = this.AdjudicationRowId;
                    (itemValue as AdjudicationXDesignee).Parent = this;
                    break;
                case "AdjudicationClaimAmountsList":
                    itemValue.Parent = this;
                    (itemValue as AdjudicationClaimAmounts).AdjudicationRowId = this.AdjudicationRowId;
                    break;
                case "AdjudicationXCoverageList":
                    itemValue.Parent = this;
                    (itemValue as AdjudicationXCoverage).AdjudicationRowId = this.AdjudicationRowId;
                    (itemValue as AdjudicationXCoverage).Parent = this;
                    break;
            }
        }

        public AdjudicationClaimAmountsList AdjudicationClaimAmountsList
        {
            get
            {
                AdjudicationClaimAmountsList objList = base.m_Children["AdjudicationClaimAmountsList"] as AdjudicationClaimAmountsList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = this.KeyFieldName + "=" + this.KeyFieldValue;
                return objList;
            }
        }

        public AdjudicationXDesigneeList AdjudicationXDesigneeList
        {
            get
            {
                AdjudicationXDesigneeList objList = base.m_Children["AdjudicationXDesigneeList"] as AdjudicationXDesigneeList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = this.KeyFieldName + "=" + this.KeyFieldValue;
                return objList;
            }
        }

        public AdjudicationXCoverageList AdjudicationXCoverageList
        {
            get
            {
                AdjudicationXCoverageList objList = base.m_Children["AdjudicationXCoverageList"] as AdjudicationXCoverageList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = this.KeyFieldName + "=" + this.KeyFieldValue;
                return objList;
            }
        }
    }
}