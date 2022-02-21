namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for PolicyXInsurerList.
    /// </summary>
    public class PolicyXInsurerList : DataCollection
	{
		internal PolicyXInsurerList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"IN_ROW_ID";
			this.SQLFromTable =	"POLICY_X_INSURER";
			this.TypeName = "PolicyXInsurer";
		}
		public new PolicyXInsurer this[int keyValue]{get{return base[keyValue] as PolicyXInsurer;}}
		public new PolicyXInsurer AddNew(){return base.AddNew() as PolicyXInsurer;}
		public  PolicyXInsurer Add(PolicyXInsurer obj){return base.Add(obj) as PolicyXInsurer;}
		public new PolicyXInsurer Add(int keyValue){return base.Add(keyValue) as PolicyXInsurer;}
	}
}