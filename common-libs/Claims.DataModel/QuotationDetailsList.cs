namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for PropertyQuotationsList.
    /// </summary>
    public class QuotationDetailsList : DataCollection
    {
        internal QuotationDetailsList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "ITEM_NUMBER";
            this.SQLFromTable = "CLAIM_QUOTATIONS_DETAILS";

            this.TypeName = "QuotationDetails";
        }
        public new QuotationDetails this[int keyValue] { get { return base[keyValue] as QuotationDetails; } }
        public new QuotationDetails AddNew() { return base.AddNew() as QuotationDetails; }
    }
}