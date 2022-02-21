namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forExpertList.
    /// </summary>
    public class ExpertList : DataCollection
    {
        internal ExpertList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "EXPERT_ROW_ID";
            this.SQLFromTable = "EXPERT";
            this.TypeName = "Expert";
        }
        public new Expert this[int keyValue] { get { return base[keyValue] as Expert; } }
        public new Expert AddNew() { return base.AddNew() as Expert; }
        public Expert Add(Expert obj) { return base.Add(obj) as Expert; }
        public new Expert Add(int keyValue) { return base.Add(keyValue) as Expert; }
    }
}