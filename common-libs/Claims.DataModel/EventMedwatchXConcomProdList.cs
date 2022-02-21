namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forEvXConcomProdList.
    /// </summary>
    public class EvXConcomProdList : DataCollection
    {
        internal EvXConcomProdList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "EV_CONCOM_ROW_ID";
            this.SQLFromTable = "EV_X_CONCOM_PROD";

            this.TypeName = "EvXConcomProd";
        }
        public new EvXConcomProd this[int keyValue] { get { return base[keyValue] as EvXConcomProd; } }
        public new EvXConcomProd AddNew() { return base.AddNew() as EvXConcomProd; }
        public EvXConcomProd Add(EvXConcomProd obj) { return base.Add(obj) as EvXConcomProd; }
        public new EvXConcomProd Add(int keyValue) { return base.Add(keyValue) as EvXConcomProd; }
    }
}