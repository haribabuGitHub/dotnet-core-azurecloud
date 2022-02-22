using System.Text;

namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forAcctRecDetailList.
    /// </summary>
    public class AcctRecDetailList : DataCollection
	{
		internal AcctRecDetailList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"AR_DETAIL_ROW_ID";
			this.SQLFromTable =	"ACCT_REC_DETAIL";
			
			this.TypeName = "AcctRecDetail";
		}
		public new AcctRecDetail this[int keyValue]{get{return base[keyValue] as AcctRecDetail;}}
		public new AcctRecDetail AddNew(){return base.AddNew() as AcctRecDetail;}
		public  AcctRecDetail Add(AcctRecDetail obj){return base.Add(obj) as AcctRecDetail;}
		public new AcctRecDetail Add(int keyValue){return base.Add(keyValue) as AcctRecDetail;}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (DataObject obj in this)
			{
				stringBuilder.Append(obj.Dump());
			}

			return stringBuilder.ToString();
		}
	}
}