namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for PropertyQuotations.
    /// </summary>
    [Claims.DataModel.Summary("CLAIM_QUOTATIONS_DETAILS", "ITEM_NUMBER")]
    public class QuotationDetails : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                        {"ItemNumber","ITEM_NUMBER"},
                                        {"PartName","PART_NAME"},
                                       {"QuotationId","QUOTATION_ID"},
                                       {"Description","DESCRIPTION"},
                                       {"Quantity","QUANTITY"},
                                       {"UnitPrice","UNIT_PRICE"},
                                       {"DiscountInPercent","DISCOUNT_IN_PERCENT"},
                                       {"DiscountInAmount","DISCOUNT_IN_AMOUNT"},
                                        {"TaxInPercent","TAX_IN_PERCENT"},
                                        {"Notes","NOTES"},
                                        {"TotalAmount","TOTAL_AMOUNT"},
                                        {"NotesHTML","NOTES_HTML"},

        };

        public int ItemNumber { get { return GetFieldInt("ITEM_NUMBER"); } set { SetField("ITEM_NUMBER", value); } }
        public string PartName { get { return GetFieldString("PART_NAME"); } set { SetField("PART_NAME", value); } }
        public int QuotationId { get { return GetFieldInt("QUOTATION_ID"); } set { SetField("QUOTATION_ID", value); } }
        public string Description { get { return GetFieldString("DESCRIPTION"); } set { SetField("DESCRIPTION", value); } }
        public double Quantity { get { return GetFieldDouble("QUANTITY"); } set { SetField("QUANTITY", value); } }
        public double UnitPrice { get { return GetFieldDouble("UNIT_PRICE"); } set { SetField("UNIT_PRICE", value); } }
        public double DiscountInPercent { get { return GetFieldDouble("DISCOUNT_IN_PERCENT"); } set { SetField("DISCOUNT_IN_PERCENT", value); } }
        public double DiscountInAmount { get { return GetFieldDouble("DISCOUNT_IN_AMOUNT"); } set { SetField("DISCOUNT_IN_AMOUNT", value); } }
        public double TaxInPercent { get { return GetFieldDouble("TAX_IN_PERCENT"); } set { SetField("TAX_IN_PERCENT", value); } }
        public string Notes { get { return GetFieldString("NOTES"); } set { SetField("NOTES", value); } }
        public double TotalAmount { get { return GetFieldDouble("TOTAL_AMOUNT"); } set { SetField("TOTAL_AMOUNT", value); } }
        public string NotesHTML { get { return GetFieldString("NOTES_HTML"); } set { SetField("NOTES_HTML", value); } }

        #endregion

        internal QuotationDetails(bool isLocked, Context context) : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "CLAIM_QUOTATIONS_DETAILS";
            this.KeyFieldName = "ITEM_NUMBER";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            this.m_sParentClassName = "ClaimXQuotation";
            base.Initialize();
        }
    }
}