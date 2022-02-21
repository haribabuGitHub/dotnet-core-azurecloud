namespace Claims.DataModel
{
    public class ClaimXQuotationList : DataCollection
    {
        internal ClaimXQuotationList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "QUOTATION_ID";
            this.SQLFromTable = "CLAIM_X_QUOTATION";
            this.TypeName = "ClaimXQuotation";
        }
        public new ClaimXQuotation this[int keyValue] { get { return base[keyValue] as ClaimXQuotation; } }
        public new ClaimXQuotation AddNew() { return base.AddNew() as ClaimXQuotation; }
        public ClaimXQuotation Add(DemandOffer obj) { return base.Add(obj) as ClaimXQuotation; }
        public new ClaimXQuotation Add(int keyValue) { return base.Add(keyValue) as ClaimXQuotation; }
        internal void SetClaimObject(int keyValue, ClaimXQuotation objClaim) { base.m_keySet[keyValue] = objClaim; }
    }
}