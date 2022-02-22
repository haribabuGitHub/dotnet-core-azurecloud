namespace Claims.DataModel
{
    public class ClaimXInsuredUnitList : DataCollection
    {
        internal ClaimXInsuredUnitList(bool isLocked, Context context)
            : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "ROW_ID";
            this.SQLFromTable = "CLAIM_X_INSUREDUNIT";
            this.TypeName = "ClaimXInsuredUnit";
        }

        public new ClaimXInsuredUnit this[int keyValue] { get { return base[keyValue] as ClaimXInsuredUnit; } }
        public new ClaimXInsuredUnit AddNew() { return base.AddNew() as ClaimXInsuredUnit; }
        public ClaimXInsuredUnit Add(ClaimXInsuredUnit obj) { return base.Add(obj) as ClaimXInsuredUnit; }
        public new ClaimXInsuredUnit Add(int keyValue) { return base.Add(keyValue) as ClaimXInsuredUnit; }
    }
}