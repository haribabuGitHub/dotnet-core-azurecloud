namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forPolicyXCvgTypeList.
    /// </summary>
    public class PolicyXCvgTypeList : DataCollection
	{
		internal PolicyXCvgTypeList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"POLCVG_ROW_ID";
			this.SQLFromTable =	"POLICY_X_CVG_TYPE";
			this.TypeName = "PolicyXCvgType";
		}
		public new PolicyXCvgType this[int keyValue]{get{return base[keyValue] as PolicyXCvgType;}}
		public new PolicyXCvgType AddNew(){return base.AddNew() as PolicyXCvgType;}
		public  PolicyXCvgType Add(PolicyXCvgType obj){return base.Add(obj) as PolicyXCvgType;}
		public new PolicyXCvgType Add(int keyValue){return base.Add(keyValue) as PolicyXCvgType;}
	}
}