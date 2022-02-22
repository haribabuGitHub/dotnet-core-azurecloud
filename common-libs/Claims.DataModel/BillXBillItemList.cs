namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forBillXDsbrsmntList.
    /// </summary>
    public class BillXBillItemList : DataCollection
	{
		internal BillXBillItemList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"BILLING_ITEM_ROWID";
			this.SQLFromTable =	"BILL_X_BILL_ITEM";
			this.TypeName = "BillXBillItem";
		}
		public new BillXBillItem this[int keyValue]{get{return base[keyValue] as BillXBillItem;}}
		public new BillXBillItem AddNew(){return base.AddNew() as BillXBillItem;}
        public BillXBillItem Add(BillXBillItem obj) { return base.Add(obj, obj.KeyFieldValue > 0) as BillXBillItem; }
		public new BillXBillItem Add(int keyValue){return base.Add(keyValue) as BillXBillItem;}
	}
}