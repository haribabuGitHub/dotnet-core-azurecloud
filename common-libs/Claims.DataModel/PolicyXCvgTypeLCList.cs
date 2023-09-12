namespace Claims.DataModel
{
	/// <summary>
	/// Summary description for PolicyXCvgTypeLCList.
	/// </summary>
	public class PolicyXCvgTypeLCList : DataCollection
	{
		internal PolicyXCvgTypeLCList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"POLCVG_ROW_ID";
			this.SQLFromTable =	"POLICY_X_CVG_TYPE_LC";
			this.TypeName = "PolicyXCvgTypeLC";
		}
		public new PolicyXCvgTypeLC this[int keyValue]{get{return base[keyValue] as PolicyXCvgTypeLC;}}
		public new PolicyXCvgTypeLC AddNew(){return base.AddNew() as PolicyXCvgTypeLC;}
		public PolicyXCvgTypeLC Add(PolicyXCvgTypeLC obj){return base.Add(obj) as PolicyXCvgTypeLC;}
		public new PolicyXCvgTypeLC Add(int keyValue){return base.Add(keyValue) as PolicyXCvgTypeLC;}
	}
}