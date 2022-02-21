namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forBankAccSubList.
    /// </summary>
    public class BankAccSubList : DataCollection
	{
		internal BankAccSubList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"SUB_ROW_ID";
			this.SQLFromTable =	"BANK_ACC_SUB";
			this.TypeName = "BankAccSub";
		}
		public new BankAccSub this[int keyValue]{get{return base[keyValue] as BankAccSub;}}
		public new BankAccSub AddNew(){return base.AddNew() as BankAccSub;}
		public  BankAccSub Add(BankAccSub obj){return base.Add(obj) as BankAccSub;}
		public new BankAccSub Add(int keyValue){return base.Add(keyValue) as BankAccSub;}
	}
}