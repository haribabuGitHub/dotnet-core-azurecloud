namespace Claims.DataModel
{
	/// <summary>
	/// Summary description forBillXNoticeDetList.
	/// </summary>
	public class BillXNoticeDetList : DataCollection
	{
		internal BillXNoticeDetList(bool isLocked, Context context) : base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn = "NOTICE_DET_ROWID";
			this.SQLFromTable = "BILL_X_NOTICE_DET";
			this.TypeName = "BillXNoticeDet";
		}
		public new BillXNoticeDet this[int keyValue] { get { return base[keyValue] as BillXNoticeDet; } }
		public new BillXNoticeDet AddNew() { return base.AddNew() as BillXNoticeDet; }
		public BillXNoticeDet Add(BillXNoticeDet obj) { return base.Add(obj) as BillXNoticeDet; }
		public new BillXNoticeDet Add(int keyValue) { return base.Add(keyValue) as BillXNoticeDet; }

	}
}