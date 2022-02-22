namespace Claims.DataModel
{
    using System;
    [Claims.DataModel.Summary("FUNDS_LSS", "ROW_ID")]
    public class FundsLss:DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                        {"RowId", "ROW_ID"},
                                        {"TransId", "TRANS_ID"},
                                        {"LSSInvoiceFinalDate", "LSS_INV_FINAL_DATE"},
                                        {"LssInvoiceRequestedAmount", "LSS_INV_REQ_AMT"},
                                        {"LssApprovedAmount", "LSS_APPROVED_AMT"},
                                        {"LssPayDiscount", "LSS_PAY_DISCOUNT"},
                                        {"IsLssFeeFlag", "IS_LSS_FEE_FLAG"}
                                    };

        public int RowId { get { return GetFieldInt("ROW_ID"); } set { SetField("ROW_ID", value); } }
        public int TransId { get { return GetFieldInt("TRANS_ID"); } set { SetField("TRANS_ID", value); } }
        public string LSSInvoiceFinalDate { get { return GetFieldString("LSS_INV_FINAL_DATE"); } set { SetField("LSS_INV_FINAL_DATE", Common.Conversion.GetDate(value)); } }
        public double LssInvoiceRequestedAmount { get { return GetFieldDouble("LSS_INV_REQ_AMT"); } set { SetField("LSS_INV_REQ_AMT", value); } }
        public double LssApprovedAmount { get { return GetFieldDouble("LSS_APPROVED_AMT"); } set { SetField("LSS_APPROVED_AMT", value); } }
        public double LssPayDiscount { get { return GetFieldDouble("LSS_PAY_DISCOUNT"); } set { SetField("LSS_PAY_DISCOUNT", value); } }
        public bool IsLssFeeFlag { get { return GetFieldBool("IS_LSS_FEE_FLAG"); } set { SetField("IS_LSS_FEE_FLAG", value); } }
        #endregion

          internal FundsLss(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }       

        new private void Initialize()
        {
            this.m_sTableName = "FUNDS_LSS";
            this.KeyFieldName = "ROW_ID";
            this.m_sFilterClause = "";
            this.m_sParentClassName = "Funds";
            base.InitFields(sFields);
            base.Initialize();
        }

        public void MoveToTransId(int transId)
        {
            int iRowId = Context.DbConnLookup.ExecuteInt(String.Format("SELECT ROW_ID FROM {0} WHERE TRANS_ID = {1}", this.m_sTableName, transId));
            if (iRowId > 0)
            {
                this.MoveTo(iRowId);
            }
        }
    }
}