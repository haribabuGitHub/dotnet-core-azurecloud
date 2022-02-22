using System.Text;

namespace Claims.DataModel
{
	/// <summary>
	/// Summary description forAcctRecList.
	/// </summary>
	public class AcctRecList : DataCollection
	{
		internal AcctRecList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"AR_ROW_ID";
			this.SQLFromTable =	"ACCT_REC";
			
			this.TypeName = "AcctRec";
		}
		public new AcctRec this[int keyValue]{get{return base[keyValue] as AcctRec;}}
		public new AcctRec AddNew(){return base.AddNew() as AcctRec;}
		public  AcctRec Add(AcctRec obj){return base.Add(obj) as AcctRec;}
		public new AcctRec Add(int keyValue){return base.Add(keyValue) as AcctRec;}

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