using Claims.Common;

namespace Claims.DataModel
{
    [Claims.DataModel.Summary("POLICY_X_UNIT", "POLICY_UNIT_ROW_ID")]
    public class PolicyXUnit : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"PolicyUnitRowId", "POLICY_UNIT_ROW_ID"},
                                                        {"UnitId", "UNIT_ID"},
                                                        {"PolicyId", "POLICY_ID"},
                                                        {"UnitType", "UNIT_TYPE"},
                                                        {"UnitNumber", "UNIT_NUMBER"},
                                                        {"UnitRiskLoc", "UNIT_RISK_LOC"},
                                                        {"UnitRiskSubLoc", "UNIT_RISK_SUB_LOC"},
                                                        {"SiteSeqNumber", "SITE_SEQ_NUMBER"},
                                                        {"Product", "PRODUCT"},
                                                        {"INSLine", "INS_LINE"},
                                                        {"StatUnitNumber", "STAT_UNIT_NUMBER"},
                                                        {"UnitPremium", "UNIT_PREM"},
                                                        {"EffectiveDate", "EFFECTIVE_DATE"},
                                                        {"ExpirationDate", "EXPIRATION_DATE"},
                                                        {"AddedByUser", "ADDED_BY_USER"},
                                                        {"UpdatedByUser", "UPDATED_BY_USER"},
                                                        {"DttmRcdAdded", "DTTM_RCD_ADDED"},
                                                        {"DttmRcdLastUpd", "DTTM_RCD_LAST_UPD"},
                                                        { "ITCRate","ITC_RATE"}

        };

        public double ITCRate { get { return GetFieldDouble("ITC_RATE"); } set { SetField("ITC_RATE", value); } }
        public int PolicyUnitRowId { get { return GetFieldInt("POLICY_UNIT_ROW_ID"); } set { SetField("POLICY_UNIT_ROW_ID", value); } }

        public int UnitId { get { return GetFieldInt("UNIT_ID"); } set { SetField("UNIT_ID", value); } }
        public int PolicyId { get { return GetFieldInt("POLICY_ID"); } set { SetField("POLICY_ID", value); } }
        public string UnitType { get { return GetFieldString("UNIT_TYPE"); } set { SetField("UNIT_TYPE", value); } }
        // psharma Jira 12759 start
        public string UnitNumber { get { return GetFieldString("UNIT_NUMBER"); } set { SetField("UNIT_NUMBER", value); } }
        public string UnitRiskLoc { get { return GetFieldString("UNIT_RISK_LOC"); } set { SetField("UNIT_RISK_LOC", value); } }
        public string UnitRiskSubLoc { get { return GetFieldString("UNIT_RISK_SUB_LOC"); } set { SetField("UNIT_RISK_SUB_LOC", value); } }
        public string SiteSeqNumber { get { return GetFieldString("SITE_SEQ_NUMBER"); } set { SetField("SITE_SEQ_NUMBER", value); } }
        public string Product { get { return GetFieldString("PRODUCT"); } set { SetField("PRODUCT", value); } }
        public string INSLine { get { return GetFieldString("INS_LINE"); } set { SetField("INS_LINE", value); } }
        public string StatUnitNumber { get { return GetFieldString("STAT_UNIT_NUMBER"); } set { SetField("STAT_UNIT_NUMBER", value); } }
        public double UnitPremium { get { return GetFieldDouble("UNIT_PREM"); } set { SetField("UNIT_PREM", value); } }
        public string EffectiveDate { get { return GetFieldString("EFFECTIVE_DATE"); } set { SetField("EFFECTIVE_DATE", Conversion.GetDate(value)); } }
        public string ExpirationDate { get { return GetFieldString("EXPIRATION_DATE"); } set { SetField("EXPIRATION_DATE", Conversion.GetDate(value)); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        // psharma Jira 12759 end
        #endregion
        private readonly string[,] sChildren = {
                                      { "PsDownloadXMLDataList", "PsDownloadXMLDataList" }
                                     };

        public PsDownloadXmlDataList PsDownloadXMLDataList
        {
            get
            {
                PsDownloadXmlDataList objList = base.m_Children["PsDownloadXMLDataList"] as PsDownloadXmlDataList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = PsDownloadXmlData.ParentKeyFieldName + "=" + this.KeyFieldValue + " AND " + PsDownloadXmlData.ParentNameFieldName + "=" + this.Context.LocalCache.GetTableId(this.Table);
                return objList;
            }
        }

        internal override void OnChildItemAdded(string childName, IDataModel itemValue)
        {
            switch (childName)
            {
                case "PsDownloadXMLDataList":
                    (itemValue as PsDownloadXmlData).TableRowID = this.PolicyUnitRowId;
                    (itemValue as PsDownloadXmlData).TableID = this.Context.LocalCache.GetTableId(typeof(PolicyXUnit).Name);
                    break;

            }
            base.OnChildItemAdded(childName, itemValue);
        }

        override internal void OnChildPostSave(string childName, IDataModel childValue, bool isNew)
        {
            switch (childName)
            {

                case "PsDownloadXMLDataList":
                    if (isNew)
                        foreach (PsDownloadXmlData item in (childValue as PsDownloadXmlDataList))
                        {
                            item.TableRowID = this.PolicyUnitRowId;
                            item.TableID = this.Context.LocalCache.GetTableId(this.Table);
                        }
                    (childValue as IPersistence).Save();
                    break;


            }
            base.OnChildPostSave(childName, childValue, isNew);
        }



        internal PolicyXUnit(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "POLICY_X_UNIT";
            this.KeyFieldName = "POLICY_UNIT_ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            base.InitChildren(sChildren);
            this.m_sParentClassName = "Policy";
            base.Initialize();
        }
    }
}