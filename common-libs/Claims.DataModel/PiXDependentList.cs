namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forPiXDependentList.
    /// </summary>
    public class PiXDependentList : DataCollection
    {
        internal PiXDependentList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "PI_DEP_ROW_ID";
            this.SQLFromTable = "PI_X_DEPENDENT";
            this.TypeName = "PiXDependent";
        }
        public new PiXDependent this[int keyValue] { get { return base[keyValue] as PiXDependent; } }
        public new PiXDependent AddNew() { return base.AddNew() as PiXDependent; }
        public PiXDependent Add(PiXDependent obj) { return base.Add(obj) as PiXDependent; }
        public new PiXDependent Add(int keyValue) { return base.Add(keyValue) as PiXDependent; }
    }
}