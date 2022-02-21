namespace Claims.DataModel
{
    public class HoldReasonList : DataCollection
    {
        internal HoldReasonList(bool isLocked, Context context)
            : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "ROW_ID";
            this.SQLFromTable = "HOLD_REASON";

            this.TypeName = "HoldReason";
        }
        public new HoldReason this[int keyValue] { get { return base[keyValue] as HoldReason; } }
        public new HoldReason AddNew() { return base.AddNew() as HoldReason; }
        public HoldReason Add(HoldReason obj) { return base.Add(obj) as HoldReason; }
        public new HoldReason Add(int keyValue) { return base.Add(keyValue) as HoldReason; }
    }
}