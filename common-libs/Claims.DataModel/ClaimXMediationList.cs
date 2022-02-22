namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for ClaimXArbitrationList.
    /// </summary>
    public class ClaimXMediationList : DataCollection
    {
        internal ClaimXMediationList(bool isLocked, Context context)
            : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "MEDIATION_ROW_ID";
            this.SQLFromTable = "CLAIM_X_MEDIATION";
            this.TypeName = "ClaimXMediation";
        }

        public new ClaimXMediation this[int keyValue] { get { return base[keyValue] as ClaimXMediation; } }
        public new ClaimXMediation AddNew() { return base.AddNew() as ClaimXMediation; }
        public ClaimXMediation Add(ClaimXMediation obj) { return base.Add(obj) as ClaimXMediation; }
        public new ClaimXMediation Add(int keyValue) { return base.Add(keyValue) as ClaimXMediation; }
    }
}
