namespace Claims.DataModel
{
    public class TitersInformationList : DataCollection
    {
        internal TitersInformationList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "OHM_TITER_ROW_ID";
            this.SQLFromTable = "OHM_EMP_TITERS";
            this.TypeName = "Titers";
        }
        public new Titers this[int keyValue] { get { return base[keyValue] as Titers; } }
        public new Titers AddNew() { return base.AddNew() as Titers; }
        public Titers Add(Titers obj) { return base.Add(obj) as Titers; }
        public new Titers Add(int keyValue) { return base.Add(keyValue) as Titers; }
    }
}
