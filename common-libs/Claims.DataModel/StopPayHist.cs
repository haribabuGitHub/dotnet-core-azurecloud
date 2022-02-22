namespace Claims.DataModel
{
    [Claims.DataModel.Summary("STOP_PAY_HIST", "STOP_PAY_ROW_ID", "StatusCode")]
    public class StopPayHist : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"StopPayRowId", "STOP_PAY_ROW_ID"},
                                                        {"DateStatusChgd","DATE_STATUS_CHGD"},
                                                        {"StatusCode", "STATUS_CODE"},
                                                        {"StatusChgdBy", "STATUS_CHGD_BY"},
                                                        {"ReasonCode","REASON_CODE"},
                                                        {"TransId","TRANS_ID"},
                                                        {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                                        {"StopPayReason","STOP_PAY_REASON"}



        };

        public int StopPayRowId { get { return GetFieldInt("STOP_PAY_ROW_ID"); } set { SetField("STOP_PAY_ROW_ID", value); } }
        public string DateStatusChgd { get { return GetFieldString("DATE_STATUS_CHGD"); } set { SetField("DATE_STATUS_CHGD", value); } }
        public int StatusCode { get { return GetFieldInt("STATUS_CODE"); } set { SetField("STATUS_CODE", value); } }
        public string StatusChgdBy { get { return GetFieldString("STATUS_CHGD_BY"); } set { SetField("STATUS_CHGD_BY", value); } }
        public int ReasonCode { get { return GetFieldInt("REASON_CODE"); } set { SetField("REASON_CODE", value); } }
        public int TransId { get { return GetFieldInt("TRANS_ID"); } set { SetField("TRANS_ID", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string StopPayReason { get { return GetFieldString("STOP_PAY_REASON"); } set { SetField("STOP_PAY_REASON", value); } }
        #endregion

        internal StopPayHist(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }
        new private void Initialize()
        {
            this.m_sTableName = "STOP_PAY_HIST";
            this.KeyFieldName = "STOP_PAY_ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            this.m_sParentClassName = "Funds";
            base.Initialize();
        }
    }
}