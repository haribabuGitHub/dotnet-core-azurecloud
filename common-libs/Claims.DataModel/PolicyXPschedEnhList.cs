namespace Claims.DataModel
{
    /// <summary>
    /// Description - Property Claim Schedule Info tab.
    /// </summary>
	public class PolicyXPschedEnhList : DataCollection
	{
        internal PolicyXPschedEnhList(bool isLocked, Context context)
            : base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"PSCHED_ROW_ID";
            this.SQLFromTable = "POLICY_X_PSCHED_ENH";
            this.TypeName = "PolicyXPschedEnh";
		}
        public new PolicyXPschedEnh this[int keyValue] { get { return base[keyValue] as PolicyXPschedEnh; } }
        public new PolicyXPschedEnh AddNew() { return base.AddNew() as PolicyXPschedEnh; }
        public PolicyXPschedEnh Add(PolicyXPschedEnh obj) { return base.Add(obj) as PolicyXPschedEnh; }
        public new PolicyXPschedEnh Add(int keyValue) { return base.Add(keyValue) as PolicyXPschedEnh; }
	}
}