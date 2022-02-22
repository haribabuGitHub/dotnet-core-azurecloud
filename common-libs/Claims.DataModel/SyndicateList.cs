namespace Claims.DataModel
{
    /// <summary>
    /// SyndicateList
    /// </summary>
    public class SyndicateList : DataCollection
    {
        internal SyndicateList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "SYN_ROW_ID";
            this.SQLFromTable = "CLIENTPROG_SYNDICATE";

            this.TypeName = "Syndicate";
        }

        public new Syndicate this[int keyValue] { get { return base[keyValue] as Syndicate; } }
        public new Syndicate AddNew() { return base.AddNew() as Syndicate; }
        public Syndicate Add(Syndicate obj) { return base.Add(obj) as Syndicate; }
        public new Syndicate Add(int keyValue) { return base.Add(keyValue) as Syndicate; }
    }
}