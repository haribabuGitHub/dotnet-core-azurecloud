namespace Claims.DataModel
{
    public class LinkedEventInfoList : DataCollection
    {
        internal LinkedEventInfoList(bool isLocked, Context context)
            : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "LNKEVT_ROW_ID";
            this.SQLFromTable = "EVENT_X_LINK_EVT_INFO_PSO";

            this.TypeName = "LinkedEventInfo";
        }
        public new LinkedEventInfo this[int keyValue] { get { return base[keyValue] as LinkedEventInfo; } }
        public new LinkedEventInfo AddNew() { return base.AddNew() as LinkedEventInfo; }
        public LinkedEventInfo Add(LinkedEventInfo obj) { return base.Add(obj) as LinkedEventInfo; }
        public new LinkedEventInfo Add(int keyValue) { return base.Add(keyValue) as LinkedEventInfo; }
    }
}
