namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forEventXMedwTestList.
    /// </summary>
    public class EventXMedwTestList : DataCollection
    {
        internal EventXMedwTestList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "EV_MW_TEST_ROW_ID";
            this.SQLFromTable = "EVENT_X_MEDW_TEST";

            this.TypeName = "EventXMedwTest";
        }
        public new EventXMedwTest this[int keyValue] { get { return base[keyValue] as EventXMedwTest; } }
        public new EventXMedwTest AddNew() { return base.AddNew() as EventXMedwTest; }
        public EventXMedwTest Add(EventXMedwTest obj) { return base.Add(obj) as EventXMedwTest; }
        public new EventXMedwTest Add(int keyValue) { return base.Add(keyValue) as EventXMedwTest; }
    }
}