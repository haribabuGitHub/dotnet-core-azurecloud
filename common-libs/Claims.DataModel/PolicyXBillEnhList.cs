namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for PolicyXBillEnhList.
    /// </summary>
    public class PolicyXBillEnhList : DataCollection
	{
		internal PolicyXBillEnhList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"POLICY_BILLING_ID";
			this.SQLFromTable =	"POLICY_X_BILL_ENH";
			this.TypeName = "PolicyXBillEnh";
		}
		public new PolicyXBillEnh this[int keyValue]{get{return base[keyValue] as PolicyXBillEnh;}}
		public new PolicyXBillEnh AddNew(){return base.AddNew() as PolicyXBillEnh;}
		public  PolicyXBillEnh Add(PolicyXBillEnh obj){return base.Add(obj) as PolicyXBillEnh;}
		public new PolicyXBillEnh Add(int keyValue){return base.Add(keyValue) as PolicyXBillEnh;}
	}
}