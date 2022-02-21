namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forPiXMMIHistList.
    /// </summary>
    public class PiXmmiHistList : DataCollection
    {
        internal PiXmmiHistList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "PI_X_MMIROW_ID";
            this.SQLFromTable = "PI_X_MMI_HIST";

            this.TypeName = "PiXMMIHist";
        }
        public new PiXmmiHist this[int keyValue] { get { return base[keyValue] as PiXmmiHist; } }
        public new PiXmmiHist AddNew() { return base.AddNew() as PiXmmiHist; }
        public PiXmmiHist Add(PiXmmiHist obj) { return base.Add(obj) as PiXmmiHist; }
        public new PiXmmiHist Add(int keyValue) { return base.Add(keyValue) as PiXmmiHist; }
    }
}