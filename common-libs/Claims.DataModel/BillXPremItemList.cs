namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forBillXPremItemList.
    /// </summary>
    public class BillXPremItemList : DataCollection
	{
		internal BillXPremItemList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"";
			this.SQLFromTable =	"BILL_X_PREM_ITEM";
			this.TypeName = "BillXPremItem";
		}
		public new BillXPremItem this[int keyValue]{get{return base[keyValue] as BillXPremItem;}}
		public new BillXPremItem AddNew(){return base.AddNew() as BillXPremItem;}
		public  BillXPremItem Add(BillXPremItem obj){return base.Add(obj) as BillXPremItem;}
		public new BillXPremItem Add(int keyValue){return base.Add(keyValue) as BillXPremItem;}
	}
}