namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forUnitXClaimList.
    /// </summary>
    public class UnitXClaimList : DataCollection
	{
		internal UnitXClaimList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"UNIT_ROW_ID";
			this.SQLFromTable =	"UNIT_X_CLAIM";
			this.TypeName = "UnitXClaim";
		}
		public new UnitXClaim this[int keyValue]{get{return base[keyValue] as UnitXClaim;}}
		public new UnitXClaim AddNew(){return base.AddNew() as UnitXClaim;}
		public  UnitXClaim Add(UnitXClaim obj){return base.Add(obj) as UnitXClaim;}
		public new UnitXClaim Add(int keyValue){return base.Add(keyValue) as UnitXClaim;}
	}
}