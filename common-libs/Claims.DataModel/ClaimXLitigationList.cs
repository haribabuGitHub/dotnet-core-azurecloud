namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forClaimXLitigationList.
    /// </summary>
    public class ClaimXLitigationList : DataCollection
	{
		internal ClaimXLitigationList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"LITIGATION_ROW_ID";
			this.SQLFromTable =	"CLAIM_X_LITIGATION";
			
			this.TypeName = "ClaimXLitigation";
		}
		public new ClaimXLitigation this[int keyValue]{get{return base[keyValue] as ClaimXLitigation;}}
		public new ClaimXLitigation AddNew(){return base.AddNew() as ClaimXLitigation;}
		public  ClaimXLitigation Add(ClaimXLitigation obj){return base.Add(obj) as ClaimXLitigation;}
		public new ClaimXLitigation Add(int keyValue){return base.Add(keyValue) as ClaimXLitigation;}
	}
}