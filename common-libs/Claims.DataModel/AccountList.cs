using System.Text;

namespace Claims.DataModel
{
	/// <summary>
	/// Summary description forAccountList.
	/// </summary>
	public class AccountList : DataCollection
	{
		internal AccountList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"ACCOUNT_ID";
			this.SQLFromTable =	"ACCOUNT";
			
			this.TypeName = "Account";
		}
		public new Account this[int keyValue]{get{return base[keyValue] as Account;}}
		public new Account AddNew(){return base.AddNew() as Account;}
		public  Account Add(Account obj){return base.Add(obj) as Account;}
		public new Account Add(int keyValue){return base.Add(keyValue) as Account;}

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