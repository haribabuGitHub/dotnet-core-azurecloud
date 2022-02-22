namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forBillXDsbrsmntList.
    /// </summary>
    public class BillXAccountList : DataCollection
	{
		internal BillXAccountList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"BILL_ACCOUNT_ROWID";
			this.SQLFromTable =	"BILL_X_ACCOUNT";
			
			this.TypeName = "BillXAccount";
		}
		public new BillXAccount this[int keyValue]{get{return base[keyValue] as BillXAccount;}}
		public new BillXAccount AddNew(){return base.AddNew() as BillXAccount;}
		public  BillXAccount Add(BillXAccount obj){return base.Add(obj) as BillXAccount;}
		public new BillXAccount Add(int keyValue){return base.Add(keyValue) as BillXAccount;}
	}
}