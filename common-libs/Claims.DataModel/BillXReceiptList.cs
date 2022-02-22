namespace Claims.DataModel
{
	/// <summary>
	/// Summary description forBillXReceiptList.
	/// </summary>
	public class BillXReceiptList : DataCollection
	{
		internal BillXReceiptList(bool isLocked, Context context) : base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn = "";
			this.SQLFromTable = "BILL_X_RECEIPT";
			this.TypeName = "BillXReceipt";
		}
		public new BillXReceipt this[int keyValue] { get { return base[keyValue] as BillXReceipt; } }
		public new BillXReceipt AddNew() { return base.AddNew() as BillXReceipt; }
		public BillXReceipt Add(BillXReceipt obj) { return base.Add(obj) as BillXReceipt; }
		public new BillXReceipt Add(int keyValue) { return base.Add(keyValue) as BillXReceipt; }
	}
}