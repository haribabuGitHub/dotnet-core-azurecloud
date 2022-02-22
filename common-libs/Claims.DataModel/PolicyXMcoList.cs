namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forPolicyXMcoList.
    /// </summary>
    public class PolicyXMcoList : DataCollection
	{
		internal PolicyXMcoList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"POL_X_MCO_ROW_ID";
			this.SQLFromTable =	"POLICY_X_MCO";
			this.TypeName = "PolicyXMco";
		}

		public new PolicyXMco this[int keyValue]{get{return base[keyValue] as PolicyXMco;}}
		public new PolicyXMco AddNew(){return base.AddNew() as PolicyXMco;}
		public  PolicyXMco Add(PolicyXMco obj){return base.Add(obj) as PolicyXMco;}
		public new PolicyXMco Add(int keyValue){return base.Add(keyValue) as PolicyXMco;}
	}
}