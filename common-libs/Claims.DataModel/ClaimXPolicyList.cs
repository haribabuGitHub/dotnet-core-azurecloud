namespace Claims.DataModel
{
    public class ClaimXPolicyList : DataCollection
    {
        internal ClaimXPolicyList(bool isLocked, Context context)
            : base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"ROW_ID";
            this.SQLFromTable = "CLAIM_X_POLICY";
            this.TypeName = "ClaimXPolicy";
		}
        public new ClaimXPolicy this[int keyValue] { get { return base[keyValue] as ClaimXPolicy; } }
        public new ClaimXPolicy AddNew() { return base.AddNew() as ClaimXPolicy; }
        public ClaimXPolicy Add(UnitXClaim obj) { return base.Add(obj) as ClaimXPolicy; }
        public new ClaimXPolicy Add(int keyValue) { return base.Add(keyValue) as ClaimXPolicy; }
    }
}