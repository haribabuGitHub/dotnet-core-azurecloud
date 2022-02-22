namespace Claims.DataModel
{
    /// <summary>
    /// UMRList
    /// </summary>
    public class UmrList : DataCollection
    {
        internal UmrList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "UMR_ROW_ID";
            this.SQLFromTable = "SYNDICATE_UMR";
            this.TypeName = "UMR";
        }

        public new Umr this[int keyValue] { get { return base[keyValue] as Umr; } }
        public new Umr AddNew() { return base.AddNew() as Umr; }
        public Umr Add(Umr obj) { return base.Add(obj) as Umr; }
        public new Umr Add(int keyValue) { return base.Add(keyValue) as Umr; }
    }
}
