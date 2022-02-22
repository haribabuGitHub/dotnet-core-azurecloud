namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forFundsAutoSplitList.
    /// </summary>
    public class FundsAutoSplitList : DataCollection
	{
		internal FundsAutoSplitList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"AUTO_SPLIT_ID";
			this.SQLFromTable =	"FUNDS_AUTO_SPLIT";
			
			this.TypeName = "FundsAutoSplit";
		}
		public new FundsAutoSplit this[int keyValue]{get{return base[keyValue] as FundsAutoSplit;}}
		public new FundsAutoSplit AddNew(){return base.AddNew() as FundsAutoSplit;}
		public  FundsAutoSplit Add(FundsAutoSplit obj){return base.Add(obj) as FundsAutoSplit;}
		public new FundsAutoSplit Add(int keyValue){return base.Add(keyValue) as FundsAutoSplit;}
	}
}