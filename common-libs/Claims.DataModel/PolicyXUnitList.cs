namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for PolicyXUnitList.
    /// </summary>
    public class PolicyXUnitList : DataCollection
    {
        internal PolicyXUnitList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "POLICY_UNIT_ROW_ID";
            this.SQLFromTable = "POLICY_X_UNIT";

            this.TypeName = "PolicyXUnit";
        }
        public new PolicyXUnit this[int keyValue] { get { return base[keyValue] as PolicyXUnit; } }
        public new PolicyXUnit AddNew() { return base.AddNew() as PolicyXUnit; }
        public PolicyXUnit Add(UnitXClaim obj) { return base.Add(obj) as PolicyXUnit; }
        public new PolicyXUnit Add(int keyValue) { return base.Add(keyValue) as PolicyXUnit; }
    }
}

