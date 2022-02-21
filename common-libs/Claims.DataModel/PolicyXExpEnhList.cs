namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forPolicyXExpEnhList.
    /// </summary>
    public class PolicyXExpEnhList : DataCollection
    {
        internal PolicyXExpEnhList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "EXPOSURE_ID";
            this.SQLFromTable = "POLICY_X_EXP_ENH";

            this.TypeName = "PolicyXExpEnh";
        }
        public new PolicyXExpEnh this[int keyValue] { get { return base[keyValue] as PolicyXExpEnh; } }
        public new PolicyXExpEnh AddNew() { return base.AddNew() as PolicyXExpEnh; }
        public PolicyXExpEnh Add(PolicyXExpEnh obj) { return base.Add(obj) as PolicyXExpEnh; }
        public new PolicyXExpEnh Add(int keyValue) { return base.Add(keyValue) as PolicyXExpEnh; }
    }
}