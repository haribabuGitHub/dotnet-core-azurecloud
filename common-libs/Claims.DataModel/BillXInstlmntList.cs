namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forBillXDsbrsmntList.
    /// </summary>
    public class BillXInstlmntList : DataCollection
	{
		internal BillXInstlmntList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"INSTALLMENT_ROWID";
			this.SQLFromTable =	"BILL_X_INSTLMNT";
			this.TypeName = "BillXInstlmnt";
		}
		public new BillXInstlmnt this[int keyValue]{get{return base[keyValue] as BillXInstlmnt;}}
		public new BillXInstlmnt AddNew(){return base.AddNew() as BillXInstlmnt;}
		public  BillXInstlmnt Add(BillXInstlmnt obj){return base.Add(obj,obj.KeyFieldValue > 0) as BillXInstlmnt;}
		public new BillXInstlmnt Add(int keyValue){return base.Add(keyValue) as BillXInstlmnt;}
	}
}