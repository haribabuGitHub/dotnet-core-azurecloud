namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for EventXDatedTextList.
    /// </summary>
    public class EventXDatedTextList : DataCollection
    {
        internal EventXDatedTextList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "EV_DT_ROW_ID";
            this.SQLFromTable = "EVENT_X_DATED_TEXT";
            this.TypeName = "EventXDatedText";
        }
        public new EventXDatedText this[int keyValue] { get { return base[keyValue] as EventXDatedText; } }
        public new EventXDatedText AddNew() { return base.AddNew() as EventXDatedText; }
        public EventXDatedText Add(EventXDatedText obj) { return base.Add(obj) as EventXDatedText; }
        public new EventXDatedText Add(int keyValue) { return base.Add(keyValue) as EventXDatedText; }
    }
}
