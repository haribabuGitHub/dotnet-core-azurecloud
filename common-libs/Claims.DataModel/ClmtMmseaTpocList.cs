namespace Claims.DataModel
{
    public class ClmtMmseaTpocList : DataCollection
    {

        internal ClmtMmseaTpocList(bool isLocked, Context context)
            : base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "TPOC_ROW_ID";
            this.SQLFromTable = "CLMT_MMSEA_TPOC";
            this.TypeName = "ClmtMmseaTpoc";
		}

        public new ClmtMmseaTpoc this[int keyValue] { get { return base[keyValue] as ClmtMmseaTpoc; } }
        public new ClmtMmseaTpoc AddNew() { return base.AddNew() as ClmtMmseaTpoc; }
        public ClmtMmseaTpoc Add(ClmtMmseaTpoc obj) { return base.Add(obj) as ClmtMmseaTpoc; }
        public new ClmtMmseaTpoc Add(int keyValue) { return base.Add(keyValue) as ClmtMmseaTpoc; }
    }
}