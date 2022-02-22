using System.Linq;

namespace Claims.DataModel
{
    [Claims.DataModel.Summary("FUNDS_AUTO_GST", "ROW_ID", "RowId")]
    public class FundsAutoGst : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                        {"AutoTransId", "AUTO_TRANS_ID"},
                                        {"RowId", "ROW_ID"},
                                        {"GSTRate", "GST_RATE"},
                                        {"ITCPayee", "ITC_PAYEE"},
                                        {"ITCInsurer", "ITC_INSURER"},
                                        {"DescAdjAmount", "DESC_ADJ_AMT"},
                                         {"IncAdjAmt", "INC_ADJ_AMT"},
                                        {"GSTAmount", "GST_AMOUNT"},
                                        {"ITCInsurerAmount", "ITC_INS_AMOUNT"},
            {"ITCPayeeAmt", "ITC_PAYEE_AMT"},
            {"FundsAmtExcGST", "FUNDS_AMT_EXC_GST"},
            {"FundsAmtIncGST", "FUNDS_AMT_INC_GST"},
            {"ExcessInsurance", "EXCESS_INSURANCE"}
        };

        public double ExcessInsurance { get { return GetFieldDouble("EXCESS_INSURANCE"); } set { SetField("EXCESS_INSURANCE", value); } }
        public double GSTRate { get { return GetFieldDouble("GST_RATE"); } set { SetField("GST_RATE", value); } }
        public double ITCPayee { get { return GetFieldDouble("ITC_PAYEE"); } set { SetField("ITC_PAYEE", value); } }
        public double ITCInsurer { get { return GetFieldDouble("ITC_INSURER"); } set { SetField("ITC_INSURER", value); } }
        public double DescAdjAmount { get { return GetFieldDouble("DESC_ADJ_AMT"); } set { SetField("DESC_ADJ_AMT", value); } }
        public double IncAdjAmt { get { return GetFieldDouble("INC_ADJ_AMT"); } set { SetField("INC_ADJ_AMT", value); } }

        public double GSTAmount { get { return GetFieldDouble("GST_AMOUNT"); } set { SetField("GST_AMOUNT", value); } }
        public double ITCInsurerAmount { get { return GetFieldDouble("ITC_INS_AMOUNT"); } set { SetField("ITC_INS_AMOUNT", value); } }
        public double ITCPayeeAmt { get { return GetFieldDouble("ITC_PAYEE_AMT"); } set { SetField("ITC_PAYEE_AMT", value); } }
        public double FundsAmtExcGST { get { return GetFieldDouble("FUNDS_AMT_EXC_GST"); } set { SetField("FUNDS_AMT_EXC_GST", value); } }
        public double FundsAmtIncGST { get { return GetFieldDouble("FUNDS_AMT_INC_GST"); } set { SetField("FUNDS_AMT_INC_GST", value); } }

        public int AutoTransId { get { return GetFieldInt("AUTO_TRANS_ID"); } set { SetField("AUTO_TRANS_ID", value); } }
        public int RowId { get { return GetFieldInt("ROW_ID"); } set { SetField("ROW_ID", value); } }


        #endregion

        internal FundsAutoGst(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "FUNDS_AUTO_GST";
            this.KeyFieldName = "ROW_ID";
            this.m_sFilterClause = string.Empty;
            base.InitFields(sFields);
            this.m_sParentClassName = "";
            base.Initialize();
        }
        public void MoveToAutoTransId(int autotransid)
        {
            if (autotransid > 0)
            {
                int iGSTRowId = Context.DbConnLookup.ExecuteInt("SELECT ROW_ID FROM FUNDS_AUTO_GST WHERE  AUTO_TRANS_ID =  " + autotransid);
                if (iGSTRowId > 0)
                {
                    this.MoveTo(iGSTRowId);
                }
            }
        }
        
        public FundsGst CreateAutoGSTClone()
        {
            FundsGst objFundsGST = Context.Factory.GetDataModelObject("FundsGST", true) as FundsGst;
            foreach (var sFieldName in
            from string sFieldName in this.m_Fields
            where objFundsGST.m_Fields.ContainsField(sFieldName)
            select sFieldName)
            {
                objFundsGST.m_Fields[sFieldName] = this.m_Fields[sFieldName];
            }

            objFundsGST.RowId = 0;
            objFundsGST.DataChanged = true;
            return objFundsGST;
        }

    }
}
