namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forFundsDepositList.
    /// </summary>
    public class FundsDepositList : DataCollection
	{
		internal FundsDepositList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"DEPOSIT_ID";
			this.SQLFromTable =	"FUNDS_DEPOSIT";
			
			this.TypeName = "FundsDeposit";
		}
		public new FundsDeposit this[int keyValue]{get{return base[keyValue] as FundsDeposit;}}
		public new FundsDeposit AddNew(){return base.AddNew() as FundsDeposit;}
		public  FundsDeposit Add(FundsDeposit obj){return base.Add(obj) as FundsDeposit;}
		public new FundsDeposit Add(int keyValue){return base.Add(keyValue) as FundsDeposit;}
	}
}