namespace Claims.DataModel
{
    public class ContactXPhoneInfoList : DataCollection
    {
        internal ContactXPhoneInfoList(bool isLocked, Context context)
            : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "PHONE_ID";
            this.SQLFromTable = "CONTACT_X_PHONEINFO";
            this.TypeName = "ContactXPhoneInfo";
        }
        public new ContactXPhoneInfo this[int keyValue] { get { return base[keyValue] as ContactXPhoneInfo; } }
        public new ContactXPhoneInfo AddNew() { return base.AddNew() as ContactXPhoneInfo; }
        public ContactXPhoneInfo Add(ContactXPhoneInfo obj) { return base.Add(obj) as ContactXPhoneInfo; }
        public new ContactXPhoneInfo Add(int keyValue) { return base.Add(keyValue) as ContactXPhoneInfo; }
    }
}