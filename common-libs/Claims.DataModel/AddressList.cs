namespace Claims.DataModel
{
    public class AddressList : DataCollection
    {
        //JIRA RMA-8753 nshah28 start
        internal AddressList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "ADDRESS_ID";
            this.SQLFromTable = "ADDRESS";
            this.TypeName = "Address";
        }
        public new Address this[int keyValue] { get { return base[keyValue] as Address; } }
        public new Address AddNew() { return base.AddNew() as Address; }
        public Address Add(Address obj) { return base.Add(obj) as Address; }
        public new Address Add(int keyValue) { return base.Add(keyValue) as Address; }
    }
}
