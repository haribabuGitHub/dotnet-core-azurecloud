namespace Claims.DataModel
{
	/// <summary>
	/// Summary description forBillXInvoiceDetList.
	/// </summary>
	public class BillXInvoiceDetList : DataCollection
	{
		internal BillXInvoiceDetList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"INVOICE_DET_ROWID";
			this.SQLFromTable =	"BILL_X_INVOICE_DET";
			this.TypeName = "BillXInvoiceDet";
		}
		public new BillXInvoiceDet this[int keyValue]{get{return base[keyValue] as BillXInvoiceDet;}}
		public new BillXInvoiceDet AddNew(){return base.AddNew() as BillXInvoiceDet;}
		public  BillXInvoiceDet Add(BillXInvoiceDet obj){return base.Add(obj) as BillXInvoiceDet;}
		public new BillXInvoiceDet Add(int keyValue){return base.Add(keyValue) as BillXInvoiceDet;}
	}
}