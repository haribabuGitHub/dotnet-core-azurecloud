namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forReserveCurrentList.
    /// </summary>
    public class ReserveCurrentList : DataCollection
    {
        internal ReserveCurrentList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "RC_ROW_ID";
            this.SQLFromTable = "RESERVE_CURRENT";

            this.TypeName = "ReserveCurrent";
        }
        public new ReserveCurrent this[int keyValue] { get { return base[keyValue] as ReserveCurrent; } }
        public new ReserveCurrent AddNew() { return base.AddNew() as ReserveCurrent; }
        public ReserveCurrent Add(ReserveCurrent obj) { return base.Add(obj) as ReserveCurrent; }
        public new ReserveCurrent Add(int keyValue) { return base.Add(keyValue) as ReserveCurrent; }
    }
}