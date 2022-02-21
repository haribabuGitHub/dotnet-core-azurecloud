namespace Claims.DataModel
{
    public class UmrBankAccountList : DataCollection
    {
        internal UmrBankAccountList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "UMR_X_BANK_AC_ROW_ID";
            this.SQLFromTable = "UMR_X_BANK_AC";
            this.TypeName = "UmrBankAccount";
        }

        public new UmrBankAccount this[int keyValue] { get { return base[keyValue] as UmrBankAccount; } }
        public new UmrBankAccount AddNew() { return base.AddNew() as UmrBankAccount; }
        public UmrBankAccount Add(UmrBankAccount obj) { return base.Add(obj) as UmrBankAccount; }
        public new UmrBankAccount Add(int keyValue) { return base.Add(keyValue) as UmrBankAccount; }
    }
}
