namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for PolicyXReInsurerList.
    /// </summary>
    public class PolicyXReInsurerList : DataCollection
	{
		internal PolicyXReInsurerList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"POL_X_INS_REINS_ROW_ID";
			this.SQLFromTable =	"POLICY_X_INS_REINS";
			
            this.TypeName = "PolicyXReInsurer";
		}
		public new PolicyXReInsurer this[int keyValue]{get{return base[keyValue] as PolicyXReInsurer;}}
        public new PolicyXReInsurer AddNew() { return base.AddNew() as PolicyXReInsurer; }
		public  PolicyXReInsurer Add(PolicyXReInsurer obj){return base.Add(obj) as PolicyXReInsurer;}
		public new PolicyXReInsurer Add(int keyValue){return base.Add(keyValue) as PolicyXReInsurer;}
	}
}