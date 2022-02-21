namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forFundsAutoList.
    /// </summary>
    public class FundsAutoList : DataCollection
	{
		internal FundsAutoList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"AUTO_TRANS_ID";
			this.SQLFromTable =	"FUNDS_AUTO";
			
			this.TypeName = "FundsAuto";
		}
		public new FundsAuto this[int keyValue]{get{return base[keyValue] as FundsAuto;}}
		public new FundsAuto AddNew(){return base.AddNew() as FundsAuto;}
		public  FundsAuto Add(FundsAuto obj){return base.Add(obj) as FundsAuto;}
		public new FundsAuto Add(int keyValue){return base.Add(keyValue) as FundsAuto;}
	}
}